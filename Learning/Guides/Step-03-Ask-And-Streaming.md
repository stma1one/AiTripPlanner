# מדריך 3 · חיבור Gemini ל-`IChatClient`, שאלה ו-Streaming (`AskTripPage`)

**Branch:** `step-03-ask-and-streaming` · **ממשיך מ:** `step-02-api-key`
**דרך עבודה:** `IChatClient.GetResponseAsync` + `IChatClient.GetStreamingResponseAsync` (`Microsoft.Extensions.AI` מעל `Google.GenAI`).

## המטרה והזרימה

### חלק א': מה זה `IChatClient` ואיך מתחברים ל-Gemini?

**מה זה `IChatClient` (מבחינה רעיונית)?**
אפשר לחשוב על **`IChatClient`** (מתוך `Microsoft.Extensions.AI`) כמו על **שקע חשמל אחיד**: האפליקציה שלנו לא מתחברת ישירות ל-API הייחודי של Google, OpenAI או Claude, אלא מדברת מול ממשק אחד קבוע שמגדיר שתי יכולות מרכזיות:
1. **`GetResponseAsync(...)`** — שליחת שאלה/שיחה + `ChatOptions` וקבלת תשובה מלאה.
2. **`GetStreamingResponseAsync(...)`** — שליחת שאלה/שיחה + `ChatOptions` וקבלת התשובה בזרימה (חלק אחרי חלק בזמן אמת).

כל ספק AI מספק **מתאם (Adapter)** שמחבר את ה-SDK שלו לשקע הזה — ב-Gemini המתאם הוא הפקודה `.AsIChatClient(settings.Model)`. כך רוב האפליקציה בכלל לא יודעת מי הספק שמאחורי הקלעים!

**מבנה השכבות והתשתית בחיבור ל-Gemini:**
עד שלב 2 בנינו את התשתית בלי לדבר עם שרת AI אמיתי: ב-**שלב 1** הגדרנו את `AiSettings` ו-`ChatOptionsFactory`, וב-**שלב 2** שמרנו את מפתח ה-API בצורה מוצפנת ב-`IApiKeyService`.
**בשלב 3 אנחנו מחברים לראשונה את האפליקציה ל-Gemini בפועל:**

![תרשים חיבור ל-Gemini: שכבות ותשתית חוצה-שכבות](../Images/Step-03-Gemini-Connection-Flow-overview.png)

- **עמודת התשתית (Cross-Cutting Infrastructure):** ההגדרות (`AiSettings` + `ChatOptionsFactory`), האבטחה (`IApiKeyService` מעל `SecureStorage`), הטיפול בשגיאות (`AiErrors`) ורישום ה-DI (`MauiProgram`) מזינים את כל השכבות.
- **שכבה 1 (UI + MVVM):** המסכים וה-ViewModels (`AskTripPage`, `SettingsPage`).
- **שכבה 2 (שירותים והפשטה):** `ChatClientTextService` מדבר רק מול `IChatClient` ו-`ChatOptions`.
- **שכבה 3 (ספק AI חיצוני):** `GeminiChatClientFactory` היא המחלקה היחידה שמייבאת את `Google.GenAI` ומתרגמת אותו ל-`IChatClient`.

---

### חלק ב': מה המשתמש מקבל בסוף השלב? (`AskTripPage`)
מסך **"שאל מדריך" (`AskTripPage`)** שבו המשתמש שואל שאלת טיולים (למשל *"מה מומלץ לראות ברומא ביומיים?"*) ויכול לבחור בין:
- **שאל (רגיל):** מחכה לתשובה מלאה אחת (`GetResponseAsync`).
- **שאל בזרימה (Streaming):** התשובה נכתבת מילה אחרי מילה בזמן אמת (`GetStreamingResponseAsync`), עם כפתור **"עצור"** (`CancellationTokenSource`).

![צילום מסך חי של AskTripPage בסוף השלב](../Images/AskTripPage-live.png)

