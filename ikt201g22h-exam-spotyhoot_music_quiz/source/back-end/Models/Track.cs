using System.ComponentModel.DataAnnotations;

namespace back_end.Models;

public class Tracks
{
    public List<Item> items { get; set; }
    public int limit { get; set; }
    public int offset { get; set; }
    public int total { get; set; }
}

public class Item
{
    public Track track { get; set; }
}

public class Track
{
    [Key]
    public int TrackId { get; set; }
    public string id { get; set; } = string.Empty;
    public string name { get; set; }
    public string uri { get; set; }
    public int GameId { get; set; }
}