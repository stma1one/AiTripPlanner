namespace MauiAiApp.Services;

public static class AiErrors
{
    public static string ToFriendlyMessage(Exception exception)
    {
        return exception switch
        {
            MissingApiKeyException => "לא הוגדר מפתח API. עברו ללשונית ההגדרות ושמרו מפתח.",
            OperationCanceledException => "הפעולה בוטלה.",
            HttpRequestException => "אין חיבור לאינטרנט או ששרת ה-AI אינו זמין כרגע.",
            ArgumentException => exception.Message,
            FormatException => exception.Message,
            _ => $"משהו השתבש בפנייה ל-AI: {exception.Message}"
        };
    }
}
