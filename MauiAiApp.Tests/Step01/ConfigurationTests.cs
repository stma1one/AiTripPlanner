#if STEP01
using MauiAiApp.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MauiAiApp.Tests.Step01;

public class ConfigurationTests
{
    [Fact(Skip = "שלב 1 - דוגמה: מחקו את ה-Skip")]
    public void Default_settings_are_valid()
    {
        var settings = new AiSettings();

        Assert.True(settings.IsValid);
        Assert.Equal(AiSettings.DefaultModel, settings.Model);
    }

    [Theory(Skip = "שלב 1 - דוגמה: מחקו את ה-Skip")]
    [InlineData(-0.1)]
    [InlineData(2.5)]
    public void Temperature_out_of_range_is_invalid(double temperature)
    {
        var settings = new AiSettings { Temperature = temperature };

        Assert.False(settings.IsValid);
        Assert.Contains("Temperature", settings.Validate());
    }

    [Fact(Skip = "שלב 1 - דוגמה: מחקו את ה-Skip")]
    public void Empty_model_is_invalid()
    {
        var settings = new AiSettings { Model = " " };

        Assert.NotNull(settings.Validate());
    }

    [Fact(Skip = "שלב 1 - דוגמה: מחקו את ה-Skip")]
    public void ConfigFactory_copies_settings_into_sdk_config()
    {
        var settings = new AiSettings { Temperature = 0.2, MaxOutputTokens = 50, SystemInstruction = "ענה בקצרה" };

        var config = GeminiConfigFactory.Create(settings);

        Assert.Equal(0.2, config.Temperature);
        Assert.Equal(50, config.MaxOutputTokens);
        Assert.Equal("ענה בקצרה", config.SystemInstruction!.Parts![0].Text);
    }

    [Fact(Skip = "שלב 1 - דוגמה: מחקו את ה-Skip")]
    public void ConfigFactory_can_override_system_instruction()
    {
        var config = GeminiConfigFactory.Create(new AiSettings(), "את/ה מתרגם/ת");

        Assert.Equal("את/ה מתרגם/ת", config.SystemInstruction!.Parts![0].Text);
    }

    [Fact(Skip = "שלב 1 - דוגמה: מחקו את ה-Skip")]
    public void AddAiServices_registers_settings_as_singleton()
    {
        var services = new ServiceCollection();

        services.AddAiServices(s => s.Temperature = 0.3);
        using var provider = services.BuildServiceProvider();

        var first = provider.GetRequiredService<AiSettings>();
        var second = provider.GetRequiredService<AiSettings>();
        Assert.Same(first, second);
        Assert.Equal(0.3, first.Temperature);
    }

    [Fact(Skip = "שלב 1 - דוגמה: מחקו את ה-Skip")]
    public void AddAiServices_rejects_invalid_settings()
    {
        var services = new ServiceCollection();

        Assert.Throws<InvalidOperationException>(() => services.AddAiServices(s => s.MaxOutputTokens = 0));
    }
}
#else
namespace MauiAiApp.Tests.Step01;

// גרסת "ממתין": המחלקות של השלב עדיין לא קיימות, לכן כל הבדיקות מדולגות.
public class ConfigurationTests
{
    [Fact(Skip = "ממתין לשלב 1: עדכנו CompletedStep ל-1 בקובץ MauiAiApp.Tests.csproj")]
    public void Default_settings_are_valid() { }

    [Fact(Skip = "ממתין לשלב 1: עדכנו CompletedStep ל-1 בקובץ MauiAiApp.Tests.csproj")]
    public void Temperature_out_of_range_is_invalid() { }

    [Fact(Skip = "ממתין לשלב 1: עדכנו CompletedStep ל-1 בקובץ MauiAiApp.Tests.csproj")]
    public void Empty_model_is_invalid() { }

    [Fact(Skip = "ממתין לשלב 1: עדכנו CompletedStep ל-1 בקובץ MauiAiApp.Tests.csproj")]
    public void ConfigFactory_copies_settings_into_sdk_config() { }

    [Fact(Skip = "ממתין לשלב 1: עדכנו CompletedStep ל-1 בקובץ MauiAiApp.Tests.csproj")]
    public void ConfigFactory_can_override_system_instruction() { }

    [Fact(Skip = "ממתין לשלב 1: עדכנו CompletedStep ל-1 בקובץ MauiAiApp.Tests.csproj")]
    public void AddAiServices_registers_settings_as_singleton() { }

    [Fact(Skip = "ממתין לשלב 1: עדכנו CompletedStep ל-1 בקובץ MauiAiApp.Tests.csproj")]
    public void AddAiServices_rejects_invalid_settings() { }
}
#endif
