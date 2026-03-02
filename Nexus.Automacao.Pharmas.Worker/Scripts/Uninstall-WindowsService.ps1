# =============================================
# Uninstall-WindowsService.ps1
# Remove o Nexus.Automacao.Pharmas.Worker Windows Service
# Executar como Administrador
# =============================================

param(
    [string]$ServiceName = "NexusRPAWorker"
)

$ErrorActionPreference = "Stop"

# Verificar se esta executando como administrador
$currentPrincipal = New-Object Security.Principal.WindowsPrincipal([Security.Principal.WindowsIdentity]::GetCurrent())
if (-not $currentPrincipal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
    Write-Error "Este script deve ser executado como Administrador"
    exit 1
}

Write-Host "=========================================="
Write-Host "Removendo Nexus RPA Worker Service"
Write-Host "=========================================="

# Verificar se servico existe
$existingService = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
if (-not $existingService) {
    Write-Host "Servico '$ServiceName' nao encontrado."
    exit 0
}

Write-Host "Service Name: $ServiceName"
Write-Host "Status:       $($existingService.Status)"
Write-Host "=========================================="

# Confirmar remocao
$response = Read-Host "Confirma a remocao do servico? (S/N)"
if ($response -ne "S" -and $response -ne "s") {
    Write-Host "Operacao cancelada."
    exit 0
}

# Parar servico se estiver rodando
if ($existingService.Status -eq "Running") {
    Write-Host "Parando servico..."
    Stop-Service -Name $ServiceName -Force
    Start-Sleep -Seconds 3
}

# Remover servico
Write-Host "Removendo servico..."
sc.exe delete $ServiceName

if ($LASTEXITCODE -eq 0) {
    Write-Host ""
    Write-Host "=========================================="
    Write-Host "Servico removido com sucesso!"
    Write-Host "=========================================="
} else {
    Write-Error "Falha ao remover servico. Exit code: $LASTEXITCODE"
    exit $LASTEXITCODE
}
