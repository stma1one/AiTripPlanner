# מדריך 5 · פלט מובנה (JSON): מחולל מסלול יומי (`ItineraryPage`)

**Branch:** `step-05-structured-itinerary` · **ממשיך מ:** `step-04-chat-and-tools`
**דרך עבודה:** `ChatResponseFormat.ForJsonSchema` (`Microsoft.Extensions.AI`) + פענוח ואימות ב-`System.Text.Json`.

## המטרה והזרימה

### חלק א': למה צריך פלט JSON מובנה (`ForJsonSchema`) במקום טקסט חופשי?

כשמבקשים ממודל AI *"תן לי 4 פעילויות לרומא"*, הוא מחזיר טקסט חופשי (לעיתים עם כוכביות, מספור שונה או הקדמות כמו *"בטח! הנה המסלול:"*). קשה ושביר לפרק טקסט כזה עם `string.Split` כדי להציג כרטיסיות מסודרות ב-`CollectionView`.

בעזרת **`ChatResponseFormat.ForJsonSchema(schema, schemaName)`** (מתוך `Microsoft.Extensions.AI`), אנחנו מעבירים למודל **סכמת JSON מחייבת** — והמודל מתחייב להחזיר **JSON נקי בלבד** שתואם בדיוק לשדות ולטיפוסים שביקשנו (`time`, `place`, `description`, `estimatedCostUsd`).

![תרשים שלב 5 — פלט JSON מובנה ומחולל מסלול יומי](../Images/Step-05-Itinerary-Json-Flow-overview.png)

