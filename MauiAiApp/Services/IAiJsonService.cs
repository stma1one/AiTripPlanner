using System.Text.Json;

namespace MauiAiApp.Services;

public interface IAiJsonService
{
    Task<string> GetJsonAsync(
        string prompt,
        JsonElement schema,
        string schemaName = "response",
        CancellationToken cancellationToken = default);
}
