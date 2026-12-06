namespace MauiAiApp.Tests;

/// <summary>
/// בדיקת עשן: הבדיקה היחידה שרצה כבר ב-main.
/// אם היא נכשלת - פרויקט הבדיקות לא מצליח לטעון את היישום.
/// </summary>
public class SmokeTests
{
    [Fact]
    public void App_assembly_can_be_loaded_by_the_test_project()
    {
        var assembly = typeof(MauiProgram).Assembly;

        Assert.Equal("MauiAiApp", assembly.GetName().Name);
    }
}
