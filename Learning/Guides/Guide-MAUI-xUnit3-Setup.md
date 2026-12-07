# מדריך טכני · הקמת פרויקט בדיקות יחידה (`xUnit v3`) לפרויקט `.NET MAUI`

מדריך זה הוא **מדריך טכני כללי** (אינו תלוי באפליקציה ספציפית) שמסביר צעד אחר צעד איך להקים פרויקט בדיקות יחידה (`MyMauiApp.Tests`) לצד פרויקט `.NET MAUI` (`MyMauiApp`), אילו חבילות NuGet נדרשות עבור **`xUnit v3`**, איך מקשרים בין הפרויקטים, איך כותבים **`SmokeTest`** ראשון ואיך יוצרים קובץ בדיקות חדש עד לשלב ה-`[Fact]`.

ההנחיות כוללות גם **Visual Studio 2026** וגם **JetBrains Rider**.

---

## שלב 1 · הכנת פרויקט ה-MAUI לבדיקות (חובה!)

פרויקט `.NET MAUI` מקומפל כברירת מחדל לפלטפורמות מובייל/דסקטופ (`net10.0-android`, `net10.0-ios`, `net10.0-windows...`), אבל פרויקט בדיקות יחידה רץ על **`.NET` רגיל (`net10.0`)** במחשב הפיתוח.

כדי שפרויקט הבדיקות יוכל להתקמפל מול פרויקט ה-MAUI שלכם, פותחים את קובץ הפרויקט **`MyMauiApp.csproj`** ומוודאים שני דברים:

1. **מוסיפים `net10.0` לרשימת ה-`<TargetFrameworks>`** (בנוסף לאנדרואיד/Windows/iOS).
2. **מגדירים ש-`OutputType` יהיה `Exe` רק כשהיעד אינו `net10.0`** (כך ב-`net10.0` הפרויקט מתקמפל כספרייה שניתן לבדוק).

<pre dir="ltr" style="direction:ltr;text-align:left;background:#f8fafc;border:1px solid #cbd5e1;border-radius:8px;padding:12px 14px;white-space:pre-wrap;overflow-wrap:anywhere;font-size:12.5px;line-height:1.55;"><code>&lt;PropertyGroup&gt;
    &lt;!-- מוסיפים net10.0 כדי לאפשר לפרויקט הבדיקות להסתמך על הפרויקט --&gt;
    &lt;TargetFrameworks&gt;<mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">net10.0;</mark>net10.0-android;net10.0-ios;net10.0-maccatalyst&lt;/TargetFrameworks&gt;
    &lt;TargetFrameworks Condition="$([MSBuild]::IsOSPlatform('windows'))"&gt;$(TargetFrameworks);net10.0-windows10.0.19041.0&lt;/TargetFrameworks&gt;

    &lt;!-- ב-net10.0 מתקמפל כספריית מחלקות (Library), ובשאר הפלטפורמות כאפליקציה (Exe) --&gt;
    &lt;OutputType <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">Condition="'$(TargetFramework)' != 'net10.0'"</mark>&gt;Exe&lt;/OutputType&gt;
&lt;/PropertyGroup&gt;</code></pre>

> **שימו לב:** אם מדובר בפרויקט `.NET 9`, החליפו `net10.0` ב-`net9.0` בהתאמה.

---

## שלב 2 · הוספת פרויקט בדיקות חדש ל-Solution

מומלץ לקרוא לפרויקט הבדיקות בשם פרויקט האפליקציה עם הסיומת **`.Tests`** (לדוגמה: `MyMauiApp.Tests`).

