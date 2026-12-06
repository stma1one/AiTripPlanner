# מדריך 4 · צ'אט עם היסטוריה (Multi-turn)

**Branch:** `step-04-chat` · **ממשיך מ:** `step-03-first-request`
**דרך עבודה:** `GenerateContentAsync` עם `List<Content>` - כל ההיסטוריה בכל בקשה.

## המטרה
להבין את העיקרון הכי חשוב בעבודה עם מודלי שפה: **המודל לא זוכר כלום בין קריאות.**
"זיכרון" של צ'אט = אנחנו שולחים בכל פעם את כל השיחה מחדש.

```plantuml
@startuml
participant ChatViewModel as VM
participant "IAiChatService" as Svc
participant "Gemini API" as API
VM -> Svc : [user: "Hi"]
Svc -> API : contents = [user]
API --> VM : "Hello!"
VM -> Svc : [user: "Hi", model: "Hello!", user: "My name is Dana"]
Svc -> API : contents = [user, model, user]
API --> VM : "Nice to meet you, Dana"
@enduml
```

## 1. המודלים: ChatMessage ו-MessageRole

```csharp
namespace MauiAiApp.Models;

/// <summary>מי כתב את ההודעה.</summary>
public enum MessageRole
{
    User,
    Model
}
```

```csharp
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiAiApp.Models;

/// <summary>
/// הודעה אחת בשיחה.
/// Text מודיע על שינוי (INotifyPropertyChanged) כי ב-Streaming הוא מתעדכן תוך כדי.
/// </summary>
public class ChatMessage : INotifyPropertyChanged
{
    public ChatMessage(MessageRole role, string text)
    {
        Role = role;
        this.text = text;
        Timestamp = DateTime.Now;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public MessageRole Role { get; }

    public DateTime Timestamp { get; }

    public bool IsUser => Role == MessageRole.User;

    private string text;
    public string Text
    {
        get => text;
        set
        {
            if (text == value)
                return;
            text = value;
            OnPropertyChanged();
        }
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
```

`Text` מודיע על שינוי - נשתמש בזה כשהתשובה תגיע בחלקים.

## 2. הממשק

```csharp
using MauiAiApp.Models;

namespace MauiAiApp.Services;

/// <summary>
/// צ'אט: שולחים את כל ההיסטוריה ומקבלים את התשובה הבאה.
/// השירות "חסר מצב" (stateless) - ההיסטוריה נשמרת ב-ViewModel.
/// </summary>
public interface IAiChatService
{
    Task<string> SendAsync(
        IReadOnlyList<ChatMessage> history,
        string? systemInstruction = null,
        CancellationToken cancellationToken = default);
}
```

השירות **חסר מצב (stateless)**: ההיסטוריה שמורה ב-ViewModel, השירות רק שולח. כך אפשר לרשום אותו כ-Singleton, ואין "שיחה תקועה" בתוך השירות.

## 3. המרה לפורמט של ה-SDK

Gemini מכיר שני תפקידים: `user` ו-`model`. כל הודעה היא `Content` עם `Role` ו-`Parts`:

```csharp
using Google.GenAI.Types;
using MauiAiApp.Models;

namespace MauiAiApp.Services;

/// <summary>
/// ממירה את ההודעות שלנו (ChatMessage) לפורמט של ה-SDK (Content).
/// Gemini מכיר שני תפקידים: "user" ו-"model".
/// </summary>
public static class ChatContentMapper
{
    public const string UserRole = "user";
    public const string ModelRole = "model";

    public static List<Content> ToContents(IEnumerable<ChatMessage> history, int maxMessages)
    {
        if (maxMessages < 1)
            throw new ArgumentOutOfRangeException(nameof(maxMessages));

        return history
            .Where(m => !string.IsNullOrWhiteSpace(m.Text))
            .TakeLast(maxMessages)
            .Select(m => new Content
            {
                Role = m.Role == MessageRole.User ? UserRole : ModelRole,
                Parts = new List<Part> { new Part { Text = m.Text } }
            })
            .ToList();
    }
}
```

`TakeLast(maxMessages)` - לא שולחים שיחה אינסופית. כל הודעה בהיסטוריה עולה טוקנים (כסף וזמן). המגבלה מגיעה מ-`AiSettings.MaxHistoryMessages`.

