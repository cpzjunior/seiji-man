| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 3. How-to recipes

Step-by-step guides for the most common changes, with the files each one touches.

## Add a screen (scene)

1. Create `Scenes/MyScene.cs`, deriving from `Scene`.
2. Build a `Menu` in the constructor and receive the scene to return to.
3. Implement `Update` and `Draw`.
4. Open it: `Services.Scenes.Switch(new MyScene(Services, this));`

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

## Add a translated text

1. Add a line to the table in `scripts/generate-texts.cs`:
   `("my.key", "English", "Português", "Español", "Italiano", "Deutsch"),`.
2. Run `dotnet run scripts/generate-texts.cs` from the repository root.
3. Use `Text.Get("my.key")`, or `Text.Format("my.key", value)` for `{0}` placeholders.
4. Run `dotnet test`: it finds missing keys, different placeholders, characters outside Latin-1
   and texts too long for their panel.

## Add a language

1. Add a column to the table and its code to `codes` in `scripts/generate-texts.cs`.
2. Register it in `Localization/LanguageCatalog.cs`.
3. For characters beyond Latin-1, add a `CharacterRegion` to the `.spritefont` files and use a
   font that has them.

## Add an option

1. Add the property to `Settings/GameSettings.cs` and fix invalid values in `Sanitize`.
2. Add a method to `Scenes/GameServices.cs` that changes, applies and saves it.
3. Add a row to `Scenes/OptionsScene.cs` and its text.

![Options](../media/images/options.png)

## Add a stage

1. Add a value to `StageId` and a `StageDefinition` to `StageCatalog`: 16 rows of 32
   characters, the rules and the stars needed.
2. Add the texts `stage.{Id}`, `stage.{Id}.description`, `stage.{Id}.help`, `intro.{Id}`,
   `outro.{Id}` and `news.cleared.{Id}`.
3. Give it colors in `Rendering/StagePalettes.cs` and, if you like, a wall decoration in
   `Rendering/MazeArt.cs`.
4. Run the tests and the simulation.

| Character | Meaning |
|---|---|
| `#` | Wall |
| `.` | Corridor with a tax coin |
| space | Empty corridor |
| `H`, `-` | Station and its gate (chasers only) |
| `B`, `b` | Barriers of the first and second group |
| `<` `>` `^` `v` | One-way belts, with a coin |
| `o`, `d` | Immunity decree, evidence |
| `@` | Seiji-Man |
| `I`, `P`, `A` | Investigator, prosecutor, auditor (inside the station) |
| `C` | Patrol car (in a corridor) |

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

*The upper half of City Hall.*

`StageTests` rejects dead ends, open 2x2 squares, corridors that a belt makes unreachable and
barriers that cut the maze in two. A typo is a failing test, not a strange level.

## Add a chaser

1. Add a value to `ChaserKind` and a line to `ChaserCatalog`.
2. Give it a map character: a value in `Spawn`, a case in `StageMap.Decode` and one in
   `ChaserCatalog.FromSpawn`.
3. Draw it in `Rendering/ChaserArt.cs`.
4. Add `news.arrested.{Kind}`, `result.arrested.{Kind}` and, if it can be transferred,
   `run.transferred.{Kind}`.

## Add a cosmetic

1. Add a value to an enum in `Core/Shop/Cosmetics.cs` and its price to `ShopCatalog`.
2. Draw it in `Rendering/PoliticianArt.cs` (trails: `RunEffects.DrawTrailPiece`).
3. Add the text `item.{Category}.{Name}`.

![Shop](../media/images/shop.png)

## Tune the difficulty

A run is plain C#, so three bots can play hundreds of them:

```csharp
var report = BalanceSimulator.Measure(StageCatalog.Get(StageId.Customs), BotProfile.Medium, runs: 200);
Console.WriteLine($"{report.ClearRate:P0} cleared, {report.AverageStars:F2} stars");
```

