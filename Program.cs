using autominus.Data;
using autominus.DTOs;
using autominus.Endpoints;
using autominus.Validators;
using Auth;
using Auth.Model;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using O9d.AspNet.FluentValidation;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection;
using System.Text;

JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear(); // Clear default claims mapping

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddTransient<JwtTokenService>();
// Add services to the container.
builder.Services.AddControllersWithViews();

// Add Identity
builder.Services.AddIdentity<ForumRestUser, IdentityRole>()
    .AddEntityFrameworkStores<AutominusDbContext>()
    .AddDefaultTokenProviders();

// Add JWT Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters.ValidAudience = builder.Configuration["Jwt:ValidAudience"];
    options.TokenValidationParameters.ValidIssuer = builder.Configuration["Jwt:ValidIssuer"];
    options.TokenValidationParameters.IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]!));
});

builder.Services.AddAuthorization();

var conn = builder.Configuration.GetConnectionString("MySqlConnection");

// If running inside Docker Compose and MySQL is reachable at startup, AutoDetect is fine:
builder.Services.AddDbContext<AutominusDbContext>(opts => opts.UseMySql(conn, ServerVersion.AutoDetect(conn)));
builder.Services.AddDbContext<AutominusDbContext>();

// --- Swagger / OpenAPI services (added) ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Autominus API", Version = "v1" });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath)) c.IncludeXmlComments(xmlPath);
});

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors(); // Enable CORS

// Enable static files for image serving
app.UseStaticFiles();

// --- Swagger middleware (added) ---
app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Autominus API v1"));

// Add authentication and authorization middleware
app.UseAuthentication();
app.UseAuthorization();

// Configure API endpoint groups
var markesGroup = app.MapGroup("/api").WithValidationFilter();
markesGroup.AddMarkesApi();

var modeliaiGroup = app.MapGroup("/api/markes/{markesId}/modeliai").WithValidationFilter();
modeliaiGroup.AddModeliaiApi();

var masinosGroup = app.MapGroup("/api/markes/{markesId}/modeliai/{modelisId}/masinos").WithValidationFilter();
masinosGroup.AddMasinaApi();

