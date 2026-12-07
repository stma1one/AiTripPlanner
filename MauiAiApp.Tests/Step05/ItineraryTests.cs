using MauiAiApp.Services;
using MauiAiApp.Tests.Fakes;
using MauiAiApp.ViewModels;

namespace MauiAiApp.Tests.Step05;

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
