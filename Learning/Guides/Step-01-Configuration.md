# מדריך 1 · מבוא ל-Microsoft.Extensions.AI, קונפיגורציה (`AiSettings`), וחיבור Gemini ב-DI

## המטרה והזרימה

**מה מקבלים בסוף השלב?**
הבנה ברורה של ספריית **`Microsoft.Extensions.AI`** והתבנית האחידה שלה (`IChatClient`), התקנת החבילות הנדרשות (`Microsoft.Extensions.AI` + `Google.GenAI`), ותשתית הגדרות מסודרת (`AiSettings` + `ChatOptionsFactory`) רשומה ב-Dependency Injection.

**איך הזרימה עובדת (צעד אחר צעד)?**
1. האפליקציה שלנו מדברת תמיד מול ממשק סטנדרטי אחד של ‎.NET — **`IChatClient`** (מתוך `Microsoft.Extensions.AI`) — ולא ישירות מול מחלקות פנימיות של ספק מסוים.
2. הספק בפועל (אצלנו **Google Gemini** דרך `Google.GenAI`, או בהמשך OpenAI / Claude / Ollama) מתחבר לממשק הזה באמצעות מתאם אחד: **`.AsIChatClient(...)`**.
3. בעליית האפליקציה, `MauiProgram.cs` קורא ל-`builder.Services.AddAiServices(...)` שמגדיר את `AiSettings`, בודק תקינות (`Validate()`), ורושם אותו ב-DI.
4. בכל שלב עתידי, שירותי ה-AI יתרגמו את `AiSettings` לאובייקט האחיד **`ChatOptions`** באמצעות `ChatOptionsFactory`.

**מה בונים בפועל בשלב הזה?**
- מתקינים שתי חבילות NuGet: **`Microsoft.Extensions.AI`** (שכבת ההפשטה האחידה) ו-**`Google.GenAI`** (הספק של Google Gemini).
- יוצרים את `AiSettings`, את `ChatOptionsFactory` (לתרגום ל-`ChatOptions`), ואת שיטת הרישום `AddAiServices()`.

> זה שלב תשתית וקונפיגורציה בלבד, ולכן **אין בו משימת יישום**.

## 0. מהי `Microsoft.Extensions.AI` ולמה עובדים איתה מההתחלה?

בעולם ה-AI יש הרבה ספקים שונים: **Google Gemini**, **OpenAI (ChatGPT)**, **Anthropic Claude**, ומודלים מקומיים כמו **Ollama**. לכל ספק יש SDK משלו עם שמות מחלקות ומתודות שונים לגמרי.
בלי שכבת הפשטה, אם תלמיד ירצה להחליף מ-Gemini ל-OpenAI או ל-Claude — הוא יצטרך לשכתב כמעט את כל הקוד של שירותי ה-AI.

**`Microsoft.Extensions.AI`** היא הספרייה הרשמית של מיקרוסופט ל-‎.NET שפותרת בדיוק את הבעיה הזו — כמו ש-`ILogger` מאחד עבודה מול לוגים, **`IChatClient`** מאחד עבודה מול כל מודלי השפה:

- **חשוב להבין:** `Microsoft.Extensions.AI` **אינה מכילה בתוכה** את ה-SDK של Gemini, OpenAI או Claude! היא מספקת את **הממשק האחיד (`IChatClient`)**, את אובייקטי ההגדרות וההודעות האחידים (`ChatOptions`, `ChatMessage`, `ChatRole`), ואת שכבת ה-Pipeline (`AsBuilder().UseFunctionInvocation()`).
- כדי לדבר בפועל עם **Gemini**, מתקינים **גם** את `Google.GenAI` (ה-SDK הרשמי של Google), שמממש את מתודת ההרחבה `.AsIChatClient(model)` ומתחבר ישירות לתוך `Microsoft.Extensions.AI`.

```text
           ┌──────────────────────────────────────────────────────────┐
           │     האפליקציה שלנו (Ask, Chat, Streaming, JSON, Tools)    │
           │          מדברת רק עם הממשק האחיד: IChatClient             │
           └────────────────────────────┬─────────────────────────────┘
                                        │  .AsIChatClient(...)
           ┌────────────────────────────┼─────────────────────────────┐
           ▼                            ▼                             ▼
     Google.GenAI              OpenAI + M.E.AI.OpenAI             Anthropic
   (Google Gemini)               (GPT / ChatGPT)                   (Claude)
```

