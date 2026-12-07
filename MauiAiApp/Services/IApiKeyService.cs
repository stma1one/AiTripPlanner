namespace MauiAiApp.Services;

/// <summary>
/// אחראי על שמירה, קריאה ומחיקה של מפתח ה-API (ללא תלות בספק מסוים).
/// </summary>
public interface IApiKeyService
{
    Task<string?> GetKeyAsync();
    Task SaveKeyAsync(string apiKey);
    Task ClearKeyAsync();
    Task<bool> HasKeyAsync();
}
