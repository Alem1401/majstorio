using DotNetEnv;
using Majstorio.Services.Database;
using Majstorio.Worker;
using Microsoft.EntityFrameworkCore;

Env.TraversePath().NoClobber().Load();

var builder = Host.CreateApplicationBuilder(args);

if (string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("DefaultConnection")))
    throw new InvalidOperationException(
        "ConnectionStrings__DefaultConnection is not configured. Copy .env.example to .env and fill in the values.");

builder.Services.AddDbContext<MajstorioDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHostedService<NotificationConsumer>();
builder.Services.AddHostedService<EmailConsumer>();

await builder.Build().RunAsync();
