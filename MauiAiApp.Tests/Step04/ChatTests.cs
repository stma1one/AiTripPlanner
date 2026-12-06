#if STEP04
using MauiAiApp.Models;
using MauiAiApp.Services;
using MauiAiApp.Tests.Fakes;
using MauiAiApp.ViewModels;

namespace MauiAiApp.Tests.Step04;

public class ChatTests
{
    [Fact(Skip = "שלב 4 - דוגמה: מחקו את ה-Skip")]
    public void Mapper_uses_gemini_roles()
    {
        var history = new[]
        {
            new ChatMessage(MessageRole.User, "היי"),
            new ChatMessage(MessageRole.Model, "שלום!")
        };

        var contents = ChatContentMapper.ToContents(history, maxMessages: 10);

        Assert.Equal("user", contents[0].Role);
        Assert.Equal("model", contents[1].Role);
        Assert.Equal("שלום!", contents[1].Parts![0].Text);
    }

    [Fact(Skip = "שלב 4 - דוגמה: מחקו את ה-Skip")]
    public void Mapper_keeps_only_the_last_messages()
    {
        var history = Enumerable.Range(1, 5)
            .Select(i => new ChatMessage(MessageRole.User, $"הודעה {i}"));

        var contents = ChatContentMapper.ToContents(history, maxMessages: 2);

        Assert.Equal(2, contents.Count);
        Assert.Equal("הודעה 5", contents[1].Parts![0].Text);
    }

    [Fact(Skip = "שלב 4 - דוגמה: מחקו את ה-Skip")]
    public void Mapper_skips_empty_messages()
    {
        var history = new[] { new ChatMessage(MessageRole.User, "  "), new ChatMessage(MessageRole.User, "כן") };

        Assert.Single(ChatContentMapper.ToContents(history, 10));
    }

    [Fact(Skip = "שלב 4 - דוגמה: מחקו את ה-Skip")]
    public async Task SendAsync_adds_user_and_model_messages()
    {
        var ai = new FakeAiChatService { Reply = "בטח!" };
        var vm = new ChatViewModel(ai) { Draft = "תעזור לי?" };

        await vm.SendAsync();

        Assert.Equal(2, vm.Messages.Count);
        Assert.True(vm.Messages[0].IsUser);
        Assert.Equal("בטח!", vm.Messages[1].Text);
        Assert.Equal(string.Empty, vm.Draft);
    }

    [Fact(Skip = "שלב 4 - דוגמה: מחקו את ה-Skip")]
    public async Task Whole_history_is_sent_every_time()
    {
        var ai = new FakeAiChatService();
        var vm = new ChatViewModel(ai) { Draft = "ראשונה" };
        await vm.SendAsync();
        vm.Draft = "שנייה";

        await vm.SendAsync();

        Assert.Equal(3, ai.Calls[1].Count); // משתמש, מודל, משתמש
    }

    [Fact(Skip = "שלב 4 - דוגמה: מחקו את ה-Skip")]
    public async Task Error_keeps_user_message_and_shows_error()
    {
        var ai = new FakeAiChatService { ExceptionToThrow = new HttpRequestException() };
        var vm = new ChatViewModel(ai) { Draft = "שלום" };

        await vm.SendAsync();

        Assert.Single(vm.Messages);
        Assert.True(vm.HasError);
    }

    [Fact(Skip = "שלב 4 - דוגמה: מחקו את ה-Skip")]
    public async Task Clear_empties_the_conversation()
    {
        var vm = new ChatViewModel(new FakeAiChatService()) { Draft = "שלום" };
        await vm.SendAsync();

        vm.Clear();

        Assert.Empty(vm.Messages);
    }
}
#else
namespace MauiAiApp.Tests.Step04;

// גרסת "ממתין": המחלקות של השלב עדיין לא קיימות, לכן כל הבדיקות מדולגות.
public class ChatTests
{
    [Fact(Skip = "ממתין לשלב 4: עדכנו CompletedStep ל-4 בקובץ MauiAiApp.Tests.csproj")]
    public void Mapper_uses_gemini_roles() { }

    [Fact(Skip = "ממתין לשלב 4: עדכנו CompletedStep ל-4 בקובץ MauiAiApp.Tests.csproj")]
    public void Mapper_keeps_only_the_last_messages() { }

    [Fact(Skip = "ממתין לשלב 4: עדכנו CompletedStep ל-4 בקובץ MauiAiApp.Tests.csproj")]
    public void Mapper_skips_empty_messages() { }

    [Fact(Skip = "ממתין לשלב 4: עדכנו CompletedStep ל-4 בקובץ MauiAiApp.Tests.csproj")]
    public void SendAsync_adds_user_and_model_messages() { }

    [Fact(Skip = "ממתין לשלב 4: עדכנו CompletedStep ל-4 בקובץ MauiAiApp.Tests.csproj")]
    public void Whole_history_is_sent_every_time() { }

    [Fact(Skip = "ממתין לשלב 4: עדכנו CompletedStep ל-4 בקובץ MauiAiApp.Tests.csproj")]
    public void Error_keeps_user_message_and_shows_error() { }

    [Fact(Skip = "ממתין לשלב 4: עדכנו CompletedStep ל-4 בקובץ MauiAiApp.Tests.csproj")]
    public void Clear_empties_the_conversation() { }
}
#endif
