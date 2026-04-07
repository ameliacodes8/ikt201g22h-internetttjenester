using System.ComponentModel.DataAnnotations;

namespace back_end.Models;

public class Game
{
    public Game(){}
    public int Id { get; set; }
    public string Code { get; set; } = String.Empty;
    [Required]
    public int HostId { get; set; }
    public string PlaylistId { get; set; } = String.Empty;
    public GameMode GameMode { get; set; } = GameMode.Title;
    public int CurrentRoundId { get; set; }
    public int RoundCount { get; set; } = 0;
    public DateTime RoundStart { get; set; }
}

public enum GameMode
{
    Title,
    Artist
}