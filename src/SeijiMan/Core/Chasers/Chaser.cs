using System;
using System.Collections.Generic;
using System.Numerics;
using SeijiMan.Core.Arena;

namespace SeijiMan.Core.Chasers;

/// <summary>What a chaser is doing.</summary>
public enum ChaserState
{
    /// <summary>In the station (or parked), waiting for its turn to leave.</summary>
    Waiting,

    /// <summary>After Seiji-Man.</summary>
    Chasing,

    /// <summary>On a coffee break: wanders around, but still arrests anyone it bumps into.</summary>
    OnBreak,

    /// <summary>Running away from an immune Seiji-Man.</summary>
    Fleeing,

    /// <summary>Sent to a desk job: harmless, back in the station for a while.</summary>
    Transferred,
}

/// <summary>What a chaser knows about the run when it decides. Built once per frame.</summary>
/// <param name="PlayerCell">The cell Seiji-Man is mostly on.</param>
/// <param name="PlayerDirection">Where he is going.</param>
/// <param name="Evidence">Folders still in the maze.</param>
/// <param name="Rules">Rules of the run.</param>
/// <param name="CanStep">Whether a chaser may step from a cell in a direction right now.</param>
/// <param name="FromPlayer">Distances measured from Seiji-Man (already explored).</param>
/// <param name="TileAt">Tile of a cell.</param>
public sealed record ChaserContext(
    Cell PlayerCell,
    Direction PlayerDirection,
    IReadOnlyList<Cell> Evidence,
    RunRules Rules,
    Func<Cell, Direction, bool> CanStep,
    MazePaths FromPlayer,
    Func<Cell, Tile> TileAt);

/// <summary>
/// One chaser: a walker that picks a corridor at every cell center. The profile decides the goal;
/// the route to it is a breadth-first search. Chasers never turn around in a corridor, except
/// when their state changes, which gives the player a fair way to shake them off.
/// </summary>
public sealed class Chaser
{
    /// <summary>Fleeing chasers move at this fraction of their speed, so they can be caught.</summary>
    public const float FleeingSpeedFactor = 0.6f;

    /// <summary>Chasers on a coffee break move at this fraction of their speed.</summary>
    public const float BreakSpeedFactor = 0.7f;

    private readonly MazePaths _paths = new();
    private readonly Cell _home;
    private readonly List<Direction> _options = new();
    private float _wait;
    private float _sinceTurn;

    /// <summary>Creates a chaser that waits at its start.</summary>
    /// <param name="profile">Its personality.</param>
    /// <param name="home">Where it starts and where it returns to.</param>
    /// <param name="waitSeconds">Seconds before it starts working.</param>
    public Chaser(ChaserProfile profile, Cell home, float waitSeconds)
    {
        Profile = profile;
        _home = home;
        Walker = new MazeWalker(home, Direction.Down);
        SendHome(waitSeconds);
    }

    /// <summary>Its personality.</summary>
    public ChaserProfile Profile { get; }

    /// <summary>Where it is and where it goes.</summary>
    public MazeWalker Walker { get; }

    /// <summary>What it is doing.</summary>
    public ChaserState State { get; private set; }

    /// <summary>Center, in arena pixels.</summary>
    public Vector2 Position => Walker.Position;

    /// <summary>True if touching it means an arrest right now.</summary>
    public bool IsDangerous => State is ChaserState.Chasing or ChaserState.OnBreak;

    /// <summary>Seconds left at the desk or in the station.</summary>
    public float WaitLeft => _wait;

    /// <summary>Puts it back at its start (a new attempt after an arrest).</summary>
    /// <param name="waitSeconds">Seconds before it starts working.</param>
    public void SendHome(float waitSeconds)
    {
        Walker.Place(_home, Direction.Down);
        State = ChaserState.Waiting;
        _wait = waitSeconds;
        _sinceTurn = 0f;
    }

    /// <summary>Sends it to a desk job.</summary>
    /// <param name="seconds">For how long.</param>
    public void Transfer(float seconds)
    {
        SendHome(seconds);
        State = ChaserState.Transferred;
    }

    /// <summary>
    /// Follows the mood of the run (immunity, coffee break or chase). A chaser that starts
    /// fleeing turns around at once, which is also the visual clue that the tables have turned.
    /// </summary>
    /// <param name="mood">The state every working chaser should be in.</param>
    /// <param name="mayReverse">Whether turning around here is allowed (never against a belt).</param>
    public void SetMood(ChaserState mood, bool mayReverse)
    {
        if (State is ChaserState.Waiting or ChaserState.Transferred || State == mood)
        {
            return;
        }

        State = mood;
        if (mood == ChaserState.Fleeing && mayReverse)
        {
            Walker.Reverse();
            _sinceTurn = 0f;
        }
    }

