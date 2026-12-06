#if TASK02
using MauiAiApp.Services;
using MauiAiApp.Tests.Fakes;
using MauiAiApp.ViewModels;

namespace MauiAiApp.Tests.Step02;

/// <summary>
/// משימת יישום שלב 2: KeyMasker + ClearKeyCommand.
/// הפרטים המלאים במדריך Step-02.
/// </summary>
public class ApiKeyTaskTests
{
    [Fact(Skip = "שלב 2 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    public void KeyMasker_shows_only_first_and_last_four_characters()
    {
        Assert.Equal("AIza••••abcd", KeyMasker.Mask("AIzaSyD1234567890abcd"));
    }

    [Theory(Skip = "שלב 2 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    [InlineData("12345678")]
    [InlineData("abc")]
    public void KeyMasker_hides_short_keys_completely(string key)
    {
        Assert.Equal("••••", KeyMasker.Mask(key));
    }

    [Theory(Skip = "שלב 2 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    [InlineData(null)]
    [InlineData("")]
    public void KeyMasker_reports_missing_key(string? key)
    {
        Assert.Equal(KeyMasker.NoKeyText, KeyMasker.Mask(key));
    }

    [Fact(Skip = "שלב 2 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    public async Task LoadAsync_shows_masked_key()
    {
        var keys = new FakeApiKeyService { Key = "AIzaSyD1234567890abcd" };
        var vm = new SettingsViewModel(keys);

        await vm.LoadAsync();

        Assert.Equal("AIza••••abcd", vm.MaskedKey);
    }

    [Fact(Skip = "שלב 2 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    public async Task ClearKeyAsync_removes_key_and_updates_screen()
    {
        var keys = new FakeApiKeyService { Key = "AIzaSyD1234567890abcd" };
        var vm = new SettingsViewModel(keys);
        await vm.LoadAsync();

        await vm.ClearKeyAsync();

        Assert.Null(keys.Key);
        Assert.Equal(KeyMasker.NoKeyText, vm.MaskedKey);
        Assert.NotEqual(string.Empty, vm.StatusMessage);
    }

    [Fact(Skip = "שלב 2 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    public void ClearKeyCommand_exists()
    {
        var vm = new SettingsViewModel(new FakeApiKeyService());

        Assert.NotNull(vm.ClearKeyCommand);
    }
}
#else
namespace MauiAiApp.Tests.Step02;

// גרסת "ממתין": המחלקות של השלב עדיין לא קיימות, לכן כל הבדיקות מדולגות.
public class ApiKeyTaskTests
{
    [Fact(Skip = "ממתין למשימת שלב 2: הוסיפו 2 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void KeyMasker_shows_only_first_and_last_four_characters() { }

    [Fact(Skip = "ממתין למשימת שלב 2: הוסיפו 2 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void KeyMasker_hides_short_keys_completely() { }

    [Fact(Skip = "ממתין למשימת שלב 2: הוסיפו 2 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void KeyMasker_reports_missing_key() { }

    [Fact(Skip = "ממתין למשימת שלב 2: הוסיפו 2 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void LoadAsync_shows_masked_key() { }

    [Fact(Skip = "ממתין למשימת שלב 2: הוסיפו 2 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void ClearKeyAsync_removes_key_and_updates_screen() { }

    [Fact(Skip = "ממתין למשימת שלב 2: הוסיפו 2 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void ClearKeyCommand_exists() { }
}
#endif
