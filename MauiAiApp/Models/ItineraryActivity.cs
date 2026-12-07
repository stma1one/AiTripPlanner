using System.Text.Json.Serialization;

namespace MauiAiApp.Models;

public class ItineraryActivity
{
    [JsonPropertyName("time")]
    public string Time { get; set; } = string.Empty;

    [JsonPropertyName("place")]
    public string Place { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("estimatedCostUsd")]
    public double EstimatedCostUsd { get; set; }

    [JsonIgnore]
    public string SummaryLine => $"{Time} · {Place} (~${EstimatedCostUsd:0})";
}
