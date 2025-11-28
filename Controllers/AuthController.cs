using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace autominus.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    /// <summary>
    /// Example of a protected endpoint that requires authentication
    /// </summary>
    [HttpGet("profile")]
    [Authorize]
    public IActionResult GetProfile()
    {
        var userId = User.FindFirst("userid")?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        var name = User.FindFirst(ClaimTypes.Name)?.Value;
        
        return Ok(new
        {
            UserId = userId,
            Role = role,
            Name = name,
            Message = "This is a protected endpoint. You are authenticated!"
        });
    }

    /// <summary>
    /// Example of a role-based protected endpoint - only Admin can access
    /// </summary>
    [HttpGet("admin-only")]
    [Authorize(Roles = "Admin")]
    public IActionResult AdminOnly()
    {
        var userId = User.FindFirst("userid")?.Value;
        
        return Ok(new
        {
            Message = "You are an Admin!",
            UserId = userId
        });
    }

    /// <summary>
    /// Example of multiple roles - Admin or Manager can access
    /// </summary>
    [HttpGet("management")]
    [Authorize(Roles = "Admin,Manager")]
    public IActionResult Management()
    {
        var userId = User.FindFirst("userid")?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        
        return Ok(new
        {
            Message = "You are in management!",
            UserId = userId,
            Role = role
        });
    }

    /// <summary>
    /// Public endpoint - no authentication required
    /// </summary>
    [HttpGet("public")]
    [AllowAnonymous]
    public IActionResult Public()
    {
        return Ok(new
        {
            Message = "This is a public endpoint. No authentication required."
        });
    }
}
