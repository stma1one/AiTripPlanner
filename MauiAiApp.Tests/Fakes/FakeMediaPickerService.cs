using MauiAiApp.Models;
using MauiAiApp.Services;

namespace MauiAiApp.Tests.Fakes;

public class FakeMediaPickerService : IMediaPickerService
{
    public MediaAttachment? PhotoToReturn { get; set; } = new("eiffel.jpg", "image/jpeg", new byte[] { 1, 2, 3 });
    public MediaAttachment? AudioVideoToReturn { get; set; } = new("guide.mp3", "audio/mpeg", new byte[] { 4, 5, 6 });

    public Task<MediaAttachment?> PickPhotoAsync() => Task.FromResult(PhotoToReturn);
    public Task<MediaAttachment?> PickAudioOrVideoAsync() => Task.FromResult(AudioVideoToReturn);
}
