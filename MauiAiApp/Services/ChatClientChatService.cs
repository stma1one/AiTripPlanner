using MauiAiApp.Configuration;
using Microsoft.Extensions.AI;
using ChatMessage = MauiAiApp.Models.ChatMessage;

namespace MauiAiApp.Services;

public class ChatClientChatService : IAiChatService
{
    private readonly IChatClientFactory chatClientFactory;
    private readonly AiSettings settings;
    private readonly IReadOnlyList<AITool> tools;

    public ChatClientChatService(
        IChatClientFactory chatClientFactory,
        AiSettings settings,
        IEnumerable<AITool> tools)
    {
        this.chatClientFactory = chatClientFactory;
        this.settings = settings;
        this.tools = tools.ToList();
    }

    public async Task<string> SendAsync(
        IReadOnlyList<ChatMessage> history,
        string? systemInstruction = null,
        CancellationToken cancellationToken = default)
    {
        var messages = ChatClientMessageMapper.ToChatMessages(history, settings.MaxHistoryMessages);
        if (messages.Count == 0)
            throw new ArgumentException("אין הודעות לשליחה.", nameof(history));

        var chatClient = await chatClientFactory.GetChatClientAsync();
        var options = ChatOptionsFactory.Create(settings, systemInstruction, tools);

        var response = await chatClient.GetResponseAsync(messages, options, cancellationToken);
        return response.Text ?? string.Empty;
    }
}
