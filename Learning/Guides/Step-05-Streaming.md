# מדריך 5 · Streaming: תשובה שנכתבת מול העיניים מעל `IChatClient`

**דרך עבודה:** `IChatClient.GetStreamingResponseAsync` + `IAsyncEnumerable<string>` + ביטול בעזרת `CancellationToken`.

## המטרה והזרימה

**מה המשתמש מקבל בסוף השלב?**
מסך Streaming (`StreamPage`) שבו התשובה נכתבת על המסך **מילה אחרי מילה בזמן אמת** (כמו ב-ChatGPT וב-Gemini) במקום לחכות כמה שניות למסך ריק — כולל כפתור **"עצור"** לביטול התשובה באמצע.

**איך הזרימה עובדת (צעד אחר צעד)?**
1. המשתמש מקליד בקשה ב-`StreamPage` ולוחץ **"שליחה"**.
2. `StreamViewModel` יוצר `CancellationTokenSource`, מפעיל את כפתור **"עצור"**, וקורא ל-`IAiStreamingService.StreamAsync(prompt, token)`.
3. `ChatClientStreamingService` קורא ל-`chatClient.GetStreamingResponseAsync(prompt, options, cancellationToken)` ומחזיר כל מקטע טקסט (`update.Text`) ברגע שהוא מגיע מהשרת דרך `IAsyncEnumerable<string>`.
4. `StreamViewModel` רץ בלולאת `await foreach` ומצרף כל מקטע ל-`Answer`, כך שהמסך מתעדכן בלייב.
5. אם המשתמש לוחץ **"עצור"** באמצע — `Cancel()` מופעל, הזרם נעצר מיד בלי קריסה, והטקסט שכבר התקבל נשמר על המסך.

**מה בונים בפועל בשלב הזה?**
- שירות זרימה (תואם לכל ספק AI!): `Services/IAiStreamingService.cs` ו-`Services/ChatClientStreamingService.cs`.
- מסך זרימה עם כפתור עצירה: `ViewModels/StreamViewModel.cs` ו-`Views/StreamPage.xaml`.

---

## 1. מה זה `IAsyncEnumerable<string>`? (לפני הקוד)

- `IEnumerable<string>` = רשימה שכבר קיימת בזיכרון, ועוברים עליה עם `foreach`.
- `IAsyncEnumerable<string>` = רשימה שכל איבר שלה **מגיע מהרשת בעתיד**, ועוברים עליה עם `await foreach`:

```csharp
await foreach (string chunk in service.StreamAsync("ספר סיפור קצר"))
{
    Answer += chunk;   // המסך מתעדכן מיד אחרי כל מקטע שמגיע
}
```

---

## 2. הממשק והמימוש: `IAiStreamingService` ו-`ChatClientStreamingService`

### לפני הקוד: 3 מושגים חדשים שנראה כאן
1. **`yield return text`:** במקום לאסוף את כל התשובה ולהחזיר בסוף, `yield return` "משחרר" החוצה כל מקטע טקסט **ברגע שהוא מגיע** מהשרת.
2. **`[EnumeratorCancellation]`:** תכונה (Attribute) של C# שמחברת את ה-`CancellationToken` למתודת `async IAsyncEnumerable`, כך שאם המשתמש לוחץ "עצור" — גם בקשת הרשת נעצרת מיד.
3. **דילוג על מקטעים ריקים:** לפעמים חבילה שמגיעה מהשרת מכילה רק מידע טכני (Metadata) ללא טקסט, ולכן בודקים `!string.IsNullOrEmpty(update.Text)` לפני `yield return`.

### הקוד: `Services/IAiStreamingService.cs` ו-`Services/ChatClientStreamingService.cs`

```csharp
namespace MauiAiApp.Services;

/// <summary>
/// שירות Streaming: מחזיר את התשובה במקטעים (chunks) בזמן אמת.
/// </summary>
public interface IAiStreamingService
{
    IAsyncEnumerable<string> StreamAsync(string prompt, CancellationToken cancellationToken = default);
}
```

