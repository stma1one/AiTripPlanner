using Microsoft.Extensions.DependencyInjection;

namespace MauiAiApp.Configuration;

/// <summary>
/// נקודת רישום מרכזית אחת ב-DI לכל הגדרות ושירותי ה-AI.
/// </summary>
public static class AiServiceCollectionExtensions
{
    public static IServiceCollection AddAiServices(
        this IServiceCollection services,
        Action<AiSettings>? configure = null)
    {
        var settings = new AiSettings();
        configure?.Invoke(settings);

        string? error = settings.Validate();
        if (error is not null)
            throw new InvalidOperationException($"הגדרות AI לא תקינות: {error}");

        services.AddSingleton(settings);
        return services;
    }
}