**איך הזרימה עובדת (צעד אחר צעד)?**
1. המשתמש מקליד שאלה ב-`AskTripPage` ולוחץ **"שאל (רגיל)"** או **"שאל בזרימה (Streaming)"**.
2. `AskTripViewModel` בודק `CanSubmit()`, מדליק `IsLoading = true` וקורא ל-`IAiTextService.AskAsync` או `StreamAsync`.
3. `ChatClientTextService` מבקש `IChatClient` מ-`IChatClientFactory` (`GeminiChatClientFactory`) ויוצר `ChatOptions` נקי דרך `ChatOptionsFactory.Create(settings)`.
4. ב-Streaming, `ChatClientTextService` מחזיר כל מקטע טקסט (`update.Text`) עם `yield return`, וה-ViewModel מצרף אותו ל-`Answer` בלולאת `await foreach`.
5. לחיצה על **"עצור"** מפעילה `cancellation.Cancel()`, עוצרת את הזרם מיד בלי קריסה ומשאירה את הטקסט שכבר התקבל.

**מה בונים בפועל בשלב הזה?**
- **תשתית (`Helpers/`):** `MissingApiKeyException.cs`, `AiErrors.cs`.
- **שירותים (`Services/`):** `IChatClientFactory.cs`, `GeminiChatClientFactory.cs`, `IAiTextService.cs`, `ChatClientTextService.cs`.
- **לוגיקה (`ViewModels/`):** `AskTripViewModel.cs`.
- **מסכים וניווט (`Views/`, `AppShell.xaml`, `MauiProgram.cs`):** `AskTripPage.xaml`, `AskTripPage.xaml.cs`, רישום ב-DI והוספת הטאב **"שאל מדריך"** ל-`AppShell.xaml`.
- **בדיקות (`MauiAiApp.Tests/`):** `Step03/AskTripTests.cs`.

---

## 1. הגשר ל-Gemini: `IChatClientFactory` ו-`GeminiChatClientFactory`

בשלב הזה נגדיר את **שכבה 3 (שכבת הספק החיצוני)** — המחלקה `GeminiChatClientFactory` (והממשק שלה `IChatClientFactory`):

![שכבה 3 — ספק AI חיצוני: GeminiChatClientFactory ו-Google.GenAI](../Images/Step-03-Gemini-Connection-Flow-block4-block4.png)

### מטרת המחלקה
`GeminiChatClientFactory` אחראית על **יצירה, אחזקה במטמון (Cache) ורענון** של מופע `IChatClient` שמחובר ל-Google Gemini:
- שולפת את מפתח ה-API המוצפן מ-`IApiKeyService` (אם אין מפתח — זורקת `MissingApiKeyException`).
- בונה `Google.GenAI.Client` עם המפתח וממירה אותו לממשק האחיד `IChatClient`.
- עוקבת אחרי המפתח השמור ב-`cachedKey`: אם המשתמש החליף מפתח במסך ההגדרות — היא משחררת את הלקוח הישן ויוצרת לקוח חדש אוטומטית.

### מוסכמות שמות (Naming Conventions): למה הסיומת `Factory` ולא `GeminiClient`?
- מחלקה שנגמרת ב-**`Client`** (כמו `HttpClient` או `IChatClient`) מצופה **לשלוח בקשות בעצמה** (`GetAsync`, `GetResponseAsync`).
- המחלקה שלנו **לא שולחת שום בקשה ל-Gemini** — יש לה פעולה אחת בלבד (`GetChatClientAsync`) שמייצרת ומנהלת אובייקט `IChatClient` (וגם מונעת בלבול עם `Google.GenAI.Client` עצמו).
- ב-.NET, הסיומת **`Factory`** היא מוסכמת שמות סטנדרטית למחלקה שתפקידה לייצר אובייקטים אחרים — בדיוק כמו `IHttpClientFactory` בספריית `.NET` או `ChatOptionsFactory` שבנינו בשלב 1.

### שדות ופעולות ב-`GeminiChatClientFactory`

