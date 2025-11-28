using Microsoft.AspNetCore.Identity;

namespace Auth.Model;

public class ForumRestUser : IdentityUser
{
    public bool ForceRelogin { get; set; }
}