using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Assignment_3.Models;

public class GuestbookEntry
{
    public GuestbookEntry() {}
    public GuestbookEntry(string name, string title, string message)
    {
        Name = name;
        Title = title;
        Message = message;
    }
    
    public int id { get; set; }

    [Required]
    [StringLength(100)]
    [DisplayName("Name")]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [StringLength(50, MinimumLength = 5)]
    [DisplayName("Title")]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(200, MinimumLength = 20)]
    [DisplayName("Message")]
    public string Message { get; set; } = string.Empty;
}