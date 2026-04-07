using back_end.Hubs.Clients;
using back_end.Models;
using Microsoft.AspNetCore.SignalR;

namespace back_end.Hubs;

public class GameHub : Hub<IGameClients>
{
    public async Task AddToGame(string gameCode)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, gameCode);
    }
}