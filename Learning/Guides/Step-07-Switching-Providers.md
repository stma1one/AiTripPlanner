# מדריך 7 · החלפת ספק AI בלי לשנות את האפליקציה (Gemini / OpenAI / Claude / Ollama)

**Branch:** `step-07-switching-providers` · **ממשיך מ:** `step-06-multimodal-media`
**העיקרון המרכזי:** בזכות `Microsoft.Extensions.AI` (`IChatClient`) ו-`IChatClientFactory`, החלפת ספק AI שלם דורשת **שינוי בשכבה 3 ובשורת DI אחת בלבד** — **0 שינויים** ב-Views, ב-ViewModels ובשירותים!

## המטרה והזרימה

### חלק א': ההוכחה לארכיטקטורת השכבות שבנינו

לאורך כל השלבים 1–6 הקפדנו על כלל ברזל אחד: **רק `GeminiChatClientFactory` (שכבה 3) מייבאת את `Google.GenAI`**.
כל שאר האפליקציה — `ChatClientTextService`, `ChatClientChatService`, `ChatClientJsonService`, `ChatClientMediaService`, כל ה-ViewModels וכל המסכים — מדברת רק מול **`IChatClient`** ו-**`ChatOptions`**.

התוצאה: אם מחר תרצו להחליף את Gemini ב-**OpenAI**, ב-**Anthropic Claude**, או ב-**Ollama מקומי** (ללא מפתח וללא אינטרנט!) — אתם כותבים מפעל חדש שמממש `IChatClientFactory`, מחליפים **שורה אחת ב-`MauiProgram.cs`** ומעדכנים את `AiSettings.Model`.

![תרשים שלב 7 — החלפת ספק AI בשכבה 3 בלבד](../Images/Step-07-Providers-Swap-Flow-overview.png)

