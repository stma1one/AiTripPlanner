# מדריך 3 · בקשה ראשונה ל-AI: שאלה ← תשובה

**Branch:** `step-03-first-request` · **ממשיך מ:** `step-02-api-key`
**דרך עבודה:** `client.Models.GenerateContentAsync` - בקשה אחת, תשובה אחת.

## המטרה
- ליצור את ה-`Client` של Google.GenAI בצורה נכונה (עם המפתח מהשלב הקודם).
- ליצור שירות AI מאחורי **interface** ולהזריק אותו ל-ViewModel.
- מסך "שאלה" ראשון עם `ActivityIndicator` והודעות שגיאה ידידותיות.

## הזרימה

```plantuml
@startuml
actor Student
participant AskPage
participant AskViewModel
participant "IAiTextService\n(GeminiTextService)" as Svc
participant GeminiClientFactory
participant IApiKeyService
participant "Gemini API" as API
Student -> AskPage : types + taps Send
AskPage -> AskViewModel : AskCommand
AskViewModel -> Svc : AskAsync(prompt)
Svc -> GeminiClientFactory : GetClientAsync()
GeminiClientFactory -> IApiKeyService : GetAsync()
Svc -> API : GenerateContentAsync(model, prompt, config)
API --> Svc : response.Text
Svc --> AskViewModel : answer
AskViewModel --> AskPage : Answer (binding)
@enduml
```

## 1. למה Factory ולא לרשום Client ב-DI?
ה-`Client` צריך מפתח. המפתח נקרא **אסינכרונית** מ-SecureStorage, ויכול להשתנות כשהמשתמש שומר מפתח חדש. בזמן בניית מיכל ה-DI עוד אין לנו מפתח.
לכן רושמים **Factory** שיוצר את ה-Client ברגע הראשון שצריך אותו, ושומר אותו לשימוש חוזר:

```csharp
using Google.GenAI;

namespace MauiAiApp.Services;

/// <summary>
/// יוצר את ה-Client של Google.GenAI.
/// למה לא לרשום Client ישירות ב-DI? כי הוא צריך את המפתח, והמפתח נקרא
/// באופן אסינכרוני מ-SecureStorage ויכול להשתנות בזמן ריצה.
/// </summary>
public interface IGeminiClientFactory
{
    Task<Client> GetClientAsync();
}
```

```csharp
using Google.GenAI;

namespace MauiAiApp.Services;

public class GeminiClientFactory : IGeminiClientFactory
{
    private readonly IApiKeyService apiKeyService;
    private Client? client;
    private string? clientKey;

    public GeminiClientFactory(IApiKeyService apiKeyService)
    {
        this.apiKeyService = apiKeyService;
    }

    public async Task<Client> GetClientAsync()
    {
        string? apiKey = await apiKeyService.GetAsync();
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new MissingApiKeyException();

        // יוצרים Client חדש רק אם אין עדיין, או שהמפתח הוחלף
        if (client is null || clientKey != apiKey)
        {
            client?.Dispose();
            client = new Client(apiKey: apiKey);
            clientKey = apiKey;
        }

        return client;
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

## 2. השירות: interface + מימוש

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
/// דרך עבודה 1: קריאה אחת ל-GenerateContentAsync.
/// https://googleapis.github.io/dotnet-genai/ (Generate Content)
/// </summary>
public class GeminiTextService : IAiTextService
{
    private readonly IGeminiClientFactory clientFactory;
    private readonly AiSettings settings;

    public GeminiTextService(IGeminiClientFactory clientFactory, AiSettings settings)
    {
        this.clientFactory = clientFactory;
        this.settings = settings;
    }

    public async Task<string> AskAsync(string prompt, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prompt))
            throw new ArgumentException("השאלה ריקה.", nameof(prompt));

        var client = await clientFactory.GetClientAsync();
        var config = GeminiConfigFactory.Create(settings);

        var response = await client.Models.GenerateContentAsync(
            model: settings.Model,
            contents: prompt,
            config: config,
            cancellationToken: cancellationToken);

        return response.Text ?? string.Empty;
    }
}
```

- `response.Text` - מאפיין נוחות של ה-SDK שמחבר את כל חלקי הטקסט בתשובה. (בתיעוד רואים גם `response.Candidates[0].Content.Parts[0].Text`.)
- `CancellationToken` - מאפשר לבטל בקשה (נשתמש בזה בשלב 5).
- ה-ViewModel **לא מכיר** את Google.GenAI. הוא מכיר רק את `IAiTextService`.

## 3. הודעות שגיאה ידידותיות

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

## 4. AskViewModel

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
services.AddSingleton<IGeminiClientFactory, GeminiClientFactory>();
services.AddSingleton<IAiTextService, GeminiTextService>();
```

ב-`MauiProgram`:

```csharp
builder.Services.AddTransient<AskViewModel>();
builder.Services.AddTransient<AskPage>();
```

ובשרשרת: `AskPage` ← צריך `AskViewModel` ← צריך `IAiTextService` ← צריך `IGeminiClientFactory` + `AiSettings` ← צריך `IApiKeyService` ← צריך `ISecureStorage`. מיכל ה-DI פותר את כל השרשרת לבד.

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
- מה היה קורה אם היינו כותבים `new GeminiTextService(...)` בתוך ה-ViewModel? איך היינו בודקים אותו?
- למה ה-Factory הוא Singleton? מה היה קורה אם היה Transient?
- למה `IsLoading = false` נמצא ב-`finally` ולא בסוף ה-`try`?
