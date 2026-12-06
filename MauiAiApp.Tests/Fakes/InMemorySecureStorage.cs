#if STEP02
using Microsoft.Maui.Storage;

namespace MauiAiApp.Tests.Fakes;

/// <summary>SecureStorage "מזויף" שעובד בזיכרון - כדי שהבדיקות ירוצו בלי מכשיר.</summary>
public class InMemorySecureStorage : ISecureStorage
{
    public Dictionary<string, string> Values { get; } = new();

    public Task<string?> GetAsync(string key) =>
        Task.FromResult(Values.TryGetValue(key, out var value) ? value : null);

    public Task SetAsync(string key, string value)
    {
        Values[key] = value;
        return Task.CompletedTask;
    }

    public bool Remove(string key) => Values.Remove(key);

    public void RemoveAll() => Values.Clear();
}
#endif
