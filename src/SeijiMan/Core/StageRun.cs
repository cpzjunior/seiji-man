using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using SeijiMan.Core.Arena;
using SeijiMan.Core.Chasers;
using SeijiMan.Core.Events;

namespace SeijiMan.Core;

/// <summary>Where a run is in its life.</summary>
public enum RunPhase
{
    /// <summary>3, 2, 1...</summary>
    Countdown,

    /// <summary>Everybody moves.</summary>
    Running,

    /// <summary>A short pause after an arrest, before the next attempt.</summary>
    Arrested,

    /// <summary>Cleared, or out of habeas corpus.</summary>
    Over,
}

/// <summary>Read-only view of a run, for controllers (the bot) and for drawing.</summary>
public interface IRunView
{
    /// <summary>The maze.</summary>
    StageMap Map { get; }

    /// <summary>Current rules.</summary>
    RunRules Rules { get; }

    /// <summary>Seiji-Man.</summary>
    MazeWalker Player { get; }

    /// <summary>Everyone after him.</summary>
    IReadOnlyList<Chaser> Chasers { get; }

    /// <summary>Evidence folders still in the maze.</summary>
    IReadOnlyList<Cell> Evidence { get; }

    /// <summary>Spots with an immunity decree, printed or waiting to be reissued.</summary>
    IReadOnlyList<ImmunitySpot> Immunities { get; }

    /// <summary>The cash bag lying around, if any.</summary>
    CashBag? Bag { get; }

    /// <summary>Seconds left of Parliamentary Immunity (0 when inactive).</summary>
    float ImmunityLeft { get; }

    /// <summary>Tax coins still in the maze.</summary>
    int TaxesLeft { get; }

    /// <summary>Current phase.</summary>
    RunPhase Phase { get; }

    /// <summary>True if there is a tax coin on a cell.</summary>
    /// <param name="cell">The cell.</param>
    bool HasTax(Cell cell);

    /// <summary>True if Seiji-Man may step from a cell in a direction right now.</summary>
    /// <param name="from">Cell being left.</param>
    /// <param name="direction">Where to go.</param>
    bool CanPlayerStep(Cell from, Direction direction);
}

/// <summary>A place where Parliamentary Immunity is granted.</summary>
/// <param name="cell">Where.</param>
public sealed class ImmunitySpot(Cell cell)
{
    /// <summary>Where it is.</summary>
    public Cell Cell { get; } = cell;

    /// <summary>Seconds until the decree is reissued; 0 when it is ready.</summary>
    public float ReissueLeft { get; internal set; }

    /// <summary>True if the decree can be collected.</summary>
    public bool IsReady => ReissueLeft <= 0f;
}

/// <summary>A bag full of money that stays for a few seconds.</summary>
/// <param name="cell">Where.</param>
/// <param name="seconds">How long it stays.</param>
public sealed class CashBag(Cell cell, float seconds)
{
    /// <summary>Where it is.</summary>
    public Cell Cell { get; } = cell;

    /// <summary>Seconds until it disappears.</summary>
    public float SecondsLeft { get; internal set; } = seconds;
}

/// <summary>
/// One attempt at a stage: the rules of the game, with no drawing and no MonoGame. The scene
/// feeds it a <see cref="RunCommand"/> every frame and everything that happens is reported through
/// events. Everything random comes from the seed, so a test (or a balance simulation) can replay
/// exactly the same situation.
/// </summary>
public sealed class StageRun : IRunView
{
    /// <summary>Length of the countdown at the start.</summary>
    public const float CountdownSeconds = 3f;

    /// <summary>Length of the countdown after an arrest: the player already knows the maze.</summary>
    public const float RetryCountdownSeconds = 1.5f;

    /// <summary>Pause after an arrest.</summary>
    public const float ArrestSeconds = 1.6f;