// Image upload endpoint
app.MapPost("/api/upload-images", async (HttpRequest request) =>
{
    if (!request.HasFormContentType)
        return Results.BadRequest("Expected multipart/form-data");

    var form = await request.ReadFormAsync();
    var files = form.Files;
    
    if (files.Count == 0)
        return Results.BadRequest("No files uploaded");

    const long maxFileSize = 10 * 1024 * 1024; // 10 MB
    var allowedMimeTypes = new[] { "image/jpeg", "image/png", "image/gif", "image/webp" };
    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    
    // Magic bytes for validating actual image format
    var imageSignatures = new Dictionary<string, List<byte[]>>
    {
        { ".jpg", new List<byte[]> { new byte[] { 0xFF, 0xD8, 0xFF } } },
        { ".jpeg", new List<byte[]> { new byte[] { 0xFF, 0xD8, 0xFF } } },
        { ".png", new List<byte[]> { new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A } } },
        { ".gif", new List<byte[]> { new byte[] { 0x47, 0x49, 0x46, 0x38, 0x37, 0x61 }, new byte[] { 0x47, 0x49, 0x46, 0x38, 0x39, 0x61 } } },
        { ".webp", new List<byte[]> { new byte[] { 0x52, 0x49, 0x46, 0x46 } } }
    };

    var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
    if (!Directory.Exists(uploadPath))
        Directory.CreateDirectory(uploadPath);

    var uploadedFilenames = new List<string>();
    var errors = new List<string>();
    
    foreach (var file in files)
    {
        // File size check
        if (file.Length == 0)
        {
            errors.Add($"{file.FileName}: File is empty");
            continue;
        }
        
        if (file.Length > maxFileSize)
        {
            errors.Add($"{file.FileName}: File size exceeds 10 MB limit");
            continue;
        }
        
        // Extension check
        var fileExtension = Path.GetExtension(file.FileName).ToLower();
        if (!allowedExtensions.Contains(fileExtension))
        {
            errors.Add($"{file.FileName}: Invalid file extension. Only jpg, jpeg, png, gif, webp allowed");
            continue;
        }
        
        // MIME type check
        if (!allowedMimeTypes.Contains(file.ContentType.ToLower()))
        {
            errors.Add($"{file.FileName}: Invalid content type. Expected image format");
            continue;
        }
        
        // Magic bytes validation - read file header
        using var memoryStream = new MemoryStream();
        await file.CopyToAsync(memoryStream);
        var fileBytes = memoryStream.ToArray();
        
        if (fileBytes.Length < 8)
        {
            errors.Add($"{file.FileName}: File too small to be a valid image");
            continue;
        }
        
        bool isValidImage = false;
        if (imageSignatures.ContainsKey(fileExtension))
        {
            foreach (var signature in imageSignatures[fileExtension])
            {
                if (fileBytes.Take(signature.Length).SequenceEqual(signature))
                {
                    isValidImage = true;
                    break;
                }
            }
        }
        
        if (!isValidImage)
        {
            errors.Add($"{file.FileName}: File header doesn't match image format. Possible file type mismatch");
            continue;
        }
        
        // All validations passed - save the file
        var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
        var filePath = Path.Combine(uploadPath, uniqueFileName);
        
        await File.WriteAllBytesAsync(filePath, fileBytes);
        uploadedFilenames.Add(uniqueFileName);
    }
    
    if (uploadedFilenames.Count == 0 && errors.Count > 0)
        return Results.BadRequest(new { message = "No valid images uploaded", errors });
    
    return Results.Ok(new { filenames = uploadedFilenames, errors = errors.Count > 0 ? errors : null });
})
.WithName("UploadImages")
.WithTags("Images")
.DisableAntiforgery()
.Accepts<IFormFile>("multipart/form-data")
.Produces<object>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status400BadRequest);

var masinaTelefonaiGroup = app.MapGroup("/api/masinos/{masinaId}/telefonai").WithValidationFilter();
masinaTelefonaiGroup.AddMasinosTelefonaiApi();

var allMasinosGroup = app.MapGroup("/api").WithValidationFilter();

allMasinosGroup.MapGet("masinos", async (AutominusDbContext dbContext, CancellationToken cancellationToken) =>
{
    var masinos = await dbContext.Masinos.ToListAsync(cancellationToken);
    return Results.Ok(masinos.Select(m => new MasinaDto(m.Id, m.Name, m.Description, m.Created, m.Price, m.Images, m.UserId)));
})
.WithName("GetAllMasinos")
.WithTags("Masinos")
.WithOpenApi(operation =>
{
    operation.Summary = "List all masinos";
    operation.Description = "Returns a list of all MasinaDto in the database.";
    return operation;
})
.Produces<IEnumerable<MasinaDto>>(StatusCodes.Status200OK);

allMasinosGroup.MapGet("masinos/{masinaId}", async (int masinaId, AutominusDbContext dbContext, CancellationToken cancellationToken) =>
{
    var masina = await dbContext.Masinos.FirstOrDefaultAsync(m => m.Id == masinaId, cancellationToken);
    if (masina == null)
    {
        return Results.NotFound();
    }
    return Results.Ok(new MasinaDto(masina.Id, masina.Name, masina.Description, masina.Created, masina.Price, masina.Images, masina.UserId));
})
.WithName("GetMasinaByIdSimple")
.WithTags("Masinos")
.WithOpenApi(operation =>
{
    operation.Summary = "Get a single masina by ID";
    operation.Description = "Returns a MasinaDto if found, without requiring marke/model context.";
    operation.Parameters ??= new List<OpenApiParameter>();
    operation.Parameters.Add(new OpenApiParameter { Name = "masinaId", In = ParameterLocation.Path, Required = true, Schema = new OpenApiSchema { Type = "integer", Format = "int32" } });
    return operation;
})
.Produces<MasinaDto>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound);

