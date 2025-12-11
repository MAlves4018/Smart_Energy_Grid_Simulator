# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar csproj para melhor caching
COPY ["Aggregator/Aggregator.csproj", "Aggregator/"]
COPY ["Shared/Shared.csproj", "Shared/"]

# Restaurar dependências
RUN dotnet restore "Aggregator/Aggregator.csproj"

# Copiar o resto do código
COPY . .

# Publicar em Release
WORKDIR "/src/Aggregator"
RUN dotnet publish "Aggregator.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/runtime:9.0 AS final
WORKDIR /app

# Copiar artefactos publicados
COPY --from=build /app/publish .

# Criar utilizador não-root
RUN adduser --disabled-password --gecos "" appuser && chown -R appuser /app
USER appuser

# Porta do endpoint de métricas
EXPOSE 8081

# Variáveis de ambiente para RabbitMQ (podem ser override no compose)
ENV RABBITMQ__HOST=rabbitmq
ENV RABBITMQ__PORT=5672

# Entry point
ENTRYPOINT ["dotnet", "Aggregator.dll"]
