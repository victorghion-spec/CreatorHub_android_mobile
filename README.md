# Creator Hub - Aplicativo Android

Um aplicativo Android completo para exibir seus filmes, séries e jogos em um único hub de entretenimento. Perfeito para publicar na Google Play Store!

## 📋 Características

- **Catálogo de Filmes**: Exiba seus filmes e séries com streaming de vídeo
- **Catálogo de Jogos**: Direcione usuários para seus jogos Android na Play Store
- **Design Netflix-like**: Interface moderna com tema escuro
- **Navegação por Abas**: Filtre conteúdo por tipo (Todos, Filmes, Jogos)
- **Reprodutor de Vídeo**: Integração com ExoPlayer para streaming
- **Imagens Responsivas**: Carregamento otimizado com Picasso

## 🛠️ Tecnologias

- **Linguagem**: Kotlin
- **Arquitetura**: MVVM (Model-View-ViewModel)
- **UI Framework**: Android Material Design 3
- **Reprodutor de Vídeo**: ExoPlayer 2
- **Carregamento de Imagens**: Picasso
- **Build System**: Gradle

## 📱 Requisitos

- Android SDK 24 ou superior (Android 7.0+)
- Gradle 8.1.0+
- Java 8+

## 🚀 Como Usar

### 1. Clonar o Repositório

```bash
git clone <seu-repositorio>
cd CreatorHub
```

### 2. Abrir no Android Studio

1. Abra o Android Studio
2. Selecione "Open an Existing Project"
3. Navegue até a pasta `CreatorHub`
4. Clique em "Open"

### 3. Configurar Dados

Edite o arquivo `MainActivity.kt` e modifique a função `initializeSampleData()` com seus conteúdos reais:

```kotlin
allContent.apply {
    add(
        Content(
            id = "1",
            title = "Seu Filme",
            description = "Descrição do seu filme",
            thumbnailUrl = "URL_DA_CAPA",
            type = "Filme", // ou "Jogo Android" ou "Jogo PC"
            category = "Meus Filmes",
            contentUrl = "URL_DO_VIDEO_OU_LINK"
        )
    )
}
```

### 4. Compilar e Executar

```bash
./gradlew build
./gradlew installDebug
```

Ou use o Android Studio:
- Clique em "Run" > "Run 'app'"

## 📦 Estrutura do Projeto

```
CreatorHub/
├── app/
│   ├── src/
│   │   ├── main/
│   │   │   ├── java/com/creatorhub/
│   │   │   │   ├── MainActivity.kt
│   │   │   │   ├── DetailActivity.kt
│   │   │   │   ├── PlayerActivity.kt
│   │   │   │   ├── Content.kt
│   │   │   │   └── ContentAdapter.kt
│   │   │   ├── res/
│   │   │   │   ├── layout/
│   │   │   │   ├── values/
│   │   │   │   └── drawable/
│   │   │   └── AndroidManifest.xml
│   └── build.gradle.kts
├── build.gradle.kts
├── settings.gradle.kts
└── README.md
```

## 🎨 Customização

### Cores

Edite `app/src/main/res/values/colors.xml`:

```xml
<color name="purple_primary">#B71C7C</color>
<color name="pink_accent">#E91E63</color>
```

### Strings

Edite `app/src/main/res/values/strings.xml`:

```xml
<string name="app_name">Creator Hub</string>
```

## 📤 Publicar na Google Play Store

### Pré-requisitos

1. **Conta Google Play Console**: Crie em [play.google.com/console](https://play.google.com/console)
2. **Taxa de Registro**: $25 USD (única vez)
3. **Assinatura de Chave**: Gere uma chave de assinatura

### Passos

1. **Gerar APK/AAB**:
   ```bash
   ./gradlew bundleRelease
   ```
   O arquivo estará em `app/build/outputs/bundle/release/app-release.aab`

2. **Acessar Google Play Console**:
   - Faça login em [play.google.com/console](https://play.google.com/console)
   - Clique em "Criar aplicativo"

3. **Preencher Informações**:
   - Nome do app: "Creator Hub"
   - Categoria: "Entretenimento"
   - Descrição: Descreva seu app
   - Ícone: Use a imagem fornecida
   - Screenshots: Adicione capturas de tela

4. **Enviar AAB**:
   - Vá para "Versão" > "Produção"
   - Clique em "Criar versão"
   - Faça upload do arquivo `.aab`

5. **Revisar e Publicar**:
   - Preencha os formulários de consentimento
   - Revise a política de privacidade
   - Clique em "Publicar"

## 🔐 Política de Privacidade

Você deve incluir uma política de privacidade. Modelo básico:

```
POLÍTICA DE PRIVACIDADE

1. Coleta de Dados
   Nosso aplicativo não coleta dados pessoais.

2. Permissões
   - Internet: Necessária para streaming de vídeo
   - Acesso à rede: Necessário para conectar aos servidores

3. Terceiros
   Usamos:
   - ExoPlayer: Para reprodução de vídeo
   - Picasso: Para carregamento de imagens

4. Contato
   Entre em contato conosco em: seu-email@example.com
```

## 🐛 Troubleshooting

### Erro: "Gradle sync failed"
- Atualize o Gradle: `./gradlew wrapper --gradle-version 8.1.0`
- Limpe o cache: `./gradlew clean`

### Erro: "Failed to resolve com.google.android.exoplayer2"
- Verifique sua conexão com a internet
- Adicione repositórios ao `build.gradle.kts`

### Vídeos não carregam
- Verifique a URL do vídeo
- Certifique-se de que o vídeo está acessível publicamente
- Verifique a permissão de INTERNET no `AndroidManifest.xml`

## 📝 Licença

Este projeto é fornecido como está. Sinta-se livre para modificar e publicar.

## 🤝 Suporte

Para dúvidas ou problemas:
1. Verifique a documentação do Android
2. Consulte a documentação do ExoPlayer
3. Visite o Stack Overflow

---

**Criado com ❤️ para criadores de conteúdo**
