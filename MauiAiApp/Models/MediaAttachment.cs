namespace MauiAiApp.Models;

/// <summary>
/// קובץ מדיה (תמונה, קול או וידאו) שנשלח לניתוח מולטימודאלי ב-IChatClient דרך DataContent.
/// </summary>
public class MediaAttachment
{
    public MediaAttachment(string fileName, string mimeType, byte[] bytes)
    {
        FileName = fileName;
        MimeType = mimeType;
        Bytes = bytes;
    }

    public string FileName { get; }
    public string MimeType { get; }
    public byte[] Bytes { get; }
}
