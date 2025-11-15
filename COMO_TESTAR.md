# 🧪 Como Testar o Creator Hub

## 📱 Opção 1: Testar no Android Studio (Mais Fácil)

### Pré-requisitos
- ✅ Android Studio instalado
- ✅ Dispositivo Android conectado via USB OU Emulador Android configurado

### Passos

1. **Abrir o Projeto**
   - Abra o Android Studio
   - Clique em `File > Open`
   - Selecione a pasta `Creator_hub`
   - Aguarde o Gradle sincronizar

2. **Conectar Dispositivo ou Emulador**
   
   **Dispositivo Físico:**
   - Conecte seu celular Android via USB
   - Ative "Depuração USB" nas opções de desenvolvedor
   - Autorize o computador quando solicitado

   **Emulador:**
   - Clique em `Tools > Device Manager`
   - Clique em `Create Device`
   - Escolha um dispositivo (ex: Pixel 5)
   - Escolha uma imagem do sistema (API 24 ou superior)
   - Clique em `Finish` e depois em `Play` ▶️

3. **Executar o App**
   - Clique no botão verde ▶️ `Run` na barra superior
   - Ou pressione `Shift + F10`
   - Selecione seu dispositivo/emulador
   - Aguarde a compilação e instalação

4. **Testar o App**
   - O app será instalado e aberto automaticamente
   - Navegue pelas abas: "Todos", "Filmes", "Jogos"
   - Clique em um item para ver detalhes
   - Teste o player de vídeo
   - Teste os links para jogos

---

## 📦 Opção 2: Testar com Script PowerShell

### Pré-requisitos
- ✅ Android SDK instalado (com ADB no PATH)
- ✅ Gradle instalado OU Gradle Wrapper (gradlew.bat)
- ✅ Dispositivo Android conectado via USB

### Passos

1. **Conectar Dispositivo**
   ```powershell
   # Verificar se o dispositivo está conectado
   adb devices
   ```
   Deve mostrar algo como:
   ```
   List of devices attached
   ABC123XYZ    device
   ```

2. **Executar o Script**
   ```powershell
   .\testar-app.ps1
   ```

3. **O script irá:**
   - Verificar dispositivos conectados
   - Limpar builds anteriores
   - Compilar o app (modo Debug)
   - Instalar no dispositivo
   - Abrir o app automaticamente

---

## 🔧 Opção 3: Build Manual

### Gerar APK de Debug

```powershell
# Com Gradle Wrapper
.\gradlew.bat assembleDebug

# Ou com Gradle instalado
gradle assembleDebug
```

O APK será gerado em:
```
app\build\outputs\apk\debug\app-debug.apk
```

### Instalar Manualmente

**Via ADB:**
```powershell
adb install app\build\outputs\apk\debug\app-debug.apk
```

**Via Transferência:**
1. Transfira o APK para seu dispositivo Android
2. Abra o arquivo no dispositivo
3. Permita instalação de "Fontes desconhecidas" se solicitado
4. Instale o app

---

## ✅ Checklist de Testes

Teste estas funcionalidades:

### Interface Principal
- [ ] App abre corretamente
- [ ] Lista de conteúdo é exibida
- [ ] Imagens são carregadas
- [ ] Navegação por abas funciona (Todos/Filmes/Jogos)

### Detalhes do Conteúdo
- [ ] Clique em um item abre a tela de detalhes
- [ ] Informações são exibidas corretamente
- [ ] Botão de ação aparece (Assistir/Jogar/Abrir)

### Player de Vídeo
- [ ] Vídeos abrem no player
- [ ] Controles de reprodução funcionam
- [ ] Tela fica em modo paisagem
- [ ] Botão voltar funciona

### Links Externos
- [ ] Links de jogos abrem na Play Store
- [ ] Links de vídeos funcionam
- [ ] Navegação de volta funciona

### Navegação
- [ ] Botão voltar funciona em todas as telas
- [ ] Transições entre telas são suaves
- [ ] App não fecha inesperadamente

---

## 🐛 Solução de Problemas

### Erro: "ADB não encontrado"
- Instale o Android Studio (inclui ADB)
- Ou adicione o Android SDK Platform Tools ao PATH do Windows

### Erro: "Nenhum dispositivo encontrado"
- Verifique se o cabo USB está conectado
- Ative "Depuração USB" no dispositivo
- Execute: `adb devices` para verificar

### Erro: "Gradle não encontrado"
- Instale o Gradle ou use o Android Studio
- O Android Studio inclui o Gradle Wrapper

### Erro: "Instalação falhou"
- Desinstale versões anteriores do app
- Verifique se há espaço suficiente no dispositivo
- Tente: `adb install -r app-debug.apk` (força reinstalação)

### App não abre vídeos
- Verifique sua conexão com internet
- Os vídeos de exemplo usam URLs do YouTube
- Certifique-se de que as URLs estão corretas no código

### Imagens não carregam
- Verifique conexão com internet
- As imagens de exemplo usam placeholders online
- Certifique-se de que as URLs estão corretas

---

## 📝 Dados de Teste

O app vem com dados de exemplo em `MainActivity.kt`:

- **Filmes**: 3 itens com vídeos do YouTube
- **Jogos Android**: 2 itens com links para Play Store
- **Jogos PC**: 1 item

Você pode modificar esses dados editando a função `initializeSampleData()` em:
```
app/src/main/java/com/creatorhub/MainActivity.kt
```

---

## 🚀 Próximos Passos Após Testar

1. ✅ Testar todas as funcionalidades
2. ✅ Corrigir bugs encontrados
3. ✅ Personalizar conteúdo (filmes, jogos, imagens)
4. ✅ Gerar build de release para Google Play
5. ✅ Publicar versão de teste interno

---

**Boa sorte com os testes! 🎉**

