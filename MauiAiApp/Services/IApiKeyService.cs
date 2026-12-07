namespace MauiAiApp.Services;

/// <summary>
/// אחראי על שמירה, קריאה ומחיקה של מפתח ה-API (ללא תלות בספק מסוים).
/// </summary>
public interface IApiKeyService
{
    Task<string?> GetAsync();
    Task SaveAsync(string apiKey);
    void Clear();
    Task<bool> HasKeyAsync();
}
