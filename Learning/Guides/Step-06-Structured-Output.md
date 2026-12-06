# מדריך 6 · פלט מובנה (JSON): חידון שנוצר על ידי AI

**Branch:** `step-06-structured-output` · **ממשיך מ:** `step-05-streaming`
**דרך עבודה:** `ResponseMimeType = "application/json"` + `ResponseJsonSchema`.

## המטרה
עד עכשיו קיבלנו **טקסט חופשי** - טוב לבני אדם, גרוע לקוד. אם רוצים להציג חידון עם 4 תשובות וסימון התשובה הנכונה, צריך **נתונים**.
נבקש מהמודל להחזיר JSON שמתאים בדיוק לסכמה שלנו, נמיר אותו לאובייקטים, ו**נבדוק אותו** - כי לא סומכים על AI בעיניים עצומות.

## 1. המודלים

```csharp
using System.Text.Json.Serialization;

namespace MauiAiApp.Models;

/// <summary>שאלה אמריקאית אחת. השמות ב-JsonPropertyName תואמים לסכמה (QuizSchema).</summary>
public class QuizQuestion
{
    [JsonPropertyName("question")]
    public string Question { get; set; } = string.Empty;

    [JsonPropertyName("options")]
    public List<string> Options { get; set; } = new();

    [JsonPropertyName("correctIndex")]
    public int CorrectIndex { get; set; }

    [JsonPropertyName("explanation")]
    public string Explanation { get; set; } = string.Empty;

    [JsonIgnore]
    public string CorrectAnswer =>
        CorrectIndex >= 0 && CorrectIndex < Options.Count ? Options[CorrectIndex] : string.Empty;
}
```

```csharp
using System.Text.Json.Serialization;

namespace MauiAiApp.Models;

public class Quiz
{
    [JsonPropertyName("topic")]
    public string Topic { get; set; } = string.Empty;

    [JsonPropertyName("questions")]
    public List<QuizQuestion> Questions { get; set; } = new();
}
```

`JsonPropertyName` קושר כל מאפיין C# ‏(PascalCase) לשם בסכמה (camelCase).

## 2. הסכמה (JSON Schema)

```csharp
using System.Text.Json.Nodes;

namespace MauiAiApp.Services;

/// <summary>
/// ה-JSON Schema של חידון. לפי התיעוד: לא משכפלים את הסכמה בתוך ה-prompt.
/// JsonNode שומר על סדר השדות - חשוב ל-Gemini.
/// </summary>
public static class QuizSchema
{
    public static JsonNode Create(int questionCount)
    {
        if (questionCount < 1 || questionCount > 10)
            throw new ArgumentOutOfRangeException(nameof(questionCount), "בין 1 ל-10 שאלות.");

        return new JsonObject
        {
            ["type"] = "object",
            ["properties"] = new JsonObject
            {
                ["topic"] = new JsonObject { ["type"] = "string" },
                ["questions"] = new JsonObject
                {
                    ["type"] = "array",
                    ["minItems"] = questionCount,
                    ["maxItems"] = questionCount,
                    ["items"] = new JsonObject
                    {
                        ["type"] = "object",
                        ["properties"] = new JsonObject
                        {
                            ["question"] = new JsonObject { ["type"] = "string" },
                            ["options"] = new JsonObject
                            {
                                ["type"] = "array",
                                ["minItems"] = 4,
                                ["maxItems"] = 4,
                                ["items"] = new JsonObject { ["type"] = "string" }
                            },
                            ["correctIndex"] = new JsonObject { ["type"] = "integer", ["minimum"] = 0, ["maximum"] = 3 },
                            ["explanation"] = new JsonObject { ["type"] = "string" }
                        },
                        ["required"] = new JsonArray("question", "options", "correctIndex", "explanation")
                    }
                }
            },
            ["required"] = new JsonArray("topic", "questions")
        };
    }
}
```

לפי תיעוד ה-SDK:
- **לא משכפלים** את הסכמה בתוך ה-prompt (זה פוגע באיכות).
- עדיף `ResponseJsonSchema` עם `JsonNode`, כי `JsonObject` שומר על **סדר השדות** - ו-Gemini רגיש לסדר.

## 3. שירות JSON כללי