בזכות התבנית האחידה הזו, **כל** השלבים שנבנה בפרויקט (שאלה, צ'אט, Streaming, JSON מובנה וכלים) יעבדו מול אותו ממשק `IChatClient` — ובמדריך 8 נראה איך להחליף ספק ל-OpenAI או ל-Claude בשינוי של קובץ Factory אחד בלבד!

## 1. התקנת החבילות

בטרמינל בתוך תיקיית `MauiAiApp` (או דרך NuGet Package Manager):

```bash
cd MauiAiApp
dotnet add package Microsoft.Extensions.AI
dotnet add package Google.GenAI
```

- **`Microsoft.Extensions.AI`** — מספקת את `IChatClient`, `ChatOptions`, `ChatMessage`, `ChatResponseFormat` ואת `UseFunctionInvocation()` (לכלים).
- **`Google.GenAI`** — ה-SDK הרשמי של Google ל-Gemini ב-‎.NET, כולל התמיכה המובנית ב-`.AsIChatClient(model)`.

> שימו לב: תמיד מתקינים דרך `dotnet add package` כדי לקבל את הגרסה היציבה (Stable) העדכנית ביותר מ-NuGet.org.

## 2. המחלקה `AiSettings` — כל הגדרות ה-AI במקום אחד

### מבוא: מה המטרה של `AiSettings`?
כשאפליקציה פונה למודל שפה (כמו Gemini), היא לא שולחת רק את השאלה של המשתמש — היא גם צריכה להגיד ל-API **איזה מודל להפעיל**, **איך לענות** (באיזו שפה, סגנון ותפקיד), **כמה יצירתי להיות**, ו**כמה ארוכה התשובה יכולה להיות**.

המטרה של המחלקה `AiSettings` היא לרכז את **כל ההגדרות האלה במקום אחד מסודר**:
- במקום לכתוב שם מודל או אורך תשובה ב-10 קבצים שונים, מגדירים פעם אחת ב-`AiSettings`.
- אפשר לבדוק שההגדרות הגיוניות (`Validate()`) כבר כשהאפליקציה עולה, ולא לגלות שגיאה רק כשהמשתמש לוחץ "שלח".
- שימו לב: `AiSettings` מכילה רק **הגדרות התנהגות** — **אין בה את מפתח ה-API!** המפתח הוא סוד אישי ונשמר בנפרד ב-`SecureStorage` (שלב 2).

### ההגדרות ב-`AiSettings` (מה כל הגדרה עושה — לפני שכותבים קוד)

1. **`Model` (ברירת מחדל: `"gemini-flash-latest"`) — איזה מודל של Gemini יופעל**
   - **חשוב:** `"gemini-flash-latest"` הוא **ערך אמיתי ותקין של Google API**, **לא** שומר מקום שצריך להחליף!
   - זהו כינוי רשמי (Alias) של Google שתמיד מצביע על גרסת ה-Flash העדכנית והמהירה (שמתאימה מאוד למסלול החינמי ולאפליקציות מובייל).
   - בפרויקט אמיתי שמעלים לחנות, מקובל לקבע גרסה מפורשת כמו `"gemini-2.5-flash"` כדי שהתנהגות האפליקציה לא תשתנה בהפתעה כשיוצאת גרסה חדשה. רשימת המודלים המלאה: https://ai.google.dev/gemini-api/docs/models

2. **`SystemInstruction` — הוראת המערכת ("האישיות והתפקיד" של העוזר)** *(הגדרה מרכזית!)*
   - זו ההגדרה המשפיעה ביותר על איכות האפליקציה שלכם.
   - `SystemInstruction` נשלחת ל-Gemini **בנוסף** לשאלה של המשתמש, ומגדירה למודל מראש: **מי הוא, באיזו שפה לענות, באיזה סגנון, ומה הגבולות שלו**.
   - דוגמה: אם `SystemInstruction` הוא `"את/ה עוזר/ת לימודי/ת לתלמידי תיכון. ענה/י בעברית, בקצרה ובבהירות."`, והמשתמש שואל `"מה זה רקורסיה?"`, המודל יענה בעברית פשוטה ומתאימה לתיכון — בלי שהמשתמש יצטרך לבקש זאת בכל שאלה מחדש.
   - ההפרדה בין `SystemInstruction` (כללי המשחק של המפתח) לבין ה-`Prompt` (הטקסט של המשתמש) היא עיקרון יסוד בפיתוח אפליקציות AI.

3. **`Temperature` (ברירת מחדל: `0.7`, טווח מותר: `0` עד `2`) — רמת היצירתיות**
   - קובעת עד כמה המודל "מהמר" על מילים מפתיעות או נשאר צמוד לתשובה הצפויה ביותר:
     - **`0.0` – `0.2`:** תשובות מדויקות, עקביות וחוזרות על עצמן (מצוין לסיכומים עובדתיים, קוד או פלט JSON).
     - **`0.7` (ברירת המחדל שלנו):** איזון טוב בין דיוק לניסוח טבעי ונעים להוראה וצ'אט.
     - **`1.2` – `2.0`:** יצירתיות גבוהה מאוד (מתאים לסיפורים או סיעור מוחות, אבל עלול להמציא דברים או לסטות מהנושא).

4. **`MaxOutputTokens` (ברירת מחדל: `1024`) — אורך התשובה המקסימלי**
   - מודלי שפה לא סופרים מילים אלא **טוקנים (Tokens)** — יחידות טקסט (באנגלית טוקן הוא בערך ¾ מילה; בעברית מילה אחת מתפרקת לרוב ל-2–3 טוקנים).
   - הגבלת `MaxOutputTokens` מונעת תשובות אינסופיות, מקצרת את זמן ההמתנה למשתמש, ושומרת על המכסה/עלות של ה-API.

5. **`MaxHistoryMessages` (ברירת מחדל: `20`) — אורך הזיכרון בצ'אט (לשלב 4)**
   - בצ'אט שולחים בכל פעם את היסטוריית השיחה. ההגדרה הזו מגבילה כמה הודעות אחרונות נשלח כדי שהבקשה לא תתנפח בלי סוף.

6. **`Validate()` ו-`IsValid` — בדיקת תקינות**
   - מתודה שבודקת שלא הכנסנו ערך לא חוקי (למשל `Model` ריק או `Temperature = 5`), ומחזירה הודעת שגיאה ברורה בעברית אם משהו לא תקין.

### שלב מעשי: יצירת תיקיית `Configuration` בפרויקט `MauiAiApp`

לפני שיוצרים את המחלקות `AiSettings` ו-`ChatOptionsFactory`, נארגן אותן בתיקייה ייעודית בתוך פרויקט **`MauiAiApp`** (כדי לשמור על הפרדה נקייה בין הגדרות לבין `Models`, `Views`, `ViewModels` ו-`Services`):

- **ב-Visual Studio 2026:** לחיצה ימנית על פרויקט **`MauiAiApp`** ב-Solution Explorer ← **`Add`** ← **`New Folder`** ← הקלידו **`Configuration`**.
- **ב-JetBrains Rider:** לחיצה ימנית על פרויקט **`MauiAiApp`** ← **`Add`** ← **`Directory`** ← הקלידו **`Configuration`**.

לאחר מכן, לחצו לחיצה ימנית על התיקייה **`Configuration`** ← **`Add`** ← **`Class...`** ← צרו קובץ בשם **`AiSettings.cs`**.

### הקוד: `Configuration/AiSettings.cs`

```csharp
namespace MauiAiApp.Configuration;

/// <summary>
/// כל ההגדרות שקשורות לעבודה מול מודל ה-AI - במקום אחד.
/// שימו לב: אין כאן מפתח API! המפתח נשמר בנפרד (שלב 2).
/// </summary>
public class AiSettings
{
    /// <summary>מודל ברירת המחדל. "gemini-flash-latest" הוא כינוי אמיתי של Google למודל Flash עדכני.</summary>
    public const string DefaultModel = "gemini-flash-latest";

    /// <summary>שם המודל ב-Gemini API (למשל gemini-flash-latest או gemini-2.5-flash).</summary>
    public string Model { get; set; } = DefaultModel;

    /// <summary>יצירתיות התשובה: 0 = עקבי וצפוי, 2 = יצירתי מאוד.</summary>
    public double Temperature { get; set; } = 0.7;

    /// <summary>אורך תשובה מקסימלי (בטוקנים).</summary>
    public int MaxOutputTokens { get; set; } = 1024;

    /// <summary>הוראת מערכת: "האישיות" והכללים של מדריך הטיולים. נשלחת עם כל בקשה.</summary>
    public string SystemInstruction { get; set; } =
        "את/ה מדריך/ת טיולים חכם/ה וידידותי/ת (TripPlanner AI). ענה/י בעברית ברורה, מעשית וקצרה.";

    /// <summary>כמה הודעות אחרונות לשמור בהיסטוריית הצ'אט (שלב 4).</summary>
    public int MaxHistoryMessages { get; set; } = 20;

    /// <summary>
    /// בודקת שההגדרות הגיוניות.
    /// מחזירה null כשהכול תקין, אחרת הודעת שגיאה בעברית.
    /// </summary>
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
```

## 3. `ChatOptionsFactory` — תרגום ההגדרות ל-`ChatOptions` האחיד של `Microsoft.Extensions.AI`

### רגע לפני הקוד: מה זה `ChatOptions`?

המחלקה `AiSettings` היא מחלקת ההגדרות **שלנו**.
בזכות `Microsoft.Extensions.AI`, אנחנו **לא** צריכים לבנות מבנים מורכבים וספציפיים ל-Gemini (כמו `GenerateContentConfig`, `Content` ו-`Parts`) — הספרייה נותנת לנו אובייקט הגדרות אחיד ופשוט בשם **`ChatOptions`** שעובד זהה מול Gemini, OpenAI, Claude ו-Ollama:

```text
ChatOptions                    <-- אובייקט ההגדרות האחיד של Microsoft.Extensions.AI
  ├── Instructions             <-- הוראת המערכת (SystemInstruction כמחרוזת רגילה!)
  ├── Temperature              <-- רמת יצירתיות (float)
  ├── MaxOutputTokens          <-- אורך תשובה מקסימלי (int)
  ├── ResponseFormat           <-- פורמט תשובה (למשל JSON Schema בשלב 6)
  └── Tools                    <-- רשימת כלים/פונקציות (בשלב 7)
```

> שימו לב כמה זה נקי: `Instructions` הוא פשוט `string` רגיל, ו-`Google.GenAI` מתרגם אותו מאחורי הקלעים לפורמט הפנימי של Gemini!

**למה שמים את הבנייה הזו במחלקה נפרדת (`ChatOptionsFactory`)?**
כי בכל השלבים הבאים (שאלה, צ'אט, Streaming, JSON וכלים) נצטרך ליצור `ChatOptions` מתוך `AiSettings`. במקום לשכפל את הקוד בכל שירות, כותבים אותו במקום אחד: `ChatOptionsFactory.Create(settings)`.

### הקוד: `Configuration/ChatOptionsFactory.cs`

```csharp
using Microsoft.Extensions.AI;

namespace MauiAiApp.Configuration;

/// <summary>
/// מתרגמת את AiSettings (ההגדרות שלנו) ל-ChatOptions (האובייקט האחיד של Microsoft.Extensions.AI).
/// עובד באופן זהה מול Gemini, OpenAI, Claude ו-Ollama.
/// </summary>
public static class ChatOptionsFactory
{
    public static ChatOptions Create(AiSettings settings, string? systemInstructionOverride = null)
    {
        ArgumentNullException.ThrowIfNull(settings);

        // אם התקבלה הוראת מערכת מקומית (למשל לדמות מסוימת בצ'אט) היא גוברת על ברירת המחדל
        string instruction = systemInstructionOverride ?? settings.SystemInstruction;

        var options = new ChatOptions
        {
            Temperature = (float)settings.Temperature,
            MaxOutputTokens = settings.MaxOutputTokens
        };

        if (!string.IsNullOrWhiteSpace(instruction))
            options.Instructions = instruction;

        return options;
    }
}
```

> הפרמטר האופציונלי `systemInstructionOverride` מאפשר בהמשך למסך מסוים (למשל צ'אט עם "דמות" או מתרגם) לתת למודל הוראת מערכת שונה באופן זמני, בלי לשנות את `AiSettings` של כל האפליקציה.

## 4. רישום ב-Dependency Injection

### מה זה DI, במשפט אחד
במקום שכל מחלקה תיצור לעצמה את מה שהיא צריכה (`new`), היא **מבקשת** את זה בבנאי, ומיכל ה-DI של MAUI מספק.

### Extension Method אחד לכל ה-AI

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MauiAiApp.Configuration;

/// <summary>
/// נקודה אחת שבה רושמים ב-Dependency Injection את כל מה שקשור ל-AI.
/// MauiProgram קורא ל-AddAiServices() בשורה אחת, וכל השאר מרוכז כאן.
/// </summary>
public static class AiServiceCollectionExtensions
{
    public static IServiceCollection AddAiServices(this IServiceCollection services, Action<AiSettings>? configure = null)
    {
        // 1. הגדרות - מופע יחיד לכל האפליקציה (Singleton)
        var settings = new AiSettings();
        configure?.Invoke(settings);

        string? error = settings.Validate();
        if (error is not null)
            throw new InvalidOperationException($"הגדרות AI לא תקינות: {error}");

        services.AddSingleton(settings);

        return services;
    }
}
```

ובקובץ `MauiProgram.cs`:

```csharp
builder.Services.AddAiServices(settings =>
{
    // כאן אפשר לשנות הגדרות בלי לגעת במחלקה עצמה
    settings.Temperature = 0.7;
});
```

### אורך חיים (Lifetime) - איזה לבחור?

| Lifetime | מתי נוצר מופע | מתאים ל |
|---|---|---|
| `AddSingleton` | פעם אחת לכל האפליקציה | הגדרות, Client של AI, שירותים ללא מצב |
| `AddTransient` | בכל בקשה מחדש | Pages ו-ViewModels |
| `AddScoped` | פעם בכל Scope | נדיר ב-MAUI |

`AiSettings` הוא Singleton: יש רק הגדרות אחת לאפליקציה.

### למה לבדוק תקינות בזמן הרישום?
אם מישהו כתב `Temperature = 5`, עדיף שהאפליקציה תיכשל **מיד בעלייה** עם הודעה ברורה, ולא בפעם הראשונה שמשתמש לוחץ על כפתור.

## 5. הרצה
הריצו את האפליקציה. לכאורה לא השתנה כלום - ועדיין "יישום AI" על המסך. זה בסדר: הכנו תשתית.

## 6. בדיקות - אילו Skip למחוק

1. בקובץ `MauiAiApp.Tests/MauiAiApp.Tests.csproj` עדכנו:
   ```xml
   <CompletedStep>1</CompletedStep>
   ```
2. בקובץ `MauiAiApp.Tests/Step01/ConfigurationTests.cs` מחקו את ה-`Skip` מכל הבדיקות שמסומנות `"שלב 1 - דוגמה"` (7 בדיקות).
3. הריצו `dotnet test`. כל הבדיקות של שלב 1 צריכות לעבור.

| בדיקה | מה היא מוודאת |
|---|---|
| `Default_settings_are_valid` | ערכי ברירת המחדל תקינים |
| `Temperature_out_of_range_is_invalid` | Validate תופס Temperature לא חוקי |
| `ConfigFactory_copies_settings_into_sdk_config` | ההגדרות עוברות נכון ל-SDK |
| `AddAiServices_registers_settings_as_singleton` | אותו מופע בכל בקשה מה-DI |
| `AddAiServices_rejects_invalid_settings` | הגדרות שגויות עוצרות את האפליקציה |

## שאלות לחשיבה
- למה המפתח **לא** נמצא ב-`AiSettings`?
- מה היה קורה אם `AiSettings` היה רשום כ-Transient?
- למה `Microsoft.Extensions.AI` לא מחליפה את הצורך להתקין את `Google.GenAI`, ומה התפקיד של כל אחת משתי החבילות?
- מה היתרון של `ChatOptionsFactory` (שבונה `ChatOptions`) על פני בניית אובייקטי הגדרות ספציפיים ל-Gemini?
