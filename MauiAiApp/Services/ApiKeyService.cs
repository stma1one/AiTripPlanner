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

    public async Task<string?> GetKeyAsync()
    {
        string? stored = await secureStorage.GetAsync(StorageKey);
        if (!string.IsNullOrWhiteSpace(stored))
            return stored.Trim();

        string? fromEnv = ReadEnvironmentVariable(EnvironmentVariableName);
        return string.IsNullOrWhiteSpace(fromEnv) ? null : fromEnv.Trim();
    }

    public async Task SaveKeyAsync(string apiKey)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new ArgumentException("מפתח ה-API אינו יכול להיות ריק.", nameof(apiKey));

        await secureStorage.SetAsync(StorageKey, apiKey.Trim());
    }

    public Task ClearKeyAsync()
    {
        secureStorage.Remove(StorageKey);
        return Task.CompletedTask;
    }

    public async Task<bool> HasKeyAsync()
    {
        return await GetKeyAsync() is not null;
    }
}
