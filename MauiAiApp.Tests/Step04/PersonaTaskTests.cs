#if TASK04
using MauiAiApp.Models;
using MauiAiApp.Services;
using MauiAiApp.Tests.Fakes;
using MauiAiApp.ViewModels;

namespace MauiAiApp.Tests.Step04;

/// <summary>משימת יישום שלב 4: בחירת "דמות" (Persona) לצ'אט. פרטים במדריך Step-04.</summary>
public class PersonaTaskTests
{
    [Fact(Skip = "שלב 4 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    public void Catalog_has_at_least_three_personas_with_unique_names()
    {
        Assert.True(PersonaCatalog.All.Count >= 3);
        Assert.Equal(PersonaCatalog.All.Count, PersonaCatalog.All.Select(p => p.Name).Distinct().Count());
        Assert.All(PersonaCatalog.All, p => Assert.False(string.IsNullOrWhiteSpace(p.SystemInstruction)));
    }

    [Fact(Skip = "שלב 4 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    public void ViewModel_starts_with_first_persona_selected()
    {
        var vm = new ChatViewModel(new FakeAiChatService());

        Assert.Equal(PersonaCatalog.All.Count, vm.Personas.Count);
        Assert.Same(PersonaCatalog.All[0], vm.SelectedPersona);
    }

    [Fact(Skip = "שלב 4 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    public async Task Selected_persona_instruction_is_sent()
    {
        var ai = new FakeAiChatService();
        var vm = new ChatViewModel(ai);
        Persona second = vm.Personas[1];
        vm.SelectedPersona = second;
        vm.Draft = "שלום";

        await vm.SendAsync();

        Assert.Equal(second.SystemInstruction, ai.LastSystemInstruction);
    }

    [Fact(Skip = "שלב 4 - משימת יישום: מחקו את ה-Skip אחרי שכתבתם את הקוד")]
    public async Task Changing_persona_clears_the_conversation()
    {
        var vm = new ChatViewModel(new FakeAiChatService()) { Draft = "שלום" };
        await vm.SendAsync();

        vm.SelectedPersona = vm.Personas[1];

        Assert.Empty(vm.Messages);
    }
}
#else
namespace MauiAiApp.Tests.Step04;

// גרסת "ממתין": המחלקות של השלב עדיין לא קיימות, לכן כל הבדיקות מדולגות.
public class PersonaTaskTests
{
    [Fact(Skip = "ממתין למשימת שלב 4: הוסיפו 4 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void Catalog_has_at_least_three_personas_with_unique_names() { }

    [Fact(Skip = "ממתין למשימת שלב 4: הוסיפו 4 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void ViewModel_starts_with_first_persona_selected() { }

    [Fact(Skip = "ממתין למשימת שלב 4: הוסיפו 4 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void Selected_persona_instruction_is_sent() { }

    [Fact(Skip = "ממתין למשימת שלב 4: הוסיפו 4 ל-TaskSteps בקובץ MauiAiApp.Tests.csproj")]
    public void Changing_persona_clears_the_conversation() { }
}
#endif
