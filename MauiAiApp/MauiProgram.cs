#if DEBUG && (ANDROID || IOS || MACCATALYST || WINDOWS)
using Microsoft.Maui.DevFlow.Agent;
#endif
using MauiAiApp.Configuration;
using MauiAiApp.Services;
using MauiAiApp.ViewModels;
using MauiAiApp.Views;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace MauiAiApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddAiServices();
		builder.Services.TryAddSingleton<ISecureStorage>(_ => SecureStorage.Default);
		builder.Services.AddSingleton<IApiKeyService, ApiKeyService>();
		builder.Services.AddSingleton<IChatClientFactory, GeminiChatClientFactory>();
		builder.Services.AddSingleton<IAiTextService, ChatClientTextService>();
		builder.Services.AddTransient<SettingsViewModel>();
		builder.Services.AddTransient<SettingsPage>();
		builder.Services.AddTransient<AskTripViewModel>();
		builder.Services.AddTransient<AskTripPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

#if DEBUG && (ANDROID || IOS || MACCATALYST || WINDOWS)
		builder.AddMauiDevFlowAgent();
#endif
		return builder.Build();
	}
}
