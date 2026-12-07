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
    public void AddAiServices_RegistersSettingsAsSingleton()
    {
        var services = new ServiceCollection();
        services.AddAiServices(s => s.MaxOutputTokens = 800);

        using var provider = services.BuildServiceProvider();
        var first = provider.GetRequiredService<AiSettings>();
        var second = provider.GetRequiredService<AiSettings>();

        Assert.Same(first, second);
        Assert.Equal(800, first.MaxOutputTokens);
    }

    [Fact]
    public void AddAiServices_WhenSettingsInvalid_ThrowsInvalidOperationException()
    {
        var services = new ServiceCollection();

        Assert.Throws<InvalidOperationException>(() =>
            services.AddAiServices(s => s.Model = ""));
    }
}
