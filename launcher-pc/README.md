# 🎮 Creator Hub - Launcher PC com Anti-Cheat

Launcher para Windows com sistema integrado de anti-cheat para prevenir trapaças e modificações.

## 🛡️ Sistema Anti-Cheat

### Funcionalidades

- ✅ **Verificação de Integridade**: Detecta se o launcher foi modificado ou corrompido
- ✅ **Detecção de Processos Suspeitos**: Identifica ferramentas de hack, modificação de memória e trapaças
- ✅ **Monitoramento Contínuo**: Verifica constantemente durante a execução
- ✅ **Log de Segurança**: Registra todos os eventos de segurança
- ✅ **Fingerprint do Sistema**: Identifica o hardware para validação

### Processos Detectados

O sistema detecta automaticamente:
- Cheat Engine
- ArtMoney
- Game Guardian
- Speed Hacks
- Memory Editors
- DLL Injectors
- Debuggers (OllyDbg, x64dbg, etc.)
- Process Hacker
- E outras ferramentas de trapaça

## 🚀 Como Compilar

### Pré-requisitos

- ✅ .NET 8.0 SDK ou superior
- ✅ Windows 10/11
- ✅ Visual Studio 2022 (recomendado) ou Visual Studio Code

### Compilação via Visual Studio

1. Abra o arquivo `Launcher.csproj` no Visual Studio
2. Clique em `Build > Build Solution` (ou pressione `Ctrl+Shift+B`)
3. O executável será gerado em `bin/Release/net8.0-windows/`

### Compilação via Linha de Comando

```powershell
cd launcher-pc
dotnet build -c Release
```

O executável estará em:
```
bin/Release/net8.0-windows/CreatorHubLauncher.exe
```

## 📦 Distribuição

### Criar Instalador

Para distribuir o launcher, você pode:

1. **Usar Inno Setup** (recomendado):
   - Instale o Inno Setup
   - Use o script `setup.iss` fornecido
   - Compile o instalador

2. **Criar ZIP**:
   - Copie todos os arquivos de `bin/Release/net8.0-windows/`
   - Compacte em um ZIP
   - Distribua o ZIP

## 🔧 Configuração

### Personalizar Lista de Processos Suspeitos

Edite `Security/AntiCheatSystem.cs`:

```csharp
private static readonly List<string> SuspiciousProcessNames = new List<string>
{
    "seu-processo-suspeito",
    // Adicione mais processos aqui
};
```

### Ajustar Intervalo de Monitoramento

Em `AntiCheatSystem.cs`, modifique:

```csharp
Thread.Sleep(5000); // Verificar a cada 5 segundos
```

## 📝 Logs de Segurança

Os logs são salvos em:
```
%LocalAppData%\CreatorHub\Launcher\security.log
```

Formato do log:
```
[2024-01-15 14:30:25] Anti-Cheat System initialized
[2024-01-15 14:30:30] Suspicious processes detected: cheatengine.exe
[2024-01-15 14:31:00] Game launched successfully
```

## 🔐 Segurança

### Verificação de Integridade

O launcher calcula um hash SHA256 do executável e compara com uma versão salva. Se o hash mudar, o launcher detecta que foi modificado.

### Fingerprint do Sistema

O sistema gera um fingerprint único baseado em:
- CPU ID
- Serial da Placa-Mãe
- MAC Address

Este fingerprint pode ser usado para:
- Identificar usuários
- Detectar contas compartilhadas
- Validar licenças

## ⚠️ Avisos Importantes

1. **Não desative o anti-cheat**: Isso compromete a segurança
2. **Mantenha o launcher atualizado**: Novas versões podem ter melhorias de segurança
3. **Monitore os logs**: Verifique regularmente o arquivo de log de segurança

## 🐛 Solução de Problemas

### Erro: "Integridade do launcher comprometida"

- Baixe novamente o launcher oficial
- Verifique se não há antivírus bloqueando
- Execute como administrador se necessário

### Falsos Positivos

Se o anti-cheat detectar processos legítimos como suspeitos:
1. Adicione o processo à lista de exceções
2. Ou modifique a lista de processos suspeitos

### Launcher não inicia

- Verifique se o .NET 8.0 Runtime está instalado
- Execute como administrador
- Verifique os logs de segurança

## 📞 Suporte

Para problemas ou dúvidas:
- Verifique os logs em `%LocalAppData%\CreatorHub\Launcher\security.log`
- Entre em contato com o suporte

---

**Desenvolvido com segurança em mente 🛡️**



