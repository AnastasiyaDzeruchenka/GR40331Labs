using Microsoft.AspNetCore.Identity;

namespace GR40331LabsUI.Data;

public class AppUser: IdentityUser
{
    public byte[]? Avatar { get; set; }    
}
