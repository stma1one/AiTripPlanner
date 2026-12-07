# מדריך 1 · מבוא ל-Microsoft.Extensions.AI, קונפיגורציה (`AiSettings`), וחיבור Gemini ב-DI

## המטרה והזרימה

**מה מקבלים בסוף השלב?**
הבנה ברורה של ספריית **`Microsoft.Extensions.AI`** והתבנית האחידה שלה (`IChatClient`), התקנת החבילות הנדרשות (`Microsoft.Extensions.AI` + `Google.GenAI`), ותשתית הגדרות מסודרת (`AiSettings` + `ChatOptionsFactory`) רשומה ב-Dependency Injection.

**איך הזרימה עובדת (צעד אחר צעד)?**
1. האפליקציה שלנו מדברת תמיד מול ממשק סטנדרטי אחד של ‎.NET — **`IChatClient`** (מתוך `Microsoft.Extensions.AI`) — ולא ישירות מול מחלקות פנימיות של ספק מסוים.
2. הספק בפועל (אצלנו **Google Gemini** דרך `Google.GenAI`, או בהמשך OpenAI / Claude / Ollama) מתחבר לממשק הזה באמצעות מתאם אחד: **`.AsIChatClient(...)`**.
3. בעליית האפליקציה, `MauiProgram.cs` יוצר אובייקט `AiSettings`, בודק שהוא תקין (`Validate()`), ורושם אותו ב-DI ב-`builder.Services.AddSingleton(aiSettings)` — בדיוק כמו שרושמים שירות DB או WebService.
4. בכל שלב עתידי, שירותי ה-AI יתרגמו את `AiSettings` לאובייקט האחיד **`ChatOptions`** באמצעות `ChatOptionsFactory`.

**מה בונים בפועל בשלב הזה?**
- מתקינים שתי חבילות NuGet: **`Microsoft.Extensions.AI`** (שכבת ההפשטה האחידה) ו-**`Google.GenAI`** (הספק של Google Gemini).
- יוצרים את `AiSettings` ואת `ChatOptionsFactory`, ורושמים את `AiSettings` ב-DI בתוך `MauiProgram.cs`.

> זה שלב תשתית וקונפיגורציה בלבד, ולכן **אין בו משימת יישום**.

## 0. מהי `Microsoft.Extensions.AI` ולמה עובדים איתה מההתחלה?

בעולם ה-AI יש הרבה ספקים שונים: **Google Gemini**, **OpenAI (ChatGPT)**, **Anthropic Claude**, ומודלים מקומיים כמו **Ollama**. לכל ספק יש SDK משלו עם שמות מחלקות ומתודות שונים לגמרי.
בלי שכבת הפשטה, אם תלמיד ירצה להחליף מ-Gemini ל-OpenAI או ל-Claude — הוא יצטרך לשכתב כמעט את כל הקוד של שירותי ה-AI.

