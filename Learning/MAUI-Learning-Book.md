# ספר הלימוד של הפרויקט — TripPlanner AI (.NET MAUI + Microsoft.Extensions.AI + Google.GenAI)

ספר זה מתעד בעברית (עם מזהי קוד באנגלית) את פרויקט **TripPlanner AI — מדריך טיולים חכם** ב-.NET 10 MAUI, הבנוי מעל שכבת ההפשטה האחידה **`Microsoft.Extensions.AI` (`IChatClient`)** עם **Google Gemini (`Google.GenAI`)** כספק ברירת המחדל — ועם תמיכה מלאה בהחלפת ספקים ל-OpenAI, Claude ו-Ollama.

---

## 1. סקירת המסכים באפליקציה (`TripPlanner AI`)

- **`MainPage`** — מסך הפתיחה של האפליקציה (`AppShell` ב-RTL).
- **`AskTripPage`** — שאלה רגילה + תשובה בזרימה בזמן אמת (`Streaming`) עם כפתור עצור (`CancellationTokenSource`).
- **`TripChatPage`** — צ'אט רב-תורי עם היסטוריה + כלי טיולים (`TravelTools`: המרת מטבע, חישוב תקציב ושעה מקומית דרך `UseFunctionInvocation()`).
- **`ItineraryPage`** — מחולל מסלול יומי ב-**JSON מובנה** (`ChatResponseFormat.ForJsonSchema` + `ItineraryParser`).
- **`LandmarkScannerPage`** — ניתוח **תמונה, שמע או וידאו** (Multimodal `DataContent` + `FilePicker`).
- **`SettingsPage`** — שמירה ומחיקה של מפתח ה-API מוצפן במכשיר (`SecureStorage`).

### מסך הפתיחה (`MainPage`) — צילום חי מאמולטור אנדרואיד (`MAUI DevFlow`)

![צילום מסך חי של MainPage מאמולטור אנדרואיד דרך MAUI DevFlow](Images/MainPage-live.png)

---

## 2. מפת מדריכי השלבים (`Learning/Guides/`)

| שלב | Branch | נושא | קובץ מדריך |
| :--- | :--- | :--- | :--- |
| 0 | `main` | סקירה כללית וארכיטקטורה | `Learning/Guides/Step-00-Overview.md` |
| 1 | `step-01-configuration` | מבוא ל-`Microsoft.Extensions.AI`, `Google.GenAI`, `AiSettings` ו-`ChatOptionsFactory` | `Learning/Guides/Step-01-Configuration.md` |
| 2 | `step-02-api-key` | שמירת מפתח API ב-`SecureStorage` + `SettingsPage` | `Learning/Guides/Step-02-Api-Key-SecureStorage.md` |
| 2א | - | אבטחת מפתחות API (מדריך משלים) | `Learning/Guides/Step-02a-Api-Key-Security-Guide.md` |
| 3 | `step-03-ask-and-streaming` | חיבור Gemini (`IChatClientFactory`) + `AskTripPage` (Ask + Streaming) | `Learning/Guides/Step-03-Ask-And-Streaming.md` |
| 4 | `step-04-chat-and-tools` | `TripChatPage` (צ'אט רב-תורי + `TravelTools`) | `Learning/Guides/Step-04-Chat-And-Tools.md` |
| 5 | `step-05-structured-itinerary` | `ItineraryPage` (JSON מובנה למסלול יומי) | `Learning/Guides/Step-05-Structured-Itinerary.md` |
| 6 | `step-06-multimodal-media` | `LandmarkScannerPage` (ניתוח תמונה/קול/וידאו דרך `DataContent`) | `Learning/Guides/Step-06-Multimodal-Media.md` |
| 7 | `step-07-switching-providers` | החלפת ספק AI: Gemini, OpenAI, Claude ו-Ollama | `Learning/Guides/Step-07-Switching-Providers.md` |
