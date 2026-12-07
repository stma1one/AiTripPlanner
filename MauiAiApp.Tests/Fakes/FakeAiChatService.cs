using MauiAiApp.Models;
using MauiAiApp.Services;

namespace MauiAiApp.Tests.Fakes;

public class FakeAiChatService : IAiChatService
{
    public string NextReply { get; set; } = "150 EUR הם 600 ₪.";
    public List<IReadOnlyList<ChatMessage>> SentHistories { get; } = new();

    public Task<string> SendAsync(
        IReadOnlyList<ChatMessage> history,
        string? systemInstruction = null,
        CancellationToken cancellationToken = default)
    {
        SentHistories.Add(history.ToList());
        return Task.FromResult(NextReply);
    }
}
