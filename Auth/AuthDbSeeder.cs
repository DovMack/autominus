using Auth.Model;
using Microsoft.AspNetCore.Identity;

namespace Auth;
public class AuthDbSeeder
{
    private readonly UserManager<ForumRestUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    public AuthDbSeeder(UserManager<ForumRestUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }
    public async Task SeedAsync()
    {
        await AddDefaultRoles();
        await AddAdminUser();
    }
    private async Task AddDefaultRoles()
    {
        foreach (var role in ForumRoles.AllRoles)
        {
            var roleExists = await _roleManager.RoleExistsAsync(role);
            if (!roleExists)
            {
                await _roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }
    private async Task AddAdminUser()
    {
        var newAdminUser = new ForumRestUser
        {
            UserName = "admin",
            Email = "admin@example.com"
        };
        var existingUser = await _userManager.FindByNameAsync(newAdminUser.UserName);
        if (existingUser == null)
        {
            var createUserResult = await _userManager.CreateAsync(newAdminUser, "AdminPassword123!");
            if (createUserResult.Succeeded)
            {
                await _userManager.AddToRoleAsync(newAdminUser, ForumRoles.ForumAdmin);
            }
        }
    }
}