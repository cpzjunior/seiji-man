using Microsoft.Xna.Framework;
using SeijiMan.Core.Arena;
using NVector2 = System.Numerics.Vector2;

namespace SeijiMan.Rendering;

/// <summary>
/// Where the arena sits on the 1280x720 virtual screen. Core works in arena pixels with the
/// origin at the arena's top-left corner; this is the single place that converts between
/// arena coordinates and screen coordinates.
/// </summary>
public static class ArenaLayout
{
    /// <summary>Height of the HUD bar above the arena.</summary>
    public const float HudHeight = 80f;

    /// <summary>Screen position of the arena's top-left corner.</summary>
    public static readonly Vector2 Origin = new(0f, HudHeight);

    /// <summary>Converts an arena position to the screen.</summary>
    /// <param name="arenaPoint">Point in arena pixels.</param>
    public static Vector2 ToScreen(NVector2 arenaPoint) => new(Origin.X + arenaPoint.X, Origin.Y + arenaPoint.Y);

    /// <summary>Converts a screen position (e.g. the mouse) to the arena.</summary>
    /// <param name="screenPoint">Point on the virtual screen.</param>
    public static NVector2 ToArena(Vector2 screenPoint) => new(screenPoint.X - Origin.X, screenPoint.Y - Origin.Y);

    /// <summary>Screen rectangle of a cell.</summary>
    /// <param name="cell">Grid position.</param>
    public static Rectangle CellBounds(Cell cell) => new(
        (int)(Origin.X + cell.Column * StageMap.CellSize),
        (int)(Origin.Y + cell.Row * StageMap.CellSize),
        (int)StageMap.CellSize,
        (int)StageMap.CellSize);

    /// <summary>Screen area covered by the arena.</summary>
    public static Rectangle Bounds => new((int)Origin.X, (int)Origin.Y, (int)StageMap.Width, (int)StageMap.Height);
}
