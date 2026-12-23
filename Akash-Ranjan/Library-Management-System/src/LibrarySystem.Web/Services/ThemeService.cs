using Microsoft.JSInterop;

namespace LibrarySystem.Web.Services;

public sealed class ThemeService
{
    private const string StorageKey = "library-system-dark-mode";
    private readonly IJSRuntime _js;

    public ThemeService(IJSRuntime js)
    {
        _js = js;
    }

    public bool IsDarkMode { get; private set; }

    public async Task<bool> LoadThemeAsync()
    {
        try
        {
            var value = await _js.InvokeAsync<string?>("themeStorage.get", StorageKey);
            IsDarkMode = string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            IsDarkMode = false;
        }

        return IsDarkMode;
    }

    public async Task<bool> ToggleThemeAsync()
    {
        IsDarkMode = !IsDarkMode;
        try
        {
            await _js.InvokeVoidAsync("themeStorage.set", StorageKey, IsDarkMode ? "true" : "false");
        }
        catch
        {
            // Ignore JS interop failures during prerender.
        }

        return IsDarkMode;
    }
}