### ב-Visual Studio 2026
1. בחלונית **Solution Explorer**, לחצו לחיצה ימנית על שורת ה-**Solution** (השורה העליונה ביותר) ← **Add** ← **New Project...**
2. בשורת החיפוש הקלידו **`xunit`** (או **`test`**).
3. בחרו בתבנית **xUnit Test Project** (שפת **C#**) ולחצו **Next**.
4. תנו שם לפרויקט: `MyMauiApp.Tests`, בחרו ב-Framework התואם (`net10.0`), ולחצו **Create**.

![יצירת פרויקט בדיקות xUnit ב-Visual Studio](../Images/Guide-Tests-VS-AddProject.png)
*קרדיט תמונה: [Microsoft Learn — Get started with unit testing in Visual Studio](https://learn.microsoft.com/en-us/visualstudio/test/getting-started-with-unit-testing).*

### ב-JetBrains Rider
1. בחלונית **Explorer (Solution)**, לחצו לחיצה ימנית על ה-**Solution** ← **Add** ← **New Project...**
2. בעמודה השמאלית בחרו **Unit Test Project** (תחת `.NET` / `.NET Core`).
3. הגדירו:
   - **Project name:** `MyMauiApp.Tests`
   - **Type:** `xUnit`
   - **Language:** `C#`
   - **Framework:** `net10.0`
4. לחצו **Create**.

![יצירת פרויקט בדיקות יחידה ב-JetBrains Rider](../Images/Guide-Tests-Rider-NewProject.png)
*קרדיט תמונה: [JetBrains Rider Documentation — Get started with unit testing](https://www.jetbrains.com/help/rider/Getting_Started_with_Unit_Testing.html) (בבחירת Type יש לבחור `xUnit` וב-Framework את `net10.0`).*

### חלופה מהירה בשורת הפקודה (CLI)
```powershell
dotnet new xunit -n MyMauiApp.Tests -f net10.0
dotnet sln add MyMauiApp.Tests/MyMauiApp.Tests.csproj
```

---

## שלב 3 · חבילות NuGet נדרשות עבור `xUnit v3`

תבנית ברירת המחדל של `xUnit Test Project` עדיין מתקינה לעיתים את חבילת **`xunit` (גרסה 2 הישנה)**. כדי לעבוד עם **`xUnit v3`** העדכני, חשוב להסיר את `xunit` (v2) ולהתקין את החבילות הבאות:

| חבילת NuGet | תפקיד | הערה חשובה |
| :--- | :--- | :--- |
| **`xunit.v3`** | ספריית הבדיקות המרכזית (`[Fact]`, `[Theory]`, `Assert`) | **מחליפה** את חבילת `xunit` v2 הישנה! אל תתקינו את שתיהן יחד. |
| **`Microsoft.NET.Test.Sdk`** | מנוע תשתית הבדיקות של `.NET` (`dotnet test`) | חובה בכל פרויקט בדיקות. |
| **`xunit.runner.visualstudio`** | מתאם שמחבר את `xUnit v3` ל-Test Explorer ב-VS 2026 ולחלון הבדיקות ב-Rider | חובה גרסה `3.x` / `4.x` שתומכת ב-`xunit.v3`. |
| **`coverlet.collector`** *(אופציונלי)* | איסוף נתוני כיסוי קוד (Code Coverage) | לא חובה להרצה בסיסית. |

### איך מעדכנים ל-`xunit.v3`?

- **ב-Visual Studio 2026:** לחיצה ימנית על `MyMauiApp.Tests` ← **Manage NuGet Packages...**:
  1. בלשונית **Installed**, הסירו את **`xunit`** (אם קיימת גרסת `2.x`).
  2. בלשונית **Browse**, חפשו והתקינו את הגרסה היציבה העדכנית של **`xunit.v3`**, **`Microsoft.NET.Test.Sdk`** ו-**`xunit.runner.visualstudio`**.
- **ב-JetBrains Rider:** פתחו את חלון **NuGet** (למטה או דרך לחיצה ימנית על הפרויקט ← **Manage NuGet Packages**), הסירו את `xunit` (`2.x`) והתקינו את **`xunit.v3`**, **`Microsoft.NET.Test.Sdk`** ו-**`xunit.runner.visualstudio`**.
- **בשורת הפקודה (מתקין אוטומטית את הגרסאות היציבות העדכניות ביותר):**
  ```powershell
  dotnet remove MyMauiApp.Tests/MyMauiApp.Tests.csproj package xunit
  dotnet add MyMauiApp.Tests/MyMauiApp.Tests.csproj package xunit.v3
  dotnet add MyMauiApp.Tests/MyMauiApp.Tests.csproj package Microsoft.NET.Test.Sdk
  dotnet add MyMauiApp.Tests/MyMauiApp.Tests.csproj package xunit.runner.visualstudio
  ```

### ולידציה — בדקו שבקובץ `MyMauiApp.Tests.csproj` מופיעות השורות המסומנות במרקר:

<pre dir="ltr" style="direction:ltr;text-align:left;background:#f8fafc;border:1px solid #cbd5e1;border-radius:8px;padding:12px 14px;white-space:pre-wrap;overflow-wrap:anywhere;font-size:12.5px;line-height:1.55;"><code>&lt;Project Sdk="Microsoft.NET.Sdk"&gt;

  &lt;PropertyGroup&gt;
    &lt;TargetFramework&gt;<mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">net10.0</mark>&lt;/TargetFramework&gt;
    &lt;ImplicitUsings&gt;enable&lt;/ImplicitUsings&gt;
    &lt;Nullable&gt;enable&lt;/Nullable&gt;
    &lt;IsPackable&gt;false&lt;/IsPackable&gt;
  &lt;/PropertyGroup&gt;

  &lt;ItemGroup&gt;
    <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">&lt;PackageReference Include="Microsoft.NET.Test.Sdk" Version="18.12.0" /&gt;</mark>
    <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">&lt;PackageReference Include="xunit.v3" Version="4.0.4" /&gt;</mark>
    <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">&lt;PackageReference Include="xunit.runner.visualstudio" Version="4.0.2" /&gt;</mark>
  &lt;/ItemGroup&gt;

  &lt;ItemGroup&gt;
    <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">&lt;Using Include="Xunit" /&gt;</mark>
  &lt;/ItemGroup&gt;

&lt;/Project&gt;</code></pre>

> שימו לב לשורה `<Using Include="Xunit" />` — היא מוסיפה `global using Xunit;` אוטומטית, כך שאין צורך לכתוב `using Xunit;` בראש כל קובץ בדיקות.

---

## שלב 4 · קישור בין פרויקט הבדיקות לפרויקט ה-MAUI

כדי שפרויקט הבדיקות יכיר את המחלקות של פרויקט האפליקציה (`ViewModels`, `Services`, `Models`), מוסיפים **Project Reference** מ-`MyMauiApp.Tests` אל `MyMauiApp` (ולא להפך!).

### ב-Visual Studio 2026
1. פתחו את עץ הפרויקט **`MyMauiApp.Tests`** ב-Solution Explorer.
2. לחצו לחיצה ימנית על **Dependencies** ← **Add Project Reference...**
3. בחלון שנפתח (תחת **Projects** ← **Solution**), סמנו ב-✔ את **`MyMauiApp`** ולחצו **OK**.

![הוספת Project Reference ב-Visual Studio](../Images/Guide-Tests-VS-AddReference.png)
*קרדיט תמונה: [Microsoft Learn — Manage references in a project](https://learn.microsoft.com/en-us/visualstudio/ide/managing-references-in-a-project).*

### ב-JetBrains Rider
1. פתחו את עץ הפרויקט **`MyMauiApp.Tests`** ב-Solution Explorer.
2. לחצו לחיצה ימנית על **Dependencies** (או על שם הפרויקט) ← **Add** ← **Reference...**
3. סמנו ב-✔ את **`MyMauiApp`** ולחצו **Add**.

### חלופה מהירה בשורת הפקודה (CLI)
```powershell
dotnet add MyMauiApp.Tests/MyMauiApp.Tests.csproj reference MyMauiApp/MyMauiApp.csproj
```

### ולידציה — בדקו שהשורה המסומנת נוספה אוטומטית לקובץ `MyMauiApp.Tests.csproj`:

<pre dir="ltr" style="direction:ltr;text-align:left;background:#f8fafc;border:1px solid #cbd5e1;border-radius:8px;padding:12px 14px;white-space:pre-wrap;overflow-wrap:anywhere;font-size:12.5px;line-height:1.55;"><code>&lt;ItemGroup&gt;
  <mark style="background:#fff59d;color:#111827;padding:1px 3px;border-radius:3px;font-weight:700;">&lt;ProjectReference Include="..\MyMauiApp\MyMauiApp.csproj" /&gt;</mark>
&lt;/ItemGroup&gt;</code></pre>

---

## שלב 5 · יצירת `SmokeTest` ראשון ואימות התשתית

**Smoke Test** ("בדיקת עשן") היא בדיקה קצרה ופשוטה שנועדה לוודא דבר אחד בלבד: **פרויקט הבדיקות מתקמפל, מזהה את `xUnit v3`, ומצליח לגשת למחלקות של פרויקט ה-MAUI**.

1. שנו את השם של קובץ ברירת המחדל `UnitTest1.cs` ל-**`SmokeTests.cs`** (או מחקו אותו וצרו קובץ חדש בשם `SmokeTests.cs`).
2. כתבו בו בדיקה בסיסית שגם בודקת ש-`xUnit` רץ וגם מתייחסת למחלקה כלשהי מתוך `MyMauiApp` (למשל `App` או כל מחלקה ציבורית אחרת שלכם):

```csharp
namespace MyMauiApp.Tests;

public class SmokeTests
{
    [Fact]
    public void TestProject_IsConnectedToMauiApp()
    {
        // בדיקת קישור בסיסית: מאמת שפרויקט הבדיקות רואה את המחלקות של MyMauiApp
        Type appType = typeof(MyMauiApp.App);

        Assert.NotNull(appType);
    }
}
```

### הרצת הבדיקה הראשונה

- **ב-Visual Studio 2026:**
  1. פתחו את **Test Explorer** דרך התפריט **Test** ← **Test Explorer** (או קיצור `Ctrl + E, T`).
  2. לחצו על כפתור **Run All Tests** (חץ ירוק כפול בראש החלון) וודאו ש-`TestProject_IsConnectedToMauiApp` מסומנת ב-✔ ירוק.

![הרצת בדיקות בחלון Test Explorer ב-Visual Studio](../Images/Guide-Tests-VS-TestExplorer.png)
*קרדיט תמונה: [Microsoft Learn — Get started with unit testing in Visual Studio](https://learn.microsoft.com/en-us/visualstudio/test/getting-started-with-unit-testing).*

- **ב-JetBrains Rider:**
  1. פתחו את חלון **Unit Tests** בתחתית המסך (או דרך **View** ← **Tool Windows** ← **Unit Tests**).
  2. לחצו על **Run All** (או על האייקון הירוק שמופיע בשוליים השמאליים ליד `[Fact]` בתוך הקוד).

![חלון Unit Tests ב-JetBrains Rider](../Images/Guide-Tests-Rider-UnitTests.png)
*קרדיט תמונה: [JetBrains Rider Documentation — Unit Tests window](https://www.jetbrains.com/help/rider/Reference_Windows_Unit_Tests.html).*

- **בשורת הפקודה (CLI):**
  ```powershell
  dotnet test
  ```

---

## שלב 6 · יצירת קובץ בדיקות חדש (עד רמת ה-`[Fact]`)

בכל פעם שתרצו להוסיף קובץ בדיקות חדש למחלקה מסוימת (למשל עבור `CalculatorService` או `LoginViewModel`):

1. **יצירת הקובץ:**
   - **ב-Visual Studio 2026:** לחיצה ימנית על פרויקט `MyMauiApp.Tests` (או על תיקייה בתוכו) ← **Add** ← **Class...** ← תנו שם שמסתיים ב-`Tests.cs` (למשל `CalculatorServiceTests.cs`) ← **Add**.
   - **ב-JetBrains Rider:** לחיצה ימנית על פרויקט `MyMauiApp.Tests` ← **Add** ← **Class / Interface** (או `Alt + Insert`) ← בחרו **Class**, הקלידו `CalculatorServiceTests` ולחצו **Enter**.
2. **מבנה השלד הבסיסי של קובץ בדיקות ב-`xUnit v3`:**
   - המחלקה חייבת להיות **`public`** (כדי שמנוע הבדיקות יזהה אותה).
   - כל שיטת בדיקה מסומנת בתכונה **`[Fact]`** (והיא `public void` לבדיקה סינכרונית, או `public async Task` לבדיקה אסינכרונית).

```csharp
using MyMauiApp.Services; // ה-namespace של המחלקה שאותה בודקים

namespace MyMauiApp.Tests;

public class CalculatorServiceTests
{
    [Fact]
    public void MethodName_Scenario_ExpectedResult()
    {
        // כאן כותבים את לוגיקת הבדיקה
    }

    [Fact]
    public async Task AsyncMethodName_Scenario_ExpectedResult()
    {
        // לבדיקות של מתודות async משתמשים ב-async Task (לעולם לא async void)
        await Task.CompletedTask;
    }
}
```

ברגע שתשמרו ותבנו את הפרויקט (`Ctrl + Shift + B`), הבדיקות החדשות יופיעו אוטומטית ב-**Test Explorer** (ב-VS 2026) ובחלון **Unit Tests** (ב-Rider) ותוכלו להריץ אותן מיד.

---

## פתרון תקלות נפוצות בהקמה

- **שגיאת קומפילציה `Project MyMauiApp is not compatible with net10.0`:**
  שכחתם להוסיף `net10.0` ל-`<TargetFrameworks>` בקובץ `MyMauiApp.csproj` (ראו שלב 1).
- **שגיאת `Program does not contain a static 'Main' method`:**
  שכחתם להוסיף את התנאי `Condition="'$(TargetFramework)' != 'net10.0'"` על `<OutputType>Exe</OutputType>` (ראו שלב 1).
- **הבדיקות לא מופיעות ב-Test Explorer / Rider:**
  וודאו שביצעתם **Build Solution**, שהמחלקה היא `public`, ושמותקנות יחד **`xunit.v3`** + **`xunit.runner.visualstudio`** + **`Microsoft.NET.Test.Sdk`** (ולא `xunit` v2 ישן).
