using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
using Auth;
using autominus.Data;
using autominus.DTOs;
using autominus.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using O9d.AspNet.FluentValidation;

namespace autominus.Endpoints;

public static class MasinosEndpoints
{
    public static RouteGroupBuilder AddMasinaApi(this RouteGroupBuilder group)
    {
        group.MapGet("", async (
            int markesId,
            int modelisId,
            [AsParameters] SearchParameters searchParameters,
            AutominusDbContext dbContext,
            CancellationToken cancellationToken,
            HttpContext httpContext) =>
        {
            var marke = await dbContext.Markes.FirstOrDefaultAsync(m => m.Id == markesId, cancellationToken);
            if (marke == null) return Results.NotFound();
            var modelis = await dbContext.Modeliai.FirstOrDefaultAsync(m => m.Id == modelisId && m.Markes.Id == markesId);
            if (modelis == null)
            {
                return Results.NotFound();
            }
            
            var queryable = dbContext.Masinos
                .Where(m => m.Modeliai.Id == modelisId)
                .OrderBy(o => o.Created);
            
            var pagedList = await PagedList<Masina>.CreateAsync(queryable, searchParameters.PageNumber!.Value, searchParameters.PageSize!.Value);
            
            var baseUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}{httpContext.Request.Path}";
            
            var previousPageLink = pagedList.HasPrevious
                ? $"{baseUrl}?pageNumber={pagedList.PageNumber - 1}&pageSize={pagedList.PageSize}"
                : null;

            var nextPageLink = pagedList.HasNext
                ? $"{baseUrl}?pageNumber={pagedList.PageNumber + 1}&pageSize={pagedList.PageSize}"
                : null;

            var paginationMetadata = new PaginationMetadata(pagedList.TotalCount, pagedList.PageSize, pagedList.PageNumber, pagedList.TotalPages, previousPageLink, nextPageLink);

            httpContext.Response.Headers["Pagination"] = JsonSerializer.Serialize(paginationMetadata);

            return Results.Ok(new
            {
                items = pagedList.Select(m => new MasinaDto(m.Id, m.Name, m.Description, m.Created, m.Price, m.Images, m.UserId)),
                pagination = paginationMetadata
            });
        })
        .WithName("GetMasinosForModelis")
        .WithTags("Masinos")
        .WithOpenApi(operation =>
        {
            operation.Summary = "List masinos for a modelis";
            operation.Description = "Returns list of MasinaDto for given markesId/modelisId.";
            operation.Parameters ??= new List<OpenApiParameter>();
            operation.Parameters.Add(new OpenApiParameter { Name = "markesId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            operation.Parameters.Add(new OpenApiParameter { Name = "modelisId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            return operation;
        })
        .Produces<IEnumerable<MasinaDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapGet("{masinosId}", async (int markesId, int modelisId, int masinosId, AutominusDbContext dbContext, CancellationToken cancellationToken) =>
        {
            var marke = await dbContext.Markes.FirstOrDefaultAsync(m => m.Id == markesId);
            if (marke == null)
            {
                return Results.NotFound();
            }
            var modelis = await dbContext.Modeliai.FirstOrDefaultAsync(m => m.Id == modelisId && m.Markes.Id == markesId);
            if (modelis == null)
            {
                return Results.NotFound();
            }
            var masinos = await dbContext.Masinos.FirstOrDefaultAsync(m => m.Id == masinosId && m.Modeliai.Id == modelisId);
            if (masinos == null)
            {
                return Results.NotFound();
            }
            return Results.Ok(new MasinaDto(masinos.Id, masinos.Name, masinos.Description, masinos.Created, masinos.Price, masinos.Images, masinos.UserId));
        })
        .WithName("GetMasinaById")
        .WithTags("Masinos")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Get a single masina";
            operation.Description = "Returns a MasinaDto if found.";
            operation.Parameters ??= new List<OpenApiParameter>();
            operation.Parameters.Add(new OpenApiParameter { Name = "markesId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            operation.Parameters.Add(new OpenApiParameter { Name = "modelisId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            operation.Parameters.Add(new OpenApiParameter { Name = "masinosId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            return operation;
        })
        .Produces<MasinaDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapPost("", [Authorize] async (int markesId, int modelisId, AutominusDbContext dbContext, HttpContext httpContext, [Validate] CreateMasinosDto createMasinosDto, CancellationToken cancellationToken) =>
        {
            var marke = await dbContext.Markes.FirstOrDefaultAsync(m => m.Id == markesId);
            if (marke == null)
            {
                return Results.NotFound();
            }
            var modelis = await dbContext.Modeliai.FirstOrDefaultAsync(m => m.Id == modelisId && m.Markes.Id == markesId);
            if (modelis == null)
            {
                return Results.NotFound();
            }
            var masina = new Masina()
            {
                Name = createMasinosDto.Name,
                Description = createMasinosDto.Description,
                Created = DateTime.Now,
                Price = createMasinosDto.Price,
                Images = createMasinosDto.Images,
                Modeliai = modelis,
                UserId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)!
            };
            dbContext.Masinos.Add(masina);
            
            await dbContext.SaveChangesAsync(cancellationToken);
            
            var dto = new MasinaDto(masina.Id, masina.Name, masina.Description, masina.Created, masina.Price, masina.Images, masina.UserId);
            return Results.Created($"/api/markes/{marke.Id}/modeliai/{modelis.Id}/masinos/{masina.Id}", dto);
        })
        .WithName("CreateMasina")
        .WithTags("Masinos")
        .Accepts<CreateMasinosDto>("application/json")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Create a masina under a modelis";
            operation.Description = "Creates a Masina attached to the given modelis.";
            operation.Parameters ??= new List<OpenApiParameter>();
            operation.Parameters.Add(new OpenApiParameter { Name = "markesId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            operation.Parameters.Add(new OpenApiParameter { Name = "modelisId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            return operation;
        })
        .Produces<MasinaDto>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status404NotFound);

        group.MapPut("{masinaId}", [Authorize] async(int markesId, int modelisId, int masinaId, AutominusDbContext dbContext, HttpContext httpContext, CancellationToken cancellationToken, [Validate] UpdateMasinosDto updateMasinosDto) =>
        {
            var marke = await dbContext.Markes.FirstOrDefaultAsync(m => m.Id == markesId);
            if (marke == null)
            {
                return Results.NotFound();
            }
            var modelis = await dbContext.Modeliai.FirstOrDefaultAsync(m => m.Id == modelisId && m.Markes.Id == markesId);
            if (modelis == null)
            {
                return Results.NotFound();
            }
            var masinos = await dbContext.Masinos.FirstOrDefaultAsync(m => m.Id == masinaId && m.Modeliai.Id == modelisId);
            if (masinos == null)
            {
                return Results.NotFound();
            }
            
            // Check if user is owner or admin/superadmin
            var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdminOrSuper = httpContext.User.IsInRole(ForumRoles.ForumAdmin) || httpContext.User.IsInRole(ForumRoles.SuperAdmin);
            if (!isAdminOrSuper && masinos.UserId != userId)
            {
                return Results.Forbid();
            }
            if(updateMasinosDto.Description is not null) masinos.Description = updateMasinosDto.Description;
            if(updateMasinosDto.Price is not null) masinos.Price = updateMasinosDto.Price.Value;
            dbContext.Update(masinos);
            await dbContext.SaveChangesAsync();
            return Results.Ok(masinos);
        })
        .WithName("UpdateMasina")
        .WithTags("Masinos")
        .Accepts<UpdateMasinosDto>("application/json")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Update a masina";
            operation.Description = "Updates masina fields.";
            operation.Parameters ??= new List<OpenApiParameter>();
            operation.Parameters.Add(new OpenApiParameter { Name = "markesId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            operation.Parameters.Add(new OpenApiParameter { Name = "modelisId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            operation.Parameters.Add(new OpenApiParameter { Name = "masinaId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            return operation;
        })
        .Produces<MasinaDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("{masinaId}", [Authorize] async(int markesId, int modelisId, int masinaId, AutominusDbContext dbContext, HttpContext httpContext, CancellationToken cancellationToken) =>
        {
            var marke = await dbContext.Markes.FirstOrDefaultAsync(m => m.Id == markesId);
            if (marke == null)
            {
                return Results.NotFound();
            }
            var modelis = await dbContext.Modeliai.FirstOrDefaultAsync(m => m.Id == modelisId && m.Markes.Id == markesId);
            if (modelis == null)
            {
                return Results.NotFound();
            }
            var masinos = await dbContext.Masinos.FirstOrDefaultAsync(m => m.Id == masinaId && m.Modeliai.Id == modelisId);
            if (masinos == null)
            {
                return Results.NotFound();
            }
            
            // Check if user is owner or admin/superadmin
            var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdminOrSuper = httpContext.User.IsInRole(ForumRoles.ForumAdmin) || httpContext.User.IsInRole(ForumRoles.SuperAdmin);
            if (!isAdminOrSuper && masinos.UserId != userId)
            {
                return Results.Forbid();
            }
            dbContext.Remove(masinos);
            return Results.Ok(masinos);
        })
        .WithName("DeleteMasina")
        .WithTags("Masinos")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Delete a masina";
            operation.Description = "Deletes the specified masina.";
            operation.Parameters ??= new List<OpenApiParameter>();
            operation.Parameters.Add(new OpenApiParameter { Name = "markesId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            operation.Parameters.Add(new OpenApiParameter { Name = "modelisId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            operation.Parameters.Add(new OpenApiParameter { Name = "masinaId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            return operation;
        })
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound);

        return group;
    }

    private static object Authorize(object value)
    {
        throw new NotImplementedException();
    }
}
