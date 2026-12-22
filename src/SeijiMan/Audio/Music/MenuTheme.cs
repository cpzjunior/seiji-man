using System.Collections.Generic;

namespace SeijiMan.Audio.Music;

/// <summary>
/// The menu music: an original 16-bar loop composed for this game. A pompous little tango that
/// smiles for the cameras while it empties the safe.
/// </summary>
/// <remarks>
/// Choices that keep it pleasant for hours:
/// <list type="bullet">
/// <item>Moderate tempo (112 BPM) and an A minor progression (Am - Dm - E7 - Am), with a brighter
/// F - G - C contrast in the third section.</item>
/// <item>Melody only on the A minor pentatonic scale (A C D E G): no clashing notes.</item>
/// <item>Nothing above G5 (784 Hz): no piercing highs.</item>
/// <item>A habanera bass (long, short, medium, medium) gives the tango step; the contrast section
/// drops the drum to give the ear a break.</item>
/// </list>
/// </remarks>
public static class MenuTheme
{
    /// <summary>Highest MIDI note any instrument may use (G5).</summary>
    public const int HighestNote = 79;

    /// <summary>Pitch classes of the A minor pentatonic scale (C=0, D=2, E=4, G=7, A=9).</summary>
    public static readonly int[] MelodyScale = { 0, 2, 4, 7, 9 };

    private const int BeatsPerBar = 4;

    // Chords as (bass root, arpeggio notes); MIDI numbers.
    private static readonly (int Bass, int[] Arp) Am = (45, new[] { 57, 60, 64, 69 });
    private static readonly (int Bass, int[] Arp) Dm = (38, new[] { 57, 62, 65, 69 });
    private static readonly (int Bass, int[] Arp) E7 = (40, new[] { 56, 59, 62, 68 });
    private static readonly (int Bass, int[] Arp) F = (41, new[] { 57, 60, 65, 69 });
    private static readonly (int Bass, int[] Arp) G = (43, new[] { 55, 59, 62, 67 });
    private static readonly (int Bass, int[] Arp) C = (36, new[] { 55, 60, 64, 67 });

    /// <summary>Builds the song.</summary>
    public static Song Create()
    {
        var chords = new[]
        {
            Am, Dm, E7, Am, // A
            Am, Dm, E7, Am, // A'
            F, G, C, Am, // B: contrast, no kick drum
            Dm, Am, E7, Am, // A''
        };

        // Melody per bar: (MIDI note or 0 for a rest, length in beats). Each bar sums to 4 beats.
        var melody = new (int Midi, float Beats)[][]
        {
            new[] { (69, 1.5f), (72, 0.5f), (76, 1f), (0, 1f) },
            new[] { (74, 1f), (72, 0.5f), (69, 0.5f), (74, 2f) },
            new[] { (0, 0.5f), (76, 0.5f), (74, 0.5f), (72, 0.5f), (74, 1f), (64, 1f) },
            new[] { (69, 2.5f), (0, 1.5f) },

            new[] { (69, 1.5f), (72, 0.5f), (76, 1f), (79, 1f) },
            new[] { (74, 1.5f), (76, 0.5f), (74, 1f), (69, 1f) },
            new[] { (0, 0.5f), (64, 0.5f), (67, 0.5f), (69, 0.5f), (74, 1f), (76, 1f) },
            new[] { (69, 3f), (0, 1f) },

            new[] { (72, 2f), (69, 1f), (72, 1f) },
            new[] { (74, 2f), (67, 2f) },
            new[] { (76, 1f), (74, 0.5f), (72, 0.5f), (67, 2f) },
            new[] { (69, 3f), (0, 1f) },

            new[] { (74, 0.5f), (74, 0.5f), (72, 1f), (69, 2f) },
            new[] { (72, 0.5f), (72, 0.5f), (69, 1f), (64, 2f) },
            new[] { (0, 1f), (64, 0.5f), (67, 0.5f), (74, 1f), (72, 1f) },
            new[] { (69, 2f), (57, 1f), (0, 1f) },
        };

        var notes = new List<Note>();
        for (var bar = 0; bar < chords.Length; bar++)
        {
            var start = bar * BeatsPerBar;
            var chord = chords[bar];
            var isContrastSection = bar is >= 8 and < 12;

            AddBass(notes, chord.Bass, start);
            AddArpeggio(notes, chord.Arp, start);
            if (!isContrastSection)
            {
                notes.Add(new Note(Instrument.Kick, 0, start, 0.5f));
                notes.Add(new Note(Instrument.Kick, 0, start + 2f, 0.5f));
            }

            var beat = (float)start;
            foreach (var (midi, length) in melody[bar])
            {
                if (midi > 0)
                {
                    notes.Add(new Note(Instrument.Lead, midi, beat, length));
                }

                beat += length;
            }
        }

        return new Song(112f, chords.Length * BeatsPerBar, notes);
    }

    /// <summary>The habanera: root, fifth on the off-beat, octave and fifth.</summary>
    private static void AddBass(List<Note> notes, int root, int barStart)
    {
        notes.Add(new Note(Instrument.Bass, root, barStart, 1.2f));
        notes.Add(new Note(Instrument.Bass, root + 7, barStart + 1.5f, 0.4f));
        notes.Add(new Note(Instrument.Bass, root + 12, barStart + 2f, 0.8f));
        notes.Add(new Note(Instrument.Bass, root + 7, barStart + 3f, 0.8f));
    }

    /// <summary>Short broken chords after each beat, like a guitar answering the bass.</summary>
    private static void AddArpeggio(List<Note> notes, int[] chord, int barStart)
    {
        var pattern = new[] { 1, 2, 3, 2 };
        for (var beat = 0; beat < pattern.Length; beat++)
        {
            notes.Add(new Note(Instrument.Arpeggio, chord[0], barStart + beat + 0.5f, 0.3f));
            notes.Add(new Note(Instrument.Arpeggio, chord[pattern[beat]], barStart + beat + 0.75f, 0.25f));
        }
    }
}