```csharp
using System.Text.Json.Nodes;

namespace MauiAiApp.Services;

/// <summary>
/// פלט מובנה: מבקשים מהמודל להחזיר JSON שמתאים לסכמה (JSON Schema).
/// מחזיר את ה-JSON כמחרוזת; ההמרה לאובייקט נעשית במחלקה נפרדת.
/// </summary>
public interface IAiJsonService
{
    Task<string> GetJsonAsync(string prompt, JsonNode schema, CancellationToken cancellationToken = default);
}
```

```csharp
using System.Text.Json.Nodes;
using MauiAiApp.Configuration;

namespace MauiAiApp.Services;

/// <summary>
/// דרך עבודה 4: ResponseMimeType = application/json + ResponseJsonSchema.
/// https://googleapis.github.io/dotnet-genai/ (Json response schema)
/// </summary>
public class GeminiJsonService : IAiJsonService
{
    private readonly IGeminiClientFactory clientFactory;
    private readonly AiSettings settings;

    public GeminiJsonService(IGeminiClientFactory clientFactory, AiSettings settings)
    {
        this.clientFactory = clientFactory;
        this.settings = settings;
    }

    public async Task<string> GetJsonAsync(string prompt, JsonNode schema, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prompt))
            throw new ArgumentException("הבקשה ריקה.", nameof(prompt));
        ArgumentNullException.ThrowIfNull(schema);

        var client = await clientFactory.GetClientAsync();
        var config = GeminiConfigFactory.Create(settings);
        config.ResponseMimeType = "application/json";
        config.ResponseJsonSchema = schema;

        var response = await client.Models.GenerateContentAsync(
            model: settings.Model,
            contents: prompt,
            config: config,
            cancellationToken: cancellationToken);

        return response.Text ?? string.Empty;
    }
}
```

השירות לא יודע כלום על חידונים. הוא יודע "לבקש JSON לפי סכמה". אפשר להשתמש בו לכל דבר: כרטיסיות, מערכת שעות, ניתוח טקסט.

## 4. המרה ובדיקה

```csharp
using System.Text.Json.Serialization;
using MauiAiApp.Models;

namespace MauiAiApp.Services;

/// <summary>
/// System.Text.Json Source Generator: הקוד לקריאת JSON נוצר בזמן קומפילציה.
/// עובד גם כשהאפליקציה עוברת Trimming (Android/iOS ב-Release).
/// </summary>
[JsonSerializable(typeof(Quiz))]
internal partial class AiJsonContext : JsonSerializerContext
{
}
```

```csharp
using System.Text.Json;
using MauiAiApp.Models;

namespace MauiAiApp.Services;

/// <summary>ממירה JSON שהגיע מהמודל ל-Quiz, ובודקת שהוא תקין. לא סומכים על ה-AI בעיניים עצומות!</summary>
public static class QuizParser
{
    public static Quiz Parse(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            throw new FormatException("המודל החזיר תשובה ריקה.");

        Quiz? quiz;
        try
        {
            quiz = JsonSerializer.Deserialize(json, AiJsonContext.Default.Quiz);
        }
        catch (JsonException ex)
        {
            throw new FormatException("המודל החזיר JSON לא תקין.", ex);
        }

        if (quiz is null || quiz.Questions.Count == 0)
            throw new FormatException("בחידון אין שאלות.");

        foreach (var question in quiz.Questions)
        {
            if (string.IsNullOrWhiteSpace(question.Question))
                throw new FormatException("נמצאה שאלה ריקה.");
            if (question.Options.Count < 2)
                throw new FormatException("לכל שאלה צריכות להיות לפחות 2 תשובות.");
            if (question.CorrectIndex < 0 || question.CorrectIndex >= question.Options.Count)
                throw new FormatException("CorrectIndex מחוץ לטווח.");
        }

        return quiz;
    }
}
```

- **Source Generator** (`AiJsonContext`) - קוד ההמרה נוצר בזמן קומפילציה. באנדרואיד/iOS ב-Release יש Trimming, ו-Reflection עלול להיכשל. כך זה עובד תמיד.
- `QuizParser` זורק `FormatException` עם הודעה בעברית לכל בעיה: JSON שבור, אין שאלות, `CorrectIndex` מחוץ לטווח.

## 5. שירות "עסקי": QuizService

