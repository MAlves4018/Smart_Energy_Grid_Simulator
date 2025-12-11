using System.Collections.Generic;
using ClockService;
using Energy_Meter_Simulation.Domain.Meters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared;
using Shared.Messages;
using SimulatorHost;

/*
 * Summary:
 *     Bootstrap code for the simulator host console application.
 *
 * Responsibilities:
 *     - Create the default .NET generic host.
 *     - Load configuration from appsettings.json.
 *     - Map command-line arguments (--meter, --id, --name) into the "Meter"
 *       configuration section (MeterRuntimeOptions).
 *     - Bind the "RabbitMQ" configuration section to RabbitConfig and
 *       register RabbitMqService as IRabbitMqService.
 *     - Register meter-related options (MeterConfiguration) and domain
 *       services via AddEnergySimulation().
 *     - Register MeterRuntimeOptions and the MeterSimulatorService as a
 *       hosted background service.
 *
 * Why this exists:
 *     This is the hosting and configuration setup that turns a single
 *     meter simulator into a configurable console process. Different meter
 *     instances can be started simply by changing command-line arguments
 *     or configuration, without touching any code.
 */

await Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((ctx, cfg) =>
    {
        // Config de base
        cfg.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
        
        // dotnet run --project SimulatorHost -- --meter hydro --id hydro-001
        cfg.AddCommandLine(args, new Dictionary<string, string>
        {
            // switch   -> config key
            ["--meter"] = "Meter:Type",
            ["--id"]    = "Meter:Id",
            ["--name"]  = "Meter:Name"
        });
    })
    .ConfigureServices((ctx, services) =>
    {
        services.AddOptions();

        // RabbitMQ options (usa RabbitConfig do ClockService)
        services.Configure<RabbitConfig>(ctx.Configuration.GetSection("RabbitMQ"));

        // RabbitMqService do ClockService, mas interface de Shared.Messages
        services.AddSingleton<IRabbitMqService>(sp =>
            RabbitMqService.CreateAsync(
                sp.GetRequiredService<ILogger<RabbitMqService>>(),
                sp.GetRequiredService<IOptionsMonitor<RabbitConfig>>()
            ).GetAwaiter().GetResult());

        // IOptions<MeterConfiguration>
        services.Configure<MeterConfiguration>(_ => { });
        
        // Register meters
        services.AddEnergySimulation();

        // Connects section "Meter"to options used in MeterSimulatorService
        services.Configure<MeterRuntimeOptions>(ctx.Configuration.GetSection("Meter"));

        // Hosted service que liga ticks → meters → readings
        services.AddHostedService<MeterSimulatorService>();
    })
    .ConfigureLogging(log =>
    {
        log.ClearProviders();
        log.AddConsole();
    })
    .RunConsoleAsync();
