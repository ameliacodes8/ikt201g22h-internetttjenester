using back_end.Models;
using Microsoft.EntityFrameworkCore;



namespace back_end.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Player> Players => Set<Player>();
    public DbSet<Models.Host> Hosts => Set<Models.Host>();
    public DbSet<Game> Games => Set<Game>();
    public DbSet<Track> Tracks => Set<Track>();
    public DbSet<Option> Options => Set<Option>();
    public DbSet<Score> Scores => Set<Score>();
    public DbSet<Round> Rounds => Set<Round>();
    

}