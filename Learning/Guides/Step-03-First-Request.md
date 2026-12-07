# מדריך 3 · בקשה ראשונה ל-AI: חיבור Gemini ל-`IChatClient` (שאלה ← תשובה)

**דרך עבודה:** `IChatClient.GetResponseAsync` (`Microsoft.Extensions.AI` מעל `Google.GenAI`) — בקשה אחת, תשובה אחת.

## המטרה והזרימה

**מה המשתמש מקבל בסוף השלב?**
מסך "שאלה ותשובה" (`AskPage`): המשתמש מקליד שאלה, רואה מחוון טעינה (`ActivityIndicator`) בזמן ההמתנה, ומקבל תשובה מ-Gemini (או הודעת שגיאה ברורה אם אין מפתח / אין אינטרנט).

**איך הזרימה עובדת (צעד אחר צעד)?**
1. המשתמש מקליד שאלה ב-`AskPage` ולוחץ **"שלח"**.
2. המסך מפעיל ב-Binding את `AskCommand` ב-`AskViewModel` (אין קוד AI במסך עצמו).
3. `AskViewModel` מדליק `IsLoading = true` וקורא ל-`IAiTextService.AskAsync(prompt)`.
4. `ChatClientTextService` מבקש `IChatClient` מוכן מ-`IChatClientFactory` (אצלנו `GeminiChatClientFactory`, ששולף את מפתח ה-API מ-`IApiKeyService` ומחבר את `Google.GenAI.Client` דרך `.AsIChatClient(settings.Model)`).
5. השירות שולח את השאלה דרך המתודה האחידה `chatClient.GetResponseAsync(prompt, options)` ומחזיר את `response.Text` אל `AskViewModel`, שמוצג מיד על המסך.

**מה בונים בפועל בשלב הזה?**
- חיבור Gemini לתבנית האחידה: `IChatClientFactory`, `GeminiChatClientFactory` ו-`MissingApiKeyException`.
- שירות שאלה-תשובה (תואם לכל ספק!): `IAiTextService` ו-`ChatClientTextService`.
- הודעות שגיאה ידידותיות ומסך ראשון: `AiErrors`, `AskViewModel` ו-`AskPage.xaml`.

## 1. חיבור Gemini אל `IChatClient` — למה צריך `IChatClientFactory` ולא פשוט להזריק `IChatClient` ב-DI (עם `UpdateKey`)?

שאלה מצוינת שכל מפתח שואל: למה לא לרשום `IChatClient` ישירות ב-`MauiProgram.cs`, ואם המשתמש מחליף מפתח פשוט לקרוא לפעולה `UpdateKey()`?

יש לזה **3 סיבות פשוטות ופרקטיות**:

1. **ל-`Client` של Google (ולרוב ספקי ה-AI) אין פעולת `UpdateKey()`:**
   המחלקה `Google.GenAI.Client` מקבלת את מפתח ה-API **בבנאי בלבד** (`new Client(apiKey: apiKey)`), וממנה יוצרים `client.AsIChatClient(settings.Model)`. אחרי שנוצר `Client`, אי אפשר לשנות לו מפתח — כדי להחליף מפתח חייבים לסגור את הישן (`Dispose`) וליצור חדש.
2. **אי אפשר לקרוא מ-`SecureStorage` בזמן שהאפליקציה רק עולה:**
   הרישום ב-DI (`MauiProgram.cs`) רץ בצורה **סינכרונית** בהפעלת האפליקציה, אבל קריאת מפתח מ-`SecureStorage` היא **אסינכרונית** (`await`). בנוסף, כשמשתמש פותח את האפליקציה בפעם הראשונה — **עדיין אין לו מפתח שמור בכלל**.
   לכן ה-Factory (`GetChatClientAsync()`) יוצר את ה-`IChatClient` רק ברגע שבאמת שולחים בקשה ל-AI.
3. **מסך ההגדרות לא צריך להכיר שום ספק AI — והחלפת ספק הופכת לקלה:**
   - מסך ההגדרות (`SettingsViewModel`) מדבר **רק** עם `IApiKeyService`. בכל פנייה ל-AI, ה-Factory בודק לבד `if (chatClient is null || cachedKey != apiKey)` — ואם המשתמש החליף מפתח, הוא יוצר `IChatClient` חדש אוטומטית.
   - **בונוס ענק:** מכיוון שהממשק `IChatClientFactory` מחזיר `IChatClient` כללי (ולא `Google.GenAI.Client`), אם תרצו לעבור ל-OpenAI או ל-Claude (מדריך 8) — תחליפו **רק** את מחלקת ה-Factory!

