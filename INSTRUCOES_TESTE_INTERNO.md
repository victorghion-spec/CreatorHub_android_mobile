# 📱 Instruções para Publicar Versão de Teste Interno - Creator Hub

## 📋 Pré-requisitos

1. ✅ Conta de desenvolvedor no Google Play Console
2. ✅ App criado no Google Play Console
3. ✅ Keystore configurado (se necessário para assinatura)

## 🚀 Passo 1: Gerar o Build (AAB)

### Opção A: Usando o Script PowerShell (Recomendado)

1. Abra o PowerShell na pasta do projeto
2. Execute o script:
   ```powershell
   .\build-release.ps1
   ```

### Opção B: Usando Gradle Manualmente

1. Abra o terminal na pasta do projeto
2. Execute:
   ```bash
   # Windows
   gradlew.bat bundleRelease
   
   # Linux/Mac
   ./gradlew bundleRelease
   ```

3. O arquivo AAB será gerado em:
   ```
   app\build\outputs\bundle\release\app-release.aab
   ```

## 📤 Passo 2: Upload no Google Play Console

### 2.1 Acessar o Teste Interno

1. Acesse [Google Play Console](https://play.google.com/console)
2. Selecione seu app **Creator Hub**
3. No menu lateral, vá em **Teste** > **Teste interno**
4. Clique em **Criar versão** ou **Criar nova versão**

### 2.2 Fazer Upload do AAB

1. Na seção **Pacotes de apps**, arraste o arquivo `app-release.aab` ou clique para selecionar
2. Aguarde o upload e processamento (pode levar alguns minutos)

### 2.3 Preencher Detalhes da Versão

#### Nome da versão
```
1.0.1-test-internal
```
*(Este nome é apenas para sua referência, não aparece para os usuários)*

#### Notas da versão (pt-BR)
```
Versão de teste interno - Creator Hub

🎬 Novidades desta versão:
- Versão inicial para testes internos
- Interface de filmes e jogos
- Player de vídeo integrado
- Navegação otimizada

📝 Notas:
Esta é uma versão de teste para validação interna antes do lançamento público.

🔧 Melhorias:
- Performance otimizada
- Correções de bugs
- Experiência do usuário aprimorada

Teste e nos envie feedback!
```

### 2.4 Revisar e Publicar

1. Revise todas as informações
2. Verifique se a **Integridade do app** está ativada (proteção automática)
3. Clique em **Salvar** ou **Revisar versão**
4. Revise novamente na tela de confirmação
5. Clique em **Iniciar teste interno** ou **Publicar para teste interno**

## ✅ Passo 3: Testar a Versão

### Adicionar Testadores

1. No Google Play Console, vá em **Teste** > **Teste interno**
2. Clique em **Testadores**
3. Adicione emails dos testadores ou crie uma lista de teste
4. Compartilhe o link de teste com os testadores

### Link de Teste

O link será algo como:
```
https://play.google.com/apps/internaltest/[SEU_ID]
```

## 📊 Informações da Versão Atual

- **Application ID**: `com.creatorhub`
- **Version Code**: `2`
- **Version Name**: `1.0.1-test`
- **Min SDK**: 24 (Android 7.0)
- **Target SDK**: 34 (Android 14)

## 🔍 Checklist Antes de Publicar

- [ ] Build AAB gerado com sucesso
- [ ] Versão testada localmente
- [ ] Nome da versão preenchido
- [ ] Notas da versão em pt-BR preenchidas
- [ ] Integridade do app ativada
- [ ] Testadores adicionados (se necessário)
- [ ] Todas as informações revisadas

## 🐛 Solução de Problemas

### Erro: "Você precisa fazer upload de um AAB assinado"
- Verifique se você tem uma keystore configurada
- Se não tiver, o Google Play pode gerar uma automaticamente na primeira publicação

### Erro: "Version code já existe"
- Aumente o `versionCode` no arquivo `app/build.gradle.kts`
- Gere um novo build

### Erro: "AAB muito grande"
- O Google Play aceita até 150MB para AAB
- Se necessário, otimize recursos ou use Asset Delivery

## 📞 Próximos Passos Após Teste Interno

1. Coletar feedback dos testadores
2. Corrigir bugs encontrados
3. Preparar versão para teste fechado (se necessário)
4. Preparar versão para produção

## 📝 Notas Importantes

- ⚠️ O **versionCode** deve ser único e sempre aumentar a cada nova versão
- ⚠️ O **versionName** pode ser qualquer string, mas é recomendado seguir padrão semântico
- ⚠️ Teste interno permite até 100 testadores
- ⚠️ Versões de teste interno não aparecem na Play Store pública

---

**Boa sorte com o lançamento! 🚀**


