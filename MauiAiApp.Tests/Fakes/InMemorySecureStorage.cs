namespace MauiAiApp.Tests.Fakes;

public class InMemorySecureStorage : ISecureStorage
{
    private readonly Dictionary<string, string> store = new();

    public Task<string?> GetAsync(string key)
    {
        return Task.FromResult(store.TryGetValue(key, out string? value) ? value : null);
    }

    public Task SetAsync(string key, string value)
    {
        store[key] = value;
        return Task.CompletedTask;
    }

    public bool Remove(string key) => store.Remove(key);

    public void RemoveAll() => store.Clear();
}
