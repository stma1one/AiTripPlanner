namespace MauiAiApp.Configuration;

/// <summary>
/// ספק ה-AI הנבחר באפליקציה. כל הספקים מתחברים לאותו ממשק IChatClient.
/// </summary>
public enum AiProvider
{
    Gemini,
    OpenAI,
    Claude,
    Ollama
}
