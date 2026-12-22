using System.Numerics;
using SeijiMan.Core.Chasers;

namespace SeijiMan.Core.Events;

/// <summary>Why a run ended.</summary>
public enum EndCause
{
    /// <summary>Every tax coin was collected.</summary>
    Cleared,

    /// <summary>Arrested with no habeas corpus left.</summary>
    Arrested,
}

/// <summary>A second of the countdown before the run starts (3, 2, 1).</summary>
/// <param name="SecondsLeft">Number shown.</param>
public readonly record struct CountdownTicked(int SecondsLeft);

/// <summary>"GO": Seiji-Man may move.</summary>
public readonly record struct RunStarted;

/// <summary>A tax coin was collected.</summary>
/// <param name="Position">Where.</param>
/// <param name="Collected">Coins collected so far.</param>
/// <param name="Total">Coins of the stage.</param>
public readonly record struct TaxCollected(Vector2 Position, int Collected, int Total);

/// <summary>A cash bag appeared somewhere.</summary>
/// <param name="Position">Where.</param>
public readonly record struct BagAppeared(Vector2 Position);

/// <summary>A cash bag was collected.</summary>
/// <param name="Position">Where.</param>
/// <param name="Money">Its value.</param>
public readonly record struct BagCollected(Vector2 Position, int Money);

/// <summary>Parliamentary Immunity starts (or starts again).</summary>
/// <param name="Position">Where the decree was.</param>
/// <param name="Seconds">How long it lasts.</param>
public readonly record struct ImmunityStarted(Vector2 Position, float Seconds);

/// <summary>Parliamentary Immunity ran out.</summary>
public readonly record struct ImmunityEnded;

/// <summary>An evidence folder was destroyed.</summary>
/// <param name="Position">Where.</param>
/// <param name="Money">Its value.</param>
/// <param name="Left">Folders still in the maze.</param>
public readonly record struct EvidenceShredded(Vector2 Position, int Money, int Left);

/// <summary>Seiji-Man reached evidence without immunity: nothing happens, but the player deserves to know why.</summary>
/// <param name="Position">Where.</param>
public readonly record struct EvidenceTouched(Vector2 Position);

/// <summary>A chaser was sent to a desk job.</summary>
/// <param name="Kind">Who.</param>
/// <param name="Position">Where.</param>
/// <param name="Money">What it was worth.</param>
public readonly record struct ChaserTransferred(ChaserKind Kind, Vector2 Position, int Money);

/// <summary>The chasers start a coffee break or go back to work.</summary>
/// <param name="Started">True when the break starts.</param>
public readonly record struct CoffeeBreak(bool Started);

/// <summary>The barriers swapped between open and closed.</summary>
public readonly record struct BarriersMoved;

/// <summary>Seiji-Man was arrested.</summary>
/// <param name="Kind">Who did it.</param>
/// <param name="Position">Where.</param>
/// <param name="LivesLeft">Habeas corpus left.</param>
public readonly record struct PlayerArrested(ChaserKind Kind, Vector2 Position, int LivesLeft);

/// <summary>The run is over.</summary>
/// <param name="Result">Final numbers.</param>
/// <param name="Position">Where it happened.</param>
/// <param name="Catcher">Who made the arrest, when <see cref="RunResult.Cause"/> is <see cref="EndCause.Arrested"/>.</param>
public readonly record struct RunEnded(RunResult Result, Vector2 Position, ChaserKind? Catcher);
