# מדריך 4 · צ'אט עם היסטוריה (Multi-turn) מעל `IChatClient`

**דרך עבודה:** `IChatClient.GetResponseAsync(messages, options)` — שליחת כל היסטוריית השיחה בכל בקשה.

## המטרה והזרימה

**מה המשתמש מקבל בסוף השלב?**
מסך צ'אט (`ChatPage`) שבו אפשר לנהל שיחה רציפה של כמה הודעות, וה-AI "זוכר" מה נאמר קודם בשיחה — כולל כפתור לניקוי השיחה.

**העיקרון המרכזי:** מודל שפה **לא שומר זיכרון** בין קריאות. כדי שיהיה "זיכרון" בצ'אט, האפליקציה שומרת את היסטוריית ההודעות אצלה ב-`ChatViewModel`, ושולחת בכל פעם את **כל השיחה מחדש** אל `IChatClient`.

**איך הזרימה עובדת (צעד אחר צעד)?**
1. המשתמש מקליד הודעה ב-`ChatPage` (למשל `"קוראים לי דנה"`) ולוחץ **"שליחה"**.
2. `ChatViewModel` מוסיף את ההודעה לרשימה `Messages` (`ObservableCollection<ChatMessage>`) כדי שתופיע מיד על המסך.
3. `ChatViewModel` שולח את כל `Messages` אל `IAiChatService.SendAsync(history)`.
4. `ChatClientChatService` ממיר את ההודעות שלנו לרשימת `Microsoft.Extensions.AI.ChatMessage` (`ChatRole.User` / `ChatRole.Assistant`) דרך `ChatClientMessageMapper`, ושולח אל `chatClient.GetResponseAsync(messages, options)`.
5. התשובה חוזרת, מתווספת ל-`Messages` כהודעת `Model`, ומופיעה מיד על המסך.

**מה בונים בפועל בשלב הזה?**
- מודלים: `Models/MessageRole.cs` ו-`Models/ChatMessage.cs`.
- שירות צ'אט (תואם לכל ספק AI!): `Services/IAiChatService.cs`, `Services/ChatClientMessageMapper.cs`, ו-`Services/ChatClientChatService.cs`.
- מסך צ'אט: `ViewModels/ChatViewModel.cs` ו-`Views/ChatPage.xaml`.

---

## 1. המודלים: `MessageRole` ו-`ChatMessage`

### לפני הקוד: מה מייצגת כל הודעה בצ'אט?
- `MessageRole` הוא `enum` שמבדיל בין הודעה שכתב המשתמש (`User`) לתשובה שהחזיר המודל (`Model`).
- `ChatMessage` שומר את התפקיד (`Role`), הטקסט (`Text`), שעת השליחה (`Timestamp`), ומאפיין מחושב `IsUser` (שעוזר ב-XAML ליישר בועות משתמש לימין ובועות AI לשמאל).
- המאפיין `Text` מממש `INotifyPropertyChanged` עם Setter מפורש, כך שהמסך יידע להתעדכן גם אם הטקסט משתנה תוך כדי.

### הקוד: `Models/MessageRole.cs` ו-`Models/ChatMessage.cs`

```csharp
namespace MauiAiApp.Models;

/// <summary>מי כתב את ההודעה בשיחה.</summary>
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

---

## 2. הממשק `IAiChatService`

### לפני הקוד: למה השירות הוא "חסר מצב" (Stateless)?
השירות **לא** שומר אצלו את רשימת ההודעות — ההיסטוריה נשמרת ב-`ChatViewModel`, והשירות רק מקבל `IReadOnlyList<ChatMessage>` בכל קריאה ושולח אותה ל-AI.
היתרון: אפשר לרשום אותו כ-Singleton, לפתוח כמה מסכי צ'אט במקביל, ולבדוק אותו בקלות בלי "זיכרון תקוע" מבדיקה קודמת.

### הקוד: `Services/IAiChatService.cs`

```csharp
using MauiAiApp.Models;

