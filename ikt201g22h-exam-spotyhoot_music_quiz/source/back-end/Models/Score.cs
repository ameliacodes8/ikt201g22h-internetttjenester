namespace back_end.Models;

public class Score
{
    public int Id { get; set; }
    public int PlayerId { get; set; }
    public int GameId { get; set; }
    public int Points { get; set; }
}