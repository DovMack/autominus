using System.Security.Claims;
using Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using autominus.Data;
using autominus.DTOs;

namespace autominus.Endpoints;

public static class TelefonaiEndpoints
{
    public static RouteGroupBuilder AddTelefonaiApi(this RouteGroupBuilder telefonaiGroup)
    {
        telefonaiGroup.MapGet("", [Authorize] async (HttpContext httpContext, AutominusDbContext dbContext, CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRoles = httpContext.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
            
            IQueryable<Telefonas> query = dbContext.Telefonai;
            
            // SuperAdmin and ForumAdmin see all telefonai
            if (!userRoles.Contains(ForumRoles.SuperAdmin) && !userRoles.Contains(ForumRoles.ForumAdmin))
            {
                // Regular user sees only their own
                query = query.Where(t => t.UserId == userId);
            }
            
            var telefonai = await query.ToListAsync(cancellationToken);
            return Results.Ok(telefonai.Select(t => new TelefonasDto(t.Id, t.PhoneNumber, t.UserId)));
        })
        .WithName("GetTelefonai")
        .WithTags("Telefonai")
        .Produces<IEnumerable<TelefonasDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized);

        telefonaiGroup.MapGet("{telefonasId}", [Authorize] async (int telefonasId, HttpContext httpContext, AutominusDbContext dbContext) =>
        {
            var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRoles = httpContext.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
            
            var telefonas = await dbContext.Telefonai.FirstOrDefaultAsync(t => t.Id == telefonasId);
            if (telefonas == null) return Results.NotFound();
            
            // Check authorization
            if (!userRoles.Contains(ForumRoles.SuperAdmin) && !userRoles.Contains(ForumRoles.ForumAdmin))
            {
                if (telefonas.UserId != userId)
                    return Results.Forbid();
            }
            
            return Results.Ok(new TelefonasDto(telefonas.Id, telefonas.PhoneNumber, telefonas.UserId));
        })
        .WithName("GetTelefonasById")
        .WithTags("Telefonai")
        .Produces<TelefonasDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status401Unauthorized);

        telefonaiGroup.MapPost("", [Authorize] async (HttpContext httpContext, AutominusDbContext dbContext, CreateTelefonasDto dto, CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var telefonas = new Telefonas { PhoneNumber = dto.PhoneNumber, UserId = userId };
            dbContext.Telefonai.Add(telefonas);
            await dbContext.SaveChangesAsync(cancellationToken);
            return Results.Created($"/api/telefonai/{telefonas.Id}", new TelefonasDto(telefonas.Id, telefonas.PhoneNumber, telefonas.UserId));
        })
        .WithName("CreateTelefonas")
        .WithTags("Telefonai")
        .Produces<TelefonasDto>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status400BadRequest);

        telefonaiGroup.MapPut("{telefonasId}", [Authorize] async (int telefonasId, HttpContext httpContext, AutominusDbContext dbContext, CreateTelefonasDto dto, CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRoles = httpContext.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
            
            var telefonas = await dbContext.Telefonai.FirstOrDefaultAsync(t => t.Id == telefonasId, cancellationToken);
            if (telefonas == null) return Results.NotFound();
            
            // Check authorization
            if (!userRoles.Contains(ForumRoles.SuperAdmin) && !userRoles.Contains(ForumRoles.ForumAdmin))
            {
                if (telefonas.UserId != userId)
                    return Results.Forbid();
            }
            
            telefonas.PhoneNumber = dto.PhoneNumber;
            await dbContext.SaveChangesAsync(cancellationToken);
            return Results.Ok(new TelefonasDto(telefonas.Id, telefonas.PhoneNumber, telefonas.UserId));
        })
        .WithName("UpdateTelefonas")
        .WithTags("Telefonai")
        .Produces<TelefonasDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status400BadRequest);

        telefonaiGroup.MapDelete("{telefonasId}", [Authorize] async (int telefonasId, HttpContext httpContext, AutominusDbContext dbContext, CancellationToken cancellationToken) =>
        {
            var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userRoles = httpContext.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
            
            var telefonas = await dbContext.Telefonai
                .Include(t => t.Paskyra)
                .Include(t => t.TelefonasMasinos)
                .FirstOrDefaultAsync(t => t.Id == telefonasId, cancellationToken);
            
            if (telefonas == null) return Results.NotFound();
            
            // Check authorization
            if (!userRoles.Contains(ForumRoles.SuperAdmin) && !userRoles.Contains(ForumRoles.ForumAdmin))
            {
                if (telefonas.UserId != userId)
                    return Results.Forbid();
            }
            
            // Delete Paskyra if exists (cascade will happen automatically with DB config, but we do it explicitly for clarity)
            if (telefonas.Paskyra != null)
            {
                dbContext.Paskyros.Remove(telefonas.Paskyra);
            }
            
            // Delete all TelefonasMasina relationships (cascade will happen automatically, but explicit for clarity)
            if (telefonas.TelefonasMasinos.Any())
            {
                dbContext.TelefonasMasinos.RemoveRange(telefonas.TelefonasMasinos);
            }
            
            // Finally delete the Telefonas itself
            dbContext.Telefonai.Remove(telefonas);
            await dbContext.SaveChangesAsync(cancellationToken);
            return Results.NoContent();
        })
        .WithName("DeleteTelefonas")
        .WithTags("Telefonai")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound);

        return telefonaiGroup;
    }
}