## 4. המימוש

```csharp
using MauiAiApp.Configuration;
using MauiAiApp.Models;

namespace MauiAiApp.Services;

/// <summary>
/// דרך עבודה 2: צ'אט (multi-turn). שולחים List&lt;Content&gt; עם כל ההיסטוריה.
/// המודל לא "זוכר" כלום בין קריאות - הזיכרון הוא ההיסטוריה שאנחנו שולחים.
/// </summary>
public class GeminiChatService : IAiChatService
{
    private readonly IGeminiClientFactory clientFactory;
    private readonly AiSettings settings;

    public GeminiChatService(IGeminiClientFactory clientFactory, AiSettings settings)
    {
        this.clientFactory = clientFactory;
        this.settings = settings;
    }

    public async Task<string> SendAsync(
        IReadOnlyList<ChatMessage> history,
        string? systemInstruction = null,
        CancellationToken cancellationToken = default)
    {
        var contents = ChatContentMapper.ToContents(history, settings.MaxHistoryMessages);
        if (contents.Count == 0)
            throw new ArgumentException("אין הודעות לשליחה.", nameof(history));

        var client = await clientFactory.GetClientAsync();
        var config = GeminiConfigFactory.Create(settings, systemInstruction);

        var response = await client.Models.GenerateContentAsync(
            model: settings.Model,
            contents: contents,
            config: config,
            cancellationToken: cancellationToken);

        return response.Text ?? string.Empty;
    }
}
```

ההבדל היחיד מהשלב הקודם: `contents` הוא `List<Content>` במקום `string`. ה-SDK תומך בשני ה-overloads.

## 5. ChatViewModel

```csharp
using System.Collections.ObjectModel;
using System.Windows.Input;
using MauiAiApp.Models;
using MauiAiApp.Services;

namespace MauiAiApp.ViewModels;

public class ChatViewModel : BaseViewModel
{
    private readonly IAiChatService chatService;

    public ChatViewModel(IAiChatService chatService)
    {
        this.chatService = chatService;
        SendCommand = new Command(async () => await SendAsync(), CanSend);
        ClearCommand = new Command(Clear);
    }

    /// <summary>ההיסטוריה. ObservableCollection = המסך מתעדכן כשמוסיפים הודעה.</summary>
    public ObservableCollection<ChatMessage> Messages { get; } = new();

    private string draft = string.Empty;
    public string Draft
    {
        get => draft;
        set
        {
            if (draft == value)
                return;
            draft = value;
            OnPropertyChanged();
            ((Command)SendCommand).ChangeCanExecute();
        }
    }

    public ICommand SendCommand { get; }

    public ICommand ClearCommand { get; }

    private bool CanSend()
    {
        return !IsLoading && !string.IsNullOrWhiteSpace(Draft);
    }

    protected override void OnIsLoadingChanged()
    {
        ((Command)SendCommand).ChangeCanExecute();
    }

    public async Task SendAsync()
    {
        if (!CanSend())
            return;

        var userMessage = new ChatMessage(MessageRole.User, Draft.Trim());
        Messages.Add(userMessage);
        Draft = string.Empty;

        IsLoading = true;
        ErrorMessage = string.Empty;
        try
        {
            string reply = await chatService.SendAsync(Messages.ToList());
            Messages.Add(new ChatMessage(MessageRole.Model, reply));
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

    public void Clear()
    {
        Messages.Clear();
        ErrorMessage = string.Empty;
    }
}
```

- `ObservableCollection` - כשמוסיפים הודעה, ה-`CollectionView` מתעדכן לבד.
- `Messages.ToList()` - שולחים **עותק**, כדי שהשירות לא יראה שינויים שקורים בזמן ההמתנה.

