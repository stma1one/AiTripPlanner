using MauiAiApp.Configuration;
using MauiAiApp.Services;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;

namespace MauiAiApp.Tests.Step07;

public class ProviderSwitchingTests
{
    private sealed class StubChatClientFactory : IChatClientFactory
    {
        public Task<IChatClient> GetChatClientAsync() => throw new NotImplementedException();
    }

    [Fact]
    public void AiSettings_DefaultProvider_IsGemini()
    {
        var settings = new AiSettings();

        Assert.Equal(AiProvider.Gemini, settings.Provider);
    }

    [Fact]
    public void DI_AllowsSwappingChatClientFactory_WithoutChangingServices()
    {
        var services = new ServiceCollection();
        services.AddAiServices(s =>
        {
            s.Provider = AiProvider.OpenAI;
            s.Model = "gpt-4o-mini";
        });
        services.AddSingleton<IChatClientFactory, StubChatClientFactory>();
        services.AddSingleton<IAiTextService, ChatClientTextService>();

        using var provider = services.BuildServiceProvider();
        var textService = provider.GetRequiredService<IAiTextService>();

        Assert.IsType<ChatClientTextService>(textService);
    }
}
