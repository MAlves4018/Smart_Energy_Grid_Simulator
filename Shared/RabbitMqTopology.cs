namespace Shared;

/*
 * Summary:
 *     Central definition of the RabbitMQ topology used by all processes.
 *
 * Responsibilities:
 *     - Defines the canonical exchange and queue names for the distributed
 *       energy grid simulation (time, readings, registry, balance).
 *     - Provides helper methods to build routing keys for energy readings
 *       based on meter type (production vs. consumption) and meter id.
 *
 * Why this exists:
 *     Keeping all AMQP names in a single place avoids hard-coded string
 *     literals scattered across services and ensures consistency with the
 *     assignment's required exchange/queue layout.
 */

public static class RabbitMqTopology
{
    // Exchanges
    public const string TimeExchange      = "energy.time.tick";
    public const string ReadingsExchange  = "energy.readings";
    public const string RegistryExchange  = "energy.registry";
    public const string BalanceExchange   = "energy.balance";

    // Aggregator queues
    public const string AggregatorReadingsQueue = "energy.aggregator.readings";
    public const string AggregatorRegistryQueue = "energy.aggregator.registry";

    // Routing key patterns (topic)
    public static string ReadingRoutingKey(MeterType type, string meterId)
        => type == MeterType.Producer
            ? $"energy.readings.production.{meterId}"
            : $"energy.readings.consumption.{meterId}";
}