using MauiAiApp.Models;
using AiChatMessage = Microsoft.Extensions.AI.ChatMessage;
using AiChatRole = Microsoft.Extensions.AI.ChatRole;

namespace MauiAiApp.Services;

public static class ChatClientMessageMapper
{
    public static List<AiChatMessage> ToChatMessages(IEnumerable<ChatMessage> history, int maxMessages)
    {
        if (maxMessages < 1)
            throw new ArgumentOutOfRangeException(nameof(maxMessages));

        return history
            .Where(m => !string.IsNullOrWhiteSpace(m.Text))
            .TakeLast(maxMessages)
            .Select(m => new AiChatMessage(
                m.Role == MessageRole.User ? AiChatRole.User : AiChatRole.Assistant,
                m.Text))
            .ToList();
    }
}
