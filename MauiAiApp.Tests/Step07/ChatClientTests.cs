#if STEP07
using MauiAiApp.Configuration;
using MauiAiApp.Models;
using MauiAiApp.Services;
using MauiAiApp.Services.Tools;
using MauiAiApp.Tests.Fakes;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Storage;
using AppChatMessage = MauiAiApp.Models.ChatMessage;

namespace MauiAiApp.Tests.Step07;

public class ChatClientTests
{
    private static ChatClientAiService CreateService(FakeChatClientFactory factory, params AITool[] tools)
    {
        return new ChatClientAiService(factory, new AiSettings { Temperature = 0.4, SystemInstruction = "הוראה" }, tools);
    }

    [Fact(Skip = "שלב 7 - דוגמה: מחקו את ה-Skip")]
    public async Task AskAsync_returns_the_chat_client_answer()
    {
        var factory = new FakeChatClientFactory();
        factory.Client.Reply = "42";

        string answer = await CreateService(factory).AskAsync("מה התשובה?");

        Assert.Equal("42", answer);
        Assert.Equal("מה התשובה?", factory.Client.LastMessages.Single().Text);
    }

    [Fact(Skip = "שלב 7 - דוגמה: מחקו את ה-Skip")]
    public void Options_come_from_settings()
    {
        var options = CreateService(new FakeChatClientFactory()).CreateOptions();

        Assert.Equal("הוראה", options.Instructions);
        Assert.Equal(0.4f, options.Temperature);
    }

    [Fact(Skip = "שלב 7 - דוגמה: מחקו את ה-Skip")]
    public async Task Chat_history_is_mapped_to_user_and_assistant()
    {
        var factory = new FakeChatClientFactory();
        var history = new List<AppChatMessage>
        {
            new(MessageRole.User, "היי"),
            new(MessageRole.Model, "שלום"),
            new(MessageRole.User, "מה נשמע?")
        };

        await CreateService(factory).SendAsync(history, "מורה למתמטיקה");

        Assert.Equal(new[] { ChatRole.User, ChatRole.Assistant, ChatRole.User }, factory.Client.LastMessages.Select(m => m.Role));
        Assert.Equal("מורה למתמטיקה", factory.Client.LastOptions!.Instructions);
    }

    [Fact(Skip = "שלב 7 - דוגמה: מחקו את ה-Skip")]
    public async Task Streaming_returns_updates()
    {
        var factory = new FakeChatClientFactory();
        factory.Client.Reply = "אחת שתיים";
        var parts = new List<string>();

        await foreach (string part in CreateService(factory).StreamAsync("ספור"))
            parts.Add(part);

        Assert.Equal(2, parts.Count);
    }

    [Fact(Skip = "שלב 7 - דוגמה: מחקו את ה-Skip")]
    public void Tools_are_passed_to_the_model()
    {
        var tool = AIFunctionFactory.Create(SchoolTools.GetLessonTimes);

        var options = CreateService(new FakeChatClientFactory(), tool).CreateOptions();

        Assert.Contains(options.Tools!, t => t.Name == nameof(SchoolTools.GetLessonTimes));
    }

    [Theory(Skip = "שלב 7 - דוגמה: מחקו את ה-Skip")]
    [InlineData(0, "07:45-08:30")]
    [InlineData(1, "08:35-09:20")]
    public void Lesson_times_tool_calculates_times(int lesson, string expected)
    {
        Assert.Contains(expected, SchoolTools.GetLessonTimes(lesson));
    }

    [Theory(Skip = "שלב 7 - דוגמה: מחקו את ה-Skip")]
    [InlineData(AiProvider.GoogleGenAI, typeof(GeminiTextService))]
    [InlineData(AiProvider.MicrosoftExtensionsAI, typeof(ChatClientAiService))]
    public void Provider_setting_chooses_the_implementation(AiProvider provider, Type expected)
    {
        var services = new ServiceCollection();
        services.AddSingleton<ISecureStorage>(new InMemorySecureStorage());
        services.AddAiServices(s => s.Provider = provider);
        using var serviceProvider = services.BuildServiceProvider();

        var textService = serviceProvider.GetRequiredService<IAiTextService>();

        Assert.IsType(expected, textService);
    }

    [Fact(Skip = "שלב 7 - דוגמה: מחקו את ה-Skip")]
    public void One_instance_serves_all_three_interfaces()
    {
        var services = new ServiceCollection();
        services.AddSingleton<ISecureStorage>(new InMemorySecureStorage());
        services.AddAiServices(s => s.Provider = AiProvider.MicrosoftExtensionsAI);
        using var provider = services.BuildServiceProvider();

        Assert.Same(provider.GetRequiredService<IAiTextService>(), provider.GetRequiredService<IAiChatService>());
        Assert.Same(provider.GetRequiredService<IAiTextService>(), provider.GetRequiredService<IAiStreamingService>());
    }
}
#else
namespace MauiAiApp.Tests.Step07;

// גרסת "ממתין": המחלקות של השלב עדיין לא קיימות, לכן כל הבדיקות מדולגות.
public class ChatClientTests
{
    [Fact(Skip = "ממתין לשלב 7: עדכנו CompletedStep ל-7 בקובץ MauiAiApp.Tests.csproj")]
    public void AskAsync_returns_the_chat_client_answer() { }

    [Fact(Skip = "ממתין לשלב 7: עדכנו CompletedStep ל-7 בקובץ MauiAiApp.Tests.csproj")]
    public void Options_come_from_settings() { }

    [Fact(Skip = "ממתין לשלב 7: עדכנו CompletedStep ל-7 בקובץ MauiAiApp.Tests.csproj")]
    public void Chat_history_is_mapped_to_user_and_assistant() { }

    [Fact(Skip = "ממתין לשלב 7: עדכנו CompletedStep ל-7 בקובץ MauiAiApp.Tests.csproj")]
    public void Streaming_returns_updates() { }

    [Fact(Skip = "ממתין לשלב 7: עדכנו CompletedStep ל-7 בקובץ MauiAiApp.Tests.csproj")]
    public void Tools_are_passed_to_the_model() { }

    [Fact(Skip = "ממתין לשלב 7: עדכנו CompletedStep ל-7 בקובץ MauiAiApp.Tests.csproj")]
    public void Lesson_times_tool_calculates_times() { }

    [Fact(Skip = "ממתין לשלב 7: עדכנו CompletedStep ל-7 בקובץ MauiAiApp.Tests.csproj")]
    public void Provider_setting_chooses_the_implementation() { }

    [Fact(Skip = "ממתין לשלב 7: עדכנו CompletedStep ל-7 בקובץ MauiAiApp.Tests.csproj")]
    public void One_instance_serves_all_three_interfaces() { }
}
#endif
