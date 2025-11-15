# 🔨 Como Compilar o Launcher PC

## 📋 Pré-requisitos

1. **.NET 8.0 SDK**
   - Baixe em: https://dotnet.microsoft.com/download/dotnet/8.0
   - Instale o SDK (não apenas o Runtime)

2. **Inno Setup** (para criar instalador)
   - Baixe em: https://jrsoftware.org/isdl.php
   - Instale a versão mais recente

## 🚀 Compilação Rápida

### Opção 1: Script PowerShell (Recomendado)

```powershell
cd launcher-pc
.\compilar.ps1
```

O executável será gerado em:
```
launcher-pc\bin\Release\net8.0-windows\CreatorHubLauncher.exe
```

### Opção 2: Visual Studio

1. Abra `Launcher.csproj` no Visual Studio
2. Selecione configuração `Release`
3. Clique em `Build > Build Solution` (ou `Ctrl+Shift+B`)

### Opção 3: Linha de Comando

```powershell
cd launcher-pc
dotnet build -c Release
```

## 📦 Criar Instalador com Inno Setup

1. **Abra o Inno Setup Compiler**

2. **Abra o script**:
   - File > Open
   - Selecione `launcher-pc\setup.iss`

3. **Compile o instalador**:
   - Build > Compile (ou `F9`)
   - Aguarde a compilação

4. **Instalador gerado**:
   - O instalador estará em `launcher-pc\installer\`
   - Nome: `CreatorHubLauncher-Setup.exe`

## ✅ Verificação

Após compilar, verifique:

- [ ] Executável gerado em `bin\Release\net8.0-windows\`
- [ ] Tamanho do executável (~5-10 MB)
- [ ] Launcher abre corretamente
- [ ] Sistema anti-cheat está ativo
- [ ] Interface aparece corretamente

## 🐛 Solução de Problemas

### Erro: ".NET SDK não encontrado"
- Instale o .NET 8.0 SDK
- Reinicie o terminal/PowerShell
- Verifique com: `dotnet --version`

### Erro: "Falha ao restaurar pacotes"
- Verifique conexão com internet
- Execute: `dotnet restore`
- Limpe cache: `dotnet nuget locals all --clear`

### Erro: "Falha ao compilar"
- Verifique se todos os arquivos estão presentes
- Verifique erros no console
- Tente compilar no Visual Studio para ver erros detalhados

### Inno Setup não encontra arquivos
- Certifique-se de compilar o projeto primeiro
- Verifique se os arquivos estão em `bin\Release\net8.0-windows\`
- Ajuste os caminhos no `setup.iss` se necessário

## 📝 Notas Importantes

1. **Modo Release**: Sempre compile em modo Release para distribuição
2. **Dependências**: O .NET 8.0 Runtime deve estar instalado nos PCs dos usuários
3. **Assinatura**: Considere assinar o executável com certificado digital
4. **Antivírus**: Alguns antivírus podem detectar o anti-cheat como falso positivo

## 🔐 Assinatura Digital (Opcional)

Para assinar o executável:

1. Obtenha um certificado de assinatura de código
2. Use `signtool.exe` do Windows SDK:
   ```powershell
   signtool sign /f certificado.pfx /p senha /t http://timestamp.digicert.com CreatorHubLauncher.exe
   ```

---

**Boa compilação! 🎉**



