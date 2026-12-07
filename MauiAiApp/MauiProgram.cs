#if DEBUG && (ANDROID || IOS || MACCATALYST || WINDOWS)
using Microsoft.Maui.DevFlow.Agent;
#endif
using MauiAiApp.Configuration;
using MauiAiApp.Services;
using MauiAiApp.ViewModels;
using MauiAiApp.Views;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;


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
		builder.RegisterServices().RegisterViewModels();

#if DEBUG
		builder.Logging.AddDebug();
#endif

#if DEBUG && (ANDROID || IOS || MACCATALYST || WINDOWS)
		builder.AddMauiDevFlowAgent();
#endif
		return builder.Build();
	}

	public static MauiAppBuilder RegisterViews(this MauiAppBuilder builder)
	{
		builder.Services.AddTransient<MainPage>();
		builder.Services.AddTransient<SettingsPage>();
		return builder;
		
	}
	 public static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
	{
		builder.Services.AddTransient<SettingsViewModel>();
		return builder;
	}

	public static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
	{
		AiSettings settings = new AiSettings();
		string? settingsError = settings.Validate();
		if (settingsError is not null)
			throw new InvalidOperationException(settingsError);

			builder.Services.AddSingleton<AiSettings>(settings);
		builder.Services.AddSingleton<IApiKeyService, ApiKeyService>();
		builder.Services.AddSingleton<ISecureStorage>(SecureStorage.Default);
		return builder;
	}

}
