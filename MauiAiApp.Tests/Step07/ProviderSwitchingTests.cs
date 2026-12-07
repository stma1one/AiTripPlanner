#if STEP07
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
        services.AddSingleton(new AiSettings
        {
            Provider = AiProvider.OpenAI,
            Model = "gpt-4o-mini"
        });
        services.AddSingleton<IChatClientFactory, StubChatClientFactory>();
        services.AddSingleton<IAiTextService, ChatClientTextService>();

        using var provider = services.BuildServiceProvider();
        var textService = provider.GetRequiredService<IAiTextService>();

        Assert.IsType<ChatClientTextService>(textService);
    }
}
#else
namespace MauiAiApp.Tests.Step07;

public class ProviderSwitchingTests
{
    private const string Reason = "ממתין לשלב 7: עדכנו CompletedStep ל-7 בקובץ MauiAiApp.Tests.csproj";

    [Fact(Skip = Reason)] public void AiSettings_DefaultProvider_IsGemini() { }
    [Fact(Skip = Reason)] public void DI_AllowsSwappingChatClientFactory_WithoutChangingServices() { }
}
#endif
