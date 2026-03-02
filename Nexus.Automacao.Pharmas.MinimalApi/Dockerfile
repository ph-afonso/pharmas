# =============================================
# Dockerfile - Nexus.Automacao.Pharmas.MinimalApi
# Multi-stage build for .NET 10.0 Minimal API
# =============================================

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj files and restore
COPY ["Nexus.Automacao.Pharmas.MinimalApi/Nexus.Automacao.Pharmas.MinimalApi.csproj", "Nexus.Automacao.Pharmas.MinimalApi/"]
COPY ["Nexus.Automacao.Pharmas.Library/Nexus.Automacao.Pharmas.Library.csproj", "Nexus.Automacao.Pharmas.Library/"]
COPY ["Nexus.Automacao.Pharmas.Shared/Nexus.Automacao.Pharmas.Shared.csproj", "Nexus.Automacao.Pharmas.Shared/"]
RUN dotnet restore "Nexus.Automacao.Pharmas.MinimalApi/Nexus.Automacao.Pharmas.MinimalApi.csproj"

# Copy everything and build
COPY . .
WORKDIR "/src/Nexus.Automacao.Pharmas.MinimalApi"
RUN dotnet build "Nexus.Automacao.Pharmas.MinimalApi.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "Nexus.Automacao.Pharmas.MinimalApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Create non-root user
RUN groupadd --gid 1000 rpaapi \
    && useradd --uid 1000 --gid rpaapi --shell /bin/bash --create-home rpaapi

# Copy published application
COPY --from=publish /app/publish .

# Create logs directory
RUN mkdir -p /app/logs && chown -R rpaapi:rpaapi /app

# Switch to non-root user
USER rpaapi

# Environment variables
ENV DOTNET_RUNNING_IN_CONTAINER=true
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080

# Expose port
EXPOSE 8080

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=5s --retries=3 \
    CMD curl --fail http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "Nexus.Automacao.Pharmas.MinimalApi.dll"]
