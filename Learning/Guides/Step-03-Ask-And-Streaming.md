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

**מערכת היחסים בין `AiSettings`, `ChatOptions` ו-`GeminiChatClientFactory`:**
עד שלב 2 בנינו את התשתית בלי לדבר עם שרת AI אמיתי: ב-**שלב 1** הגדרנו את `AiSettings` ו-`ChatOptionsFactory`, וב-**שלב 2** שמרנו את מפתח ה-API בצורה מוצפנת ב-`IApiKeyService`.
**בשלב 3 אנחנו מחברים לראשונה את האפליקציה ל-Gemini בפועל:**

![תרשים חיבור ל-Gemini: AiSettings, ChatOptions ו-GeminiChatClientFactory](../Images/Step-03-Gemini-Connection-Flow-overview.png)

- **`AiSettings` (Singleton):** מקור האמת היחיד להגדרות (`Model`, `Temperature`, `MaxOutputTokens`, `SystemInstruction`) — לא תלוי ב-Google SDK ולא מחזיק מפתח API.
- **`ChatOptions` (נוצר דרך `ChatOptionsFactory.Create(settings)`):** אובייקט הגדרות נקי **לקריאה בודדת** שמעתיק את הערכים מ-`AiSettings` ומאפשר לכל שירות להוסיף הגדרות ייחודיות (כמו כלים או JSON Schema בשלבים הבאים) בלי לשנות את `AiSettings`.
- **`GeminiChatClientFactory` (מממש `IChatClientFactory`):** המחלקה היחידה בפרויקט שמייבאת את `Google.GenAI`. היא לוקחת את המפתח מ-`IApiKeyService.GetKeyAsync()` ואת שם המודל מ-`settings.Model`, יוצרת `new Client(apiKey, v1beta)`, ועוטפת אותו ב-`.AsIChatClient(settings.Model)` כדי להחזיר **`IChatClient`** אחיד.
- **`ChatClientTextService`:** מפגיש בין שני הענפים — לוקח את `IChatClient` מהמפעל ואת `ChatOptions` מה-Factory, ושולח את השאלה ל-Gemini (`GetResponseAsync` או `GetStreamingResponseAsync`).

---

### חלק ב': מה המשתמש מקבל בסוף השלב? (`AskTripPage`)
מסך **"שאל מדריך" (`AskTripPage`)** שבו המשתמש שואל שאלת טיולים (למשל *"מה מומלץ לראות ברומא ביומיים?"*) ויכול לבחור בין:
- **שאל (רגיל):** מחכה לתשובה מלאה אחת (`GetResponseAsync`).
- **שאל בזרימה (Streaming):** התשובה נכתבת מילה אחרי מילה בזמן אמת (`GetStreamingResponseAsync`), עם כפתור **"עצור"** (`CancellationTokenSource`).

![צילום מסך חי של AskTripPage בסוף השלב](../Images/AskTripPage-live.png)

**איך הזרימה עובדת (צעד אחר צעד)?**
1. המשתמש מקליד שאלה ב-`AskTripPage` ולוחץ **"שאל"** או **"שאל בזרימה"**.
2. `AskTripViewModel` בודק `CanSubmit()`, מדליק `IsLoading = true` וקורא ל-`IAiTextService.AskAsync` או `StreamAsync`.
3. `ChatClientTextService` מבקש `IChatClient` מ-`IChatClientFactory` (`GeminiChatClientFactory`, המחלקה היחידה שמייבאת את `Google.GenAI` וקוראת ל-`.AsIChatClient(settings.Model)`).
4. ב-Streaming, `ChatClientTextService` מחזיר כל מקטע טקסט (`update.Text`) עם `yield return` ו-`[EnumeratorCancellation]`, וה-ViewModel מצרף אותו ל-`Answer` בלולאת `await foreach`.
5. לחיצה על **"עצור"** מפעילה `cancellation.Cancel()`, עוצרת את הזרם מיד בלי קריסה ומשאירה את הטקסט שכבר התקבל.

**מה בונים בפועל בשלב הזה?**
- `Helpers/MissingApiKeyException.cs`, `Helpers/AiErrors.cs`.
- `Services/IChatClientFactory.cs`, `Services/GeminiChatClientFactory.cs`.
- `Services/IAiTextService.cs`, `Services/ChatClientTextService.cs`.
- `ViewModels/AskTripViewModel.cs`, `Views/AskTripPage.xaml` + בדיקות `Step03/AskTripTests.cs`.

---

## 1. למה צריך `IChatClientFactory` ולא פשוט להזריק `IChatClient` ב-DI (עם `UpdateKey`)?

