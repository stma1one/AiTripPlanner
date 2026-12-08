# מדריך 6 · ניתוח תמונה, שמע ווידאו (Multimodal `DataContent` — `LandmarkScannerPage`)

**Branch:** `step-06-multimodal-media` · **ממשיך מ:** `step-05-structured-itinerary`
**דרך עבודה:** `new DataContent(bytes, mimeType)` בתוך `Microsoft.Extensions.AI.ChatMessage` + `FilePicker`.

## המטרה והזרימה

### חלק א': איך שולחים תמונה, שמע או וידאו ל-AI דרך `Microsoft.Extensions.AI`?

עד עכשיו שלחנו למודל רק טקסט (`string`). מודלים מולטימודאליים (כמו Gemini) יודעים לקבל **באותה הודעה** גם הנחיית טקסט וגם קובץ מדיה בינארי (תמונה של אתר תיירות/תפריט, קובץ שמע או וידאו קצר).

ב-`Microsoft.Extensions.AI` עושים זאת בצורה אחידה ופשוטה: יוצרים `ChatMessage` אחד עם מערך של **`AIContent`** שמכיל שני חלקים:
1. **`new TextContent(prompt)`** — השאלה או ההנחיה של המשתמש.
2. **`new DataContent(media.Bytes, media.MimeType)`** — הבתים של הקובץ + סוג הקובץ (`image/jpeg`, `image/png`, `audio/mpeg`, `video/mp4`) כדי שהמודל ידע איך לפענח אותו.

![תרשים שלב 6 — ניתוח מולטימודאלי דרך DataContent ו-MAUI FilePicker](../Images/Step-06-Multimodal-Flow-overview.png)

