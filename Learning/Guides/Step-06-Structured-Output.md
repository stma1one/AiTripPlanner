# מדריך 6 · פלט מובנה (JSON): חידון שנוצר על ידי AI מעל `IChatClient`

**דרך עבודה:** `ChatResponseFormat.ForJsonSchema` (`Microsoft.Extensions.AI`) + פענוח ואימות ב-`System.Text.Json`.

## המטרה והזרימה

**מה המשתמש מקבל בסוף השלב?**
מסך חידון (`QuizPage`): המשתמש מקליד נושא (למשל `"היסטוריה"` או `"C#"`), והאפליקציה מייצרת חידון אמריקאי אינטראקטיבי עם שאלות, 4 אפשרויות, בדיקת תשובה והסבר — מתוך **נתוני JSON מובנים** שה-AI מחזיר.

**איך הזרימה עובדת (צעד אחר צעד)?**
1. המשתמש מזין נושא ב-`QuizPage` ולוחץ **"צור חידון"**.
2. `QuizViewModel` קורא ל-`IAiJsonService.GetJsonAsync(prompt, schema)` ושולח גם **סכמת JSON (`QuizSchema`)** שמגדירה במדויק אילו שדות חייבים לחזור.
3. `ChatClientJsonService` מגדיר ב-`ChatOptions` את `ResponseFormat = ChatResponseFormat.ForJsonSchema(schema, "quiz")` ושולח ל-`IChatClient.GetResponseAsync`.
4. `QuizParser` ממיר את ה-JSON לאובייקטי C# (`Quiz` / `QuizQuestion`) בעזרת `JsonSerializer.Deserialize` ו**מאמת** שהנתונים תקינים (לא סומכים על AI בעיניים עצומות).
5. השאלות נטענות ל-`QuizViewModel` ומוצגות במסך כחידון שניתן לענות עליו.

**מה בונים בפועל בשלב הזה?**
- מודלים וסכמה: `Models/QuizQuestion.cs`, `Models/Quiz.cs`, ו-`Services/QuizSchema.cs`.
- שירות JSON (תואם לכל ספק AI!) ואימות: `Services/IAiJsonService.cs`, `Services/ChatClientJsonService.cs`, ו-`Services/QuizParser.cs`.
- מסך חידון: `ViewModels/QuizViewModel.cs` ו-`Views/QuizPage.xaml`.

---

## 1. המודלים: `QuizQuestion` ו-`Quiz`

### לפני הקוד: מה עושות התכונות `[JsonPropertyName]` ו-`[JsonIgnore]`?
ב-JSON שמות השדות נכתבים ב-`camelCase` (למשל `"correctIndex"`), בעוד שב-C# מאפיינים נכתבים ב-`PascalCase` (`CorrectIndex`).
- **`[JsonPropertyName("...")]`** מחבר בין השם ב-JSON למאפיין ב-C#.
- **`[JsonIgnore]`** אומר למפענח ה-JSON להתעלם מהמאפיין המחושב `CorrectAnswer` (הוא מחושב אצלנו בקוד מתוך `Options[CorrectIndex]`).

### הקוד: `Models/QuizQuestion.cs` ו-`Models/Quiz.cs`

```csharp
using System.Text.Json.Serialization;

namespace MauiAiApp.Models;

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

---

## 2. הסכמה (`QuizSchema` — JSON Schema)

### לפני הקוד: מה זה JSON Schema ואיך קוראים אותו?
**JSON Schema** הוא "חוזה" שמתאר למודל ה-AI את המבנה המדויק של ה-JSON שהוא חייב להחזיר:
- `["type"] = "object"` / `"array"` / `"string"` / `"integer"` — טיפוס השדה.
- `["properties"]` — השדות שבתוך האובייקט (`topic`, `questions`, ובתוך כל שאלה: `question`, `options`, `correctIndex`, `explanation`).
- `["minItems"]` / `["maxItems"]` — מגביל בדיוק כמה שאלות ו-4 אפשרויות בכל שאלה.
- `["minimum"] = 0`, `["maximum"] = 3` — מבטיח אינדקס חוקי לתשובה הנכונה.
- `["required"]` — שדות חובה שאסור להשמיט.

> שימו לב: `ChatResponseFormat.ForJsonSchema(...)` ב-`Microsoft.Extensions.AI` מקבל `JsonElement`, ולכן `QuizSchema.Create(...)` מחזיר `JsonElement`.

### הקוד: `Services/QuizSchema.cs`

```csharp
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MauiAiApp.Services;

