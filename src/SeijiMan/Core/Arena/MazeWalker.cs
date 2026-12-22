using System;
using System.Numerics;

namespace SeijiMan.Core.Arena;

/// <summary>
/// Something that moves along the corridors: always on the line between the centers of two
/// neighboring cells. Seiji-Man and every chaser use it, so all obey the same geometry.
/// </summary>
/// <remarks>
/// Turns happen exactly at cell centers. A frame rarely ends right on a center, so
/// <see cref="Advance"/> stops there, asks where to go and spends what is left of the step in the
/// new direction: nobody drifts off the corridor and no center is ever skipped.
/// </remarks>
public sealed class MazeWalker
{
    /// <summary>Creates a walker standing on the center of a cell.</summary>
    /// <param name="cell">Where it stands.</param>
    /// <param name="direction">Where it looks.</param>
    public MazeWalker(Cell cell, Direction direction)
    {
        Cell = cell;
        Direction = direction;
    }

    /// <summary>The last cell center the walker reached.</summary>
    public Cell Cell { get; private set; }

    /// <summary>Where it is going (or looking, when it stands still).</summary>
    public Direction Direction { get; private set; }

    /// <summary>Pixels walked from the center of <see cref="Cell"/> toward <see cref="Direction"/>.</summary>
    public float Offset { get; private set; }

    /// <summary>False while something blocks the way.</summary>
    public bool IsMoving { get; private set; }

    /// <summary>
    /// Position in arena pixels. Inside a tunnel it may lie up to half a cell outside the arena.
    /// </summary>
    public Vector2 Position => StageMap.CenterOf(Cell) + Directions.VectorOf(Direction) * Offset;

    /// <summary>The closest cell center: the cell the walker is mostly on.</summary>
    public Cell NearestCell => Offset > StageMap.CellSize / 2f ? StageMap.Neighbor(Cell, Direction) : Cell;

    /// <summary>Puts the walker on the center of a cell.</summary>
    /// <param name="cell">Where.</param>
    /// <param name="direction">Where it looks.</param>
    public void Place(Cell cell, Direction direction)
    {
        Cell = cell;
        Direction = direction;
        Offset = 0f;
        IsMoving = false;
    }

    /// <summary>Turns around on the spot, also between two cells.</summary>
    public void Reverse()
    {
        if (Offset > 0f)
        {
            Cell = StageMap.Neighbor(Cell, Direction);
            Offset = StageMap.CellSize - Offset;
        }

        Direction = Directions.Opposite(Direction);
    }

    /// <summary>Walks a distance, asking for a direction at every cell center.</summary>
    /// <param name="distance">Pixels to walk.</param>
    /// <param name="choose">Called at a center; returns where to go, or null to stop there.</param>
    /// <param name="arrived">Called for every cell center reached, before <paramref name="choose"/>.</param>
    public void Advance(float distance, Func<Direction?> choose, Action? arrived = null)
    {
        var left = distance;
        while (left > 0f)
        {
            if (Offset <= 0f)
            {
                if (choose() is not { } next)
                {
                    IsMoving = false;
                    return;
                }

                Direction = next;
            }

            IsMoving = true;
            var step = MathF.Min(left, StageMap.CellSize - Offset);
            Offset += step;
            left -= step;
            if (Offset >= StageMap.CellSize)
            {
                Cell = StageMap.Neighbor(Cell, Direction);
                Offset = 0f;
                arrived?.Invoke();
            }
        }
    }

    /// <summary>Distance between two points, taking the shortcut through the tunnels into account.</summary>
    /// <param name="a">One point.</param>
    /// <param name="b">The other.</param>
    public static float Distance(Vector2 a, Vector2 b)
    {
        var dx = MathF.Abs(a.X - b.X);
        dx = MathF.Min(dx, MathF.Abs(StageMap.Width - dx));
        var dy = a.Y - b.Y;
        return MathF.Sqrt(dx * dx + dy * dy);
    }
}
