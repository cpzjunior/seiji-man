| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 3. Receitas

Passo a passo das mudanças mais comuns, com os arquivos que cada uma toca.

## Criar uma tela (cena)

1. Crie `Scenes/MyScene.cs`, derivando de `Scene`.
2. Monte um `Menu` no construtor e receba a cena para onde voltar.
3. Implemente `Update` e `Draw`.
4. Abra com `Services.Scenes.Switch(new MyScene(Services, this));`

```csharp
/// <summary>Example screen with a single button.</summary>
public sealed class MyScene : Scene
{
    private readonly Menu _menu;

    /// <summary>Builds the menu.</summary>
    public MyScene(GameServices services, IScene back)
        : base(services)
    {
        _menu = new Menu { OnBack = () => Services.Scenes.Switch(back) }
            .Add(new ButtonItem(() => Text.Get("options.back"), () => Services.Scenes.Switch(back)));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds) => _menu.Update(Input, Services.Audio);

    /// <inheritdoc />
    public override void Draw(Renderer renderer) => _menu.Draw(renderer);
}
```

## Adicionar um texto traduzido

1. Adicione uma linha à tabela em `scripts/generate-texts.cs`:
   `("my.key", "English", "Português", "Español", "Italiano", "Deutsch"),`.
2. Rode `dotnet run scripts/generate-texts.cs` na raiz do repositório.
3. Use `Text.Get("my.key")`, ou `Text.Format("my.key", value)` para marcadores `{0}`.
4. Rode `dotnet test`: ele acha chaves ausentes, marcadores diferentes, caracteres fora do Latin-1 e
   textos longos demais para o painel.

## Adicionar um idioma

1. Adicione uma coluna à tabela e o código em `codes`, em `scripts/generate-texts.cs`.
2. Registre em `Localization/LanguageCatalog.cs`.
3. Para caracteres além do Latin-1, adicione uma `CharacterRegion` aos arquivos `.spritefont` e use uma
   fonte que os contenha.

## Adicionar uma opção

1. Adicione a propriedade em `Settings/GameSettings.cs` e corrija valores inválidos em `Sanitize`.
2. Crie em `Scenes/GameServices.cs` um método que altera, aplica e salva.
3. Adicione uma linha em `Scenes/OptionsScene.cs` e o texto dela.

![Opções](../media/images/options.png)

## Adicionar uma fase

1. Adicione um valor a `StageId` e um `StageDefinition` a `StageCatalog`: 16 linhas de 32 caracteres, as
   regras e as estrelas necessárias.
2. Adicione os textos `stage.{Id}`, `stage.{Id}.description`, `stage.{Id}.help`, `intro.{Id}`,
   `outro.{Id}` e `news.cleared.{Id}`.
3. Defina as cores em `Rendering/StagePalettes.cs` e, se quiser, uma decoração de parede em
   `Rendering/MazeArt.cs`.
4. Rode os testes e a simulação.

| Caractere | Significado |
|---|---|
| `#` | Parede |
| `.` | Corredor com imposto |
| espaço | Corredor vazio |
| `H`, `-` | Delegacia e seu portão (só perseguidores) |
| `B`, `b` | Barreiras do primeiro e do segundo grupo |
| `<` `>` `^` `v` | Esteiras de mão única, com imposto |
| `o`, `d` | Decreto de imunidade, prova |
| `@` | Seiji-Man |
| `I`, `P`, `A` | Investigador, promotora, auditor (dentro da delegacia) |
| `C` | Viatura (em um corredor) |

```text
################################
#..............##..............#
#o####.###.###.##.###.###.####o#
#.####.###.###.##.###.###.####.#
#...........        ...........#
#.###.#### ####--#### ####.###.#
#.###.#### #HIHHHAHH# ####.###.#
#....d#### #HHHHHHHH# ####d....#
```

*A metade de cima da Prefeitura.*

`StageTests` recusa becos sem saída, áreas abertas de 2x2, corredores que uma esteira torna
inalcançáveis e barreiras que dividem o labirinto. Um erro de digitação vira um teste falhando, não uma
fase estranha.

