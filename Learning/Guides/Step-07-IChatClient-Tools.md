# מדריך 7 · IChatClient וכלים (Function Calling): החלפת מימוש דרך DI

**Branch:** `step-07-ichatclient-tools` · **ממשיך מ:** `step-06-structured-output`
**דרך עבודה:** `Microsoft.Extensions.AI` - ממשק כללי לכל ספקי ה-AI, עם Tools.

## המטרה
1. להכיר את `IChatClient` - הממשק הסטנדרטי של ‎.NET לעבודה עם מודלי שפה (Gemini, OpenAI, Ollama ועוד).
2. לראות את **הכוח של DI**: מחליפים את כל המימוש של שירותי ה-AI בשורת הגדרה אחת, **בלי לשנות אף ViewModel**.
3. לתת למודל **כלים**: פונקציות C# שהמודל יכול לבקש להפעיל (Function Calling).

## 1. החבילה
```bash
dotnet add package Microsoft.Extensions.AI
```
`Google.GenAI` כבר כולל את `AsIChatClient()`. החבילה `Microsoft.Extensions.AI` מוסיפה את `UseFunctionInvocation()` - השכבה שמריצה את הכלים בפועל.

## 2. הגדרה חדשה: AiProvider

```csharp
namespace MauiAiApp.Configuration;

/// <summary>איזה מימוש של שירותי ה-AI יירשם ב-DI.</summary>
public enum AiProvider
{
    /// <summary>שימוש ישיר ב-SDK: client.Models.GenerateContentAsync.</summary>
    GoogleGenAI,

    /// <summary>שימוש בממשק הכללי IChatClient של Microsoft.Extensions.AI (כולל Tools).</summary>
    MicrosoftExtensionsAI
}
```

ב-`AiSettings` נוסף:

```csharp
public AiProvider Provider { get; set; } = AiProvider.GoogleGenAI;
```

## 3. Factory ל-IChatClient

```csharp
using MauiAiApp.Configuration;
using Microsoft.Extensions.AI;

namespace MauiAiApp.Services;

/// <summary>
/// AsIChatClient מגיע מ-Google.GenAI. UseFunctionInvocation מגיע מ-Microsoft.Extensions.AI
/// ומאפשר למודל להפעיל את הכלים (Tools) שלנו אוטומטית.
/// </summary>
public class GeminiChatClientFactory : IChatClientFactory
{
    private readonly IGeminiClientFactory clientFactory;
    private readonly AiSettings settings;

    public GeminiChatClientFactory(IGeminiClientFactory clientFactory, AiSettings settings)
    {
        this.clientFactory = clientFactory;
        this.settings = settings;
    }

    public async Task<IChatClient> GetChatClientAsync()
    {
        var client = await clientFactory.GetClientAsync();

        return client.AsIChatClient(settings.Model)
            .AsBuilder()
            .UseFunctionInvocation()
            .Build();
    }
}
```

`AsBuilder().UseFunctionInvocation().Build()` - דפוס **Pipeline**: עוטפים את ה-client בשכבות (כמו Middleware). אפשר להוסיף גם Logging, Caching ו-OpenTelemetry באותה דרך.

## 4. מימוש אחד לשלושה ממשקים

