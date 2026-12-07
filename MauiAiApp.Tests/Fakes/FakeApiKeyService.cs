using MauiAiApp.Services;

namespace MauiAiApp.Tests.Fakes;

public class FakeApiKeyService : IApiKeyService
{
    public string? Key { get; set; }

    public Task<string?> GetAsync() => Task.FromResult(Key);

    public Task SaveAsync(string apiKey)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new ArgumentException("מפתח ריק.", nameof(apiKey));
        Key = apiKey.Trim();
        return Task.CompletedTask;
    }

    public void Clear() => Key = null;

    public Task<bool> HasKeyAsync() => Task.FromResult(!string.IsNullOrWhiteSpace(Key));
}
