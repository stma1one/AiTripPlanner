#if DEBUG && (ANDROID || IOS || MACCATALYST || WINDOWS)
using Microsoft.Maui.DevFlow.Agent;
#endif
using MauiAiApp.Configuration;
using MauiAiApp.Services;
using MauiAiApp.ViewModels;
using MauiAiApp.Views;
using Microsoft.Extensions.AI;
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

		// 1. הגדרות AI — מופע Singleton יחיד (קריאה בלבד אחרי העלייה), בדיוק כמו כל שירות אחר ב-DI
		var aiSettings = new AiSettings();
		string? settingsError = aiSettings.Validate();
		if (settingsError is not null)
			throw new InvalidOperationException($"הגדרות AI לא תקינות: {settingsError}");
		builder.Services.AddSingleton(aiSettings);

		// 2. שירותים (Services)
		builder.Services.TryAddSingleton<ISecureStorage>(_ => SecureStorage.Default);
		builder.Services.AddSingleton<IApiKeyService, ApiKeyService>();
		builder.Services.AddSingleton<IChatClientFactory, GeminiChatClientFactory>();
		builder.Services.AddSingleton<IAiTextService, ChatClientTextService>();
		var travelTools = new TravelTools();
		builder.Services.AddSingleton(travelTools);
		builder.Services.AddSingleton<AITool>(AIFunctionFactory.Create(travelTools.ConvertToShekels));
		builder.Services.AddSingleton<AITool>(AIFunctionFactory.Create(travelTools.CalculateTripBudget));
		builder.Services.AddSingleton<AITool>(AIFunctionFactory.Create(travelTools.GetCurrentLocalTime));
		builder.Services.AddSingleton<IAiChatService, ChatClientChatService>();
		builder.Services.AddSingleton<IAiJsonService, ChatClientJsonService>();
		builder.Services.AddSingleton<IAiMediaService, ChatClientMediaService>();
		builder.Services.AddSingleton<IMediaPickerService, MauiMediaPickerService>();
		builder.Services.AddTransient<SettingsViewModel>();
		builder.Services.AddTransient<SettingsPage>();
		builder.Services.AddTransient<AskTripViewModel>();
		builder.Services.AddTransient<AskTripPage>();
		builder.Services.AddTransient<TripChatViewModel>();
		builder.Services.AddTransient<TripChatPage>();
		builder.Services.AddTransient<ItineraryViewModel>();
		builder.Services.AddTransient<ItineraryPage>();
		builder.Services.AddTransient<LandmarkScannerViewModel>();
		builder.Services.AddTransient<LandmarkScannerPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

#if DEBUG && (ANDROID || IOS || MACCATALYST || WINDOWS)
		builder.AddMauiDevFlowAgent();
#endif
		return builder.Build();
	}
}
