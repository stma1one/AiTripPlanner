using MauiAiApp.Models;

namespace MauiAiApp.Services;

public interface IAiMediaService
{
    Task<string> AnalyzeMediaAsync(
        string prompt,
        MediaAttachment media,
        CancellationToken cancellationToken = default);
}