| שם | סוג | תפקיד |
| :--- | :--- | :--- |
| `apiKeyService` | שדה (`IApiKeyService`) | שולף את מפתח ה-API העדכני מ-`SecureStorage` |
| `settings` | שדה (`AiSettings`) | מספק את שם המודל (`settings.Model`) |
| `sdkClient` | שדה (`Client?`) | המופע הפנימי של `Google.GenAI` לשמירה ולשחרור מסודר |
| `chatClient` | שדה (`IChatClient?`) | המופע המאוחד שנשמר במטמון (Cache) בין קריאות |
| `cachedKey` | שדה (`string?`) | המפתח שאיתו נוצר הלקוח — לזיהוי שינוי מפתח בזמן ריצה |
| `GetChatClientAsync()` | פעולה (`Task<IChatClient>`) | מחזירה לקוח מוכן; יוצרת מחדש רק אם אין לקוח או שהמפתח השתנה |

### הקוד: `Services/IChatClientFactory.cs` ו-`Services/GeminiChatClientFactory.cs`

```csharp
using Microsoft.Extensions.AI;

namespace MauiAiApp.Services;

/// <summary>
/// Creates and manages a unified IChatClient instance for the configured AI provider.
/// </summary>
public interface IChatClientFactory
{
    /// <summary>
    /// Returns a ready-to-use IChatClient initialized with the current API key and model.
    /// </summary>
    Task<IChatClient> GetChatClientAsync();
}
```

```csharp
using Google.GenAI;
using Google.GenAI.Types;
using MauiAiApp.Configuration;
using Microsoft.Extensions.AI;

namespace MauiAiApp.Services;

/// <summary>
/// The only class in the project that references Google.GenAI.
/// Bridges Gemini into the provider-agnostic IChatClient abstraction.
/// </summary>
public class GeminiChatClientFactory : IChatClientFactory
{
    private readonly IApiKeyService apiKeyService;
    private readonly AiSettings settings;
    private Client? sdkClient;
    private IChatClient? chatClient;
    private string? cachedKey;

    /// <summary>
    /// Initializes a new instance of GeminiChatClientFactory.
    /// </summary>
    public GeminiChatClientFactory(IApiKeyService apiKeyService, AiSettings settings)
    {
        this.apiKeyService = apiKeyService;
        this.settings = settings;
    }

    /// <summary>
    /// Retrieves the cached IChatClient or creates a new one if the API key changed.
    /// </summary>
    public async Task<IChatClient> GetChatClientAsync()
    {
        string? apiKey = await apiKeyService.GetKeyAsync();
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new MissingApiKeyException();

        if (chatClient is null || cachedKey != apiKey)
        {
            chatClient?.Dispose();
            sdkClient?.Dispose();

            sdkClient = new Client(
                apiKey: apiKey,
                httpOptions: new HttpOptions { ApiVersion = "v1beta" });

            chatClient = sdkClient
                .AsIChatClient(settings.Model)
                .AsBuilder()
                .UseFunctionInvocation()
                .Build();

            cachedKey = apiKey;
        }

        return chatClient;
    }
}
```

### מושגים חשובים מאחורי הקוד

1. **מהו `Dispose()`?**
   לקוחות רשת (כמו `sdkClient` ו-`chatClient`) מחזיקים משאבי מערכת כמו חיבורי HTTP ו-Sockets. כשמחליפים מפתח API ויוצרים לקוח חדש, קוראים ל-`Dispose()` על הלקוחות הישנים כדי **לשחרר מיד את המשאבים** ולמנוע דליפות זיכרון (Memory / Socket Leaks). הסימן `?.` מוודא שהקריאה תתבצע רק אם המשתנה אינו `null`.

2. **מהם `HttpOptions` (`v1beta`) ו-`IChatClient` (`.AsIChatClient` + `.UseFunctionInvocation`)?**
   - **`new HttpOptions { ApiVersion = "v1beta" }`:** ה-SDK של `Google.GenAI` פונה כברירת מחדל ל-`v1`. הכינוי `gemini-flash-latest` ויכולות מתקדמות (כמו `ForJsonSchema` בשלב 5) זמינים בגרסת **`v1beta`**, ולכן מגדירים אותה במפורש.
   - **`.AsIChatClient(settings.Model)`:** המתאם שמחבר את `Google.GenAI.Client` אל הממשק האחיד `IChatClient` של `Microsoft.Extensions.AI` עבור המודל שבחרנו.
   - **`.AsBuilder().UseFunctionInvocation().Build()`:** מוסיף ללקוח שכבת Middleware אוטומטית שתדע להפעיל פונקציות C# (`TravelTools`) כשנגיע לשלב 4.

