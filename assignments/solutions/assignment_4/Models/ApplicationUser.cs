using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
namespace assignment_4.Models;

public class ApplicationUser : IdentityUser
{
    [Required]
    public string Nickname { get; set; } = string.Empty;

    public List<BlogPost> posts { get; set; } = new List<BlogPost>();
}