    /// <summary>Longest frame accepted; a slow frame is simulated as at most this much time.</summary>
    public const float MaxStepSeconds = 1f / 30f;

    /// <summary>The first chaser leaves this long after "GO".</summary>
    private const float FirstReleaseSeconds = 0.5f;

    /// <summary>A cash bag never appears closer than this many steps to Seiji-Man.</summary>
    private const int BagClearance = 8;

    private readonly IEventBus _events;
    private readonly Random _bagRandom;
    private readonly Random _aiRandom;
    private readonly bool[] _taxes = new bool[StageMap.CellCount];
    private readonly List<Cell> _evidence;
    private readonly List<ImmunitySpot> _immunities;
    private readonly List<Chaser> _chasers = new();
    private readonly List<Cell> _bagCells = new();
    private readonly MazePaths _fromPlayer = new();
    private readonly int _taxesTotal;
    private readonly int _evidenceTotal;
    private readonly Func<Cell, Direction, bool> _chaserStep;
    private readonly Func<Cell, Direction, bool> _playerStep;
    private readonly Func<Cell, Tile> _tileAt;
    private readonly Func<Direction?> _choosePlayer;
    private readonly Action _playerArrived;
    private Cell? _exploredFrom;
    private float _countdown = CountdownSeconds;
    private int _lastTick = (int)CountdownSeconds + 1;
    private float _arrestTimer;
    private float _moodTimer;
    private bool _onBreak;
    private float _bagTimer;
    private float _barrierClock;
    private bool _firstGroupClosed = true;
    private int _transferChain;
    private int _money;
    private Vector2 _wish;

    /// <summary>Sets up the stage.</summary>
    /// <param name="map">The maze.</param>
    /// <param name="rules">Rules of this run.</param>
    /// <param name="events">Where events are published.</param>
    /// <param name="seed">Seed of every random choice.</param>
    public StageRun(StageMap map, RunRules rules, IEventBus events, int seed)
    {
        Map = map;
        Rules = rules;
        _events = events;
        _bagRandom = new Random(seed);
        _aiRandom = new Random(unchecked(seed * 31 + 7));
        _tileAt = map.TileAt;
        _playerStep = CanPlayerStep;
        _chaserStep = CanChaserStep;
        _choosePlayer = ChoosePlayerDirection;
        _playerArrived = CollectWhatIsHere;

        Player = new MazeWalker(map.PlayerStart, Direction.Left);
        foreach (var cell in map.CellsOf(Spawn.Tax))
        {
            _taxes[StageMap.IndexOf(cell)] = true;
            _bagCells.Add(cell);
            _taxesTotal++;
        }

        TaxesLeft = _taxesTotal;
        _evidence = map.CellsOf(Spawn.Evidence).ToList();
        _evidenceTotal = _evidence.Count;
        _immunities = map.CellsOf(Spawn.Immunity).Select(cell => new ImmunitySpot(cell)).ToList();

        // Released in the order of the enum, so the map layout does not decide who comes first.
        var starts = map.Spawns
            .Where(spawn => ChaserCatalog.FromSpawn(spawn.Kind) is not null)
            .OrderBy(spawn => spawn.Kind);
        foreach (var spawn in starts)
        {
            var profile = ChaserCatalog.Get(ChaserCatalog.FromSpawn(spawn.Kind)!.Value);
            _chasers.Add(new Chaser(profile, spawn.Cell, ReleaseTime(_chasers.Count)));
        }

        LivesLeft = rules.Lives;
        _moodTimer = rules.ChaseSeconds;
        _bagTimer = rules.BagIntervalSeconds;
    }

    /// <inheritdoc />
    public StageMap Map { get; }

    /// <inheritdoc />
    public RunRules Rules { get; }

    /// <inheritdoc />
    public MazeWalker Player { get; }

    /// <inheritdoc />
    public IReadOnlyList<Chaser> Chasers => _chasers;

    /// <inheritdoc />
    public IReadOnlyList<Cell> Evidence => _evidence;

