namespace MauiAiApp.Services;

/// <summary>
/// שירות שאלה ותשובה (בקשה אחת + זרימה בזמן אמת) מעל IChatClient.
/// </summary>
public interface IAiTextService
{
    Task<string> AskAsync(string prompt, CancellationToken cancellationToken = default);
    IAsyncEnumerable<string> StreamAsync(string prompt, CancellationToken cancellationToken = default);
}