3. **למה לא פשוט להזריק `IChatClient` ישירות ב-DI (ב-`MauiProgram.cs`)?**
   - **אין מפתח בעליית האפליקציה:** משתמש חדש פותח את האפליקציה לפני שהזין מפתח במסך ההגדרות.
   - **שליפת המפתח אסינכרונית:** ב-DI הרישום והבנאים הם סינכרוניים — אי אפשר לקרוא `await SecureStorage.GetAsync(...)` בתוך בנאי.
   - **החלפת מפתח בלי ריסטארט:** ל-`Google.GenAI.Client` אין מתודת `UpdateKey()`. המפעל מאפשר להחליף מפתח ב-`SettingsPage` ולהמשיך לעבוד מיד.

---

## 2. שירות הטקסט: `IAiTextService` ו-`ChatClientTextService`

![שכבה 2 — שירותים והפשטה אחידה: IAiTextService ו-ChatClientTextService](../Images/Step-03-Gemini-Connection-Flow-block3-block3.png)

### מטרת המחלקה
`ChatClientTextService` (שכבה 2) היא השירות שמדבר מול המודל עבור שאלות בודדות (ללא היסטוריית שיחה). היא אינה מכירה כלל את `Google.GenAI` — היא מקבלת `IChatClient` מהמפעל ו-`ChatOptions` מ-`ChatOptionsFactory`, ומציעה שתי דרכי עבודה:
- **שאלה רגילה (`AskAsync`):** שולחת את השאלה, מחכה עד שכל התשובה מוכנה בשרת, ומחזירה מחרוזת אחת שלמה (`Task<string>`). מתאים לתשובות קצרות או כשרוצים את כל הטקסט בבת אחת.
- **זרימה — Streaming (`StreamAsync`):** השרת מזרים את התשובה בחתיכות קטנות (Chunks) תוך כדי יצירה, והמסך מציג כל מילה מיד כשהיא מגיעה — חוויית משתמש מהירה בהרבה (כמו ChatGPT / Gemini), עם אפשרות לעצור באמצע.

### למה צריך את הממשק `IAiTextService`? אי אפשר לוותר עליו?
אפשר טכנית להזריק ישירות את `ChatClientTextService`, אבל הממשק `IAiTextService` נותן שלושה יתרונות מרכזיים:
1. **בדיקות יחידה נקיות (`AskTripTests`):** בבדיקות של `AskTripViewModel` מזריקים `FakeAiTextService` פשוט (שמחזיר טקסט קבוע או זורק שגיאה מבוקרת) — בלי שום תלות ב-`IChatClientFactory`, במפתח API או באינטרנט.
2. **החלפה לשרת מתווך (Backend Proxy) בעתיד:** באפליקציה אמיתית לפרודקשן, כשעוברים משימוש ישיר ב-SDK לקריאת `HttpClient` מול השרת שלכם, פשוט כותבים `HttpAiTextService : IAiTextService` — ו-`AskTripViewModel` לא משתנה בשורה אחת.
3. **חשיפת חוזה מינימלי:** ה-ViewModel רואה רק את שתי הפעולות שהוא צריך (`AskAsync` ו-`StreamAsync`) ולא נחשף לפרטי המימוש.

### למה גם `ChatClientTextService` מקבל `AiSettings` אם `IChatClientFactory` כבר קיבל אותו?
כל אחד מהם משתמש בחלק אחר מאותו מופע Singleton של `AiSettings`:
- **`GeminiChatClientFactory`** לוקח מ-`AiSettings` רק את **`settings.Model`** כדי לדעת **לאיזה מודל להתחבר** (`.AsIChatClient(settings.Model)`). ה-`IChatClient` עצמו לא שומר בתוכו `Temperature` או `SystemInstruction`.
- **`ChatClientTextService`** לוקח מ-`AiSettings` את **הגדרות ההתנהגות של הקריאה** (`Temperature`, `MaxOutputTokens`, `SystemInstruction`) ומייצר מהן `ChatOptions` נקי דרך `ChatOptionsFactory.Create(settings)` כדי להעביר אותו ל-`GetResponseAsync` / `GetStreamingResponseAsync`.