    /// <inheritdoc />
    public IReadOnlyList<ImmunitySpot> Immunities => _immunities;

    /// <inheritdoc />
    public CashBag? Bag { get; private set; }

    /// <inheritdoc />
    public float ImmunityLeft { get; private set; }

    /// <inheritdoc />
    public int TaxesLeft { get; private set; }

    /// <inheritdoc />
    public RunPhase Phase { get; private set; } = RunPhase.Countdown;

    /// <summary>Tax coins the stage had.</summary>
    public int TaxesTotal => _taxesTotal;

    /// <summary>Evidence folders the stage had.</summary>
    public int EvidenceTotal => _evidenceTotal;

    /// <summary>Money in the briefcase.</summary>
    public int Money => _money;

    /// <summary>Habeas corpus left: arrests the player can still survive, the current attempt included.</summary>
    public int LivesLeft { get; private set; }

    /// <summary>Seconds of play since "GO"; countdowns and arrests do not count.</summary>
    public float ElapsedSeconds { get; private set; }

    /// <summary>Seconds left in the countdown.</summary>
    public float CountdownLeft => _countdown;

    /// <summary>True while the chasers have coffee.</summary>
    public bool IsCoffeeBreak => _onBreak;

    /// <summary>Final numbers, once <see cref="Phase"/> is <see cref="RunPhase.Over"/>.</summary>
    public RunResult? Result { get; private set; }

    /// <summary>
    /// Fraction (0 to 1) of the current barrier period that has passed, to warn the player shortly
    /// before the barriers move.
    /// </summary>
    public float BarrierProgress => Rules.BarrierPeriodSeconds <= 0f ? 0f : _barrierClock / Rules.BarrierPeriodSeconds;

    /// <summary>The mood every working chaser should be in.</summary>
    private ChaserState Mood => ImmunityLeft > 0f ? ChaserState.Fleeing : _onBreak ? ChaserState.OnBreak : ChaserState.Chasing;

    /// <inheritdoc />
    public bool HasTax(Cell cell) => _taxes[StageMap.IndexOf(cell)];

    /// <summary>True if a cell holds a barrier that is closed right now.</summary>
    /// <param name="cell">The cell.</param>
    public bool IsBarrierClosed(Cell cell) => Map.TileAt(cell) switch
    {
        Tile.BarrierA => _firstGroupClosed,
        Tile.BarrierB => !_firstGroupClosed,
        _ => false,
    };

    /// <inheritdoc />
    public bool CanPlayerStep(Cell from, Direction direction) =>
        Map.AllowsStep(from, direction, mayEnterStation: false) && !IsBarrierClosed(StageMap.Neighbor(from, direction));

    /// <summary>Advances the run by one frame.</summary>
    /// <param name="deltaSeconds">Frame duration (capped at <see cref="MaxStepSeconds"/>).</param>
    /// <param name="command">What the player's controller wants.</param>
    public void Update(float deltaSeconds, RunCommand command)
    {
        var dt = Math.Clamp(deltaSeconds, 0f, MaxStepSeconds);
        if (Phase != RunPhase.Over)
        {
            // Also during the countdown, so the first move can be chosen in advance.
            Listen(command);
        }

        switch (Phase)
        {
            case RunPhase.Countdown:
                UpdateCountdown(dt);
                return;
            case RunPhase.Arrested:
                UpdateArrest(dt);
                return;
            case RunPhase.Over:
                return;
        }

        ElapsedSeconds += dt;
        UpdateBarriers(dt);
        UpdateImmunity(dt);
        UpdateCoffee(dt);
        UpdateBag(dt);

        MovePlayer(dt);
        if (Phase == RunPhase.Over || CheckChasers())
        {
            return;
        }

        MoveChasers(dt);
        CheckChasers();
    }

