using System;
using System.Collections.Generic;
using SeijiMan.Core.Arena;
using SeijiMan.Core.Chasers;

namespace SeijiMan.Core.Controllers;

/// <summary>Anything that can play Seiji-Man: a device or the bot.</summary>
public interface IPlayerController
{
    /// <summary>What it wants this frame.</summary>
    /// <param name="run">The run, read-only.</param>
    /// <param name="deltaSeconds">Frame duration.</param>
    RunCommand GetCommand(IRunView run, float deltaSeconds);
}

/// <summary>How well a bot plays.</summary>
/// <param name="Name">Shown in reports.</param>
/// <param name="MistakeChance">Chance of a random turn at every cell.</param>
/// <param name="OversightChance">Chance, at every cell, of not looking at the chasers at all.</param>
/// <param name="Caution">Steps of distance it wants to keep from a chaser.</param>
/// <param name="PlansImmunity">True if it goes for evidence and chasers while immune.</param>
public sealed record BotProfile(string Name, float MistakeChance, float OversightChance, int Caution, bool PlansImmunity)
{
    /// <summary>A beginner: notices chasers late and turns wrong now and then.</summary>
    public static BotProfile Weak { get; } = new("weak", 0.08f, 0.5f, 2, false);

    /// <summary>An average player.</summary>
    public static BotProfile Medium { get; } = new("medium", 0.03f, 0.25f, 4, true);

    /// <summary>A careful player who makes no mistakes.</summary>
    public static BotProfile Strong { get; } = new("strong", 0f, 0f, 6, true);
}

/// <summary>
/// Plays the game by the same rules as a person, for the balance simulation. On every new cell
/// it searches the cheapest route to something worth collecting, where cells near a chaser
/// are expensive, and takes the first step.
/// </summary>
public sealed class PlayerBot : IPlayerController
{
    private const int DangerCost = 14;

    private readonly BotProfile _profile;
    private readonly Random _random;
    private readonly MazePaths _threat = new();
    private readonly int[] _danger = new int[StageMap.CellCount];
    private readonly int[] _cost = new int[StageMap.CellCount];
    private readonly Direction[] _first = new Direction[StageMap.CellCount];
    private readonly PriorityQueue<Cell, int> _open = new();
    private int _nearest;
    private Cell? _decidedAt;
    private Direction _decision = Direction.Left;

    /// <summary>Creates a bot.</summary>
    /// <param name="profile">How well it plays.</param>
    /// <param name="random">Source of its mistakes.</param>
    public PlayerBot(BotProfile profile, Random random)
    {
        _profile = profile;
        _random = random;
    }

    /// <inheritdoc />
    public RunCommand GetCommand(IRunView run, float deltaSeconds)
    {
        if (run.Phase != RunPhase.Running)
        {
            _decidedAt = null;
            return RunCommand.None;
        }

        // Decide on the way to the next center, the way a person presses the key before the corner.
        var next = run.Player.IsMoving ? StageMap.Neighbor(run.Player.Cell, run.Player.Direction) : run.Player.Cell;
        if (_decidedAt != next || !run.Player.IsMoving)
        {
            _decidedAt = next;
            _decision = Decide(run, next);
        }

        // Turning around in the middle of a corridor is for emergencies only.
        if (run.Player.Offset > 0f && _decision == Directions.Opposite(run.Player.Direction) && !IsThreatAhead(run))
        {
            return RunCommand.None;
        }

        return new RunCommand(Directions.VectorOf(_decision));
    }

    private bool IsThreatAhead(IRunView run)
    {
        MeasureDanger(run);
        return _danger[StageMap.IndexOf(StageMap.Neighbor(run.Player.Cell, run.Player.Direction))] > 0;
    }

