using MauiAiApp.Services;
using MauiAiApp.Tests.Fakes;
using MauiAiApp.ViewModels;

namespace MauiAiApp.Tests.Step02;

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
