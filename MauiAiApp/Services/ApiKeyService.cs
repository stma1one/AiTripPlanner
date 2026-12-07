namespace MauiAiApp.Services;

/// <summary>
/// שומר את מפתח ה-API מוצפן במכשיר ב-SecureStorage.
/// אם לא נשמר מפתח במכשיר, בודק כגיבוי אופציונלי את משתנה הסביבה GEMINI_API_KEY (לפיתוח במחשב).
/// </summary>
public class ApiKeyService : IApiKeyService
{
    public const string StorageKey = "ai_api_key";
    public const string EnvironmentVariableName = "GEMINI_API_KEY";

    private readonly ISecureStorage secureStorage;

    public ApiKeyService(ISecureStorage secureStorage)
    {
        this.secureStorage = secureStorage;
    }

    public Func<string, string?> ReadEnvironmentVariable { get; set; } = Environment.GetEnvironmentVariable;

    public async Task<string?> GetAsync()
    {
        string? stored = await secureStorage.GetAsync(StorageKey);
        if (!string.IsNullOrWhiteSpace(stored))
            return stored.Trim();

        string? fromEnv = ReadEnvironmentVariable(EnvironmentVariableName);
        return string.IsNullOrWhiteSpace(fromEnv) ? null : fromEnv.Trim();
    }

    public async Task SaveAsync(string apiKey)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new ArgumentException("מפתח ה-API אינו יכול להיות ריק.", nameof(apiKey));

        await secureStorage.SetAsync(StorageKey, apiKey.Trim());
    }

    public void Clear()
    {
        secureStorage.Remove(StorageKey);
    }

    public async Task<bool> HasKeyAsync()
    {
        return await GetAsync() is not null;
    }
}
