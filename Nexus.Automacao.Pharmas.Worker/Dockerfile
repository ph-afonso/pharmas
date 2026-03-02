# =============================================
# Dockerfile - Nexus.Automacao.Pharmas.Worker
# Multi-stage build for .NET 10.0 Worker Service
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
RUN dotnet build "Nexus.Automacao.Pharmas.Worker.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "Nexus.Automacao.Pharmas.Worker.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/playwright/dotnet:v1.49.0-noble AS final
WORKDIR /app

# Install additional dependencies for Chromium
RUN apt-get update && apt-get install -y \
    fonts-liberation \
    libasound2 \
    libatk-bridge2.0-0 \
    libatk1.0-0 \
    libcairo2 \
    libcups2 \
    libdbus-1-3 \
    libdrm2 \
    libgbm1 \
    libglib2.0-0 \
    libgtk-3-0 \
    libnspr4 \
    libnss3 \
    libpango-1.0-0 \
    libx11-6 \
    libxcb1 \
    libxcomposite1 \
    libxdamage1 \
    libxext6 \
    libxfixes3 \
    libxrandr2 \
    xdg-utils \
    && rm -rf /var/lib/apt/lists/*

# Create non-root user
RUN groupadd --gid 1000 rpaworker \
    && useradd --uid 1000 --gid rpaworker --shell /bin/bash --create-home rpaworker

# Copy published application
COPY --from=publish /app/publish .

# Create directories for logs and screenshots
RUN mkdir -p /app/logs /app/screenshots \
    && chown -R rpaworker:rpaworker /app

# Switch to non-root user
USER rpaworker

# Environment variables
ENV DOTNET_RUNNING_IN_CONTAINER=true
ENV ASPNETCORE_ENVIRONMENT=Production
ENV Screenshots__BasePath=/app/screenshots
ENV Logging__LogLevel__Default=Information

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=10s --retries=3 \
    CMD pgrep -f "Nexus.Automacao.Pharmas.Worker" || exit 1

# Install Playwright browsers
RUN pwsh -Command "playwright install chromium"

ENTRYPOINT ["dotnet", "Nexus.Automacao.Pharmas.Worker.dll"]