Run it from a test or from a small console project that references the game. The knobs, from
gentle to strong: `ChaserMistakeChance`, `ReleaseSeconds`, `ImmunitySeconds`, and
`ChaserSpeedFactor`. Update the table in [chapter 4](../04-stages-and-shop/README.md#balance-by-simulation).

## Add a sound effect

1. Add a value to `SoundCue` and its recipe to the `AudioService` constructor.
2. Play it, usually in an event handler of `RunScene`: `Services.Audio.Play(SoundCue.MyCue);`

## Change the music

`Audio/Music/MenuTheme.cs` is the score. Change the notes, run the game and listen. `MusicTests`
protect the comfort rules ([chapter 5](../05-audio/README.md)).

## Change the icon

Edit the shapes in `scripts/make-icon.cs` and run `dotnet run scripts/make-icon.cs`. It rewrites
`Icon.ico` and `Icon.bmp`.

## Capture screenshots and video

Both work in Debug and Release builds, always at 1280x720 and without black bars.

- **F2** saves a PNG to `Pictures/Seiji-Man/`.
- **F3** starts and stops an MP4 (H.264, 60 fps) in `Videos/Seiji-Man/`. A blinking red dot
  shows on the window, not in the video.

Where those folders do not exist, the home folder is used. A short message confirms each
capture or explains the failure.

Recording needs [ffmpeg](https://ffmpeg.org) on the `PATH` (on Windows:
`winget install Gyan.FFmpeg`, then reopen the terminal or the IDE).

- **The video is silent:** MonoGame does not expose the mixed audio. Use
  [OBS Studio](https://obsproject.com) for a trailer with sound.
- The recorder writes one frame of video per frame drawn. On a machine that cannot keep 60
  frames per second while recording, the video plays faster than the game did.
- Stop with F3 or close the window. The debugger's Stop button kills the game and can leave a
  broken file.

How it works (`Rendering/FrameCapture.cs`): after `Renderer.EndFrame`, the frame is still in a
`RenderTarget2D`. The screenshot saves it as PNG; the recorder copies its pixels to the standard
input of an `ffmpeg` process.

## Build the browser and Android versions

Both compile the same source files as the desktop game; each project only adds an entry point
and one platform class. They are not in the solution, because they need extra tools and the
desktop game does not.

### Browser

**Uses:** the project `src/SeijiMan.Web`, .NET compiled to WebAssembly, and a preview of
MonoGame, the first with web support.

**Install**, only once (`dotnet-serve` is a small web server for testing):

```bash
dotnet workload restore src/SeijiMan.Web/SeijiMan.Web.csproj
dotnet tool install -g dotnet-serve
```

**Build and test:**

```bash
dotnet publish src/SeijiMan.Web -c Release -o artifacts/web
dotnet serve -d artifacts/web/wwwroot -p 8080
```

Open `http://localhost:8080`. Opening `index.html` from the disk does not work. To publish, send
the content of `artifacts/web/wwwroot` to itch.io or GitHub Pages as it is. Saves stay in the
player's browser.

### Android

**Uses:** the project `src/SeijiMan.Android`, the stable MonoGame, the Android SDK and a JDK.
Visual Studio is not required.

**Install**, only once. The second command downloads the Android SDK and the JDK to `C:\android`
and accepts the Android licenses; the last two tell the build where they are. On Linux and macOS,
change the folders and set the two variables in your shell.

```powershell
dotnet workload install android
dotnet build src/SeijiMan.Android -t:InstallAndroidDependencies -f net10.0-android "-p:AndroidSdkDirectory=C:\android\sdk" "-p:JavaSdkDirectory=C:\android\jdk" -p:AcceptAndroidSDKLicenses=True
[Environment]::SetEnvironmentVariable('ANDROID_HOME', 'C:\android\sdk', 'User')
[Environment]::SetEnvironmentVariable('JAVA_HOME', 'C:\android\jdk', 'User')
```

Open a new terminal afterwards. If you use Visual Studio, its ".NET Multi-platform App UI
development" workload replaces this step.

**Build and test**, with a phone connected (USB debugging on) or an emulator open:

```bash
dotnet build src/SeijiMan.Android -t:Run
```

To get an `.apk` to copy to the phone, use `./scripts/publish.ps1 -Android`
([Publish a release](#publish-a-release)).

To support another system, implement `Platform/IGamePlatform.cs` in a new project like these.

## Publish a release

`scripts/publish.ps1` builds the packages players download. It runs on PowerShell 7.4+
(Windows, Linux or macOS):

1. Change the version in **two** places: `<Version>` in `SeijiMan.csproj` and
   `GameInfo.Version` (shown on the menu). The script stops if they disagree.
2. Run `./scripts/publish.ps1` from the repository root. It runs the tests, publishes a
   self-contained Release build per system (players do not need .NET) and packs each one into
   `artifacts/release/<version>/`.
3. Create the `v<version>` tag (for example `v1.1.0`) on GitHub and attach the packages to the release.

The default is every desktop system MonoGame supports: Windows, Linux and macOS, each for x64
and ARM64. Choose fewer with `-Runtimes win-x64, linux-x64`. Release builds do not include the
debug keys (F9/F10). Windows packages are `.zip`; Linux and macOS ones are `.tar.gz`, which
keeps the permission to run the game. The macOS build is not notarized by Apple, so on the
first launch the player has to allow it in the system's privacy and security settings.

The script comes from the skill and finds the project, the name and the version by itself.
`-Web` adds the browser version as a `.zip` and `-Android` adds an `.apk`, signed with the
debug key of the computer that builds it: a phone only updates the game if the new `.apk` has
the same key.

Previous: [2. Movement and the chase](../02-movement-and-chase/README.md) · Next: [4. Stages, stars and the shop](../04-stages-and-shop/README.md)
