# Script para testar o Creator Hub
# Este script compila e instala o app no dispositivo/emulador conectado

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Creator Hub - Teste do App" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Verificar se há dispositivo conectado
Write-Host "Verificando dispositivos conectados..." -ForegroundColor Yellow
$devices = adb devices 2>$null
if ($LASTEXITCODE -ne 0) {
    Write-Host "⚠ ADB não encontrado. Certifique-se de que o Android SDK está instalado." -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Opções:" -ForegroundColor Cyan
    Write-Host "1. Instale o Android Studio (inclui ADB)" -ForegroundColor White
    Write-Host "2. Ou adicione o Android SDK Platform Tools ao PATH" -ForegroundColor White
    Write-Host ""
    Write-Host "Continuando com build apenas..." -ForegroundColor Yellow
    $hasDevice = $false
} else {
    $deviceCount = ($devices | Select-String "device$" | Measure-Object).Count
    if ($deviceCount -gt 0) {
        Write-Host "✓ $deviceCount dispositivo(s) encontrado(s)" -ForegroundColor Green
        $hasDevice = $true
    } else {
        Write-Host "⚠ Nenhum dispositivo conectado" -ForegroundColor Yellow
        Write-Host ""
        Write-Host "Conecte um dispositivo Android via USB ou inicie um emulador." -ForegroundColor White
        Write-Host "Depois execute este script novamente." -ForegroundColor White
        Write-Host ""
        $hasDevice = $false
    }
}

Write-Host ""
Write-Host "Limpando builds anteriores..." -ForegroundColor Yellow
if (Test-Path "gradlew.bat") {
    .\gradlew.bat clean 2>&1 | Out-Null
} elseif (Get-Command gradle -ErrorAction SilentlyContinue) {
    gradle clean 2>&1 | Out-Null
} else {
    Write-Host "⚠ Gradle não encontrado. Certifique-se de ter o Gradle instalado." -ForegroundColor Yellow
    Write-Host "Ou abra o projeto no Android Studio e use 'Build > Clean Project'" -ForegroundColor White
    exit 1
}

Write-Host ""
Write-Host "Compilando o app (modo Debug)..." -ForegroundColor Yellow
Write-Host "Isso pode levar alguns minutos na primeira vez..." -ForegroundColor Gray

if (Test-Path "gradlew.bat") {
    $buildResult = .\gradlew.bat assembleDebug 2>&1
} else {
    $buildResult = gradle assembleDebug 2>&1
}

if ($LASTEXITCODE -ne 0) {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Red
    Write-Host "  ✗ Erro ao compilar o app" -ForegroundColor Red
    Write-Host "========================================" -ForegroundColor Red
    Write-Host ""
    Write-Host $buildResult -ForegroundColor Red
    exit 1
}

# Verificar se o APK foi gerado
$apkPath = "app\build\outputs\apk\debug\app-debug.apk"
if (Test-Path $apkPath) {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "  ✓ Build concluído com sucesso!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    
    $fileInfo = Get-Item $apkPath
    $fileSizeMB = [math]::Round($fileInfo.Length / 1MB, 2)
    Write-Host "APK gerado: $($fileInfo.FullName)" -ForegroundColor Cyan
    Write-Host "Tamanho: $fileSizeMB MB" -ForegroundColor Gray
    Write-Host ""
    
    if ($hasDevice) {
        Write-Host "Instalando no dispositivo..." -ForegroundColor Yellow
        $installResult = adb install -r $apkPath 2>&1
        
        if ($LASTEXITCODE -eq 0) {
            Write-Host ""
            Write-Host "========================================" -ForegroundColor Green
            Write-Host "  ✓ App instalado com sucesso!" -ForegroundColor Green
            Write-Host "========================================" -ForegroundColor Green
            Write-Host ""
            Write-Host "Iniciando o app..." -ForegroundColor Yellow
            adb shell am start -n com.creatorhub/.MainActivity 2>&1 | Out-Null
            Write-Host ""
            Write-Host "✓ App iniciado no dispositivo!" -ForegroundColor Green
            Write-Host ""
            Write-Host "O Creator Hub deve estar aberto no seu dispositivo agora!" -ForegroundColor Cyan
        } else {
            Write-Host ""
            Write-Host "⚠ Erro ao instalar. Tentando novamente..." -ForegroundColor Yellow
            Write-Host $installResult -ForegroundColor Yellow
            Write-Host ""
            Write-Host "APK gerado em: $($fileInfo.FullName)" -ForegroundColor Cyan
            Write-Host "Você pode instalar manualmente transferindo o APK para o dispositivo." -ForegroundColor White
        }
    } else {
        Write-Host "APK gerado com sucesso!" -ForegroundColor Green
        Write-Host ""
        Write-Host "Para instalar:" -ForegroundColor Yellow
        Write-Host "1. Transfira o APK para seu dispositivo Android" -ForegroundColor White
        Write-Host "2. Abra o arquivo no dispositivo e permita instalação de fontes desconhecidas" -ForegroundColor White
        Write-Host "3. Ou conecte o dispositivo e execute: adb install $apkPath" -ForegroundColor White
        Write-Host ""
        
        $openFolder = Read-Host "Deseja abrir a pasta do APK? (S/N)"
        if ($openFolder -eq "S" -or $openFolder -eq "s") {
            explorer.exe (Split-Path (Resolve-Path $apkPath).Path)
        }
    }
} else {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Red
    Write-Host "  ✗ APK não encontrado após build" -ForegroundColor Red
    Write-Host "========================================" -ForegroundColor Red
    Write-Host ""
    Write-Host "Verifique os erros acima." -ForegroundColor Yellow
    exit 1
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Teste concluído!" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

