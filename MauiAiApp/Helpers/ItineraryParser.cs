using System.Text.Json;
using MauiAiApp.Models;

namespace MauiAiApp.Services;

public static class ItineraryParser
{
    public static TripItinerary Parse(string rawJson)
    {
        if (string.IsNullOrWhiteSpace(rawJson))
            throw new FormatException("התקבלה תשובה ריקה מהמודל.");

        TripItinerary? itinerary;
        try
        {
            itinerary = JsonSerializer.Deserialize<TripItinerary>(rawJson);
        }
        catch (JsonException)
        {
            throw new FormatException("ה-JSON שחזר מהמודל אינו תקין.");
        }

        if (itinerary is null || string.IsNullOrWhiteSpace(itinerary.Destination) || itinerary.Activities.Count == 0)
            throw new FormatException("המסלול שהוחזר אינו כולל יעד או פעילויות.");

        foreach (var activity in itinerary.Activities)
        {
            if (string.IsNullOrWhiteSpace(activity.Time) || string.IsNullOrWhiteSpace(activity.Place) || activity.EstimatedCostUsd < 0)
                throw new FormatException("אחת הפעילויות במסלול אינה תקינה.");
        }

        return itinerary;
    }
}
