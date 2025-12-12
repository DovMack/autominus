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

public static class ModeliaiEndpoints
{
    public static RouteGroupBuilder AddModeliaiApi(this RouteGroupBuilder group)
    {
        group.MapGet("", async (
            int markesId,
            [AsParameters] SearchParameters searchParameters,
            AutominusDbContext dbContext,
            CancellationToken cancellationToken,
            HttpContext httpContext) =>
        {
            var marke = await dbContext.Markes.FirstOrDefaultAsync(m => m.Id == markesId, cancellationToken);
            if (marke == null) return Results.NotFound();

            var queryable = dbContext.Modeliai
                .Where(m => m.Markes.Id == markesId)
                .OrderBy(o => o.LastModified);
            
            var pagedList = await PagedList<Modelis>.CreateAsync(queryable, searchParameters.PageNumber!.Value, searchParameters.PageSize!.Value);
            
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
                items = pagedList.Select(m => new ModelisDto(m.Id, m.Name, m.Description, m.LastModified)),
                pagination = paginationMetadata
            });
        })
        .WithName("GetModeliaiForMarke")
        .WithTags("Modeliai")
        .WithOpenApi(operation =>
        {
            operation.Summary = "List all modeliai for a marke";
            operation.Description = "Returns a list of ModelisDto for the specified markesId.";
            operation.Parameters ??= new List<OpenApiParameter>();
            operation.Parameters.Add(new OpenApiParameter { Name = "markesId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            return operation;
        })
        .Produces<IEnumerable<ModelisDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapGet("{modelisId}", async(int markesId, int modelisId,  AutominusDbContext dbContext, CancellationToken cancellationToken) =>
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
            return Results.Ok(modelis);
        })
        .WithName("GetModelisById")
        .WithTags("Modeliai")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Get a single modelis";
            operation.Description = "Returns ModelisDto when found.";
            operation.Parameters ??= new List<OpenApiParameter>();
            operation.Parameters.Add(new OpenApiParameter { Name = "markesId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            operation.Parameters.Add(new OpenApiParameter { Name = "modelisId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            return operation;
        })
        .Produces<ModelisDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapPost("", [Authorize] async (int markesId, AutominusDbContext dbContext, HttpContext httpContext, [Validate] CreateModelisDto createModelisDto, CancellationToken cancellationToken) =>
        {
            var userRoles = httpContext.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
            if (!userRoles.Contains(ForumRoles.SuperAdmin) && !userRoles.Contains(ForumRoles.ForumAdmin))
            {
                return Results.Forbid();
            }
            
            var marke = await dbContext.Markes.FirstOrDefaultAsync(m => m.Id == markesId);
            if (marke == null)
            {
                return Results.NotFound();
            }
            var modelis = new Modelis()
            {
                Name = createModelisDto.Name,
                Description = createModelisDto.Description,
                LastModified = DateTime.Now,
                Markes = marke,
                UserId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)!
            };
            dbContext.Modeliai.Add(modelis);
            
            await dbContext.SaveChangesAsync(cancellationToken);
            return Results.Created($"/api/markes/{marke.Id}/modeliai/{modelis.Id}", modelis);
        })
        .WithName("CreateModelis")
        .WithTags("Modeliai")
        .Accepts<CreateModelisDto>("application/json")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Create a modelis under a marke";
            operation.Description = "Adds Modelis attached to the marke specified by markesId.";
            operation.Parameters ??= new List<OpenApiParameter>();
            operation.Parameters.Add(new OpenApiParameter { Name = "markesId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            return operation;
        })
        .Produces<ModelisDto>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status404NotFound);

        group.MapPut("{modelisId}", [Authorize] async(int markesId, int modelisId, AutominusDbContext dbContext, HttpContext httpContext, CancellationToken cancellationToken, [Validate] UpdateModelisDto updateModelisDto) =>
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

            var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isSuperAdmin = httpContext.User.IsInRole(ForumRoles.SuperAdmin);
            if (!isSuperAdmin && modelis.UserId != userId)
            {
                return Results.Forbid();
            }

            modelis.Description = updateModelisDto.Description;
            modelis.LastModified = DateTime.Now;
            dbContext.Update(modelis);
            await dbContext.SaveChangesAsync();
            return Results.Ok(modelis);
        })
        .WithName("UpdateModelis")
        .WithTags("Modeliai")
        .Accepts<UpdateModelisDto>("application/json")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Update a modelis";
            operation.Description = "Updates a modelis's description.";
            operation.Parameters ??= new List<OpenApiParameter>();
            operation.Parameters.Add(new OpenApiParameter { Name = "markesId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            operation.Parameters.Add(new OpenApiParameter { Name = "modelisId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            return operation;
        })
        .Produces<ModelisDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("{modelisId}", [Authorize] async(int markesId, int modelisId, AutominusDbContext dbContext, HttpContext httpContext, CancellationToken cancellationToken) =>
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

            var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isSuperAdmin = httpContext.User.IsInRole(ForumRoles.SuperAdmin);
            if (!isSuperAdmin && modelis.UserId != userId)
            {
                return Results.Forbid();
            }

            dbContext.Remove(modelis);
            return Results.Ok(modelis);
        })
        .WithName("DeleteModelis")
        .WithTags("Modeliai")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Delete a modelis";
            operation.Description = "Deletes a modelis under the specified marke.";
            operation.Parameters ??= new List<OpenApiParameter>();
            operation.Parameters.Add(new OpenApiParameter { Name = "markesId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            operation.Parameters.Add(new OpenApiParameter { Name = "modelisId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            return operation;
        })
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound);

        return group;
    }
}
