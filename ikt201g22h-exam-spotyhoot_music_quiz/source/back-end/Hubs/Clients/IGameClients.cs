using back_end.Models;

namespace back_end.Hubs.Clients;

public interface IGameClients
{
    Task ReceiveOptions(List<string> message);
    Task ReceivePlayers(IEnumerable<Player> players);
    Task ReceiveScores(Dictionary<string,int> scores);
    Task GameOver();
    Task ReceiveTime(int time);
}