```csharp
using System.Runtime.CompilerServices;
using MauiAiApp.Configuration;
using MauiAiApp.Models;
using Microsoft.Extensions.AI;
using AiChatMessage = Microsoft.Extensions.AI.ChatMessage;
using ChatMessage = MauiAiApp.Models.ChatMessage;

namespace MauiAiApp.Services;

/// <summary>
/// דרך עבודה 5: אותם ממשקים (IAiTextService, IAiChatService, IAiStreamingService)
/// אבל דרך IChatClient הכללי. ה-ViewModels לא יודעים שהמימוש התחלף!
/// </summary>
public class ChatClientAiService : IAiTextService, IAiChatService, IAiStreamingService
{
    private readonly IChatClientFactory chatClientFactory;
    private readonly AiSettings settings;
    private readonly IReadOnlyList<AITool> tools;

    public ChatClientAiService(IChatClientFactory chatClientFactory, AiSettings settings, IEnumerable<AITool> tools)
    {
        this.chatClientFactory = chatClientFactory;
        this.settings = settings;
        this.tools = tools.ToList();
    }

    /// <summary>בונה ChatOptions מההגדרות. public כדי שאפשר יהיה לבדוק אותה.</summary>
    public ChatOptions CreateOptions(string? systemInstruction = null)
    {
        var options = new ChatOptions
        {
            Instructions = systemInstruction ?? settings.SystemInstruction,
            Temperature = (float)settings.Temperature,
            MaxOutputTokens = settings.MaxOutputTokens
        };

        if (tools.Count > 0)
            options.Tools = tools.ToList();

        return options;
    }

    public async Task<string> AskAsync(string prompt, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prompt))
            throw new ArgumentException("השאלה ריקה.", nameof(prompt));

        var chatClient = await chatClientFactory.GetChatClientAsync();
        var response = await chatClient.GetResponseAsync(prompt, CreateOptions(), cancellationToken);
        return response.Text;
    }

    public async Task<string> SendAsync(
        IReadOnlyList<ChatMessage> history,
        string? systemInstruction = null,
        CancellationToken cancellationToken = default)
    {
        List<AiChatMessage> messages = ChatClientMessageMapper.ToChatMessages(history, settings.MaxHistoryMessages);
        if (messages.Count == 0)
            throw new ArgumentException("אין הודעות לשליחה.", nameof(history));

        var chatClient = await chatClientFactory.GetChatClientAsync();
        var response = await chatClient.GetResponseAsync(messages, CreateOptions(systemInstruction), cancellationToken);
        return response.Text;
    }

    public async IAsyncEnumerable<string> StreamAsync(
        string prompt,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prompt))
            throw new ArgumentException("השאלה ריקה.", nameof(prompt));

        var chatClient = await chatClientFactory.GetChatClientAsync();
        await foreach (var update in chatClient.GetStreamingResponseAsync(prompt, CreateOptions(), cancellationToken))
        {
            if (!string.IsNullOrEmpty(update.Text))
                yield return update.Text;
        }
    }
}
```

- `ChatOptions.Instructions` - הוראת המערכת.
- `ChatRole.Assistant` - ב-Microsoft.Extensions.AI התפקיד נקרא Assistant (ב-Gemini: model). ההמרה כאן:

```csharp
using AiChatMessage = Microsoft.Extensions.AI.ChatMessage;
using AiChatRole = Microsoft.Extensions.AI.ChatRole;
using MauiAiApp.Models;

namespace MauiAiApp.Services;

/// <summary>
/// ממירה את ההודעות שלנו להודעות של Microsoft.Extensions.AI.
/// שימו לב לשמות: גם אצלנו וגם אצלם יש ChatMessage - לכן משתמשים ב-alias.
/// </summary>
public static class ChatClientMessageMapper
{
    public static List<AiChatMessage> ToChatMessages(IEnumerable<ChatMessage> history, int maxMessages)
    {
        if (maxMessages < 1)
            throw new ArgumentOutOfRangeException(nameof(maxMessages));

        return history
            .Where(m => !string.IsNullOrWhiteSpace(m.Text))
            .TakeLast(maxMessages)
            .Select(m => new AiChatMessage(m.Role == MessageRole.User ? AiChatRole.User : AiChatRole.Assistant, m.Text))
            .ToList();
    }
}
```

> שימו לב להתנגשות שמות: גם לנו וגם ל-Microsoft.Extensions.AI יש `ChatMessage`. פותרים עם `using` alias.

## 5. כלים (Tools)

