using Microsoft.EntityFrameworkCore;

using StranaKart.Infrastructure.Data;
using StranaKart.Services;

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Logging.AddConsole();
builder.Services.AddHostedService<TerminalImportWorker>();
builder.Services.AddDbContext<MyDbContext>(options =>
    options.UseNpgsql(connectionString));

var host = builder.Build();

using (var scope = host.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MyDbContext>();
    await db.Database.MigrateAsync();
}

await host.RunAsync();
