using Microsoft.Xna.Framework;
using SeijiMan.Core.Stages;

namespace SeijiMan.Rendering;

/// <summary>Colors of one maze. Each stage keeps its own look whatever the menu theme.</summary>
/// <param name="Floor">Main floor color.</param>
/// <param name="FloorAlt">Second floor color (checkerboard).</param>
/// <param name="Wall">Top of the walls.</param>
/// <param name="WallEdge">Light edge where a wall meets a corridor.</param>
/// <param name="WallSide">Dark front of a wall, seen above the corridor below it.</param>
/// <param name="Detail">Decoration on the walls.</param>
public sealed record StagePalette(Color Floor, Color FloorAlt, Color Wall, Color WallEdge, Color WallSide, Color Detail);

/// <summary>The palette of every stage.</summary>
public static class StagePalettes
{
    /// <summary>Palette of a stage.</summary>
    /// <param name="stage">Which stage.</param>
    public static StagePalette Get(StageId stage) => stage switch
    {
        // Green carpet and dark wood.
        StageId.Council => new StagePalette(
            new Color(34, 84, 70), new Color(38, 92, 76), new Color(120, 76, 46),
            new Color(184, 126, 78), new Color(78, 48, 30), new Color(92, 58, 36)),

        // Dirt floor and concrete blocks.
        StageId.PublicWorks => new StagePalette(
            new Color(104, 84, 64), new Color(110, 90, 68), new Color(150, 152, 156),
            new Color(204, 206, 210), new Color(96, 98, 104), new Color(122, 124, 130)),

        // Asphalt and shipping containers.
        StageId.Customs => new StagePalette(
            new Color(58, 64, 74), new Color(62, 68, 80), new Color(56, 108, 148),
            new Color(116, 172, 210), new Color(32, 66, 94), new Color(40, 84, 118)),

        // Old tiles and filing cabinets.
        StageId.Archive => new StagePalette(
            new Color(92, 88, 104), new Color(98, 94, 112), new Color(112, 124, 120),
            new Color(168, 182, 176), new Color(66, 76, 74), new Color(84, 96, 92)),

        // Red carpet and marble.
        StageId.Palace => new StagePalette(
            new Color(122, 28, 44), new Color(130, 32, 48), new Color(222, 212, 190),
            new Color(250, 214, 120), new Color(158, 144, 116), new Color(196, 182, 152)),

        // Blue-gray tiles and plaster.
        _ => new StagePalette(
            new Color(66, 80, 108), new Color(72, 88, 116), new Color(206, 190, 160),
            new Color(242, 232, 210), new Color(146, 126, 98), new Color(182, 164, 132)),
    };
}
