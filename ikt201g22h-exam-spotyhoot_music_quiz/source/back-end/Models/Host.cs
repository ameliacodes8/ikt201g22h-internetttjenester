using Microsoft.Build.Framework;

namespace back_end.Models;

public class Host : Player
{
    public Host(){}
    
    [Required]
    public string Code { get; set; }
    public string Token { get; set; } = string.Empty;
    public string DeviceId { get; set; } = string.Empty;


}