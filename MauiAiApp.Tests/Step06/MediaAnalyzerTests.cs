using MauiAiApp.Services;
using MauiAiApp.Tests.Fakes;
using MauiAiApp.ViewModels;

namespace MauiAiApp.Tests.Step06;

public class MediaAnalyzerTests
{
    [Theory]
    [InlineData("photo.jpg", "image/jpeg")]
    [InlineData("sign.png", "image/png")]
    [InlineData("voice.mp3", "audio/mpeg")]
    [InlineData("clip.mp4", "video/mp4")]
    public void GuessMimeType_MapsCommonExtensionsCorrectly(string fileName, string expectedMime)
    {
        Assert.Equal(expectedMime, MauiMediaPickerService.GuessMimeType(fileName));
    }

    [Fact]
    public void LandmarkScannerViewModel_WithoutMedia_CannotAnalyze()
    {
        var vm = new LandmarkScannerViewModel(new FakeAiMediaService(), new FakeMediaPickerService());

        Assert.False(vm.AnalyzeCommand.CanExecute(null));
    }

    [Fact]
    public async Task LandmarkScannerViewModel_PickAndAnalyze_ReturnsAnalysisResult()
    {
        var fakeMedia = new FakeAiMediaService();
        var fakePicker = new FakeMediaPickerService();
        var vm = new LandmarkScannerViewModel(fakeMedia, fakePicker);

        await vm.PickPhotoAsync();
        Assert.True(vm.AnalyzeCommand.CanExecute(null));

        await vm.AnalyzeAsync();

        Assert.Equal("eiffel.jpg", fakeMedia.LastMedia?.FileName);
        Assert.Contains("אייפל", vm.AnalysisResult);
        Assert.False(vm.IsLoading);
        Assert.False(vm.HasError);
    }
}
