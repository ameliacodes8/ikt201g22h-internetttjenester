using assignment_4.Models;
using Microsoft.AspNetCore.Identity;

namespace assignment_4.Data;

public class ApplicationDbInitializer
{
    public static void Initialize(ApplicationDbContext db, UserManager<ApplicationUser> um, RoleManager<IdentityRole> rm)
    {
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();

        //Roles:

        var adminRole = new IdentityRole("Admin");
        rm.CreateAsync(adminRole).Wait();

        var admin = new ApplicationUser
            { UserName = "admin@uia.no", Email = "admin@uia.no", Nickname = "Admin User", EmailConfirmed = true};

        var user = new ApplicationUser
            { UserName = "user@uia.no", Email = "user@uia.no", Nickname = "User User", EmailConfirmed = true};

        um.CreateAsync(admin, "Password1.").Wait();
        um.AddToRoleAsync(admin, "Admin").Wait();

        um.CreateAsync(user, "Password1.").Wait();

        db.SaveChanges();
    }
}