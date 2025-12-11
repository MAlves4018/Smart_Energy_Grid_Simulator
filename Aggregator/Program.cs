using Aggregator;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

/*
 * Summary:
 *     Bootstrap code for the Grid Aggregator console application.
 *
 * Responsibilities:
 *     - Create the default .NET generic host.
 *     - Load configuration from appsettings.json (if present).
 *     - Register GridAggregatorService as a hosted background service.
 *     - Configure logging to write to the console.
 *
 * Why this exists:
 *     This is the minimal hosting setup needed to run the grid aggregation
 *     logic as a long-running console process, following the standard
 *     Microsoft.Extensions.Hosting pattern.
 */

await Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((ctx, cfg) =>
    {
        cfg.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
    })
    .ConfigureServices((ctx, services) =>
    {
        services.AddHostedService<GridAggregatorService>();
    })
    .ConfigureLogging(logging =>
    {
        logging.ClearProviders();
        logging.AddConsole();
    })
    .RunConsoleAsync();