using Google.GenAI;
using Google.GenAI.Types;
using MauiAiApp.Configuration;
using Microsoft.Extensions.AI;

namespace MauiAiApp.Services;

/// <summary>
/// המחלקה היחידה בפרויקט שמייבאת את Google.GenAI ומחברת את Gemini לממשק האחיד IChatClient.
/// </summary>
public class GeminiChatClientFactory : IChatClientFactory
{
    private readonly IApiKeyService apiKeyService;
    private readonly AiSettings settings;
    private Client? sdkClient;
    private IChatClient? chatClient;
    private string? cachedKey;

    public GeminiChatClientFactory(IApiKeyService apiKeyService, AiSettings settings)
    {
        this.apiKeyService = apiKeyService;
        this.settings = settings;
    }

    public async Task<IChatClient> GetChatClientAsync()
    {
        string? apiKey = await apiKeyService.GetKeyAsync();
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new MissingApiKeyException();

        if (chatClient is null || cachedKey != apiKey)
        {
            chatClient?.Dispose();
            sdkClient?.Dispose();

            sdkClient = new Client(
                apiKey: apiKey,
                httpOptions: new HttpOptions { ApiVersion = "v1beta" });
            chatClient = sdkClient
                .AsIChatClient(settings.Model)
                .AsBuilder()
                .UseFunctionInvocation()
                .Build();
            cachedKey = apiKey;
        }

        return chatClient;
    }
}
