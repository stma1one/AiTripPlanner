#if STEP06
using System.Text.Json.Nodes;
using MauiAiApp.Services;

namespace MauiAiApp.Tests.Fakes;

public class FakeAiJsonService : IAiJsonService
{
    public string Json { get; set; } = "{}";
    public string? LastPrompt { get; private set; }
    public JsonNode? LastSchema { get; private set; }

    public Task<string> GetJsonAsync(string prompt, JsonNode schema, CancellationToken cancellationToken = default)
    {
        LastPrompt = prompt;
        LastSchema = schema;
        return Task.FromResult(Json);
    }
}
#endif
