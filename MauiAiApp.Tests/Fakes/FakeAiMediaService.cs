using MauiAiApp.Models;
using MauiAiApp.Services;

namespace MauiAiApp.Tests.Fakes;

public class FakeAiMediaService : IAiMediaService
{
    public string NextAnalysis { get; set; } = "זהו מגדל אייפל בפריז, שנבנה בשנת 1889.";
    public MediaAttachment? LastMedia { get; private set; }

    public Task<string> AnalyzeMediaAsync(
        string prompt,
        MediaAttachment media,
        CancellationToken cancellationToken = default)
    {
        LastMedia = media;
        return Task.FromResult(NextAnalysis);
    }
}
