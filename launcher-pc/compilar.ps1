# Script para compilar o Launcher PC
# Requer .NET 8.0 SDK

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Creator Hub - Compilar Launcher PC" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Verificar .NET SDK
Write-Host "Verificando .NET SDK..." -ForegroundColor Yellow
if (Get-Command dotnet -ErrorAction SilentlyContinue) {
    $dotnetVersion = dotnet --version
    Write-Host "✓ .NET SDK encontrado: $dotnetVersion" -ForegroundColor Green
} else {
    Write-Host "❌ .NET SDK não encontrado!" -ForegroundColor Red
    Write-Host ""
    Write-Host "Por favor, instale o .NET 8.0 SDK:" -ForegroundColor Yellow
    Write-Host "1. Acesse: https://dotnet.microsoft.com/download" -ForegroundColor White
    Write-Host "2. Baixe e instale o .NET 8.0 SDK" -ForegroundColor White
    Write-Host "3. Execute este script novamente" -ForegroundColor White
    Write-Host ""
    exit 1
}

Write-Host ""
Write-Host "Limpando builds anteriores..." -ForegroundColor Yellow
dotnet clean -c Release 2>&1 | Out-Null

Write-Host ""
Write-Host "Restaurando pacotes NuGet..." -ForegroundColor Yellow
dotnet restore 2>&1 | Out-Null

Write-Host ""
Write-Host "Compilando em modo Release..." -ForegroundColor Yellow
Write-Host "Isso pode levar alguns minutos..." -ForegroundColor Gray

$buildResult = dotnet build -c Release 2>&1

if ($LASTEXITCODE -ne 0) {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Red
    Write-Host "  ✗ Erro ao compilar" -ForegroundColor Red
    Write-Host "========================================" -ForegroundColor Red
    Write-Host ""
    Write-Host $buildResult -ForegroundColor Red
    exit 1
}

# Verificar se o executável foi gerado
$exePath = "bin\Release\net8.0-windows\CreatorHubLauncher.exe"
if (Test-Path $exePath) {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "  ✓ Compilação concluída com sucesso!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    
    $fileInfo = Get-Item $exePath
    $fileSizeMB = [math]::Round($fileInfo.Length / 1MB, 2)
    Write-Host "Executável gerado: $($fileInfo.FullName)" -ForegroundColor Cyan
    Write-Host "Tamanho: $fileSizeMB MB" -ForegroundColor Gray
    Write-Host ""
    
    Write-Host "Próximos passos:" -ForegroundColor Yellow
    Write-Host "1. Teste o launcher executando o .exe" -ForegroundColor White
    Write-Host "2. Crie um instalador usando Inno Setup" -ForegroundColor White
    Write-Host "3. Distribua o launcher para os usuários" -ForegroundColor White
    Write-Host ""
    
    $openFolder = Read-Host "Deseja abrir a pasta do executável? (S/N)"
    if ($openFolder -eq "S" -or $openFolder -eq "s") {
        explorer.exe (Split-Path (Resolve-Path $exePath).Path)
    }
} else {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Red
    Write-Host "  ✗ Executável não encontrado" -ForegroundColor Red
    Write-Host "========================================" -ForegroundColor Red
    Write-Host ""
    Write-Host "Verifique os erros acima." -ForegroundColor Yellow
    exit 1
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Compilação concluída!" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan



