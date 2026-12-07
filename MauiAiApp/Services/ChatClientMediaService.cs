using MauiAiApp.Configuration;
using MauiAiApp.Models;
using Microsoft.Extensions.AI;
using AiChatMessage = Microsoft.Extensions.AI.ChatMessage;
using AiChatRole = Microsoft.Extensions.AI.ChatRole;

namespace MauiAiApp.Services;

/// <summary>
/// ניתוח מולטימודאלי (תמונה, קול או וידאו) דרך DataContent של Microsoft.Extensions.AI.
/// </summary>
public class ChatClientMediaService : IAiMediaService
{
    private readonly IChatClientFactory chatClientFactory;
    private readonly AiSettings settings;

    public ChatClientMediaService(IChatClientFactory chatClientFactory, AiSettings settings)
    {
        this.chatClientFactory = chatClientFactory;
        this.settings = settings;
    }

    public async Task<string> AnalyzeMediaAsync(
        string prompt,
        MediaAttachment media,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prompt))
            throw new ArgumentException("יש להזין הנחיה לניתוח המדיה.", nameof(prompt));
        ArgumentNullException.ThrowIfNull(media);
        if (media.Bytes.Length == 0)
            throw new ArgumentException("קובץ המדיה ריק.", nameof(media));

        var chatClient = await chatClientFactory.GetChatClientAsync();
        var options = ChatOptionsFactory.Create(settings);

        var message = new AiChatMessage(
            AiChatRole.User,
            new AIContent[]
            {
                new TextContent(prompt),
                new DataContent(media.Bytes, media.MimeType)
            });

        var response = await chatClient.GetResponseAsync(new[] { message }, options, cancellationToken);
        return response.Text ?? string.Empty;
    }
}
