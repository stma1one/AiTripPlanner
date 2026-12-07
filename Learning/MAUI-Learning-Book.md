# ספר הלימוד של הפרויקט — MauiAiApp (.NET MAUI + Microsoft.Extensions.AI + Google.GenAI)

ספר זה מתעד בעברית (עם מזהי קוד באנגלית) את מבנה הפרויקט `MauiAiApp`, את עקרונות הארכיטקטורה (Vanilla C# MVVM, הזרקת תלויות ובדיקות `xunit.v3`), ואת מפת מדריכי השלבים לבניית אפליקציית AI מעל שכבת ההפשטה האחידה **`Microsoft.Extensions.AI` (`IChatClient`)** עם **Google Gemini (`Google.GenAI`)** — ועם תמיכה מלאה בהחלפת ספקים ל-OpenAI, Claude ו-Ollama.

---

## 1. סקירת מצב הפרויקט הנוכחי

פרויקט ההתחלה (`main`) כולל:
- **`MauiAiApp/MauiProgram.cs`**: אתחול `MauiAppBuilder`, הגדרת גופנים, לוגים ב-`DEBUG`, וחיבור `Microsoft.Maui.DevFlow.Agent` ב-`DEBUG` בלבד.
- **`MauiAiApp/AppShell.xaml`**: ניווט Shell ראשי עם `FlowDirection="RightToLeft"` וכותרת `"יישום AI"`, המפנה למסך `MainPage`.
- **`MauiAiApp/MainPage.xaml`**: מסך הפתיחה `"בית"` המציג כותרת מרכזית `"יישום AI"` באמצעות סגנון `{StaticResource Headline}` מ-`Resources/Styles/Styles.xaml`.
- **`MauiAiApp.Tests/MauiAiApp.Tests.csproj`**: פרויקט בדיקות יחידה ב-`xunit.v3` (`Microsoft.Testing.Platform`) המקושר ליעד `net10.0` של האפליקציה, כולל `SmokeTests` ו-70 בדיקות מדורגות לשלבים `Step01`–`Step07`.

### תצוגת מסך הפתיחה (`MainPage`) — צילום חי מאמולטור אנדרואיד (`MAUI DevFlow`)

> **ראיית זמן-ריצה (Route A — MAUI DevFlow):** המסך הורץ על אמולטור אנדרואיד (`emulator-5554`, `net10.0-android`), אומת בעץ התצוגה החי (`//MainPage`, `AppShell` ב-RTL, כותרת `"בית"` ותווית `"יישום AI"`), וצולם ישירות באמצעות `maui devflow ui screenshot`.

![צילום מסך חי של MainPage מאמולטור אנדרואיד דרך MAUI DevFlow](Images/MainPage-live.png)

---

## 2. מפת מדריכי השלבים (`Learning/Guides/`)

כל מדריך מציג מטרה, קבצים מושפעים, הסבר עקרוני, בדיקות יחידה ושאלות בקרה:

| שלב | נושא | קובץ מדריך |
| :--- | :--- | :--- |
| 0 | סקירה כללית וארכיטקטורה | `Learning/Guides/Step-00-Overview.md` |
| 1 | מבוא ל-`Microsoft.Extensions.AI`, `Google.GenAI`, `AiSettings` ו-`ChatOptionsFactory` | `Learning/Guides/Step-01-Configuration.md` |
| 2 | שמירת מפתח API ב-`SecureStorage` ומסך הגדרות | `Learning/Guides/Step-02-Api-Key-SecureStorage.md` |
| 2א | אבטחת מפתחות API (מדריך משלים) | `Learning/Guides/Step-02a-Api-Key-Security-Guide.md` |
| 3 | בקשה ראשונה וחיבור Gemini ל-`IChatClient` (`IAiTextService`) | `Learning/Guides/Step-03-First-Request.md` |
| 4 | שיחה רציפה מעל `IChatClient` (`IAiChatService`) | `Learning/Guides/Step-04-Chat.md` |
| 5 | תשובות בזרימה מעל `IChatClient` (`IAiStreamingService`) | `Learning/Guides/Step-05-Streaming.md` |
| 6 | פלט מובנה JSON מעל `IChatClient` (`IAiJsonService`) | `Learning/Guides/Step-06-Structured-Output.md` |
| 7 | כלים (`Tools` / Function Calling) עם `UseFunctionInvocation()` | `Learning/Guides/Step-07-IChatClient-Tools.md` |
| 8 | החלפת ספק AI: Gemini, OpenAI, Claude ו-Ollama | `Learning/Guides/Step-08-Switching-Providers.md` |

---

## 3. אימות ובקרת איכות

להרצת הבדיקות והסקריפטים של הפרויקט:
- `dotnet build` — בנייה לכל הפלטפורמות (`net10.0`, Android, iOS, MacCatalyst, Windows) ולפרויקט הבדיקות.
- `.\Scripts\Validate-Tests.ps1` — הרצת בדיקות `xunit.v3` ואימות כיסוי.
- `.\Scripts\Validate-Maui-Version.ps1` — אימות גרסאות NuGet עדכניות ו-`xunit.v3`.
- `.\Scripts\Validate-Maui-ObsoleteApis.ps1` — וידוא היעדר APIs מיושנים ושמירת `DevFlow` תחת `DEBUG` בלבד.
- `.\Scripts\Validate-Learning-Book.ps1` — אימות תקינות התמונות, ה-HTML וה-PDF של ספר הלימוד.

### שאלות בקרה
1. מדוע `Microsoft.Maui.DevFlow.Agent` מוגדר תחת `Condition="'$(Configuration)' == 'Debug'"` ולא נכלל בבניית `Release`?
2. מדוע פרויקט `MauiAiApp.csproj` כולל את היעד `net10.0` בנוסף ל-`net10.0-android` ו-`net10.0-windows10.0.19041.0`?
