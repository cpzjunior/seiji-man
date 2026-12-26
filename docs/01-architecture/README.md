| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 1. Architecture

The whole game follows one rule: **`Core/` does not know MonoGame**. Everything else exists to
show what happens in Core or to tell it what the player wants.

```text
Input ──RunCommand──▶ Core (StageRun) ──events──▶ Scenes, Audio
                         │
                         └──read-only state──▶ Rendering
```

If you come from business applications, Core is the domain layer, scenes are the controllers
and MonoGame is the web framework: useful, replaceable and kept outside.

## Folders

| Folder | Responsibility | May depend on |
|---|---|---|
| `Core/` | Rules, mazes, chasers, scoring, career, shop, simulation | Only .NET |
| `Scenes/` | One class per screen; connects everything | All |
| `Rendering/` | Primitives, art, light, capture | Core, MonoGame |
| `Input/` | Devices turned into commands | Core, MonoGame |
| `Platform/` | What changes between desktop, browser and Android | MonoGame |
| `Audio/` | Synthesizer and playback | MonoGame |
| `UI/`, `Localization/`, `Settings/` | Menus, texts, saved preferences | Core |

What this buys: the 119 tests never open a window, and thousands of complete runs can be
simulated to balance the game ([chapter 4](../04-stages-and-shop/README.md#balance-by-simulation)).

## Patterns and where to find them

| Pattern | Where | Why |
|---|---|---|
| Composition root | `SeijiManGame.LoadContent` | Services are created once, in one readable place |
| State machine | `SceneManager` | One active screen; switches wait for the next update |
| Observer | `Core/Events/EventBus.cs` | The run says "a bag was collected"; sound and particles react |
| Strategy | `IPlayerController` | Keyboard, mouse, gamepad, touch and bot are interchangeable |
| Command | `RunCommand` | Controllers ask; `StageRun` decides |
| Data over code | `StageCatalog`, `ChaserCatalog`, `ShopCatalog` | A new variant is a new entry, not a new `if` |

### Events, in practice

```csharp
Listen<BagCollected>(bag =>
{
    Services.Audio.Play(SoundCue.Bag);
    Gain(bag.Position, bag.Money, 18);
});
```

`StageRun` published the event without knowing that sound exists. Scenes subscribe in `Enter`
and dispose in `Exit`; forgetting the second half would keep dead screens reacting forever.

### Rules as records

`RunRules` is an immutable record with every number of the game. A stage is
`RunRules.Default with { ImmunitySeconds = 4.5f, ... }`, and quick play changes the same record
again. Nobody can alter the rules in the middle of a run by accident.

## One game, several platforms

`Platform/IGamePlatform.cs` lists everything that changes between systems: where the saves go,
whether the game can quit, whether it runs in a window, which controls exist.
Scenes ask it questions ("can I quit?") and never check which system they run on.

| Project | Platform class | Saves | Left out |
|---|---|---|---|
| `src/SeijiMan` | `DesktopPlatform` | Files | — |
| `src/SeijiMan.Web` | `WebPlatform` | The browser's `localStorage` | Captures, "Quit" |
| `src/SeijiMan.Android` | `AndroidPlatform` | Files of the app | Captures, window options |

The web and Android projects include the source files of the desktop project, instead of
referencing a library, because each one compiles against a different MonoGame package.

Touch follows the same idea: `TouchStick` turns a finger into a direction and knows nothing about mazes. Its
center is wherever the finger lands, so it works both as a swipe and as a stick that is held. The rules
already keep the last wish until a corner, so a swipe can end long before the turn.

## Coordinate systems

1. **Cells:** 32 columns by 16 rows. Rules about walls and items use them.
2. **Arena pixels:** 1280x640, 40 pixels per cell, (0,0) at the top left. Movement uses them.
3. **Virtual screen:** always 1280x720, with an 80-pixel HUD on top. `ArenaLayout` is the only
   place that converts from the arena.
4. **Window:** any size. `Renderer` scales the virtual screen and adds black bars.

Example: cell (3, 2) has its center at (3.5 x 40, 2.5 x 40) = (140, 100) in the arena and at
(140, 180) on the virtual screen.

## Seeds instead of chance

`StageRun` receives a seed and creates two random generators from it, one for the bags and one
for the chasers. The same seed with the same commands gives exactly the same run. That is what
makes `A_simulated_run_is_repeatable` possible.

Next: [2. Movement and the chase](../02-movement-and-chase/README.md)
