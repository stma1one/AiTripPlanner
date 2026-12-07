using System.Text.Json;
using MauiAiApp.Configuration;
using Microsoft.Extensions.AI;

namespace MauiAiApp.Services;

public class ChatClientJsonService : IAiJsonService
{
    private readonly IChatClientFactory chatClientFactory;
    private readonly AiSettings settings;

    public ChatClientJsonService(IChatClientFactory chatClientFactory, AiSettings settings)
    {
        this.chatClientFactory = chatClientFactory;
        this.settings = settings;
    }

    public async Task<string> GetJsonAsync(
        string prompt,
        JsonElement schema,
        string schemaName = "response",
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prompt))
            throw new ArgumentException("הבקשה ריקה.", nameof(prompt));

        var chatClient = await chatClientFactory.GetChatClientAsync();
        var options = ChatOptionsFactory.Create(settings);
        options.ResponseFormat = ChatResponseFormat.ForJsonSchema(schema, schemaName);

        var response = await chatClient.GetResponseAsync(prompt, options, cancellationToken);
        return response.Text ?? string.Empty;
    }
}
