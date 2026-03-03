using Logistics.Api;
using Logistics.Api.Services;
using Logistics.Api.Startup;
using Logistics.Domain.Interfaces;
using Logistics.Infrastructure.Data;
using Logistics.Shared.Middleware;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Logistics.Api.Startup;

public class Startup
{
    public IConfiguration Configuration { get; }
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    //public void ConfigureServices(IServiceCollection services)
    //{
    //    services.AddControllers();
    //    services.AddDatabase(Configuration);
    //    services.AddSwaggerDocs();
    //    services.AddSerilogLogging();

    //    services.AddScoped<IShipmentService, ShipmentService>();
    //    services.AddScoped<IClientService, ClientService>();
    //    services.AddScoped<IVehicleService, VehicleService>();
    //}
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();

        // DbContext
        services.AddDatabase(Configuration);

        // Swagger, Logging
        services.AddSwaggerDocs();
        services.AddSerilogLogging();

        // Register application services
        services.AddScoped<IShipmentService, ShipmentService>();
        services.AddScoped<IClientService, ClientService>();   // <-- add this
        services.AddScoped<IVehicleService, VehicleService>();
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env, LogisticsDbContext db)
    {
        db.Database.Migrate();

        app.UseMiddleware<RequestResponseLoggingMiddleware>();
        app.UseMiddleware<GlobalExceptionMiddleware>();

        if (env.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseRouting();
        app.UseAuthorization();
        app.UseEndpoints(endpoints => endpoints.MapControllers());
    }
}