> **קריאה נוספת:**
> - **נספח 5ב' בספר זה (`Step-05b-Json-Schema-Guide`):** הסבר מלא על JSON Schema, אבני הבניין, 3 דרכים ליצירת סכמה ב-C# ותבניות פרומפטים מוכנות ליצירת סכמה לפרויקט שלכם.
> - [Google AI Studio — מדריך Structured Output (פלט JSON מובנה)](https://aistudio.google.com/docs/structured-output)
> - [Microsoft Learn — סקירת Microsoft.Extensions.AI](https://learn.microsoft.com/en-us/dotnet/ai/microsoft-extensions-ai)

---

### חלק ב': מה המשתמש מקבל בסוף השלב? (`ItineraryPage`)
מסך **"מסלול יומי" (`ItineraryPage`)**: המשתמש מקליד יעד (למשל *"רומא"*, *"טוקיו"* או *"אתונה"*), ו-`TripPlanner AI` מחזיר **לוח זמנים מובנה של 4 פעילויות** (שעה, מקום, תיאור ועלות משוערת בדולרים) שמוצג ככרטיסיות מסודרות ב-`CollectionView`.

![צילום מסך חי של ItineraryPage בסוף השלב](../Images/ItineraryPage-live.png)

**איך הזרימה עובדת (צעד אחר צעד)?**

![תרשים זרימה שלב 5 — מסך ונתונים ← סכמת JSON ושירות ← Gemini API וחזרה](../Images/Step-05-Itinerary-Sequence-Flow-overview.png)

1. המשתמש מזין יעד ולוחץ **"צור מסלול"**.
2. `ItineraryViewModel` בונה סכמת JSON (`ItinerarySchema.Create(4)`) וקורא ל-`IAiJsonService.GetJsonAsync(prompt, schema, "trip_itinerary")`.
3. `ChatClientJsonService` מגדיר `options.ResponseFormat = ChatResponseFormat.ForJsonSchema(schema, schemaName)` ושולח ל-`IChatClient.GetResponseAsync`.
4. `ItineraryParser.Parse(rawJson)` ממיר את ה-JSON לאובייקט `TripItinerary` ומאמת שאין שדות ריקים או עלות שלילית.
5. הפעילויות נטענות ל-`ObservableCollection<ItineraryActivity>` ומוצגות ככרטיסיות במסך.

**מה בונים בפועל בשלב הזה?**
- **מודלים (`Models/`):** `ItineraryActivity.cs`, `TripItinerary.cs`.
- **תשתית (`Helpers/`):** `ItinerarySchema.cs`, `ItineraryParser.cs`.
- **שירותים (`Services/`):** `IAiJsonService.cs`, `ChatClientJsonService.cs`.
- **לוגיקה (`ViewModels/`):** `ItineraryViewModel.cs`.
- **מסכים וניווט (`Views/`, `AppShell.xaml`, `MauiProgram.cs`):** `ItineraryPage.xaml`, `ItineraryPage.xaml.cs`, רישום ב-DI והוספת קבוצת **`FlyoutItem` "כלים חכמים"** ב-`AppShell.xaml`.
- **בדיקות (`MauiAiApp.Tests/`):** `Step05/ItineraryTests.cs`.

---

## 1. המודלים, הסכמה (`ItinerarySchema`) והפענוח (`ItineraryParser`)

![תשתית חוצה-שכבות — מודלי JSON, Schema ו-Parser](../Images/Step-05-Itinerary-Json-Flow-block5-block5.png)

### מטרת המחלקות
- **`ItineraryActivity` ו-`TripItinerary`:** מודלי C# עם `[JsonPropertyName]` שממפים בין שמות שדות `camelCase` ב-JSON למאפייני `PascalCase` ב-C#.
- **`ItinerarySchema`:** מחלקה סטטית שבונה `JsonElement` המתאר את המבנה המדויק שהמודל חייב להחזיר (כולל `minItems`/`maxItems` ו-`minimum: 0` לעלות).
- **`ItineraryParser`:** מפענח ומאמת את ה-JSON שחזר — שכבת הגנה שנייה שמונעת קריסת UI אם חזר JSON חלקי או ערך לא תקין.

### הקוד: `Models/ItineraryActivity.cs`, `Models/TripItinerary.cs`, `Helpers/ItinerarySchema.cs`, `Helpers/ItineraryParser.cs`

```csharp
using System.Text.Json.Serialization;

namespace MauiAiApp.Models;

/// <summary>
/// A single scheduled stop in a generated day itinerary.
/// </summary>
public class ItineraryActivity
{
    [JsonPropertyName("time")]
    public string Time { get; set; } = string.Empty;

    [JsonPropertyName("place")]
    public string Place { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("estimatedCostUsd")]
    public double EstimatedCostUsd { get; set; }

    [JsonIgnore]
    public string SummaryLine => $"{Time} · {Place} (~${EstimatedCostUsd:0})";
}
```

```csharp
using System.Text.Json.Serialization;

namespace MauiAiApp.Models;

/// <summary>
/// Root structured object returned by the AI for a single-day trip itinerary.
/// </summary>
public class TripItinerary
{
    [JsonPropertyName("destination")]
    public string Destination { get; set; } = string.Empty;

    [JsonPropertyName("activities")]
    public List<ItineraryActivity> Activities { get; set; } = new();
}
```

```csharp
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MauiAiApp.Services;

/// <summary>
/// Builds a JSON Schema constraining the AI to return a structured TripItinerary.
/// </summary>
public static class ItinerarySchema
{
    public static JsonElement Create(int activityCount)
    {
        if (activityCount < 1 || activityCount > 8)
            throw new ArgumentOutOfRangeException(nameof(activityCount), "בין 1 ל-8 פעילויות.");

        var schemaNode = new JsonObject
        {
            ["type"] = "object",
            ["properties"] = new JsonObject
            {
                ["destination"] = new JsonObject { ["type"] = "string" },
                ["activities"] = new JsonObject
                {
                    ["type"] = "array",
                    ["minItems"] = activityCount,
                    ["maxItems"] = activityCount,
                    ["items"] = new JsonObject
                    {
                        ["type"] = "object",
                        ["properties"] = new JsonObject
                        {
                            ["time"] = new JsonObject { ["type"] = "string" },
                            ["place"] = new JsonObject { ["type"] = "string" },
                            ["description"] = new JsonObject { ["type"] = "string" },
                            ["estimatedCostUsd"] = new JsonObject { ["type"] = "number", ["minimum"] = 0 }
                        },
                        ["required"] = new JsonArray("time", "place", "description", "estimatedCostUsd")
                    }
                }
            },
            ["required"] = new JsonArray("destination", "activities")
        };

        return JsonSerializer.SerializeToElement(schemaNode);
    }
}
```

```csharp
using System.Text.Json;
using MauiAiApp.Models;

namespace MauiAiApp.Services;

/// <summary>
/// Deserializes and validates raw JSON returned by IAiJsonService into a TripItinerary.
/// </summary>
public static class ItineraryParser
{
    public static TripItinerary Parse(string rawJson)
    {
        if (string.IsNullOrWhiteSpace(rawJson))
            throw new FormatException("התקבלה תשובה ריקה מהמודל.");

        TripItinerary? itinerary;
        try
        {
            itinerary = JsonSerializer.Deserialize<TripItinerary>(rawJson);
        }
        catch (JsonException)
        {
            throw new FormatException("ה-JSON שחזר מהמודל אינו תקין.");
        }

        if (itinerary is null || string.IsNullOrWhiteSpace(itinerary.Destination) || itinerary.Activities.Count == 0)
            throw new FormatException("המסלול שהוחזר אינו כולל יעד או פעילויות.");

        foreach (var activity in itinerary.Activities)
        {
            if (string.IsNullOrWhiteSpace(activity.Time) || string.IsNullOrWhiteSpace(activity.Place) || activity.EstimatedCostUsd < 0)
                throw new FormatException("אחת הפעילויות במסלול אינה תקינה.");
        }

        return itinerary;
    }
}
```

---

## 2. שירות ה-JSON: `IAiJsonService` ו-`ChatClientJsonService`

![שכבה 2 — שירות ה-JSON ואכיפת ForJsonSchema](../Images/Step-05-Itinerary-Json-Flow-block3-block3.png)

### מטרת המחלקה
`ChatClientJsonService` מקבל פרומפט וסכמת JSON, מפעיל את `ChatResponseFormat.ForJsonSchema(schema, schemaName)` על אובייקט ה-`ChatOptions`, ומחזיר מחרוזת JSON נקייה מ-`IChatClient`. הממשק `IAiJsonService` מאפשר להזריק Fake בבדיקות היחידה של `ItineraryViewModel`.

### שדות ופעולות ב-`ChatClientJsonService`

| שם | סוג | תפקיד |
| :--- | :--- | :--- |
| `chatClientFactory` | שדה (`IChatClientFactory`) | מספק את מופע ה-`IChatClient` המוכן |
| `settings` | שדה (`AiSettings`) | משמש ליצירת `ChatOptions` בסיסי לפני הוספת `ResponseFormat` |
| `GetJsonAsync(...)` | פעולה (`Task<string>`) | שולחת פרומפט + `JsonElement` סכמה ומחזירה JSON מובנה |

### הקוד: `Services/IAiJsonService.cs` ו-`Services/ChatClientJsonService.cs`

```csharp
using System.Text.Json;

namespace MauiAiApp.Services;

/// <summary>
/// Requests structured JSON output constrained by a JSON Schema from the AI model.
/// </summary>
public interface IAiJsonService
{
    Task<string> GetJsonAsync(
        string prompt,
        JsonElement schema,
        string schemaName = "response",
        CancellationToken cancellationToken = default);
}
```

```csharp
using System.Text.Json;
using MauiAiApp.Configuration;
using Microsoft.Extensions.AI;

namespace MauiAiApp.Services;

/// <summary>
/// Provider-agnostic JSON service using ChatResponseFormat.ForJsonSchema.
/// </summary>
public class ChatClientJsonService : IAiJsonService
{
    private readonly IChatClientFactory chatClientFactory;
    private readonly AiSettings settings;

    public ChatClientJsonService(IChatClientFactory chatClientFactory, AiSettings settings)
    {
        this.chatClientFactory = chatClientFactory;
        this.settings = settings;
    }

    /// <inheritdoc />
    public async Task<string> GetJsonAsync(
        string prompt,
        JsonElement schema,
        string schemaName = "response",
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prompt))
            throw new ArgumentException("הבקשה ריקה.", nameof(prompt));

        var chatClient = await chatClientFactory.GetChatClientAsync();
        var options = ChatOptionsFactory.Create(settings);
        options.ResponseFormat = ChatResponseFormat.ForJsonSchema(schema, schemaName);

        var response = await chatClient.GetResponseAsync(prompt, options, cancellationToken);
        return response.Text ?? string.Empty;
    }
}
```

---

## 3. ה-ViewModel והמסך: `ItineraryViewModel` ו-`ItineraryPage`

![שכבה 1 — תצוגה ו-MVVM: ItineraryPage ו-ItineraryViewModel](../Images/Step-05-Itinerary-Json-Flow-block2-block2.png)

### פקודות ה-ViewModel (`ICommand`)

| פקודה | פעולה מופעלת | תנאי `CanExecute` | תיאור |
| :--- | :--- | :--- | :--- |
| `GenerateCommand` | `GenerateAsync()` | `!IsLoading` ו-`Destination` לא ריק | יוצר סכמה, מקבל JSON, מפענח ב-`ItineraryParser` וטוען את `Activities` |

### הקוד: `ViewModels/ItineraryViewModel.cs`

```csharp
using System.Collections.ObjectModel;
using System.Windows.Input;
using MauiAiApp.Models;
using MauiAiApp.Services;

namespace MauiAiApp.ViewModels;

/// <summary>
/// ViewModel for ItineraryPage generating a structured 4-activity daily itinerary.
/// </summary>
public class ItineraryViewModel : BaseViewModel
{
    private readonly IAiJsonService jsonService;

    public ItineraryViewModel(IAiJsonService jsonService)
    {
        this.jsonService = jsonService;
        GenerateCommand = new Command(async () => await GenerateAsync(), CanGenerate);
    }

    /// <summary>Parsed itinerary activities displayed in the CollectionView.</summary>
    public ObservableCollection<ItineraryActivity> Activities { get; } = new();

    private string destination = string.Empty;

    /// <summary>Destination city or country entered by the user.</summary>
    public string Destination
    {
        get => destination;
        set
        {
            if (destination == value)
                return;
            destination = value;
            OnPropertyChanged();
            ((Command)GenerateCommand).ChangeCanExecute();
        }
    }

    private string itineraryTitle = string.Empty;

    /// <summary>Header showing the generated itinerary destination.</summary>
    public string ItineraryTitle
    {
        get => itineraryTitle;
        set
        {
            if (itineraryTitle == value)
                return;
            itineraryTitle = value;
            OnPropertyChanged();
        }
    }

    /// <summary>Command that generates and parses a structured itinerary.</summary>
    public ICommand GenerateCommand { get; }

    private bool CanGenerate() => !IsLoading && !string.IsNullOrWhiteSpace(Destination);

    protected override void OnIsLoadingChanged()
    {
        ((Command)GenerateCommand).ChangeCanExecute();
    }

    /// <summary>Requests structured JSON from IAiJsonService and populates Activities.</summary>
    public async Task GenerateAsync()
    {
        if (!CanGenerate())
            return;

        IsLoading = true;
        ErrorMessage = string.Empty;
        Activities.Clear();
        ItineraryTitle = string.Empty;

        try
        {
            var schema = ItinerarySchema.Create(activityCount: 4);
            string prompt = $"צור מסלול יומי של 4 פעילויות בעברית ליעד: {Destination.Trim()}.";
            string rawJson = await jsonService.GetJsonAsync(prompt, schema, "trip_itinerary");

            TripItinerary parsed = ItineraryParser.Parse(rawJson);
            ItineraryTitle = $"מסלול יומי: {parsed.Destination}";
            foreach (var activity in parsed.Activities)
                Activities.Add(activity);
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

### הקוד: `Views/ItineraryPage.xaml` ו-`ItineraryPage.xaml.cs`

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:vm="clr-namespace:MauiAiApp.ViewModels"
             xmlns:models="clr-namespace:MauiAiApp.Models"
             x:Class="MauiAiApp.Views.ItineraryPage"
             x:DataType="vm:ItineraryViewModel"
             Title="מסלול יומי">

    <Grid RowDefinitions="Auto,Auto,Auto,*" Padding="16" RowSpacing="12">
        <Label Grid.Row="0"
               Text="מחולל מסלול יומי (JSON מובנה)"
               Style="{StaticResource SubHeadline}" />

        <Grid Grid.Row="1" ColumnDefinitions="*,Auto" ColumnSpacing="8">
            <Entry Grid.Column="0"
                   AutomationId="DestinationEntry"
                   Placeholder="הזינו יעד (למשל: טוקיו, פריז, אתונה)..."
                   Text="{Binding Destination}" />
            <Button Grid.Column="1"
                    AutomationId="GenerateItineraryButton"
                    Text="צור מסלול"
                    Command="{Binding GenerateCommand}" />
        </Grid>

        <VerticalStackLayout Grid.Row="2" Spacing="6">
            <ActivityIndicator IsRunning="{Binding IsLoading}" IsVisible="{Binding IsLoading}" />
            <Label Text="{Binding ErrorMessage}" TextColor="Red" IsVisible="{Binding HasError}" />
            <Label Text="{Binding ItineraryTitle}" FontAttributes="Bold" FontSize="18" />
        </VerticalStackLayout>

        <CollectionView Grid.Row="3"
                        AutomationId="ItineraryCollection"
                        ItemsSource="{Binding Activities}">
            <CollectionView.EmptyView>
                <Label Text="הקלידו יעד ולחצו 'צור מסלול' כדי לקבל לוח זמנים יומי מסודר."
                       HorizontalTextAlignment="Center"
                       VerticalOptions="Center"
                       Padding="20" />
            </CollectionView.EmptyView>
            <CollectionView.ItemTemplate>
                <DataTemplate x:DataType="models:ItineraryActivity">
                    <Border Padding="12" Margin="0,4" StrokeShape="RoundRectangle 10">
                        <VerticalStackLayout Spacing="4">
                            <Label Text="{Binding SummaryLine}" FontAttributes="Bold" />
                            <Label Text="{Binding Description}" FontSize="14" />
                        </VerticalStackLayout>
                    </Border>
                </DataTemplate>
            </CollectionView.ItemTemplate>
        </CollectionView>
    </Grid>
</ContentPage>
```

```csharp
using MauiAiApp.ViewModels;

namespace MauiAiApp.Views;

public partial class ItineraryPage : ContentPage
{
    public ItineraryPage(ItineraryViewModel viewModel)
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
    // ... הושמט לצורך בהירות (שירותים משלבים 1-4)
    <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">builder.Services.AddSingleton&lt;IAiJsonService, ChatClientJsonService&gt;();</mark>
    return builder;
}

private static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
{
    // ... הושמט לצורך בהירות
    <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">builder.Services.AddTransient&lt;ItineraryViewModel&gt;();</mark>
    return builder;
}

private static MauiAppBuilder RegisterViews(this MauiAppBuilder builder)
{
    // ... הושמט לצורך בהירות
    <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">builder.Services.AddTransient&lt;ItineraryPage&gt;();</mark>
    return builder;
}</code></pre>

### ב. הוספת קבוצת "כלים חכמים" ב-`AppShell.xaml` (מסומנת במרקר)

<pre dir="ltr" style="direction:ltr;text-align:left;background:#f8fafc;border:1px solid #cbd5e1;border-radius:8px;padding:12px 14px;white-space:pre-wrap;overflow-wrap:anywhere;font-size:12.5px;line-height:1.55;"><code>    &lt;!-- ... הושמט לצורך בהירות (FlyoutItem "תכנון טיול") --&gt;

    <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">&lt;FlyoutItem Title="כלים חכמים" FlyoutDisplayOptions="AsSingleItem"&gt;
        &lt;Tab Title="מסלול יומי"&gt;
            &lt;ShellContent Title="מסלול יומי"
                          ContentTemplate="{DataTemplate views:ItineraryPage}"
                          Route="ItineraryPage" /&gt;
        &lt;/Tab&gt;
    &lt;/FlyoutItem&gt;</mark>

    &lt;!-- ... הושמט לצורך בהירות (FlyoutItem "הגדרות") --&gt;</code></pre>

---

## 5. הפעלת בדיקות ושאלות בקרה
- עדכנו `<CompletedStep>5</CompletedStep>` ב-`MauiAiApp.Tests.csproj` והריצו `dotnet test` — בדיקות `Step05/ItineraryTests.cs` מאמתות את `ItinerarySchema`, `ItineraryParser` ו-`ItineraryViewModel`.

**שאלות בקרה:**
1. למה עדיף לעבוד עם `ChatResponseFormat.ForJsonSchema` במקום לפרסר טקסט חופשי עם `string.Split`?
2. למה חשוב לאמת את התוצאה ב-`ItineraryParser` גם כששלחנו JSON Schema?
3. למה `SummaryLine` מסומן בתכונה `[JsonIgnore]`?
