# =============================================
# Dockerfile - Nexus.Automacao.Pharmas.Worker
# Multi-stage build for .NET 10.0 Worker + Playwright
# =============================================

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj files and restore
COPY ["Nexus.Automacao.Pharmas.Worker/Nexus.Automacao.Pharmas.Worker.csproj", "Nexus.Automacao.Pharmas.Worker/"]
COPY ["Nexus.Automacao.Pharmas.Library/Nexus.Automacao.Pharmas.Library.csproj", "Nexus.Automacao.Pharmas.Library/"]
COPY ["Nexus.Automacao.Pharmas.Automation/Nexus.Automacao.Pharmas.Automation.csproj", "Nexus.Automacao.Pharmas.Automation/"]
COPY ["Nexus.Automacao.Pharmas.Shared/Nexus.Automacao.Pharmas.Shared.csproj", "Nexus.Automacao.Pharmas.Shared/"]
RUN dotnet restore "Nexus.Automacao.Pharmas.Worker/Nexus.Automacao.Pharmas.Worker.csproj"

# Copy everything and build
COPY . .
WORKDIR "/src/Nexus.Automacao.Pharmas.Worker"
RUN dotnet publish "Nexus.Automacao.Pharmas.Worker.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble AS final
WORKDIR /app

# Copy published application
COPY --from=build /app/publish .

# Install Playwright Chromium + system dependencies using the bundled Node CLI
ENV PLAYWRIGHT_BROWSERS_PATH=/ms-playwright
RUN ./.playwright/node/linux-x64/node ./.playwright/package/cli.js install --with-deps chromium

# Create non-root user
RUN groupadd --gid 1001 rpaworker \
    && useradd --uid 1001 --gid rpaworker --shell /bin/bash --create-home rpaworker

# Create directories for logs, screenshots and tratativas storage
RUN mkdir -p /app/logs /app/screenshots /app/storage/repository \
    && chown -R rpaworker:rpaworker /app /ms-playwright

# Switch to non-root user
USER rpaworker

# Environment variables
ENV DOTNET_RUNNING_IN_CONTAINER=true
ENV ASPNETCORE_ENVIRONMENT=Production
ENV Screenshots__BasePath=/app/screenshots
ENV TRATATIVAS_BASE_PATH_REPO=/app/storage/repository
ENV Logging__LogLevel__Default=Information

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=15s --retries=3 \
    CMD pgrep -f "Nexus.Automacao.Pharmas.Worker" || exit 1

ENTRYPOINT ["dotnet", "Nexus.Automacao.Pharmas.Worker.dll"]
