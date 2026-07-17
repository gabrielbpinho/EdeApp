namespace EdeApp.Models;

public class Version
{
    public int VersionId { get; set; }
    public string VersionName { get; set; }
    public string Url { get; set; } = string.Empty;
    public string UrlType { get; set; } = string.Empty;
}
