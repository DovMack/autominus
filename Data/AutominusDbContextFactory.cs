using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace autominus.Data
{
    public class AutominusDbContextFactory : IDesignTimeDbContextFactory<AutominusDbContext>
    {
        public AutominusDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AutominusDbContext>();

            // When running 'dotnet ef' on host, MySQL is reachable at 127.0.0.1 (Compose maps port)
            var conn = "Server=127.0.0.1;Port=3306;Database=myappdb;User=root;Password=root;";

            // Use explicit version to avoid AutoDetect during design-time:
            var serverVersion = new MySqlServerVersion(new Version(8, 0, 43));

            optionsBuilder.UseMySql(conn, serverVersion);

            return new AutominusDbContext(optionsBuilder.Options);
        }
    }
}