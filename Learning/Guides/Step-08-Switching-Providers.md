# מדריך 8 · החלפת ספק AI: Gemini, OpenAI, Claude ו-Ollama

**דרך עבודה:** החלפת מחלקת `IChatClientFactory` אחת ברישום ה-DI — **0 שינויים** במסכים, ב-ViewModels ובשירותי ה-AI!

## המטרה והזרימה

**מה המשתמש והתלמיד מקבלים בסוף המדריך?**
יכולת מלאה להחליף את ספק ה-AI של האפליקציה (למשל מ-**Google Gemini** ל-**OpenAI (ChatGPT)**, **Anthropic Claude** או **Ollama** מקומי) תוך דקות — בלי לשנות אף שורה ב-`AskViewModel`, `ChatViewModel`, `StreamViewModel`, `QuizViewModel`, או בשירותים (`ChatClientTextService` וכו').

**איך זה אפשרי?**
בזכות שני עקרונות שבנינו מההתחלה:
1. כל השירותים שלנו מדברים רק מול הממשק האחיד **`IChatClient`** של `Microsoft.Extensions.AI`.
2. **רק מחלקה אחת** בכל הפרויקט (`IChatClientFactory`) מכירה את ה-SDK של הספק!

```text
  Ask / Chat / Stream / JSON / Tools  ──►  IChatClientFactory (ממשק אחד)
                                                   │
            ┌──────────────────────┬───────────────┴──────────────┬────────────────────┐
            ▼                      ▼                              ▼                    ▼
  GeminiChatClientFactory  OpenAiChatClientFactory     ClaudeChatClientFactory  OllamaChatClientFactory
      (Google.GenAI)       (OpenAI + M.E.AI.OpenAI)          (Anthropic)            (OllamaSharp)
```

---

## טבלת השוואה מהירה בין הספקים

| ספק | חבילות NuGet נדרשות (בנוסף ל-`Microsoft.Extensions.AI`) | שם מודל לדוגמה | יצירת `IChatClient` |
| :--- | :--- | :--- | :--- |
| **Google Gemini** (ברירת מחדל) | `Google.GenAI` | `"gemini-flash-latest"` / `"gemini-2.5-flash"` | `new Google.GenAI.Client(apiKey: apiKey).AsIChatClient(model)` |
| **OpenAI (ChatGPT)** | `OpenAI` + `Microsoft.Extensions.AI.OpenAI` | `"gpt-4o-mini"` / `"gpt-4o"` | `new OpenAI.Chat.ChatClient(model, apiKey).AsIChatClient()` |
| **Anthropic Claude** | `Anthropic` (ה-SDK הרשמי) | `"claude-sonnet-4-5"` / `"claude-3-5-sonnet-latest"` | `new AnthropicClient(new() { ApiKey = apiKey }).AsIChatClient(model)` |
| **Ollama (מקומי במחשב)** | `OllamaSharp` | `"llama3.2"` / `"gemma3"` | `new OllamaApiClient(new Uri("http://localhost:11434"), model)` |

---

## 1. מעבר ל-OpenAI (ChatGPT)

### שלב א': התקנת החבילות
```bash
cd MauiAiApp
dotnet add package OpenAI
dotnet add package Microsoft.Extensions.AI.OpenAI
```

### שלב ב': כתיבת `Services/OpenAiChatClientFactory.cs`
```csharp
using MauiAiApp.Configuration;
using Microsoft.Extensions.AI;
using OpenAI.Chat;

namespace MauiAiApp.Services;

public class OpenAiChatClientFactory : IChatClientFactory
{
    private readonly IApiKeyService apiKeyService;
    private readonly AiSettings settings;
    private IChatClient? chatClient;
    private string? cachedKey;

    public OpenAiChatClientFactory(IApiKeyService apiKeyService, AiSettings settings)
    {
        this.apiKeyService = apiKeyService;
        this.settings = settings;
    }

    public async Task<IChatClient> GetChatClientAsync()
    {
        string? apiKey = await apiKeyService.GetAsync();
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new MissingApiKeyException();

        if (chatClient is null || cachedKey != apiKey)
        {
            chatClient?.Dispose();
            chatClient = new ChatClient(settings.Model, apiKey)
                .AsIChatClient()
                .AsBuilder()
                .UseFunctionInvocation()
                .Build();
            cachedKey = apiKey;
        }

        return chatClient;
    }
}
```

### שלב ג': שינוי של 2 שורות בקונפיגורציה (DI)
1. ב-`MauiProgram.cs` מעדכנים את שם המודל: `settings.Model = "gpt-4o-mini";`
2. ב-`AddAiServices()` מחליפים שורה אחת:
   ```csharp
   services.AddSingleton<IChatClientFactory, OpenAiChatClientFactory>();
   ```
3. במסך ההגדרות (`SettingsPage`) מדביקים מפתח OpenAI (`sk-...`) — וזהו! כל שאר האפליקציה עובדת מיד מול OpenAI.

---

## 2. מעבר ל-Anthropic Claude

### שלב א': התקנת ה-SDK הרשמי של Anthropic
```bash
cd MauiAiApp
dotnet add package Anthropic
```
> שימו לב: מתקינים את החבילה הרשמית `Anthropic` (שכוללת תמיכה מובנית ב-`.AsIChatClient(...)`).

### שלב ב': כתיבת `Services/ClaudeChatClientFactory.cs`
```csharp
using Anthropic;
using MauiAiApp.Configuration;
using Microsoft.Extensions.AI;

namespace MauiAiApp.Services;

public class ClaudeChatClientFactory : IChatClientFactory
{
    private readonly IApiKeyService apiKeyService;
    private readonly AiSettings settings;
    private IChatClient? chatClient;
    private string? cachedKey;

    public ClaudeChatClientFactory(IApiKeyService apiKeyService, AiSettings settings)
    {
        this.apiKeyService = apiKeyService;
        this.settings = settings;
    }

    public async Task<IChatClient> GetChatClientAsync()
    {
        string? apiKey = await apiKeyService.GetAsync();
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new MissingApiKeyException();

        if (chatClient is null || cachedKey != apiKey)
        {
            chatClient?.Dispose();
            var anthropic = new AnthropicClient(new() { ApiKey = apiKey });
            chatClient = anthropic
                .AsIChatClient(settings.Model)
                .AsBuilder()
                .UseFunctionInvocation()
                .Build();
            cachedKey = apiKey;
        }

        return chatClient;
    }
}
```

### שלב ג': שינוי ב-DI ובמודל
1. ב-`MauiProgram.cs`: `settings.Model = "claude-3-5-sonnet-latest";` (או גרסה עדכנית מתיעוד Anthropic).
2. ב-`AddAiServices()`:
   ```csharp
   services.AddSingleton<IChatClientFactory, ClaudeChatClientFactory>();
   ```
3. מדביקים מפתח Anthropic במסך ההגדרות — והאפליקציה עובדת מול Claude!

---

## 3. בונוס: הרצה מקומית בחינם עם Ollama (ללא מפתח API)

אם רוצים לפתח בלי מפתח API ובלי מגבלות רשת (במחשב Windows/Mac):
```bash
dotnet add package OllamaSharp
```
`OllamaApiClient` מממש את `IChatClient` ישירות, כך ש-`OllamaChatClientFactory` פשוט מחזיר:
```csharp
new OllamaApiClient(new Uri("http://localhost:11434"), settings.Model)
    .AsBuilder()
    .UseFunctionInvocation()
    .Build();
```

## שאלות בקרה לחשיבה
1. למה בעת המעבר מ-Gemini ל-OpenAI או ל-Claude לא היינו צריכים לשנות אף שורה ב-`AskViewModel`, `ChatViewModel` או `ChatClientChatService`?
2. איזה עיקרון בתכנות מונחה עצמים (OOP / SOLID) מודגם כאן כשמחליפים את `GeminiChatClientFactory` ב-`OpenAiChatClientFactory`?
3. איזו שורה אחת ב-`SettingsPage` או ב-`IApiKeyService` כן צריכה להישאר זהה לכל הספקים, ולמה?
