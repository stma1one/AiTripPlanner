using System.ComponentModel;

namespace MauiAiApp.Services;

/// <summary>
/// כלי טיולים ב-C# שהמודל יכול להפעיל בזמן ריצה (Function Calling / Tools).
/// </summary>
public class TravelTools
{
    private static readonly Dictionary<string, double> RatesToIls = new(StringComparer.OrdinalIgnoreCase)
    {
        ["USD"] = 3.70,
        ["EUR"] = 4.00,
        ["GBP"] = 4.70,
        ["JPY"] = 0.024
    };

    [Description("ממיר סכום במטבע זר (USD, EUR, GBP, JPY) לשקלים חדשים (ILS).")]
    public string ConvertToShekels(
        [Description("הסכום במטבע הזר")] double amount,
        [Description("קוד המטבע, למשל USD, EUR, GBP או JPY")] string currencyCode)
    {
        if (amount < 0)
            return "הסכום חייב להיות חיובי.";

        if (!RatesToIls.TryGetValue(currencyCode.Trim(), out double rate))
            return $"המטבע '{currencyCode}' אינו נתמך. מטבעות נתמכים: USD, EUR, GBP, JPY.";

        double shekels = Math.Round(amount * rate, 2);
        return $"{amount:0.##} {currencyCode.ToUpperInvariant()} = {shekels:0.##} ₪ (לפי שער משוער {rate})";
    }

    [Description("מחשב תקציב כולל משוער לטיול לפי מספר ימים, תקציב יומי ומספר מטיילים.")]
    public double CalculateTripBudget(
        [Description("מספר ימי הטיול")] int days,
        [Description("תקציב יומי ממוצע למטייל בשקלים")] double dailyBudgetPerPersonIls,
        [Description("מספר המטיילים")] int travelers = 1)
    {
        if (days <= 0 || dailyBudgetPerPersonIls < 0 || travelers <= 0)
            return 0;

        return Math.Round(days * dailyBudgetPerPersonIls * travelers, 2);
    }

    [Description("מחזיר את השעה הנוכחית המקומית של המשתמש.")]
    public string GetCurrentLocalTime()
    {
        return DateTime.Now.ToString("dd/MM/yyyy HH:mm");
    }
}
