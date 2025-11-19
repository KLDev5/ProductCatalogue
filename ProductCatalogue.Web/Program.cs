using Microsoft.EntityFrameworkCore;
using ProductCatalogue.Web.Data;
using Azure.Messaging.ServiceBus;
using ProductCatalogue.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add EF Core (SQL connection)
builder.Services.AddDbContext<AppDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddRazorPages();
builder.Services.AddSingleton<ServiceBusService>();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();
app.Run();
