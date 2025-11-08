using Energy_Meter_Simulation.Domain.Meters.Producers;
using Shared;

namespace TestEnergyMeterSimulation.Meters
{
    public class SolarFarmTests
    {
        [Fact]
        public void Create_SolarFarm_HasProducerType_And_PreservesIdentity()
        {
            var solar = new SolarFarm("Solar (Clear)", "PV Valley", SolarFarm.WeatherKind.Clear, seed: 123);

            Assert.NotNull(solar); // sanity                       // PDF: usar Assert para condições simples
            Assert.Equal(MeterType.Producer, solar.Type);
            Assert.Equal("Solar (Clear)", solar.Name);
            Assert.Equal("PV Valley", solar.Location);
        }

        [Theory] 
        [InlineData(SolarFarm.WeatherKind.Clear,       0.96, 1.04)]
        [InlineData(SolarFarm.WeatherKind.PartlyCloudy,0.60, 0.80)]
        [InlineData(SolarFarm.WeatherKind.Overcast,    0.20, 0.30)]
        public async Task Midday_Summer_Output_Respects_Weather_Range(
            SolarFarm.WeatherKind weather, double minEff, double maxEff)
        {
            // Arrange
            var solar = new SolarFarm($"Solar ({weather})", "PV Valley", weather, seed: 42);
            // 15 de julho (época não-inverno), 13:00 é o pico da curva (seno=1)
            var ts = new DateTime(2025, 7, 15, 13, 0, 0);
            var theoretical = SolarFarm.TheoreticalMaxPerInterval; // 1250 kWh
            var min = theoretical * minEff * 1.00; // season = 1 no verão
            var max = theoretical * maxEff * 1.00;

            // Act
            var kwh = await solar.GetEnergyReadingAsync(ts);

            // Assert
            Assert.InRange(kwh, min, max);
            Assert.True(kwh <= theoretical * 1.05, "Nunca deve ultrapassar o teto teórico (com jitter).");
        }

        [Fact]
        public async Task Night_And_EdgeTimes_Return_Zero()
        {
            var solar = new SolarFarm("Solar (Clear)", "PV Valley", SolarFarm.WeatherKind.Clear, seed: 7);

            // Fora do período solar
            var night1 = new DateTime(2025, 7, 15, 2, 0, 0);   // noite
            var night2 = new DateTime(2025, 7, 15, 23, 45, 0); // noite

            // Limites exatos do teu modelo: t <= 06:00 => 0, t >= 20:00 => 0
            var atSunrise = new DateTime(2025, 7, 15, 6, 0, 0);  // exactly sunrise
            var atSunset  = new DateTime(2025, 7, 15, 20, 0, 0); // exactly sunset

            Assert.Equal(0.0, await solar.GetEnergyReadingAsync(night1), 3);
            Assert.Equal(0.0, await solar.GetEnergyReadingAsync(night2), 3);
            Assert.Equal(0.0, await solar.GetEnergyReadingAsync(atSunrise), 3);
            Assert.Equal(0.0, await solar.GetEnergyReadingAsync(atSunset), 3);
        }

        [Fact]
        public async Task Winter_Reduction_Applies_At_Midday()
        {
            var solar = new SolarFarm("Solar (Clear)", "PV Valley", SolarFarm.WeatherKind.Clear, seed: 99);

            // Jan (inverno) vs Jul (verão) ambos às 13:00 (pico da forma)
            var summer = new DateTime(2025, 7, 15, 13, 0, 0);
            var winter = new DateTime(2025, 1, 15, 13, 0, 0);

            var summerKwh = await solar.GetEnergyReadingAsync(summer);
            var winterKwh = await solar.GetEnergyReadingAsync(winter);

            // Inverno ~60% do verão (dentro do jitter ±4% do céu limpo)
            // season factor = 0.60; jitter claro ∈ [0.96..1.04]; com mesma seed não garantimos o mesmo jitter,
            // por isso validamos uma janela segura (50%..70%) para tolerar jitter diferente entre chamadas.
            var ratio = (winterKwh <= 0) ? 0 : winterKwh / summerKwh;
            Assert.InRange(ratio, 0.50, 0.70);
        }

        [Fact]
        public async Task Output_Is_NonNegative_And_Bounded()
        {
            var solar = new SolarFarm("Solar (Partly)", "PV Valley", SolarFarm.WeatherKind.PartlyCloudy, seed: 1234);

            // Amostramos alguns instantes do dia
            var checkpoints = new[]
            {
                new DateTime(2025, 7, 15, 5, 45, 0),  // ainda noite → 0
                new DateTime(2025, 7, 15, 9,  0, 0),  // manhã
                new DateTime(2025, 7, 15, 13, 0, 0),  // pico
                new DateTime(2025, 7, 15, 18, 0, 0),  // tarde
                new DateTime(2025, 7, 15, 20, 0, 0),  // pôr do sol (borda) → 0
            };

            var cap = SolarFarm.TheoreticalMaxPerInterval;
            foreach (var ts in checkpoints)
            {
                var kwh = await solar.GetEnergyReadingAsync(ts);
                Assert.True(kwh >= 0.0, $"Energia negativa em {ts:o}");
                Assert.True(kwh <= cap * 1.05, $"Energia excede teto em {ts:o}");
            }
        }
    }
}
