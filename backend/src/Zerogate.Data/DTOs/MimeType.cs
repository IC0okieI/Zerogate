namespace Zerogate.Data.DTOs;

public enum MimeType
{
    Unknown,
    Folder,
    Image,
    Video,
    Audio,
    Model,
    Textfile,
}


public static class MimeTypeExtensions
{
    public static MimeType FromExtension(string extension)
    {
        return extension.ToLower() switch
        {
            ".jpg" or ".jpeg" => MimeType.Image,
            ".png" => MimeType.Image,
            ".gif" => MimeType.Image,
            ".bmp" => MimeType.Image,
            ".tiff" or ".tif" => MimeType.Image,
            ".mp4" => MimeType.Video,
            ".mov" => MimeType.Video,
            ".avi" => MimeType.Video,
            ".mkv" => MimeType.Video,
            ".mp3" => MimeType.Audio,
            ".wav" => MimeType.Audio,
            ".flac" => MimeType.Audio,
            ".pdf" => MimeType.Textfile,
            ".doc" or ".docx" => MimeType.Textfile,
            ".xls" or ".xlsx" => MimeType.Textfile,
            ".ppt" or ".pptx" => MimeType.Textfile,
            ".txt" => MimeType.Textfile,
            ".fbx" => MimeType.Model,
            _ => MimeType.Unknown,
        };
    }
}