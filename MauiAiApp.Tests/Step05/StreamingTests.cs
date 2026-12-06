#if STEP05
using MauiAiApp.Tests.Fakes;
using MauiAiApp.ViewModels;

namespace MauiAiApp.Tests.Step05;

public class StreamingTests
{
    [Fact(Skip = "שלב 5 - דוגמה: מחקו את ה-Skip")]
    public async Task Chunks_are_joined_into_the_answer()
    {
        var vm = new StreamViewModel(new FakeAiStreamingService()) { Prompt = "תגיד שלום" };

        await vm.StartAsync();

        Assert.Equal("שלום עולם!", vm.Answer);
        Assert.Equal(3, vm.ChunkCount);
    }

    [Fact(Skip = "שלב 5 - דוגמה: מחקו את ה-Skip")]
    public async Task Answer_changes_after_every_chunk()
    {
        var vm = new StreamViewModel(new FakeAiStreamingService()) { Prompt = "תגיד שלום" };
        int answerChanges = 0;
        vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(StreamViewModel.Answer) && vm.Answer.Length > 0)
                answerChanges++;
        };

        await vm.StartAsync();

        Assert.Equal(3, answerChanges);
    }

    [Fact(Skip = "שלב 5 - דוגמה: מחקו את ה-Skip")]
    public async Task Stop_cancels_the_stream()
    {
        var ai = new FakeAiStreamingService { PauseAfter = 1 };
        var vm = new StreamViewModel(ai) { Prompt = "סיפור ארוך" };

        Task running = vm.StartAsync();
        Assert.True(vm.StopCommand.CanExecute(null));
        vm.Stop();
        await running;

        Assert.Equal("שלום ", vm.Answer);
        Assert.Contains("הופסק", vm.ErrorMessage);
        Assert.False(vm.IsLoading);
    }

    [Fact(Skip = "שלב 5 - דוגמה: מחקו את ה-Skip")]
    public void Stop_is_disabled_when_not_streaming()
    {
        var vm = new StreamViewModel(new FakeAiStreamingService());

        Assert.False(vm.StopCommand.CanExecute(null));
    }

    [Fact(Skip = "שלב 5 - דוגמה: מחקו את ה-Skip")]
    public async Task Errors_are_shown()
    {
        var ai = new FakeAiStreamingService { ExceptionToThrow = new HttpRequestException() };
        var vm = new StreamViewModel(ai) { Prompt = "שאלה" };

        await vm.StartAsync();

        Assert.True(vm.HasError);
    }
}
#else
namespace MauiAiApp.Tests.Step05;

// גרסת "ממתין": המחלקות של השלב עדיין לא קיימות, לכן כל הבדיקות מדולגות.
public class StreamingTests
{
    [Fact(Skip = "ממתין לשלב 5: עדכנו CompletedStep ל-5 בקובץ MauiAiApp.Tests.csproj")]
    public void Chunks_are_joined_into_the_answer() { }

    [Fact(Skip = "ממתין לשלב 5: עדכנו CompletedStep ל-5 בקובץ MauiAiApp.Tests.csproj")]
    public void Answer_changes_after_every_chunk() { }

    [Fact(Skip = "ממתין לשלב 5: עדכנו CompletedStep ל-5 בקובץ MauiAiApp.Tests.csproj")]
    public void Stop_cancels_the_stream() { }

    [Fact(Skip = "ממתין לשלב 5: עדכנו CompletedStep ל-5 בקובץ MauiAiApp.Tests.csproj")]
    public void Stop_is_disabled_when_not_streaming() { }

    [Fact(Skip = "ממתין לשלב 5: עדכנו CompletedStep ל-5 בקובץ MauiAiApp.Tests.csproj")]
    public void Errors_are_shown() { }
}
#endif