**[`Microsoft.Extensions.AI`](https://learn.microsoft.com/en-us/dotnet/ai/microsoft-extensions-ai)** היא הספרייה הרשמית של מיקרוסופט ל-‎.NET שפותרת בדיוק את הבעיה הזו — כמו ש-`ILogger` מאחד עבודה מול לוגים, **`IChatClient`** מאחד עבודה מול כל מודלי השפה:

- **חשוב להבין:** `Microsoft.Extensions.AI` **אינה מכילה בתוכה** את ה-SDK של Gemini, OpenAI או Claude! היא מספקת את **הממשק האחיד (`IChatClient`)**, את אובייקטי ההגדרות וההודעות האחידים (`ChatOptions`, `ChatMessage`, `ChatRole`), ואת שכבת ה-Pipeline (`AsBuilder().UseFunctionInvocation()`).
- כדי לדבר בפועל עם **Gemini**, מתקינים **גם** את `Google.GenAI` (ה-SDK הרשמי של Google), שמממש את מתודת ההרחבה `.AsIChatClient(model)` ומתחבר ישירות לתוך `Microsoft.Extensions.AI`.

![תרשים התבנית האחידה של Microsoft.Extensions.AI](../Images/Step-01-Unified-AI-Architecture-overview.png)

בזכות התבנית האחידה הזו, **כל** השלבים שנבנה בפרויקט (שאלה, Streaming, צ'אט + כלים, JSON מובנה וניתוח מדיה) יעבדו מול אותו ממשק `IChatClient` — ובמדריך 7 נראה איך להחליף ספק ל-OpenAI או ל-Claude בשינוי של מחלקת Factory אחת בלבד!

## 1. התקנת חבילות ה-NuGet

נתקין שתי חבילות בפרויקט **`MauiAiApp`** (לא בפרויקט הבדיקות):
1. **`Microsoft.Extensions.AI`** — מספקת את `IChatClient`, `ChatOptions`, `ChatMessage`, `DataContent`, `ChatResponseFormat` ואת `UseFunctionInvocation()`.
2. **`Google.GenAI`** — ה-SDK הרשמי של Google ל-Gemini ב-‎.NET, כולל התמיכה המובנית ב-`.AsIChatClient(model)`.

### התקנה ב-Visual Studio 2026
1. בתפריט העליון בחרו: **`Tools` ← `NuGet Package Manager` ← `Manage NuGet Packages for Solution...`**.
2. עברו ללשונית **`Browse`** (ודאו ש-`Include prerelease` **לא** מסומן כדי להתקין גרסה יציבה).
3. חפשו **`Microsoft.Extensions.AI`**, סמנו בצד ימין את פרויקט **`MauiAiApp`**, ולחצו **`Install`**.
4. חזרו על הפעולה עבור **`Google.GenAI`** ולחצו **`Install`**.

### התקנה ב-JetBrains Rider
1. פתחו את חלון ה-NuGet דרך **`Tools` ← `NuGet` ← `Manage NuGet Packages`** (או לחצו על לשונית **`NuGet`** בתחתית המסך).
2. חפשו **`Microsoft.Extensions.AI`**, בחרו את פרויקט **`MauiAiApp`**, ולחצו על סימן ה-**`+`** (`Install`).
3. חפשו **`Google.GenAI`**, בחרו את פרויקט **`MauiAiApp`**, ולחצו על **`+`** (`Install`).

### חלופה דרך הטרמינל (CLI)
```bash
cd MauiAiApp
dotnet add package Microsoft.Extensions.AI
dotnet add package Google.GenAI
```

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
   - בפרויקט אמיתי שמעלים לחנות, מקובל לקבע גרסה מפורשת כמו `"gemini-2.5-flash"` כדי שהתנהגות האפליקציה לא תשתנה בהפתעה כשיוצאת גרסה חדשה. ראו את [רשימת המודלים הרשמית של Gemini](https://ai.google.dev/gemini-api/docs/models).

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

**למה `ChatOptionsFactory` היא מחלקה סטטית (`static class`) עם פעולה סטטית (`Create`)?**
1. **למה השם `ChatOptionsFactory` ולא `ChatOptions`?** כי `ChatOptions` כבר קיימת בתוך `Microsoft.Extensions.AI` — השם `Factory` ("מפעל") מונע התנגשות שמות ומדגיש שהתפקיד שלה הוא **ליצור** אובייקטי `ChatOptions`.
2. **למה `static` ולא מחלקה רגילה עם תכונת `ChatOptions` אחת?**
   - למחלקה אין שום שדות או מצב משלה — היא פונקציית תרגום טהורה (בדומה ל-`Math.Round`).
   - חשוב יותר: `ChatOptions` הוא אובייקט שמשתנה לפי המסך (במסך המסלול היומי מוסיפים לו `ResponseFormat` ל-JSON, ובמסך הצ'אט מוסיפים לו `Tools`). לכן `Create(...)` חייבת להחזיר **`new ChatOptions()` חדש בכל בקשה** כדי שמסך אחד לא "יזהם" את הבקשות של מסך אחר.
3. **ולמה לא לשים את המתודה ישירות בתוך `AiSettings`?** כדי לשמור על עקרון האחריות היחידה (SRP): `AiSettings` נשארת מחלקת הגדרות טהורה ללא אף `using` חיצוני, וכל התרגום ל-`Microsoft.Extensions.AI` מרוכז ב-`ChatOptionsFactory`.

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

## 4. רישום ב-Dependency Injection (`MauiProgram.cs`)

### מבנה הרישום המסודר ב-`MauiProgram.cs` (Extension Methods על `MauiAppBuilder`)
כמו בכל פרויקט MAUI מסודר, מחלקים את הרישום ב-`MauiProgram.cs` ל-3 פעולות הרחבה (Extension Methods) על `MauiAppBuilder` — `RegisterServices()`, `RegisterViewModels()` ו-`RegisterViews()` — ומשרשרים אותן ב-`CreateMauiApp()` בדיוק כמו `.UseMauiApp<App>()` ו-`.ConfigureFonts(...)`:

```csharp
builder
    .UseMauiApp<App>()
    .ConfigureFonts(fonts =>
    {
        fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
        fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
    })
    .RegisterServices()
    .RegisterViewModels()
    .RegisterViews();
```

בשלב 1 עדיין אין לנו מסכים או ViewModels חדשים, ולכן נתחיל ברישום הגדרות ה-AI בתוך `RegisterServices(this MauiAppBuilder builder)` — **בדיוק כמו שרושמים שירות DB או WebService**.

### הסבר שורה-אחר-שורה (לפני הקוד)
1. **`AiSettings aiSettings = new AiSettings();`** — יוצר מופע אחד של מחלקת ההגדרות שלנו עם ערכי ברירת המחדל (שימו לב: כותבים את הטיפוס המפורש `AiSettings` ולא `var`, כדי שיהיה ברור מה הטיפוס של המשתנה).
2. **`string? settingsError = aiSettings.Validate();`** — מפעיל את בדיקת התקינות שלנו; אם הכול תקין חוזר `null`, ואם יש טעות (למשל `Temperature = 5` או `Model` ריק) חוזרת הודעת שגיאה בעברית.
3. **`if (settingsError is not null) throw new InvalidOperationException(...);`** — עוצר את עליית האפליקציה מיד עם הודעה ברורה במקרה של הגדרה שגויה (עדיף לגלות טעות בעלייה מאשר רק כשהמשתמש לוחץ על כפתור).
4. **`builder.Services.AddSingleton(aiSettings);`** — רושם את אותו מופע `aiSettings` ב-DI כ-**Singleton**, כך שכל שירות שיבקש `AiSettings` בבנאי שלו יקבל אוטומטית את ההגדרות האלה.

### הקוד ב-`MauiProgram.cs`

```csharp
using MauiAiApp.Configuration;
```

```csharp
private static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
{
    // 1. יצירת מופע אחד של הגדרות ה-AI (עם טיפוס מפורש במקום var)
    AiSettings aiSettings = new AiSettings();

    // 2. בדיקת תקינות כבר בעליית האפליקציה (מחזיר null אם הכול תקין)
    string? settingsError = aiSettings.Validate();
    if (settingsError is not null)
        throw new InvalidOperationException($"הגדרות AI לא תקינות: {settingsError}");

    // 3. רישום המופע כ-Singleton כדי שכל שירותי ה-AI יקבלו אותו דרך הבנאי
    builder.Services.AddSingleton(aiSettings);
    return builder;
}

private static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
{
    // בשלבים הבאים נרשום כאן את ה-ViewModels (AddTransient)
    return builder;
}

private static MauiAppBuilder RegisterViews(this MauiAppBuilder builder)
{
    // בשלבים הבאים נרשום כאן את המסכים (AddTransient)
    return builder;
}
```

### למה רושמים ב-DI את `AiSettings` ולא `ChatOptions` ישירות?
- **`AiSettings` (Singleton אחד לכל האפליקציה)** הוא **מקור האמת האחד** לברירות המחדל של האפליקציה (`Model`, `Temperature`, `MaxOutputTokens`, `SystemInstruction`, `MaxHistoryMessages`). הוא מוזרק לכל השירותים ואף אחד לא משנה אותו.
- **בכל שירות (`Service`)**, בכל בקשה ל-AI, יוצרים אובייקט **`ChatOptions` חדש ומתאים לבקשה הספציפית** באמצעות `ChatOptionsFactory.Create(settings)`:
  - בשירות שאלה / Streaming — עותק רגיל מ-`AiSettings`.
  - בשירות צ'אט וכלים — עותק מ-`AiSettings` + רשימת ה-`Tools`.
  - בשירות מסלול יומי (JSON) — עותק מ-`AiSettings` + `ResponseFormat = ForJsonSchema(...)`.
- **במילים פשוטות:** `AiSettings` הוא כמו **טופס מקור** שלא כותבים עליו אף פעם, ו-`ChatOptionsFactory.Create(settings)` הוא **מכונת הצילום** שמוציאה עותק נקי לכל שירות — כך שכל שירות מוסיף על העותק שלו את ההגדרות הספציפיות שלו בלי לקלקל שירותים אחרים.

### אורך חיים (Lifetime) — למה `AddSingleton`? והאם צריך נעילה / סמפור?

| Lifetime | מתי נוצר מופע | מתאים ל |
| :--- | :--- | :--- |
| `AddSingleton` | מופע אחד לכל חיי האפליקציה | הגדרות (`AiSettings`), שירותי DB / WebService / AI |
| `AddTransient` | מופע חדש בכל פתיחת מסך | `Pages` (`RegisterViews`) ו-`ViewModels` (`RegisterViewModels`) |

- **שאלה חשובה: אם `AiSettings` הוא `Singleton`, האם צריך סמפור או נעילה (`lock` / `SemaphoreSlim`)?**
  **לא!** נעילה נדרשת רק כשכמה תהליכונים (Threads) **משנים** נתון משותף במקביל. את `AiSettings` מגדירים פעם אחת בעליית האפליקציה, ומאותו רגע כל השירותים רק **קוראים** ממנו (Read-only) — וקריאה במקביל בטוחה לחלוטין ללא נעילה.
  *(לעומת זאת, ב-Singleton שמבצע אתחול משותף ומשתנה בזמן ריצה — כמו פתיחת חיבור SQLite או יצירת/החלפת `Client` — שם כן מקפידים על בטיחות תהליכונים).*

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