**לסיכום במשפט אחד:** `GeminiChatClientFactory` הוא הנקודה **היחידה** בכל האפליקציה שמכירה את `Google.GenAI` — הוא יוצר `Client`, עוטף אותו ב-`.AsIChatClient(settings.Model)`, ומחליף אותו אוטומטית אם המפתח השתנה.

```csharp
using Microsoft.Extensions.AI;

namespace MauiAiApp.Services;

/// <summary>
/// יוצר IChatClient מוכן לעבודה (עבור Gemini, OpenAI, Claude או Ollama).
/// קורא את מפתח ה-API אסינכרונית מ-SecureStorage ומחליף את ה-Client אוטומטית אם המפתח השתנה.
/// </summary>
public interface IChatClientFactory
{
    Task<IChatClient> GetChatClientAsync();
}
```

```csharp
using Google.GenAI;
using MauiAiApp.Configuration;
using Microsoft.Extensions.AI;

namespace MauiAiApp.Services;

/// <summary>
/// המימוש של IChatClientFactory עבור Google Gemini.
/// זו המחלקה היחידה בפרויקט שמייבאת את Google.GenAI!
/// </summary>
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
        string? apiKey = await apiKeyService.GetAsync();
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new MissingApiKeyException();

        // יוצרים Client חדש רק אם אין עדיין, או שהמפתח הוחלף במסך ההגדרות
        if (chatClient is null || cachedKey != apiKey)
        {
            chatClient?.Dispose();
            sdkClient?.Dispose();

            sdkClient = new Client(apiKey: apiKey);
            chatClient = sdkClient.AsIChatClient(settings.Model);
            cachedKey = apiKey;
        }

        return chatClient;
    }
}
```

ואם אין מפתח - חריגה ייעודית עם הודעה בעברית:

```csharp
namespace MauiAiApp.Services;

/// <summary>נזרקת כשמנסים לפנות ל-AI לפני ששמרו מפתח.</summary>
public class MissingApiKeyException : Exception
{
    public MissingApiKeyException()
        : base("לא נמצא מפתח API. היכנסו למסך ההגדרות ושמרו מפתח.")
    {
    }
}
```

## 2. השירות: `IAiTextService` ו-`ChatClientTextService`

### לפני הקוד: למה ממשק (`Interface`) ומה כל חלק עושה?
- **למה `IAiTextService`?** ה-ViewModel מכיר רק את הממשק (`AskAsync`), ולא תלוי באף ספק. בבדיקות יחידה מזריקים `FakeAiTextService` (בלי אינטרנט).
- **שימו לב ל-`ChatClientTextService`:** המחלקה הזו **בכלל לא מייבאת את `Google.GenAI`!** היא מדברת רק עם `IChatClient` ו-`ChatOptionsFactory` — לכן היא תעבוד זהה גם מול Gemini, גם מול OpenAI וגם מול Claude.
- **מה זה `CancellationToken`?** "אסימון ביטול" שמאפשר לעצור בקשת רשת באמצע (נראה אותו בפעולה בשלב 5).
- **מה זה `response.Text`?** מאפיין של `ChatResponse` ב-`Microsoft.Extensions.AI` שמחזיר ישירות את טקסט התשובה.

### הקוד: `Services/IAiTextService.cs` ו-`Services/ChatClientTextService.cs`

```csharp
namespace MauiAiApp.Services;

/// <summary>שירות טקסט פשוט: שאלה אחת -> תשובה אחת.</summary>
public interface IAiTextService
{
    Task<string> AskAsync(string prompt, CancellationToken cancellationToken = default);
}
```

```csharp
using MauiAiApp.Configuration;

namespace MauiAiApp.Services;

/// <summary>
/// דרך עבודה 1: קריאה אחת ל-IChatClient.GetResponseAsync.
/// עובד מול כל ספק AI (Gemini, OpenAI, Claude, Ollama) בלי לשנות שורה!
/// </summary>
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
}
```

