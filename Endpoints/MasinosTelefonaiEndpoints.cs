using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using autominus.Data;
using autominus.DTOs;

namespace autominus.Endpoints;

public static class MasinosTelefonaiEndpoints
{
    public static RouteGroupBuilder AddMasinosTelefonaiApi(this RouteGroupBuilder masinaTelefonaiGroup)
    {
        masinaTelefonaiGroup.MapGet("", async (int masinaId, AutominusDbContext dbContext, CancellationToken cancellationToken) =>
        {
            var masina = await dbContext.Masinos
                .Include(m => m.TelefonasMasinos)
                .ThenInclude(tm => tm.Telefonas)
                .FirstOrDefaultAsync(m => m.Id == masinaId, cancellationToken);
            
            if (masina == null) return Results.NotFound();
            
            var telefonai = masina.TelefonasMasinos
                .Select(tm => new TelefonasDto(tm.Telefonas.Id, tm.Telefonas.PhoneNumber, tm.Telefonas.UserId))
                .ToList();
            
            return Results.Ok(telefonai);
        })
        .WithName("GetTelefonaiForMasina")
        .WithTags("Masinos")
        .Produces<IEnumerable<TelefonasDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        masinaTelefonaiGroup.MapPost("", async (int masinaId, HttpContext httpContext, AutominusDbContext dbContext, AddTelefonasToMasinaDto dto, CancellationToken cancellationToken) =>
        {
            var masina = await dbContext.Masinos.Include(m => m.TelefonasMasinos).FirstOrDefaultAsync(m => m.Id == masinaId, cancellationToken);
            if (masina == null) return Results.NotFound("Masina not found");
            
            Telefonas telefonas;
            
            // If TelefonasId is provided, use existing phone
            if (dto.TelefonasId.HasValue)
            {
                telefonas = await dbContext.Telefonai.FirstOrDefaultAsync(t => t.Id == dto.TelefonasId.Value, cancellationToken);
                if (telefonas == null) return Results.BadRequest("Telefonas not found");
            }
            // Otherwise create new phone from PhoneNumber
            else if (!string.IsNullOrWhiteSpace(dto.PhoneNumber))
            {
                var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
                telefonas = new Telefonas { PhoneNumber = dto.PhoneNumber, UserId = userId };
                dbContext.Telefonai.Add(telefonas);
                await dbContext.SaveChangesAsync(cancellationToken); // Save to get the ID
            }
            else
            {
                return Results.BadRequest("Either TelefonasId or PhoneNumber must be provided");
            }
            
            // Reload masina to ensure TelefonasMasinos collection is up to date
            masina = await dbContext.Masinos
                .Include(m => m.TelefonasMasinos)
                .ThenInclude(tm => tm.Telefonas)
                .FirstOrDefaultAsync(m => m.Id == masinaId, cancellationToken);
            
            // Check if relationship already exists
            var existingRelation = masina.TelefonasMasinos.Any(tm => tm.Telefonas.Id == telefonas.Id);
            if (existingRelation)
            {
                return Results.BadRequest("This phone is already assigned to this car");
            }
            
            var telefonasMasina = new TelefonasMasina { Telefonas = telefonas, Masina = masina };
            dbContext.TelefonasMasinos.Add(telefonasMasina);
            
            await dbContext.SaveChangesAsync(cancellationToken);
            return Results.Created($"/api/masinos/{masinaId}/telefonai", new TelefonasDto(telefonas.Id, telefonas.PhoneNumber, telefonas.UserId));
        })
        .WithName("AddTelefonasToMasina")
        .WithTags("Masinos")
        .Produces<TelefonasDto>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound);

        return masinaTelefonaiGroup;
    }
}
