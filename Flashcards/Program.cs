using Flashcards.DataSource;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TeamPulseConsole.Extensions;

var builder = Host.CreateApplicationBuilder();

builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

var connectionString = builder.Configuration.GetConnectionString("SQLServerConnection");
Console.WriteLine($"Connection string: {connectionString}");
// Register services
builder.Services.AddCustomServices();
builder.Services.AddDatabase(connectionString);

builder.Logging.ClearProviders();                // optional: start fresh
builder.Logging.AddConsole();                    // log to console
builder.Logging.SetMinimumLevel(LogLevel.Information); // or LogLevel.Debug

// Build the host, which finalizes configuration and prepares the DI container
using var host = builder.Build();

// Retrieve the main menu service from the DI container
var init = host.Services.GetRequiredService<SqlServerConnectionFactory>();
init.InitializeDatabase();
