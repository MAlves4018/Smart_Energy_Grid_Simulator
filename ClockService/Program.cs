using ClockService;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared.Messages;   // ⬅️ IMPORTANTE: interface vem do Shared

/*
 * Summary:
 *     Bootstrap code for the centralized ClockService console application.
 *
 * Responsibilities:
 *     - Create the default .NET generic host.
 *     - Bind the "RabbitMQ" configuration section to RabbitConfig.
 *     - Register RabbitMqService as the concrete implementation of
 *       IRabbitMqService (singleton).
 *     - Register ClockWorker as the hosted background service that
 *       publishes ticks.
 *
 * Why this exists:
 *     This is the hosting setup that turns the clock logic into a
 *     long-running process. Switching to another clock implementation
 *     (e.g. TickPublisherHostedService or ClockHostedService) only
 *     requires changing the hosted service registration here.
 */

Host.CreateDefaultBuilder(args)
    .ConfigureServices((ctx, services) =>
    {
        //appsettings.json -> "RabbitMQ"
        services.Configure<RabbitConfig>(ctx.Configuration.GetSection("RabbitMQ"));

        //Registers service
        services.AddSingleton<IRabbitMqService>(sp =>
            RabbitMqService.CreateAsync(
                sp.GetRequiredService<ILogger<RabbitMqService>>(),
                sp.GetRequiredService<IOptionsMonitor<RabbitConfig>>()
            ).GetAwaiter().GetResult());
        services.AddHostedService<ClockWorker>();
    })
    .Build()
    .Run();