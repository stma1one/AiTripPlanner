#if STEP01
using MauiAiApp.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MauiAiApp.Tests.Step01;

public class ConfigurationTests
{
    [Fact]
    public void DefaultSettings_WhenCreated_AreValid()
    {
        var settings = new AiSettings();

        Assert.True(settings.IsValid);
        Assert.Null(settings.Validate());
        Assert.Equal("gemini-flash-latest", settings.Model);
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(2.5)]
    public void Validate_WhenTemperatureOutOfRange_ReturnsError(double temperature)
    {
        var settings = new AiSettings { Temperature = temperature };

        Assert.False(settings.IsValid);
        Assert.NotNull(settings.Validate());
    }

    [Fact]
    public void ChatOptionsFactory_CopiesSettingsIntoChatOptions()
    {
        var settings = new AiSettings
        {
            Temperature = 0.4,
            MaxOutputTokens = 512,
            SystemInstruction = "מדריך טיולים"
        };

        var options = ChatOptionsFactory.Create(settings);

        Assert.Equal(0.4f, options.Temperature);
        Assert.Equal(512, options.MaxOutputTokens);
        Assert.Equal("מדריך טיולים", options.Instructions);
    }

    [Fact]
    public void ChatOptionsFactory_WhenOverrideProvided_OverridesSystemInstruction()
    {
        var settings = new AiSettings { SystemInstruction = "ברירת מחדל" };

        var options = ChatOptionsFactory.Create(settings, systemInstructionOverride: "הוראה מותאמת");

        Assert.Equal("הוראה מותאמת", options.Instructions);
    }

    [Fact]
    public void DI_RegistersAiSettingsAsSingleton()
    {
        var services = new ServiceCollection();
        var settings = new AiSettings { MaxOutputTokens = 800 };
        services.AddSingleton(settings);

        using var provider = services.BuildServiceProvider();
        var first = provider.GetRequiredService<AiSettings>();
        var second = provider.GetRequiredService<AiSettings>();

        Assert.Same(first, second);
        Assert.Equal(800, first.MaxOutputTokens);
    }
}
#else
namespace MauiAiApp.Tests.Step01;

public class ConfigurationTests
{
    private const string Reason = "ממתין לשלב 1: עדכנו CompletedStep ל-1 בקובץ MauiAiApp.Tests.csproj";

    [Fact(Skip = Reason)] public void DefaultSettings_WhenCreated_AreValid() { }
    [Fact(Skip = Reason)] public void Validate_WhenTemperatureOutOfRange_ReturnsError() { }
    [Fact(Skip = Reason)] public void ChatOptionsFactory_CopiesSettingsIntoChatOptions() { }
    [Fact(Skip = Reason)] public void ChatOptionsFactory_WhenOverrideProvided_OverridesSystemInstruction() { }
    [Fact(Skip = Reason)] public void DI_RegistersAiSettingsAsSingleton() { }
}
#endif
