# מדריך 5 · Streaming: תשובה שנכתבת מול העיניים

**Branch:** `step-05-streaming` · **ממשיך מ:** `step-04-chat`
**דרך עבודה:** `client.Models.GenerateContentStreamAsync` + `IAsyncEnumerable` + ביטול.

## המטרה
בתשובה ארוכה, המשתמש מחכה כמה שניות למסך ריק. ב-Streaming השרת שולח את התשובה **בחלקים (chunks)** ברגע שהם מוכנים - כמו ב-ChatGPT.
נלמד גם לבטל בקשה באמצע עם `CancellationToken`.

## 1. IAsyncEnumerable במשפט
`IEnumerable` = רשימה שעוברים עליה עם `foreach`. `IAsyncEnumerable` = רשימה שכל איבר שלה **מגיע בעתיד**, ועוברים עליה עם `await foreach`.

```csharp
await foreach (string chunk in service.StreamAsync("ספר סיפור"))
{
    Answer += chunk;   // המסך מתעדכן אחרי כל חלק
}
```

## 2. הממשק

```csharp
namespace MauiAiApp.Services;

/// <summary>
/// Streaming: התשובה מגיעה בחלקים (chunks) תוך כדי שהמודל כותב.
/// IAsyncEnumerable מאפשר לעבור על החלקים עם await foreach.
/// </summary>
public interface IAiStreamingService
{
    IAsyncEnumerable<string> StreamAsync(string prompt, CancellationToken cancellationToken = default);
}
```

## 3. המימוש

```csharp
using System.Runtime.CompilerServices;
using MauiAiApp.Configuration;

namespace MauiAiApp.Services;

/// <summary>
/// דרך עבודה 3: GenerateContentStreamAsync.
/// https://googleapis.github.io/dotnet-genai/ (Generate Content Stream)
/// </summary>
public class GeminiStreamingService : IAiStreamingService
{
    private readonly IGeminiClientFactory clientFactory;
    private readonly AiSettings settings;

    public GeminiStreamingService(IGeminiClientFactory clientFactory, AiSettings settings)
    {
        this.clientFactory = clientFactory;
        this.settings = settings;
    }

    public async IAsyncEnumerable<string> StreamAsync(
        string prompt,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prompt))
            throw new ArgumentException("השאלה ריקה.", nameof(prompt));

        var client = await clientFactory.GetClientAsync();
        var config = GeminiConfigFactory.Create(settings);

        await foreach (var chunk in client.Models.GenerateContentStreamAsync(
                           model: settings.Model,
                           contents: prompt,
                           config: config,
                           cancellationToken: cancellationToken))
        {
            string? text = chunk.Text;
            if (!string.IsNullOrEmpty(text))
                yield return text;
        }
    }
}
```

- `async IAsyncEnumerable` + `yield return` - מתודה שמחזירה חלקים אחד-אחד.
- `[EnumeratorCancellation]` - מחבר את ה-`CancellationToken` גם כשקוראים ל-`.WithCancellation(...)`.
- מדלגים על chunks ריקים (יש כאלה, למשל chunk אחרון עם נתוני שימוש בלבד).

## 4. StreamViewModel עם עצירה

```csharp
using System.Windows.Input;
using MauiAiApp.Services;

namespace MauiAiApp.ViewModels;

public class StreamViewModel : BaseViewModel
{
    private readonly IAiStreamingService streamingService;
    private CancellationTokenSource? cancellation;

    public StreamViewModel(IAiStreamingService streamingService)
    {
        this.streamingService = streamingService;
        StartCommand = new Command(async () => await StartAsync(), CanStart);
        StopCommand = new Command(Stop, () => IsLoading);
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
            ((Command)StartCommand).ChangeCanExecute();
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

    private int chunkCount;
    /// <summary>כמה חלקים הגיעו - כדי לראות שה-Streaming באמת עובד.</summary>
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

    public ICommand StartCommand { get; }

    public ICommand StopCommand { get; }

    private bool CanStart()
    {
        return !IsLoading && !string.IsNullOrWhiteSpace(Prompt);
    }

    protected override void OnIsLoadingChanged()
    {
        ((Command)StartCommand).ChangeCanExecute();
        ((Command)StopCommand).ChangeCanExecute();
    }

    public async Task StartAsync()
    {
        if (!CanStart())
            return;

        cancellation = new CancellationTokenSource();
        IsLoading = true;
        ErrorMessage = string.Empty;
        Answer = string.Empty;
        ChunkCount = 0;
        try
        {
            await foreach (string chunk in streamingService.StreamAsync(Prompt, cancellation.Token))
            {
                Answer += chunk;   // המסך מתעדכן אחרי כל חלק
                ChunkCount++;
            }
        }
        catch (OperationCanceledException)
        {
            ErrorMessage = "הופסק על ידי המשתמש.";
        }
        catch (Exception ex)
        {
            ErrorMessage = AiErrors.ToFriendlyMessage(ex);
        }
        finally
        {
            IsLoading = false;
            cancellation.Dispose();
            cancellation = null;
        }
    }

    public void Stop()
    {
        cancellation?.Cancel();
    }
}
```