```csharp
using MauiAiApp.Models;

namespace MauiAiApp.Services;

/// <summary>שירות "עסקי": יודע לבנות חידון. משתמש ב-IAiJsonService ולא מכיר את ה-SDK בכלל.</summary>
public class QuizService : IQuizService
{
    private readonly IAiJsonService jsonService;

    public QuizService(IAiJsonService jsonService)
    {
        this.jsonService = jsonService;
    }

    public static string BuildPrompt(string topic, int questionCount)
    {
        return $"צור חידון אמריקאי בעברית לתלמידי תיכון בנושא \"{topic}\" " +
               $"עם {questionCount} שאלות. לכל שאלה 4 תשובות ורק אחת נכונה, והסבר קצר.";
    }

    public async Task<Quiz> CreateQuizAsync(string topic, int questionCount, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(topic))
            throw new ArgumentException("חובה לכתוב נושא.", nameof(topic));

        var schema = QuizSchema.Create(questionCount);
        string json = await jsonService.GetJsonAsync(BuildPrompt(topic.Trim(), questionCount), schema, cancellationToken);
        return QuizParser.Parse(json);
    }
}
```

שתי שכבות:
`QuizViewModel` ← `IQuizService` (חידונים) ← `IAiJsonService` (AI) ← Gemini.
כל שכבה עושה דבר אחד, וכל שכבה נבדקת בנפרד.

## 6. ViewModel ו-Page

```csharp
using System.Collections.ObjectModel;
using System.Windows.Input;
using MauiAiApp.Models;
using MauiAiApp.Services;

namespace MauiAiApp.ViewModels;

public class QuizViewModel : BaseViewModel
{
    private readonly IQuizService quizService;

    public QuizViewModel(IQuizService quizService)
    {
        this.quizService = quizService;
        CreateCommand = new Command(async () => await CreateAsync(), CanCreate);
    }

    public ObservableCollection<QuizQuestion> Questions { get; } = new();

    private string topic = string.Empty;
    public string Topic
    {
        get => topic;
        set
        {
            if (topic == value)
                return;
            topic = value;
            OnPropertyChanged();
            ((Command)CreateCommand).ChangeCanExecute();
        }
    }

    private int questionCount = 3;
    public int QuestionCount
    {
        get => questionCount;
        set
        {
            if (questionCount == value)
                return;
            questionCount = value;
            OnPropertyChanged();
        }
    }

    public ICommand CreateCommand { get; }

    private bool CanCreate()
    {
        return !IsLoading && !string.IsNullOrWhiteSpace(Topic);
    }

    protected override void OnIsLoadingChanged()
    {
        ((Command)CreateCommand).ChangeCanExecute();
    }

    public async Task CreateAsync()
    {
        if (!CanCreate())
            return;

        IsLoading = true;
        ErrorMessage = string.Empty;
        Questions.Clear();
        try
        {
            Quiz quiz = await quizService.CreateQuizAsync(Topic, QuestionCount);
            foreach (var question in quiz.Questions)
                Questions.Add(question);
        }
        catch (FormatException ex)
        {
            ErrorMessage = $"התשובה מה-AI לא תקינה: {ex.Message}";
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

```xml
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
             xmlns:vm="clr-namespace:MauiAiApp.ViewModels"
             xmlns:models="clr-namespace:MauiAiApp.Models"
             x:Class="MauiAiApp.Views.QuizPage"
             x:DataType="vm:QuizViewModel"
             Title="חידון">

    <Grid RowDefinitions="Auto,Auto,Auto,*" Padding="16" RowSpacing="10">
        <Entry Grid.Row="0" Placeholder="נושא החידון (למשל: לולאות ב-C#)" Text="{Binding Topic}" />

        <HorizontalStackLayout Grid.Row="1" Spacing="10">
            <Label Text="{Binding QuestionCount, StringFormat='מספר שאלות: {0}'}" VerticalOptions="Center" />
            <Stepper Minimum="1" Maximum="10" Increment="1" Value="{Binding QuestionCount}" />
            <Button Text="צור חידון" Command="{Binding CreateCommand}" />
        </HorizontalStackLayout>

        <VerticalStackLayout Grid.Row="2">
            <ActivityIndicator IsRunning="{Binding IsLoading}" IsVisible="{Binding IsLoading}" />
            <Label Text="{Binding ErrorMessage}" TextColor="Red" IsVisible="{Binding HasError}" />
        </VerticalStackLayout>

        <CollectionView Grid.Row="3" ItemsSource="{Binding Questions}">
            <CollectionView.ItemTemplate>
                <DataTemplate x:DataType="models:QuizQuestion">
                    <Border Margin="0,6" Padding="12" StrokeShape="RoundRectangle 8">
                        <VerticalStackLayout Spacing="4">
                            <Label Text="{Binding Question}" FontAttributes="Bold" />
                            <VerticalStackLayout BindableLayout.ItemsSource="{Binding Options}">
                                <BindableLayout.ItemTemplate>
                                    <DataTemplate x:DataType="x:String">
                                        <Label Text="{Binding ., StringFormat='• {0}'}" />
                                    </DataTemplate>
                                </BindableLayout.ItemTemplate>
                            </VerticalStackLayout>
                            <Label Text="{Binding CorrectAnswer, StringFormat='תשובה נכונה: {0}'}" TextColor="Green" />
                            <Label Text="{Binding Explanation}" FontSize="12" />
                        </VerticalStackLayout>
                    </Border>
                </DataTemplate>
            </CollectionView.ItemTemplate>
        </CollectionView>
    </Grid>

