| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# Seiji-Man: Public Money Dash

A corrupt politician runs through the mazes of public administration, filling his briefcase with
tax money while investigators chase him. An arcade maze game and political satire built with
MonoGame (C#/.NET): six career stages, a quick play mode with custom rules and a cosmetics shop.

"Seiji-man" is a play on the Japanese word for politics (*seiji*). Every character, office,
newspaper and headline in the game is fictional: no real person, party, agency or country is
depicted.

This is a **didactic game**, built with the skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame):
the code is fully documented, and the [documentation](#learn-from-the-code) explains how and why
it is built this way.

## Features

- **Collect every tax coin** to clear a maze. Three arrests end the run; each one costs a
  *habeas corpus*.
- **Parliamentary Immunity:** for a few seconds everybody runs away from you. Touch the
  investigators to send them to a desk job.
- **Evidence:** folders that can only be destroyed under immunity. Whatever is left behind
  becomes a fine, so every decree needs a plan.
- **Chasers with a job each:** the investigator follows you, the prosecutor cuts you off, the
  auditor watches the evidence and the patrol car is fast on straights but slow after corners.
  All of them take coffee breaks.
- **Six stages, six ideas:** City Hall (easy), Council (tunnels and the prosecutor), Public
  Works (barriers), Customs (one-way belts and the patrol car), Public Archive (a power cut)
  and the Palace (everything at once).
- **Stars and headlines:** clear the maze, beat the par time and leave no evidence. A
  newspaper tells the story of each run.
- **Quick play:** any unlocked stage with your own speed, chasers, immunity, lives and cash bags.
- **Shop:** favors from every run buy suits, ties, hats, faces and trails. Cosmetics only.
- **Options:** 5 languages (English, Português, Español, Italiano, Deutsch); master, music and
  effects volumes; keyboard, mouse or gamepad; fullscreen; 4 color themes; a switch for motion
  effects.
- **No asset files:** art is primitive shapes, and effects and menu music are synthesized in code.

## Screenshots

Taken with the game's own F2 key while the simulation bot was playing.

| | |
|---|---|
| ![City Hall](docs/media/images/city-hall.png) | ![Council, under immunity](docs/media/images/council.png) |
| ![Customs, with conveyor belts](docs/media/images/customs.png) | ![Public Archive in the dark](docs/media/images/archive.png) |
| ![The Palace](docs/media/images/palace.png) | ![Result screen](docs/media/images/result.png) |

## Videos

> **Note:** the videos have no sound. MonoGame does not expose the mixed audio output, so the
> game's recorder (F3) captures only the picture.

Click an image to open the video.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261222-212021.mp4"><img src="docs/media/images/video-city-hall.png" alt="Quick play: City Hall, evidence destroyed under immunity (0:43)"></a><br><sub>▶ Quick play: City Hall, evidence destroyed under immunity (0:43)</sub></td>
<td align="center"><a href="docs/media/videos/video-20261222-212123.mp4"><img src="docs/media/images/video-council.png" alt="Career: the Council, with an arrest and a habeas corpus (0:27)"></a><br><sub>▶ Career: the Council, with an arrest and a habeas corpus (0:27)</sub></td>
<td align="center"><a href="docs/media/videos/video-20261222-212205.mp4"><img src="docs/media/images/video-public-works.png" alt="Career: Public Works, all three folders destroyed (0:58)"></a><br><sub>▶ Career: Public Works, all three folders destroyed (0:58)</sub></td>
</tr>
</table>

## Requirements

The desktop game only needs the [.NET 10 SDK](https://dotnet.microsoft.com/download). The other
versions are optional:

| Version | Project | MonoGame | Install besides .NET |
|---|---|---|---|
| Desktop (Windows, Linux, macOS) | `src/SeijiMan` | DesktopGL 3.8.6.1 | Nothing |
| Browser | `src/SeijiMan.Web` | WebGL2 3.8.7-preview.1 (a preview) | `wasm-tools` workload |
| Android 9 or newer | `src/SeijiMan.Android` | Android 3.8.6.1 | `android` workload, Android SDK and a JDK |

The commands are in [Build the browser and Android versions](docs/03-how-to/README.md#build-the-browser-and-android-versions).

## Run

```bash
dotnet run --project src/SeijiMan
dotnet test
```

The first build restores the MonoGame content tools (`.config/dotnet-tools.json`) and builds
the fonts.

## How to play

| | Keyboard | Mouse | Gamepad | Touch |
|---|---|---|---|---|
| Run | Arrows or WASD | Seiji-Man follows the cursor | Left stick or D-pad | Swipe anywhere |
| Menus | Arrows, Enter, Esc | Hover, click, wheel | D-pad, A, B | Buttons on the screen, or two taps on the row |
| Pause | Esc or P | — | Start | Button in the corner |
| Fullscreen | F11 or Alt+Enter | — | — | — |
| Screenshot | F2 | — | — | — |
| Record video (needs ffmpeg) | F3 | — | — | — |

You can press a direction before the corner: the turn happens at the next opening. The last
coin ends the stage, so destroy the evidence first.

In Debug builds, **F9** clears the stage and **F10** gets you arrested at once
([details](docs/04-stages-and-shop/README.md#debug-mode)). To start over, use **Reset career
progress** on the career screen (favors and cosmetics are kept).

## Learn from the code

| Chapter | What you will learn |
|---|---|
| [1. Architecture](docs/01-architecture/README.md) | Layers, the "Core does not know MonoGame" rule, patterns, coordinate systems |
| [2. Movement and the chase](docs/02-movement-and-chase/README.md) | Game loop, corridor movement, breadth-first search, chaser personalities |
| [3. How-to recipes](docs/03-how-to/README.md) | Add a screen, a text, an option, a stage, a chaser, a cosmetic, a sound; capture; publish |
| [4. Stages, stars and the shop](docs/04-stages-and-shop/README.md) | Mazes as data, scoring, unlocks, balance by simulation |
| [5. Audio](docs/05-audio/README.md) | Sounds and music without files |

Rules enforced by the build: warnings are errors, no implicit usings, nullable reference types
and **mandatory XML documentation** for every public member.

## Release

`scripts/publish.ps1` runs the tests and builds a self-contained package per system in
`artifacts/release/<version>/` ([details](docs/03-how-to/README.md#publish-a-release)).

## Contributing and license

Contributions are welcome: see [CONTRIBUTING](CONTRIBUTING.md). The code is under the
[MIT License](LICENSE).

## Credits

Original concept: [Seiji-Man: Public Money Dash](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/seiji-man-public-money-dash),
from the [project-ideas](https://github.com/cpzjunior/project-ideas) repository. The concept is
inspired by classic arcade maze chases; characters, mazes, art and sound here are original.

Fonts: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) and Anonymous Pro (Mark
Simonson), both under the SIL Open Font License (see `src/SeijiMan/Content/Fonts`). Music and
sound effects: original, generated by the game's code.