    private Direction Decide(IRunView run, Cell from)
    {
        MeasureDanger(run);
        if (_random.NextDouble() < _profile.OversightChance)
        {
            Array.Clear(_danger);
            _nearest = MazePaths.Unreachable;
        }

        if (_random.NextDouble() < _profile.MistakeChance)
        {
            var wrong = Directions.All[_random.Next(4)];
            if (run.CanPlayerStep(from, wrong))
            {
                return wrong;
            }
        }

        Array.Fill(_cost, int.MaxValue);
        _cost[StageMap.IndexOf(from)] = 0;
        _open.Clear();
        _open.Enqueue(from, 0);
        var bestScore = int.MinValue;
        var best = run.Player.Direction;
        while (_open.TryDequeue(out var cell, out var cost))
        {
            if (cost > _cost[StageMap.IndexOf(cell)])
            {
                continue;
            }

            if (cell != from)
            {
                var score = Worth(run, cell) - cost;
                if (score > bestScore)
                {
                    bestScore = score;
                    best = _first[StageMap.IndexOf(cell)];
                }
            }

            foreach (var direction in Directions.All)
            {
                if (!run.CanPlayerStep(cell, direction))
                {
                    continue;
                }

                var next = StageMap.Neighbor(cell, direction);
                var index = StageMap.IndexOf(next);
                var total = cost + 1 + _danger[index];
                if (total < _cost[index])
                {
                    _cost[index] = total;
                    _first[index] = cell == from ? direction : _first[StageMap.IndexOf(cell)];
                    _open.Enqueue(next, total);
                }
            }
        }

        return best;
    }

    /// <summary>How much a cell is worth, in steps the bot would walk for it.</summary>
    private int Worth(IRunView run, Cell cell)
    {
        var worth = 0;
        if (run.HasTax(cell))
        {
            // The last coins end the run: a planner destroys the evidence first.
            worth = _profile.PlansImmunity && run.TaxesLeft <= 4 && run.Evidence.Count > 0 ? 60 : 100;
        }

        if (run.Bag is { } bag && bag.Cell == cell)
        {
            worth = 112;
        }

        foreach (var spot in run.Immunities)
        {
            if (spot.Cell == cell && spot.IsReady && run.ImmunityLeft <= 1f)
            {
                worth = IsAnyoneNear() ? 125 : _profile.PlansImmunity && run.Evidence.Count > 0 && run.TaxesLeft < 60 ? 115 : worth;
            }
        }

        if (!_profile.PlansImmunity || run.ImmunityLeft <= 0f)
        {
            return worth;
        }

        foreach (var evidence in run.Evidence)
        {
            if (evidence == cell && _cost[StageMap.IndexOf(cell)] < run.ImmunityLeft * run.Rules.PlayerSpeed / StageMap.CellSize)
            {
                worth = 145;
            }
        }

        return worth;
    }

    private bool IsAnyoneNear() => _nearest <= _profile.Caution + 3;

    /// <summary>Makes the cells around every dangerous chaser expensive, more so the closer they are.</summary>
    private void MeasureDanger(IRunView run)
    {
        Array.Clear(_danger);
        _nearest = MazePaths.Unreachable;
        foreach (var chaser in run.Chasers)
        {
            if (!chaser.IsDangerous && !(chaser.State == ChaserState.Fleeing && run.ImmunityLeft < 0.8f))
            {
                continue;
            }

            _threat.Explore(chaser.Walker.NearestCell, run.CanPlayerStep, Directions.Opposite(chaser.Walker.Direction));
            _nearest = Math.Min(_nearest, _threat.DistanceTo(run.Player.NearestCell));
            for (var row = 0; row < StageMap.Rows; row++)
            {
                for (var column = 0; column < StageMap.Columns; column++)
                {
                    var cell = new Cell(column, row);
                    var closeness = _profile.Caution + 1 - _threat.DistanceTo(cell);
                    if (closeness > 0)
                    {
                        _danger[StageMap.IndexOf(cell)] += closeness * closeness * DangerCost / 4;
                    }
                }
            }
        }
    }
}