</ContentPage>
```

`BindableLayout` מציג את רשימת התשובות בתוך כל כרטיס, ו-`CorrectAnswer` הוא מאפיין מחושב ב-Model.

## 7. רישום
```csharp
services.AddSingleton<IAiJsonService, GeminiJsonService>();   // AddAiServices
services.AddSingleton<IQuizService, QuizService>();
builder.Services.AddTransient<QuizViewModel>();               // MauiProgram
builder.Services.AddTransient<QuizPage>();
```

## 8. הרצה
נושא: "לולאות ב-C#", 3 שאלות. נסו נושא אחר ומספר שאלות אחר.

## 9. בדיקות - אילו Skip למחוק
1. `CompletedStep` ← `6`.
2. בקובץ `Step06/QuizTests.cs` מחקו את כל ה-`Skip` של `"שלב 6 - דוגמה"` (6 בדיקות; אחת מהן `Theory` עם 4 מקרים).
3. `dotnet test`.

## משימת יישום · כרטיסיות לימוד (Flashcards)

<div class="task" markdown="1">

בנו פיצ'ר מלא **באותו מבנה** של החידון, ושימו לב שאת `IAiJsonService` לא צריך לשנות בכלל.

1. `Models/Flashcard.cs` - ‏`Term`, `Definition` (עם `JsonPropertyName("term")`, `("definition")`), ו-`FlashcardDeck` עם `List<Flashcard> Cards` (`"cards"`).
2. `Services/FlashcardSchema.cs` - `public static JsonNode Create(int count)`. אובייקט עם `cards` (מערך), ולכל פריט `required` = `["term", "definition"]` **בסדר הזה**.
3. `Services/FlashcardParser.cs` - `public static List<Flashcard> Parse(string json)`. זורק `FormatException` כש: JSON לא תקין, אין כרטיסים, או `term`/`definition` ריקים. השתמשו ב-Source Generator (הוסיפו `FlashcardDeck` ל-`AiJsonContext` או צרו Context חדש).
4. `Services/FlashcardService.cs` - מקבל `IAiJsonService`; מתודה `Task<List<Flashcard>> CreateAsync(string topic, int count)`. ה-prompt חייב להכיל את הנושא.
5. `ViewModels/FlashcardsViewModel.cs` - מקבל `FlashcardService`; ‏`Topic`, `ObservableCollection<Flashcard> Cards`, `public async Task CreateAsync()`.
6. `FlashcardsPage` + רישום ב-DI + לשונית.

**בדיקות:** הוסיפו `6` ל-`TaskSteps`, ומחקו את ה-`Skip` בקובץ `Step06/FlashcardsTaskTests.cs` (4 בדיקות).

</div>

## שאלות לחשיבה
- למה בודקים את ה-JSON גם אחרי שנתנו למודל סכמה?
- מה היתרון בכך ש-`IAiJsonService` מחזיר מחרוזת ולא `Quiz`?
- למה `QuizParser` זורק `FormatException` ולא מחזיר `null`?
