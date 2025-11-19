using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using ProductCatalogue.Function.Data; // your DbContext namespace

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()   // ✔ Required for isolated functions

    .ConfigureAppConfiguration((context, config) =>
    {
        config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
        config.AddJsonFile("local.settings.json", optional: true, reloadOnChange: true);
        config.AddEnvironmentVariables();
    })

    .ConfigureServices((context, services) =>
    {
        var conn = context.Configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<AppDBContext>(options =>
            options.UseSqlServer(conn));
    })

    .Build();

await host.RunAsync();
