# מדריך 0 · סקירה: AI באפליקציית ‎.NET MAUI

> פרויקט לדוגמה, שלב אחר שלב, לשילוב מודל שפה (Gemini) באפליקציית MAUI בעזרת Google Gen AI .NET SDK.
> כל שלב נמצא ב-branch נפרד ומגיע עם מדריך, בדיקות, ומשימת יישום.

## מה נבנה

אפליקציה בשם **"יישום AI"** שמדגימה כמה **דרכי עבודה** מול AI, באותה ארכיטקטורה נקייה:

| שלב | Branch | נושא | דרך עבודה |
|---|---|---|---|
| 0 | `main` | פרויקט MAUI נקי + בדיקות + כל המדריכים | - |
| 1 | `step-01-configuration` | חבילת Google.GenAI, מחלקת הגדרות `AiSettings`, רישום ב-DI | - |
| 2 | `step-02-api-key` | שמירת מפתח API מחוץ לקוד (SecureStorage) | - |
| 3 | `step-03-first-request` | שאלה ← תשובה | `GenerateContentAsync` |
| 4 | `step-04-chat` | צ'אט עם היסטוריה | `List<Content>` (multi-turn) |
| 5 | `step-05-streaming` | תשובה בזמן אמת | `GenerateContentStreamAsync` |
| 6 | `step-06-structured-output` | חידון כ-JSON מובנה | `ResponseJsonSchema` |
| 7 | `step-07-ichatclient-tools` | ממשק כללי + כלים (Function Calling) | `IChatClient` של Microsoft.Extensions.AI |

כל branch **מצטבר**: הוא מכיל את כל הקוד של השלבים הקודמים, ואת המסמכים עד אותו שלב.
ה-branch `main` מכיל פרויקט נקי (רק Label עם הכיתוב "יישום AI") ואת **כל** המדריכים - כדי שתוכלו להתחיל מ-main ולבנות לבד, שלב אחר שלב.

## הארכיטקטורה בקצרה

```plantuml
@startuml
skinparam componentStyle rectangle
left to right direction
[View (XAML)] --> [ViewModel] : Binding
[ViewModel] --> [Service Interface] : DI (constructor)
[Service Interface] <|.. [Gemini Service]
[Gemini Service] --> [Google.GenAI Client]
[Gemini Service] --> [AiSettings]
[Google.GenAI Client] --> [IApiKeyService]
@enduml
```

כללי הזהב (מתוך ה-skill `maui-k12-baton-workflow`):

- **View** - רק תצוגה ו-Binding. אין בה קוד AI.
- **ViewModel** - מצב המסך (`IsLoading`, `ErrorMessage`, טקסטים) ופקודות (`ICommand`).
- **Service** - כל הפנייה ל-AI. ה-ViewModel מכיר רק את ה-**interface**.
- **Model** - הנתונים (`ChatMessage`, `QuizQuestion`).
- הכול מחובר ב-**Dependency Injection** דרך הבנאי. אין `new` לשירותים בתוך ViewModel.
- אין עבודה ברשת בבנאי, אין `.Result` / `.Wait()`, ואין `async void` (חוץ מ-event handlers).

## מבנה התיקיות

```text
MauiAiApp.slnx
MauiAiApp/                 <- האפליקציה
  Configuration/           <- AiSettings + רישום ב-DI
  Services/                <- שירותי AI (ממשקים ומימושים)
  Models/                  <- נתונים
  ViewModels/  Views/
MauiAiApp.Tests/           <- פרויקט בדיקות xUnit
  SmokeTests.cs            <- הבדיקה היחידה שרצה ב-main
  Step01/ ... Step07/      <- בדיקות לכל שלב (דוגמה + משימה)
  Fakes/                   <- שירותים מזויפים לבדיקות
Learning/Guides/           <- המדריכים (Markdown)
Docs/                      <- המדריכים כ-PDF
Docs/architecture/         <- ERD ו-Class Diagram (UML)
.agents/                   <- ה-skill maui-k12-baton-workflow (מצב Code)
```

## עבודה עם ה-branches

```bash
git branch -a                          # רשימת השלבים
git checkout step-03-first-request     # לראות את הפתרון של שלב 3
git checkout main                      # לחזור להתחלה
git checkout -b my-work                # ענף משלכם לעבודה עצמאית מ-main
git diff step-02-api-key step-03-first-request   # מה בדיוק השתנה בשלב 3
```

