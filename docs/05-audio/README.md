| 🇺🇸 [en](README.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|

# 5. Audio: sounds and music without audio files

The game ships no `.wav` or `.mp3` files. Every sound is **synthesized in code** at startup and
handed to MonoGame as a `SoundEffect`.

## How a sound is made

Sound is a list of numbers (*samples*), tens of thousands per second, that describe how the
speaker moves. `ToneGenerator` writes them in four steps:

1. **Oscillator:** a repeating wave. *Square* sounds buzzy, *triangle* sounds soft.
2. **Pitch slide:** rising sounds like good news, falling sounds like bad news.
3. **Envelope:** a 4 ms rise avoids clicks, then the sound fades out.
4. **16-bit PCM:** each sample becomes a number from -32768 to 32767.

Worked example: `Generate(440f, 620f, 0.045f, Waveform.Triangle, 0.28f)`, the tax coin, lasts
45 ms, so it has 44100 x 0.045 = 1984 samples.

## The sounds of a run

| Cue | Recipe | Feel |
|---|---|---|
| `Tax` | Triangle, 440 to 620 Hz, 45 ms | Short and quiet: it plays almost 200 times per stage |
| `Bag` | Triangle, 520 to 1040 Hz, 180 ms | A real prize |
| `Immunity` | Triangle, 262 to 784 Hz, 550 ms | The tables turn |
| `ImmunityEnds` | Triangle, 600 to 300 Hz | Run |
| `Shred` | Square, 150 to 95 Hz, 320 ms | A paper shredder |
| `Transfer` | Square, 300 to 900 Hz | Off to a desk job |
| `Denied` | Triangle, 220 to 200 Hz | Evidence without immunity |
| `Coffee` | Triangle, 660 to 523 Hz | Take a breath |
| `Arrest`, `Lost` | Long falls | Caught |
| `Cleared` | Triangle, 523 to 1568 Hz, 700 ms | An empty safe |

The coin alternates between two pitches. The pitch is changed at playback
(`AudioService.Play(cue, pitch)`), so no second sound is needed.

## The music

`Audio/Music/` holds a tiny synthesizer. `MenuTheme` is the score: a pompous little **tango**, 16
bars at 112 BPM in A minor, original to this game.

- **Chords:** Am - Dm - E7 - Am, and a brighter F - G - C - Am in the third section.
- **Bass:** a *habanera*, on beats 1, 2½, 3 and 4. That uneven step is what makes it a tango.
- **Broken chords** answer after each beat, like a guitar.
- `SongRenderer` turns the score into samples and softens them with a low-pass filter.

### Rules that keep it pleasant for hours

| Rule | Why | Checked by |
|---|---|---|
| Melody only on A C D E G (A minor pentatonic) | Few clashes with the chords | `MusicTests` |
| Nothing above G5 (784 Hz) | High pitches tire the ear | `MusicTests` |
| A complete 16-bar loop | The loop never stumbles | `MusicTests` |
| Every note ends inside the loop | Nothing is cut when it restarts | `MusicTests` |
| Peak level 0.55 | Never louder than the game | `MusicTests` |
| Rests and a section without drums | The ear gets breaks | — |

`MusicService` plays it on menus and in the pause menu, fades it out during runs and resumes
where it stopped.

Previous: [4. Stages, stars and the shop](../04-stages-and-shop/README.md) · Back to the [README](../../README.md)
