using System;
using SeijiMan.Core.Arena;

namespace SeijiMan.Core.Chasers;

/// <summary>Who is after Seiji-Man.</summary>
public enum ChaserKind
{
    /// <summary>Trench coat and magnifying glass: follows the trail directly.</summary>
    Investigator,

    /// <summary>Black robe: cuts Seiji-Man off ahead.</summary>
    Prosecutor,

    /// <summary>Green visor and calculator: watches the evidence.</summary>
    Auditor,

    /// <summary>Fast on straights, slow after corners, and nobody can transfer a car.</summary>
    PatrolCar,
}

/// <summary>
/// The personality of a chaser as data. A new personality is a new line in
/// <see cref="ChaserCatalog"/>, not a new <c>if</c> in the movement code.
/// </summary>
/// <param name="Kind">Who.</param>
/// <param name="SpeedFactor">Speed compared with the other chasers.</param>
/// <param name="LookaheadCells">Aims this many cells ahead of Seiji-Man; 0 goes straight for him.</param>
/// <param name="GuardRadiusCells">
/// Guards the evidence closest to Seiji-Man while he is farther than this many steps; 0 never guards.
/// </param>
/// <param name="CornerSpeedFactor">Speed right after a turn, compared with full speed.</param>
/// <param name="AccelerationSeconds">Seconds to get back to full speed after a turn.</param>
/// <param name="CanBeTransferred">True if an immune Seiji-Man can send it away by touching it.</param>
/// <param name="CatchDistance">Center distance at which it makes the arrest.</param>
public sealed record ChaserProfile(
    ChaserKind Kind,
    float SpeedFactor,
    int LookaheadCells,
    int GuardRadiusCells,
    float CornerSpeedFactor,
    float AccelerationSeconds,
    bool CanBeTransferred,
    float CatchDistance);

/// <summary>Every chaser of the game.</summary>
public static class ChaserCatalog
{
    private static readonly ChaserProfile[] Profiles =
    {
        new(ChaserKind.Investigator, 1f, 0, 0, 1f, 0f, true, 24f),
        new(ChaserKind.Prosecutor, 0.97f, 4, 0, 1f, 0f, true, 24f),
        new(ChaserKind.Auditor, 0.94f, 0, 7, 1f, 0f, true, 24f),
        new(ChaserKind.PatrolCar, 1.28f, 0, 0, 0.5f, 1.1f, false, 26f),
    };

    /// <summary>Profile of a chaser.</summary>
    /// <param name="kind">Who.</param>
    public static ChaserProfile Get(ChaserKind kind) => Profiles[(int)kind];

    /// <summary>The chaser that starts on a spawn, or null for spawns that are not chasers.</summary>
    /// <param name="spawn">What the map says.</param>
    public static ChaserKind? FromSpawn(Spawn spawn) => spawn switch
    {
        Spawn.Investigator => ChaserKind.Investigator,
        Spawn.Prosecutor => ChaserKind.Prosecutor,
        Spawn.Auditor => ChaserKind.Auditor,
        Spawn.PatrolCar => ChaserKind.PatrolCar,
        _ => null,
    };
}
