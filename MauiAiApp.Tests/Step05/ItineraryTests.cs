#if STEP05
using System.Text.Json;
using MauiAiApp.Services;
using MauiAiApp.ViewModels;

namespace MauiAiApp.Tests.Step05;

internal sealed class FakeAiJsonService : IAiJsonService
{
    public string NextJson { get; set; } = """
    {
      "destination": "רומא",
      "activities": [
        { "time": "09:00", "place": "הקולוסיאום", "description": "סיור בוקר באמפיתיאטרון העתיק.", "estimatedCostUsd": 25 },
        { "time": "13:00", "place": "טרסטוורה", "description": "ארוחת צהריים איטלקית אותנטית.", "estimatedCostUsd": 20 }
      ]
    }
    """;

    public Task<string> GetJsonAsync(
        string prompt,
        JsonElement schema,
        string schemaName = "response",
        CancellationToken cancellationToken = default) => Task.FromResult(NextJson);
}

public class ItineraryTests
{
    [Fact]
    public void ItineraryParser_WithValidJson_ReturnsStructuredActivities()
    {
        var fake = new FakeAiJsonService();

        var itinerary = ItineraryParser.Parse(fake.NextJson);

        Assert.Equal("רומא", itinerary.Destination);
        Assert.Equal(2, itinerary.Activities.Count);
        Assert.Equal("09:00", itinerary.Activities[0].Time);
        Assert.Contains("הקולוסיאום", itinerary.Activities[0].SummaryLine);
    }

    [Fact]
    public void ItineraryParser_WithInvalidJson_ThrowsFormatException()
    {
        Assert.Throws<FormatException>(() => ItineraryParser.Parse("{not-valid-json"));
    }

    [Fact]
    public async Task ItineraryViewModel_GenerateAsync_PopulatesActivities()
    {
        var vm = new ItineraryViewModel(new FakeAiJsonService()) { Destination = "רומא" };

        await vm.GenerateAsync();

        Assert.Equal(2, vm.Activities.Count);
        Assert.Contains("רומא", vm.ItineraryTitle);
        Assert.False(vm.HasError);
        Assert.False(vm.IsLoading);
    }

    [Fact]
    public async Task ItineraryViewModel_WhenJsonBroken_ShowsFriendlyError()
    {
        var fake = new FakeAiJsonService { NextJson = "not json" };
        var vm = new ItineraryViewModel(fake) { Destination = "פריז" };

        await vm.GenerateAsync();

        Assert.True(vm.HasError);
        Assert.Empty(vm.Activities);
        Assert.False(vm.IsLoading);
    }
}
#else
namespace MauiAiApp.Tests.Step05;

public class ItineraryTests
{
    private const string Reason = "ממתין לשלב 5: עדכנו CompletedStep ל-5 בקובץ MauiAiApp.Tests.csproj";

    [Fact(Skip = Reason)] public void ItineraryParser_WithValidJson_ReturnsStructuredActivities() { }
    [Fact(Skip = Reason)] public void ItineraryParser_WithInvalidJson_ThrowsFormatException() { }
    [Fact(Skip = Reason)] public void ItineraryViewModel_GenerateAsync_PopulatesActivities() { }
    [Fact(Skip = Reason)] public void ItineraryViewModel_WhenJsonBroken_ShowsFriendlyError() { }
}
#endif
