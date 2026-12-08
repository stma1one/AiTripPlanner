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
        string? cleanedStored = Sanitize(stored);
        if (!string.IsNullOrEmpty(cleanedStored))
            return cleanedStored;

        string? fromEnv = ReadEnvironmentVariable(EnvironmentVariableName);
        string? cleanedEnv = Sanitize(fromEnv);
        return string.IsNullOrEmpty(cleanedEnv) ? null : cleanedEnv;
    }

    public async Task SaveKeyAsync(string apiKey)
    {
        string? cleaned = Sanitize(apiKey);
        if (string.IsNullOrEmpty(cleaned))
            throw new ArgumentException("מפתח ה-API אינו יכול להיות ריק.", nameof(apiKey));

        await secureStorage.SetAsync(StorageKey, cleaned);
    }

    /// <summary>
    /// מנקה רווחים ותווי בקרה נסתרים (כגון 0x00 / '\0' שמופיעים לעיתים בהדבקה או בפענוח SecureStorage באנדרואיד).
    /// </summary>
    private static string? Sanitize(string? apiKey)
    {
        if (string.IsNullOrEmpty(apiKey))
            return string.Empty;
        return new string(apiKey.Where(c => !char.IsControl(c)).ToArray()).Trim();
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
