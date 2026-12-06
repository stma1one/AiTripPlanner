#if TASK06
using MauiAiApp.Services;
using MauiAiApp.Tests.Fakes;
using MauiAiApp.ViewModels;

namespace MauiAiApp.Tests.Step06;

/// <summary>משימת יישום שלב 6: כרטיסיות לימוד (Flashcards) בפלט מובנה. פרטים במדריך Step-06.</summary>
public class FlashcardsTaskTests
{
    private const string ValidJson = """
        {"cards":[{"term":"Class","definition":"תבנית ליצירת אובייקטים"},{"term":"Object","definition":"מופע של מחלקה"}]}
        """;

    [Fact(Skip = "שלב 6 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    public void Parser_reads_cards()
    {
        var cards = FlashcardParser.Parse(ValidJson);

        Assert.Equal(2, cards.Count);
        Assert.Equal("Class", cards[0].Term);
    }

    [Theory(Skip = "שלב 6 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    [InlineData("not json")]
    [InlineData("""{"cards":[]}""")]
    [InlineData("""{"cards":[{"term":"","definition":"x"}]}""")]
    public void Parser_rejects_bad_json(string json)
    {
        Assert.Throws<FormatException>(() => FlashcardParser.Parse(json));
    }

    [Fact(Skip = "שלב 6 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    public void Schema_requires_term_and_definition()
    {
        var schema = FlashcardSchema.Create(5);

        var required = schema["properties"]!["cards"]!["items"]!["required"]!.AsArray()
            .Select(n => n!.GetValue<string>());
        Assert.Equal(new[] { "term", "definition" }, required);
    }

    [Fact(Skip = "שלב 6 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    public async Task ViewModel_creates_cards_from_topic()
    {
        var ai = new FakeAiJsonService { Json = ValidJson };
        var vm = new FlashcardsViewModel(new FlashcardService(ai)) { Topic = "OOP" };

        await vm.CreateAsync();

        Assert.Equal(2, vm.Cards.Count);
        Assert.Contains("OOP", ai.LastPrompt);
    }
}
#else
namespace MauiAiApp.Tests.Step06;

// גרסת "ממתין": המחלקות של השלב עדיין לא קיימות, לכן כל הבדיקות מדולגות.
public class FlashcardsTaskTests
{
    [Fact(Skip = "ממתין למשימת שלב 6: הוסיפו 6 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void Parser_reads_cards() { }

    [Fact(Skip = "ממתין למשימת שלב 6: הוסיפו 6 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void Schema_requires_term_and_definition() { }

    [Fact(Skip = "ממתין למשימת שלב 6: הוסיפו 6 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void ViewModel_creates_cards_from_topic() { }
}
#endif
