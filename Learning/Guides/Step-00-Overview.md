# מדריך 0 · סקירה: TripPlanner AI — מדריך טיולים חכם ב-.NET MAUI

> פרויקט לימוד מלא, שלב אחר שלב, לבניית אפליקציית **מדריך טיולים חכם (`TripPlanner AI`)** ב-.NET 10 MAUI מעל שכבת ההפשטה האחידה **`Microsoft.Extensions.AI` (`IChatClient`)**, עם **Google Gemini (`Google.GenAI`)** כספק ברירת המחדל — ועם תמיכה מלאה בהחלפה ל-OpenAI, Claude ו-Ollama.

## מה נבנה — אפליקציה אחת, 7 שלבים מצטברים

כל שלב נמצא ב-branch נפרד ומוסיף מסך או יכולת AI חדשה לאותה אפליקציית טיולים:

| שלב | Branch | מסך / רכיב שמתווסף | יכולת AI (`Microsoft.Extensions.AI`) |
| :--- | :--- | :--- | :--- |
| 0 | `main` | פרויקט MAUI נקי (`MainPage`) + בדיקת עשן (`xunit.v3`) | - |
| 1 | `step-01-configuration` | מבוא ל-`Microsoft.Extensions.AI`, `Google.GenAI`, `AiSettings`, `ChatOptionsFactory` ו-DI | `ChatOptions` + DI |
| 2 | `step-02-api-key` | ניהול מפתח API ב-`SecureStorage` + `BaseViewModel` + מסך `SettingsPage` | `IApiKeyService` |
| 3 | `step-03-ask-and-streaming` | חיבור Gemini (`GeminiChatClientFactory`) + מסך `AskTripPage` (שאלה רגילה + Streaming + עצור) | `GetResponseAsync` + `GetStreamingResponseAsync` |
| 4 | `step-04-chat-and-tools` | מסך `TripChatPage`: צ'אט רב-תורי + כלי טיולים (`ConvertToShekels`, `CalculateTripBudget`, `GetCurrentLocalTime`) | `GetResponseAsync(messages)` + `UseFunctionInvocation()` |
| 5 | `step-05-structured-itinerary` | מסך `ItineraryPage`: לוח זמנים יומי לטיול ב-JSON מובנה + פענוח ואימות | `ChatResponseFormat.ForJsonSchema` |
| 6 | `step-06-multimodal-media` | מסך `LandmarkScannerPage`: ניתוח תמונה, שמע או וידאו (זיהוי אתר/שלט) | `DataContent` + `FilePicker` |
| 7 | `step-07-switching-providers` | החלפת ספק AI (Gemini / OpenAI / Claude / Ollama) ב-DI בלי לגעת ב-ViewModels | החלפת `IChatClientFactory` |

## הארכיטקטורה בקצרה

```text
View (XAML)  ── Binding (x:DataType) ──►  ViewModel (Vanilla C# MVVM)  ── DI ──►  AI Service (IChatClient)
                                                                                     ├──► AiSettings / ChatOptionsFactory
                                                                                     └──► IChatClientFactory (Gemini / OpenAI / Claude)
                                                                                               └──► IApiKeyService (SecureStorage)
```

### כללי הזהב של הארכיטקטורה
- **View:** תצוגה ו-Binding בלבד (`x:DataType`, RTL עברית). אין קוד AI במסכים.
- **ViewModel:** מצב המסך (`IsLoading`, `ErrorMessage`, אוספים) ופקודות (`ICommand` עם `CanExecute` ו-`ChangeCanExecute`), יורש מ-`BaseViewModel` עם Setters מפורשים.
- **Service:** כל הפנייה ל-AI דרך `IChatClient` — ה-ViewModel מכיר רק את ה-`Interface`.
- **Tests (`xunit.v3`):** כל רכיב לוגי נבדק מול Fakes בזיכרון ללא קריאות רשת חיות.
