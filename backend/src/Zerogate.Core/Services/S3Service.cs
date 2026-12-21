using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Zerogate.Core.Interfaces;
using Zerogate.Core.Settings;

namespace Zerogate.Core.Services;


public class S3Service : IS3Service
{
    private readonly ILogger<S3Service> _logger;
    private readonly S3Settings _s3Settings;


    public S3Service(S3Settings s3Settings, ILogger<S3Service> logger)
    {
        _logger = logger;
        _s3Settings = s3Settings;
    }


    public async Task<string?> GetPresignedDownloadUrlAsync(string path)
    {
        if (!_s3Settings.Enabled)
        {
            _logger.LogWarning("S3 service is not enabled. Please check your S3 settings.");
            return null;
        }

        string method = "download";
        string? presignedUrl = null;

        _logger.LogInformation("Getting presigned download URL for path: {Path}", path);

        try 
        {
            presignedUrl = await GetPresignedUrlAsync(path, method);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting presigned download URL for path: {Path}", path);
        }

        return presignedUrl;
    }

    public async Task<string?> GetPresignedUploadUrlAsync(string path)
    {
        if (!_s3Settings.Enabled)
        {
            _logger.LogWarning("S3 service is not enabled. Please check your S3 settings.");
            return null;
        }

        string method = "upload";
        string? presignedUrl = null;

        _logger.LogInformation("Getting presigned upload URL for path: {Path}", path);

        try 
        {
            presignedUrl = await GetPresignedUrlAsync(path, method);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting presigned upload URL for path: {Path}", path);
        }

        return presignedUrl;
    }

    public async Task<string?> GetPresignedStreamUrlAsync(string path)
    {
        if (!_s3Settings.Enabled)
        {
            _logger.LogWarning("S3 service is not enabled. Please check your S3 settings.");
            return null;
        }

        string method = "stream";
        string? presignedUrl = null;

        _logger.LogInformation($"Connection string: {_s3Settings.Url}");

        _logger.LogInformation("Getting presigned stream URL for path: {Path}", path);

        try 
        {
            presignedUrl = await GetPresignedUrlAsync(path, method);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting presigned stream URL for path: {Path}", path);
        }

        return presignedUrl;
    }


    private async Task<string> GetPresignedUrlAsync(string path, string method)
    {
        if (!_s3Settings.Enabled || string.IsNullOrWhiteSpace(_s3Settings.Url))
            throw new InvalidOperationException("S3 service is not configured. Set the S3_URL, S3_CLIENT_ID and S3_CLIENT_SECRET environment variables.");

        string[] allowedMethods = new[] { "download", "stream", "upload" };
        if (!allowedMethods.Contains(method.ToLower()))
            throw new ArgumentException($"Invalid method '{method}'. Allowed methods are: {string.Join(", ", allowedMethods)}");

        string url = $"{_s3Settings.Url}/api/files/presign/{method.ToLower()}/{path}";
        var body = new
        {
            clientId = _s3Settings.ClientId,
            clientSecret = _s3Settings.ClientSecret
        };


        var httpClient = new HttpClient();
        var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
        };
        var response = await httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new Exception($"Failed to get presigned URL. Status code: {response.StatusCode}, Response: {errorContent}");
        }

        var responseContent = await response.Content.ReadAsStringAsync();
        var jsonDoc = JsonDocument.Parse(responseContent);
        if (jsonDoc.RootElement.TryGetProperty("data", out var dataElement))
        {
            return dataElement.GetString() ?? throw new Exception("URL is null in response.");
        }
        else
        {
            throw new Exception("Invalid response format: 'data.url' not found.");
        }
    }
}