- `chatClient.GetResponseAsync(...)` — המתודה האחידה של `Microsoft.Extensions.AI`.
- `CancellationToken` — מאפשר לבטל בקשה (נשתמש בזה בשלב 5).
- לא ה-ViewModel **ולא** השירות מכירים את `Google.GenAI` — רק `GeminiChatClientFactory`.

## 3. הודעות שגיאה ידידותיות (`AiErrors`)

### לפני הקוד: למה צריך מחלקה כזו?
כשהפנייה לרשת נכשלת, C# זורק חריגות טכניות באנגלית (`HttpRequestException`, `OperationCanceledException` וכו') שמשתמש רגיל לא מבין.
`AiErrors.ToFriendlyMessage` משתמש ב-`switch expression` של C# כדי לתרגם כל סוג חריגה להודעה קצרה וברורה בעברית.

### הקוד: `Services/AiErrors.cs`

```csharp
namespace MauiAiApp.Services;

/// <summary>הופכת חריגות טכניות להודעה ידידותית למשתמש.</summary>
public static class AiErrors
{
    public static string ToFriendlyMessage(Exception exception)
    {
        return exception switch
        {
            MissingApiKeyException => "לא הוגדר מפתח API. עברו למסך ההגדרות.",
            OperationCanceledException => "הפעולה בוטלה.",
            HttpRequestException => "אין חיבור לאינטרנט או שהשרת לא זמין.",
            ArgumentException => exception.Message,
            _ => $"משהו השתבש בפנייה ל-AI: {exception.Message}"
        };
    }
}
```

## 4. `AskViewModel` — ניהול מסך השאלה והתשובה

### לפני הקוד: איך ה-ViewModel מנהל טעינה ושגיאות?
- `CanAsk()` דואג שכפתור "שלח" יהיה פעיל **רק** כשהמשתמש הקליד שאלה ואיננו באמצע טעינה.
- בתוך `AskAsync()` משתמשים ב-`try / catch / finally`:
  - ב-`try` שולחים את השאלה ומציבים את התוצאה ב-`Answer`.
  - ב-`catch` מתרגמים כל שגיאה להודעה ברורה דרך `AiErrors.ToFriendlyMessage`.
  - ב-`finally` מכבים תמיד `IsLoading = false` — גם אם הצליח וגם אם נכשל, כדי שמחוון הטעינה לעולם לא "ייתקע".

### הקוד: `ViewModels/AskViewModel.cs`

```csharp
using System.Windows.Input;
using MauiAiApp.Services;

namespace MauiAiApp.ViewModels;

public class AskViewModel : BaseViewModel
{
    private readonly IAiTextService aiTextService;

    public AskViewModel(IAiTextService aiTextService)
    {
        this.aiTextService = aiTextService;
        AskCommand = new Command(async () => await AskAsync(), CanAsk);
    }

    private string prompt = string.Empty;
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
        }
    }

    private string answer = string.Empty;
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

    public ICommand AskCommand { get; }

    private bool CanAsk()
    {
        return !IsLoading && !string.IsNullOrWhiteSpace(Prompt);
    }

    protected override void OnIsLoadingChanged()
    {
        ((Command)AskCommand).ChangeCanExecute();
    }

    public async Task AskAsync()
    {
        if (!CanAsk())
            return;

        IsLoading = true;
        ErrorMessage = string.Empty;
        Answer = string.Empty;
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
}
```

הדפוס שחוזר בכל ה-ViewModels של הפרויקט:
1. `if (!CanAsk()) return;` - הגנה כפולה, גם אם מישהו קורא למתודה ישירות.
2. `IsLoading = true` ← ה-ActivityIndicator מסתובב והכפתור מושבת (`ChangeCanExecute`).
3. `try` / `catch` ← שגיאה הופכת ל-`ErrorMessage`, האפליקציה לא קורסת.
4. `finally` ← `IsLoading = false` תמיד, גם אחרי שגיאה.

