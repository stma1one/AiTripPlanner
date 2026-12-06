#if STEP03
using MauiAiApp.Services;
using MauiAiApp.Tests.Fakes;
using MauiAiApp.ViewModels;

namespace MauiAiApp.Tests.Step03;

public class AskTests
{
    [Fact(Skip = "שלב 3 - דוגמה: מחקו את ה-Skip")]
    public async Task AskAsync_puts_the_answer_on_screen()
    {
        var ai = new FakeAiTextService { Reply = "42" };
        var vm = new AskViewModel(ai) { Prompt = "מה התשובה?" };

        await vm.AskAsync();

        Assert.Equal("42", vm.Answer);
        Assert.Equal("מה התשובה?", Assert.Single(ai.Prompts));
    }

    [Fact(Skip = "שלב 3 - דוגמה: מחקו את ה-Skip")]
    public async Task IsLoading_is_true_only_while_waiting()
    {
        var ai = new FakeAiTextService();
        var vm = new AskViewModel(ai) { Prompt = "שאלה" };
        bool loadingDuringCall = false;
        ai.DuringCall = () => loadingDuringCall = vm.IsLoading;

        await vm.AskAsync();

        Assert.True(loadingDuringCall);
        Assert.False(vm.IsLoading);
    }

    [Fact(Skip = "שלב 3 - דוגמה: מחקו את ה-Skip")]
    public void Cannot_ask_empty_question()
    {
        var vm = new AskViewModel(new FakeAiTextService()) { Prompt = "   " };

        Assert.False(vm.AskCommand.CanExecute(null));
    }

    [Fact(Skip = "שלב 3 - דוגמה: מחקו את ה-Skip")]
    public async Task Missing_key_shows_friendly_error()
    {
        var ai = new FakeAiTextService { ExceptionToThrow = new MissingApiKeyException() };
        var vm = new AskViewModel(ai) { Prompt = "שאלה" };

        await vm.AskAsync();

        Assert.True(vm.HasError);
        Assert.Contains("מפתח", vm.ErrorMessage);
        Assert.Equal(string.Empty, vm.Answer);
    }

    [Fact(Skip = "שלב 3 - דוגמה: מחקו את ה-Skip")]
    public async Task ClientFactory_throws_when_there_is_no_key()
    {
        var factory = new GeminiClientFactory(new FakeApiKeyService { Key = null });

        await Assert.ThrowsAsync<MissingApiKeyException>(() => factory.GetClientAsync());
    }

    [Fact(Skip = "שלב 3 - דוגמה: מחקו את ה-Skip")]
    public async Task ClientFactory_reuses_client_for_same_key()
    {
        var factory = new GeminiClientFactory(new FakeApiKeyService { Key = "test-key" });

        var first = await factory.GetClientAsync();
        var second = await factory.GetClientAsync();

        Assert.Same(first, second);
    }
}
#else
namespace MauiAiApp.Tests.Step03;

// גרסת "ממתין": המחלקות של השלב עדיין לא קיימות, לכן כל הבדיקות מדולגות.
public class AskTests
{
    [Fact(Skip = "ממתין לשלב 3: עדכנו CompletedStep ל-3 בקובץ MauiAiApp.Tests.csproj")]
    public void AskAsync_puts_the_answer_on_screen() { }

    [Fact(Skip = "ממתין לשלב 3: עדכנו CompletedStep ל-3 בקובץ MauiAiApp.Tests.csproj")]
    public void IsLoading_is_true_only_while_waiting() { }

    [Fact(Skip = "ממתין לשלב 3: עדכנו CompletedStep ל-3 בקובץ MauiAiApp.Tests.csproj")]
    public void Cannot_ask_empty_question() { }

    [Fact(Skip = "ממתין לשלב 3: עדכנו CompletedStep ל-3 בקובץ MauiAiApp.Tests.csproj")]
    public void Missing_key_shows_friendly_error() { }

    [Fact(Skip = "ממתין לשלב 3: עדכנו CompletedStep ל-3 בקובץ MauiAiApp.Tests.csproj")]
    public void ClientFactory_throws_when_there_is_no_key() { }

    [Fact(Skip = "ממתין לשלב 3: עדכנו CompletedStep ל-3 בקובץ MauiAiApp.Tests.csproj")]
    public void ClientFactory_reuses_client_for_same_key() { }
}
#endif
