using System.Net;
using System.Text.Json;
using LibraryManagementSystem.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LibraryManagementSystem.Tests;

public static class BrevoEmailSenderTests
{
    public static (int Passed, int Failed) RunAsync()
    {
        Console.WriteLine();
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("  BREVO HTTPS EMAIL API & DI SELECTION TESTS      ");
        Console.WriteLine("--------------------------------------------------");

        int passed = 0;
        int failed = 0;

        void Assert(bool condition, string name)
        {
            if (condition)
            {
                Console.WriteLine($"[PASS] {name}");
                passed++;
            }
            else
            {
                Console.WriteLine($"[FAIL] {name}");
                failed++;
            }
        }

        const string fakeApiKey = "xkeysib-test-secret-do-not-log-123456";
        const string testOtp = "847291";

        var logger = new CapturingLogger<BrevoApiEmailSender>();
        var settings = Options.Create(new EmailSettings
        {
            BrevoApiKey = fakeApiKey,
            FromAddress = "verified-sender@example.test",
            FromName = "Shelfwise Demo"
        });

        // 1. Successful registration OTP dispatch & payload/header verification
        var successHandler = new FakeBrevoHandler(async req =>
        {
            var body = req.Content is not null ? await req.Content.ReadAsStringAsync() : string.Empty;
            return new FakeCapturedResponse(HttpStatusCode.Created, "{\"messageId\":\"<msg-1>\"}", body);
        });
        var successSender = new BrevoApiEmailSender(new SingleClientFactory(successHandler), settings, logger);

        Assert(successSender.IsConfigured, "BrevoApiEmailSender reports IsConfigured=true when BrevoApiKey and FromAddress are set");

        var regResult = successSender.SendRegistrationOtpAsync(
            "reader@example.test", "Ada Lovelace", testOtp, "corr-101", CancellationToken.None).GetAwaiter().GetResult();

        Assert(regResult.AcceptedByProvider, "Successful Brevo 201 Created response returns AcceptedByProvider=true");
        Assert(successHandler.LastRequest is not null
            && successHandler.LastRequest.Method == HttpMethod.Post
            && successHandler.LastRequest.RequestUri?.ToString() == BrevoApiEmailSender.EndpointUrl,
            "Request uses POST https://api.brevo.com/v3/smtp/email");

        var hasApiKeyHeader = successHandler.LastRequest is not null
            && successHandler.LastRequest.Headers.TryGetValues("api-key", out var keyVals)
            && keyVals.Contains(fakeApiKey);
        Assert(hasApiKeyHeader, "api-key HTTP header is sent with configured BrevoApiKey");

        using var payloadDoc = JsonDocument.Parse(successHandler.LastRequestBody ?? "{}");
        var root = payloadDoc.RootElement;
        Assert(root.GetProperty("sender").GetProperty("email").GetString() == "verified-sender@example.test"
            && root.GetProperty("sender").GetProperty("name").GetString() == "Shelfwise Demo"
            && root.GetProperty("to")[0].GetProperty("email").GetString() == "reader@example.test",
            "Sender and recipient fields map accurately to Brevo JSON payload");

        var sentSubject = root.GetProperty("subject").GetString() ?? string.Empty;
        var sentHtml = root.GetProperty("htmlContent").GetString() ?? string.Empty;
        var sentText = root.GetProperty("textContent").GetString() ?? string.Empty;
        Assert(sentSubject.Contains(testOtp)
            && sentHtml.Contains(testOtp) && sentHtml.Contains("Ada Lovelace")
            && sentText.Contains(testOtp) && sentText.Contains("Ada Lovelace"),
            "Subject, HTML body, and plain-text body map accurately with existing template");

        // 2. HTTP error response (e.g. 401 Unauthorized)
        var errorHandler = new FakeBrevoHandler(_ =>
            Task.FromResult(new FakeCapturedResponse(HttpStatusCode.Unauthorized, "{\"message\":\"Key not found\"}", string.Empty)));
        var errorSender = new BrevoApiEmailSender(new SingleClientFactory(errorHandler), settings, logger);
        var errorResult = errorSender.SendPasswordResetOtpAsync(
            "reader@example.test", "Ada Lovelace", testOtp, "corr-102", CancellationToken.None).GetAwaiter().GetResult();
        Assert(!errorResult.AcceptedByProvider
            && !string.IsNullOrWhiteSpace(errorResult.FailureReason)
            && !(errorResult.DiagnosticMessage ?? string.Empty).Contains(fakeApiKey),
            "HTTP 401 response returns AcceptedByProvider=false without exposing API key");

        // 3. Network failure (HttpRequestException)
        var netHandler = new FakeBrevoHandler(_ => throw new HttpRequestException("Simulated network outage"));
        var netSender = new BrevoApiEmailSender(new SingleClientFactory(netHandler), settings, logger);
        var netResult = netSender.SendTwoFactorOtpAsync(
            "reader@example.test", "Ada Lovelace", testOtp, "corr-103", CancellationToken.None).GetAwaiter().GetResult();
        Assert(!netResult.AcceptedByProvider && !string.IsNullOrWhiteSpace(netResult.FailureReason),
            "Network failure (HttpRequestException) returns AcceptedByProvider=false safely");

        // 4. Timeout (TaskCanceledException when caller token was not cancelled)
        var timeoutHandler = new FakeBrevoHandler(_ => throw new TaskCanceledException("Simulated HttpClient timeout"));
        var timeoutSender = new BrevoApiEmailSender(new SingleClientFactory(timeoutHandler), settings, logger);
        var timeoutResult = timeoutSender.SendTwoFactorOtpAsync(
            "reader@example.test", "Ada Lovelace", testOtp, "corr-104", CancellationToken.None).GetAwaiter().GetResult();
        Assert(!timeoutResult.AcceptedByProvider
            && (timeoutResult.FailureReason ?? string.Empty).Contains("timed out", StringComparison.OrdinalIgnoreCase),
            "Timeout (TaskCanceledException) returns AcceptedByProvider=false safely");

        // 5. Log hygiene: API key and OTP never appear in any log entry
        var allLogs = string.Join("\n", logger.Messages);
        Assert(!allLogs.Contains(fakeApiKey, StringComparison.Ordinal)
            && !allLogs.Contains(testOtp, StringComparison.Ordinal),
            "Logs never expose Brevo API key or OTP contents");

        // 6. DI selection behavior: missing BrevoApiKey -> SmtpEmailSender; configured BrevoApiKey -> BrevoApiEmailSender
        IShelfwiseEmailSender ResolveSender(string? brevoKey)
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddHttpClient(BrevoApiEmailSender.HttpClientName);
            services.Configure<EmailSettings>(o =>
            {
                o.BrevoApiKey = brevoKey;
                o.FromAddress = "verified-sender@example.test";
                o.PickupDirectoryLocation = "App_Data/Mailbox";
            });
            services.AddScoped<SmtpEmailSender>();
            services.AddScoped<BrevoApiEmailSender>();
            services.AddScoped<IShelfwiseEmailSender>(sp =>
            {
                var opts = sp.GetRequiredService<IOptions<EmailSettings>>().Value;
                return !string.IsNullOrWhiteSpace(opts.BrevoApiKey)
                    ? sp.GetRequiredService<BrevoApiEmailSender>()
                    : sp.GetRequiredService<SmtpEmailSender>();
            });
            using var provider = services.BuildServiceProvider();
            using var scope = provider.CreateScope();
            return scope.ServiceProvider.GetRequiredService<IShelfwiseEmailSender>();
        }

