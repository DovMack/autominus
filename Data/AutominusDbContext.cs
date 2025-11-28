using Auth.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace autominus.Data;

public class AutominusDbContext : IdentityDbContext<ForumRestUser>
{
    public AutominusDbContext(DbContextOptions<AutominusDbContext> options)
        : base(options)
    {
    }

    public DbSet<Marke> Markes { get; set; }
    public DbSet<Modelis> Modeliai { get; set; }
    public DbSet<Masina> Masinos { get; set; }
}