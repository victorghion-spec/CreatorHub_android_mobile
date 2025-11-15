# 📦 Guia Completo - Inno Setup

## 🎯 Passo a Passo para Criar o Instalador

### **PASSO 1: Abrir o Inno Setup Compiler**

1. Abra o **Inno Setup Compiler** (não o Inno Setup, mas o Compiler)
2. Você verá uma tela inicial

### **PASSO 2: Abrir o Script**

1. No menu superior, clique em **File** (Arquivo)
2. Clique em **Open** (Abrir)
3. Navegue até a pasta do projeto:
   ```
   Creator_hub\launcher-pc\
   ```
4. Selecione o arquivo **`setup.iss`**
5. Clique em **Abrir**

### **PASSO 3: Verificar o Script**

O script `setup.iss` será aberto. Você verá algo como:

```iss
[Setup]
AppName=Creator Hub Launcher
AppVersion=1.0.0
...
```

**IMPORTANTE:** Antes de compilar, você precisa:

1. ✅ **Compilar o launcher primeiro** (se ainda não fez):
   ```powershell
   cd launcher-pc
   .\compilar.ps1
   ```
   
   Isso gera o executável em:
   ```
   launcher-pc\bin\Release\net8.0-windows\CreatorHubLauncher.exe
   ```

2. ✅ **Verificar se o executável existe**:
   - Vá até: `launcher-pc\bin\Release\net8.0-windows\`
   - Confirme que o arquivo `CreatorHubLauncher.exe` está lá

### **PASSO 4: Ajustar Caminhos (Se Necessário)**

No script `setup.iss`, verifique esta linha:

```iss
[Files]
Source: "bin\Release\net8.0-windows\*"; DestDir: "{app}"; ...
```

Se você compilou em outro lugar, ajuste o caminho `Source`.

### **PASSO 5: Compilar o Instalador**

1. No menu superior, clique em **Build** (Compilar)
2. Clique em **Compile** (ou pressione **F9**)
3. Aguarde a compilação...

### **PASSO 6: Verificar Resultado**

Se tudo deu certo, você verá:

```
Compile [setup] succeeded.
```

E o instalador será criado em:
```
launcher-pc\installer\CreatorHubLauncher-Setup.exe
```

---

## ⚠️ Problemas Comuns

### ❌ Erro: "Source file not found"

**Causa:** O executável não foi compilado ainda.

**Solução:**
1. Compile o launcher primeiro:
   ```powershell
   cd launcher-pc
   .\compilar.ps1
   ```
2. Verifique se o arquivo existe em `bin\Release\net8.0-windows\`
3. Tente compilar o instalador novamente

### ❌ Erro: "Invalid path"

**Causa:** Caminho incorreto no script.

**Solução:**
1. No `setup.iss`, ajuste o caminho na seção `[Files]`
2. Use caminhos relativos à pasta onde está o `setup.iss`
3. Exemplo: Se o executável está em `bin\Release\net8.0-windows\`, o caminho está correto

### ❌ Erro: "Icon file not found"

**Causa:** O arquivo `icon.ico` não existe.

**Solução:**
1. Opção 1: Remova a linha `SetupIconFile=icon.ico` do `setup.iss`
2. Opção 2: Crie um arquivo `icon.ico` na pasta `launcher-pc\`
3. Opção 3: Use um ícone existente (ex: `Logo_Creator_Hub.png` convertido para .ico)

---

## 🎨 Personalizar o Instalador

### Alterar Nome do App

No `setup.iss`, linha `AppName`:
```iss
AppName=Seu Nome Aqui
```

### Alterar Versão

No `setup.iss`, linha `AppVersion`:
```iss
AppVersion=1.0.1
```

### Adicionar Licença

1. Crie um arquivo `license.txt` na pasta `launcher-pc\`
2. No `setup.iss`, adicione:
```iss
LicenseFile=license.txt
```

### Adicionar Imagem de Boas-Vindas

1. Crie uma imagem `wizard.bmp` (164x314 pixels) na pasta `launcher-pc\`
2. No `setup.iss`, adicione:
```iss
WizardImageFile=wizard.bmp
```

---

## 📋 Checklist Antes de Compilar

- [ ] Launcher compilado em modo Release
- [ ] Executável existe em `bin\Release\net8.0-windows\`
- [ ] Script `setup.iss` está na pasta `launcher-pc\`
- [ ] Caminhos no script estão corretos
- [ ] Versão e nome do app estão corretos

---

## 🚀 Após Compilar

1. **Teste o instalador:**
   - Execute `CreatorHubLauncher-Setup.exe`
   - Instale em um local de teste
   - Verifique se tudo funciona

2. **Distribua:**
   - O arquivo `CreatorHubLauncher-Setup.exe` é o instalador completo
   - Você pode distribuí-lo para os usuários
   - Eles só precisam executar e instalar

---

## 💡 Dicas

- ✅ Sempre compile o launcher ANTES de criar o instalador
- ✅ Teste o instalador em uma máquina limpa antes de distribuir
- ✅ Mantenha o `setup.iss` versionado no Git
- ✅ Use modo Release para builds finais

---

**Pronto! Agora você sabe como usar o Inno Setup! 🎉**


