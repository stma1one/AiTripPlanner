# מדריך 4 · צ'אט רב-תורי וכלי טיולים (`TripChatPage` + `TravelTools`)

**Branch:** `step-04-chat-and-tools` · **ממשיך מ:** `step-03-ask-and-streaming`
**דרך עבודה:** `IChatClient.GetResponseAsync(messages, options)` + `.UseFunctionInvocation()` + `AIFunctionFactory.Create`.

## המטרה והזרימה

### חלק א': איך עובד צ'אט רב-תורי ומה זה Function Calling (כלים)?

**1. למה צריך לשלוח את כל היסטוריית ההודעות בכל פעם?**
מודל AI הוא **חסר מצב (Stateless)** — הוא לא "זוכר" את ההודעה הקודמת ששאלתם. כדי לנהל שיחה רציפה, שולחים לו בכל קריאה רשימת הודעות (`List<ChatMessage>`) עם תפקידים (`User` / `Assistant`), מוגבלת ל-`AiSettings.MaxHistoryMessages` כדי לשמור על מהירות ועלות נמוכה.

**2. מה זה Function Calling (כלים ב-C#)?**
מודלי שפה נוטים לטעות בחישובים מדויקים או לא לדעת מה השעה המקומית עכשיו. בעזרת **`AIFunctionFactory.Create(...)`** אנחנו חושפים למודל פונקציות C# אמיתיות שלנו (`TravelTools`) עם תיאור `[Description("...")]`. כשמגיעה שאלה כמו *"כמה זה 150 EUR בשקלים?"*, המודל מבקש להפעיל את `ConvertToShekels`, שכבת **`.UseFunctionInvocation()`** (שכבר הגדרנו ב-`GeminiChatClientFactory` בשלב 3!) מריצה את הפונקציה ב-C# ומחזירה למודל את התוצאה המדויקת, והמודל מנסח תשובה סופית בעברית.

![תרשים שלב 4 — צ'אט רב-תורי וכלי C# בשכבות ותשתית](../Images/Step-04-Chat-Tools-Flow-overview.png)

> **קריאה נוספת:**
> - [Google AI Studio — מדריך Function Calling ב-Gemini API](https://aistudio.google.com/docs/function-calling)
> - [Microsoft Learn — סקירת Microsoft.Extensions.AI](https://learn.microsoft.com/en-us/dotnet/ai/microsoft-extensions-ai)

---

### חלק ב': מה המשתמש מקבל בסוף השלב? (`TripChatPage`)
מסך **"צ'אט וכלים" (`TripChatPage`)** שבו אפשר לנהל שיחה רציפה עם מדריך הטיולים, לשאול שאלות המשך, וגם לשאול שאלות חישוביות (למשל *"כמה זה 150 EUR בשקלים?"* או *"חשב תקציב ל-5 ימים ל-2 מטיילים ב-400 ש"ח ליום"*) — ולקבל תשובות מדויקות שמבוססות על קוד ה-C# שלנו!

![צילום מסך חי של TripChatPage בסוף השלב](../Images/TripChatPage-live.png)

**איך הזרימה עובדת (צעד אחר צעד)?**

![תרשים זרימה שלב 4 — הפרדה בין המסך והנתונים, הכנה ושירות, ומעבר ל-AI וחזרה](../Images/Step-04-Chat-Sequence-Flow-overview.png)

1. המשתמש מקליד הודעה ב-`TripChatPage` ולוחץ **"שליחה"**.
2. `TripChatViewModel` מוסיף את ההודעה ל-`ObservableCollection<ChatMessage>` וקורא ל-`IAiChatService.SendAsync(Messages)`.
3. `ChatClientChatService` ממיר את ההיסטוריה דרך `ChatClientMessageMapper` (עד `MaxHistoryMessages`) ומצרף את רשימת הכלים (`AITool`) ל-`ChatOptions`.
4. `IChatClient` שולח ל-Gemini; אם המודל מבקש להפעיל כלי מ-`TravelTools`, שכבת `UseFunctionInvocation()` מריצה אותו ומחזירה למודל את התוצאה.
5. התשובה הסופית מתווספת ל-`Messages` ומוצגת מיד ב-`CollectionView`.

**מה בונים בפועל בשלב הזה?**
- **מודלים ותשתית (`Models/`, `Helpers/`):** `MessageRole.cs`, `ChatMessage.cs`, `ChatClientMessageMapper.cs`.
- **שירותים (`Services/`):** `TravelTools.cs`, `IAiChatService.cs`, `ChatClientChatService.cs`.
- **לוגיקה (`ViewModels/`):** `TripChatViewModel.cs`.
- **מסכים וניווט (`Views/`, `AppShell.xaml`, `MauiProgram.cs`):** `TripChatPage.xaml`, `TripChatPage.xaml.cs`, רישום `AITool` ו-`IAiChatService` ב-DI, והוספת הטאב **"צ'אט וכלים"** ל-`AppShell.xaml`.
- **בדיקות (`MauiAiApp.Tests/`):** `Step04/TripChatAndToolsTests.cs`.

---

## 1. המודלים וההמרה: `MessageRole`, `ChatMessage` ו-`ChatClientMessageMapper`

![תשתית חוצה-שכבות — מודלים, Mapper ורישום כלים](../Images/Step-04-Chat-Tools-Flow-block5-block5.png)

### מטרת המחלקות
- **`MessageRole` ו-`ChatMessage`:** מייצגים הודעה בצ'אט שלנו (צד ה-UI, עם `SenderLabel` ו-`INotifyPropertyChanged`) בלי להיות תלויים בטיפוסים פנימיים של `Microsoft.Extensions.AI`.
- **`ChatClientMessageMapper`:** מתרגם את רשימת ה-`ChatMessage` של האפליקציה לרשימת `Microsoft.Extensions.AI.ChatMessage`, מסנן הודעות ריקות וחותך ל-`maxMessages` האחרונות (`TakeLast`).

### תכונות ופעולות ב-`ChatMessage`

| שם | סוג | תפקיד |
| :--- | :--- | :--- |
| `Role` | תכונה (`MessageRole`) | מזהה מי שלח את ההודעה (`User` או `Model`) |
| `Timestamp` | תכונה (`DateTime`) | שעת יצירת ההודעה |
| `IsUser` | תכונה מחושבת (`bool`) | מחזירה `true` אם ההודעה היא מהמשתמש |
| `SenderLabel` | תכונה מחושבת (`string`) | מחזירה `"אני"` או `"TripPlanner AI"` לתצוגה בכרטיסייה |
| `Text` | תכונה (`string`) | תוכן ההודעה; מפעילה `OnPropertyChanged()` בעת שינוי |
| `OnPropertyChanged(...)` | פעולה פרטית | מפעילה את אירוע `PropertyChanged` לעדכון ה-UI |

### הקוד: `Models/MessageRole.cs`, `Models/ChatMessage.cs`, `Helpers/ChatClientMessageMapper.cs`

```csharp
namespace MauiAiApp.Models;

/// <summary>
/// Identifies who sent a message in the trip chat conversation.
/// </summary>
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
/// Represents a single message bubble displayed in TripChatPage.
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
    public string SenderLabel => IsUser ? "אני" : "TripPlanner AI";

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

```csharp
using MauiAiApp.Models;
using AiChatMessage = Microsoft.Extensions.AI.ChatMessage;
using AiChatRole = Microsoft.Extensions.AI.ChatRole;

namespace MauiAiApp.Services;

/// <summary>
/// Maps app ChatMessage items into Microsoft.Extensions.AI messages, bounded by MaxHistoryMessages.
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

## 2. כלי הטיולים ושירות הצ'אט: `TravelTools`, `IAiChatService` ו-`ChatClientChatService`

![שכבה 2 — שירות הצ'אט, כלי TravelTools ו-UseFunctionInvocation](../Images/Step-04-Chat-Tools-Flow-block3-block3.png)

### מטרת המחלקות
- **`TravelTools`:** אוסף פונקציות C# טהורות עם תכונת **`[Description("...")]`** שהמודל קורא כדי להבין מתי ואיך להפעיל כל כלי.
- **`IAiChatService` / `ChatClientChatService`:** שירות הצ'אט הרב-תורי. הממשק `IAiChatService` מאפשר לבדוק את `TripChatViewModel` עם Fake בבדיקות היחידה, ובעתיד גם להחליף לשרת מתווך בלי לשנות את ה-ViewModel.

### שדות ופעולות ב-`TravelTools`

| שם | סוג | תפקיד |
| :--- | :--- | :--- |
| `RatesToIls` | שדה סטטי (`Dictionary`) | טבלת שערי המרה משוערים לשקלים (`USD`, `EUR`, `GBP`, `JPY`) |
| `ConvertToShekels(...)` | פעולה (`string`) | ממירה סכום במטבע זר לשקלים חדשים (`ILS`) |
| `CalculateTripBudget(...)` | פעולה (`double`) | מחשבת תקציב טיול כולל לפי ימים, תקציב יומי ומספר מטיילים |
| `GetCurrentLocalTime()` | פעולה (`string`) | מחזירה את התאריך והשעה המקומיים של המכשיר |

### שדות ופעולות ב-`ChatClientChatService`

| שם | סוג | תפקיד |
| :--- | :--- | :--- |
| `chatClientFactory` | שדה (`IChatClientFactory`) | מספק `IChatClient` (שכבר כולל `.UseFunctionInvocation()`) |
| `settings` | שדה (`AiSettings`) | מספק `MaxHistoryMessages` והגדרות `ChatOptions` |
| `tools` | שדה (`IReadOnlyList<AITool>`) | רשימת הכלים שמוזרקת מ-DI ומצורפת ל-`ChatOptions.Tools` |
| `SendAsync(...)` | פעולה (`Task<string>`) | שולחת היסטוריה + כלים ומחזירה את תשובת המודל |

### הקוד: `Services/TravelTools.cs`, `Services/IAiChatService.cs`, `Services/ChatClientChatService.cs`

```csharp
using System.ComponentModel;

namespace MauiAiApp.Services;

/// <summary>
/// C# travel helper functions exposed to the AI model via Function Calling.
/// </summary>
public class TravelTools
{
    private static readonly Dictionary<string, double> RatesToIls = new(StringComparer.OrdinalIgnoreCase)
    {
        ["USD"] = 3.70,
        ["EUR"] = 4.00,
        ["GBP"] = 4.70,
        ["JPY"] = 0.024
    };

    [Description("ממיר סכום במטבע זר (USD, EUR, GBP, JPY) לשקלים חדשים (ILS).")]
    public string ConvertToShekels(
        [Description("הסכום במטבע הזר")] double amount,
        [Description("קוד המטבע, למשל USD, EUR, GBP או JPY")] string currencyCode)
    {
        if (amount < 0)
            return "הסכום חייב להיות חיובי.";

        if (!RatesToIls.TryGetValue(currencyCode.Trim(), out double rate))
            return $"המטבע '{currencyCode}' אינו נתמך. מטבעות נתמכים: USD, EUR, GBP, JPY.";

        double shekels = Math.Round(amount * rate, 2);
        return $"{amount:0.##} {currencyCode.ToUpperInvariant()} = {shekels:0.##} ₪ (לפי שער משוער {rate})";
    }

    [Description("מחשב תקציב כולל משוער לטיול לפי מספר ימים, תקציב יומי ומספר מטיילים.")]
    public double CalculateTripBudget(
        [Description("מספר ימי הטיול")] int days,
        [Description("תקציב יומי ממוצע למטייל בשקלים")] double dailyBudgetPerPersonIls,
        [Description("מספר המטיילים")] int travelers = 1)
    {
        if (days <= 0 || dailyBudgetPerPersonIls < 0 || travelers <= 0)
            return 0;

        return Math.Round(days * dailyBudgetPerPersonIls * travelers, 2);
    }

    [Description("מחזיר את השעה הנוכחית המקומית של המשתמש.")]
    public string GetCurrentLocalTime()
    {
        return DateTime.Now.ToString("dd/MM/yyyy HH:mm");
    }
}
```

```csharp
using MauiAiApp.Models;

namespace MauiAiApp.Services;

/// <summary>
/// Sends a multi-turn conversation history to the AI model and returns the assistant reply.
/// </summary>
public interface IAiChatService
{
    Task<string> SendAsync(
        IReadOnlyList<ChatMessage> history,
        string? systemInstruction = null,
        CancellationToken cancellationToken = default);
}
```

```csharp
using MauiAiApp.Configuration;
using Microsoft.Extensions.AI;
using ChatMessage = MauiAiApp.Models.ChatMessage;

namespace MauiAiApp.Services;

/// <summary>
/// Multi-turn chat service over IChatClient with automatic C# tool invocation.
/// </summary>
public class ChatClientChatService : IAiChatService
{
    private readonly IChatClientFactory chatClientFactory;
    private readonly AiSettings settings;
    private readonly IReadOnlyList<AITool> tools;

    public ChatClientChatService(
        IChatClientFactory chatClientFactory,
        AiSettings settings,
        IEnumerable<AITool> tools)
    {
        this.chatClientFactory = chatClientFactory;
        this.settings = settings;
        this.tools = tools.ToList();
    }

    /// <inheritdoc />
    public async Task<string> SendAsync(
        IReadOnlyList<ChatMessage> history,
        string? systemInstruction = null,
        CancellationToken cancellationToken = default)
    {
        var messages = ChatClientMessageMapper.ToChatMessages(history, settings.MaxHistoryMessages);
        if (messages.Count == 0)
            throw new ArgumentException("אין הודעות לשליחה.", nameof(history));

        var chatClient = await chatClientFactory.GetChatClientAsync();
        var options = ChatOptionsFactory.Create(settings, systemInstruction, tools);

        var response = await chatClient.GetResponseAsync(messages, options, cancellationToken);
        return response.Text ?? string.Empty;
    }
}
```

### מושגים חשובים מאחורי הקוד
- **למה `[Description("...")]` חשוב כל כך?** המודל לא רואה את גוף הפונקציה ב-C# — הוא מקבל רק את שם המתודה, הפרמטרים והתיאורים ב-`[Description]`. תיאור מדויק עוזר לו לבחור בכלי הנכון ולהעביר פרמטרים תקינים.
- **למה `SendAsync` לא נכשל בקריאה הראשונה כשאין עדיין "היסטוריה"?** ב-`TripChatViewModel.SendAsync()`, ההודעה החדשה של המשתמש נוספת ל-`Messages` **לפני** הקריאה ל-`chatService.SendAsync(Messages)` — כך שגם בפנייה הראשונה הרשימה כבר מכילה איבר אחד (`Messages.Count == 1`). ב-API של צ'אט אין שדה נפרד ל"היסטוריה" ושדה נפרד ל"פרומפט נוכחי": המודל מקבל רשימה אחת כרונולוגית ומתייחס להודעה האחרונה בה כאל הבקשה הנוכחית. הבדיקה `if (messages.Count == 0)` היא הגנה בלבד למקרה של קריאה שגויה עם רשימה ריקה.
- **למה פעולות `TravelTools` אינן `static`?** טכנית `AIFunctionFactory.Create(...)` תומך גם בפעולות `static`, אבל כתיבת `TravelTools` כמחלקת מופע (Instance) שנרשמת ב-DI מכינה את הקוד להרחבה אמיתית — ברגע שכלי יצטרך לגשת ל-SQLite, ל-`HttpClient` (למשל שערי מטבע חיים או מזג אוויר) או לשירותי מכשיר, הוא יוכל לקבל אותם בהזרקת תלויות בבנאי, וכן להיבדק בקלות בבדיקות יחידה.
- **שימו לב לכינוי `using ChatMessage = MauiAiApp.Models.ChatMessage;`:** מכיוון שגם ל-`Microsoft.Extensions.AI` וגם לנו יש מחלקה בשם `ChatMessage`, מגדירים כינוי מפורש בראש הקובץ כדי למנוע התנגשות שמות.

---

## 3. ה-ViewModel והמסך: `TripChatViewModel` ו-`TripChatPage`

![שכבה 1 — תצוגה ו-MVVM: TripChatPage ו-TripChatViewModel](../Images/Step-04-Chat-Tools-Flow-block2-block2.png)

### פקודות ה-ViewModel (`ICommand`)

| פקודה | פעולה מופעלת | תנאי `CanExecute` | תיאור |
| :--- | :--- | :--- | :--- |
| `SendCommand` | `SendAsync()` | `!IsLoading` ו-`Draft` לא ריק | מוסיף הודעת משתמש ושולח את ההיסטוריה ל-`IAiChatService` |
| `ClearCommand` | `Clear()` | `!IsLoading` | מנקה את רשימת ההודעות ואת הודעת השגיאה |

### הקוד: `ViewModels/TripChatViewModel.cs`

```csharp
using System.Collections.ObjectModel;
using System.Windows.Input;
using MauiAiApp.Models;
using MauiAiApp.Services;

namespace MauiAiApp.ViewModels;

/// <summary>
/// ViewModel for TripChatPage managing multi-turn conversation history and commands.
/// </summary>
public class TripChatViewModel : BaseViewModel
{
    private readonly IAiChatService chatService;

    public TripChatViewModel(IAiChatService chatService)
    {
        this.chatService = chatService;
        SendCommand = new Command(async () => await SendAsync(), CanSend);
        ClearCommand = new Command(Clear, () => !IsLoading);
    }

    /// <summary>Conversation messages bound to the CollectionView.</summary>
    public ObservableCollection<ChatMessage> Messages { get; } = new();

    private string draft = string.Empty;

    /// <summary>Current text typed by the user before sending.</summary>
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

    /// <summary>Sends the draft message and appends the AI reply.</summary>
    public ICommand SendCommand { get; }

    /// <summary>Clears the entire chat history.</summary>
    public ICommand ClearCommand { get; }

    private bool CanSend() => !IsLoading && !string.IsNullOrWhiteSpace(Draft);

    protected override void OnIsLoadingChanged()
    {
        ((Command)SendCommand).ChangeCanExecute();
        ((Command)ClearCommand).ChangeCanExecute();
    }

    /// <summary>Appends the user message, calls IAiChatService, and appends the model reply.</summary>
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

    /// <summary>Clears all messages and resets any error message.</summary>
    public void Clear()
    {
        Messages.Clear();
        ErrorMessage = string.Empty;
    }
}
```

### הקוד: `Views/TripChatPage.xaml` ו-`TripChatPage.xaml.cs`

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:vm="clr-namespace:MauiAiApp.ViewModels"
             xmlns:models="clr-namespace:MauiAiApp.Models"
             x:Class="MauiAiApp.Views.TripChatPage"
             x:DataType="vm:TripChatViewModel"
             Title="צ'אט וכלים">

    <Grid RowDefinitions="Auto,*,Auto,Auto" Padding="16" RowSpacing="10">
        <Grid Grid.Row="0" ColumnDefinitions="*,Auto" ColumnSpacing="10">
            <Label Grid.Column="0"
                   Text="צ'אט תכנון טיול (כולל המרת מטבע ותקציב)"
                   Style="{StaticResource SubHeadline}"
                   LineBreakMode="WordWrap"
                   VerticalOptions="Center" />
            <Button Grid.Column="1"
                    AutomationId="ClearChatButton"
                    Text="נקה"
                    VerticalOptions="Center"
                    Command="{Binding ClearCommand}" />
        </Grid>

        <CollectionView Grid.Row="1"
                        AutomationId="ChatMessagesCollection"
                        ItemsSource="{Binding Messages}">
            <CollectionView.EmptyView>
                <Label Text="נסו לשאול: 'אני מתכנן טיול לרומא, כמה זה 150 EUR בשקלים?'"
                       HorizontalTextAlignment="Center"
                       VerticalOptions="Center"
                       Padding="20" />
            </CollectionView.EmptyView>
            <CollectionView.ItemTemplate>
                <DataTemplate x:DataType="models:ChatMessage">
                    <Border Padding="12" Margin="0,4" StrokeShape="RoundRectangle 12">
                        <VerticalStackLayout Spacing="4">
                            <Label Text="{Binding SenderLabel}" FontAttributes="Bold" FontSize="12" />
                            <Label Text="{Binding Text}" />
                        </VerticalStackLayout>
                    </Border>
                </DataTemplate>
            </CollectionView.ItemTemplate>
        </CollectionView>

        <VerticalStackLayout Grid.Row="2" Spacing="4">
            <ActivityIndicator IsRunning="{Binding IsLoading}" IsVisible="{Binding IsLoading}" />
            <Label Text="{Binding ErrorMessage}" TextColor="Red" IsVisible="{Binding HasError}" />
        </VerticalStackLayout>

        <Grid Grid.Row="3" ColumnDefinitions="*,Auto" ColumnSpacing="8">
            <Entry Grid.Column="0"
                   AutomationId="ChatDraftEntry"
                   Placeholder="כתבו הודעה למדריך..."
                   Text="{Binding Draft}" />
            <Button Grid.Column="1"
                    AutomationId="SendChatButton"
                    Text="שליחה"
                    Command="{Binding SendCommand}" />
        </Grid>
    </Grid>
</ContentPage>
```

```csharp
using MauiAiApp.ViewModels;

namespace MauiAiApp.Views;

public partial class TripChatPage : ContentPage
{
    public TripChatPage(TripChatViewModel viewModel)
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
    // ... הושמט לצורך בהירות (שירותים משלבים 1-3)

    <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">TravelTools travelTools = new TravelTools();
    builder.Services.AddSingleton(travelTools);
    builder.Services.AddSingleton&lt;AITool&gt;(AIFunctionFactory.Create(travelTools.ConvertToShekels));
    builder.Services.AddSingleton&lt;AITool&gt;(AIFunctionFactory.Create(travelTools.CalculateTripBudget));
    builder.Services.AddSingleton&lt;AITool&gt;(AIFunctionFactory.Create(travelTools.GetCurrentLocalTime));
    builder.Services.AddSingleton&lt;IAiChatService, ChatClientChatService&gt;();</mark>
    return builder;
}

private static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
{
    // ... הושמט לצורך בהירות
    <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">builder.Services.AddTransient&lt;TripChatViewModel&gt;();</mark>
    return builder;
}

private static MauiAppBuilder RegisterViews(this MauiAppBuilder builder)
{
    // ... הושמט לצורך בהירות
    <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">builder.Services.AddTransient&lt;TripChatPage&gt;();</mark>
    return builder;
}</code></pre>

### ב. תוספת הטאב "צ'אט וכלים" ב-`AppShell.xaml` (מסומנת במרקר)

<pre dir="ltr" style="direction:ltr;text-align:left;background:#f8fafc;border:1px solid #cbd5e1;border-radius:8px;padding:12px 14px;white-space:pre-wrap;overflow-wrap:anywhere;font-size:12.5px;line-height:1.55;"><code>    &lt;FlyoutItem Title="תכנון טיול" FlyoutDisplayOptions="AsSingleItem"&gt;
        &lt;!-- ... הושמט לצורך בהירות (Tabs "בית" ו-"שאל מדריך") --&gt;
        <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">&lt;Tab Title="צ'אט וכלים"&gt;
            &lt;ShellContent Title="צ'אט וכלים"
                          ContentTemplate="{DataTemplate views:TripChatPage}"
                          Route="TripChatPage" /&gt;
        &lt;/Tab&gt;</mark>
    &lt;/FlyoutItem&gt;</code></pre>

---

## 5. הפעלת בדיקות ושאלות בקרה
- עדכנו `<CompletedStep>4</CompletedStep>` ב-`MauiAiApp.Tests.csproj` והריצו `dotnet test` — בדיקות `Step04/TripChatAndToolsTests.cs` מאמתות את `TravelTools`, את `ChatClientMessageMapper` ואת `TripChatViewModel`.

**שאלות בקרה:**
1. למה שולחים את כל `Messages` בכל קריאה לצ'אט (מוגבל ב-`MaxHistoryMessages`)?
2. מה התפקיד של `.UseFunctionInvocation()` ב-`GeminiChatClientFactory`, ומה היה קורה בלעדיו?
3. למה כל כלי ב-`TravelTools` רשום ב-DI בתור `AITool` דרך `AIFunctionFactory.Create(...)`?
