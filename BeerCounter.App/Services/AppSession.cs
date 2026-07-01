namespace BeerCounter.App.Services;

public sealed class AppSession
{
    private const string TokenKey = "auth_token";
    private const string TokenFallbackKey = "auth_token_fallback";
    private const string UsernameKey = "auth_username";
    private const string BaseUrlKey = "api_base_url";

    public string? Token { get; private set; }
    public string? Username { get; private set; }
    public string BaseUrl { get; private set; } = ApiDefaults.BaseUrl;

    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(Token)
        && !string.IsNullOrWhiteSpace(Username);

    public async Task LoadAsync()
    {
        Username = Preferences.Default.Get<string?>(UsernameKey, null);
        BaseUrl = Preferences.Default.Get(BaseUrlKey, ApiDefaults.BaseUrl);

        try
        {
            Token = await SecureStorage.Default.GetAsync(TokenKey);

            if (string.IsNullOrWhiteSpace(Token))
            {
                Token = Preferences.Default.Get<string?>(TokenFallbackKey, null);
            }
        }
        catch
        {
            Token = Preferences.Default.Get<string?>(TokenFallbackKey, null);
        }
    }

    public async Task SignInAsync(string username, string token, string baseUrl)
    {
        Username = username;
        Token = token;
        BaseUrl = NormalizeBaseUrl(baseUrl);

        Preferences.Default.Set(UsernameKey, Username);
        Preferences.Default.Set(BaseUrlKey, BaseUrl);

        try
        {
            await SecureStorage.Default.SetAsync(TokenKey, Token);
            Preferences.Default.Remove(TokenFallbackKey);
        }
        catch
        {
            Preferences.Default.Set(TokenFallbackKey, Token);
        }
    }

    public void RememberBaseUrl(string baseUrl)
    {
        BaseUrl = NormalizeBaseUrl(baseUrl);
        Preferences.Default.Set(BaseUrlKey, BaseUrl);
    }

    public void SignOut()
    {
        Username = null;
        Token = null;

        Preferences.Default.Remove(UsernameKey);
        Preferences.Default.Remove(TokenFallbackKey);

        try
        {
            SecureStorage.Default.Remove(TokenKey);
        }
        catch
        {
            // Secure storage can be unavailable on some local dev targets.
        }
    }

    public static string NormalizeBaseUrl(string? baseUrl)
    {
        var normalized = string.IsNullOrWhiteSpace(baseUrl)
            ? ApiDefaults.BaseUrl
            : baseUrl.Trim();

        return normalized.TrimEnd('/');
    }
}