allMasinosGroup.MapPut("masinos/{masinaId}", async (int masinaId, AutominusDbContext dbContext, [Validate] UpdateMasinosDto updateDto, CancellationToken cancellationToken) =>
{
    var masina = await dbContext.Masinos.FirstOrDefaultAsync(m => m.Id == masinaId, cancellationToken);
    if (masina == null) return Results.NotFound();
    
    if (updateDto.Description is not null) masina.Description = updateDto.Description;
    if (updateDto.Price is not null) masina.Price = updateDto.Price.Value;
    
    await dbContext.SaveChangesAsync(cancellationToken);
    return Results.Ok(new MasinaDto(masina.Id, masina.Name, masina.Description, masina.Created, masina.Price, masina.Images, masina.UserId));
})
.WithName("UpdateMasinaSimple")
.WithTags("Masinos")
.Produces<MasinaDto>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)
.ProducesProblem(StatusCodes.Status400BadRequest);

allMasinosGroup.MapDelete("masinos/{masinaId}", async (int masinaId, AutominusDbContext dbContext, CancellationToken cancellationToken) =>
{
    var masina = await dbContext.Masinos
        .Include(m => m.TelefonasMasinos)
        .FirstOrDefaultAsync(m => m.Id == masinaId, cancellationToken);
    if (masina == null) return Results.NotFound();
    
    // Delete all TelefonasMasina relationships first
    if (masina.TelefonasMasinos.Any())
    {
        dbContext.TelefonasMasinos.RemoveRange(masina.TelefonasMasinos);
    }
    
    // Then delete the masina
    dbContext.Masinos.Remove(masina);
    await dbContext.SaveChangesAsync(cancellationToken);
    return Results.NoContent();
})
.WithName("DeleteMasinaSimple")
.WithTags("Masinos")
.Produces(StatusCodes.Status204NoContent)
.Produces(StatusCodes.Status404NotFound);

var telefonaiGroup = app.MapGroup("/api/telefonai").WithValidationFilter();
telefonaiGroup.AddTelefonaiApi();

var paskyrosGroup = app.MapGroup("/api/paskyros").WithValidationFilter();
paskyrosGroup.AddPaskyrosApi();

// Add Auth API endpoints
app.AddAuthApi();

// Seed roles and admin user
using (var scope = app.Services.CreateScope())
{
    try
    {
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ForumRestUser>>();
        var dbContext = scope.ServiceProvider.GetRequiredService<AutominusDbContext>();
        
        // Seed roles
        foreach (var role in ForumRoles.AllRoles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
        
        // Seed super admin user
        var newSuperAdmin = new ForumRestUser
        {
            UserName = "superadmin",
            Email = "superadmin@example.com"
        };
        var existingSuperAdmin = await userManager.FindByNameAsync(newSuperAdmin.UserName);
        if (existingSuperAdmin == null)
        {
            var createSuperAdminResult = await userManager.CreateAsync(newSuperAdmin, "SuperAdmin123!");
            if (createSuperAdminResult.Succeeded)
            {
                await userManager.AddToRoleAsync(newSuperAdmin, ForumRoles.SuperAdmin);
            }
        }
        
        // Seed admin user
        var newAdminUser = new ForumRestUser
        {
            UserName = "admin",
            Email = "admin@example.com"
        };
        var existingAdmin = await userManager.FindByNameAsync(newAdminUser.UserName);
        if (existingAdmin == null)
        {
            var createUserResult = await userManager.CreateAsync(newAdminUser, "AdminPassword123!");
            if (createUserResult.Succeeded)
            {
                await userManager.AddToRoleAsync(newAdminUser, ForumRoles.ForumAdmin);
            }
        }
        
        // Seed initial data (brands, models, cars)
        await DataSeeder.SeedDataAsync(dbContext);
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database. Please ensure the database is configured and accessible.");
    }
}

app.Run();
