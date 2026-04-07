using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using back_end.Data;
using back_end.Models;


namespace back_end.Controllers
{
    [Route("api/user")]
    [ApiController]
    public class HostController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public HostController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<ActionResult<Models.Host>> Login(SpotifyCode spotifyCode)
        {
            if (spotifyCode.code.Length == 0)
                return BadRequest();
            try
            {
                var token = await SpotifyController.RequestAccessToken(spotifyCode.code);
                var host = new Models.Host()
                {
                    Code = spotifyCode.code,
                    Token = token
                };

                var newHost = _context.Hosts.Add(host);
                await _context.SaveChangesAsync();

                return newHost.Entity;

            }
            catch (Exception)
            {
                return Problem();
            }
        }
        
        // Post api/user/1/nickname
        [HttpPost("{id}/nickname")]
        public async Task<ActionResult> SetNickname(int id, Models.Host host)
        {
            if (!HostExists(id))
            {
                return BadRequest("Invalid hostId");
            }
            var authCode = Request.Headers.Authorization;
            var _host = await _context.Hosts.FindAsync(id);
            if (authCode != _host.Code)
            {
                return Unauthorized();
            }

            _host.Nickname = host.Nickname;
            _context.Entry(_host).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/user/playlist
        [HttpGet("{id}/playlist")]
        public async Task<ActionResult<IEnumerable<Playlist>>> GetPlaylists(int id)
        {
            if (!HostExists(id))
            {
                return BadRequest("Invalid hostId");
            }
            var authCode = Request.Headers.Authorization;
            var host = await _context.Hosts.FindAsync(id);
            if (authCode != host.Code)
            {
                return Unauthorized();
            }

            var playlists = await SpotifyController.GetCurrentUserPlaylists(host.Token);
            return playlists.items;
        }
        
        // POST: api/user/2/deivce
        [HttpPost("{id}/device")]
        public async Task<ActionResult> SetUserDevice(int id, Device device)
        {
            if (!HostExists(id))
            {
                return BadRequest("Invalid hostId");
            }
            var authCode = Request.Headers.Authorization;
            var host = await _context.Hosts.FindAsync(id);
            if (authCode != host.Code)
            {
                return Unauthorized();
            }

            host.DeviceId = device.DeviceId;
            _context.Entry(host).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            
            return NoContent();
        }
        
        // DELETE: api/user/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHost(int id)
        {
            if (_context.Hosts == null)
            {
                return NotFound();
            }
            var host = await _context.Hosts.FindAsync(id);
            if (host == null)
            {
                return NotFound();
            }
            var authCode = Request.Headers.Authorization;
            if (authCode != host.Code)
            {
                return Unauthorized();
            }

            _context.Hosts.Remove(host);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool HostExists(int id)
        {
            return (_context.Hosts?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
