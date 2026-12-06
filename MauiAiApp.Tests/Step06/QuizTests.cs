#if STEP06
using MauiAiApp.Services;
using MauiAiApp.Tests.Fakes;
using MauiAiApp.ViewModels;

namespace MauiAiApp.Tests.Step06;

public class QuizTests
{
    private const string ValidJson = """
        {
          "topic": "לולאות",
          "questions": [
            {
              "question": "איזו לולאה רצה לפחות פעם אחת?",
              "options": ["for", "while", "do-while", "foreach"],
              "correctIndex": 2,
              "explanation": "do-while בודקת את התנאי בסוף."
            }
          ]
        }
        """;

    [Fact(Skip = "שלב 6 - דוגמה: מחקו את ה-Skip")]
    public void Parser_reads_valid_json()
    {
        var quiz = QuizParser.Parse(ValidJson);

        var question = Assert.Single(quiz.Questions);
        Assert.Equal("do-while", question.CorrectAnswer);
        Assert.Equal("לולאות", quiz.Topic);
    }

    [Theory(Skip = "שלב 6 - דוגמה: מחקו את ה-Skip")]
    [InlineData("")]
    [InlineData("זה לא JSON")]
    [InlineData("""{"topic":"x","questions":[]}""")]
    [InlineData("""{"topic":"x","questions":[{"question":"q","options":["a","b"],"correctIndex":5,"explanation":""}]}""")]
    public void Parser_rejects_bad_answers(string json)
    {
        Assert.Throws<FormatException>(() => QuizParser.Parse(json));
    }

    [Fact(Skip = "שלב 6 - דוגמה: מחקו את ה-Skip")]
    public void Schema_requires_all_fields()
    {
        var schema = QuizSchema.Create(3);

        var items = schema["properties"]!["questions"]!["items"]!;
        var required = items["required"]!.AsArray().Select(n => n!.GetValue<string>()).ToList();
        Assert.Equal(new[] { "question", "options", "correctIndex", "explanation" }, required);
        Assert.Equal(3, schema["properties"]!["questions"]!["minItems"]!.GetValue<int>());
    }

    [Fact(Skip = "שלב 6 - דוגמה: מחקו את ה-Skip")]
    public async Task QuizService_sends_topic_and_schema()
    {
        var ai = new FakeAiJsonService { Json = ValidJson };
        var service = new QuizService(ai);

        var quiz = await service.CreateQuizAsync("לולאות", 1);

        Assert.Contains("לולאות", ai.LastPrompt);
        Assert.NotNull(ai.LastSchema);
        Assert.Single(quiz.Questions);
    }

    [Fact(Skip = "שלב 6 - דוגמה: מחקו את ה-Skip")]
    public async Task ViewModel_fills_questions()
    {
        var vm = new QuizViewModel(new QuizService(new FakeAiJsonService { Json = ValidJson })) { Topic = "לולאות" };

        await vm.CreateAsync();

        Assert.Single(vm.Questions);
        Assert.False(vm.HasError);
    }

    [Fact(Skip = "שלב 6 - דוגמה: מחקו את ה-Skip")]
    public async Task ViewModel_shows_error_for_invalid_json()
    {
        var vm = new QuizViewModel(new QuizService(new FakeAiJsonService { Json = "oops" })) { Topic = "לולאות" };

        await vm.CreateAsync();

        Assert.Empty(vm.Questions);
        Assert.True(vm.HasError);
    }
}
#else
namespace MauiAiApp.Tests.Step06;

// גרסת "ממתין": המחלקות של השלב עדיין לא קיימות, לכן כל הבדיקות מדולגות.
public class QuizTests
{
    [Fact(Skip = "ממתין לשלב 6: עדכנו CompletedStep ל-6 בקובץ MauiAiApp.Tests.csproj")]
    public void Parser_reads_valid_json() { }

    [Fact(Skip = "ממתין לשלב 6: עדכנו CompletedStep ל-6 בקובץ MauiAiApp.Tests.csproj")]
    public void Schema_requires_all_fields() { }

    [Fact(Skip = "ממתין לשלב 6: עדכנו CompletedStep ל-6 בקובץ MauiAiApp.Tests.csproj")]
    public void QuizService_sends_topic_and_schema() { }

    [Fact(Skip = "ממתין לשלב 6: עדכנו CompletedStep ל-6 בקובץ MauiAiApp.Tests.csproj")]
    public void ViewModel_fills_questions() { }

    [Fact(Skip = "ממתין לשלב 6: עדכנו CompletedStep ל-6 בקובץ MauiAiApp.Tests.csproj")]
    public void ViewModel_shows_error_for_invalid_json() { }
}
#endif