namespace MauiAiApp.Services;

/// <summary>
/// שירות צ'אט חסר מצב: מקבל את ההיסטוריה ומחזיר את התשובה הבאה.
/// </summary>
public interface IAiChatService
{
    Task<string> SendAsync(
        IReadOnlyList<ChatMessage> history,
        string? systemInstruction = null,
        CancellationToken cancellationToken = default);
}
```

---

## 3. `ChatClientMessageMapper` — המרה לפורמט ההודעות האחיד של `Microsoft.Extensions.AI`

### לפני הקוד: 2 דברים חשובים שכדאי להכיר לפני שקוראים את הקוד
1. **למה יש `using AiChatMessage = Microsoft.Extensions.AI.ChatMessage;` בראש הקובץ?**
   כי גם אצלנו (`MauiAiApp.Models.ChatMessage`) וגם בספרייה של מיקרוסופט (`Microsoft.Extensions.AI.ChatMessage`) יש מחלקה באותו שם! הכינוי (Alias) מונע התנגשות שמות בקומפילציה.
2. **תפקידי `ChatRole` ו-`TakeLast(maxMessages)`:**
   - בעולם האחיד של `Microsoft.Extensions.AI`, הודעת משתמש היא `ChatRole.User` והודעת מודל היא `ChatRole.Assistant` (המתאם של Gemini מתרגם את זה אוטומטית ל-`"model"`, ושל OpenAI/Claude ל-`"assistant"`).
   - `TakeLast(maxMessages)` שומר רק את ה-`MaxHistoryMessages` ההודעות האחרונות מ-`AiSettings`, כדי שהשיחה לא תתנפח בלי סוף ותעבור את מגבלת הטוקנים.

### הקוד: `Services/ChatClientMessageMapper.cs`

```csharp
using MauiAiApp.Models;
using AiChatMessage = Microsoft.Extensions.AI.ChatMessage;
using AiChatRole = Microsoft.Extensions.AI.ChatRole;

namespace MauiAiApp.Services;

/// <summary>
/// ממירה את הודעות האפליקציה (MauiAiApp.Models.ChatMessage) להודעות האחידות של Microsoft.Extensions.AI.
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
            .Select(m => new AiChatMessage(
                m.Role == MessageRole.User ? AiChatRole.User : AiChatRole.Assistant,
                m.Text))
            .ToList();
    }
}
```

---

## 4. המימוש `ChatClientChatService`

### לפני הקוד: ההבדל היחיד משלב 3
במקום להעביר ל-`chatClient.GetResponseAsync(...)` מחרוזת אחת (`string prompt`), מעבירים רשימת הודעות (`List<AiChatMessage>`). ה-`IChatClient` והספק שמאחוריו (Gemini / OpenAI / Claude) מטפלים בכל השאר!

### הקוד: `Services/ChatClientChatService.cs`

```csharp
using MauiAiApp.Configuration;
using MauiAiApp.Models;

namespace MauiAiApp.Services;

/// <summary>
/// דרך עבודה 2: צ'אט רב-תורי (Multi-turn) דרך IChatClient.
/// עובד באופן זהה מול Gemini, OpenAI, Claude ו-Ollama.
/// </summary>
public class ChatClientChatService : IAiChatService
{
    private readonly IChatClientFactory chatClientFactory;
    private readonly AiSettings settings;

    public ChatClientChatService(IChatClientFactory chatClientFactory, AiSettings settings)
    {
        this.chatClientFactory = chatClientFactory;
        this.settings = settings;
    }