    /// <summary>Ends the run at once (debug keys F9 and F10). A forced win counts every tax coin as collected.</summary>
    /// <param name="cleared">True to clear the stage, false to be arrested for good.</param>
    public void ForceEnd(bool cleared)
    {
        if (Phase == RunPhase.Over)
        {
            return;
        }

        if (cleared)
        {
            _money += TaxesLeft * Scoring.TaxValue;
            TaxesLeft = 0;
            Array.Clear(_taxes);
            End(EndCause.Cleared, null);
        }
        else
        {
            LivesLeft = 0;
            End(EndCause.Arrested, _chasers.Count > 0 ? _chasers[0].Profile.Kind : ChaserKind.Investigator);
        }
    }

    /// <summary>Removes every tax coin but the ones on the given cells (tests set up exact situations with it).</summary>
    /// <param name="cells">Cells that keep a coin.</param>
    internal void KeepOnlyTaxesOn(params Cell[] cells)
    {
        Array.Clear(_taxes);
        foreach (var cell in cells)
        {
            _taxes[StageMap.IndexOf(cell)] = true;
        }

        TaxesLeft = cells.Length;
    }

    /// <summary>Puts a cash bag on a cell (tests only).</summary>
    /// <param name="cell">Where.</param>
    internal void AddBag(Cell cell) => Bag = new CashBag(cell, Rules.BagLifetimeSeconds);

    private float ReleaseTime(int order) => FirstReleaseSeconds + order * Rules.ReleaseSeconds;

    private bool CanChaserStep(Cell from, Direction direction) =>
        Map.AllowsStep(from, direction, mayEnterStation: StageMap.IsStation(Map.TileAt(from)))
        && !IsBarrierClosed(StageMap.Neighbor(from, direction));

    /// <summary>
    /// Remembers the last wish until another one replaces it, so a key tapped before the corner
    /// still turns there. Turning around does not need a corner and happens at once.
    /// </summary>
    private void Listen(RunCommand command)
    {
        if (!command.HasDirection)
        {
            return;
        }

        _wish = command.Direction;
        var (first, second) = Directions.Split(_wish, Player.Direction);
        if (Phase == RunPhase.Running
            && second is null
            && first == Directions.Opposite(Player.Direction)
            && Player.Offset > 0f
            && CanPlayerStep(StageMap.Neighbor(Player.Cell, Player.Direction), first.Value))
        {
            Player.Reverse();
        }
    }

    private Direction? ChoosePlayerDirection()
    {
        // The run may end on this very cell; then nobody walks any farther.
        if (Phase != RunPhase.Running)
        {
            return null;
        }

        var (first, second) = Directions.Split(_wish, Player.Direction);
        foreach (var direction in new[] { first, second, Player.Direction })
        {
            if (direction is { } wanted && CanPlayerStep(Player.Cell, wanted))
            {
                return wanted;
            }
        }

        return null;
    }

    private void MovePlayer(float dt)
    {
        var speed = Rules.PlayerSpeed;
        if (StageMap.BeltDirection(Map.TileAt(Player.Cell)) is not null)
        {
            speed *= Rules.BeltSpeedFactor;
        }

        Player.Advance(speed * dt, _choosePlayer, _playerArrived);
    }

    private void CollectWhatIsHere()
    {
        var cell = Player.Cell;
        var position = StageMap.CenterOf(cell);

        // Immunity first: a decree and the last coin on the same route must both count.
        foreach (var spot in _immunities)
        {
            if (spot.IsReady && spot.Cell == cell)
            {
                spot.ReissueLeft = Rules.ImmunityReissueSeconds;
                StartImmunity(position);
            }
        }

        if (Bag is { } bag && bag.Cell == cell)
        {
            Bag = null;
            _bagTimer = Rules.BagIntervalSeconds;
            _money += Scoring.BagValue;
            _events.Publish(new BagCollected(position, Scoring.BagValue));
        }

        if (_evidence.Contains(cell))
        {
            if (ImmunityLeft > 0f)
            {
                _evidence.Remove(cell);
                _money += Scoring.EvidenceValue;
                _events.Publish(new EvidenceShredded(position, Scoring.EvidenceValue, _evidence.Count));
            }
            else
            {
                _events.Publish(new EvidenceTouched(position));
            }
        }

        if (HasTax(cell))
        {
            _taxes[StageMap.IndexOf(cell)] = false;
            TaxesLeft--;
            _money += Scoring.TaxValue;
            _events.Publish(new TaxCollected(position, _taxesTotal - TaxesLeft, _taxesTotal));
            if (TaxesLeft == 0)
            {
                End(EndCause.Cleared, null);
            }
        }
    }

