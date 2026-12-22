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

## Publish a release

1. Change the version in `<Version>` (`SeijiMan.csproj`) and in `GameInfo.Version`.
2. Run `./scripts/publish.ps1` (PowerShell 7). It runs the tests, builds a self-contained
   package per system and prints the SHA-256 of each zip in `artifacts/release/<version>/`.
3. Create the tag on GitHub and attach the zips.

The default systems are `win-x64` and `linux-x64`; choose others with
`-Runtimes win-x64, osx-arm64`. Release builds have no debug keys. Zips made on Windows lose
the Unix execute bit: Linux players run `chmod +x SeijiMan` once.

Previous: [2. Movement and the chase](../02-movement-and-chase/README.md) · Next: [4. Stages, stars and the shop](../04-stages-and-shop/README.md)
