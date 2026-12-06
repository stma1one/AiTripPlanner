#if TASK05
using MauiAiApp.Tests.Fakes;
using MauiAiApp.ViewModels;

namespace MauiAiApp.Tests.Step05;

/// <summary>משימת יישום שלב 5: מונה מילים חי + ניקוי. פרטים במדריך Step-05.</summary>
public class StreamingTaskTests
{
    [Fact(Skip = "שלב 5 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    public async Task WordCount_counts_words_in_answer()
    {
        var ai = new FakeAiStreamingService { Chunks = new() { "אחת שתיים ", "שלוש" } };
        var vm = new StreamViewModel(ai) { Prompt = "ספור" };

        await vm.StartAsync();

        Assert.Equal(3, vm.WordCount);
    }

    [Fact(Skip = "שלב 5 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    public async Task WordCount_raises_PropertyChanged_while_streaming()
    {
        var vm = new StreamViewModel(new FakeAiStreamingService()) { Prompt = "שלום" };
        int changes = 0;
        vm.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(StreamViewModel.WordCount)) changes++; };

        await vm.StartAsync();

        Assert.True(changes >= 2);
    }

    [Fact(Skip = "שלב 5 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    public async Task ClearCommand_resets_the_screen()
    {
        var vm = new StreamViewModel(new FakeAiStreamingService()) { Prompt = "שלום" };
        await vm.StartAsync();
        Assert.True(vm.ClearCommand.CanExecute(null));

        vm.ClearCommand.Execute(null);

        Assert.Equal(string.Empty, vm.Answer);
        Assert.Equal(0, vm.WordCount);
        Assert.Equal(0, vm.ChunkCount);
        Assert.False(vm.ClearCommand.CanExecute(null));
    }
}
#else
namespace MauiAiApp.Tests.Step05;

// גרסת "ממתין": המחלקות של השלב עדיין לא קיימות, לכן כל הבדיקות מדולגות.
public class StreamingTaskTests
{
    [Fact(Skip = "ממתין למשימת שלב 5: הוסיפו 5 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void WordCount_counts_words_in_answer() { }

    [Fact(Skip = "ממתין למשימת שלב 5: הוסיפו 5 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void WordCount_raises_PropertyChanged_while_streaming() { }

    [Fact(Skip = "ממתין למשימת שלב 5: הוסיפו 5 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void ClearCommand_resets_the_screen() { }
}
#endif
