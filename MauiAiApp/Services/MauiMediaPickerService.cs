using MauiAiApp.Models;

namespace MauiAiApp.Services;

public class MauiMediaPickerService : IMediaPickerService
{
    public async Task<MediaAttachment?> PickPhotoAsync()
    {
        FileResult? file = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "בחרו תמונה של אתר תיירות או שלט",
            FileTypes = FilePickerFileType.Images
        });

        return await ReadFileAsync(file, "image/jpeg");
    }

    public async Task<MediaAttachment?> PickAudioOrVideoAsync()
    {
        FileResult? file = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "בחרו קובץ שמע (MP3/WAV) או וידאו (MP4)"
        });

        return await ReadFileAsync(file, "application/octet-stream");
    }

    private static async Task<MediaAttachment?> ReadFileAsync(FileResult? file, string fallbackMime)
    {
        if (file is null)
            return null;

        await using var stream = await file.OpenReadAsync();
        using var memory = new MemoryStream();
        await stream.CopyToAsync(memory);

        string mime = string.IsNullOrWhiteSpace(file.ContentType)
            ? GuessMimeType(file.FileName, fallbackMime)
            : file.ContentType;

        return new MediaAttachment(file.FileName, mime, memory.ToArray());
    }

    public static string GuessMimeType(string fileName, string fallback = "application/octet-stream")
    {
        return Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            ".mp3" => "audio/mpeg",
            ".wav" => "audio/wav",
            ".m4a" => "audio/mp4",
            ".mp4" => "video/mp4",
            _ => fallback
        };
    }
}
