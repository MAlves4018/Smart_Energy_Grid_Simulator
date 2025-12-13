using Aggregator;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shared.Configuration;

var builder = Host.CreateApplicationBuilder(args);

// Bind RabbitMQ options from configuration/environment.
// Env vars like RabbitMQ__Host map to section "RabbitMQ": { "Host": "..." }
builder.Services.Configure<RabbitMqOptions>(
    builder.Configuration.GetSection("RabbitMQ"));

// Hosted service
builder.Services.AddHostedService<GridAggregatorService>();

var host = builder.Build();
await host.RunAsync();