    private void StartImmunity(Vector2 position)
    {
        ImmunityLeft = Rules.ImmunitySeconds;
        _transferChain = 0;
        ApplyMood();
        _events.Publish(new ImmunityStarted(position, Rules.ImmunitySeconds));
    }

    private void UpdateImmunity(float dt)
    {
        foreach (var spot in _immunities)
        {
            spot.ReissueLeft = MathF.Max(0f, spot.ReissueLeft - dt);
        }

        if (ImmunityLeft <= 0f)
        {
            return;
        }

        ImmunityLeft = MathF.Max(0f, ImmunityLeft - dt);
        if (ImmunityLeft <= 0f)
        {
            ApplyMood();
            _events.Publish(new ImmunityEnded());
        }
    }

    /// <summary>Alternates between chase and coffee break. The clock waits while everybody flees.</summary>
    private void UpdateCoffee(float dt)
    {
        if (ImmunityLeft > 0f || Rules.CoffeeSeconds <= 0f)
        {
            return;
        }

        _moodTimer -= dt;
        if (_moodTimer > 0f)
        {
            return;
        }

        _onBreak = !_onBreak;
        _moodTimer = _onBreak ? Rules.CoffeeSeconds : Rules.ChaseSeconds;
        ApplyMood();
        _events.Publish(new CoffeeBreak(_onBreak));
    }

    private void UpdateBarriers(float dt)
    {
        if (Rules.BarrierPeriodSeconds <= 0f)
        {
            return;
        }

        _barrierClock += dt;
        if (_barrierClock < Rules.BarrierPeriodSeconds)
        {
            return;
        }

        _barrierClock -= Rules.BarrierPeriodSeconds;
        _firstGroupClosed = !_firstGroupClosed;
        _exploredFrom = null;
        _events.Publish(new BarriersMoved());
    }

    private void UpdateBag(float dt)
    {
        if (Bag is { } bag)
        {
            bag.SecondsLeft -= dt;
            if (bag.SecondsLeft <= 0f)
            {
                Bag = null;
                _bagTimer = Rules.BagIntervalSeconds;
            }

            return;
        }

        if (Rules.BagIntervalSeconds <= 0f)
        {
            return;
        }

        _bagTimer -= dt;
        if (_bagTimer > 0f)
        {
            return;
        }

        _bagTimer = Rules.BagIntervalSeconds;
        ExploreFromPlayer();
        for (var attempt = 0; attempt < 30; attempt++)
        {
            var cell = _bagCells[_bagRandom.Next(_bagCells.Count)];
            var distance = _fromPlayer.DistanceTo(cell);
            if (distance is >= BagClearance and not MazePaths.Unreachable)
            {
                Bag = new CashBag(cell, Rules.BagLifetimeSeconds);
                _events.Publish(new BagAppeared(StageMap.CenterOf(cell)));
                return;
            }
        }
    }

    /// <summary>
    /// Measures the maze from Seiji-Man. He needs about 12 frames per cell, so the distances are
    /// kept until he reaches another cell or the barriers move.
    /// </summary>
    private void ExploreFromPlayer()
    {
        if (_exploredFrom == Player.NearestCell)
        {
            return;
        }

        _exploredFrom = Player.NearestCell;
        _fromPlayer.Explore(Player.NearestCell, _playerStep);
    }

