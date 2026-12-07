using MauiAiApp.Services;

namespace MauiAiApp.Tests.Fakes;

public class FakeApiKeyService : IApiKeyService
{
    public string? Key { get; set; }

    public Task<string?> GetKeyAsync() => Task.FromResult(Key);

    public Task SaveKeyAsync(string apiKey)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new ArgumentException("מפתח ריק.", nameof(apiKey));
        Key = apiKey.Trim();
        return Task.CompletedTask;
    }

    public Task ClearKeyAsync() { Key = null; return Task.CompletedTask; }

    public Task<bool> HasKeyAsync() => Task.FromResult(!string.IsNullOrWhiteSpace(Key));
}
