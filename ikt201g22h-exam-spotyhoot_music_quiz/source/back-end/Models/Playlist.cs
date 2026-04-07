namespace back_end.Models;

public class Playlists
{
    public int id { get; set; }
    public Playlist[] items { get; set; }
    public int limit { get; set; }
    public int offset { get; set; }
    public int total { get; set; }
}

public class Playlist
{
    public string id { get; set; }
    public string name { get; set; }
    public string uri { get; set; }
}