> **קריאה נוספת:**
> - **נספח 7ב' בספר זה (`Step-07b-Ollama-And-Gemma-Guide`):** מדריך מעשי להורדה והתקנה של Ollama, השוואת מודלי **Gemma** של גוגל, חיבור אמולטור/טלפון ל-Ollama, והסבר על הרצת Gemma ישירות על הטלפון (On-Device).
> - [Microsoft Learn — תיעוד Microsoft.Extensions.AI ורשימת ספקים](https://learn.microsoft.com/en-us/dotnet/ai/microsoft-extensions-ai)

---

### חלק ב': מה בונים בפועל בשלב הזה?
- **תשתית (`Configuration/`):** `AiProvider.cs` (`enum` לבחירת הספק: `Gemini`, `OpenAI`, `Claude`, `Ollama`).
- **ניווט סופי (`AppShell.xaml`):** אימות של מבנה ה-Flyout המלא עם 3 קבוצות ("תכנון טיול", "כלים חכמים", "הגדרות") ו-6 מסכים.
- **בדיקות (`MauiAiApp.Tests/`):** `Step07/ProviderSwitchingTests.cs` (`<CompletedStep>7</CompletedStep>` — כל 34 הבדיקות ירוקות!).

---

## 1. הגדרת הספקים (`Configuration/AiProvider.cs`) והשוואת חבילות NuGet

![שכבה 3 — החלפת ספק AI (Gemini, OpenAI, Claude, Ollama)](../Images/Step-07-Providers-Swap-Flow-block4-block4.png)

```csharp
namespace MauiAiApp.Configuration;

/// <summary>
/// Supported AI providers that all plug into the unified IChatClient abstraction.
/// </summary>
public enum AiProvider
{
    Gemini,
    OpenAI,
    Claude,
    Ollama
}
```

### השוואת ספקים וחבילות NuGet

| ספק | חבילת NuGet | דוגמה ל-`AiSettings.Model` | מפתח API |
| :--- | :--- | :--- | :--- |
| **Google Gemini** (ברירת מחדל) | `Google.GenAI` | `gemini-flash-latest` | Google AI Studio (`AQ.` / `AIza`) |
| **OpenAI** | `Microsoft.Extensions.AI.OpenAI` + `OpenAI` | `gpt-4o-mini` | OpenAI API Key (`sk-...`) |
| **Anthropic Claude** | `Anthropic.SDK` | `claude-sonnet-4-5` | Anthropic API Key |
| **Ollama (מקומי)** | `OllamaSharp` | `llama3.2` | **ללא מפתח** (רץ מקומית במחשב) |

---

## 2. איך מממשים `IChatClientFactory` לכל ספק חלופי?

### א. מעבר ל-OpenAI (`OpenAiChatClientFactory`)
```csharp
using MauiAiApp.Configuration;
using Microsoft.Extensions.AI;
using OpenAI;

namespace MauiAiApp.Services;

/// <summary>
/// Alternative IChatClientFactory implementation backed by OpenAI.
/// </summary>
public class OpenAiChatClientFactory : IChatClientFactory
{
    private readonly IApiKeyService apiKeyService;
    private readonly AiSettings settings;

    public OpenAiChatClientFactory(IApiKeyService apiKeyService, AiSettings settings)
    {
        this.apiKeyService = apiKeyService;
        this.settings = settings;
    }

    public async Task<IChatClient> GetChatClientAsync()
    {
        string? apiKey = await apiKeyService.GetKeyAsync();
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new MissingApiKeyException();

        return new OpenAIClient(apiKey)
            .GetChatClient(settings.Model)
            .AsIChatClient()
            .AsBuilder()
            .UseFunctionInvocation()
            .Build();
    }
}
```

### ב. מעבר ל-Anthropic Claude (`ClaudeChatClientFactory`)
```csharp
using Anthropic.SDK;
using MauiAiApp.Configuration;
using Microsoft.Extensions.AI;

namespace MauiAiApp.Services;

/// <summary>
/// Alternative IChatClientFactory implementation backed by Anthropic Claude.
/// </summary>
public class ClaudeChatClientFactory : IChatClientFactory
{
    private readonly IApiKeyService apiKeyService;
    private readonly AiSettings settings;

    public ClaudeChatClientFactory(IApiKeyService apiKeyService, AiSettings settings)
    {
        this.apiKeyService = apiKeyService;
        this.settings = settings;
    }

    public async Task<IChatClient> GetChatClientAsync()
    {
        string? apiKey = await apiKeyService.GetKeyAsync();
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new MissingApiKeyException();

        return new AnthropicClient(new APIAuthentication(apiKey))
            .Messages
            .AsBuilder()
            .UseFunctionInvocation()
            .Build();
    }
}
```

### ג. מעבר ל-Ollama מקומי (`OllamaChatClientFactory` — ללא מפתח וללא ענן!)
```csharp
using MauiAiApp.Configuration;
using Microsoft.Extensions.AI;
using OllamaSharp;

namespace MauiAiApp.Services;

/// <summary>
/// Local, offline IChatClientFactory implementation backed by Ollama.
/// </summary>
public class OllamaChatClientFactory : IChatClientFactory
{
    private readonly AiSettings settings;

    public OllamaChatClientFactory(AiSettings settings)
    {
        this.settings = settings;
    }

    public Task<IChatClient> GetChatClientAsync()
    {
        IChatClient client = new OllamaApiClient(new Uri("http://localhost:11434"), settings.Model)
            .AsBuilder()
            .UseFunctionInvocation()
            .Build();

        return Task.FromResult(client);
    }
}
```

---

## 3. החלפת הספק ב-`MauiProgram.cs` (שורה אחת בלבד!)

<pre dir="ltr" style="direction:ltr;text-align:left;background:#f8fafc;border:1px solid #cbd5e1;border-radius:8px;padding:12px 14px;white-space:pre-wrap;overflow-wrap:anywhere;font-size:12.5px;line-height:1.55;"><code>private static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
{
    AiSettings aiSettings = new AiSettings
    {
        <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">Model = "gpt-4o-mini"</mark> // או "gemini-flash-latest" / "claude-sonnet-4-5" / "llama3.2"
    };
    // ... הושמט לצורך בהירות (Validate, AddSingleton(aiSettings), SecureStorage, IApiKeyService)

    // מחליפים רק את השורה הזו כדי להחליף ספק לכל האפליקציה:
    <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">builder.Services.AddSingleton&lt;IChatClientFactory, OpenAiChatClientFactory&gt;();</mark>

    // ... הושמט לצורך בהירות — כל שאר השירותים, ViewModels והמסכים נשארים ללא שינוי!
    return builder;
}</code></pre>

---

## 4. הפעלת בדיקות ושאלות בקרה
- עדכנו `<CompletedStep>7</CompletedStep>` ב-`MauiAiApp.Tests.csproj` והריצו `dotnet test` — כל **34 הבדיקות** (שלבים 1–7) צריכות לעבור בהצלחה!

**שאלות בקרה:**
1. כמה קבצים של Views ו-ViewModels נאלצנו לשנות כשמחליפים מ-Gemini ל-OpenAI או ל-Ollama?
2. למה `SettingsPage` ו-`IApiKeyService` ממשיכים לעבוד בדיוק אותו הדבר גם כשעוברים ל-OpenAI או ל-Claude?
3. איזה יתרון יש ל-Ollama מקומי בזמן פיתוח או בסביבה ללא אינטרנט?
