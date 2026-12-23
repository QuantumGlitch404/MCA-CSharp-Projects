namespace LibrarySystem.Infrastructure.Identity;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "LibrarySystem";
    public string Audience { get; set; } = "LibrarySystemClients";
    public int ExpiryMinutes { get; set; } = 120;
}