## Adicionar um perseguidor

1. Adicione um valor a `ChaserKind` e uma linha a `ChaserCatalog`.
2. Dê a ele um caractere no mapa: um valor em `Spawn`, um caso em `StageMap.Decode` e outro em
   `ChaserCatalog.FromSpawn`.
3. Desenhe em `Rendering/ChaserArt.cs`.
4. Adicione `news.arrested.{Kind}`, `result.arrested.{Kind}` e, se puder ser transferido,
   `run.transferred.{Kind}`.

## Adicionar um cosmético

1. Adicione um valor a um enum de `Core/Shop/Cosmetics.cs` e o preço em `ShopCatalog`.
2. Desenhe em `Rendering/PoliticianArt.cs` (rastros: `RunEffects.DrawTrailPiece`).
3. Adicione o texto `item.{Category}.{Name}`.

![Loja](../media/images/shop.png)

## Ajustar a dificuldade

Uma partida é C# puro, então três bots podem jogar centenas delas:

```csharp
var report = BalanceSimulator.Measure(StageCatalog.Get(StageId.Customs), BotProfile.Medium, runs: 200);
Console.WriteLine($"{report.ClearRate:P0} cleared, {report.AverageStars:F2} stars");
```

Rode em um teste ou em um pequeno projeto de console que referencie o jogo. Os controles, do mais suave
ao mais forte: `ChaserMistakeChance`, `ReleaseSeconds`, `ImmunitySeconds` e `ChaserSpeedFactor`. Atualize
a tabela do [capítulo 4](../04-stages-and-shop/README.pt-BR.md#balanceamento-por-simulação).

## Adicionar um efeito sonoro

1. Adicione um valor a `SoundCue` e a receita no construtor de `AudioService`.
2. Toque, em geral em um evento de `RunScene`: `Services.Audio.Play(SoundCue.MyCue);`

## Mudar a música

`Audio/Music/MenuTheme.cs` é a partitura. Mude as notas, rode o jogo e ouça. `MusicTests` protege as
regras de conforto ([capítulo 5](../05-audio/README.pt-BR.md)).

## Mudar o ícone

Edite as formas em `scripts/make-icon.cs` e rode `dotnet run scripts/make-icon.cs`. Ele regrava `Icon.ico`
e `Icon.bmp`.

## Capturar telas e vídeo

As duas funções existem em Debug e Release, sempre em 1280x720 e sem barras pretas.

- **F2** salva um PNG em `Imagens/Seiji-Man/`.
- **F3** inicia e para um MP4 (H.264, 60 fps) em `Vídeos/Seiji-Man/`. Um ponto vermelho pisca na janela,
  não no vídeo.

Onde essas pastas não existem, é usada a pasta do usuário. Uma mensagem curta confirma cada captura ou
explica a falha.

A gravação precisa do [ffmpeg](https://ffmpeg.org) no `PATH` (no Windows: `winget install Gyan.FFmpeg` e
depois reabra o terminal ou a IDE).

- **O vídeo não tem som:** o MonoGame não expõe o áudio mixado. Use o
  [OBS Studio](https://obsproject.com) para um trailer com som.
- O gravador escreve um quadro de vídeo por quadro desenhado. Em uma máquina que não mantém 60 quadros
  por segundo ao gravar, o vídeo fica mais rápido do que o jogo foi.
- Pare com F3 ou feche a janela. O botão Stop do depurador mata o jogo e pode deixar o arquivo corrompido.

Como funciona (`Rendering/FrameCapture.cs`): depois de `Renderer.EndFrame`, o quadro ainda está em um
`RenderTarget2D`. A captura o salva como PNG; o gravador copia os pixels para a entrada padrão de um
processo `ffmpeg`.

## Gerar as versões de navegador e Android

As duas compilam os mesmos arquivos do jogo de desktop; cada projeto só acrescenta um ponto de
entrada e uma classe de plataforma. Elas não estão na solution, porque precisam de ferramentas
extras e o jogo de desktop não.

### Navegador

**Usa:** o projeto `src/SeijiMan.Web`, o .NET compilado para WebAssembly e uma prévia do
MonoGame, a primeira com suporte à web.

**Instale**, só uma vez (o `dotnet-serve` é um pequeno servidor web para testar):

```bash
dotnet workload restore src/SeijiMan.Web/SeijiMan.Web.csproj
dotnet tool install -g dotnet-serve
```

**Gere e teste:**

```bash
dotnet publish src/SeijiMan.Web -c Release -o artifacts/web
dotnet serve -d artifacts/web/wwwroot -p 8080
```

Abra `http://localhost:8080`. Abrir o `index.html` direto do disco não funciona. Para publicar,
envie o conteúdo de `artifacts/web/wwwroot` para o itch.io ou o GitHub Pages como está. Os saves
ficam no navegador do jogador.

### Android

**Usa:** o projeto `src/SeijiMan.Android`, o MonoGame estável, o Android SDK e um JDK. O Visual
Studio não é necessário.

**Instale**, só uma vez. O segundo comando baixa o Android SDK e o JDK para `C:\android` e aceita
as licenças do Android; os dois últimos dizem ao build onde eles estão. No Linux e no macOS, troque
as pastas e defina as duas variáveis no seu shell.

```powershell
dotnet workload install android
dotnet build src/SeijiMan.Android -t:InstallAndroidDependencies -f net10.0-android "-p:AndroidSdkDirectory=C:\android\sdk" "-p:JavaSdkDirectory=C:\android\jdk" -p:AcceptAndroidSDKLicenses=True
[Environment]::SetEnvironmentVariable('ANDROID_HOME', 'C:\android\sdk', 'User')
[Environment]::SetEnvironmentVariable('JAVA_HOME', 'C:\android\jdk', 'User')
```

Depois, abra um novo terminal. Se você usa o Visual Studio, a carga de trabalho "Desenvolvimento de
interface do usuário de aplicativo multiplataforma do .NET" substitui este passo.

**Gere e teste**, com um celular conectado (depuração USB ligada) ou um emulador aberto:

```bash
dotnet build src/SeijiMan.Android -t:Run
```

Para ter um `.apk` e copiar para o celular, use `./scripts/publish.ps1 -Android`
([Publicar uma versão](#publicar-uma-versão)).

Para atender outro sistema, implemente `Platform/IGamePlatform.cs` em um projeto como esses.

## Publicar uma versão

`scripts/publish.ps1` gera os pacotes que os jogadores baixam. Ele roda no PowerShell 7.4+
(Windows, Linux ou macOS):

1. Mude a versão em **dois** lugares: `<Version>` no `SeijiMan.csproj` e
   `GameInfo.Version` (mostrada no menu). O script para se os dois não baterem.
2. Rode `./scripts/publish.ps1` na raiz do repositório. Ele roda os testes, publica um build
   Release autocontido por sistema (o jogador não precisa do .NET) e empacota cada um em
   `artifacts/release/<versão>/`.
3. Crie a tag `v<versão>` (por exemplo `v1.1.0`) no GitHub e anexe os pacotes na release.

O padrão são todos os sistemas desktop que o MonoGame suporta: Windows, Linux e macOS, cada um
em x64 e ARM64. Escolha menos com `-Runtimes win-x64, linux-x64`. Builds Release não têm as
teclas de debug (F9/F10). Os pacotes de Windows são `.zip`; os de Linux e macOS são `.tar.gz`,
que guarda a permissão de executar o jogo. O build de macOS não é notarizado pela Apple, então
na primeira abertura o jogador precisa autorizá-lo nos ajustes de privacidade e segurança do
sistema.

O script vem da skill e encontra sozinho o projeto, o nome e a versão. `-Web` acrescenta a
versão de navegador em `.zip` e `-Android` acrescenta um `.apk`, assinado com a chave de debug
do computador que o gera: o celular só atualiza o jogo se o `.apk` novo tiver a mesma chave.

Anterior: [2. Movimento e perseguição](../02-movement-and-chase/README.pt-BR.md) · Próximo: [4. Fases, estrelas e loja](../04-stages-and-shop/README.pt-BR.md)