    /// <summary>Speed right now, in pixels per second.</summary>
    /// <param name="rules">Rules of the run.</param>
    /// <param name="tile">Tile under it.</param>
    public float SpeedNow(RunRules rules, Tile tile)
    {
        var speed = rules.PlayerSpeed * rules.ChaserSpeedFactor * Profile.SpeedFactor;
        if (Profile.AccelerationSeconds > 0f)
        {
            var progress = Math.Clamp(_sinceTurn / Profile.AccelerationSeconds, 0f, 1f);
            speed *= Profile.CornerSpeedFactor + (1f - Profile.CornerSpeedFactor) * progress;
        }

        speed *= State switch
        {
            ChaserState.Fleeing => FleeingSpeedFactor,
            ChaserState.OnBreak => BreakSpeedFactor,
            _ => 1f,
        };
        return StageMap.BeltDirection(tile) is null ? speed : speed * rules.BeltSpeedFactor;
    }

    /// <summary>Advances one frame.</summary>
    /// <param name="context">What it knows.</param>
    /// <param name="random">Source of its mistakes.</param>
    /// <param name="mood">State of the working chasers, taken when it leaves the station.</param>
    /// <param name="deltaSeconds">Frame duration.</param>
    public void Update(ChaserContext context, Random random, ChaserState mood, float deltaSeconds)
    {
        if (State is ChaserState.Waiting or ChaserState.Transferred)
        {
            _wait -= deltaSeconds;
            if (_wait > 0f)
            {
                return;
            }

            _wait = 0f;
            State = mood;
        }

        _sinceTurn += deltaSeconds;
        var distance = SpeedNow(context.Rules, context.TileAt(Walker.Cell)) * deltaSeconds;
        Walker.Advance(distance, () => Choose(context, random));
    }

    /// <summary>Picks a corridor at a cell center.</summary>
    private Direction? Choose(ChaserContext context, Random random)
    {
        var cell = Walker.Cell;
        var back = Directions.Opposite(Walker.Direction);
        _options.Clear();
        foreach (var direction in Directions.All)
        {
            if (direction != back && context.CanStep(cell, direction))
            {
                _options.Add(direction);
            }
        }

        var inStation = StageMap.IsStation(context.TileAt(cell));
        if (_options.Count == 0 || inStation)
        {
            // Dead ends only happen in front of a closed barrier or inside the station.
            if (context.CanStep(cell, back))
            {
                _options.Add(back);
            }

            if (_options.Count == 0)
            {
                return null;
            }
        }

        var chosen = _options.Count == 1 ? _options[0] : Decide(context, random, inStation, back);
        if (chosen != Walker.Direction)
        {
            _sinceTurn = 0f;
        }

        return chosen;
    }

    private Direction Decide(ChaserContext context, Random random, bool inStation, Direction back)
    {
        if (!inStation)
        {
            if (State == ChaserState.Fleeing)
            {
                return Farthest(context);
            }

            // A wrong turn now and then: a chaser that never errs cannot be shaken off.
            if (State == ChaserState.OnBreak || random.NextDouble() < context.Rules.ChaserMistakeChance)
            {
                return _options[random.Next(_options.Count)];
            }
        }

        _paths.Explore(Walker.Cell, context.CanStep, inStation ? null : back);
        return _paths.FirstStepTo(Goal(context))
            ?? _paths.FirstStepTo(context.PlayerCell)
            ?? _options[random.Next(_options.Count)];
    }

    /// <summary>The corridor whose next cell is farthest from Seiji-Man.</summary>
    private Direction Farthest(ChaserContext context)
    {
        var best = _options[0];
        var bestDistance = -1;
        foreach (var direction in _options)
        {
            var distance = context.FromPlayer.DistanceTo(StageMap.Neighbor(Walker.Cell, direction));
            if (distance > bestDistance)
            {
                best = direction;
                bestDistance = distance;
            }
        }

        return best;
    }

    /// <summary>Where the personality wants to be.</summary>
    private Cell Goal(ChaserContext context)
    {
        if (Profile.GuardRadiusCells > 0
            && context.Evidence.Count > 0
            && context.FromPlayer.DistanceTo(Walker.Cell) > Profile.GuardRadiusCells)
        {
            return ClosestToPlayer(context);
        }

        // Look down the corridor Seiji-Man is running along, up to the first wall.
        var goal = context.PlayerCell;
        for (var i = 0; i < Profile.LookaheadCells && context.CanStep(goal, context.PlayerDirection); i++)
        {
            goal = StageMap.Neighbor(goal, context.PlayerDirection);
        }

        // Already waiting there: go and get him.
        return goal == Walker.Cell ? context.PlayerCell : goal;
    }

    private static Cell ClosestToPlayer(ChaserContext context)
    {
        var best = context.Evidence[0];
        foreach (var cell in context.Evidence)
        {
            if (context.FromPlayer.DistanceTo(cell) < context.FromPlayer.DistanceTo(best))
            {
                best = cell;
            }
        }

        return best;
    }
}
