# תיעוד בדיקות יחידה (xunit.v3) — TripPlanner AI (`MauiAiApp.Tests`)

מסמך זה מרכז את כל בדיקות היחידה (`xunit.v3`, `Microsoft.Testing.Platform`) בפרויקט `MauiAiApp.Tests`, הפועלות מול Fakes בזיכרון ללא קריאות רשת חיות.

| # | מחלקת הבדיקה (`Test Class`) | הרכיב הנבדק (`Target Component`) | תרחישים מכוסים (`Arrange -> Act -> Assert`) |
| :--- | :--- | :--- | :--- |
| 1 | `SmokeTests` | `MauiAiApp` (`MauiProgram`) | טעינת Assembly האפליקציה ביעד `net10.0`. |
| 2 | `Step01.ConfigurationTests` | `AiSettings`, `ChatOptionsFactory`, `AddAiServices` | ערכי ברירת מחדל, אימות טווח `Temperature`, תרגום ל-`ChatOptions`, עקיפת `SystemInstruction`, רישום Singleton ודחיית הגדרות שגויות. |
| 3 | `Step02.ApiKeyTests` | `ApiKeyService`, `SettingsViewModel` | שמירה/קריאה ו-`Trim`, גיבוי `GEMINI_API_KEY`, דחיית מפתח ריק, `CanExecute` של `SaveCommand` וניקוי הקלט אחרי שמירה. |
| 4 | `Step03.AskTripTests` | `GeminiChatClientFactory`, `AskTripViewModel` | זריקת `MissingApiKeyException` כשאין מפתח, `CanExecute`, שאלה רגילה, צבירת מקטעים ב-Streaming, ותרגום שגיאות לעברית דרך `AiErrors`. |
| 5 | `Step04.TripChatAndToolsTests` | `ChatClientMessageMapper`, `TravelTools`, `TripChatViewModel` | מיפוי תפקידים (`User`/`Assistant`) ומגבלת `MaxHistoryMessages`, המרת מטבע `ConvertToShekels`, חישוב תקציב `CalculateTripBudget`, הוספת הודעות וניקוי שיחה. |
| 6 | `Step05.ItineraryTests` | `ItineraryParser`, `ItineraryViewModel` | פענוח JSON תקין של מסלול יומי, דחיית JSON שבור (`FormatException`), מילוי `Activities` והצגת שגיאה ידידותית. |
| 7 | `Step06.MediaAnalyzerTests` | `MauiMediaPickerService`, `LandmarkScannerViewModel` | זיהוי `MimeType` לתמונה/שמע/וידאו, `CanExecute` ללא קובץ נבחר, בחירת תמונה וניתוח דרך `FakeAiMediaService`. |
| 8 | `Step07.ProviderSwitchingTests` | `AiSettings`, `IChatClientFactory` (DI) | ברירת מחדל `AiProvider.Gemini` והחלפת `IChatClientFactory` ב-DI בלי לשנות את `ChatClientTextService`. |
