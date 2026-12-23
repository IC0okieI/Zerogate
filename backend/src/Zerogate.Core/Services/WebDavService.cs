using System.Net;
using Microsoft.Extensions.Logging;
using WebDAVClient;
using WebDAVClient.Model;
using Zerogate.Core.Interfaces;
using Zerogate.Core.Settings;

namespace Zerogate.Core.Services
{
    public class WebDavService : IWebDavService
    {
        private readonly ILogger<WebDavService> _logger;
        private readonly WebDAVSettings _settings;
        private Client? _client;

        public WebDavService(
            ILogger<WebDavService> logger,
            WebDAVSettings settings)
        {
            _logger = logger;
            _settings = settings;
            
            if (_settings.Enabled)
            {
                _client = new Client(new NetworkCredential { UserName = _settings.Username , Password = _settings.Password});
                _client.Server = _settings.Url;
                _client.BasePath = _settings.BasePath;
            }
            else
            {
                _logger.LogWarning("WebDAV service is disabled in settings.");
            }
        }


        public async Task<Item?> EntityExistsAsync(string path)
        {
            if (!_settings.Enabled)
            {
                _logger.LogWarning("WebDAV service is disabled. Cannot check if entity exists.");
                return null;
            }

            var fullPath = $"{path}";

            _logger.LogInformation($"Checking if entity exists at path: {fullPath}");

            try
            {
                // is entity a file?
                var propResult = await _client!.GetFile(fullPath);
                _logger.LogInformation($"Item: {propResult.IsCollection}");
                return propResult;
            }
            catch
            {
                _logger.LogWarning($"Entity at path {fullPath} does not exist as a file. Checking if it exists as a folder.");

                try
                {
                    // is entity a folder?
                    var propResult = await _client!.GetFolder(fullPath);
                    _logger.LogInformation($"Item: {propResult.IsCollection}");
                    return propResult;
                }
                catch
                {
                    _logger.LogWarning($"Entity at path {fullPath} does not exist as a folder either.");
                    return null;
                }
            }
        }


        public async Task<bool> DeleteEntityAsync(string fullPath, bool isDirectory)
        {
            if (!_settings.Enabled)
            {
                _logger.LogWarning("WebDAV service is disabled. Cannot check if entity exists.");
                return false;
            }

            try
            {
                _logger.LogInformation($"Deleting entity at path: {fullPath}");
                if (isDirectory) await _client!.DeleteFolder(fullPath);
                else await _client!.DeleteFile(fullPath);
                
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting entity at path: {fullPath}");
                return false;
            }
        }


        public async Task<Item?> CreateDirectoryAsync(string path, string folderName)
        {
            if (!_settings.Enabled)
            {
                _logger.LogWarning("WebDAV service is disabled. Cannot check if entity exists.");
                return null;
            }

            // check if folder was already created before
            try
            {
                var alreadyCreated = await _client.GetFolder($"{path}/{folderName}");
                if (alreadyCreated != null) return alreadyCreated;
            }
            catch {}

            try
            {
                _logger.LogInformation($"Creating directory at path: {path}");
                bool res = await _client!.CreateDir(path, folderName);
                if (!res)
                {
                    _logger.LogError($"Failed to create directory at path: {path}");
                    return null!;
                }

                try
                {
                    var createdFolder = await _client.GetFolder($"{path}/{folderName}");
                    return createdFolder;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error retrieving newly created directory at path: {path}/{folderName}");
                    return null!;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error creating directory at path: {path}");
                throw;
            }
        }


        public async Task<bool> MoveEntityAsync(string sourcePath, string destinationPath, bool isDirectory)
        {
            if (!_settings.Enabled)
            {
                _logger.LogWarning("WebDAV service is disabled. Cannot check if entity exists.");
                return false;
            }

            try
            {
                _logger.LogInformation($"Moving entity from {sourcePath} to {destinationPath}");
                if (isDirectory) await _client!.MoveFolder(sourcePath, destinationPath);
                else await _client!.MoveFile(sourcePath, destinationPath);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error moving entity from {sourcePath} to {destinationPath}");
                return false;
            }
        }


        public async Task<Item[]> ListDirectoryAsync(string path)
        {
            if (!_settings.Enabled)
            {
                _logger.LogWarning("WebDAV service is disabled. Cannot check if entity exists.");
                return Array.Empty<Item>();
            }

            try
            {
                _logger.LogInformation($"Listing directory at path: {path}");
                var items = await _client!.List(path);
                return items.ToArray();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error listing directory at path: {path}");
                return Array.Empty<Item>();
            }
        }
    }
}