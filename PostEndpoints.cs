using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Autominus;

public static class PostEndpoints
{
    // Call this from Program.cs: app.MapGroup("/api").AddPostApi();
    public static IEndpointRouteBuilder AddPostApi(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/posts");

        // Create
        group.MapPost("/", async (HttpRequest req) =>
        {
            var post = await req.ReadFromJsonAsync<Post>();
            if (post is null) return Results.BadRequest("Invalid payload");
            post.Id = Guid.NewGuid();
            return Results.Created($"/posts/{post.Id}", post);
        });

        // Read all
        group.MapGet("/", () => Results.Ok(Array.Empty<Post>()));

        // Read by id
        group.MapGet("/{id:guid}", (Guid id) => Results.Ok(new Post { Id = id, Title = "Sample", Content = "..." }));

        // Update
        group.MapPut("/{id:guid}", async (Guid id, HttpRequest req) =>
        {
            var post = await req.ReadFromJsonAsync<Post>();
            if (post is null) return Results.BadRequest("Invalid payload");
            post.Id = id;
            return Results.Ok(post);
        });

        // Delete
        group.MapDelete("/{id:guid}", (Guid id) => Results.NoContent());

        return routes;
    }

    public sealed class Post
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = "";
        public string Content { get; set; } = "";
    }
}