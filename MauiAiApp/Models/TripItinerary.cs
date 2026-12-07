using System.Text.Json.Serialization;

namespace MauiAiApp.Models;

public class TripItinerary
{
    [JsonPropertyName("destination")]
    public string Destination { get; set; } = string.Empty;

    [JsonPropertyName("activities")]
    public List<ItineraryActivity> Activities { get; set; } = new();
}
