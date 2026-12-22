using System;
using SeijiMan.Core.Events;

namespace SeijiMan.Core;

/// <summary>Final numbers of a run.</summary>
/// <param name="Cause">How it ended.</param>
/// <param name="Money">Money in the briefcase at the end, fines not included.</param>
/// <param name="TaxesCollected">Tax coins collected.</param>
/// <param name="TaxesTotal">Tax coins the stage had.</param>
/// <param name="EvidenceShredded">Evidence folders destroyed.</param>
/// <param name="EvidenceTotal">Evidence folders the stage had.</param>
/// <param name="Seconds">Seconds of play; countdowns and arrests do not count.</param>
/// <param name="ParSeconds">Time the speedy star asked for.</param>
/// <param name="LivesLeft">Habeas corpus left.</param>
public sealed record RunResult(
    EndCause Cause,
    int Money,
    int TaxesCollected,
    int TaxesTotal,
    int EvidenceShredded,
    int EvidenceTotal,
    float Seconds,
    float ParSeconds,
    int LivesLeft)
{
    /// <summary>True if every tax coin was collected.</summary>
    public bool Cleared => Cause == EndCause.Cleared;

    /// <summary>Star for clearing the maze at all.</summary>
    public bool ClearStar => Cleared;

    /// <summary>Star for clearing it within the par time.</summary>
    public bool SpeedyStar => Cleared && Seconds <= ParSeconds;

    /// <summary>Star for a clean record: no evidence left behind.</summary>
    public bool CleanRecordStar => Cleared && EvidenceShredded >= EvidenceTotal;

    /// <summary>Stars earned, 0 to 3.</summary>
    public int Stars => (ClearStar ? 1 : 0) + (SpeedyStar ? 1 : 0) + (CleanRecordStar ? 1 : 0);

    /// <summary>Fine for the evidence left behind.</summary>
    public int Fine => (EvidenceTotal - EvidenceShredded) * Scoring.FinePerEvidence;

    /// <summary>Points, see <see cref="Scoring"/>.</summary>
    public int Score => Scoring.ScoreOf(this);
}

/// <summary>
/// What everything is worth. Taxes are the steady income; bags, transfers and evidence pay for
/// taking a risk; evidence left behind costs money at the end.
/// </summary>
public static class Scoring
{
    /// <summary>Money per tax coin.</summary>
    public const int TaxValue = 10;

    /// <summary>Money per cash bag.</summary>
    public const int BagValue = 300;

    /// <summary>Money for the first chaser sent away under one immunity; it doubles for each next one.</summary>
    public const int TransferValue = 200;

    /// <summary>Money per evidence folder destroyed.</summary>
    public const int EvidenceValue = 400;

    /// <summary>Fine per evidence folder left behind.</summary>
    public const int FinePerEvidence = 250;

    /// <summary>Points for clearing the maze.</summary>
    public const int ClearPoints = 1000;

    /// <summary>Points per second left under the par time.</summary>
    public const int PointsPerSecondUnderPar = 20;

    /// <summary>Points per habeas corpus left (only when clearing).</summary>
    public const int PointsPerLife = 300;

    /// <summary>Money for sending a chaser away.</summary>
    /// <param name="chain">1 for the first one under the same immunity, 2 for the second...</param>
    public static int TransferMoney(int chain) => TransferValue << Math.Clamp(chain - 1, 0, 4);

    /// <summary>Points of a result.</summary>
    /// <param name="result">The result.</param>
    public static int ScoreOf(RunResult result)
    {
        var points = result.Money - result.Fine;
        if (result.Cleared)
        {
            points += ClearPoints
                + (int)MathF.Max(0f, result.ParSeconds - result.Seconds) * PointsPerSecondUnderPar
                + result.LivesLeft * PointsPerLife;
        }

        return Math.Max(0, points);
    }
}
