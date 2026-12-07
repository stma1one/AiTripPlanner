#if STEP02
using MauiAiApp.Services;
using MauiAiApp.ViewModels;

namespace MauiAiApp.Tests.Step02;

internal sealed class InMemorySecureStorage : ISecureStorage
{
    private readonly Dictionary<string, string> store = new();
    public Task<string?> GetAsync(string key) => Task.FromResult(store.TryGetValue(key, out string? v) ? v : null);
    public Task SetAsync(string key, string value) { store[key] = value; return Task.CompletedTask; }
    public bool Remove(string key) => store.Remove(key);
    public void RemoveAll() => store.Clear();
}

internal sealed class FakeApiKeyService : IApiKeyService
{
    public string? Key { get; set; }
    public Task<string?> GetKeyAsync() => Task.FromResult(Key);
    public Task SaveKeyAsync(string apiKey)
    {
        if (string.IsNullOrWhiteSpace(apiKey)) throw new ArgumentException("מפתח ריק.", nameof(apiKey));
        Key = apiKey.Trim();
        return Task.CompletedTask;
    }
    public Task ClearKeyAsync()
    {
        Key = null;
        return Task.CompletedTask;
    }
    public Task<bool> HasKeyAsync() => Task.FromResult(!string.IsNullOrWhiteSpace(Key));
}

public class ApiKeyTests
{
    [Fact]
    public async Task SaveAndGetAsync_TrimsAndReturnsStoredKey()
    {
        var storage = new InMemorySecureStorage();
        var service = new ApiKeyService(storage) { ReadEnvironmentVariable = _ => null };

        await service.SaveKeyAsync("  test-key-123  ");
        string? result = await service.GetKeyAsync();

        Assert.Equal("test-key-123", result);
        Assert.True(await service.HasKeyAsync());
    }

    [Fact]
    public async Task GetAsync_WhenStorageEmpty_FallsBackToEnvironmentVariable()
    {
        var storage = new InMemorySecureStorage();
        var service = new ApiKeyService(storage) { ReadEnvironmentVariable = _ => "env-key-456" };

        string? result = await service.GetKeyAsync();

        Assert.Equal("env-key-456", result);
    }

    [Fact]
    public async Task SaveAsync_WhenKeyEmpty_ThrowsArgumentException()
    {
        var service = new ApiKeyService(new InMemorySecureStorage());

        await Assert.ThrowsAsync<ArgumentException>(() => service.SaveKeyAsync("   "));
    }

    [Fact]
    public void SettingsViewModel_WhenInputEmpty_CannotExecuteSave()
    {
        var vm = new SettingsViewModel(new FakeApiKeyService());

        Assert.False(vm.SaveCommand.CanExecute(null));

        vm.ApiKeyInput = "my-secret-key";
        Assert.True(vm.SaveCommand.CanExecute(null));
    }

    [Fact]
    public async Task SettingsViewModel_SaveAsync_SavesKeyAndClearsInput()
    {
        var fakeService = new FakeApiKeyService();
        var vm = new SettingsViewModel(fakeService) { ApiKeyInput = "my-secret-key" };

        await vm.SaveAsync();

        Assert.Equal("my-secret-key", fakeService.Key);
        Assert.Equal(string.Empty, vm.ApiKeyInput);
        Assert.Contains("נשמר", vm.StatusMessage);
    }
}
#else
namespace MauiAiApp.Tests.Step02;

public class ApiKeyTests
{
    private const string Reason = "ממתין לשלב 2: עדכנו CompletedStep ל-2 בקובץ MauiAiApp.Tests.csproj";

    [Fact(Skip = Reason)] public void SaveAndGetAsync_TrimsAndReturnsStoredKey() { }
    [Fact(Skip = Reason)] public void GetAsync_WhenStorageEmpty_FallsBackToEnvironmentVariable() { }
    [Fact(Skip = Reason)] public void SaveAsync_WhenKeyEmpty_ThrowsArgumentException() { }
    [Fact(Skip = Reason)] public void SettingsViewModel_WhenInputEmpty_CannotExecuteSave() { }
    [Fact(Skip = Reason)] public void SettingsViewModel_SaveAsync_SavesKeyAndClearsInput() { }
}
#endif
