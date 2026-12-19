namespace Zerogate.Core.Interfaces;

public interface IS3Service
{
    Task<string?> GetPresignedDownloadUrlAsync(string path);
    Task<string?> GetPresignedUploadUrlAsync(string path);
    Task<string?> GetPresignedStreamUrlAsync(string path);
}