```csharp
using System.Runtime.CompilerServices;
using MauiAiApp.Configuration;

namespace MauiAiApp.Services;

/// <summary>
/// דרך עבודה 3: GetStreamingResponseAsync דרך IChatClient.
/// עובד באופן זהה מול Gemini, OpenAI, Claude ו-Ollama.
/// </summary>
public class ChatClientStreamingService : IAiStreamingService
{
    private readonly IChatClientFactory chatClientFactory;
    private readonly AiSettings settings;

    public ChatClientStreamingService(IChatClientFactory chatClientFactory, AiSettings settings)
    {
        this.chatClientFactory = chatClientFactory;
        this.settings = settings;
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

---

## 3. `StreamViewModel` — תצוגה בזמן אמת וכפתור "עצור"

### לפני הקוד: איך עובד מנגנון הביטול (`CancellationTokenSource`)?
- **`CancellationTokenSource`** הוא כמו "שלט רחוק" לבקשה האסינכרונית:
  - בלחיצה על **"שליחה"**, יוצרים `new CancellationTokenSource()` ומעבירים את `cancellation.Token` אל `StreamAsync`.
  - בלחיצה על **"עצור"**, קוראים ל-`cancellation.Cancel()` — הלולאה נעצרת מיד וזורקת `OperationCanceledException`, שנתפס בשקט (הטקסט שכבר הגיע נשאר על המסך).
- ל-`StopCommand` יש תנאי `CanExecute` של `() => IsLoading`, כך שכפתור **"עצור"** פעיל רק בזמן שהתשובה זורמת.

### הקוד: `ViewModels/StreamViewModel.cs`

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

    private bool CanStart() => !IsLoading && !string.IsNullOrWhiteSpace(Prompt);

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
                Answer += chunk;
                ChunkCount++;
            }
        }
        catch (OperationCanceledException)
        {
            // המשתמש לחץ "עצור" — לא שגיאה; משאירים את הטקסט שכבר התקבל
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

    public void Stop()
    {
        cancellation?.Cancel();
    }
}
```

---

## 4. `Views/StreamPage.xaml` ורישום ב-DI

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:vm="clr-namespace:MauiAiApp.ViewModels"
             x:Class="MauiAiApp.Views.StreamPage"
             x:DataType="vm:StreamViewModel"
             Title="זרימה">

    <ScrollView>
        <VerticalStackLayout Padding="20" Spacing="12">
            <Label Text="תשובה בזמן אמת (Streaming)" Style="{StaticResource SubHeadline}" />
            <Editor Placeholder="למשל: כתוב סיפור קצר על תלמיד שלומד תכנות"
                    Text="{Binding Prompt}"
                    MinimumHeightRequest="90" />

            <HorizontalStackLayout Spacing="10">
                <Button Text="שליחה" Command="{Binding StartCommand}" />
                <Button Text="עצור" Command="{Binding StopCommand}" />
            </HorizontalStackLayout>

            <ActivityIndicator IsRunning="{Binding IsLoading}" IsVisible="{Binding IsLoading}" />
            <Label Text="{Binding ErrorMessage}" TextColor="Red" IsVisible="{Binding HasError}" />

            <Border Padding="12" StrokeShape="RoundRectangle 8">
                <Label Text="{Binding Answer}" />
            </Border>
        </VerticalStackLayout>
    </ScrollView>
</ContentPage>
```

רישום ב-`AddAiServices`:
```csharp
services.AddSingleton<IAiStreamingService, ChatClientStreamingService>();
```
וב-`MauiProgram.cs`:
```csharp
builder.Services.AddTransient<StreamViewModel>();
builder.Services.AddTransient<StreamPage>();
```

## שאלות בקרה לחשיבה
1. מה ההבדל בין `GetResponseAsync` (שלב 3) ל-`GetStreamingResponseAsync` (שלב 5) מבחינת חוויית המשתמש?
2. למה תופסים `OperationCanceledException` בנפרד מ-`Exception` רגיל?
3. למה `StopCommand` משתמש ב-`CanExecute` (`() => IsLoading`) ולא ב-`IsEnabled` ידני ב-XAML?
