using System;

namespace SeijiMan.Core.Arena;

/// <summary>
/// Breadth-first search over the maze. Every step costs the same, so exploring cell by cell in
/// growing circles already finds the shortest route: no weights, no heuristic. An instance
/// keeps its buffers, so searching many times per second creates no garbage.
/// </summary>
public sealed class MazePaths
{
    /// <summary>Distance of a cell that cannot be reached.</summary>
    public const int Unreachable = int.MaxValue;

    private readonly int[] _distance = new int[StageMap.CellCount];
    private readonly Direction[] _firstStep = new Direction[StageMap.CellCount];
    private readonly Cell[] _queue = new Cell[StageMap.CellCount];

    /// <summary>Explores the maze from a cell; the other members then answer about it.</summary>
    /// <param name="from">Where to start.</param>
    /// <param name="canStep">Tells whether a step from a cell in a direction is allowed.</param>
    /// <param name="forbiddenFirst">A direction the route may not start with (chasers do not turn around).</param>
    public void Explore(Cell from, Func<Cell, Direction, bool> canStep, Direction? forbiddenFirst = null)
    {
        Array.Fill(_distance, Unreachable);
        _distance[StageMap.IndexOf(from)] = 0;
        _queue[0] = from;
        var head = 0;
        var tail = 1;
        while (head < tail)
        {
            var cell = _queue[head++];
            var steps = _distance[StageMap.IndexOf(cell)];
            foreach (var direction in Directions.All)
            {
                if ((steps == 0 && direction == forbiddenFirst) || !canStep(cell, direction))
                {
                    continue;
                }

                var next = StageMap.Neighbor(cell, direction);
                var index = StageMap.IndexOf(next);
                if (_distance[index] != Unreachable)
                {
                    continue;
                }

                _distance[index] = steps + 1;

                // Each cell remembers how the route to it began, so no walking back is needed.
                _firstStep[index] = steps == 0 ? direction : _firstStep[StageMap.IndexOf(cell)];
                _queue[tail++] = next;
            }
        }
    }

    /// <summary>Steps from the start to a cell, or <see cref="Unreachable"/>.</summary>
    /// <param name="cell">A cell inside the maze.</param>
    public int DistanceTo(Cell cell) => _distance[StageMap.IndexOf(cell)];

    /// <summary>First step of the shortest route to a cell; null if it is the start or unreachable.</summary>
    /// <param name="cell">A cell inside the maze.</param>
    public Direction? FirstStepTo(Cell cell)
    {
        var distance = DistanceTo(cell);
        return distance is 0 or Unreachable ? null : _firstStep[StageMap.IndexOf(cell)];
    }
}
