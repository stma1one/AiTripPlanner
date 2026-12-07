namespace MauiAiApp.Services;

public class MissingApiKeyException : Exception
{
    public MissingApiKeyException()
        : base("לא נמצא מפתח API. עברו ללשונית ההגדרות ושמרו מפתח.")
    {
    }
}
