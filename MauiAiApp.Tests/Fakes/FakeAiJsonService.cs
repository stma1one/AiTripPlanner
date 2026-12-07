using System.Text.Json;
using MauiAiApp.Services;

namespace MauiAiApp.Tests.Fakes;

public class FakeAiJsonService : IAiJsonService
{
    public string NextJson { get; set; } = """
    {
      "destination": "רומא",
      "activities": [
        { "time": "09:00", "place": "הקולוסיאום", "description": "סיור בוקר באמפיתיאטרון העתיק.", "estimatedCostUsd": 25 },
        { "time": "13:00", "place": "טרסטוורה", "description": "ארוחת צהריים איטלקית אותנטית.", "estimatedCostUsd": 20 }
      ]
    }
    """;

    public Task<string> GetJsonAsync(
        string prompt,
        JsonElement schema,
        string schemaName = "response",
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(NextJson);
    }
}
