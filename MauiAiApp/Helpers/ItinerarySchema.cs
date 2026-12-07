using System.Text.Json;
using System.Text.Json.Nodes;

namespace MauiAiApp.Services;

public static class ItinerarySchema
{
    public static JsonElement Create(int activityCount)
    {
        if (activityCount < 1 || activityCount > 8)
            throw new ArgumentOutOfRangeException(nameof(activityCount), "בין 1 ל-8 פעילויות.");

        var schemaNode = new JsonObject
        {
            ["type"] = "object",
            ["properties"] = new JsonObject
            {
                ["destination"] = new JsonObject { ["type"] = "string" },
                ["activities"] = new JsonObject
                {
                    ["type"] = "array",
                    ["minItems"] = activityCount,
                    ["maxItems"] = activityCount,
                    ["items"] = new JsonObject
                    {
                        ["type"] = "object",
                        ["properties"] = new JsonObject
                        {
                            ["time"] = new JsonObject { ["type"] = "string" },
                            ["place"] = new JsonObject { ["type"] = "string" },
                            ["description"] = new JsonObject { ["type"] = "string" },
                            ["estimatedCostUsd"] = new JsonObject { ["type"] = "number", ["minimum"] = 0 }
                        },
                        ["required"] = new JsonArray("time", "place", "description", "estimatedCostUsd")
                    }
                }
            },
            ["required"] = new JsonArray("destination", "activities")
        };

        return JsonSerializer.SerializeToElement(schemaNode);
    }
}
