using autominus.Data;
using autominus.DTOs;
using autominus.Endpoints;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using O9d.AspNet.FluentValidation;
using System.Reflection;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Auth.Model;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Auth;

JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear(); // Clear default claims mapping

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddTransient<JwtTokenService>();
// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddIdentity<ForumRestUser, IdentityRole>()
    .AddEntityFrameworkStores<AutominusDbContext>()
    .AddDefaultTokenProviders();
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

// Use a specific MySQL version to avoid connection issues at startup
builder.Services.AddDbContext<AutominusDbContext>(opts => 
    opts.UseMySql(conn, new MySqlServerVersion(new Version(8, 0, 21))));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Autominus API", Version = "v1" });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath)) c.IncludeXmlComments(xmlPath);
});

// Add CORS to expose custom headers
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader()
              .WithExposedHeaders("Pagination"); // Expose the Pagination header
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Autominus API v1"));

app.UseCors(); // Enable CORS middleware

// Configure API endpoint groups
var markesGroup = app.MapGroup("/api").WithValidationFilter();
MarkesEndpoints.AddMarkesApi(markesGroup);

var modeliaiGroup = app.MapGroup("/api/markes/{markesId}").WithValidationFilter();
ModeliaiEndpoints.AddModeliaiApi(modeliaiGroup);

var masinosGroup = app.MapGroup("/api/markes/{markesId}/modeliai/{modelisId}").WithValidationFilter();
MasinosEndpoints.AddMasinaApi(masinosGroup);

app.AddAuthApi();

app.UseAuthentication();
app.UseAuthorization();

// Seed roles and admin user
using (var scope = app.Services.CreateScope())
{
    try
    {
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ForumRestUser>>();
        
        // Seed roles
        foreach (var role in Auth.ForumRoles.AllRoles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
        
        // Seed admin user
        var newAdminUser = new ForumRestUser
        {
            UserName = "admin",
            Email = "admin@example.com"
        };
        var existingUser = await userManager.FindByNameAsync(newAdminUser.UserName);
        if (existingUser == null)
        {
            var createUserResult = await userManager.CreateAsync(newAdminUser, "AdminPassword123!");
            if (createUserResult.Succeeded)
            {
                await userManager.AddToRoleAsync(newAdminUser, Auth.ForumRoles.ForumAdmin);
            }
        }
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database. Please ensure the database is configured and accessible.");
    }
}

app.Run();

// Validators
public class CreateMarkeDtoValidator : AbstractValidator<CreateMarkeDto>
{
    public CreateMarkeDtoValidator()
    {
        RuleFor(dto => dto.Name).NotEmpty().NotNull().Length(min: 1, max: 50);
        RuleFor(dto => dto.Description).NotEmpty().NotNull().Length(min: 1, max: 255);
    }
}
public class UpdateMarkeDtoValidator : AbstractValidator<UpdateMarkeDto>
{
    public UpdateMarkeDtoValidator()
    {
        RuleFor(dto => dto.Description).NotEmpty().NotNull().Length(min: 1, max: 255);
    }
}

public class CreateModelisDtoValidator : AbstractValidator<CreateModelisDto>
{
    public CreateModelisDtoValidator()
    {
        RuleFor(dto => dto.Name).NotEmpty().NotNull().Length(min: 1, max: 50);
        RuleFor(dto => dto.Description).NotEmpty().NotNull().Length(min: 1, max: 255);
    }
}
public class UpdateModelisDtoValidator : AbstractValidator<UpdateModelisDto>
{
    public UpdateModelisDtoValidator()
    {
        RuleFor(dto => dto.Description).NotEmpty().NotNull().Length(min: 1, max: 255);
    }
}

public class CreateMasinosDtoValidator : AbstractValidator<CreateMasinosDto>
{
    public CreateMasinosDtoValidator()
    {
        RuleFor(dto => dto.Name).NotEmpty().Length(1, 50);
        RuleFor(dto => dto.Description).NotEmpty().Length(1, 255);
        RuleFor(dto => dto.Price).NotNull().GreaterThan(0).Must(HaveTwoDecimalPlaces).WithMessage("Price must have exactly two decimal places.");
    }

    private bool HaveTwoDecimalPlaces(decimal price)
    {
        return decimal.Truncate(price * 100) == price * 100;
    }
}

public class UpdateMasinosDtoValidator : AbstractValidator<UpdateMasinosDto>
{
    public UpdateMasinosDtoValidator()
    {
        When(dto => dto.Description is not null, () =>
        {
            RuleFor(x => x.Description).NotEmpty().Length(1, 255);
        });

        When(dto => dto.Price.HasValue, () =>
        {
            RuleFor(x => x.Price!.Value)
                .GreaterThan(0).WithMessage("When provided, price must be greater than zero.")
                .Must(HaveTwoDecimalPlaces).WithMessage("When provided, price must have exactly two decimal places.");
        });
    }

    private bool HaveTwoDecimalPlaces(decimal price)
    {
        return decimal.Truncate(price * 100) == price * 100;
    }
}
