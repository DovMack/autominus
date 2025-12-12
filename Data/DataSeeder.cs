using autominus.Data;
using Auth.Model;
using Microsoft.EntityFrameworkCore;

namespace autominus.Data;

public static class DataSeeder
{
    public static async Task SeedDataAsync(AutominusDbContext dbContext)
    {
        // Check if data already exists
        if (await dbContext.Markes.AnyAsync())
        {
            return; // Database already seeded
        }

        // Get admin user for ownership
        var adminUser = await dbContext.Users.FirstOrDefaultAsync(u => u.UserName == "admin");
        if (adminUser == null) return;

        var now = DateTime.UtcNow;

        // Seed Markes (Brands)
        var toyota = new Marke 
        { 
            Name = "Toyota", 
            Description = "Japanese automotive manufacturer",
            LastModified = now,
            UserId = adminUser.Id
        };
        var bmw = new Marke 
        { 
            Name = "BMW", 
            Description = "German luxury vehicle manufacturer",
            LastModified = now,
            UserId = adminUser.Id
        };
        var mercedes = new Marke 
        { 
            Name = "Mercedes-Benz", 
            Description = "German luxury automobile manufacturer",
            LastModified = now,
            UserId = adminUser.Id
        };
        var honda = new Marke 
        { 
            Name = "Honda", 
            Description = "Japanese automotive manufacturer",
            LastModified = now,
            UserId = adminUser.Id
        };
        var ford = new Marke 
        { 
            Name = "Ford", 
            Description = "American multinational automaker",
            LastModified = now,
            UserId = adminUser.Id
        };

        await dbContext.Markes.AddRangeAsync(toyota, bmw, mercedes, honda, ford);
        await dbContext.SaveChangesAsync();

        // Seed Modeliai (Models)
        var toyotaModels = new[]
        {
            new Modelis { Name = "Camry", Description = "Mid-size sedan", Markes = toyota, LastModified = now, UserId = adminUser.Id },
            new Modelis { Name = "Corolla", Description = "Compact sedan", Markes = toyota, LastModified = now, UserId = adminUser.Id },
            new Modelis { Name = "RAV4", Description = "Compact SUV", Markes = toyota, LastModified = now, UserId = adminUser.Id }
        };

        var bmwModels = new[]
        {
            new Modelis { Name = "3 Series", Description = "Compact executive car", Markes = bmw, LastModified = now, UserId = adminUser.Id },
            new Modelis { Name = "5 Series", Description = "Executive car", Markes = bmw, LastModified = now, UserId = adminUser.Id },
            new Modelis { Name = "X5", Description = "Mid-size luxury SUV", Markes = bmw, LastModified = now, UserId = adminUser.Id }
        };

        var mercedesModels = new[]
        {
            new Modelis { Name = "C-Class", Description = "Compact executive car", Markes = mercedes, LastModified = now, UserId = adminUser.Id },
            new Modelis { Name = "E-Class", Description = "Executive car", Markes = mercedes, LastModified = now, UserId = adminUser.Id },
            new Modelis { Name = "GLE", Description = "Mid-size luxury SUV", Markes = mercedes, LastModified = now, UserId = adminUser.Id }
        };

        var hondaModels = new[]
        {
            new Modelis { Name = "Civic", Description = "Compact car", Markes = honda, LastModified = now, UserId = adminUser.Id },
            new Modelis { Name = "Accord", Description = "Mid-size sedan", Markes = honda, LastModified = now, UserId = adminUser.Id },
            new Modelis { Name = "CR-V", Description = "Compact SUV", Markes = honda, LastModified = now, UserId = adminUser.Id }
        };

        var fordModels = new[]
        {
            new Modelis { Name = "F-150", Description = "Full-size pickup truck", Markes = ford, LastModified = now, UserId = adminUser.Id },
            new Modelis { Name = "Mustang", Description = "Sports car", Markes = ford, LastModified = now, UserId = adminUser.Id },
            new Modelis { Name = "Explorer", Description = "Mid-size SUV", Markes = ford, LastModified = now, UserId = adminUser.Id }
        };

        await dbContext.Modeliai.AddRangeAsync(toyotaModels);
        await dbContext.Modeliai.AddRangeAsync(bmwModels);
        await dbContext.Modeliai.AddRangeAsync(mercedesModels);
        await dbContext.Modeliai.AddRangeAsync(hondaModels);
        await dbContext.Modeliai.AddRangeAsync(fordModels);
        await dbContext.SaveChangesAsync();

        // Seed Masinos (Car Listings) - sample listings
        var masinos = new[]
        {
            // Toyota Camry listings
            new Masina { Name = "2022 Toyota Camry XLE", Description = "Well-maintained, low mileage", Price = 28999.99m, Created = DateTime.UtcNow.AddDays(-30), Modeliai = toyotaModels[0], UserId = adminUser.Id },
            new Masina { Name = "2021 Toyota Camry SE", Description = "Sporty trim, excellent condition", Price = 26500.50m, Created = DateTime.UtcNow.AddDays(-25), Modeliai = toyotaModels[0], UserId = adminUser.Id },
            
            // Toyota Corolla listings
            new Masina { Name = "2023 Toyota Corolla LE", Description = "Like new, warranty included", Price = 22999.00m, Created = DateTime.UtcNow.AddDays(-20), Modeliai = toyotaModels[1], UserId = adminUser.Id },
            new Masina { Name = "2020 Toyota Corolla XSE", Description = "One owner, clean title", Price = 19750.25m, Created = DateTime.UtcNow.AddDays(-15), Modeliai = toyotaModels[1], UserId = adminUser.Id },
            
            // Toyota RAV4 listings
            new Masina { Name = "2022 Toyota RAV4 Adventure", Description = "AWD, loaded with features", Price = 34500.00m, Created = DateTime.UtcNow.AddDays(-10), Modeliai = toyotaModels[2], UserId = adminUser.Id },
            
            // BMW 3 Series listings
            new Masina { Name = "2021 BMW 330i", Description = "Premium package, immaculate", Price = 42000.00m, Created = DateTime.UtcNow.AddDays(-18), Modeliai = bmwModels[0], UserId = adminUser.Id },
            new Masina { Name = "2020 BMW M340i", Description = "Performance model, low miles", Price = 48500.75m, Created = DateTime.UtcNow.AddDays(-12), Modeliai = bmwModels[0], UserId = adminUser.Id },
            
            // BMW 5 Series listings
            new Masina { Name = "2022 BMW 540i", Description = "Luxury sedan, pristine condition", Price = 56999.99m, Created = DateTime.UtcNow.AddDays(-8), Modeliai = bmwModels[1], UserId = adminUser.Id },
            
            // BMW X5 listings
            new Masina { Name = "2021 BMW X5 xDrive40i", Description = "7-seater, premium package", Price = 62500.00m, Created = DateTime.UtcNow.AddDays(-5), Modeliai = bmwModels[2], UserId = adminUser.Id },
            
            // Mercedes C-Class listings
            new Masina { Name = "2022 Mercedes C300", Description = "AMG Line, fully loaded", Price = 45999.50m, Created = DateTime.UtcNow.AddDays(-22), Modeliai = mercedesModels[0], UserId = adminUser.Id },
            new Masina { Name = "2021 Mercedes C43 AMG", Description = "Performance sedan, pristine", Price = 58000.00m, Created = DateTime.UtcNow.AddDays(-14), Modeliai = mercedesModels[0], UserId = adminUser.Id },
            
            // Mercedes E-Class listings
            new Masina { Name = "2023 Mercedes E350", Description = "Latest model, executive package", Price = 64500.25m, Created = DateTime.UtcNow.AddDays(-6), Modeliai = mercedesModels[1], UserId = adminUser.Id },
            
            // Honda Civic listings
            new Masina { Name = "2022 Honda Civic Sport", Description = "Turbocharged, manual transmission", Price = 24999.99m, Created = DateTime.UtcNow.AddDays(-28), Modeliai = hondaModels[0], UserId = adminUser.Id },
            new Masina { Name = "2021 Honda Civic EX", Description = "Great fuel economy, clean", Price = 22500.00m, Created = DateTime.UtcNow.AddDays(-19), Modeliai = hondaModels[0], UserId = adminUser.Id },
            
            // Honda Accord listings
            new Masina { Name = "2022 Honda Accord Touring", Description = "Top trim, leather interior", Price = 32999.75m, Created = DateTime.UtcNow.AddDays(-11), Modeliai = hondaModels[1], UserId = adminUser.Id },
            
            // Ford F-150 listings
            new Masina { Name = "2022 Ford F-150 Lariat", Description = "4WD, towing package", Price = 52000.00m, Created = DateTime.UtcNow.AddDays(-16), Modeliai = fordModels[0], UserId = adminUser.Id },
            new Masina { Name = "2021 Ford F-150 Raptor", Description = "Off-road beast, low miles", Price = 68500.50m, Created = DateTime.UtcNow.AddDays(-9), Modeliai = fordModels[0], UserId = adminUser.Id },
            
            // Ford Mustang listings
            new Masina { Name = "2023 Ford Mustang GT", Description = "V8 power, manual transmission", Price = 46999.99m, Created = DateTime.UtcNow.AddDays(-7), Modeliai = fordModels[1], UserId = adminUser.Id },
            new Masina { Name = "2022 Ford Mustang EcoBoost", Description = "Sporty and efficient", Price = 35500.25m, Created = DateTime.UtcNow.AddDays(-4), Modeliai = fordModels[1], UserId = adminUser.Id },
            
            // Ford Explorer listings
            new Masina { Name = "2022 Ford Explorer ST", Description = "Performance SUV, 7-seater", Price = 54000.00m, Created = DateTime.UtcNow.AddDays(-3), Modeliai = fordModels[2], UserId = adminUser.Id }
        };

        await dbContext.Masinos.AddRangeAsync(masinos);
        await dbContext.SaveChangesAsync();

        Console.WriteLine($"Database seeded successfully with {masinos.Length} car listings!");
    }
}
