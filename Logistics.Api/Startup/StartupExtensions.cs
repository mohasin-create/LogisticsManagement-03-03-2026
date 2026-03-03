using Logistics.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Serilog;

namespace Logistics.Api.Startup
{
    public static class StartupExtensions
    {
        //public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration config)
        //{
        //    services.AddDbContext<LogisticsDbContext>(options =>
        //        options.UseSqlServer(config.GetConnectionString("LogisticsDb")));
        //    return services;
        //}
        public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<LogisticsDbContext>(options =>
                options.UseSqlServer(config.GetConnectionString("LogisticsDb")));
            return services;
        }

        public static IServiceCollection AddSwaggerDocs(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Logistics API", Version = "v1" });
            });
            return services;
        }

        public static IServiceCollection AddSerilogLogging(this IServiceCollection services)
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.Console()
                .WriteTo.File("logs/logistics-api.log", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            services.AddLogging(lb => lb.AddSerilog(dispose: true));
            return services;
        }
    }
}
