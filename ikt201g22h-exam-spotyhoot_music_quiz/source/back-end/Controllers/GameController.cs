using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using back_end.Data;
using back_end.Hubs;
using back_end.Hubs.Clients;
using back_end.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace back_end.Controllers
{
    [Route("api/game")]
    [ApiController]
    public class GameController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<GameHub,IGameClients> _hubContext;

        public GameController(ApplicationDbContext context, IHubContext<GameHub,IGameClients> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        [HttpPost("launch")]
        public async Task<ActionResult<Game>> LaunchGame(Game game)
        {
            if (!HostExists(game.HostId))
            {
                return BadRequest("Invalid hostId");
            }
            var authCode = Request.Headers.Authorization;
            var host = await _context.Hosts.FindAsync(game.HostId);
            if (authCode != host.Code)
            {
                return Unauthorized();
            }
            game.Code = GameCode();
            var newGame = _context.Games.Add(game);
            await _context.SaveChangesAsync();

            host.GameId = game.Id;
            _context.Entry(host).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            await GetScore(game.Id, host.Id);

            if (game.PlaylistId != String.Empty)
            {
                await GetTracks(game);
            }

            return newGame.Entity;
        }
        
        [HttpPost("{code}/join")]
        public async Task<ActionResult<Player>> JoinGame(string code, Player player)
        {
            var game = await _context.Games.Where(game => game.Code == code).FirstOrDefaultAsync();
            if ( game == null)
            {
                return NotFound();
            }
            player.GameId = game.Id;
            var newPlayer = _context.Players.Add(player);
            await _context.SaveChangesAsync();

            await GetScore(game.Id, player.Id);

            var players = await _context.Players.Where(p => p.GameId == game.Id).ToListAsync();
            if (players.Count > 0)
                await _hubContext.Clients.Group(game.Code).ReceivePlayers(players);
            return newPlayer.Entity;
        }

        [HttpGet("{code}/player")]
        public async Task<ActionResult<IEnumerable<Player>>> GetPlayers(string code)
        {
            var game = await _context.Games.Where(g => g.Code == code).FirstOrDefaultAsync();
            if (game == null)
                return NotFound();
            var players = await _context.Players.Where(p => p.GameId == game.Id).ToListAsync();
            if (players.Count == 0)
                return NoContent();
            return players;
        }

        [HttpPost("{code}/answer")]
        public async Task<ActionResult> SubmitAnswer(string code, Answer answer)
        {
            var game = await _context.Games
                .Where(game => game.Code == code)
                .FirstOrDefaultAsync();
            if ( game == null)
            {
                return NotFound();
            }

            var player = await _context.Players
                .Where(player => player.Id == answer.PlayerId)
                .FirstOrDefaultAsync();
            if (player == null || player.GameId != game.Id)
            {
                return BadRequest();
            }

            var correctAnswer = await GetAnswer(game.CurrentRoundId);
            
            if (answer.PlayerAnswer == correctAnswer.Name)
            {
                var score = await GetScore(game.Id, player.Id);
                var points = 1000 - (int)(DateTime.Now - game.RoundStart).TotalMilliseconds / 18;
                score.Points += points < 0 ? 0 : points;
                _context.Entry(score).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
            
            
            return NoContent();
        }
        
        [HttpGet("{code}/round/next")]
        public async Task<ActionResult> GetNextRound(string code)
        {
            try
            {
                var game = await _context.Games
                    .Where(game => game.Code == code)
                    .FirstOrDefaultAsync();

                if (game == null)
                {
                    return NotFound();
                }

                var authCode = Request.Headers.Authorization;
                var host = await _context.Hosts.FindAsync(game.HostId);
                if (host == null || authCode != host.Code)
                {
                    return Unauthorized();
                }

                var round = _context.Rounds.Add(new Round
                {
                    GameId = game.Id
                });
                await _context.SaveChangesAsync();

                game.CurrentRoundId = round.Entity.Id;
                game.RoundStart = DateTime.Now;
                _context.Entry(game).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                var options = GetOptions(game);
                
                await SpotifyController.StartPlayback(host.DeviceId, 
                    options.Where(o => o.IsCorrect == true).FirstOrDefault().Uri, 
                    host.Token);
                await _hubContext.Clients.Group(game.Code).ReceiveOptions(
                    options.Select(o => o.Name).ToList()
                    );
                game.RoundCount++;
                _context.Entry(game).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                if (game.RoundCount< 10)
                {
                    await PushScores(game);
                }

                return NoContent();
            }
            catch (Exception e)
            {
                return NoContent();
            }


        }

        [HttpGet("{code}/end")]
        public async Task<ActionResult> EndGame(string code)
        {
            var game = await _context.Games
                .Where(game => game.Code == code)
                .FirstOrDefaultAsync();
            if (game == null)
            {
                return NotFound();
            }
            var authCode = Request.Headers.Authorization;
            var host = await _context.Hosts.FindAsync(game.HostId);
            if (host == null || authCode != host.Code)
            {
                return Unauthorized();
            }

            await _hubContext.Clients.Group(code).GameOver();

            DeleteGame(game);

            return NoContent();

        }
        private string GameCode()
        {
            const string options = "0123456789abcdefghijklmnopqrstuvwxyz";
            var x = new Random();
            string code = "";
            for (var i = 0; i < 6; i++)
            {
                char c = options[x.Next(options.Length)];
                code += c;
            }

            return code;
        }

        private async Task GetTracks(Game game)
        {
            var host = await _context.Hosts.FindAsync(game.HostId);
            if (host == null)
            {
                return;
            }
            var items = await SpotifyController.GetPlaylistTracks(game.PlaylistId, host.Token);
            var tracks = items.items.Select(item => item.track)
                .ToList()
                .Select(track =>
                {
                    track.GameId = game.Id;
                    return track;
                });
            await _context.Tracks.AddRangeAsync(tracks);
            await _context.SaveChangesAsync();
        }

        private List<Option> GetOptions(Game game)
        {
            var tracks = _context.Tracks.Where(track => track.GameId == game.Id).ToList();
            var i = new Random();
            var indexes = new int[4];
            var count = tracks.Count;
            for (var n = 0; n < 4; n++)
            {
                var index = i.Next(count);
                while (indexes.Contains(index))
                {
                    index = i.Next(count);
                }

                indexes[n] = index;
            }

            var answer = tracks[indexes[0]];
            _context.Tracks.Remove(answer);
            _context.SaveChanges();

            var options = new List<Option>
                {
                    new Option(answer,game.CurrentRoundId,true),
                    new Option(tracks[indexes[1]],game.CurrentRoundId,false),
                    new Option(tracks[indexes[2]],game.CurrentRoundId,false),
                    new Option(tracks[indexes[3]],game.CurrentRoundId,false)
                };
            _context.Options.AddRange(options);
            _context.SaveChanges();
            return options;

        }
        
        private bool HostExists(int id)
        {
            return (_context.Hosts?.Any(e => e.Id == id)).GetValueOrDefault();
        }

        private async Task PushScores(Game game)
        {
            for (var i = 0; i < 20; i++)
            {
                Thread.Sleep(1000);
                await _hubContext.Clients.Group(game.Code).ReceiveTime(20 - i);

            }
            var scores = await GetScores(game.Id);
            if (scores.Count > 0)
                await _hubContext.Clients.Group(game.Code).ReceiveScores(scores);
            var host = await _context.Hosts.FindAsync(game.HostId);
            await SpotifyController.PausePlayback(host.DeviceId, host.Token);

        }

        private async Task<Option> GetAnswer(int roundId)
        {
            var option = await _context.Options
                .Where(o => o.RoundId == roundId)
                .Where(o => o.IsCorrect == true)
                .FirstOrDefaultAsync();

            return option;
        }

        private async Task<Score> GetScore(int gameId, int playerId)
        {
            var score = await _context.Scores
                .Where(s => s.GameId == gameId)
                .Where(s => s.PlayerId == playerId)
                .FirstOrDefaultAsync();
            if(score == null)
            {
                score = _context.Scores.Add(new Score
                {
                    GameId = gameId,
                    PlayerId = playerId,
                    Points = 0
                }).Entity;
                await _context.SaveChangesAsync();
            }
            return score;
        }

        private async Task<Dictionary<string, int>> GetScores(int gameId)
        {
            var scoresDictionary = new Dictionary<string, int>();
            var players = await _context.Players
                .Where(p => p.GameId == gameId)
                .ToListAsync();
            foreach (var player in players)
            {
                var score = await GetScore(gameId, player.Id);
                scoresDictionary.Add(player.Nickname,score.Points);
            }

            return scoresDictionary;
        }

        private async Task DeleteGame(Game game)
        {
            var rounds = await _context.Rounds.Where(r => r.GameId == game.Id).ToListAsync();
            foreach (var round in rounds)
            {
                _context.RemoveRange(_context.Options.Where(o => o.RoundId == round.Id));
                await _context.SaveChangesAsync();
            }
            _context.RemoveRange(rounds);
            await _context.SaveChangesAsync();
            
            _context.RemoveRange(_context.Tracks
                .Where(t => t.GameId == game.Id)
                .ToList());
            await _context.SaveChangesAsync();
            
            _context.RemoveRange(_context.Scores
                .Where(s=>s.GameId==game.Id)
                .ToList());
            await _context.SaveChangesAsync();
            
            _context.RemoveRange( _context.Players
                .Where(p => p.GameId == game.Id)
                .Where(p => p.Id != game.HostId)
                .ToList());
            await _context.SaveChangesAsync();
            
            _context.Games.Remove(game);
            await _context.SaveChangesAsync();

        }
    }

}