        Assert(ResolveSender(null) is SmtpEmailSender && ResolveSender("") is SmtpEmailSender,
            "DI selects SmtpEmailSender when Email:BrevoApiKey is missing or blank");
        Assert(ResolveSender(fakeApiKey) is BrevoApiEmailSender,
            "DI selects BrevoApiEmailSender when Email:BrevoApiKey is configured");

        return (passed, failed);
    }

    private sealed record FakeCapturedResponse(HttpStatusCode StatusCode, string Body, string RequestBody);

    private sealed class FakeBrevoHandler(Func<HttpRequestMessage, Task<FakeCapturedResponse>> responder) : HttpMessageHandler
    {
        public HttpRequestMessage? LastRequest { get; private set; }
        public string? LastRequestBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequest = request;
            var res = await responder(request);
            LastRequestBody = res.RequestBody;
            return new HttpResponseMessage(res.StatusCode)
            {
                Content = new StringContent(res.Body, System.Text.Encoding.UTF8, "application/json")
            };
        }
    }

    private sealed class SingleClientFactory(HttpMessageHandler handler) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new(handler, disposeHandler: false);
    }

    private sealed class CapturingLogger<T> : ILogger<T>
    {
        public List<string> Messages { get; } = new();
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            => Messages.Add(formatter(state, exception));
    }
}
