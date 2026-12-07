#if STEP04
using MauiAiApp.Models;
using MauiAiApp.Services;
using MauiAiApp.ViewModels;
using AiChatRole = Microsoft.Extensions.AI.ChatRole;

namespace MauiAiApp.Tests.Step04;

internal sealed class FakeAiChatService : IAiChatService
{
    public string NextReply { get; set; } = "150 EUR הם 600 ₪.";
    public List<IReadOnlyList<ChatMessage>> SentHistories { get; } = new();

    public Task<string> SendAsync(
        IReadOnlyList<ChatMessage> history,
        string? systemInstruction = null,
        CancellationToken cancellationToken = default)
    {
        SentHistories.Add(history.ToList());
        return Task.FromResult(NextReply);
    }
}

public class TripChatAndToolsTests
{
    [Fact]
    public void ChatClientMessageMapper_MapsRolesAndRespectsMaxMessages()
    {
        var history = new List<ChatMessage>
        {
            new(MessageRole.User, "הודעה 1"),
            new(MessageRole.Model, "תשובה 1"),
            new(MessageRole.User, "הודעה 2")
        };

        var mapped = ChatClientMessageMapper.ToChatMessages(history, maxMessages: 2);

        Assert.Equal(2, mapped.Count);
        Assert.Equal(AiChatRole.Assistant, mapped[0].Role);
        Assert.Equal(AiChatRole.User, mapped[1].Role);
    }

    [Fact]
    public void TravelTools_ConvertToShekels_CalculatesExpectedIls()
    {
        var tools = new TravelTools();

        string result = tools.ConvertToShekels(100, "EUR");

        Assert.Contains("400", result);
        Assert.Contains("₪", result);
    }

    [Fact]
    public void TravelTools_CalculateTripBudget_ComputesTotal()
    {
        var tools = new TravelTools();

        double total = tools.CalculateTripBudget(days: 5, dailyBudgetPerPersonIls: 400, travelers: 2);

        Assert.Equal(4000, total);
    }

    [Fact]
    public async Task TripChatViewModel_SendAsync_AddsUserAndModelMessages()
    {
        var fake = new FakeAiChatService { NextReply = "רומא נפלאה באביב!" };
        var vm = new TripChatViewModel(fake) { Draft = "מתי לטוס לרומא?" };

        await vm.SendAsync();

        Assert.Equal(2, vm.Messages.Count);
        Assert.Equal(MessageRole.User, vm.Messages[0].Role);
        Assert.Equal(MessageRole.Model, vm.Messages[1].Role);
        Assert.Equal("רומא נפלאה באביב!", vm.Messages[1].Text);
        Assert.Single(fake.SentHistories);
    }

    [Fact]
    public void TripChatViewModel_Clear_EmptiesMessages()
    {
        var vm = new TripChatViewModel(new FakeAiChatService());
        vm.Messages.Add(new ChatMessage(MessageRole.User, "שלום"));

        vm.Clear();

        Assert.Empty(vm.Messages);
    }
}
#else
namespace MauiAiApp.Tests.Step04;

public class TripChatAndToolsTests
{
    private const string Reason = "ממתין לשלב 4: עדכנו CompletedStep ל-4 בקובץ MauiAiApp.Tests.csproj";

    [Fact(Skip = Reason)] public void ChatClientMessageMapper_MapsRolesAndRespectsMaxMessages() { }
    [Fact(Skip = Reason)] public void TravelTools_ConvertToShekels_CalculatesExpectedIls() { }
    [Fact(Skip = Reason)] public void TravelTools_CalculateTripBudget_ComputesTotal() { }
    [Fact(Skip = Reason)] public void TripChatViewModel_SendAsync_AddsUserAndModelMessages() { }
    [Fact(Skip = Reason)] public void TripChatViewModel_Clear_EmptiesMessages() { }
}
#endif
