using System.Net;

namespace MauiAiApp.Services;

public static class AiErrors
{
    public static string ToFriendlyMessage(Exception exception)
    {
        return exception switch
        {
            MissingApiKeyException => "לא הוגדר מפתח API. עברו ללשונית ההגדרות ושמרו מפתח.",
            OperationCanceledException => "הפעולה בוטלה.",
            HttpRequestException httpEx => FormatHttpError(httpEx),
            ArgumentException => exception.Message,
            FormatException => exception.Message,
            _ => $"משהו השתבש בפנייה ל-AI: {exception.Message}"
        };
    }

    private static string FormatHttpError(HttpRequestException httpEx)
    {
        return httpEx.StatusCode switch
        {
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden =>
                "מפתח ה-API אינו תקין או שאין לו הרשאה (401/403). בדקו את המפתח במסך ההגדרות.",
            HttpStatusCode.TooManyRequests =>
                "חרגת ממכסת הקריאות החינמית (429). המתינו דקה ונסו שוב.",
            HttpStatusCode.NotFound =>
                "המודל שנבחר לא נמצא (404). בדקו את שם המודל ב-AiSettings.",
            HttpStatusCode.BadRequest =>
                $"הבקשה נדחתה ע\"י שרת ה-AI (400): {httpEx.Message}",
            HttpStatusCode code =>
                $"שגיאת שרת AI ({(int)code}): {httpEx.Message}",
            null =>
                $"אין חיבור לאינטרנט או ששרת ה-AI אינו זמין כרגע ({httpEx.Message})."
        };
    }
}