הדרך המומלצת: עובדים על ענף משלכם (`my-work`) מ-main, ובכל שלב קוראים את המדריך, כותבים את הקוד, ומשווים ל-branch של השלב רק כשנתקעים.

## איך עובדות הבדיקות

### למה צריך מנגנון מיוחד?
הבדיקות של שלב 4 משתמשות במחלקות שנוצרות רק בשלב 4. אם הן היו מתקמפלות כבר ב-main - הפרויקט לא היה נבנה.
לכן בקובץ `MauiAiApp.Tests/MauiAiApp.Tests.csproj` יש שני ערכים:

```xml
<CompletedStep>0</CompletedStep>   <!-- השלב האחרון שהדוגמה שלו כתובה -->
<TaskSteps></TaskSteps>            <!-- משימות יישום שסיימתם, למשל 2;3 -->
```

כל קובץ בדיקות עטוף ב-`#if STEP04` (או `#if TASK04`). כל עוד השלב לא מסומן, מתקמפלת גרסת "ממתין" של אותה מחלקה - עם **אותם שמות בדיקות** - שכולן מסומנות `Skip`. כך ב-Test Explorer רואים מההתחלה את כל הבדיקות של הפרויקט.

### בכל שלב עושים שלושה דברים
1. מעדכנים `CompletedStep` למספר השלב.
2. מוחקים את ה-`Skip` מהבדיקות שמסומנות `"שלב N - דוגמה"` (הוראה מדויקת בכל מדריך).
3. אחרי משימת היישום: מוסיפים את מספר השלב ל-`TaskSteps` ומוחקים את ה-`Skip` מהבדיקות שמסומנות `"שלב N - משימת יישום"`.

מחיקת Skip נראית כך:

```csharp
// לפני
[Fact(Skip = "שלב 3 - דוגמה: מחקו את ה-Skip")]
// אחרי
[Fact]
```

### הרצה
```bash
dotnet test MauiAiApp.Tests
```
או ב-Visual Studio: **Test → Test Explorer → Run All**.

> ב-main אמורים לראות: בדיקה אחת עוברת (Smoke) וכל השאר Skipped.

### איך פרויקט בדיקות מפנה לאפליקציית MAUI?
לפי ההמלצה הרשמית של Microsoft, הוספנו לאפליקציה גם את ה-TargetFramework ‏`net10.0` (בלי פלטפורמה), ו-`OutputType=Exe` רק לפלטפורמות. כך פרויקט xUnit רגיל יכול להפנות אליה:

```xml
<TargetFrameworks>net10.0;net10.0-android;net10.0-ios;net10.0-maccatalyst</TargetFrameworks>
<OutputType Condition="'$(TargetFramework)' != 'net10.0'">Exe</OutputType>
```

הבדיקות לא פונות לאינטרנט: הן משתמשות ב-**Fakes** - מימושים מזויפים של אותם interfaces. זה היתרון הגדול של DI: אפשר להחליף את השירות האמיתי בלי לשנות שורה ב-ViewModel.

## דרישות מוקדמות
- ‎.NET 10 SDK + workload של MAUI ‏(`dotnet workload install maui`).
- Visual Studio 2026 / VS Code עם C# Dev Kit ו-.NET MAUI extension.
- מפתח Gemini API מ-Google AI Studio (מדריך נפרד: "ניהול מפתח API").

## ה-skill בפרויקט
הפרויקט כולל את `maui-k12-baton-workflow` בתיקיית `.agents`, מוגדר ל-**מצב Code** (`studentCapabilityMode: false` בקובץ `.agents/MAUI-Agent-Mode.json`). במצב זה סוכן הקוד מממש יחידות שלמות (Model + ViewModel + View, Service + DI) ועדיין שומר על ארכיטקטורה, בדיקות ותיעוד.
כדי לחזור למצב סטודנט: `Scripts/Set-Maui-Agent-Mode.ps1 true` (או `.sh`).

## מקורות
- Google Gen AI .NET SDK: https://googleapis.github.io/dotnet-genai/
- מודלים של Gemini: https://ai.google.dev/gemini-api/docs/models
- בדיקות יחידה ב-MAUI: https://learn.microsoft.com/dotnet/maui/deployment/unit-testing
- Microsoft.Extensions.AI: https://learn.microsoft.com/dotnet/ai/microsoft-extensions-ai
