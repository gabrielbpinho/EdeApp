namespace EdeApp.Models;

public class Song
{
    public int SongId { get; set; }
    public string SongTitle { get; set; }
    public string SongKey { get; set; }
    public IEnumerable<Version> Version { get; set; }
}
