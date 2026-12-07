# TripPlanner AI · מדריך טיולים חכם (.NET MAUI + Microsoft.Extensions.AI + Google Gemini)

פרויקט לימוד מלא, שלב אחר שלב, לבניית אפליקציית **מדריך טיולים חכם (`TripPlanner AI`)** ב-.NET 10 MAUI מעל שכבת ההפשטה האחידה **`Microsoft.Extensions.AI` (`IChatClient`)**, עם **Google Gemini (`Google.GenAI`)** כספק ברירת המחדל — ואפשרות החלפה מהירה ל-OpenAI, Claude או Ollama.

## השלבים (Branches מצטברים)

| Branch | נושא | יכולת AI (`Microsoft.Extensions.AI`) |
|---|---|---|
| `main` | פרויקט MAUI נקי + בדיקת עשן (`xunit.v3`) + כל המדריכים | - |
| `step-01-configuration` | מבוא ל-`Microsoft.Extensions.AI`, `Google.GenAI`, `AiSettings`, `ChatOptionsFactory`, ו-DI | `ChatOptions` + DI |
| `step-02-api-key` | ניהול מפתח API ב-`SecureStorage` + `BaseViewModel` + מסך `SettingsPage` | `IApiKeyService` |
| `step-03-ask-and-streaming` | חיבור Gemini (`IChatClientFactory`) + מסך `AskTripPage` (שאלה רגילה + Streaming + עצור) | `GetResponseAsync` + `GetStreamingResponseAsync` |
| `step-04-chat-and-tools` | מסך `TripChatPage`: צ'אט רב-תורי + כלים (`ConvertCurrency`, `GetLocalTime`, `CalculateTripBudget`) | `GetResponseAsync(messages)` + `UseFunctionInvocation()` |
| `step-05-structured-itinerary` | מסך `ItineraryPage`: לוח זמנים יומי לטיול ב-JSON מובנה + פענוח ואימות | `ChatResponseFormat.ForJsonSchema` |
| `step-06-multimodal-media` | מסך `LandmarkScannerPage`: ניתוח תמונה, קול או וידאו (זיהוי אתר/שלט) | `DataContent` + `MediaPicker` / `FilePicker` |
| `step-07-switching-providers` | החלפת ספק AI (Gemini / OpenAI / Claude / Ollama) ב-DI בלי לגעת ב-ViewModels | החלפת `IChatClientFactory` |

## איפה מה
- `Learning/Guides/` — מדריכי השלבים (Markdown בעברית)
- `MauiAiApp/Docs/` — כל המדריכים וספר הלימוד כ-PDF בתוך פרויקט ה-MAUI
- `Learning/MAUI-Learning-Book.pdf` — ספר הלימוד המלא המאומת (כולל צילומי אמולטור חיים דרך `MAUI DevFlow`)
- `MauiAiApp.Tests/` — בדיקות יחידה ב-`xunit.v3` (ללא קריאות רשת חיות)