> **קריאה נוספת:**
> - [Google AI Studio — מדריך Image Understanding (ניתוח תמונות ומדיה)](https://aistudio.google.com/docs/image-understanding)
> - [Microsoft Learn — סקירת Microsoft.Extensions.AI](https://learn.microsoft.com/en-us/dotnet/ai/microsoft-extensions-ai)

---

### חלק ב': מה המשתמש מקבל בסוף השלב? (`LandmarkScannerPage`)
מסך **"זיהוי מדיה" (`LandmarkScannerPage`)**: המשתמש בוחר **תמונה** (של אתר תיירות, שלט רחוב או תפריט), **קובץ שמע** (הקלטת מדריך) או **וידאו קצר** — וה-AI מזהה ומסביר את התוכן בעברית!

![צילום מסך חי של LandmarkScannerPage בסוף השלב](../Images/LandmarkScannerPage-live.png)

**איך הזרימה עובדת (צעד אחר צעד)?**

![תרשים זרימה שלב 6 — בחירת קובץ ← אריזת DataContent ושירות ← Gemini API וחזרה](../Images/Step-06-Multimodal-Sequence-Flow-overview.png)

1. המשתמש לוחץ **"בחר תמונה"** או **"בחר קול / וידאו"**.
2. `MauiMediaPickerService` (מאחורי הממשק `IMediaPickerService`) פותח את `FilePicker.Default.PickAsync`, קורא את הבתים של הקובץ ומזהה את ה-`MimeType`.
3. המשתמש לוחץ **"נתח עם AI"** (`AnalyzeCommand`, שפעיל רק אחרי שנבחר קובץ).
4. `ChatClientMediaService` בונה `ChatMessage` עם `TextContent` + `DataContent` ושולח אותו ל-`IChatClient.GetResponseAsync`.
5. הניתוח חוזר ומוצג על המסך.

**מה בונים בפועל בשלב הזה?**
- **מודלים (`Models/`):** `MediaAttachment.cs`.
- **תשתית MAUI Essentials (`Services/`):** `IMediaPickerService.cs`, `MauiMediaPickerService.cs`.
- **שירותים (`Services/`):** `IAiMediaService.cs`, `ChatClientMediaService.cs`.
- **לוגיקה (`ViewModels/`):** `LandmarkScannerViewModel.cs`.
- **מסכים וניווט (`Views/`, `AppShell.xaml`, `MauiProgram.cs`):** `LandmarkScannerPage.xaml`, `LandmarkScannerPage.xaml.cs`, רישום ב-DI והוספת הטאב **"זיהוי מדיה"** תחת **"כלים חכמים"**.
- **בדיקות (`MauiAiApp.Tests/`):** `Step06/MediaAnalyzerTests.cs`.

---

## 1. מודל המדיה ושירות בחירת הקבצים (`MAUI Essentials`)

![תשתית חוצה-שכבות — MediaAttachment ו-IMediaPickerService](../Images/Step-06-Multimodal-Flow-block5-block5.png)

### למה עוטפים את `FilePicker.Default` מאחורי `IMediaPickerService`?
בדיוק כמו שעטפנו את `SecureStorage.Default` בשלב 2: `FilePicker.Default` פותח חלון מערכת הפעלה (שלא קיים בבדיקות יחידה). בזכות `IMediaPickerService` אפשר להזריק Fake בבדיקות של `LandmarkScannerViewModel` ולהריץ אותן בלי לפתוח אף חלון!

### תכונות ב-`MediaAttachment`

| שם | סוג | תפקיד |
| :--- | :--- | :--- |
| `FileName` | תכונה (`string`) | שם הקובץ שנבחר ע"י המשתמש |
| `MimeType` | תכונה (`string`) | סוג המדיה (`image/jpeg`, `audio/mpeg`, `video/mp4` וכו') |
| `Bytes` | תכונה (`byte[]`) | תוכן הקובץ הבינארי שנשלח בתוך `DataContent` |

### פעולות ב-`MauiMediaPickerService`

| שם | סוג | תפקיד |
| :--- | :--- | :--- |
| `PickPhotoAsync()` | פעולה (`Task<MediaAttachment?>`) | פותחת בורר תמונות ומחזירה `MediaAttachment` |
| `PickAudioOrVideoAsync()` | פעולה (`Task<MediaAttachment?>`) | פותחת בורר לקובצי שמע או וידאו |
| `ReadFileAsync(...)` | פעולה פרטית סטטית | קוראת את ה-Stream מהקובץ למערך בתים (`byte[]`) |
| `GuessMimeType(...)` | פעולה סטטית (`string`) | משלימה `MimeType` לפי סיומת הקובץ אם המערכת לא סיפקה |

### הקוד: `Models/MediaAttachment.cs`, `Services/IMediaPickerService.cs`, `Services/MauiMediaPickerService.cs`

```csharp
namespace MauiAiApp.Models;

/// <summary>
/// Represents a binary media file (image, audio, or video) attached to an AI request.
/// </summary>
public class MediaAttachment
{
    public MediaAttachment(string fileName, string mimeType, byte[] bytes)
    {
        FileName = fileName;
        MimeType = mimeType;
        Bytes = bytes;
    }

    public string FileName { get; }
    public string MimeType { get; }
    public byte[] Bytes { get; }
}
```

```csharp
using MauiAiApp.Models;

namespace MauiAiApp.Services;

/// <summary>
/// Abstraction over MAUI FilePicker so ViewModels can be unit-tested without UI dialogs.
/// </summary>
public interface IMediaPickerService
{
    Task<MediaAttachment?> PickPhotoAsync();
    Task<MediaAttachment?> PickAudioOrVideoAsync();
}
```

```csharp
using MauiAiApp.Models;

namespace MauiAiApp.Services;

/// <summary>
/// MAUI Essentials implementation of IMediaPickerService using FilePicker.Default.
/// </summary>
public class MauiMediaPickerService : IMediaPickerService
{
    public async Task<MediaAttachment?> PickPhotoAsync()
    {
        FileResult? file = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "בחרו תמונה של אתר תיירות או שלט",
            FileTypes = FilePickerFileType.Images
        });

        return await ReadFileAsync(file, "image/jpeg");
    }

    public async Task<MediaAttachment?> PickAudioOrVideoAsync()
    {
        FileResult? file = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "בחרו קובץ שמע (MP3/WAV) או וידאו (MP4)"
        });

        return await ReadFileAsync(file, "application/octet-stream");
    }

    private static async Task<MediaAttachment?> ReadFileAsync(FileResult? file, string fallbackMime)
    {
        if (file is null)
            return null;

        await using var stream = await file.OpenReadAsync();
        using var memory = new MemoryStream();
        await stream.CopyToAsync(memory);

        string mime = string.IsNullOrWhiteSpace(file.ContentType)
            ? GuessMimeType(file.FileName, fallbackMime)
            : file.ContentType;

        return new MediaAttachment(file.FileName, mime, memory.ToArray());
    }

    /// <summary>Infers a standard MIME type from the file extension.</summary>
    public static string GuessMimeType(string fileName, string fallback = "application/octet-stream")
    {
        return Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            ".mp3" => "audio/mpeg",
            ".wav" => "audio/wav",
            ".m4a" => "audio/mp4",
            ".mp4" => "video/mp4",
            _ => fallback
        };
    }
}
```

---

## 2. שירות הניתוח המולטימודאלי: `IAiMediaService` ו-`ChatClientMediaService`

![שכבה 2 — שירות הניתוח המולטימודאלי ו-DataContent](../Images/Step-06-Multimodal-Flow-block3-block3.png)

### מטרת המחלקה
`ChatClientMediaService` מאמתת שהפרומפט וקובץ המדיה אינם ריקים, בונה `ChatMessage` עם `TextContent` + `DataContent`, ושולחת אותו דרך `IChatClient` — בלי להכיר את ה-SDK של Gemini.

### שדות ופעולות ב-`ChatClientMediaService`

| שם | סוג | תפקיד |
| :--- | :--- | :--- |
| `chatClientFactory` | שדה (`IChatClientFactory`) | מספק `IChatClient` מוכן לקריאה |
| `settings` | שדה (`AiSettings`) | מספק ברירות מחדל ליצירת `ChatOptions` |
| `AnalyzeMediaAsync(...)` | פעולה (`Task<string>`) | שולחת טקסט + `DataContent` ומחזירה את הסבר המודל |

### הקוד: `Services/IAiMediaService.cs` ו-`Services/ChatClientMediaService.cs`

```csharp
using MauiAiApp.Models;

namespace MauiAiApp.Services;

/// <summary>
/// Analyzes image, audio, or video files together with a text prompt.
/// </summary>
public interface IAiMediaService
{
    Task<string> AnalyzeMediaAsync(
        string prompt,
        MediaAttachment media,
        CancellationToken cancellationToken = default);
}
```

```csharp
using MauiAiApp.Configuration;
using MauiAiApp.Models;
using Microsoft.Extensions.AI;
using AiChatMessage = Microsoft.Extensions.AI.ChatMessage;
using AiChatRole = Microsoft.Extensions.AI.ChatRole;

namespace MauiAiApp.Services;

/// <summary>
/// Provider-agnostic multimodal service sending TextContent and DataContent via IChatClient.
/// </summary>
public class ChatClientMediaService : IAiMediaService
{
    private readonly IChatClientFactory chatClientFactory;
    private readonly AiSettings settings;

    public ChatClientMediaService(IChatClientFactory chatClientFactory, AiSettings settings)
    {
        this.chatClientFactory = chatClientFactory;
        this.settings = settings;
    }

    /// <inheritdoc />
    public async Task<string> AnalyzeMediaAsync(
        string prompt,
        MediaAttachment media,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prompt))
            throw new ArgumentException("יש להזין הנחיה לניתוח המדיה.", nameof(prompt));
        ArgumentNullException.ThrowIfNull(media);
        if (media.Bytes.Length == 0)
            throw new ArgumentException("קובץ המדיה ריק.", nameof(media));

        var chatClient = await chatClientFactory.GetChatClientAsync();
        var options = ChatOptionsFactory.Create(settings);

        var message = new AiChatMessage(
            AiChatRole.User,
            new AIContent[]
            {
                new TextContent(prompt),
                new DataContent(media.Bytes, media.MimeType)
            });

        var response = await chatClient.GetResponseAsync(new[] { message }, options, cancellationToken);
        return response.Text ?? string.Empty;
    }
}
```

---

## 3. ה-ViewModel והמסך: `LandmarkScannerViewModel` ו-`LandmarkScannerPage`

![שכבה 1 — תצוגה ו-MVVM: LandmarkScannerPage ו-LandmarkScannerViewModel](../Images/Step-06-Multimodal-Flow-block2-block2.png)

### פקודות ה-ViewModel (`ICommand`)

| פקודה | פעולה מופעלת | תנאי `CanExecute` | תיאור |
| :--- | :--- | :--- | :--- |
| `PickPhotoCommand` | `PickPhotoAsync()` | `!IsLoading` | בוחר תמונה מהמכשיר ומעדכן את `SelectedMedia` |
| `PickAudioVideoCommand` | `PickAudioOrVideoAsync()` | `!IsLoading` | בוחר קובץ שמע או וידאו ומעדכן את `SelectedMedia` |
| `AnalyzeCommand` | `AnalyzeAsync()` | `!IsLoading`, `SelectedMedia != null` ו-`Prompt` לא ריק | שולח את הקובץ + ההנחיה ל-`IAiMediaService` |

### הקוד: `ViewModels/LandmarkScannerViewModel.cs`

```csharp
using System.Windows.Input;
using MauiAiApp.Models;
using MauiAiApp.Services;

namespace MauiAiApp.ViewModels;

/// <summary>
/// ViewModel for LandmarkScannerPage handling media picking and multimodal AI analysis.
/// </summary>
public class LandmarkScannerViewModel : BaseViewModel
{
    private readonly IAiMediaService mediaService;
    private readonly IMediaPickerService pickerService;

    public LandmarkScannerViewModel(IAiMediaService mediaService, IMediaPickerService pickerService)
    {
        this.mediaService = mediaService;
        this.pickerService = pickerService;
        PickPhotoCommand = new Command(async () => await PickPhotoAsync(), () => !IsLoading);
        PickAudioVideoCommand = new Command(async () => await PickAudioOrVideoAsync(), () => !IsLoading);
        AnalyzeCommand = new Command(async () => await AnalyzeAsync(), CanAnalyze);
    }

    private MediaAttachment? selectedMedia;

    /// <summary>The currently selected media file awaiting analysis.</summary>
    public MediaAttachment? SelectedMedia
    {
        get => selectedMedia;
        set
        {
            if (selectedMedia == value)
                return;
            selectedMedia = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(SelectedMediaLabel));
            ((Command)AnalyzeCommand).ChangeCanExecute();
        }
    }

    /// <summary>Human-readable status label showing the chosen file name and MIME type.</summary>
    public string SelectedMediaLabel =>
        SelectedMedia is null
            ? "עדיין לא נבחר קובץ מדיה."
            : $"נבחר: {SelectedMedia.FileName} ({SelectedMedia.MimeType})";

    private string prompt = "זהה את המקום, השלט או התוכן שבקובץ ותן הסבר קצר ומעניין בעברית למטיילים.";

    /// <summary>Prompt sent alongside the media attachment.</summary>
    public string Prompt
    {
        get => prompt;
        set
        {
            if (prompt == value)
                return;
            prompt = value;
            OnPropertyChanged();
            ((Command)AnalyzeCommand).ChangeCanExecute();
        }
    }

    private string analysisResult = string.Empty;

    /// <summary>AI-generated explanation displayed on screen.</summary>
    public string AnalysisResult
    {
        get => analysisResult;
        set
        {
            if (analysisResult == value)
                return;
            analysisResult = value;
            OnPropertyChanged();
        }
    }

    public ICommand PickPhotoCommand { get; }
    public ICommand PickAudioVideoCommand { get; }
    public ICommand AnalyzeCommand { get; }

    private bool CanAnalyze() => !IsLoading && SelectedMedia is not null && !string.IsNullOrWhiteSpace(Prompt);

    protected override void OnIsLoadingChanged()
    {
        ((Command)PickPhotoCommand).ChangeCanExecute();
        ((Command)PickAudioVideoCommand).ChangeCanExecute();
        ((Command)AnalyzeCommand).ChangeCanExecute();
    }

    /// <summary>Opens the photo picker and stores the chosen image.</summary>
    public async Task PickPhotoAsync()
    {
        ErrorMessage = string.Empty;
        try
        {
            var media = await pickerService.PickPhotoAsync();
            if (media is not null)
                SelectedMedia = media;
        }
        catch (Exception ex)
        {
            ErrorMessage = AiErrors.ToFriendlyMessage(ex);
        }
    }

    /// <summary>Opens the audio/video picker and stores the chosen file.</summary>
    public async Task PickAudioOrVideoAsync()
    {
        ErrorMessage = string.Empty;
        try
        {
            var media = await pickerService.PickAudioOrVideoAsync();
            if (media is not null)
                SelectedMedia = media;
        }
        catch (Exception ex)
        {
            ErrorMessage = AiErrors.ToFriendlyMessage(ex);
        }
    }

    /// <summary>Sends the selected media and prompt to IAiMediaService.</summary>
    public async Task AnalyzeAsync()
    {
        if (!CanAnalyze() || SelectedMedia is null)
            return;

        IsLoading = true;
        ErrorMessage = string.Empty;
        AnalysisResult = string.Empty;

        try
        {
            AnalysisResult = await mediaService.AnalyzeMediaAsync(Prompt, SelectedMedia);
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

### הקוד: `Views/LandmarkScannerPage.xaml` ו-`LandmarkScannerPage.xaml.cs`

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:vm="clr-namespace:MauiAiApp.ViewModels"
             x:Class="MauiAiApp.Views.LandmarkScannerPage"
             x:DataType="vm:LandmarkScannerViewModel"
             Title="זיהוי מדיה">

    <ScrollView>
        <VerticalStackLayout Padding="20" Spacing="12">
            <Label Text="ניתוח תמונה, שמע או וידאו (Multimodal)"
                   Style="{StaticResource SubHeadline}" />

            <HorizontalStackLayout Spacing="10">
                <Button AutomationId="PickPhotoButton"
                        Text="בחר תמונה"
                        Command="{Binding PickPhotoCommand}" />
                <Button AutomationId="PickAudioVideoButton"
                        Text="בחר קול / וידאו"
                        Command="{Binding PickAudioVideoCommand}" />
            </HorizontalStackLayout>

            <Label AutomationId="SelectedMediaLabel"
                   Text="{Binding SelectedMediaLabel}"
                   FontAttributes="Bold" />

            <Editor AutomationId="MediaPromptEditor"
                    Placeholder="מה תרצו לשאול על הקובץ?"
                    Text="{Binding Prompt}"
                    MinimumHeightRequest="80" />

            <Button AutomationId="AnalyzeMediaButton"
                    Text="נתח עם AI"
                    Command="{Binding AnalyzeCommand}" />

            <ActivityIndicator IsRunning="{Binding IsLoading}"
                               IsVisible="{Binding IsLoading}" />

            <Label Text="{Binding ErrorMessage}"
                   TextColor="Red"
                   IsVisible="{Binding HasError}" />

            <Border Padding="14" StrokeShape="RoundRectangle 10">
                <Label AutomationId="MediaAnalysisResultLabel"
                       Text="{Binding AnalysisResult}" />
            </Border>
        </VerticalStackLayout>
    </ScrollView>
</ContentPage>
```

```csharp
using MauiAiApp.ViewModels;

namespace MauiAiApp.Views;

public partial class LandmarkScannerPage : ContentPage
{
    public LandmarkScannerPage(LandmarkScannerViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
```

---

## 4. רישום ב-DI (`MauiProgram.cs`) ועדכון `AppShell.xaml`

### א. תוספות ב-`MauiProgram.cs` (מסומנות במרקר)

<pre dir="ltr" style="direction:ltr;text-align:left;background:#f8fafc;border:1px solid #cbd5e1;border-radius:8px;padding:12px 14px;white-space:pre-wrap;overflow-wrap:anywhere;font-size:12.5px;line-height:1.55;"><code>private static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
{
    // ... הושמט לצורך בהירות (שירותים משלבים 1-5)
    <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">builder.Services.AddSingleton&lt;IAiMediaService, ChatClientMediaService&gt;();
    builder.Services.AddSingleton&lt;IMediaPickerService, MauiMediaPickerService&gt;();</mark>
    return builder;
}

private static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
{
    // ... הושמט לצורך בהירות
    <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">builder.Services.AddTransient&lt;LandmarkScannerViewModel&gt;();</mark>
    return builder;
}

private static MauiAppBuilder RegisterViews(this MauiAppBuilder builder)
{
    // ... הושמט לצורך בהירות
    <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">builder.Services.AddTransient&lt;LandmarkScannerPage&gt;();</mark>
    return builder;
}</code></pre>

### ב. תוספת הטאב "זיהוי מדיה" ב-`AppShell.xaml` (מסומנת במרקר)

<pre dir="ltr" style="direction:ltr;text-align:left;background:#f8fafc;border:1px solid #cbd5e1;border-radius:8px;padding:12px 14px;white-space:pre-wrap;overflow-wrap:anywhere;font-size:12.5px;line-height:1.55;"><code>    &lt;FlyoutItem Title="כלים חכמים" FlyoutDisplayOptions="AsSingleItem"&gt;
        &lt;!-- ... הושמט לצורך בהירות (Tab "מסלול יומי" משלב 5) --&gt;
        <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">&lt;Tab Title="זיהוי מדיה"&gt;
            &lt;ShellContent Title="זיהוי מדיה"
                          ContentTemplate="{DataTemplate views:LandmarkScannerPage}"
                          Route="LandmarkScannerPage" /&gt;
        &lt;/Tab&gt;</mark>
    &lt;/FlyoutItem&gt;</code></pre>

---

## 5. הפעלת בדיקות ושאלות בקרה
- עדכנו `<CompletedStep>6</CompletedStep>` ב-`MauiAiApp.Tests.csproj` והריצו `dotnet test` — בדיקות `Step06/MediaAnalyzerTests.cs` מאמתות את `GuessMimeType`, `ChatClientMediaService` ו-`LandmarkScannerViewModel`.

**שאלות בקרה:**
1. למה עטפנו את `FilePicker.Default` בתוך `IMediaPickerService` במקום לקרוא לו ישירות מ-`LandmarkScannerViewModel`?
2. איזה פרמטר ב-`DataContent` אומר ל-Gemini האם הקובץ שנשלח הוא תמונה, שמע או וידאו?
3. למה `AnalyzeCommand` בודק `SelectedMedia is not null` בתוך `CanAnalyze()`?
