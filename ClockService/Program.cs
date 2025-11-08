using ClockService;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

Host.CreateDefaultBuilder(args)
    .ConfigureServices((ctx, services) =>
    {
        // 1) Bind às opções do RabbitMQ (appsettings.json -> "RabbitMQ")
        services.Configure<RabbitConfig>(ctx.Configuration.GetSection("RabbitMQ"));

        // 2) Regista o serviço com factory assíncrona (síncrona na entrada do DI)
        services.AddSingleton<IRabbitMqService>(sp =>
            RabbitMqService.CreateAsync(
                sp.GetRequiredService<ILogger<RabbitMqService>>(),
                sp.GetRequiredService<IOptionsMonitor<RabbitConfig>>()
            ).GetAwaiter().GetResult());

        // 3) O worker/hosted service que usa o IRabbitMqService (se já tiveres, mantém)
        services.AddHostedService<ClockWorker>();
    })
    .Build()
    .Run();