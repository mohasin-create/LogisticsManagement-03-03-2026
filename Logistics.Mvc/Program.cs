using Logistics.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient("LogisticsApi", client =>
{
    client.BaseAddress = new Uri("https://localhost:7037/");
});
// add IHttpContextAccessor so we can read cookies in a delegating handler
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<Logistics.Mvc.Handlers.ApiAuthHandler>();
builder.Services.AddHttpClient("LogisticsApiWithAuth", client =>
{
    client.BaseAddress = new Uri("https://localhost:7037/");
}).AddHttpMessageHandler<Logistics.Mvc.Handlers.ApiAuthHandler>();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });
// Register DbContext for MVC
//builder.Services.AddDbContext<LogisticsDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("LogisticsDb")));

// Add MVC services
builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();

// Add services to the container.
//builder.Services.AddControllersWithViews();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseStaticFiles();

//app.UseRouting();

//app.UseAuthorization();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");
//
//app.Run();
