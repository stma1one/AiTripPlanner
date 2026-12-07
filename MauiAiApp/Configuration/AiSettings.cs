namespace MauiAiApp.Configuration;

/// <summary>
/// כל הגדרות ה-AI של TripPlanner AI במקום אחד (ללא מפתח API — המפתח נשמר בנפרד ב-SecureStorage).
/// </summary>
public class AiSettings
{
    /// <summary>כינוי אמיתי ורשמי של Google המצביע תמיד על מודל Flash עדכני.</summary>
    public const string DefaultModel = "gemini-flash-latest";

    public AiProvider Provider { get; set; } = AiProvider.Gemini;

    public string Model { get; set; } = DefaultModel;

    public double Temperature { get; set; } = 0.7;

    public int MaxOutputTokens { get; set; } = 1024;

    public string SystemInstruction { get; set; } =
        "את/ה מדריך/ת טיולים חכם/ה וידידותי/ת (TripPlanner AI). ענה/י בעברית ברורה, מעשית וקצרה.";

    public int MaxHistoryMessages { get; set; } = 20;

    public string? Validate()
    {
        if (string.IsNullOrWhiteSpace(Model))
            return "חובה לבחור מודל.";
        if (Temperature < 0 || Temperature > 2)
            return "Temperature חייב להיות בין 0 ל-2.";
        if (MaxOutputTokens <= 0)
            return "MaxOutputTokens חייב להיות גדול מ-0.";
        if (MaxHistoryMessages < 2)
            return "MaxHistoryMessages חייב להיות לפחות 2.";
        return null;
    }

    public bool IsValid => Validate() is null;
}