### שדות ופעולות ב-`ChatClientTextService`

| שם | סוג | תפקיד |
| :--- | :--- | :--- |
| `chatClientFactory` | שדה (`IChatClientFactory`) | מספק את מופע ה-`IChatClient` המוכן לקריאה |
| `settings` | שדה (`AiSettings`) | משמש ליצירת `ChatOptions` נקי דרך `ChatOptionsFactory` |
| `AskAsync(...)` | פעולה (`Task<string>`) | שולחת שאלה ומחזירה תשובה שלמה אחת |
| `StreamAsync(...)` | פעולה (`IAsyncEnumerable<string>`) | שולחת שאלה ומחזירה רצף אסינכרוני של מקטעי טקסט בזמן אמת |

### הקוד: `Services/IAiTextService.cs` ו-`Services/ChatClientTextService.cs`

```csharp
namespace MauiAiApp.Services;

/// <summary>
/// Sends single-turn travel questions to the configured AI model (standard or streaming).
/// </summary>
public interface IAiTextService
{
    /// <summary>
    /// Sends a prompt and returns the complete response text.
    /// </summary>
    Task<string> AskAsync(string prompt, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a prompt and streams response text chunks as they arrive.
    /// </summary>
    IAsyncEnumerable<string> StreamAsync(string prompt, CancellationToken cancellationToken = default);
}
```

```csharp
using System.Runtime.CompilerServices;
using MauiAiApp.Configuration;
using Microsoft.Extensions.AI;

namespace MauiAiApp.Services;

/// <summary>
/// Provider-agnostic text service implemented over <see cref="IChatClient"/>.
/// </summary>
public class ChatClientTextService : IAiTextService
{
    private readonly IChatClientFactory chatClientFactory;
    private readonly AiSettings settings;

    /// <summary>
    /// Initializes a new instance of <see cref="ChatClientTextService"/>.
    /// </summary>
    public ChatClientTextService(IChatClientFactory chatClientFactory, AiSettings settings)
    {
        this.chatClientFactory = chatClientFactory;
        this.settings = settings;
    }

    /// <inheritdoc />
    public async Task<string> AskAsync(string prompt, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prompt))
            throw new ArgumentException("השאלה ריקה.", nameof(prompt));

        IChatClient chatClient = await chatClientFactory.GetChatClientAsync();
        ChatOptions options = ChatOptionsFactory.Create(settings);

        ChatResponse response = await chatClient.GetResponseAsync(prompt, options, cancellationToken);
        return response.Text ?? string.Empty;
    }

    /// <inheritdoc />
    public async IAsyncEnumerable<string> StreamAsync(
        string prompt,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prompt))
            throw new ArgumentException("השאלה ריקה.", nameof(prompt));

        IChatClient chatClient = await chatClientFactory.GetChatClientAsync();
        ChatOptions options = ChatOptionsFactory.Create(settings);

        await foreach (ChatResponseUpdate update in chatClient.GetStreamingResponseAsync(prompt, options, cancellationToken))
        {
            if (!string.IsNullOrEmpty(update.Text))
                yield return update.Text;
        }
    }
}
```

### מושגים חשובים מאחורי הקוד (Streaming ב-C#)
1. **`IAsyncEnumerable<string>`:** רשימה שמגיעה **חתיכה אחרי חתיכה** לאורך זמן (בניגוד ל-`Task<string>` שמחכה עד שהכול מוכן). ה-ViewModel עובר עליה בלולאת **`await foreach`**.
2. **`yield return`:** מחזיר מקטע טקסט אחד בכל פעם למסך וממשיך לחכות למקטע הבא מהשרת — בלי לחסום את ה-UI.
3. **`[EnumeratorCancellation]`:** תכונה של C# שמעבירה את אסימון הביטול (`CancellationToken`) מלולאת ה-`await foreach` שב-ViewModel אל תוך הקריאה ל-Gemini, כך שכפתור **"עצור"** באמת עוצר את הזרם מיד.

---

## 3. טיפול בשגיאות: `MissingApiKeyException` ו-`AiErrors`

