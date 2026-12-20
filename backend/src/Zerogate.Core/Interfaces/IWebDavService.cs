using WebDAVClient.Model;

namespace Zerogate.Core.Interfaces;

public interface IWebDavService
{
    Task<Item?> EntityExistsAsync(string path);
    Task<bool> DeleteEntityAsync(string fullPath, bool isDirectory);
    Task<Item?> CreateDirectoryAsync(string path, string folderName);
    Task<bool> MoveEntityAsync(string sourcePath, string destinationPath, bool isDirectory);
    Task<Item[]> ListDirectoryAsync(string path);
}
