using System.ComponentModel.DataAnnotations;

namespace back_end.Models;

public class Player
{
    public Player(){}
    
    public int Id { get; set; }
    [Required]
    public string Nickname { get; set; } = string.Empty;
    public int GameId { get; set; }


}