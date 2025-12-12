using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Auth.Model;
using autominus.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Auth;
public static class AuthEndpoints
{
    public static void AddAuthApi(this WebApplication app)
    {
        //register
        app.MapPost("/api/register", async (UserManager<ForumRestUser> userManage, AutominusDbContext dbContext, RegisterUserDto registerUserDto) =>
        {
            var user = await userManage.FindByNameAsync(registerUserDto.UserName);
            if (user is not null)
                return Results.UnprocessableEntity("Username already exists");
            
            var newUser = new ForumRestUser
            { 
                UserName = registerUserDto.UserName,
                Email = registerUserDto.Email
            };
            var createUserResult = await userManage.CreateAsync(newUser, registerUserDto.Password);
            if (!createUserResult.Succeeded)
            {
                var errors = string.Join(", ", createUserResult.Errors.Select(e => e.Description));
                return Results.UnprocessableEntity($"User creation failed: {errors}");
            }
            await userManage.AddToRoleAsync(newUser, ForumRoles.ForumUser);
            
            // Optionally create Paskyra with phone number if provided
            if (!string.IsNullOrWhiteSpace(registerUserDto.PhoneNumber))
            {
                var telefonas = new Telefonas { PhoneNumber = registerUserDto.PhoneNumber };
                dbContext.Telefonai.Add(telefonas);
                await dbContext.SaveChangesAsync();
                
                var paskyra = new Paskyra
                {
                    Name = registerUserDto.UserName,
                    Email = registerUserDto.Email,
                    Telefonas = telefonas,
                    UserId = newUser.Id
                };
                dbContext.Paskyros.Add(paskyra);
                await dbContext.SaveChangesAsync();
            }
            
            //access token
            return Results.Created($"/api/login", new UserDto(newUser.Id, newUser.UserName, newUser.Email));
        
        });
        app.MapPost("/api/login", async (UserManager<ForumRestUser> userManage, JwtTokenService jwtTokenService, LoginUserDto loginUserDto) =>
        {
            var user = await userManage.FindByNameAsync(loginUserDto.UserName);
            if (user is null)
                return Results.UnprocessableEntity("Username or password was incorrect");
            
            var ispasswordValid = await userManage.CheckPasswordAsync(user, loginUserDto.Password);
            if (!ispasswordValid)
                return Results.UnprocessableEntity("Username or password was incorrect");

            user.ForceRelogin = false;
            await userManage.UpdateAsync(user);
            var roles = await userManage.GetRolesAsync(user);
            var accessToken = jwtTokenService.CreateAccessToken(user.UserName!, user.Id, roles);
            var refreshToken = jwtTokenService.CreateRefreshToken(user.Id);
            return Results.Ok(new SuccesfulLoginDto(accessToken, refreshToken));
    
        });
        app.MapPost("/api/accessToken", async (UserManager<ForumRestUser> userManage, JwtTokenService jwtTokenService, RefreshAccessTokenDto refreshAccessTokenDto) =>
        {
            if(!jwtTokenService.TryParseRefreshToken(refreshAccessTokenDto.RefreshToken, out var claims))
                return Results.UnprocessableEntity("Invalid refresh token format");
            var userId = claims?.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (userId == null)
                return Results.UnprocessableEntity("Invalid token - no user ID found");
            var user = await userManage.FindByIdAsync(userId);
            if (user == null)
                return Results.UnprocessableEntity("Invalid token - user not found");
            if (user.ForceRelogin)
                return Results.UnprocessableEntity("User must re-login");
            
            var roles = await userManage.GetRolesAsync(user);
            var accessToken = jwtTokenService.CreateAccessToken(user.UserName!, user.Id, roles);
            var refreshToken = jwtTokenService.CreateRefreshToken(user.Id);
            return Results.Ok(new SuccesfulLoginDto(accessToken, refreshToken));
        });
        
        app.MapPost("/api/logout", [Authorize] async (UserManager<ForumRestUser> userManage, HttpContext httpContext) =>
        {
            var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Results.UnprocessableEntity("Invalid user");
            
            var user = await userManage.FindByIdAsync(userId);
            if (user == null)
                return Results.UnprocessableEntity("User not found");
            
            user.ForceRelogin = true;
            await userManage.UpdateAsync(user);
            
            return Results.Ok("Logged out successfully");
        });
    }
}
public record UserDto(string UserId, string UserName, string Email = "");
public record RegisterUserDto(string UserName, string Email, string Password, string? PhoneNumber = null);
public record LoginUserDto(string UserName, string Password);
public record SuccesfulLoginDto(string AccessToken, string RefreshToken);
public record RefreshAccessTokenDto(string RefreshToken);