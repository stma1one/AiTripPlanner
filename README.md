# TripPlanner AI · מדריך טיולים חכם (.NET MAUI + Microsoft.Extensions.AI + Google Gemini)

פרויקט לימוד מלא, שלב אחר שלב, לבניית אפליקציית **מדריך טיולים חכם (`TripPlanner AI`)** ב-**.NET 10 MAUI** מעל שכבת ההפשטה האחידה **[`Microsoft.Extensions.AI`](https://learn.microsoft.com/en-us/dotnet/ai/microsoft-extensions-ai) (`IChatClient`)**, עם **[Google Gemini (`Google.GenAI`)](https://googleapis.github.io/dotnet-genai/)** כספק ברירת המחדל — ועם תמיכה מלאה בהחלפה ל-**OpenAI**, **Anthropic Claude** או **Ollama** מקומי.

---

## מה כולל הפרויקט?

- **ניווט Shell משולב (`AppShell.xaml`):** תפריט צד (`Flyout`) בעברית (RTL) בשילוב טאבים פנימיים מקובצים (`תכנון טיול`, `כלים חכמים`, `הגדרות`).
- **ניהול מפתח API מאובטח (`SettingsPage`):** שמירת המפתח מוצפן במכשיר ב-`SecureStorage` (ללא מפתחות בקוד או ב-git), עם גיבוי אופציונלי למשתנה סביבה `GEMINI_API_KEY` בפיתוח במחשב.
- **שאלה וזרימה בזמן אמת (`AskTripPage`):** שאלה רגילה (`GetResponseAsync`) + Streaming חי מילה-אחר-מילה (`GetStreamingResponseAsync`) כולל כפתור עצור (`CancellationTokenSource`).
- **צ'אט רב-תורי + כלים (`TripChatPage` + `TravelTools`):** שיחה עם היסטוריה + Function Calling (`UseFunctionInvocation()`) להמרת מטבע לשקלים, חישוב תקציב טיול והשעה המקומית.
- **פלט JSON מובנה (`ItineraryPage`):** יצירת מסלול יומי מובנה של פעילויות (`ChatResponseFormat.ForJsonSchema` + `ItineraryParser`).
- **ניתוח תמונה, שמע ווידאו (`LandmarkScannerPage`):** ניתוח מולטימודאלי באמצעות `DataContent` ו-`FilePicker` לזיהוי אתרי תיירות, שלטים, הקלטות וסרטונים.
- **החלפת ספקי AI ב-DI:** מעבר מ-Gemini ל-OpenAI, Claude או Ollama בהחלפת `IChatClientFactory` אחד בלבד — בלי לשנות אף `ViewModel`.
- **בדיקות יחידה (`xunit.v3`):** 34 בדיקות אוטומטיות ב-`MauiAiApp.Tests` מול Fakes בזיכרון (ללא קריאות רשת חיות).

---

## מפת הענפים (Branches מצטברים)

כל ענף בנוי מעל הענף הקודם, מתקמפל ועובר את כל בדיקות היחידה:

| Branch | נושא | יכולת AI (`Microsoft.Extensions.AI`) |
| :--- | :--- | :--- |
| `main` | פרויקט MAUI נקי + בדיקת עשן (`xunit.v3`) + מדריכים | - |
| `step-01-configuration` | מבוא ל-`Microsoft.Extensions.AI`, `Google.GenAI`, `AiSettings`, `ChatOptionsFactory`, ו-DI (`RegisterServices`/`RegisterViewModels`/`RegisterViews`) | `ChatOptions` + DI |
| `step-02-api-key` | ניהול מפתח API ב-`SecureStorage` + `BaseViewModel` + מסך `SettingsPage` | `IApiKeyService` |
| `step-03-ask-and-streaming` | חיבור Gemini (`GeminiChatClientFactory`) + מסך `AskTripPage` (שאלה רגילה + Streaming + עצור) | `GetResponseAsync` + `GetStreamingResponseAsync` |
| `step-04-chat-and-tools` | מסך `TripChatPage`: צ'אט רב-תורי + כלי טיולים (`ConvertToShekels`, `CalculateTripBudget`, `GetCurrentLocalTime`) | `GetResponseAsync(messages)` + `UseFunctionInvocation()` |
| `step-05-structured-itinerary` | מסך `ItineraryPage`: לוח זמנים יומי לטיול ב-JSON מובנה + פענוח ואימות | `ChatResponseFormat.ForJsonSchema` |
| `step-06-multimodal-media` | מסך `LandmarkScannerPage`: ניתוח תמונה, שמע או וידאו | `DataContent` + `FilePicker` |
| `step-07-switching-providers` | החלפת ספק AI (Gemini / OpenAI / Claude / Ollama) + תפריט צד + ספר הלימוד וה-PDFים המלאים | החלפת `IChatClientFactory` |

---

## התחלה מהירה

### 1. שכפול ומעבר לענף הרצוי
```bash
git clone https://github.com/stma1one/AiTripPlanner.git
cd AiTripPlanner

# לגרסה המלאה עם כל המסכים והמדריכים:
git checkout step-07-switching-providers

# או להתחלה נקייה לבנייה עצמית שלב-אחר-שלב:
git checkout main
```

### 2. בנייה והרצת בדיקות יחידה (`xunit.v3`)
```bash
dotnet build MauiAiApp/MauiAiApp.csproj -f net10.0
dotnet test MauiAiApp.Tests/MauiAiApp.Tests.csproj
```

### 3. הגדרת מפתח API (מחוץ לקוד!)
1. הפיקו מפתח חינמי ב-[Google AI Studio](https://aistudio.google.com/api-keys).
2. הריצו את האפליקציה, פתחו את תפריט הצד ← **הגדרות** ← הדביקו את המפתח ולחצו **שמור מפתח** (נשמר מוצפן ב-`SecureStorage`).
3. *(אופציונלי לפיתוח ב-Windows בלבד)*: ניתן גם להגדיר משתנה סביבה ב-PowerShell:
   ```powershell
   setx GEMINI_API_KEY "המפתח-שלכם"
   ```

---

## מדריכים ותיעוד (בעברית)

- **ספר הלימוד המלא (PDF):** `MauiAiApp/Docs/MAUI-Learning-Book.pdf`
- **מדריכי שלבים ב-PDF:** `MauiAiApp/Docs/Step-00-Overview.pdf` עד `Step-07-Switching-Providers.pdf` (כולל `Step-02a-Api-Key-Security-Guide.pdf`)
- **מקור המדריכים (Markdown):** `Learning/Guides/`
- **תיעוד בדיקות יחידה:** `Learning/Test-Documentation.md`
- **תרשימי ארכיטקטורה (UML ו-Screen Flow):** `Learning/Diagrams/` ו-`Learning/Images/`
