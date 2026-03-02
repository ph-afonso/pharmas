# =============================================
# Install-WindowsService.ps1
# Instala o Nexus.Automacao.Pharmas.Worker como Windows Service
# Executar como Administrador
# =============================================

param(
    [string]$ServiceName = "NexusRPAWorker",
    [string]$DisplayName = "Nexus RPA Worker",
    [string]$Description = "Servico de automacao RPA para agendamentos de entregas",
    [string]$BinaryPath = "",
    [string]$StartupType = "Automatic",
    [string]$ServiceUser = "LocalSystem"
)

$ErrorActionPreference = "Stop"

# Verificar se esta executando como administrador
$currentPrincipal = New-Object Security.Principal.WindowsPrincipal([Security.Principal.WindowsIdentity]::GetCurrent())
if (-not $currentPrincipal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    Write-Error "Este script deve ser executado como Administrador"
    exit 1
}

# Determinar caminho do binario
if ([string]::IsNullOrEmpty($BinaryPath)) {
    $ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
    $BinaryPath = Join-Path (Split-Path -Parent $ScriptDir) "bin\Release\net9.0\win-x64\publish\Nexus.Automacao.Pharmas.Worker.exe"
}

# Verificar se o arquivo existe
if (-not (Test-Path $BinaryPath)) {
    Write-Error "Arquivo nao encontrado: $BinaryPath"
    Write-Host ""
    Write-Host "Execute primeiro o comando de publicacao:"
    Write-Host "  dotnet publish -c Release -r win-x64 --self-contained true"
    exit 1
}

Write-Host "=========================================="
Write-Host "Instalando Nexus RPA Worker Service"
Write-Host "=========================================="
Write-Host "Service Name: $ServiceName"
Write-Host "Display Name: $DisplayName"
Write-Host "Binary Path:  $BinaryPath"
Write-Host "Startup Type: $StartupType"
Write-Host "=========================================="

# Verificar se servico ja existe
$existingService = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
if ($existingService) {
    Write-Host "Servico ja existe. Parando e removendo..."

    if ($existingService.Status -eq "Running") {
        Stop-Service -Name $ServiceName -Force
        Start-Sleep -Seconds 2
    }

    sc.exe delete $ServiceName
    Start-Sleep -Seconds 2
}

# Criar servico usando sc.exe
Write-Host "Criando servico..."
$binPathEscaped = "`"$BinaryPath`""
sc.exe create $ServiceName binPath= $binPathEscaped start= auto DisplayName= "$DisplayName"

if ($LASTEXITCODE -ne 0) {
    Write-Error "Falha ao criar servico. Exit code: $LASTEXITCODE"
    exit $LASTEXITCODE
}

# Configurar descricao
sc.exe description $ServiceName "$Description"

# Configurar recuperacao (reiniciar apos falha)
Write-Host "Configurando politica de recuperacao..."
sc.exe failure $ServiceName reset= 86400 actions= restart/5000/restart/10000/restart/30000

# Configurar dependencias (se necessario)
# sc.exe config $ServiceName depend= "Tcpip/Dnscache"

Write-Host ""
Write-Host "=========================================="
Write-Host "Servico instalado com sucesso!"
Write-Host "=========================================="
Write-Host ""
Write-Host "Comandos uteis:"
Write-Host "  Iniciar:  Start-Service $ServiceName"
Write-Host "  Parar:    Stop-Service $ServiceName"
Write-Host "  Status:   Get-Service $ServiceName"
Write-Host "  Logs:     Get-EventLog -LogName Application -Source $ServiceName -Newest 50"
Write-Host ""

# Perguntar se deseja iniciar
$response = Read-Host "Deseja iniciar o servico agora? (S/N)"
if ($response -eq "S" -or $response -eq "s") {
    Write-Host "Iniciando servico..."
    Start-Service -Name $ServiceName
    Start-Sleep -Seconds 2
    Get-Service -Name $ServiceName | Format-Table Name, Status, StartType -AutoSize
}
