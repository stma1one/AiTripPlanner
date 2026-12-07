#if DEBUG && (ANDROID || IOS || MACCATALYST || WINDOWS)
using Microsoft.Maui.DevFlow.Agent;
#endif
using MauiAiApp.Configuration;
using MauiAiApp.Services;
using MauiAiApp.ViewModels;
using MauiAiApp.Views;
using Microsoft.Extensions.Logging;

namespace MauiAiApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		MauiAppBuilder builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			})
			.RegisterServices()
			.RegisterViewModels()
			.RegisterViews();

#if DEBUG
		builder.Logging.AddDebug();
#endif

#if DEBUG && (ANDROID || IOS || MACCATALYST || WINDOWS)
		builder.AddMauiDevFlowAgent();
#endif
		return builder.Build();
	}

	private static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
	{
		// 1. יצירת אובייקט הגדרות ה-AI ובדיקת תקינות כבר בעליית האפליקציה
		AiSettings aiSettings = new AiSettings();
		string? settingsError = aiSettings.Validate();
		if (settingsError is not null)
			throw new InvalidOperationException($"הגדרות AI לא תקינות: {settingsError}");

		// רישום ההגדרות כ-Singleton (מופע יחיד לקריאה בלבד לכל חיי האפליקציה)
		builder.Services.AddSingleton(aiSettings);

		// 2. אחסון מאובטח ומפתח API
		builder.Services.AddSingleton<ISecureStorage>(SecureStorage.Default);
		builder.Services.AddSingleton<IApiKeyService, ApiKeyService>();

		// 3. ספק ה-AI (Gemini דרך IChatClient) ושירותי האפליקציה
		builder.Services.AddSingleton<IChatClientFactory, GeminiChatClientFactory>();
		builder.Services.AddSingleton<IAiTextService, ChatClientTextService>();
		return builder;
	}

	private static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
	{
		builder.Services.AddTransient<SettingsViewModel>();
		builder.Services.AddTransient<AskTripViewModel>();
		return builder;
	}

	private static MauiAppBuilder RegisterViews(this MauiAppBuilder builder)
	{
		builder.Services.AddTransient<SettingsPage>();
		builder.Services.AddTransient<AskTripPage>();
		return builder;
	}
}
