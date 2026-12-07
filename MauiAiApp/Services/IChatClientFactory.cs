using Microsoft.Extensions.AI;

namespace MauiAiApp.Services;

/// <summary>
/// יוצר IChatClient מוכן לעבודה (עבור Gemini, OpenAI, Claude או Ollama).
/// </summary>
public interface IChatClientFactory
{
    Task<IChatClient> GetChatClientAsync();
}
