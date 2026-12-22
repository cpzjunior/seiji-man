namespace SeijiMan.Core;

/// <summary>
/// Every number that shapes a run. Stages are this record changed with <c>with</c>, and the quick
/// play screen changes it the same way, so a new variant is a new set of values, never a new
/// <c>if</c> in the rules.
/// </summary>
public sealed record RunRules
{
    /// <summary>Standard rules: those of a stage before its own changes.</summary>
    public static RunRules Default { get; } = new();

    /// <summary>Speed of Seiji-Man in pixels per second (a cell is 40 pixels).</summary>
    public float PlayerSpeed { get; init; } = 200f;

    /// <summary>Arrests the player can take: each one costs a habeas corpus, the last one ends the run.</summary>
    public int Lives { get; init; } = 3;

    /// <summary>Clearing the maze within this many seconds earns the "speedy" star.</summary>
    public float ParSeconds { get; init; } = 90f;

    /// <summary>Speed of the chasers compared with Seiji-Man, before each one's own factor.</summary>
    public float ChaserSpeedFactor { get; init; } = 0.88f;

    /// <summary>Chance (0 to 1) that a chaser takes a random corridor at a junction; bigger is easier.</summary>
    public float ChaserMistakeChance { get; init; } = 0.15f;

    /// <summary>Seconds between two chasers leaving the station.</summary>
    public float ReleaseSeconds { get; init; } = 4f;

    /// <summary>Seconds of chase before everybody takes a coffee break.</summary>
    public float ChaseSeconds { get; init; } = 20f;

    /// <summary>Seconds the coffee break lasts: chasers wander instead of chasing.</summary>
    public float CoffeeSeconds { get; init; } = 5f;

    /// <summary>Seconds Parliamentary Immunity lasts.</summary>
    public float ImmunitySeconds { get; init; } = 6f;

    /// <summary>Seconds until a used immunity decree is reissued on the same spot.</summary>
    public float ImmunityReissueSeconds { get; init; } = 25f;

    /// <summary>Seconds a chaser sent away stays behind a desk.</summary>
    public float TransferSeconds { get; init; } = 6f;

    /// <summary>Seconds between two cash bags; 0 turns them off.</summary>
    public float BagIntervalSeconds { get; init; } = 12f;

    /// <summary>Seconds a cash bag stays before it disappears.</summary>
    public float BagLifetimeSeconds { get; init; } = 9f;

    /// <summary>Barriers swap between open and closed every this many seconds.</summary>
    public float BarrierPeriodSeconds { get; init; } = 5f;

    /// <summary>Speed multiplier on a conveyor belt, for everybody.</summary>
    public float BeltSpeedFactor { get; init; } = 1.4f;

    /// <summary>Radius of light around Seiji-Man; 0 means the lights are on.</summary>
    public float VisionRadius { get; init; }

    /// <summary>
    /// How far the flashlights and headlights of the chasers reach; 0 means they carry none. Only
    /// drawn: the chasers know where Seiji-Man is with or without light.
    /// </summary>
    public float FlashlightRange { get; init; }
}