```csharp
using System.ComponentModel;

namespace MauiAiApp.Services.Tools;

/// <summary>
/// כלים (Function Calling): פונקציות C# רגילות שהמודל יכול לבקש להפעיל.
/// ה-Description חשוב! לפיו המודל מחליט מתי להשתמש בכלי.
/// </summary>
public static class SchoolTools
{
    /// <summary>מאפשר לבדיקות לקבוע "היום" קבוע.</summary>
    public static Func<DateTime> Now { get; set; } = () => DateTime.Now;

    [Description("מחזיר את התאריך והיום בשבוע של היום")]
    public static string GetTodayDate()
    {
        var now = Now();
        return now.ToString("dddd, dd/MM/yyyy", new System.Globalization.CultureInfo("he-IL"));
    }

    [Description("מחזיר את שעות ההתחלה והסיום של שיעור לפי מספר השיעור (0 עד 8)")]
    public static string GetLessonTimes([Description("מספר השיעור, 0 עד 8")] int lessonNumber)
    {
        // מערכת שעות לדוגמה. שיעור 0 מתחיל ב-07:45, כל שיעור 45 דקות + 5 דקות הפסקה.
        if (lessonNumber < 0 || lessonNumber > 8)
            return "אין שיעור כזה. מספר שיעור חייב להיות בין 0 ל-8.";

        var start = new TimeOnly(7, 45).AddMinutes(lessonNumber * 50);
        var end = start.AddMinutes(45);
        return $"שיעור {lessonNumber}: {start:HH\\:mm}-{end:HH\\:mm}";
    }
}
```

כשהמשתמש שואל "מתי נגמר שיעור 3?":

```plantuml
@startuml
participant ChatViewModel as VM
participant "FunctionInvoking\nChatClient" as F
participant "Gemini" as G
participant "SchoolTools" as T
VM -> F : "When does lesson 3 end?" + Tools
F -> G : message + tool definitions
G --> F : call GetLessonTimes(3)
F -> T : GetLessonTimes(3)
T --> F : "lesson 3: 10:15-11:00"
F -> G : tool result
G --> F : final answer
F --> VM : text
@enduml
```

ה-`[Description]` הוא מה שהמודל "קורא" כדי להחליט מתי להשתמש בכלי - כתבו אותו ברור.

