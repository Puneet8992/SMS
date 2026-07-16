using Microsoft.EntityFrameworkCore;
using SafetyManagementSystem.Data;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using System.Net;
using System.Net.Sockets;

var builder = WebApplication.CreateBuilder(args);

static int GetAvailablePort(int preferredPort)
{
    for (var port = preferredPort; port < preferredPort + 20; port++)
    {
        var listener = new TcpListener(IPAddress.Loopback, port);
        try
        {
            listener.Start();
            listener.Stop();
            return port;
        }
        catch (SocketException)
        {
            // Try the next port.
        }
    }

    return preferredPort;
}

var preferredPort = 5003;
var portSetting = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(portSetting) && int.TryParse(portSetting, out var configuredPort))
{
    preferredPort = configuredPort;
}

var resolvedPort = GetAvailablePort(preferredPort);
var url = $"http://127.0.0.1:{resolvedPort}";
builder.WebHost.UseUrls(url);

builder.Services.AddRazorPages();

var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connStr))
{
    connStr = "Data Source=hazardreports.db";
}

var provider = builder.Configuration["Database:Provider"] ?? builder.Configuration["DatabaseProvider"] ?? "MySql";

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (string.Equals(provider, "SqlServer", StringComparison.OrdinalIgnoreCase))
    {
        options.UseSqlServer(connStr);
    }
    else if (string.Equals(provider, "Sqlite", StringComparison.OrdinalIgnoreCase))
    {
        options.UseSqlite(connStr);
    }
    else
    {
        options.UseMySql(connStr, ServerVersion.AutoDetect(connStr));
    }
});

var app = builder.Build();

// Apply any pending migrations at startup to keep the SQLite schema in sync
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.Migrate();
        logger.LogInformation("Applied pending database migrations.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Database migration failed.");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();

app.MapRazorPages();

app.Run();
