namespace Zerogate.Core.Settings;

public class WebDAVSettings
{
    public bool Enabled { get; set; } = false;

    public string Url { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string BasePath { get; set; } = string.Empty;
}