## 6. ההחלפה ב-DI

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MauiAiApp.Services;
using MauiAiApp.Services.Tools;
using Microsoft.Extensions.AI;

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

        // 2. מפתח API (שלב 2). TryAdd = בדיקות יכולות לרשום SecureStorage מזויף לפני כן.
        services.TryAddSingleton<ISecureStorage>(_ => SecureStorage.Default);
        services.AddSingleton<IApiKeyService, ApiKeyService>();

        // 3. ה-Client של Google.GenAI נוצר דרך Factory (שלב 3)
        services.AddSingleton<IGeminiClientFactory, GeminiClientFactory>();

        // 7. IChatClient של Microsoft.Extensions.AI + כלים (Tools) שהמודל יכול להפעיל
        services.AddSingleton<IChatClientFactory, GeminiChatClientFactory>();
        services.AddSingleton<AITool>(_ => AIFunctionFactory.Create(SchoolTools.GetTodayDate));
        services.AddSingleton<AITool>(_ => AIFunctionFactory.Create(SchoolTools.GetLessonTimes));

        // החלפת מימוש בלי לשנות שום ViewModel - זה הכוח של DI!
        if (settings.Provider == AiProvider.MicrosoftExtensionsAI)
        {
            services.AddSingleton<ChatClientAiService>();
            services.AddSingleton<IAiTextService>(sp => sp.GetRequiredService<ChatClientAiService>());
            services.AddSingleton<IAiChatService>(sp => sp.GetRequiredService<ChatClientAiService>());
            services.AddSingleton<IAiStreamingService>(sp => sp.GetRequiredService<ChatClientAiService>());
        }
        else
        {
            services.AddSingleton<IAiTextService, GeminiTextService>();
            services.AddSingleton<IAiChatService, GeminiChatService>();
            services.AddSingleton<IAiStreamingService, GeminiStreamingService>();
        }

        // פלט מובנה (JSON) נשאר תמיד על ה-SDK של Google
        services.AddSingleton<IAiJsonService, GeminiJsonService>();
        services.AddSingleton<IQuizService, QuizService>();

        return services;
    }
}
```

- מופע **אחד** של `ChatClientAiService` משרת שלושה ממשקים (רישום Forwarding).
- הכלים נרשמים כ-`AITool` - מוסיפים כלי חדש בשורה אחת, והוא מגיע לשירות דרך `IEnumerable<AITool>`.
- פלט מובנה (שלב 6) נשאר על ה-SDK הישיר. בחרנו כך כי שם `ResponseJsonSchema` נותן שליטה מלאה. (ל-IChatClient יש גם `GetResponseAsync<T>` - נסו כאתגר.)

ב-`MauiProgram`:

```csharp
settings.Provider = AiProvider.MicrosoftExtensionsAI;
```

## 7. הרצה
1. בלשונית **צ'אט** שאלו: "איזה יום היום?" ו"מתי מתחיל שיעור 2?" - המודל משתמש בכלים.
2. שנו ב-`MauiProgram` ל-`AiProvider.GoogleGenAI` והריצו שוב: כל המסכים עובדים, אבל בלי כלים.
3. שימו לב: **אף ViewModel לא השתנה** בשלב הזה.

## 8. השוואת דרכי העבודה בפרויקט

| דרך | API | מתי להשתמש |
|---|---|---|
| שאלה-תשובה | `Models.GenerateContentAsync(string)` | בקשה בודדת |
| צ'אט | `Models.GenerateContentAsync(List<Content>)` | שיחה עם הקשר |
| Streaming | `Models.GenerateContentStreamAsync` | תשובות ארוכות, חוויית משתמש |
| פלט מובנה | `ResponseJsonSchema` | כשהקוד צריך נתונים, לא טקסט |
| IChatClient | `AsIChatClient()` + `GetResponseAsync` | קוד שלא תלוי בספק, Pipeline, Tools |
| Tools | `AIFunctionFactory` + `UseFunctionInvocation` | המודל צריך מידע/פעולה מהאפליקציה |

## 9. בדיקות - אילו Skip למחוק
1. `CompletedStep` ← `7`.
2. בקובץ `Step07/ChatClientTests.cs` מחקו את כל ה-`Skip` של `"שלב 7 - דוגמה"` (8 בדיקות).
3. `dotnet test`.

`Fakes/FakeChatClient.cs` מממש `IChatClient` ושומר את ההודעות וה-`ChatOptions` - כך בודקים שההוראה, ה-Temperature והכלים באמת נשלחים.
הבדיקה `Provider_setting_chooses_the_implementation` מוכיחה את ההחלפה דרך DI.

## משימת יישום · כלי חדש: ממוצע ציונים

<div class="task" markdown="1">

1. `Services/Tools/GradeTools.cs` - מחלקה סטטית עם:
   ```csharp
   [Description("...")]
   public static double CalculateAverage([Description("...")] string grades)
   ```
   - מקבלת ציונים מופרדים בפסיק (`"90, 80, 100"`) ומחזירה ממוצע.
   - זורקת `ArgumentException` אם המחרוזת ריקה, אם יש ערך שאינו מספר, או ציון מחוץ ל-0..100.
   - Description ברור בעברית או באנגלית (בלי Description המודל לא יבין מתי להשתמש בכלי).
2. רשמו את הכלי ב-`AddAiServices` (שורה אחת, כמו `SchoolTools`).
3. בדקו בצ'אט: "הציונים שלי 85, 92 ו-78. מה הממוצע?"

**בדיקות:** הוסיפו `7` ל-`TaskSteps`, ומחקו את ה-`Skip` בקובץ `Step07/ToolTaskTests.cs` (4 בדיקות).

</div>

## שאלות לחשיבה
- למה החלפת מימוש לא דרשה שינוי באף ViewModel?
- מה ההבדל בין "המודל מחשב ממוצע" לבין "המודל קורא לפונקציה שמחשבת ממוצע"? מה אמין יותר?
- אילו סכנות יש בכלי שמבצע **פעולה** (שולח מייל, מוחק קובץ) ולא רק מחזיר מידע?

## סיכום הפרויקט
בניתם אפליקציה עם 5 דרכי עבודה מול AI, מפתח מאובטח, הגדרות במקום אחד, DI לאורך כל הדרך, ובדיקות שרצות בלי אינטרנט. אותה ארכיטקטורה מתאימה גם לפרויקט הגמר שלכם.