![תשתית חוצה-שכבות — כרטיס טיפול בשגיאות (שלב 3)](../Images/Step-03-Gemini-Connection-Flow-block5-block5.png)

כשפונים למודל AI דרך האינטרנט, לא בהכרח שהקריאה תצליח. הפעולה עשויה להיכשל בגלל סיבות שונות כגון מפתח API חסר או שגוי, חריגה ממכסת הקריאות החינמית, שם מודל לא תקין, ביטול הקריאה ע"י המשתמש או ניתוק זמני מהאינטרנט.

**מטרת המחלקה `AiErrors`:** לתרגם חריגות טכניות של .NET ו-HTTP (`MissingApiKeyException`, `OperationCanceledException`, `HttpRequestException` ועוד) להודעות ברורות, מדויקות וידידותיות בעברית שמוצגות למשתמש על המסך.

במיוחד, `HttpRequestException` לא אומר בהכרח *"אין אינטרנט"* — הוא יכול להגיע גם בגלל **מפתח שגוי (`401`/`403`)**, **חריגה מהמכסה החינמית (`429`)**, **שם מודל לא תקין (`404`)** או **בקשה לא תקינה (`400`)**. לכן `AiErrors` בודק את `httpEx.StatusCode`, ורק כשאין קוד HTTP (`null`) מציג הודעת תקלת רשת (עם הסיבה הטכנית בסוגריים כדי שקל יהיה לדבג).

