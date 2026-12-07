# ספר הלימוד של הפרויקט — TripPlanner AI (.NET MAUI + Microsoft.Extensions.AI + Google.GenAI)

ספר זה מתעד בעברית (עם מזהי קוד באנגלית) את פרויקט **TripPlanner AI — מדריך טיולים חכם** ב-.NET 10 MAUI, הבנוי מעל שכבת ההפשטה האחידה **`Microsoft.Extensions.AI` (`IChatClient`)** עם **Google Gemini (`Google.GenAI`)** כספק ברירת המחדל — ועם תמיכה מלאה בהחלפת ספקים ל-OpenAI, Claude ו-Ollama.

---

## 1. סקירת המסכים והארכיטקטורה (`TripPlanner AI`)

- **`AppShell`** — תפריט צד (`Flyout`) עם טאבים פנימיים מקובצים (`תכנון טיול`, `כלים חכמים`, `הגדרות`).
- **`MainPage`** — מסך הפתיחה של האפליקציה (RTL).
- **`AskTripPage`** — שאלה רגילה + תשובה בזרימה בזמן אמת (`Streaming`) עם כפתור עצור (`CancellationTokenSource`).
- **`TripChatPage`** — צ'אט רב-תורי עם היסטוריה + כלי טיולים (`TravelTools`: המרת מטבע, חישוב תקציב ושעה מקומית דרך `UseFunctionInvocation()`).
- **`ItineraryPage`** — מחולל מסלול יומי ב-**JSON מובנה** (`ChatResponseFormat.ForJsonSchema` + `ItineraryParser`).
- **`LandmarkScannerPage`** — ניתוח **תמונה, שמע או וידאו** (Multimodal `DataContent` + `FilePicker`).
- **`SettingsPage`** — שמירה ומחיקה של מפתח ה-API מוצפן במכשיר (`SecureStorage`).

### תרשים ארכיטקטורת השכבות
![ארכיטקטורת השכבות של TripPlanner AI](Images/TripPlanner-Architecture-overview.png)

### תרשים זרימת מסכים (`Screen Flow`)
![תרשים זרימת מסכים](Images/Screen-Flow.png)

### תרשים מחלקות (`Architecture UML`)
![תרשים מחלקות UML](Images/Architecture-UML.png)

### מסך הפתיחה (`MainPage`) — צילום חי מאמולטור אנדרואיד (`MAUI DevFlow`)
![צילום מסך חי של MainPage מאמולטור אנדרואיד דרך MAUI DevFlow](Images/MainPage-live.png)

---

## 2. מפת מדריכי השלבים (קישורים ישירים ל-PDF בתיקיית `Docs`)

| שלב | Branch | נושא | מדריך PDF (`Docs`) |
| :--- | :--- | :--- | :--- |
| 0 | `main` | סקירה כללית וארכיטקטורה | [פתיחת מדריך 0](Step-00-Overview.pdf) |
| 1 | `step-01-configuration` | מבוא ל-`Microsoft.Extensions.AI`, `Google.GenAI`, `AiSettings` ו-`ChatOptionsFactory` | [פתיחת מדריך 1](Step-01-Configuration.pdf) |
| 2א | - | אבטחת מפתחות API (קריאה מקדימה לשלב 2) | [פתיחת מדריך 2א](Step-02a-Api-Key-Security-Guide.pdf) |
| 2ב | `step-02-api-key` | שמירת מפתח API ב-`SecureStorage` + `SettingsPage` | [פתיחת מדריך 2ב](Step-02b-Api-Key-SecureStorage.pdf) |
| 3 | `step-03-ask-and-streaming` | חיבור Gemini (`IChatClientFactory`) + `AskTripPage` (Ask + Streaming) | [פתיחת מדריך 3](Step-03-Ask-And-Streaming.pdf) |
| 4 | `step-04-chat-and-tools` | `TripChatPage` (צ'אט רב-תורי + `TravelTools`) | [פתיחת מדריך 4](Step-04-Chat-And-Tools.pdf) |
| 5 | `step-05-structured-itinerary` | `ItineraryPage` (JSON מובנה למסלול יומי) | [פתיחת מדריך 5](Step-05-Structured-Itinerary.pdf) |
| 6 | `step-06-multimodal-media` | `LandmarkScannerPage` (ניתוח תמונה/קול/וידאו דרך `DataContent`) | [פתיחת מדריך 6](Step-06-Multimodal-Media.pdf) |
| 7 | `step-07-switching-providers` | החלפת ספק AI: Gemini, OpenAI, Claude ו-Ollama | [פתיחת מדריך 7](Step-07-Switching-Providers.pdf) |
| כללי | - | הקמת פרויקט בדיקות (`xUnit v3`) לפרויקט `.NET MAUI` (VS 2026 + Rider) | [מדריך הקמת בדיקות](Guide-MAUI-xUnit3-Setup.pdf) |
