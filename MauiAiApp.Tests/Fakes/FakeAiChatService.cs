#if STEP04
using MauiAiApp.Models;
using MauiAiApp.Services;

namespace MauiAiApp.Tests.Fakes;

public class FakeAiChatService : IAiChatService
{
    public string Reply { get; set; } = "תשובה מזויפת";
    public Exception? ExceptionToThrow { get; set; }

    /// <summary>ההיסטוריה שנשלחה בכל קריאה (עותק).</summary>
    public List<List<ChatMessage>> Calls { get; } = new();
    public string? LastSystemInstruction { get; private set; }

    public Task<string> SendAsync(IReadOnlyList<ChatMessage> history, string? systemInstruction = null, CancellationToken cancellationToken = default)
    {
        Calls.Add(history.ToList());
        LastSystemInstruction = systemInstruction;
        if (ExceptionToThrow is not null)
            return Task.FromException<string>(ExceptionToThrow);
        return Task.FromResult(Reply);
    }
}
#endif
