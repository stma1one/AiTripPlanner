#if TASK03
using MauiAiApp.Services;
using MauiAiApp.Tests.Fakes;
using MauiAiApp.ViewModels;

namespace MauiAiApp.Tests.Step03;

/// <summary>משימת יישום שלב 3: מסך מתרגם (TranslatorViewModel). פרטים במדריך Step-03.</summary>
public class TranslatorTaskTests
{
    [Fact(Skip = "שלב 3 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    public void Default_target_language_is_English()
    {
        var vm = new TranslatorViewModel(new FakeAiTextService());

        Assert.Equal("אנגלית", vm.TargetLanguage);
    }

    [Fact(Skip = "שלב 3 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    public async Task TranslateAsync_sends_text_and_language_in_the_prompt()
    {
        var ai = new FakeAiTextService { Reply = "Hello" };
        var vm = new TranslatorViewModel(ai) { SourceText = "שלום", TargetLanguage = "צרפתית" };

        await vm.TranslateAsync();

        string prompt = Assert.Single(ai.Prompts);
        Assert.Contains("שלום", prompt);
        Assert.Contains("צרפתית", prompt);
        Assert.Equal("Hello", vm.TranslatedText);
    }

    [Fact(Skip = "שלב 3 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    public async Task Empty_text_is_not_sent()
    {
        var ai = new FakeAiTextService();
        var vm = new TranslatorViewModel(ai) { SourceText = "" };

        await vm.TranslateAsync();

        Assert.Empty(ai.Prompts);
        Assert.False(vm.TranslateCommand.CanExecute(null));
    }

    [Fact(Skip = "שלב 3 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    public async Task Errors_are_shown_with_AiErrors()
    {
        var ai = new FakeAiTextService { ExceptionToThrow = new MissingApiKeyException() };
        var vm = new TranslatorViewModel(ai) { SourceText = "שלום" };

        await vm.TranslateAsync();

        Assert.Equal(AiErrors.ToFriendlyMessage(new MissingApiKeyException()), vm.ErrorMessage);
        Assert.False(vm.IsLoading);
    }
}
#else
namespace MauiAiApp.Tests.Step03;

// גרסת "ממתין": המחלקות של השלב עדיין לא קיימות, לכן כל הבדיקות מדולגות.
public class TranslatorTaskTests
{
    [Fact(Skip = "ממתין למשימת שלב 3: הוסיפו 3 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void Default_target_language_is_English() { }

    [Fact(Skip = "ממתין למשימת שלב 3: הוסיפו 3 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void TranslateAsync_sends_text_and_language_in_the_prompt() { }

    [Fact(Skip = "ממתין למשימת שלב 3: הוסיפו 3 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void Empty_text_is_not_sent() { }

    [Fact(Skip = "ממתין למשימת שלב 3: הוסיפו 3 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void Errors_are_shown_with_AiErrors() { }
}
#endif
