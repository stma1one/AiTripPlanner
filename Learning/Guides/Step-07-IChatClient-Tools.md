# מדריך 7 · כלים (Tools / Function Calling) עם `Microsoft.Extensions.AI`

**דרך עבודה:** `AsBuilder().UseFunctionInvocation().Build()` + `AIFunctionFactory.Create(...)` + `ChatOptions.Tools`.

## המטרה והזרימה

**מה המשתמש מקבל בסוף השלב?**
מודל ה-AI מקבל **כלים אמיתיים מהקוד שלנו** (פונקציות C#) — במקום לנחש את השעה הנוכחית, לחשב ממוצע ציונים בראש, או להמציא מידע שלא קיים אצלו, המודל יכול לבקש מהאפליקציה להריץ פונקציית C# מדויקת ולהשתמש בתוצאה שלה בתשובה!

**איך הזרימה עובדת (צעד אחר צעד)?**
1. המשתמש שואל שאלה שדורשת מידע או חישוב (למשל `"מה השעה עכשיו?"` או `"מה הממוצע של 80, 92, 100?"`).
2. האפליקציה שולחת את השאלה ל-`IChatClient` יחד עם רשימת הכלים הזמינים ב-`ChatOptions.Tools` (שם הפונקציה, תיאור בעברית/אנגלית והפרמטרים שלה).
3. המודל מזהה שהוא צריך כלי, ומחזיר בקשת הפעלה (Tool Call) במקום לנחש תשובה.
4. השכבה **`UseFunctionInvocation()`** (של `Microsoft.Extensions.AI`) מריצה אוטומטית את פונקציית ה-C# שלנו ושולחת את התוצאה חזרה למודל.
5. המודל מנסח תשובה סופית מדויקת בעברית ומחזיר אותה למסך — **בלי לשנות שורה באף ViewModel!**

**מה בונים בפועל בשלב הזה?**
- מחלקת כלים ב-C#: `Services/SchoolTools.cs` (עם `[Description(...)]`).
- חיבור שכבת הכלים ב-`GeminiChatClientFactory` (`.AsBuilder().UseFunctionInvocation().Build()`).
- העברת `IEnumerable<AITool>` אל `ChatOptionsFactory` / השירותים ורישום הכלים ב-DI (`AddAiServices`).

---

## 1. כתיבת כלים (Tools) ב-C# — `SchoolTools`

### לפני הקוד: איך המודל יודע מתי להפעיל פונקציה שלנו?
המודל **לא** קורא את גוף הפונקציה — הוא קורא את **שם המתודה**, את **שמות הפרמטרים וטיפוסיהם**, ובעיקר את התכונה **`[Description("...")]`**!
ככל שהתיאור ב-`[Description]` ברור יותר, כך המודל בוחר בכלי הנכון בדיוק גבוה יותר.

### הקוד: `Services/SchoolTools.cs`

```csharp
using System.ComponentModel;

namespace MauiAiApp.Services;

/// <summary>
/// פונקציות C# שהמודל יכול לבקש להפעיל בזמן ריצה (Function Calling / Tools).
/// </summary>
public class SchoolTools
{
    [Description("מחזיר את התאריך והשעה הנוכחיים במכשיר המשתמש.")]
    public string GetCurrentTime()
    {
        return DateTime.Now.ToString("dd/MM/yyyy HH:mm");
    }

    [Description("מחשב ממוצע מדויק של רשימת ציונים.")]
    public double CalculateAverage(
        [Description("רשימת הציונים לחישוב הממוצע")] double[] grades)
    {
        if (grades is null || grades.Length == 0)
            return 0;

        return Math.Round(grades.Average(), 2);
    }
}
```

---

## 2. חיבור `UseFunctionInvocation()` ב-`GeminiChatClientFactory`

### לפני הקוד: מה זה Pipeline (`.AsBuilder().UseFunctionInvocation().Build()`)?
אחד היתרונות הגדולים של `Microsoft.Extensions.AI` הוא דפוס ה-**Builder / Pipeline**:
עוטפים את ה-`IChatClient` בשכבות (בדומה ל-Middleware בשרת):
- `sdkClient.AsIChatClient(settings.Model)` — המתאם של Gemini.
- `.AsBuilder()` — פותח צינור להוספת שכבות.
- `.UseFunctionInvocation()` — מוסיף שכבה שמטפלת בלולאת הכלים אוטומטית (קולטת בקשת כלי מהמודל → מריצה את פונקציית ה-C# → מחזירה את התוצאה למודל).
- `.Build()` — מחזיר `IChatClient` מוכן!

### עדכון ב-`Services/GeminiChatClientFactory.cs`

```csharp
sdkClient = new Client(apiKey: apiKey);
chatClient = sdkClient
    .AsIChatClient(settings.Model)
    .AsBuilder()
    .UseFunctionInvocation()
    .Build();
```

---

## 3. העברת הכלים דרך `ChatOptions.Tools` ורישום ב-DI

### לפני הקוד: איך הופכים מתודת C# ל-`AITool`?
המחלקה **`AIFunctionFactory.Create(...)`** (מתוך `Microsoft.Extensions.AI`) סורקת אוטומטית את המתודה ואת תכונות ה-`[Description]` שלה, ויוצרת ממנה `AITool` שכל ספק (Gemini, OpenAI, Claude) מבין!

### רישום ב-`Configuration/AiServiceCollectionExtensions.cs`

```csharp
using Microsoft.Extensions.AI;
```

בתוך `AddAiServices(...)`:
```csharp
var schoolTools = new SchoolTools();
services.AddSingleton(schoolTools);
services.AddSingleton<AITool>(AIFunctionFactory.Create(schoolTools.GetCurrentTime));
services.AddSingleton<AITool>(AIFunctionFactory.Create(schoolTools.CalculateAverage));
```

וב-`ChatOptionsFactory.Create(...)` מוסיפים פרמטר אופציונלי `IEnumerable<AITool>? tools = null`:
```csharp
if (tools is not null)
{
    var toolList = tools.ToList();
    if (toolList.Count > 0)
        options.Tools = toolList;
}
```

כך כל שירות (`ChatClientTextService`, `ChatClientChatService`, `ChatClientStreamingService`) מקבל `IEnumerable<AITool> tools` בבנאי דרך DI ומעביר אותו ל-`ChatOptionsFactory.Create(settings, tools: tools)`.

## שאלות בקרה לחשיבה
1. למה חשוב להוסיף `[Description("...")]` מעל כל פונקציית כלי ומעל הפרמטרים שלה?
2. מה עושה `.UseFunctionInvocation()` מאחורי הקלעים, ומה היה קורה אם היינו שוכחים להוסיף אותו?
3. למה הפונקציות ב-`SchoolTools` קלות מאוד לבדיקת יחידה ב-`xunit.v3`?