> **קריאה נוספת על קודי שגיאה:**
> - [Google AI Studio — פתרון תקלות וקודי שגיאה ב-Gemini API](https://aistudio.google.com/docs/troubleshooting)
> - [MDN — מדריך קודי הסטטוס של HTTP (400, 401, 403, 404, 429, 500)](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Status)

```csharp
namespace MauiAiApp.Services;

/// <summary>
/// Thrown when an AI call is attempted before an API key has been saved.
/// </summary>
public class MissingApiKeyException : Exception
{
    public MissingApiKeyException()
        : base("לא נמצא מפתח API. עברו ללשונית ההגדרות ושמרו מפתח.")
    {
    }
}
```

```csharp
using System.Net;

namespace MauiAiApp.Services;

/// <summary>
/// Translates low-level AI and HTTP exceptions into clear, user-facing Hebrew messages.
/// </summary>
public static class AiErrors
{
    /// <summary>
    /// Converts an exception thrown during an AI request into a friendly message.
    /// </summary>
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
```

---

## 4. ה-ViewModel: `ViewModels/AskTripViewModel.cs`

![שכבה 1 — תצוגה ו-MVVM: AskTripPage ו-AskTripViewModel](../Images/Step-03-Gemini-Connection-Flow-block2-block2.png)

`AskTripViewModel` יורש מ-`BaseViewModel` ומחבר בין מסך `AskTripPage` לבין `IAiTextService`.

### פקודות ה-ViewModel (`ICommand`)

| פקודה | פעולה מופעלת | תנאי `CanExecute` | תיאור |
| :--- | :--- | :--- | :--- |
| `AskCommand` | `AskAsync()` | `!IsLoading` ו-`Prompt` לא ריק | שולח שאלה רגילה ומציג את התשובה המלאה |
| `StreamCommand` | `StreamAsync()` | `!IsLoading` ו-`Prompt` לא ריק | מזרים את התשובה מילה-אחרי-מילה בזמן אמת |
| `StopCommand` | `Stop()` | `IsLoading == true` | מפעיל `cancellation?.Cancel()` לעצירת הזרימה |

```csharp
using System.Windows.Input;
using MauiAiApp.Services;

namespace MauiAiApp.ViewModels;

/// <summary>
/// ViewModel for AskTripPage supporting both standard and streaming AI responses.
/// </summary>
public class AskTripViewModel : BaseViewModel
{
    private readonly IAiTextService aiTextService;
    private CancellationTokenSource? cancellation;

    /// <summary>
    /// Initializes commands and injects the provider-agnostic text service.
    /// </summary>
    public AskTripViewModel(IAiTextService aiTextService)
    {
        this.aiTextService = aiTextService;
        AskCommand = new Command(async () => await AskAsync(), CanSubmit);
        StreamCommand = new Command(async () => await StreamAsync(), CanSubmit);
        StopCommand = new Command(Stop, () => IsLoading);
    }

    private string prompt = string.Empty;

    /// <summary>
    /// The travel question entered by the user.
    /// </summary>
    public string Prompt
    {
        get => prompt;
        set
        {
            if (prompt == value)
                return;
            prompt = value;
            OnPropertyChanged();
            ((Command)AskCommand).ChangeCanExecute();
            ((Command)StreamCommand).ChangeCanExecute();
        }
    }

    private string answer = string.Empty;

    /// <summary>
    /// The AI response text displayed on screen (updated incrementally during streaming).
    /// </summary>
    public string Answer
    {
        get => answer;
        set
        {
            if (answer == value)
                return;
            answer = value;
            OnPropertyChanged();
        }
    }

    private int chunkCount;

    /// <summary>
    /// Number of text chunks received during the latest streaming call.
    /// </summary>
    public int ChunkCount
    {
        get => chunkCount;
        set
        {
            if (chunkCount == value)
                return;
            chunkCount = value;
            OnPropertyChanged();
        }
    }

    /// <summary>Command for sending a standard (non-streaming) question.</summary>
    public ICommand AskCommand { get; }

    /// <summary>Command for sending a streaming question.</summary>
    public ICommand StreamCommand { get; }

    /// <summary>Command for canceling an active streaming request.</summary>
    public ICommand StopCommand { get; }

    /// <summary>
    /// Returns true when the prompt is not empty and no request is currently running.
    /// </summary>
    private bool CanSubmit() => !IsLoading && !string.IsNullOrWhiteSpace(Prompt);

    /// <summary>
    /// Re-evaluates command CanExecute states whenever IsLoading changes.
    /// </summary>
    protected override void OnIsLoadingChanged()
    {
        ((Command)AskCommand).ChangeCanExecute();
        ((Command)StreamCommand).ChangeCanExecute();
        ((Command)StopCommand).ChangeCanExecute();
    }

    /// <summary>
    /// Sends the prompt and waits for the full AI answer.
    /// </summary>
    public async Task AskAsync()
    {
        if (!CanSubmit())
            return;

        IsLoading = true;
        ErrorMessage = string.Empty;
        Answer = string.Empty;
        ChunkCount = 0;

        try
        {
            Answer = await aiTextService.AskAsync(Prompt);
        }
        catch (Exception ex)
        {
            ErrorMessage = AiErrors.ToFriendlyMessage(ex);
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Streams the AI answer chunk by chunk and supports cancellation via Stop().
    /// </summary>
    public async Task StreamAsync()
    {
        if (!CanSubmit())
            return;

        cancellation = new CancellationTokenSource();
        IsLoading = true;
        ErrorMessage = string.Empty;
        Answer = string.Empty;
        ChunkCount = 0;

        try
        {
            await foreach (string chunk in aiTextService.StreamAsync(Prompt, cancellation.Token))
            {
                Answer += chunk;
                ChunkCount++;
            }
        }
        catch (OperationCanceledException)
        {
            // User clicked Stop — keep the partial text already received.
        }
        catch (Exception ex)
        {
            ErrorMessage = AiErrors.ToFriendlyMessage(ex);
        }
        finally
        {
            cancellation.Dispose();
            cancellation = null;
            IsLoading = false;
        }
    }

    /// <summary>
    /// Cancels the currently running streaming request, if any.
    /// </summary>
    public void Stop()
    {
        cancellation?.Cancel();
    }
}
```

---

## 5. המסך: `Views/AskTripPage.xaml` ו-`AskTripPage.xaml.cs`

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:vm="clr-namespace:MauiAiApp.ViewModels"
             x:Class="MauiAiApp.Views.AskTripPage"
             x:DataType="vm:AskTripViewModel"
             Title="שאל מדריך">

    <ScrollView>
        <VerticalStackLayout Padding="20" Spacing="12">
            <Label Text="שאל את מדריך הטיולים"
                   Style="{StaticResource SubHeadline}"
                   LineBreakMode="WordWrap" />

            <Editor AutomationId="TripPromptEditor"
                    Placeholder="למשל: מה מומלץ לראות ברומא ביומיים?"
                    Text="{Binding Prompt}"
                    AutoSize="TextChanges"
                    MinimumHeightRequest="90" />

            <HorizontalStackLayout Spacing="10">
                <Button AutomationId="AskTripButton"
                        Text="שאל (רגיל)"
                        Command="{Binding AskCommand}" />
                <Button AutomationId="StreamTripButton"
                        Text="שאל בזרימה (Streaming)"
                        Command="{Binding StreamCommand}" />
                <Button AutomationId="StopStreamButton"
                        Text="עצור"
                        Command="{Binding StopCommand}" />
            </HorizontalStackLayout>

            <ActivityIndicator IsRunning="{Binding IsLoading}"
                               IsVisible="{Binding IsLoading}" />

            <Label Text="{Binding ErrorMessage}"
                   TextColor="Red"
                   IsVisible="{Binding HasError}" />

            <Border Padding="14" StrokeShape="RoundRectangle 10">
                <Label AutomationId="TripAnswerLabel"
                       Text="{Binding Answer}" />
            </Border>
        </VerticalStackLayout>
    </ScrollView>
</ContentPage>
```

```csharp
using MauiAiApp.ViewModels;

namespace MauiAiApp.Views;

public partial class AskTripPage : ContentPage
{
    public AskTripPage(AskTripViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
```

---

## 6. רישום ב-DI (`MauiProgram.cs`) ועדכון `AppShell.xaml`

### א. תוספות ב-`MauiProgram.cs` (מסומנות במרקר)

<pre dir="ltr" style="direction:ltr;text-align:left;background:#f8fafc;border:1px solid #cbd5e1;border-radius:8px;padding:12px 14px;white-space:pre-wrap;overflow-wrap:anywhere;font-size:12.5px;line-height:1.55;"><code>private static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
{
    // ... הושמט לצורך בהירות (AiSettings, ISecureStorage, IApiKeyService משלבים 1-2)

    <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">builder.Services.AddSingleton&lt;IChatClientFactory, GeminiChatClientFactory&gt;();</mark>
    <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">builder.Services.AddSingleton&lt;IAiTextService, ChatClientTextService&gt;();</mark>
    return builder;
}

private static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
{
    // ... הושמט לצורך בהירות (SettingsViewModel משלב 2)
    <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">builder.Services.AddTransient&lt;AskTripViewModel&gt;();</mark>
    return builder;
}

private static MauiAppBuilder RegisterViews(this MauiAppBuilder builder)
{
    // ... הושמט לצורך בהירות (SettingsPage משלב 2)
    <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">builder.Services.AddTransient&lt;AskTripPage&gt;();</mark>
    return builder;
}</code></pre>

### ב. תוספת הטאב "שאל מדריך" ב-`AppShell.xaml` (מסומנת במרקר)

<pre dir="ltr" style="direction:ltr;text-align:left;background:#f8fafc;border:1px solid #cbd5e1;border-radius:8px;padding:12px 14px;white-space:pre-wrap;overflow-wrap:anywhere;font-size:12.5px;line-height:1.55;"><code>    &lt;FlyoutItem Title="תכנון טיול" FlyoutDisplayOptions="AsSingleItem"&gt;
        &lt;!-- ... הושמט לצורך בהירות (Tab "בית" משלבים קודמים) --&gt;
        <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">&lt;Tab Title="שאל מדריך"&gt;
            &lt;ShellContent Title="שאל מדריך"
                          ContentTemplate="{DataTemplate views:AskTripPage}"
                          Route="AskTripPage" /&gt;
        &lt;/Tab&gt;</mark>
    &lt;/FlyoutItem&gt;</code></pre>

---

## שאלות בקרה
1. למה `GeminiChatClientFactory` היא המחלקה היחידה שמייבאת את `Google.GenAI`, ולמה שמה מסתיים ב-`Factory`?
2. מה ההבדל בין `AskAsync` ל-`StreamAsync`, ואיך `CancellationTokenSource` מאפשר לעצור Streaming באמצע בלי שהאפליקציה תקרוס?
3. למה קוראים ל-`Dispose()` על `sdkClient` ו-`chatClient` כאשר מפתח ה-API משתנה?
