# מדריך 4 · צ'אט רב-תורי וכלי טיולים (`TripChatPage` + `TravelTools`)

**Branch:** `step-04-chat-and-tools` · **ממשיך מ:** `step-03-ask-and-streaming`
**דרך עבודה:** `IChatClient.GetResponseAsync(messages, options)` + `.AsBuilder().UseFunctionInvocation().Build()` + `AIFunctionFactory.Create`.

## המטרה והזרימה

**מה המשתמש מקבל בסוף השלב?**
מסך **"צ'אט וכלים" (`TripChatPage`)** שבו אפשר לנהל שיחה רציפה עם מדריך הטיולים, וגם לשאול שאלות חישוביות (למשל *"כמה זה 150 EUR בשקלים?"* או *"חשב תקציב ל-5 ימים ל-2 מטיילים ב-400 ש"ח ליום"*) — והמודל מפעיל פונקציות C# אמיתיות שלנו במקום לנחש!

![צילום מסך חי של TripChatPage בסוף השלב](../Images/TripChatPage-live.png)

**איך הזרימה עובדת (צעד אחר צעד)?**
1. המשתמש שולח הודעה ב-`TripChatPage`; `TripChatViewModel` מוסיף אותה ל-`ObservableCollection<ChatMessage>`.
2. `ChatClientChatService` ממיר את ההיסטוריה ל-`Microsoft.Extensions.AI.ChatMessage` (`ChatRole.User` / `ChatRole.Assistant`) דרך `ChatClientMessageMapper`, ומצרף ל-`ChatOptions.Tools` את רשימת הכלים מ-`TravelTools`.
3. `GeminiChatClientFactory` עוטף את הלקוח ב-`.AsBuilder().UseFunctionInvocation().Build()`.
4. אם המודל מבקש להפעיל כלי (למשל `ConvertToShekels(150, "EUR")`), שכבת `UseFunctionInvocation()` מריצה את הפונקציה ב-C#, מחזירה למודל את התוצאה המדויקת, והמודל מנסח תשובה סופית שמוצגת בצ'אט.

**מה בונים בפועל בשלב הזה?**
- `Models/MessageRole.cs`, `Models/ChatMessage.cs`, `Helpers/ChatClientMessageMapper.cs`.
- `Services/TravelTools.cs`, `Services/IAiChatService.cs`, `Services/ChatClientChatService.cs`.
- `ViewModels/TripChatViewModel.cs`, `Views/TripChatPage.xaml` + בדיקות `Step04/TripChatAndToolsTests.cs`.

---

## 1. `TravelTools` — פונקציות C# שהמודל מפעיל בזמן ריצה

### לפני הקוד: איך המודל יודע מתי לבחור איזה כלי?
המודל קורא את שם המתודה, שמות הפרמטרים ובעיקר את התכונה **`[Description("...")]`**. ככל שהתיאור ברור יותר, המודל בוחר בכלי הנכון בצורה מדויקת יותר.

```csharp
using System.ComponentModel;

namespace MauiAiApp.Services;

public class TravelTools
{
    private static readonly Dictionary<string, double> RatesToIls = new(StringComparer.OrdinalIgnoreCase)
    {
        ["USD"] = 3.70, ["EUR"] = 4.00, ["GBP"] = 4.70, ["JPY"] = 0.024
    };

    [Description("ממיר סכום במטבע זר (USD, EUR, GBP, JPY) לשקלים חדשים (ILS).")]
    public string ConvertToShekels(
        [Description("הסכום במטבע הזר")] double amount,
        [Description("קוד המטבע, למשל USD, EUR, GBP או JPY")] string currencyCode)
    {
        if (amount < 0) return "הסכום חייב להיות חיובי.";
        if (!RatesToIls.TryGetValue(currencyCode.Trim(), out double rate))
            return $"המטבע '{currencyCode}' אינו נתמך.";
        return $"{amount:0.##} {currencyCode.ToUpperInvariant()} = {Math.Round(amount * rate, 2):0.##} ₪";
    }

    [Description("מחשב תקציב כולל משוער לטיול לפי מספר ימים, תקציב יומי ומספר מטיילים.")]
    public double CalculateTripBudget(int days, double dailyBudgetPerPersonIls, int travelers = 1) =>
        days <= 0 || dailyBudgetPerPersonIls < 0 || travelers <= 0
            ? 0
            : Math.Round(days * dailyBudgetPerPersonIls * travelers, 2);
}
```

### חיבור הכלים ב-`MauiProgram.cs` וב-`GeminiChatClientFactory.cs`
ב-`GeminiChatClientFactory`:
```csharp
chatClient = sdkClient
    .AsIChatClient(settings.Model)
    .AsBuilder()
    .UseFunctionInvocation()
    .Build();
```
ב-`MauiProgram.cs`:
```csharp
var travelTools = new TravelTools();
builder.Services.AddSingleton(travelTools);
builder.Services.AddSingleton<AITool>(AIFunctionFactory.Create(travelTools.ConvertToShekels));
builder.Services.AddSingleton<AITool>(AIFunctionFactory.Create(travelTools.CalculateTripBudget));
builder.Services.AddSingleton<AITool>(AIFunctionFactory.Create(travelTools.GetCurrentLocalTime));
```

### תצוגת המסך (`TripChatPage`) — צילום מסך חי מאמולטור Android
![צילום מסך חי של TripChatPage מאמולטור Android](../Images/TripChatPage-live.png)

## שאלות בקרה
1. למה שולחים את כל `Messages` בכל קריאה לצ'אט (מוגבל ב-`MaxHistoryMessages`)?
2. מה התפקיד של `.UseFunctionInvocation()` ב-`GeminiChatClientFactory`?
