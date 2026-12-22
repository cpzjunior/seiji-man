using System;
using System.Collections.Generic;
using System.Numerics;

namespace SeijiMan.Core.Arena;

/// <summary>What a cell of the maze is made of.</summary>
public enum Tile
{
    /// <summary>Corridor.</summary>
    Floor,

    /// <summary>Wall: blocks everyone.</summary>
    Wall,

    /// <summary>The investigators' station: only chasers may enter.</summary>
    Station,

    /// <summary>The door of the station: only chasers may pass.</summary>
    Gate,

    /// <summary>Construction barrier of the first group.</summary>
    BarrierA,

    /// <summary>Construction barrier of the second group: open while the first is closed.</summary>
    BarrierB,

    /// <summary>One-way conveyor belt going up.</summary>
    BeltUp,

    /// <summary>One-way conveyor belt going right.</summary>
    BeltRight,

    /// <summary>One-way conveyor belt going down.</summary>
    BeltDown,

    /// <summary>One-way conveyor belt going left.</summary>
    BeltLeft,
}

/// <summary>Things and people that start on a cell.</summary>
public enum Spawn
{
    /// <summary>Seiji-Man.</summary>
    Player,

    /// <summary>A tax coin.</summary>
    Tax,

    /// <summary>A Parliamentary Immunity decree.</summary>
    Immunity,

    /// <summary>A folder with evidence.</summary>
    Evidence,

    /// <summary>The investigator.</summary>
    Investigator,

    /// <summary>The prosecutor.</summary>
    Prosecutor,

    /// <summary>The auditor.</summary>
    Auditor,

    /// <summary>The patrol car.</summary>
    PatrolCar,
}

/// <summary>A grid position: column and row.</summary>
/// <param name="Column">0 = leftmost column.</param>
/// <param name="Row">0 = top row.</param>
public readonly record struct Cell(int Column, int Row);

/// <summary>Something that starts on a cell.</summary>
/// <param name="Kind">What or who.</param>
/// <param name="Cell">Where.</param>
public readonly record struct SpawnPoint(Spawn Kind, Cell Cell);

/// <summary>
/// A maze: a grid of tiles parsed from text, so a new maze is a new block of characters in
/// <c>StageCatalog</c>, not new code.
/// </summary>
/// <remarks>
/// Legend: <c>#</c> wall, <c>.</c> corridor with a tax coin, space empty corridor, <c>H</c>
/// station, <c>-</c> gate, <c>B</c> and <c>b</c> the two groups of barriers, <c>&lt; &gt; ^ v</c>
/// conveyor belts (with a coin), <c>o</c> immunity, <c>d</c> evidence, <c>@</c> Seiji-Man,
/// <c>C</c> patrol car; and, inside the station, <c>I</c> investigator, <c>P</c> prosecutor and
/// <c>A</c> auditor.
/// </remarks>
public sealed class StageMap
{
    /// <summary>Size of a cell in arena pixels.</summary>
    public const float CellSize = 40f;

    /// <summary>Columns of every maze: 32 x 40 = 1280 pixels, the width of the screen.</summary>
    public const int Columns = 32;

    /// <summary>Rows of every maze: 16 x 40 = 640 pixels, leaving 80 pixels for the HUD.</summary>
    public const int Rows = 16;

    /// <summary>Number of cells, for arrays indexed with <see cref="IndexOf"/>.</summary>
    public const int CellCount = Columns * Rows;

    private readonly Tile[,] _tiles;

    private StageMap(Tile[,] tiles, IReadOnlyList<SpawnPoint> spawns)
    {
        _tiles = tiles;
        Spawns = spawns;
    }

    /// <summary>Width of the arena in pixels.</summary>
    public static float Width => Columns * CellSize;

    /// <summary>Height of the arena in pixels.</summary>
    public static float Height => Rows * CellSize;

    /// <summary>Everything that starts somewhere in the maze, in reading order.</summary>
    public IReadOnlyList<SpawnPoint> Spawns { get; }

    /// <summary>True if the maze has barriers at all.</summary>
    public bool HasBarriers
    {
        get
        {
            foreach (var tile in _tiles)
            {
                if (tile is Tile.BarrierA or Tile.BarrierB)
                {
                    return true;
                }
            }

            return false;
        }
    }

    /// <summary>Where Seiji-Man starts.</summary>
    public Cell PlayerStart
    {
        get
        {
            foreach (var spawn in Spawns)
            {
                if (spawn.Kind == Spawn.Player)
                {
                    return spawn.Cell;
                }
            }

            throw new InvalidOperationException("The maze has no player start.");
        }
    }

    /// <summary>
    /// Builds a maze from text rows. Throws on a wrong size or an unknown character, so a typo
    /// in a maze fails the tests instead of producing a strange level.
    /// </summary>
    /// <param name="rows">Exactly <see cref="Rows"/> strings of <see cref="Columns"/> characters.</param>
    public static StageMap Parse(IReadOnlyList<string> rows)
    {
        if (rows.Count != Rows)
        {
            throw new FormatException($"A maze needs {Rows} rows, got {rows.Count}.");
        }

        var tiles = new Tile[Columns, Rows];
        var spawns = new List<SpawnPoint>();
        for (var row = 0; row < Rows; row++)
        {
            var line = rows[row];
            if (line.Length != Columns)
            {
                throw new FormatException($"Row {row} has {line.Length} characters instead of {Columns}.");
            }

            for (var column = 0; column < Columns; column++)
            {
                var (tile, spawn) = Decode(line[column], column, row);
                tiles[column, row] = tile;
                if (spawn is { } kind)
                {
                    spawns.Add(new SpawnPoint(kind, new Cell(column, row)));
                }
            }
        }

        return new StageMap(tiles, spawns);
    }

