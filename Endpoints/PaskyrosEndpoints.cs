using System.Security.Claims;
using Auth;
using Auth.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using autominus.Data;
using autominus.DTOs;

namespace autominus.Endpoints;

public static class PaskyrosEndpoints
{
    public static RouteGroupBuilder AddPaskyrosApi(this RouteGroupBuilder paskyrosGroup)
    {
        paskyrosGroup.MapGet("", [Authorize] async (HttpContext httpContext, AutominusDbContext dbContext, CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRoles = httpContext.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
            
            IQueryable<Paskyra> query = dbContext.Paskyros.Include(p => p.Telefonas);
            
            // SuperAdmin sees everything
            if (userRoles.Contains(ForumRoles.SuperAdmin))
            {
                // No filter
            }
            // Admin sees regular users and admins (not superadmins)
            else if (userRoles.Contains(ForumRoles.ForumAdmin))
            {
                var adminUserIds = await dbContext.UserRoles
                    .Where(ur => dbContext.Roles
                        .Where(r => r.Name == ForumRoles.ForumUser || r.Name == ForumRoles.ForumAdmin)
                        .Select(r => r.Id)
                        .Contains(ur.RoleId))
                    .Select(ur => ur.UserId)
                    .ToListAsync(cancellationToken);
                query = query.Where(p => p.UserId != null && adminUserIds.Contains(p.UserId));
            }
            // Regular user sees only their own
            else
            {
                query = query.Where(p => p.UserId == userId);
            }
            
            var paskyros = await query.ToListAsync(cancellationToken);
            return Results.Ok(paskyros.Select(p => new PaskyraDto(p.Id, p.Name, p.Email, p.Telefonas.PhoneNumber, p.UserId)));
        })
        .WithName("GetPaskyros")
        .WithTags("Paskyros")
        .Produces<IEnumerable<PaskyraDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized);

        paskyrosGroup.MapGet("{paskyraId}", [Authorize] async (int paskyraId, HttpContext httpContext, AutominusDbContext dbContext) =>
        {
            var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRoles = httpContext.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
            
            var paskyra = await dbContext.Paskyros.Include(p => p.Telefonas).FirstOrDefaultAsync(p => p.Id == paskyraId);
            if (paskyra == null) return Results.NotFound();
            
            // Check authorization
            if (!userRoles.Contains(ForumRoles.SuperAdmin))
            {
                if (userRoles.Contains(ForumRoles.ForumAdmin))
                {
                    // Admin can only see regular users and admins
                    if (paskyra.UserId != null)
                    {
                        var targetUser = await dbContext.Users.FindAsync(paskyra.UserId);
                        if (targetUser != null)
                        {
                            var targetUserRoles = await dbContext.UserRoles
                                .Where(ur => ur.UserId == paskyra.UserId)
                                .Join(dbContext.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name)
                                .ToListAsync();
                            if (targetUserRoles.Contains(ForumRoles.SuperAdmin))
                                return Results.Forbid();
                        }
                    }
                }
                else
                {
                    // Regular user can only see their own
                    if (paskyra.UserId != userId)
                        return Results.Forbid();
                }
            }
            
            return Results.Ok(new PaskyraDto(paskyra.Id, paskyra.Name, paskyra.Email, paskyra.Telefonas.PhoneNumber, paskyra.UserId));
        })
        .WithName("GetPaskyraById")
        .WithTags("Paskyros")
        .Produces<PaskyraDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden);

        paskyrosGroup.MapPost("", [Authorize] async (HttpContext httpContext, AutominusDbContext dbContext, CreatePaskyraDto dto, CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            var telefonas = await dbContext.Telefonai.Include(t => t.Paskyra).FirstOrDefaultAsync(t => t.Id == dto.TelefonasId);
            if (telefonas == null) return Results.BadRequest("Telefonas not found");
            
            // Check if phone is already used by another paskyra
            if (telefonas.Paskyra != null)
            {
                return Results.BadRequest($"This phone number is already used by another account: {telefonas.Paskyra.Name}");
            }
            
            var paskyra = new Paskyra 
            { 
                Name = dto.Name, 
                Email = dto.Email,
                Telefonas = telefonas,
                UserId = userId
            };
            dbContext.Paskyros.Add(paskyra);
            await dbContext.SaveChangesAsync(cancellationToken);
            return Results.Created($"/api/paskyros/{paskyra.Id}", new PaskyraDto(paskyra.Id, paskyra.Name, paskyra.Email, telefonas.PhoneNumber, paskyra.UserId));
        })
        .WithName("CreatePaskyra")
        .WithTags("Paskyros")
        .Produces<PaskyraDto>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status400BadRequest);

        paskyrosGroup.MapPut("{paskyraId}", [Authorize] async (int paskyraId, HttpContext httpContext, AutominusDbContext dbContext, CreatePaskyraDto dto, CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRoles = httpContext.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
            
            var paskyra = await dbContext.Paskyros.Include(p => p.Telefonas).FirstOrDefaultAsync(p => p.Id == paskyraId, cancellationToken);
            if (paskyra == null) return Results.NotFound();
            
            // Check authorization - only owner or admin can update
            if (!userRoles.Contains(ForumRoles.SuperAdmin) && 
                !userRoles.Contains(ForumRoles.ForumAdmin) && 
                paskyra.UserId != userId)
            {
                return Results.Forbid();
            }
            
            var telefonas = await dbContext.Telefonai.Include(t => t.Paskyra).FirstOrDefaultAsync(t => t.Id == dto.TelefonasId, cancellationToken);
            if (telefonas == null) return Results.BadRequest("Telefonas not found");
            
            // Check if phone is used by another paskyra
            if (telefonas.Paskyra != null && telefonas.Paskyra.Id != paskyraId)
            {
                return Results.BadRequest($"This phone number is already used by another account: {telefonas.Paskyra.Name}");
            }
            
            paskyra.Name = dto.Name;
            paskyra.Email = dto.Email;
            paskyra.Telefonas = telefonas;
            await dbContext.SaveChangesAsync(cancellationToken);
            return Results.Ok(new PaskyraDto(paskyra.Id, paskyra.Name, paskyra.Email, telefonas.PhoneNumber, paskyra.UserId));
        })
        .WithName("UpdatePaskyra")
        .WithTags("Paskyros")
        .Produces<PaskyraDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status400BadRequest);

        paskyrosGroup.MapDelete("{paskyraId}", [Authorize] async (int paskyraId, HttpContext httpContext, UserManager<ForumRestUser> userManager, AutominusDbContext dbContext, CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRoles = httpContext.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
            
            var paskyra = await dbContext.Paskyros.FirstOrDefaultAsync(p => p.Id == paskyraId, cancellationToken);
            if (paskyra == null) return Results.NotFound();
            
            // Check authorization - only owner or admin can delete
            if (!userRoles.Contains(ForumRoles.SuperAdmin) && 
                !userRoles.Contains(ForumRoles.ForumAdmin) && 
                paskyra.UserId != userId)
            {
                return Results.Forbid();
            }
            
            // If paskyra has a linked user, force them to re-login
            if (!string.IsNullOrEmpty(paskyra.UserId))
            {
                var user = await userManager.FindByIdAsync(paskyra.UserId);
                if (user != null)
                {
                    user.ForceRelogin = true;
                    await userManager.UpdateAsync(user);
                }
            }
            
            dbContext.Paskyros.Remove(paskyra);
            await dbContext.SaveChangesAsync(cancellationToken);
            return Results.NoContent();
        })
        .WithName("DeletePaskyra")
        .WithTags("Paskyros")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden);

        return paskyrosGroup;
    }
}
