# 🌐 Servidor Local - Creator Hub

Servidor HTTP simples para servir arquivos estáticos localmente na **porta 3000**.

## 🚀 Como Usar

### Opção 1: Script PowerShell (Recomendado)

```powershell
.\iniciar-servidor.ps1
```

### Opção 2: Node.js Direto

```powershell
node server.js
```

## 📍 Acessar o Servidor

Após iniciar, o servidor estará disponível em:

- **Local**: `http://localhost:3000`
- **Rede local**: `http://[SEU_IP]:3000`

### Descobrir seu IP local (Windows)

```powershell
ipconfig | findstr IPv4
```

Procure por algo como `192.168.x.x` ou `10.0.x.x`

## 📁 Estrutura de Arquivos

O servidor serve arquivos do diretório atual. Você pode criar:

```
Creator_hub/
├── videos/          # Coloque seus vídeos aqui
│   ├── video1.mp4
│   └── video2.mp4
├── imagens/         # Coloque imagens aqui
│   └── capa.jpg
└── index.html       # Página inicial (opcional)
```

## 🔗 Usar no App Android

Para usar vídeos locais no app, edite `MainActivity.kt`:

```kotlin
contentUrl = "http://192.168.1.100:3000/videos/meu-video.mp4"
```

**Importante**: 
- Use o IP da sua máquina (não `localhost`)
- Certifique-se de que o dispositivo Android está na mesma rede Wi-Fi
- O servidor deve estar rodando

## ⚙️ Alterar a Porta

Se a porta 3000 também estiver ocupada, edite `server.js`:

```javascript
const PORT = 5000; // Ou qualquer outra porta
```

## 🛑 Parar o Servidor

Pressione `Ctrl + C` no terminal onde o servidor está rodando.

## 📝 Exemplo de Uso

1. **Inicie o servidor:**
   ```powershell
   .\iniciar-servidor.ps1
   ```

2. **Coloque um vídeo na pasta:**
   ```
   Creator_hub/videos/teste.mp4
   ```

3. **Acesse no navegador:**
   ```
   http://localhost:3000/videos/teste.mp4
   ```

4. **Use no app Android:**
   ```kotlin
   contentUrl = "http://192.168.1.100:3000/videos/teste.mp4"
   ```

## 🔒 Segurança

⚠️ Este servidor é apenas para desenvolvimento local. **NÃO use em produção!**

- Permite acesso de qualquer origem (CORS)
- Sem autenticação
- Sem HTTPS
- Serve arquivos do sistema de arquivos

## 🐛 Solução de Problemas

### Porta já em uso
Se a porta 3000 estiver ocupada:
1. Altere a porta no `server.js`
2. Ou feche o programa que está usando a porta

### Não consegue acessar do dispositivo Android
- Verifique se o dispositivo está na mesma rede Wi-Fi
- Verifique o firewall do Windows (pode bloquear conexões)
- Use o IP local da máquina, não `localhost`

### Firewall do Windows
Se necessário, permita conexões na porta 3000:
1. Abra "Firewall do Windows Defender"
2. Clique em "Configurações avançadas"
3. Crie uma nova regra de entrada para a porta 3000

---

**Servidor rodando na porta 3000! 🎉**

