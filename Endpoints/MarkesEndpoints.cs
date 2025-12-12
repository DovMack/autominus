using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
using Auth;
using autominus.Data;
using autominus.DTOs;
using autominus.Helpers;
using Autominus.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using O9d.AspNet.FluentValidation;

namespace autominus.Endpoints;

public static class MarkesEndpoints
{
    public static RouteGroupBuilder AddMarkesApi(this RouteGroupBuilder group)
    {
        group.MapGet("markes", async([AsParameters] SearchParameters searchParameters, AutominusDbContext dbContext, CancellationToken cancellationToken, HttpContext httpContext) =>
        {
            var queryable = dbContext.Markes.AsQueryable().OrderBy(o => o.LastModified);
            var pagedList = await PagedList<Marke>.CreateAsync(queryable, searchParameters.PageNumber!.Value, searchParameters.PageSize!.Value);
            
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
                items = pagedList.Select(m => new MarkeDto(m.Id, m.Name, m.Description, m.LastModified)),
                pagination = paginationMetadata
            });
        })
        .WithName("GetMarkes")
        .WithTags("Markes")
        .WithOpenApi(operation =>
        {
            operation.Summary = "List all markes";
            operation.Description = "Returns a list of MarkeDto.";
            return operation;
        })
        .Produces<IEnumerable<MarkeDto>>(StatusCodes.Status200OK);

        group.MapGet("markes/{markesId}", async(int markesId, AutominusDbContext dbContext, CancellationToken cancellationToken) =>
        {
            var marke = await dbContext.Markes.FirstOrDefaultAsync(m => m.Id == markesId);
            if (marke == null)
            {
                return Results.NotFound();
            }
            return Results.Ok(new MarkeDto(marke.Id, marke.Name, marke.Description, marke.LastModified));
        })
        .WithName("GetMarkeById")
        .WithTags("Markes")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Get a single marke by Id";
            operation.Description = "Returns MarkeDto if found, 404 otherwise.";
            operation.Parameters ??= new List<OpenApiParameter>();
            operation.Parameters.Add(new OpenApiParameter { Name = "markesId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            return operation;
        })
        .Produces<MarkeDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapPost("markes", [Authorize(Roles = $"{ForumRoles.ForumAdmin},{ForumRoles.SuperAdmin}")] async (AutominusDbContext dbContext, LinkGenerator linkGenerator, HttpContext httpContext, [Validate] CreateMarkeDto createMarkeDto, CancellationToken cancellationToken) =>
        {
            var marke = new Marke()
            {
                Name = createMarkeDto.Name,
                Description = createMarkeDto.Description,
                LastModified = DateTime.Now,
                UserId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)!
            };
            dbContext.Markes.Add(marke);
            
            await dbContext.SaveChangesAsync(cancellationToken);
            var links = CreateLinksForMarke(marke.Id, httpContext, linkGenerator);
            var markeDto = new MarkeDto(marke.Id, marke.Name, marke.Description, marke.LastModified);
            var resource = new ResourceDto<MarkeDto>(markeDto, links.ToArray());
            return Results.Created($"/api/markes/{marke.Id}", resource);
        })
        .WithName("CreateMarke")
        .WithTags("Markes")
        .Accepts<CreateMarkeDto>("application/json")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Create a new marke";
            operation.Description = "Creates and returns the created MarkeDto.";
            return operation;
        })
        .Produces<MarkeDto>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapPut("markes/{markesId}", [Authorize(Roles = $"{ForumRoles.ForumAdmin},{ForumRoles.SuperAdmin}")] async(int markesId, AutominusDbContext dbContext, HttpContext httpContext, CancellationToken cancellationToken, [Validate] UpdateMarkeDto updateMarkeDto) =>
        {
            var marke = await dbContext.Markes.FirstOrDefaultAsync(m => m.Id == markesId, cancellationToken);
            if (marke == null)
            {
                return Results.NotFound();
            }

            var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isSuperAdmin = httpContext.User.IsInRole(ForumRoles.SuperAdmin);
            if (!isSuperAdmin && marke.UserId != userId)
            {
                return Results.Forbid();
            }

            marke.Description = updateMarkeDto.Description;
            marke.LastModified = DateTime.Now;
            dbContext.Update(marke);
            await dbContext.SaveChangesAsync();
            return Results.Ok(new MarkeDto(marke.Id, marke.Name, marke.Description, marke.LastModified));
        })
        .WithName("UpdateMarke")
        .WithTags("Markes")
        .Accepts<UpdateMarkeDto>("application/json")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Update a marke";
            operation.Description = "Updates description and returns updated MarkeDto.";
            operation.Parameters ??= new List<OpenApiParameter>();
            operation.Parameters.Add(new OpenApiParameter { Name = "markesId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            return operation;
        })
        .Produces<MarkeDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("markes/{markesId}", [Authorize(Roles = $"{ForumRoles.ForumAdmin},{ForumRoles.SuperAdmin}")] async(int markesId, AutominusDbContext dbContext, HttpContext httpContext, CancellationToken cancellationToken) =>
        {
            var marke = await dbContext.Markes.FirstOrDefaultAsync(m => m.Id == markesId, cancellationToken);
            if (marke == null)
            {
                return Results.NotFound();
            }

            var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isSuperAdmin = httpContext.User.IsInRole(ForumRoles.SuperAdmin);
            if (!isSuperAdmin && marke.UserId != userId)
            {
                return Results.Forbid();
            }

            dbContext.Remove(marke);
            return Results.Ok(new MarkeDto(marke.Id, marke.Name, marke.Description, marke.LastModified));
        })
        .WithName("DeleteMarke")
        .WithTags("Markes")
        .WithOpenApi(operation =>
        {
            operation.Summary = "Delete a marke";
            operation.Description = "Deletes the marke if exists.";
            operation.Parameters ??= new List<OpenApiParameter>();
            operation.Parameters.Add(new OpenApiParameter { Name = "markesId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
            return operation;
        })
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound);

        return group;
    }

    private static IEnumerable<LinkDto> CreateLinksForMarke(int markesId, HttpContext httpContext, LinkGenerator linkGenerator)
    {
        yield return new LinkDto(linkGenerator.GetUriByName(httpContext, "GetMarkeById", new { markesId })!, "self", "GET");
        yield return new LinkDto(linkGenerator.GetUriByName(httpContext, "UpdateMarke", new { markesId })!, "update_marke", "PUT");
        yield return new LinkDto(linkGenerator.GetUriByName(httpContext, "DeleteMarke", new { markesId })!, "delete_marke", "DELETE");
    }
}
