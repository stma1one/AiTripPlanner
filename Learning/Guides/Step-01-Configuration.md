# מדריך 1 · קונפיגורציה: Google.GenAI, AiSettings ו-Dependency Injection

**Branch:** `step-01-configuration` · **ממשיך מ:** `main`

## המטרה
להכין את התשתית לפני שכותבים שורת AI אחת:
1. להתקין את ה-SDK ‏`Google.GenAI`.
2. ליצור **מחלקה נפרדת** לכל ההגדרות של ה-AI - `AiSettings`.
3. ליצור מחלקה שמתרגמת את ההגדרות שלנו לאובייקט של ה-SDK - `GeminiConfigFactory`.
4. לרשום הכול ב-**Dependency Injection** דרך Extension Method אחד: `AddAiServices()`.

> זה שלב הקונפיגורציה, ולכן **אין בו משימת יישום**.

## למה מחלקת הגדרות נפרדת?
בלי מחלקה כזו, שם המודל וה-Temperature מתפזרים בכל הקוד (`"gemini-..."` בעשרה מקומות). עם `AiSettings`:
- יש **מקור אמת אחד**. מחליפים מודל במקום אחד.
- אפשר לבדוק תקינות (`Validate`) כבר בעליית האפליקציה.
- אפשר להזריק את ההגדרות לכל שירות דרך הבנאי.
- **אין בה מפתח API** - המפתח הוא סוד ולא "הגדרה" (שלב 2).

## 1. התקנת החבילה

```bash
cd MauiAiApp
dotnet add package Google.GenAI
```

בקובץ ה-csproj תופיע השורה:

```xml
<PackageReference Include="Google.GenAI" Version="2.3.0" />
```

ה-SDK בנוי ל-`net8.0` ול-`netstandard2.0`, ולכן עובד בכל פלטפורמות MAUI.

## 2. המחלקה AiSettings

צרו תיקייה `Configuration` וקובץ `AiSettings.cs`:

```csharp
namespace MauiAiApp.Configuration;

/// <summary>
/// כל ההגדרות שקשורות לעבודה מול מודל ה-AI - במקום אחד.
/// שימו לב: אין כאן מפתח API! המפתח נשמר בנפרד (שלב 2).
/// </summary>
public class AiSettings
{
    /// <summary>מודל ברירת המחדל. "latest" הוא כינוי שתמיד מצביע על מודל Flash עדכני.</summary>
    public const string DefaultModel = "gemini-flash-latest";

    /// <summary>שם המודל ב-Gemini API (למשל gemini-flash-latest או gemini-4-hydrogen).</summary>
    public string Model { get; set; } = DefaultModel;

    /// <summary>יצירתיות התשובה: 0 = עקבי וצפוי, 2 = יצירתי מאוד.</summary>
    public double Temperature { get; set; } = 0.7;

    /// <summary>אורך תשובה מקסימלי (בטוקנים).</summary>
    public int MaxOutputTokens { get; set; } = 1024;

    /// <summary>הוראת מערכת: "האישיות" של העוזר. נשלחת עם כל בקשה.</summary>
    public string SystemInstruction { get; set; } =
        "את/ה עוזר/ת לימודי/ת לתלמידי תיכון. ענה/י בעברית, בקצרה ובבהירות.";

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

### מה כל הגדרה עושה

| הגדרה | משמעות | ערך התחלתי |
|---|---|---|
| `Model` | איזה מודל של Gemini | `gemini-flash-latest` |
| `Temperature` | 0 = צפוי ועקבי, 2 = יצירתי מאוד | `0.7` |
| `MaxOutputTokens` | אורך תשובה מקסימלי | `1024` |
| `SystemInstruction` | "אישיות" העוזר, נשלחת עם כל בקשה | עוזר לימודי בעברית |
| `MaxHistoryMessages` | כמה הודעות אחרונות לשלוח בצ'אט (שלב 4) | `20` |

> על שם המודל: `gemini-flash-latest` הוא כינוי שתמיד מצביע על מודל Flash עדכני. בפרויקט אמיתי עדיף לקבע מודל יציב (למשל `gemini-4-hydrogen`). רשימת המודלים: https://ai.google.dev/gemini-api/docs/models

## 3. GeminiConfigFactory - גשר בין ההגדרות שלנו ל-SDK

ה-SDK מקבל את ההגדרות באובייקט `GenerateContentConfig`. במקום לבנות אותו בכל שירות מחדש, בונים אותו במקום אחד:

```csharp
using Google.GenAI.Types;

namespace MauiAiApp.Configuration;

/// <summary>
/// מתרגמת את AiSettings (המחלקה שלנו) ל-GenerateContentConfig (המחלקה של ה-SDK).
/// כך שאר הקוד לא צריך להכיר את פרטי ה-SDK.
/// </summary>
public static class GeminiConfigFactory
{
    public static GenerateContentConfig Create(AiSettings settings, string? systemInstructionOverride = null)
    {
        ArgumentNullException.ThrowIfNull(settings);

        string instruction = systemInstructionOverride ?? settings.SystemInstruction;

        var config = new GenerateContentConfig
        {
            Temperature = settings.Temperature,
            MaxOutputTokens = settings.MaxOutputTokens
        };

        if (!string.IsNullOrWhiteSpace(instruction))
        {
            config.SystemInstruction = new Content
            {
                Parts = new List<Part> { new Part { Text = instruction } }
            };
        }

        return config;
    }
}
```

שימו לב: `SystemInstruction` הוא לא מחרוזת אלא `Content` עם רשימת `Part` - כך ה-SDK מייצג כל תוכן (טקסט, תמונה...).
הפרמטר `systemInstructionOverride` יאפשר בהמשך לשירות מסוים (למשל צ'אט עם "דמות") להחליף את ההוראה.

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
- למה כדאי ש-`GeminiConfigFactory` תהיה המקום היחיד שמכיר את `GenerateContentConfig`?
