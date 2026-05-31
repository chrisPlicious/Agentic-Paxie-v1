FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 5000

# Install PostgreSQL client libs + healthcheck tooling
RUN apt-get update && apt-get install -y --no-install-recommends \
    libpq-dev \
    curl \
    && rm -rf /var/lib/apt/lists/*

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["NPaxAIChatAssistant.Api.csproj", "./"]
RUN dotnet restore "NPaxAIChatAssistant.Api.csproj"
COPY . .
RUN dotnet build "NPaxAIChatAssistant.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "NPaxAIChatAssistant.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Healthcheck verifies server is accepting connections
HEALTHCHECK --interval=30s --timeout=10s --start-period=40s --retries=3 \
    CMD curl -so /dev/null http://localhost:5000/ || exit 1

# Run as non-root
USER 1000

ENTRYPOINT ["dotnet", "NPaxAIChatAssistant.Api.dll"]
