# =============================================
# Publish-Worker.ps1
# Compila e publica o Nexus.Automacao.Pharmas.Worker
# =============================================

param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [switch]$SelfContained = $true,
    [switch]$InstallPlaywright = $false
)

$ErrorActionPreference = "Stop"
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$ProjectDir = Split-Path -Parent $ScriptDir
$SolutionDir = Split-Path -Parent $ProjectDir
$OutputDir = Join-Path $ProjectDir "bin\$Configuration\net10.0\$Runtime\publish"

Write-Host "=========================================="
Write-Host "Publicando Nexus.Automacao.Pharmas.Worker"
Write-Host "=========================================="
Write-Host "Configuration: $Configuration"
Write-Host "Runtime:       $Runtime"
Write-Host "Self-Contained: $SelfContained"
Write-Host "Output Dir:    $OutputDir"
Write-Host "=========================================="

# Navegar para o diretorio do projeto
Push-Location $ProjectDir

try {
    # Limpar builds anteriores
    Write-Host ""
    Write-Host "[1/4] Limpando builds anteriores..."
    dotnet clean -c $Configuration

    # Restaurar pacotes
    Write-Host ""
    Write-Host "[2/4] Restaurando pacotes NuGet..."
    dotnet restore

    # Publicar
    Write-Host ""
    Write-Host "[3/4] Publicando aplicacao..."
    if ($SelfContained) {
        dotnet publish -c $Configuration -r $Runtime --self-contained true -p:PublishSingleFile=false
    } else {
        dotnet publish -c $Configuration -r $Runtime --self-contained false
    }

    if ($LASTEXITCODE -ne 0) {
        Write-Error "Falha ao publicar. Exit code: $LASTEXITCODE"
        exit $LASTEXITCODE
    }

    # Instalar browsers do Playwright
    if ($InstallPlaywright) {
        Write-Host ""
        Write-Host "[4/4] Instalando browsers do Playwright..."
        $playwrightPs1 = Join-Path $OutputDir ".playwright\package\bin\reinstall_chrome_stable_win.ps1"

        # Usar o CLI do Playwright
        Push-Location $OutputDir
        try {
            pwsh -Command "& { .\.playwright\package\cli.js install chromium }"
        } finally {
            Pop-Location
        }
    } else {
        Write-Host ""
        Write-Host "[4/4] Pulando instalacao do Playwright (use -InstallPlaywright para instalar)"
    }

    Write-Host ""
    Write-Host "=========================================="
    Write-Host "Publicacao concluida com sucesso!"
    Write-Host "=========================================="
    Write-Host ""
    Write-Host "Arquivos publicados em:"
    Write-Host "  $OutputDir"
    Write-Host ""
    Write-Host "Proximos passos:"
    Write-Host "  1. Configurar appsettings.Production.json com credenciais reais"
    Write-Host "  2. Copiar arquivos para servidor de producao"
    Write-Host "  3. Instalar browsers do Playwright: playwright install chromium"
    Write-Host "  4. Executar Install-WindowsService.ps1 como Administrador"
    Write-Host ""

    # Listar arquivos principais
    Write-Host "Arquivos principais:"
    Get-ChildItem $OutputDir -Filter "*.exe" | Format-Table Name, Length -AutoSize
    Get-ChildItem $OutputDir -Filter "appsettings*.json" | Format-Table Name, Length -AutoSize

} finally {
    Pop-Location
}