## 5. AskPage

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:vm="clr-namespace:MauiAiApp.ViewModels"
             x:Class="MauiAiApp.Views.AskPage"
             x:DataType="vm:AskViewModel"
             Title="שאלה">

    <ScrollView>
        <VerticalStackLayout Padding="20" Spacing="12">
            <Label Text="שאלו את ה-AI" Style="{StaticResource SubHeadline}" />

            <Editor Placeholder="למשל: מה ההבדל בין class ל-interface?"
                    Text="{Binding Prompt}"
                    AutoSize="TextChanges"
                    MinimumHeightRequest="100" />

            <Button Text="שליחה" Command="{Binding AskCommand}" />

            <ActivityIndicator IsRunning="{Binding IsLoading}" IsVisible="{Binding IsLoading}" />
            <Label Text="{Binding ErrorMessage}" TextColor="Red" IsVisible="{Binding HasError}" />

            <Border Padding="12" StrokeShape="RoundRectangle 8">
                <Label Text="{Binding Answer}" />
            </Border>
        </VerticalStackLayout>
    </ScrollView>

</ContentPage>
```

## 6. רישום ב-DI

ב-`AddAiServices`:

```csharp
services.AddSingleton<IChatClientFactory, GeminiChatClientFactory>();
services.AddSingleton<IAiTextService, ChatClientTextService>();
```

ב-`MauiProgram`:

```csharp
builder.Services.AddTransient<AskViewModel>();
builder.Services.AddTransient<AskPage>();
```

ובשרשרת: `AskPage` ← צריך `AskViewModel` ← צריך `IAiTextService` ← צריך `IChatClientFactory` + `AiSettings` ← צריך `IApiKeyService` ← צריך `ISecureStorage`. מיכל ה-DI פותר את כל השרשרת לבד.

## 7. הרצה
1. ודאו שיש מפתח שמור (לשונית הגדרות).
2. לשונית **שאלה** ← כתבו "מה ההבדל בין class ל-interface?" ← שליחה.
3. נסו גם בלי מפתח (מחקו אותו) - אמורה להופיע הודעה ידידותית, לא קריסה.

## 8. בדיקות - אילו Skip למחוק
1. `CompletedStep` ← `3`.
2. בקובץ `Step03/AskTests.cs` מחקו את כל ה-`Skip` של `"שלב 3 - דוגמה"` (6 בדיקות).
3. `dotnet test`.

הבדיקות משתמשות ב-`Fakes/FakeAiTextService.cs` - שירות שמחזיר תשובה קבועה ושומר את השאלות. כך בודקים את ה-ViewModel בלי אינטרנט ובלי מפתח.

## משימת יישום · מסך מתרגם

<div class="task" markdown="1">

**מה לבנות (בדומה ל-AskViewModel ו-AskPage):**

1. `ViewModels/TranslatorViewModel.cs` שיורש מ-`BaseViewModel` ומקבל `IAiTextService` בבנאי:
   - `SourceText` (string) - הטקסט לתרגום. שינוי שלו מעדכן את ה-CanExecute.
   - `TargetLanguage` (string) - ברירת מחדל `"אנגלית"`.
   - `TranslatedText` (string) - התוצאה.
   - `TranslateCommand` - מושבת כשהטקסט ריק או באמצע טעינה.
   - `public async Task TranslateAsync()` - בונה prompt שמכיל את הטקסט ואת שפת היעד, שולח ל-`AskAsync`, ומציב את התשובה ב-`TranslatedText`. שגיאות דרך `AiErrors.ToFriendlyMessage`.
2. `Views/TranslatorPage.xaml` - Entry לטקסט, Picker או Entry לשפה, כפתור, ActivityIndicator, תוצאה.
3. רישום ב-`MauiProgram` ולשונית חדשה "מתרגם" ב-`AppShell.xaml`.

**רמז ל-prompt:** `$"תרגם ל{TargetLanguage}. החזר רק את התרגום, בלי הסברים:\n{SourceText}"`

**בדיקות:** הוסיפו `3` ל-`TaskSteps` (למשל `<TaskSteps>2;3</TaskSteps>`), ומחקו את ה-`Skip` בקובץ `Step03/TranslatorTaskTests.cs` (4 בדיקות).

</div>

## שאלות לחשיבה
- מה היה קורה אם היינו כותבים `new ChatClientTextService(...)` בתוך ה-ViewModel? איך היינו בודקים אותו?
- למה ה-Factory הוא Singleton? מה היה קורה אם היה Transient?
- למה `IsLoading = false` נמצא ב-`finally` ולא בסוף ה-`try`?
