# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar apenas os ficheiros de projeto primeiro
COPY ["SimulatorHost/SimulatorHost.csproj", "SimulatorHost/"]
COPY ["Shared/Shared.csproj", "Shared/"]

# Restaurar dependências
RUN dotnet restore "SimulatorHost/SimulatorHost.csproj"

# Copiar o resto do código para o contexto
COPY . .

# Publicar em Release
WORKDIR "/src/SimulatorHost"
RUN dotnet publish "SimulatorHost.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/runtime:9.0 AS final
WORKDIR /app

# Copiar artefactos publicados
COPY --from=build /app/publish .

# Criar utilizador não-root
RUN adduser --disabled-password --gecos "" appuser && chown -R appuser /app
USER appuser

# Variáveis de ambiente genéricas para o simulador
ENV METER_TYPE=solar
ENV METER_ID=default-001
ENV RABBITMQ__HOST=rabbitmq
ENV RABBITMQ__PORT=5672

# Entry point
ENTRYPOINT ["dotnet", "SimulatorHost.dll"]
