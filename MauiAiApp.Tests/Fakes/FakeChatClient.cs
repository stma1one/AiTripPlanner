#if STEP07
using System.Runtime.CompilerServices;
using MauiAiApp.Services;
using Microsoft.Extensions.AI;

namespace MauiAiApp.Tests.Fakes;

/// <summary>IChatClient מזויף: שומר מה נשלח ומחזיר תשובה קבועה.</summary>
public class FakeChatClient : IChatClient
{
    public string Reply { get; set; } = "תשובה מזויפת";
    public List<ChatMessage> LastMessages { get; } = new();
    public ChatOptions? LastOptions { get; private set; }

    public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        Remember(messages, options);
        return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, Reply)));
    }

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        Remember(messages, options);
        foreach (string word in Reply.Split(' '))
        {
            await Task.Yield();
            yield return new ChatResponseUpdate(ChatRole.Assistant, word + " ");
        }
    }

    public object? GetService(Type serviceType, object? serviceKey = null) => null;

    public void Dispose()
    {
    }

    private void Remember(IEnumerable<ChatMessage> messages, ChatOptions? options)
    {
        LastMessages.Clear();
        LastMessages.AddRange(messages);
        LastOptions = options;
    }
}

public class FakeChatClientFactory : IChatClientFactory
{
    public FakeChatClient Client { get; } = new();

    public Task<IChatClient> GetChatClientAsync() => Task.FromResult<IChatClient>(Client);
}
#endif
