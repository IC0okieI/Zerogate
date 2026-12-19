namespace Zerogate.Core.Settings;

public class S3Settings
{
    public bool Enabled { get; set; } = false;

    public string Url { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
}