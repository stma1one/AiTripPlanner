# תיעוד בדיקות יחידה (xUnit Test Documentation) — הכנה להגנה על הפרויקט

מסמך זה מרכז את בדיקות היחידה (`xunit.v3`) בפרויקט `MauiAiApp.Tests`.
הוא מתעד מה כל בדיקה מאמתת לפי תבנית **Arrange – Act – Assert (AAA)**, אילו רכיבי לוגיקה (`ViewModels`, `Services`, `Converters`, `Models`) מכוסים, ואיך להסביר כל בדיקה לבוחן בבחינה בעל-פה.

> **מדיניות ניהול בדיקות (`.agents/MAUI-Agent-Mode.json`):**
> - `includeTests`: ברירת מחדל `true` — הפרויקט כולל ומאמת בדיקות יחידה ב-`xunit.v3` (`Microsoft.Testing.Platform`).
> - `CompletedStep` / `TaskSteps` בקובץ `MauiAiApp.Tests/MauiAiApp.Tests.csproj`: מאפשרים להפעיל בהדרגה את בדיקות השלבים `Step01`–`Step07` ככל שהקוד של כל שלב נבנה (במצב התחלתי `CompletedStep=0`, רק `SmokeTests` פעיל ושאר 70 הבדיקות מסומנות `Skip`).

---

## 1. טבלת ריכוז בדיקות היחידה בפרויקט (`MauiAiApp.Tests`)

| # | מחלקת הבדיקה (`Test Class`) | שם הבדיקה (`Test Method`) | הרכיב הנבדק (`Target Component`) | מי כתב? (`Agent` / `Student` / `Combined`) | תרחיש הבדיקה (`Arrange -> Act -> Assert`) | מה להסביר לבוחן בבחינה בעל-פה? |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| 1 | `SmokeTests` | `App_assembly_can_be_loaded_by_the_test_project` | `MauiAiApp` (`MauiProgram`) | `Combined` | **Arrange & Act:** שליפת ה-`Assembly` של `typeof(MauiProgram)`. **Assert:** אימות ששם ה-Assembly הוא `"MauiAiApp"`. | כיצד פרויקט `MauiAiApp.Tests` מקושר לפרויקט ה-MAUI באמצעות יעד `net10.0` (ללא אמולטור) ומאמת שתשתית `xunit.v3` טוענת את היישום. |
| 2 | `Step01`–`Step07` (`ConfigurationTests`, `ApiKeyTests`, `AskTests`, `ChatTests`, `StreamingTests`, `QuizTests`, `ChatClientTests` + משימות) | 70 בדיקות מודולריות (מסומנות `Skip` עד לעדכון `CompletedStep` / `TaskSteps`) | `AiSettings`, `IApiKeyService`, `IAiTextService`, `IAiChatService`, `IAiStreamingService`, `IAiJsonService`, `IChatClient` | `Combined` | **Arrange:** שימוש ב-`Fakes/` (`FakeApiKeyService`, `FakeAiTextService`, `FakeAiChatService`, `FakeAiStreamingService`, `FakeAiJsonService`, `FakeChatClient`, `InMemorySecureStorage`) ללא קריאות רשת חיות. **Act:** הפעלת שירותים ו-ViewModels. **Assert:** אימות מצב, שגיאות ופענוח JSON. | מדוע משתמשים ב-Fakes ולא בקריאות רשת חיות ל-Gemini בבדיקות יחידה, ואיך מפעילים שלב אחרי שלב דרך `CompletedStep` ו-`TaskSteps`. |

---

## 2. פירוט עקרון Arrange – Act – Assert (AAA)

1. **Arrange (הכנה):** יצירת המופעים הנדרשים לבדיקה (למשל `FakeApiKeyService` או `ViewModel` עם נתוני דמה מתיקיית `Fakes/`) ללא תלות במסך XAML אמיתי או ברשת.
2. **Act (פעולה):** הפעלת המתודה או ה-`Command` שאותם רוצים לבדוק (למשל `await vm.AskAsync()` או `await service.SaveAsync(key)`).
3. **Assert (אימות):** בדיקה שהתוצאה בפועל תואמת לתוצאה המצופה (`Assert.Equal`, `Assert.True`, בדיקת `CanExecute`, `IsLoading` או הודעת שגיאה).

### הנחיה לבדיקת שירותי AI (`Google.GenAI` — https://googleapis.github.io/dotnet-genai/)
- בבדיקות יחידה (`xunit.v3`) **אין לבצע קריאות רשת חיות** לשרתי Google Gemini.
- כל שירות AI מופרד מאחורי ממשק (`Interface`) ונבדק באמצעות מחלקות הדמה בתיקיית `MauiAiApp.Tests/Fakes/`.
