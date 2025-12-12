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
    public DbSet<Paskyra> Paskyros { get; set; }
    public DbSet<Telefonas> Telefonai { get; set; }
    public DbSet<TelefonasMasina> TelefonasMasinos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        base.OnModelCreating(modelBuilder);

        // Configure Marke -> Modelis (cascade delete)
        modelBuilder.Entity<Modelis>()
            .HasOne(m => m.Markes)
            .WithMany()
            .OnDelete(DeleteBehavior.Cascade);

        // Configure Modelis -> Masina (cascade delete)
        modelBuilder.Entity<Masina>()
            .HasOne(m => m.Modeliai)
            .WithMany()
            .OnDelete(DeleteBehavior.Cascade);

        // Configure Telefonas-Paskyra (1 Telefonas : 0..1 Paskyra, but Paskyra requires Telefonas)
        // Cascade delete: when Telefonas is deleted, its Paskyra is also deleted
        modelBuilder.Entity<Paskyra>()
            .HasOne(p => p.Telefonas)
            .WithOne(t => t.Paskyra)
            .HasForeignKey<Paskyra>("TelefonasId")
            .OnDelete(DeleteBehavior.Cascade);

        // Configure Telefonas-Masina many-to-many
        modelBuilder.Entity<TelefonasMasina>()
            .HasKey("TelefonasId", "MasinaId");

        modelBuilder.Entity<TelefonasMasina>()
            .HasOne(tm => tm.Telefonas)
            .WithMany(t => t.TelefonasMasinos)
            .HasForeignKey("TelefonasId")
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TelefonasMasina>()
            .HasOne(tm => tm.Masina)
            .WithMany(m => m.TelefonasMasinos)
            .HasForeignKey("MasinaId")
            .OnDelete(DeleteBehavior.Cascade);

        // Seed data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Telefonai
        modelBuilder.Entity<Telefonas>().HasData(
            new Telefonas { Id = 1, PhoneNumber = "+37061234567" },
            new Telefonas { Id = 2, PhoneNumber = "+37061234568" },
            new Telefonas { Id = 3, PhoneNumber = "+37061234569" },
            new Telefonas { Id = 4, PhoneNumber = "+37061234570" },
            new Telefonas { Id = 5, PhoneNumber = "+37061234571" }
        );

        // Seed Paskyros
        modelBuilder.Entity<Paskyra>().HasData(
            new { Id = 1, Name = "John Doe", Email = "john@example.com", TelefonasId = 1 },
            new { Id = 2, Name = "Jane Smith", Email = "jane@example.com", TelefonasId = 2 }
        );

        // Seed TelefonasMasinos (many-to-many relationships)
        // Car 1 has multiple phones (1 and 4)
        // All other cars have at least one phone
        modelBuilder.Entity<TelefonasMasina>().HasData(
            new { TelefonasId = 1, MasinaId = 1 },
            new { TelefonasId = 4, MasinaId = 1 },  // Car 1 has two phones
            new { TelefonasId = 2, MasinaId = 2 },
            new { TelefonasId = 3, MasinaId = 3 },
            new { TelefonasId = 5, MasinaId = 4 },
            new { TelefonasId = 1, MasinaId = 5 },
            new { TelefonasId = 2, MasinaId = 6 },
            new { TelefonasId = 3, MasinaId = 7 },
            new { TelefonasId = 4, MasinaId = 8 },
            new { TelefonasId = 5, MasinaId = 9 }
        );
    }
}