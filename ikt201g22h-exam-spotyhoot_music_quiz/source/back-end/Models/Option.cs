namespace back_end.Models;

public class Option
{
    public Option(){}
    public Option(Track track, int roundId, bool isCorrect)
    {
        Name = track.name;
        Uri = track.uri;
        RoundId = roundId;
        IsCorrect = isCorrect;
    }
    public int Id { get; set; }
    public string Name { get; set; }
    public string Uri { get; set; }
    public int RoundId { get; set; }
    public bool IsCorrect { get; set; }
    
}