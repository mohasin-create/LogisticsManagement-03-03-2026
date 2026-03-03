using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace Logistics.Infrastructure.Data
{
    public class LogisticsDbContextFactory : IDesignTimeDbContextFactory<LogisticsDbContext>
    {
        public LogisticsDbContext CreateDbContext(string[] args)
        {
            // locate the API project's appsettings.json
            var basePath = Directory.GetCurrentDirectory();
            // when running from tools the current dir may be the infrastructure project; walk up if needed
            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile(Path.Combine(basePath, "..", "Logistics.Api", "appsettings.json"), optional: true)
                .AddJsonFile("appsettings.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var builder = new DbContextOptionsBuilder<LogisticsDbContext>();
            var conn = configuration.GetConnectionString("LogisticsDb")
                       ?? "Server=(localdb)\\MSSQLLocalDB;Database=LogisticsDb;Trusted_Connection=True;";
            builder.UseSqlServer(conn);
            return new LogisticsDbContext(builder.Options);
        }
    }
}