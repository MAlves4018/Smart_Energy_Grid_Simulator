# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar apenas os ficheiros de projeto primeiro (para melhor caching)
COPY ["ClockService/ClockService.csproj", "ClockService/"]
COPY ["Shared/Shared.csproj", "Shared/"]

# Restaurar dependências
RUN dotnet restore "ClockService/ClockService.csproj"

# Copiar o resto do código
COPY . .

# Publicar em Release (sem AppHost para reduzir tamanho)
WORKDIR "/src/ClockService"
RUN dotnet publish "ClockService.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/runtime:9.0 AS final
WORKDIR /app

# Copiar artefactos publicados do estágio de build
COPY --from=build /app/publish .

# Criar utilizador não-root
RUN adduser --disabled-password --gecos "" appuser && chown -R appuser /app
USER appuser

# Porta do health endpoint
EXPOSE 8080

# Entry point
ENTRYPOINT ["dotnet", "ClockService.dll"]