    public async Task<string> SendAsync(
        IReadOnlyList<ChatMessage> history,
        string? systemInstruction = null,
        CancellationToken cancellationToken = default)
    {
        var messages = ChatClientMessageMapper.ToChatMessages(history, settings.MaxHistoryMessages);
        if (messages.Count == 0)
            throw new ArgumentException("אין הודעות לשליחה.", nameof(history));

        var chatClient = await chatClientFactory.GetChatClientAsync();
        var options = ChatOptionsFactory.Create(settings, systemInstruction);

        var response = await chatClient.GetResponseAsync(messages, options, cancellationToken);
        return response.Text ?? string.Empty;
    }
}
```

---

## 5. `ChatViewModel` — ניהול השיחה במסך

### לפני הקוד: למה `ObservableCollection<ChatMessage>` ולא `List<ChatMessage>`?
`List<T>` רגיל לא מודיע למסך ה-XAML כשמוסיפים לו איבר או מנקים אותו.
`ObservableCollection<ChatMessage>` שולח אוטומטית אירוע ל-`CollectionView` בכל `Add()` או `Clear()`, כך שכל הודעה חדשה מופיעה מיד על המסך.

### הקוד: `ViewModels/ChatViewModel.cs`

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

    private bool CanSend() => !IsLoading && !string.IsNullOrWhiteSpace(Draft);

    protected override void OnIsLoadingChanged()
    {
        ((Command)SendCommand).ChangeCanExecute();
    }

    public async Task SendAsync()
    {
        if (!CanSend())
            return;

        string userText = Draft.Trim();
        Draft = string.Empty;
        ErrorMessage = string.Empty;

        Messages.Add(new ChatMessage(MessageRole.User, userText));

        IsLoading = true;
        try
        {
            string reply = await chatService.SendAsync(Messages);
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

---

## 6. `Views/ChatPage.xaml` ורישום ב-DI

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:vm="clr-namespace:MauiAiApp.ViewModels"
             xmlns:models="clr-namespace:MauiAiApp.Models"
             x:Class="MauiAiApp.Views.ChatPage"
             x:DataType="vm:ChatViewModel"
             Title="צ'אט">

    <Grid RowDefinitions="Auto,*,Auto,Auto" Padding="16" RowSpacing="10">
        <HorizontalStackLayout Grid.Row="0" Spacing="10">
            <Label Text="שיחה עם העוזר" Style="{StaticResource SubHeadline}" VerticalOptions="Center" />
            <Button Text="נקה שיחה" Command="{Binding ClearCommand}" />
        </HorizontalStackLayout>

        <CollectionView Grid.Row="1" ItemsSource="{Binding Messages}">
            <CollectionView.ItemTemplate>
                <DataTemplate x:DataType="models:ChatMessage">
                    <Border Padding="12" Margin="0,4" StrokeShape="RoundRectangle 12">
                        <Label Text="{Binding Text}" />
                    </Border>
                </DataTemplate>
            </CollectionView.ItemTemplate>
        </CollectionView>

        <VerticalStackLayout Grid.Row="2" Spacing="4">
            <ActivityIndicator IsRunning="{Binding IsLoading}" IsVisible="{Binding IsLoading}" />
            <Label Text="{Binding ErrorMessage}" TextColor="Red" IsVisible="{Binding HasError}" />
        </VerticalStackLayout>

        <Grid Grid.Row="3" ColumnDefinitions="*,Auto" ColumnSpacing="8">
            <Entry Grid.Column="0" Placeholder="כתבו הודעה..." Text="{Binding Draft}" />
            <Button Grid.Column="1" Text="שליחה" Command="{Binding SendCommand}" />
        </Grid>
    </Grid>
</ContentPage>
```

רישום ב-`AddAiServices`:
```csharp
services.AddSingleton<IAiChatService, ChatClientChatService>();
```
וב-`MauiProgram.cs`:
```csharp
builder.Services.AddTransient<ChatViewModel>();
builder.Services.AddTransient<ChatPage>();
```

## שאלות בקרה לחשיבה
1. מה היה קורה אם היינו שולחים בכל פעם רק את ההודעה האחרונה של המשתמש במקום את `Messages`?
2. למה `ChatClientChatService` לא נזקק לשינוי גם אם מחליפים מ-Gemini ל-OpenAI או ל-Claude?
3. למה `Messages` הוא מסוג `ObservableCollection<ChatMessage>` ולא `List<ChatMessage>`?
