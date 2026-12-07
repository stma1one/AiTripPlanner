# מדריך 7 · החלפת ספק AI: Gemini, OpenAI, Claude ו-Ollama

**Branch:** `step-07-switching-providers` · **ממשיך מ:** `step-06-multimodal-media`
**דרך עבודה:** החלפת מחלקת `IChatClientFactory` אחת ברישום ה-DI — **0 שינויים** במסכים, ב-ViewModels ובשירותי ה-AI!

## המטרה והזרימה

**מה המשתמש והתלמיד מקבלים בסוף המדריך?**
יכולת מלאה להחליף את ספק ה-AI של `TripPlanner AI` מ-**Google Gemini** ל-**OpenAI (ChatGPT)**, **Anthropic Claude** או **Ollama** מקומי — בלי לשנות אף שורה ב-`AskTripViewModel`, `TripChatViewModel`, `ItineraryViewModel`, `LandmarkScannerViewModel`, או באחד השירותים (`ChatClientTextService`, `ChatClientChatService`, `ChatClientJsonService`, `ChatClientMediaService`).

```text
  Ask / Stream / Chat+Tools / JSON / Media  ──►  IChatClientFactory (ממשק אחד)
                                                          │
            ┌──────────────────────┬──────────────────────┴──────────────┬────────────────────┐
            ▼                      ▼                                     ▼                    ▼
  GeminiChatClientFactory  OpenAiChatClientFactory          ClaudeChatClientFactory  OllamaChatClientFactory
      (Google.GenAI)       (OpenAI + M.E.AI.OpenAI)               (Anthropic)            (OllamaSharp)
```

## טבלת השוואה בין הספקים

| ספק | חבילות NuGet (בנוסף ל-`Microsoft.Extensions.AI`) | שם מודל לדוגמה | יצירת `IChatClient` |
| :--- | :--- | :--- | :--- |
| **Google Gemini** (ברירת מחדל) | `Google.GenAI` | `"gemini-flash-latest"` / `"gemini-2.5-flash"` | `new Google.GenAI.Client(apiKey: apiKey).AsIChatClient(model)` |
| **OpenAI (ChatGPT)** | `OpenAI` + `Microsoft.Extensions.AI.OpenAI` | `"gpt-4o-mini"` / `"gpt-4o"` | `new OpenAI.Chat.ChatClient(model, apiKey).AsIChatClient()` |
| **Anthropic Claude** | `Anthropic` (ה-SDK הרשמי) | `"claude-3-5-sonnet-latest"` | `new AnthropicClient(new() { ApiKey = apiKey }).AsIChatClient(model)` |
| **Ollama (מקומי)** | `OllamaSharp` | `"llama3.2"` / `"gemma3"` | `new OllamaApiClient(new Uri("http://localhost:11434"), model)` |

## 1. מעבר ל-OpenAI (ChatGPT)
```bash
dotnet add MauiAiApp/MauiAiApp.csproj package OpenAI
dotnet add MauiAiApp/MauiAiApp.csproj package Microsoft.Extensions.AI.OpenAI
```
מחליפים את `GeminiChatClientFactory` ב-`OpenAiChatClientFactory` שמחזיר:
```csharp
new OpenAI.Chat.ChatClient(settings.Model, apiKey)
    .AsIChatClient()
    .AsBuilder()
    .UseFunctionInvocation()
    .Build();
```
וב-`MauiProgram.cs` מחליפים שורה אחת:
```csharp
builder.Services.AddAiServices(s => { s.Provider = AiProvider.OpenAI; s.Model = "gpt-4o-mini"; });
builder.Services.AddSingleton<IChatClientFactory, OpenAiChatClientFactory>();
```

## 2. מעבר ל-Anthropic Claude
```bash
dotnet add MauiAiApp/MauiAiApp.csproj package Anthropic
```
יוצרים `ClaudeChatClientFactory` שמחזיר:
```csharp
new AnthropicClient(new() { ApiKey = apiKey })
    .AsIChatClient(settings.Model)
    .AsBuilder()
    .UseFunctionInvocation()
    .Build();
```
וב-`MauiProgram.cs`:
```csharp
builder.Services.AddAiServices(s => { s.Provider = AiProvider.Claude; s.Model = "claude-3-5-sonnet-latest"; });
builder.Services.AddSingleton<IChatClientFactory, ClaudeChatClientFactory>();
```

## 3. בונוס: Ollama מקומי (חינם, ללא מפתח API)
```bash
dotnet add MauiAiApp/MauiAiApp.csproj package OllamaSharp
```
```csharp
new OllamaApiClient(new Uri("http://localhost:11434"), settings.Model)
    .AsBuilder()
    .UseFunctionInvocation()
    .Build();
```

## שאלות בקרה
1. איזה עיקרון בתכנות מונחה עצמים (SOLID) איפשר לנו להחליף ספק AI בלי לשנות אף ViewModel?
2. למה `SettingsPage` ו-`IApiKeyService` ממשיכים לעבוד בדיוק אותו הדבר גם כשעוברים ל-OpenAI או ל-Claude?