    private void MoveChasers(float dt)
    {
        ExploreFromPlayer();
        var context = new ChaserContext(Player.NearestCell, Player.Direction, _evidence, Rules, _chaserStep, _fromPlayer, _tileAt);
        foreach (var chaser in _chasers)
        {
            chaser.Update(context, _aiRandom, Mood, dt);
        }
    }

    private void ApplyMood()
    {
        foreach (var chaser in _chasers)
        {
            var walker = chaser.Walker;
            var mayReverse = walker.Offset <= 0f
                || CanChaserStep(StageMap.Neighbor(walker.Cell, walker.Direction), Directions.Opposite(walker.Direction));
            chaser.SetMood(Mood, mayReverse);
        }
    }

    /// <summary>Contact with a chaser: an arrest, or a transfer while the immunity lasts.</summary>
    /// <returns>True if Seiji-Man was arrested.</returns>
    private bool CheckChasers()
    {
        foreach (var chaser in _chasers)
        {
            if (chaser.State is ChaserState.Waiting or ChaserState.Transferred
                || MazeWalker.Distance(chaser.Position, Player.Position) >= chaser.Profile.CatchDistance)
            {
                continue;
            }

            if (chaser.IsDangerous)
            {
                Arrest(chaser.Profile.Kind);
                return true;
            }

            if (chaser.Profile.CanBeTransferred)
            {
                var position = chaser.Position;
                var money = Scoring.TransferMoney(++_transferChain);
                _money += money;
                chaser.Transfer(Rules.TransferSeconds);
                _events.Publish(new ChaserTransferred(chaser.Profile.Kind, position, money));
            }
        }

        return false;
    }

    private void Arrest(ChaserKind kind)
    {
        LivesLeft--;
        _events.Publish(new PlayerArrested(kind, Player.Position, LivesLeft));
        if (LivesLeft <= 0)
        {
            End(EndCause.Arrested, kind);
            return;
        }

        Phase = RunPhase.Arrested;
        _arrestTimer = ArrestSeconds;
    }

    /// <summary>After the pause everybody goes back to the start; coins and evidence stay as they were.</summary>
    private void UpdateArrest(float dt)
    {
        _arrestTimer -= dt;
        if (_arrestTimer > 0f)
        {
            return;
        }

        Player.Place(Map.PlayerStart, Direction.Left);
        _wish = Vector2.Zero;
        ImmunityLeft = 0f;
        _onBreak = false;
        _moodTimer = Rules.ChaseSeconds;
        for (var i = 0; i < _chasers.Count; i++)
        {
            _chasers[i].SendHome(ReleaseTime(i));
        }

        Phase = RunPhase.Countdown;
        _countdown = RetryCountdownSeconds;
        _lastTick = (int)MathF.Ceiling(RetryCountdownSeconds) + 1;
    }

    private void UpdateCountdown(float dt)
    {
        _countdown -= dt;
        var tick = (int)MathF.Ceiling(_countdown);
        if (tick < _lastTick && tick > 0)
        {
            _lastTick = tick;
            _events.Publish(new CountdownTicked(tick));
        }

        if (_countdown <= 0f)
        {
            _countdown = 0f;
            Phase = RunPhase.Running;
            _events.Publish(new RunStarted());
        }
    }

    private void End(EndCause cause, ChaserKind? catcher)
    {
        Phase = RunPhase.Over;
        Result = new RunResult(
            cause,
            _money,
            _taxesTotal - TaxesLeft,
            _taxesTotal,
            _evidenceTotal - _evidence.Count,
            _evidenceTotal,
            ElapsedSeconds,
            Rules.ParSeconds,
            LivesLeft);
        _events.Publish(new RunEnded(Result, Player.Position, catcher));
    }
}
