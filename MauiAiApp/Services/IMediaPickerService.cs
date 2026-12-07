using MauiAiApp.Models;

namespace MauiAiApp.Services;

public interface IMediaPickerService
{
    Task<MediaAttachment?> PickPhotoAsync();
    Task<MediaAttachment?> PickAudioOrVideoAsync();
}
