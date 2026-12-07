using MauiAiApp.Models;

namespace MauiAiApp.Services;

public interface IAiChatService
{
    Task<string> SendAsync(
        IReadOnlyList<ChatMessage> history,
        string? systemInstruction = null,
        CancellationToken cancellationToken = default);
}