1. **ל-`Google.GenAI.Client` אין פעולת `UpdateKey()`:** הוא מקבל את מפתח ה-API בבנאי בלבד (`new Client(apiKey: apiKey)`). כדי להחליף מפתח חייבים לעשות `Dispose()` וליצור חדש.
2. **DI הוא סינכרוני, אבל `SecureStorage` אסינכרוני:** בעליית האפליקציה עוד אי אפשר לקרוא `await SecureStorage.GetAsync(...)`, ולרוב למשתמש חדש עדיין אין מפתח בכלל.
3. **מסך ההגדרות לא מכיר את Gemini:** `GeminiChatClientFactory` בודק אוטומטית `if (chatClient is null || cachedKey != apiKey)` ויוצר `IChatClient` חדש אם המפתח השתנה.

```csharp
using Google.GenAI;
using Google.GenAI.Types;
using MauiAiApp.Configuration;
using Microsoft.Extensions.AI;

namespace MauiAiApp.Services;

public class GeminiChatClientFactory : IChatClientFactory
{
    private readonly IApiKeyService apiKeyService;
    private readonly AiSettings settings;
    private Client? sdkClient;
    private IChatClient? chatClient;
    private string? cachedKey;

    public GeminiChatClientFactory(IApiKeyService apiKeyService, AiSettings settings)
    {
        this.apiKeyService = apiKeyService;
        this.settings = settings;
    }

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
            chatClient = sdkClient.AsIChatClient(settings.Model);
            cachedKey = apiKey;
        }

        return chatClient;
    }
}
```

---

## 2. `ChatClientTextService` — שאלה רגילה ו-Streaming באותו שירות

### לפני הקוד: מה עושים `IAsyncEnumerable<string>`, `yield return` ו-`[EnumeratorCancellation]`?
- **`IAsyncEnumerable<string>`:** רשימה שכל איבר שלה מגיע מהרשת בעתיד; עוברים עליה ב-`await foreach`.
- **`yield return update.Text`:** משחרר כל מקטע טקסט למסך ברגע שהוא מגיע, בלי לחכות לסוף התשובה.
- **`[EnumeratorCancellation]`:** מחבר את ה-`CancellationToken` למתודת הזרימה כדי שכפתור "עצור" יבטל גם את קריאת הרשת.

```csharp
using System.Runtime.CompilerServices;
using MauiAiApp.Configuration;
using Microsoft.Extensions.AI;

namespace MauiAiApp.Services;

public class ChatClientTextService : IAiTextService
{
    private readonly IChatClientFactory chatClientFactory;
    private readonly AiSettings settings;

    public ChatClientTextService(IChatClientFactory chatClientFactory, AiSettings settings)
    {
        this.chatClientFactory = chatClientFactory;
        this.settings = settings;
    }

    public async Task<string> AskAsync(string prompt, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prompt))
            throw new ArgumentException("השאלה ריקה.", nameof(prompt));

        var chatClient = await chatClientFactory.GetChatClientAsync();
        var options = ChatOptionsFactory.Create(settings);

        var response = await chatClient.GetResponseAsync(prompt, options, cancellationToken);
        return response.Text ?? string.Empty;
    }

    public async IAsyncEnumerable<string> StreamAsync(
        string prompt,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prompt))
            throw new ArgumentException("השאלה ריקה.", nameof(prompt));

        var chatClient = await chatClientFactory.GetChatClientAsync();
        var options = ChatOptionsFactory.Create(settings);

        await foreach (var update in chatClient.GetStreamingResponseAsync(prompt, options, cancellationToken))
        {
            if (!string.IsNullOrEmpty(update.Text))
                yield return update.Text;
        }
    }
}
```

## 3. טיפול חכם בשגיאות רשת ו-HTTP (`Helpers/AiErrors.cs`)

כשפונים ל-Gemini (או לכל ספק AI) דרך האינטרנט, `HttpRequestException` לא אומר בהכרח *"אין אינטרנט"* — הוא עלול להגיע גם בגלל **מפתח שגוי (`401`/`403`)**, **חריגה מהמכסה החינמית (`429`)**, **שם מודל לא תקין (`404`)** או **בקשה לא תקינה (`400`)**.

לכן ב-`AiErrors` מפרידים לפי `httpEx.StatusCode`, ורק כשאין קוד HTTP (`null`) מציגים הודעת תקלת רשת (עם הסיבה הטכנית בסוגריים כדי שקל יהיה לדבג):

```csharp
using System.Net;

namespace MauiAiApp.Services;

public static class AiErrors
{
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

### תצוגת המסך (`AskTripPage`) — צילום מסך חי מאמולטור Android
![צילום מסך חי של AskTripPage מאמולטור Android](../Images/AskTripPage-live.png)

## שאלות בקרה
1. למה `GeminiChatClientFactory` היא המחלקה היחידה שמייבאת את `Google.GenAI`?
2. איך `CancellationTokenSource` מאפשר לעצור Streaming באמצע בלי שהאפליקציה תקרוס?