```plantuml
@startuml
[*] --> Idle
Idle --> Streaming : StartAsync
Streaming --> Streaming : chunk / Answer += chunk
Streaming --> Idle : stream ended
Streaming --> Idle : Stop() / OperationCanceledException
Streaming --> Idle : error / ErrorMessage
@enduml
```

- `CancellationTokenSource` נוצר לכל הפעלה ומשוחרר ב-`finally`.
- `Stop()` רק מבקש ביטול. הלולאה זורקת `OperationCanceledException`, ואנחנו תופסים אותה **לפני** ה-`catch` הכללי.
- `StopCommand` פעיל רק בזמן Streaming (`() => IsLoading`).

## 5. StreamPage

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:vm="clr-namespace:MauiAiApp.ViewModels"
             x:Class="MauiAiApp.Views.StreamPage"
             x:DataType="vm:StreamViewModel"
             Title="Streaming">

    <ScrollView>
        <VerticalStackLayout Padding="20" Spacing="12">
            <Label Text="תשובה בזמן אמת" Style="{StaticResource SubHeadline}" />

            <Editor Placeholder="למשל: כתוב סיפור קצר על רובוט שלומד לתכנת"
                    Text="{Binding Prompt}"
                    AutoSize="TextChanges"
                    MinimumHeightRequest="80" />

            <HorizontalStackLayout Spacing="8">
                <Button Text="התחלה" Command="{Binding StartCommand}" />
                <Button Text="עצירה" Command="{Binding StopCommand}" />
            </HorizontalStackLayout>

            <Label Text="{Binding ChunkCount, StringFormat='התקבלו {0} חלקים'}" />
            <Label Text="{Binding ErrorMessage}" TextColor="Red" IsVisible="{Binding HasError}" />

            <Border Padding="12" StrokeShape="RoundRectangle 8">
                <Label Text="{Binding Answer}" />
            </Border>
        </VerticalStackLayout>
    </ScrollView>

</ContentPage>
```

## 6. רישום
```csharp
services.AddSingleton<IAiStreamingService, GeminiStreamingService>();   // AddAiServices
builder.Services.AddTransient<StreamViewModel>();                       // MauiProgram
builder.Services.AddTransient<StreamPage>();
```

> עדכוני UI: ב-MAUI, `await` שמתחיל ב-UI thread חוזר ל-UI thread. לכן מותר לעדכן את `Answer` בתוך הלולאה בלי `MainThread`.

## 7. הרצה
בקשו "כתוב סיפור של 300 מילה על רובוט שלומד לתכנת". שימו לב למונה החלקים. לחצו "עצירה" באמצע.

## 8. בדיקות - אילו Skip למחוק
1. `CompletedStep` ← `5`.
2. בקובץ `Step05/StreamingTests.cs` מחקו את כל ה-`Skip` של `"שלב 5 - דוגמה"` (5 בדיקות).
3. `dotnet test`.

ה-Fake (`Fakes/FakeAiStreamingService.cs`) יודע "לעצור" אחרי מספר חלקים ולחכות עד שמבטלים אותו - כך בודקים את כפתור העצירה.

## משימת יישום · מונה מילים חי וניקוי

<div class="task" markdown="1">

הרחיבו את `StreamViewModel`:

1. מאפיין `WordCount` (int, עם `OnPropertyChanged`) - מספר המילים ב-`Answer`, **מתעדכן אחרי כל chunk**.
   רמז: `Answer.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length`
2. פקודה `ClearCommand`:
   - מאפסת `Answer`, `ChunkCount` ו-`WordCount`.
   - פעילה רק כשאין Streaming **וגם** יש טקסט ב-`Answer`.
   - זכרו לקרוא ל-`ChangeCanExecute` בזמנים הנכונים (בסוף ה-Streaming ואחרי ניקוי).
3. ב-`StreamPage`: Label "מילים: N" וכפתור "ניקוי".

**בדיקות:** הוסיפו `5` ל-`TaskSteps`, ומחקו את ה-`Skip` בקובץ `Step05/StreamingTaskTests.cs` (3 בדיקות).

</div>

## שאלות לחשיבה
- למה תופסים `OperationCanceledException` בנפרד ולא נותנים ל-`catch (Exception)` לטפל בה?
- האם Streaming מקצר את הזמן הכולל של התשובה? מה הוא כן משפר?
- מה יקרה אם נלחץ "התחלה" פעמיים מהר? איזה קוד מונע את זה?
