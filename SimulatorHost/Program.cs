using ClockService;
using Energy_Meter_Simulation.Domain.Meters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shared;
using Shared.Messages;
using IRabbitMqService = ClockService.IRabbitMqService;

await Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration(cfg => cfg.AddJsonFile("appsettings.json", optional:false, reloadOnChange:true))
    .ConfigureServices((ctx, services) =>
    {
        services.AddOptions();
        services.Configure<RabbitConfig>(ctx.Configuration.GetSection("RabbitMQ"));
        services.AddSingleton<IRabbitMqService, RabbitMqService>();

        // DI dos teus meters (podes reutilizar o AddEnergySimulation que já tens)
        services.AddEnergySimulation(); // o teu extension method

        // Hosted service que liga meter + adapter
        services.AddHostedService<MeterSimulatorService>();
    })
    .RunConsoleAsync();