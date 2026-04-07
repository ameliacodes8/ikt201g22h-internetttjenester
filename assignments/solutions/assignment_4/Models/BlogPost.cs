using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace assignment_4.Models;

public class BlogPost
{
    public BlogPost() {}
    public BlogPost(string title, string summary, string content, string userId)
    {
        Title = title;
        Summary = summary;
        Content = content;
        UserId = userId;
        DateCreated = DateTimeOffset.Now;
    }

    public int id { get; set; }
    
    [Microsoft.Build.Framework.Required]
    [StringLength(100)]
    [DisplayName("Title")]
    public string Title { get; set; } = string.Empty;
    
    [Microsoft.Build.Framework.Required]
    [StringLength(1000)]
    [DisplayName("Summary")]
    public string Summary { get; set; } = string.Empty;
    
    [Microsoft.Build.Framework.Required]
    [StringLength(2000)]
    [DisplayName("Content")]
    public string Content { get; set; } = string.Empty;
    
    
    //TODO: Timestamp of when the individual post is written
    [Microsoft.Build.Framework.Required]
    [StringLength(2000)]
    [DisplayName("UserId")]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; }
    
    public DateTimeOffset DateCreated { get; set; }
}