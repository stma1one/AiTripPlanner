#if STEP02
using MauiAiApp.Services;

namespace MauiAiApp.Tests.Fakes;

public class FakeApiKeyService : IApiKeyService
{
    public string? Key { get; set; }
    public int SaveCalls { get; private set; }
    public bool ThrowOnSave { get; set; }

    public Task<string?> GetAsync() => Task.FromResult(Key);

    public Task SaveAsync(string apiKey)
    {
        SaveCalls++;
        if (ThrowOnSave)
            throw new InvalidOperationException("שגיאת אחסון");
        Key = apiKey;
        return Task.CompletedTask;
    }

    public void Clear() => Key = null;

    public Task<bool> HasKeyAsync() => Task.FromResult(Key is not null);
}
#endif