    /// <summary>Tile of a cell; anything outside the maze counts as wall.</summary>
    /// <param name="cell">Grid position.</param>
    public Tile TileAt(Cell cell) => IsInside(cell) ? _tiles[cell.Column, cell.Row] : Tile.Wall;

    /// <summary>Tile under a point.</summary>
    /// <param name="point">Arena position.</param>
    public Tile TileAt(Vector2 point) => TileAt(CellOf(point));

    /// <summary>True if the cell is on the maze.</summary>
    /// <param name="cell">Grid position.</param>
    public static bool IsInside(Cell cell) =>
        cell.Column >= 0 && cell.Column < Columns && cell.Row >= 0 && cell.Row < Rows;

    /// <summary>True for tiles that stop light and everybody.</summary>
    /// <param name="tile">The tile.</param>
    public static bool IsBlocking(Tile tile) => tile == Tile.Wall;

    /// <summary>True for the tiles only chasers may enter.</summary>
    /// <param name="tile">The tile.</param>
    public static bool IsStation(Tile tile) => tile is Tile.Station or Tile.Gate;

    /// <summary>The direction a belt carries, or null for any other tile.</summary>
    /// <param name="tile">The tile.</param>
    public static Direction? BeltDirection(Tile tile) => tile switch
    {
        Tile.BeltUp => Direction.Up,
        Tile.BeltRight => Direction.Right,
        Tile.BeltDown => Direction.Down,
        Tile.BeltLeft => Direction.Left,
        _ => null,
    };

    /// <summary>
    /// The next cell in a direction. The left and right edges are joined: a corridor that leaves
    /// one side comes back on the other (the tunnels).
    /// </summary>
    /// <param name="cell">Grid position.</param>
    /// <param name="direction">Where to go.</param>
    public static Cell Neighbor(Cell cell, Direction direction) => direction switch
    {
        Direction.Up => new Cell(cell.Column, cell.Row - 1),
        Direction.Down => new Cell(cell.Column, cell.Row + 1),
        Direction.Right => new Cell((cell.Column + 1) % Columns, cell.Row),
        _ => new Cell((cell.Column + Columns - 1) % Columns, cell.Row),
    };

    /// <summary>
    /// True if the walls, the station and the belts allow a step. Barriers are not checked here:
    /// they change with time, so <c>StageRun</c> adds them.
    /// </summary>
    /// <param name="from">Cell being left.</param>
    /// <param name="direction">Where to go.</param>
    /// <param name="mayEnterStation">True for chasers.</param>
    public bool AllowsStep(Cell from, Direction direction, bool mayEnterStation)
    {
        var next = TileAt(Neighbor(from, direction));
        if (IsBlocking(next) || (IsStation(next) && !mayEnterStation))
        {
            return false;
        }

        // Nobody walks against a belt, neither getting on nor getting off.
        var back = Directions.Opposite(direction);
        return BeltDirection(next) != back && BeltDirection(TileAt(from)) != back;
    }

    /// <summary>Position of a cell in an array with <see cref="CellCount"/> entries.</summary>
    /// <param name="cell">A cell inside the maze.</param>
    public static int IndexOf(Cell cell) => cell.Row * Columns + cell.Column;

    /// <summary>Cell that contains a point.</summary>
    /// <param name="point">Arena position.</param>
    public static Cell CellOf(Vector2 point) =>
        new((int)MathF.Floor(point.X / CellSize), (int)MathF.Floor(point.Y / CellSize));

    /// <summary>Center of a cell, in pixels.</summary>
    /// <param name="cell">Grid position.</param>
    public static Vector2 CenterOf(Cell cell) =>
        new((cell.Column + 0.5f) * CellSize, (cell.Row + 0.5f) * CellSize);

    /// <summary>Cells where something of a kind starts.</summary>
    /// <param name="kind">What to look for.</param>
    public IEnumerable<Cell> CellsOf(Spawn kind)
    {
        foreach (var spawn in Spawns)
        {
            if (spawn.Kind == kind)
            {
                yield return spawn.Cell;
            }
        }
    }

    private static (Tile Tile, Spawn? Spawn) Decode(char character, int column, int row) => character switch
    {
        '#' => (Tile.Wall, null),
        '.' => (Tile.Floor, Spawn.Tax),
        ' ' => (Tile.Floor, null),
        'H' => (Tile.Station, null),
        '-' => (Tile.Gate, null),
        'B' => (Tile.BarrierA, null),
        'b' => (Tile.BarrierB, null),
        '^' => (Tile.BeltUp, Spawn.Tax),
        '>' => (Tile.BeltRight, Spawn.Tax),
        'v' => (Tile.BeltDown, Spawn.Tax),
        '<' => (Tile.BeltLeft, Spawn.Tax),
        'o' => (Tile.Floor, Spawn.Immunity),
        'd' => (Tile.Floor, Spawn.Evidence),
        '@' => (Tile.Floor, Spawn.Player),
        'C' => (Tile.Floor, Spawn.PatrolCar),
        'I' => (Tile.Station, Spawn.Investigator),
        'P' => (Tile.Station, Spawn.Prosecutor),
        'A' => (Tile.Station, Spawn.Auditor),
        _ => throw new FormatException($"Unknown maze character '{character}' at column {column}, row {row}."),
    };
}