public static class QuizSchema
{
    public static JsonElement Create(int questionCount)
    {
        if (questionCount < 1 || questionCount > 10)
            throw new ArgumentOutOfRangeException(nameof(questionCount), "בין 1 ל-10 שאלות.");

        var schemaNode = new JsonObject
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

        return JsonSerializer.SerializeToElement(schemaNode);
    }
}
```

---

## 3. שירות JSON כללי (`IAiJsonService` ו-`ChatClientJsonService`)

### לפני הקוד: איך מכריחים את `IChatClient` להחזיר JSON לפי סכמה?
משתמשים באותו `ChatOptionsFactory.Create(settings)` משלב 1, ומוסיפים שורה אחת בלבד:
```csharp
options.ResponseFormat = ChatResponseFormat.ForJsonSchema(schema, schemaName);
```
מאחורי הקלעים, המתאם של כל ספק (Gemini, OpenAI, Claude) מתרגם את זה להגדרת ה-Structured Output המובנית שלו!

### הקוד: `Services/IAiJsonService.cs` ו-`Services/ChatClientJsonService.cs`

```csharp
using System.Text.Json;

namespace MauiAiApp.Services;

/// <summary>
/// שירות JSON כללי: מבקש מהמודל JSON שמתאים לסכמה (עובד לכל מודל — חידון, כרטיסיות, סיכום וכו').
/// </summary>
public interface IAiJsonService
{
    Task<string> GetJsonAsync(string prompt, JsonElement schema, string schemaName = "response", CancellationToken cancellationToken = default);
}
```

```csharp
using System.Text.Json;
using MauiAiApp.Configuration;
using Microsoft.Extensions.AI;

namespace MauiAiApp.Services;

/// <summary>
/// דרך עבודה 4: פלט מובנה (Structured Output) דרך ChatResponseFormat.ForJsonSchema ב-IChatClient.
/// עובד מול Gemini, OpenAI, Claude ו-Ollama בלי לשנות שורה!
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

## 4. `QuizParser` — פענוח ואימות (ולמה בודקים את זה ב-`xunit.v3`?)

### לפני הקוד: למה מפרידים את הפענוח למחלקה עצמאית?
1. **לא סומכים על AI בעיניים עצומות:** גם עם JSON Schema, תמיד מאמתים שהתשובה אינה ריקה, שיש שאלות, שלכל שאלה יש 4 אפשרויות, וש-`CorrectIndex` בטווח `0..3`.
2. **קל לבדוק ביחידות (`xunit.v3`):** כי `QuizParser.Parse(rawJson)` מקבל מחרוזת רגילה — אפשר לבדוק JSON תקין, JSON שבור ואינדקס שגוי בלי אינטרנט ובלי מפתח API!

### הקוד: `Services/QuizParser.cs`

```csharp
using System.Text.Json;
using MauiAiApp.Models;

namespace MauiAiApp.Services;

public static class QuizParser
{
    public static Quiz Parse(string rawJson)
    {
        if (string.IsNullOrWhiteSpace(rawJson))
            throw new FormatException("התקבלה תשובה ריקה מהמודל.");

        Quiz? quiz = JsonSerializer.Deserialize<Quiz>(rawJson);
        if (quiz is null || quiz.Questions.Count == 0)
            throw new FormatException("החידון שהוחזר אינו מכיל שאלות.");

        foreach (var q in quiz.Questions)
        {
            if (string.IsNullOrWhiteSpace(q.Question) || q.Options.Count != 4 || q.CorrectIndex < 0 || q.CorrectIndex > 3)
                throw new FormatException("אחת השאלות בחידון אינה תקינה.");
        }

        return quiz;
    }
}
```

> **טיפ למתקדמים:** `Microsoft.Extensions.AI` כולל גם קיצור דרך בשם `chatClient.GetResponseAsync<Quiz>(prompt, options)` שמייצר סכמה אוטומטית מהמחלקה `Quiz` ומפענח ישירות ל-`response.Result`. בניית הסכמה וה-`QuizParser` בנפרד מאפשרת שליטה מלאה על `minItems`/`maxItems` ובדיקות יחידה מדויקות.

רישום ב-`AddAiServices`:
```csharp
services.AddSingleton<IAiJsonService, ChatClientJsonService>();
```

## שאלות בקרה לחשיבה
1. למה עדיף לבקש מה-AI פלט JSON לפי סכמה במקום לפרסר טקסט חופשי עם `string.Split`?
2. מדוע חשוב לאמת את ה-JSON ב-`QuizParser` גם כשהעברנו `ChatResponseFormat.ForJsonSchema`?
3. איך אפשר להשתמש באותו `IAiJsonService` כדי לבנות מסך כרטיסיות זיכרון (Flashcards) בלי לשנות את השירות?
