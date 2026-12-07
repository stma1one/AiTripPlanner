using Microsoft.Extensions.AI;

namespace MauiAiApp.Configuration;

/// <summary>
/// מתרגמת את AiSettings לאובייקט ChatOptions האחיד של Microsoft.Extensions.AI.
/// עובד באופן זהה מול Gemini, OpenAI, Claude ו-Ollama.
/// </summary>
public static class ChatOptionsFactory
{
    public static ChatOptions Create(
        AiSettings settings,
        string? systemInstructionOverride = null,
        IEnumerable<AITool>? tools = null)
    {
        ArgumentNullException.ThrowIfNull(settings);

        string instruction = systemInstructionOverride ?? settings.SystemInstruction;

        var options = new ChatOptions
        {
            Temperature = (float)settings.Temperature,
            MaxOutputTokens = settings.MaxOutputTokens
        };

        if (!string.IsNullOrWhiteSpace(instruction))
            options.Instructions = instruction;

        if (tools is not null)
        {
            var toolList = tools.ToList();
            if (toolList.Count > 0)
                options.Tools = toolList;
        }

        return options;
    }
}
