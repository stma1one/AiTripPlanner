#if STEP02
using MauiAiApp.Services;
using MauiAiApp.Tests.Fakes;
using MauiAiApp.ViewModels;

namespace MauiAiApp.Tests.Step02;

public class ApiKeyTests
{
    private static ApiKeyService CreateService(InMemorySecureStorage storage, string? environmentValue = null)
    {
        return new ApiKeyService(storage) { ReadEnvironmentVariable = _ => environmentValue };
    }

    [Fact(Skip = "שלב 2 - דוגמה: מחקו את ה-Skip")]
    public async Task SaveAsync_stores_trimmed_key_in_secure_storage()
    {
        var storage = new InMemorySecureStorage();
        var service = CreateService(storage);

        await service.SaveAsync("  my-key  ");

        Assert.Equal("my-key", storage.Values[ApiKeyService.StorageKey]);
    }

    [Fact(Skip = "שלב 2 - דוגמה: מחקו את ה-Skip")]
    public async Task SaveAsync_rejects_empty_key()
    {
        var service = CreateService(new InMemorySecureStorage());

        await Assert.ThrowsAsync<ArgumentException>(() => service.SaveAsync("   "));
    }

    [Fact(Skip = "שלב 2 - דוגמה: מחקו את ה-Skip")]
    public async Task GetAsync_prefers_secure_storage_over_environment()
    {
        var storage = new InMemorySecureStorage();
        storage.Values[ApiKeyService.StorageKey] = "from-storage";
        var service = CreateService(storage, environmentValue: "from-env");

        Assert.Equal("from-storage", await service.GetAsync());
    }

    [Fact(Skip = "שלב 2 - דוגמה: מחקו את ה-Skip")]
    public async Task GetAsync_falls_back_to_environment_variable()
    {
        var service = CreateService(new InMemorySecureStorage(), environmentValue: "from-env");

        Assert.Equal("from-env", await service.GetAsync());
    }

    [Fact(Skip = "שלב 2 - דוגמה: מחקו את ה-Skip")]
    public async Task Clear_removes_key()
    {
        var storage = new InMemorySecureStorage();
        var service = CreateService(storage);
        await service.SaveAsync("abc");

        service.Clear();

        Assert.False(await service.HasKeyAsync());
    }

    [Fact(Skip = "שלב 2 - דוגמה: מחקו את ה-Skip")]
    public async Task SettingsViewModel_saves_key_and_clears_the_entry()
    {
        var keys = new FakeApiKeyService();
        var vm = new SettingsViewModel(keys) { ApiKeyInput = "secret" };

        await vm.SaveAsync();

        Assert.Equal("secret", keys.Key);
        Assert.Equal(string.Empty, vm.ApiKeyInput);
        Assert.False(vm.HasError);
        Assert.False(vm.IsLoading);
    }

    [Fact(Skip = "שלב 2 - דוגמה: מחקו את ה-Skip")]
    public void SettingsViewModel_cannot_save_empty_key()
    {
        var vm = new SettingsViewModel(new FakeApiKeyService());

        Assert.False(vm.SaveCommand.CanExecute(null));
    }

    [Fact(Skip = "שלב 2 - דוגמה: מחקו את ה-Skip")]
    public async Task SettingsViewModel_shows_error_when_saving_fails()
    {
        var keys = new FakeApiKeyService { ThrowOnSave = true };
        var vm = new SettingsViewModel(keys) { ApiKeyInput = "secret" };

        await vm.SaveAsync();

        Assert.True(vm.HasError);
    }
}
#else
namespace MauiAiApp.Tests.Step02;

// גרסת "ממתין": המחלקות של השלב עדיין לא קיימות, לכן כל הבדיקות מדולגות.
public class ApiKeyTests
{
    [Fact(Skip = "ממתין לשלב 2: עדכנו CompletedStep ל-2 בקובץ MauiAiApp.Tests.csproj")]
    public void SaveAsync_stores_trimmed_key_in_secure_storage() { }

    [Fact(Skip = "ממתין לשלב 2: עדכנו CompletedStep ל-2 בקובץ MauiAiApp.Tests.csproj")]
    public void SaveAsync_rejects_empty_key() { }

    [Fact(Skip = "ממתין לשלב 2: עדכנו CompletedStep ל-2 בקובץ MauiAiApp.Tests.csproj")]
    public void GetAsync_prefers_secure_storage_over_environment() { }

    [Fact(Skip = "ממתין לשלב 2: עדכנו CompletedStep ל-2 בקובץ MauiAiApp.Tests.csproj")]
    public void GetAsync_falls_back_to_environment_variable() { }

    [Fact(Skip = "ממתין לשלב 2: עדכנו CompletedStep ל-2 בקובץ MauiAiApp.Tests.csproj")]
    public void Clear_removes_key() { }

    [Fact(Skip = "ממתין לשלב 2: עדכנו CompletedStep ל-2 בקובץ MauiAiApp.Tests.csproj")]
    public void SettingsViewModel_saves_key_and_clears_the_entry() { }

    [Fact(Skip = "ממתין לשלב 2: עדכנו CompletedStep ל-2 בקובץ MauiAiApp.Tests.csproj")]
    public void SettingsViewModel_cannot_save_empty_key() { }

    [Fact(Skip = "ממתין לשלב 2: עדכנו CompletedStep ל-2 בקובץ MauiAiApp.Tests.csproj")]
    public void SettingsViewModel_shows_error_when_saving_fails() { }
}
#endif
