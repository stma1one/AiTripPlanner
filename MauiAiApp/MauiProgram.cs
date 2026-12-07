#if DEBUG && (ANDROID || IOS || MACCATALYST || WINDOWS)
using Microsoft.Maui.DevFlow.Agent;
#endif
using MauiAiApp.Configuration;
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

#if DEBUG
		builder.Logging.AddDebug();
#endif

#if DEBUG && (ANDROID || IOS || MACCATALYST || WINDOWS)
		builder.AddMauiDevFlowAgent();
#endif
		return builder.Build();
	}
}
