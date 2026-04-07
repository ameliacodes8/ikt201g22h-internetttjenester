using Assignment_3.Models;

namespace Assignment_3.Data;

public class ApplicationDbInitializer
{
    public static void Initialize(ApplicationDbContext db)
    {
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();

        var entries = new[]
        {
            new GuestbookEntry("Helga", "First post", "This is my message"),
            new GuestbookEntry("Ole", "Second post", "Hei"),
            new GuestbookEntry("Andreas", "Javel", "Se det"),
        };
        
        db.GuestbookEntries.AddRange(entries);
        db.SaveChanges();
    } 
}

