#if TASK07
using MauiAiApp.Configuration;
using MauiAiApp.Services.Tools;
using MauiAiApp.Tests.Fakes;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Storage;

namespace MauiAiApp.Tests.Step07;

/// <summary>משימת יישום שלב 7: כלי חדש GradeTools.CalculateAverage. פרטים במדריך Step-07.</summary>
public class ToolTaskTests
{
    [Theory(Skip = "שלב 7 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    [InlineData("90, 80, 100", 90)]
    [InlineData("55", 55)]
    [InlineData("70,71", 70.5)]
    public void CalculateAverage_returns_average(string grades, double expected)
    {
        Assert.Equal(expected, GradeTools.CalculateAverage(grades));
    }

    [Theory(Skip = "שלב 7 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    [InlineData("")]
    [InlineData("90, abc")]
    [InlineData("101")]
    public void CalculateAverage_rejects_invalid_grades(string grades)
    {
        Assert.Throws<ArgumentException>(() => GradeTools.CalculateAverage(grades));
    }

    [Fact(Skip = "שלב 7 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    public void CalculateAverage_has_a_description_for_the_model()
    {
        var tool = AIFunctionFactory.Create(GradeTools.CalculateAverage);

        Assert.False(string.IsNullOrWhiteSpace(tool.Description));
    }

    [Fact(Skip = "שלב 7 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    public void Tool_is_registered_in_DI()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ISecureStorage>(new InMemorySecureStorage());
        services.AddAiServices(s => s.Provider = AiProvider.MicrosoftExtensionsAI);
        using var provider = services.BuildServiceProvider();

        var tools = provider.GetServices<AITool>();

        Assert.Contains(tools, t => t.Name == nameof(GradeTools.CalculateAverage));
    }
}
#else
namespace MauiAiApp.Tests.Step07;

// גרסת "ממתין": המחלקות של השלב עדיין לא קיימות, לכן כל הבדיקות מדולגות.
public class ToolTaskTests
{
    [Fact(Skip = "ממתין למשימת שלב 7: הוסיפו 7 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void CalculateAverage_returns_average() { }

    [Fact(Skip = "ממתין למשימת שלב 7: הוסיפו 7 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void CalculateAverage_rejects_invalid_grades() { }

    [Fact(Skip = "ממתין למשימת שלב 7: הוסיפו 7 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void CalculateAverage_has_a_description_for_the_model() { }

    [Fact(Skip = "ממתין למשימת שלב 7: הוסיפו 7 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void Tool_is_registered_in_DI() { }
}
#endif