## 6. ChatPage

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:vm="clr-namespace:MauiAiApp.ViewModels"
             xmlns:models="clr-namespace:MauiAiApp.Models"
             x:Class="MauiAiApp.Views.ChatPage"
             x:DataType="vm:ChatViewModel"
             Title="צ'אט">

    <Grid RowDefinitions="*,Auto,Auto,Auto" Padding="12" RowSpacing="8">

        <CollectionView Grid.Row="0" ItemsSource="{Binding Messages}">
            <CollectionView.ItemTemplate>
                <DataTemplate x:DataType="models:ChatMessage">
                    <Border Margin="0,4" Padding="10" StrokeShape="RoundRectangle 10">
                        <Border.Triggers>
                            <DataTrigger TargetType="Border" Binding="{Binding IsUser}" Value="True">
                                <Setter Property="BackgroundColor" Value="#E8E0FF" />
                            </DataTrigger>
                        </Border.Triggers>
                        <Label Text="{Binding Text}" />
                    </Border>
                </DataTemplate>
            </CollectionView.ItemTemplate>
        </CollectionView>

        <ActivityIndicator Grid.Row="1" IsRunning="{Binding IsLoading}" IsVisible="{Binding IsLoading}" />
        <Label Grid.Row="2" Text="{Binding ErrorMessage}" TextColor="Red" IsVisible="{Binding HasError}" />

        <Grid Grid.Row="3" ColumnDefinitions="*,Auto,Auto" ColumnSpacing="6">
            <Entry Grid.Column="0" Placeholder="כתבו הודעה..." Text="{Binding Draft}"
                   ReturnCommand="{Binding SendCommand}" />
            <Button Grid.Column="1" Text="שליחה" Command="{Binding SendCommand}" />
            <Button Grid.Column="2" Text="ניקוי" Command="{Binding ClearCommand}" />
        </Grid>
    </Grid>

</ContentPage>
```

`DataTrigger` על `IsUser` צובע את הודעות המשתמש - בלי Converter ובלי קוד ב-code-behind.

## 7. רישום
```csharp
services.AddSingleton<IAiChatService, GeminiChatService>();   // AddAiServices
builder.Services.AddTransient<ChatViewModel>();               // MauiProgram
builder.Services.AddTransient<ChatPage>();
```
ולשונית "צ'אט" ב-`AppShell.xaml`.

## 8. הרצה
כתבו "קוראים לי דנה", ואז "איך קוראים לי?". המודל יודע - כי שלחנו לו את ההודעה הקודמת.
לחצו "ניקוי" ושאלו שוב - הוא כבר לא יודע.

## 9. בדיקות - אילו Skip למחוק
1. `CompletedStep` ← `4`.
2. בקובץ `Step04/ChatTests.cs` מחקו את כל ה-`Skip` של `"שלב 4 - דוגמה"` (7 בדיקות).
3. `dotnet test`.

הבדיקה `Whole_history_is_sent_every_time` מוכיחה את העיקרון של השלב: בהודעה השנייה נשלחות 3 הודעות.

## משימת יישום · בחירת "דמות" (Persona)

<div class="task" markdown="1">

הפרמטר `systemInstruction` של `SendAsync` כבר קיים - עכשיו נשתמש בו.

1. `Models/Persona.cs`: ‏`public record Persona(string Name, string SystemInstruction);`
2. `Services/PersonaCatalog.cs`: מחלקה סטטית עם `public static IReadOnlyList<Persona> All` - לפחות 3 דמויות עם שמות שונים (למשל "מורה סבלני", "מתכנת בכיר", "סוקרטס - עונה רק בשאלות").
3. ב-`ChatViewModel`:
   - `Personas` - מחזיר את `PersonaCatalog.All`.
   - `SelectedPersona` - ברירת מחדל: הראשונה. **שינוי דמות מנקה את השיחה** (קוראים ל-`Clear()`).
   - ב-`SendAsync` מעבירים `SelectedPersona.SystemInstruction` לשירות.
4. ב-`ChatPage` - `Picker` עם `ItemsSource="{Binding Personas}"`, `ItemDisplayBinding="{Binding Name}"`, `SelectedItem="{Binding SelectedPersona}"`.

**בדיקות:** הוסיפו `4` ל-`TaskSteps`, ומחקו את ה-`Skip` בקובץ `Step04/PersonaTaskTests.cs` (4 בדיקות).

</div>

## שאלות לחשיבה
- מה קורה למחיר ולזמן התגובה ככל שהשיחה מתארכת?
- למה שינוי דמות צריך לנקות את השיחה?
- מה היה קורה אם השירות היה שומר את ההיסטוריה בעצמו, והוא Singleton, ושני מסכים משתמשים בו?
