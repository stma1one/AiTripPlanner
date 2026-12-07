#if STEP06
using MauiAiApp.Models;
using MauiAiApp.Services;
using MauiAiApp.ViewModels;

namespace MauiAiApp.Tests.Step06;

internal sealed class FakeAiMediaService : IAiMediaService
{
    public string NextAnalysis { get; set; } = "זהו מגדל אייפל בפריז, שנבנה בשנת 1889.";
    public MediaAttachment? LastMedia { get; private set; }

    public Task<string> AnalyzeMediaAsync(
        string prompt,
        MediaAttachment media,
        CancellationToken cancellationToken = default)
    {
        LastMedia = media;
        return Task.FromResult(NextAnalysis);
    }
}

internal sealed class FakeMediaPickerService : IMediaPickerService
{
    public MediaAttachment? PhotoToReturn { get; set; } = new("eiffel.jpg", "image/jpeg", new byte[] { 1, 2, 3 });
    public MediaAttachment? AudioVideoToReturn { get; set; } = new("guide.mp3", "audio/mpeg", new byte[] { 4, 5, 6 });

    public Task<MediaAttachment?> PickPhotoAsync() => Task.FromResult(PhotoToReturn);
    public Task<MediaAttachment?> PickAudioOrVideoAsync() => Task.FromResult(AudioVideoToReturn);
}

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
#else
namespace MauiAiApp.Tests.Step06;

public class MediaAnalyzerTests
{
    private const string Reason = "ממתין לשלב 6: עדכנו CompletedStep ל-6 בקובץ MauiAiApp.Tests.csproj";

    [Fact(Skip = Reason)] public void GuessMimeType_MapsCommonExtensionsCorrectly() { }
    [Fact(Skip = Reason)] public void LandmarkScannerViewModel_WithoutMedia_CannotAnalyze() { }
    [Fact(Skip = Reason)] public void LandmarkScannerViewModel_PickAndAnalyze_ReturnsAnalysisResult() { }
}
#endif
