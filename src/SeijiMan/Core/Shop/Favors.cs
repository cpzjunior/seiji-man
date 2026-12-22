namespace SeijiMan.Core.Shop;

/// <summary>
/// How runs turn into favors, the currency of the shop. Every run pays something, even a failed
/// one, so a player who is stuck still moves toward the next cosmetic; clearing a stage and
/// earning stars pay the most.
/// </summary>
public static class Favors
{
    /// <summary>Tax coins that make one favor.</summary>
    public const int TaxesPerFavor = 10;

    /// <summary>Favors for clearing the maze.</summary>
    public const int ClearBonus = 25;

    /// <summary>Favors per star earned in this run (not only new stars).</summary>
    public const int PerStar = 10;

    /// <summary>Favors earned by a run.</summary>
    /// <param name="result">How it went.</param>
    public static int ForRun(RunResult result) =>
        result.TaxesCollected / TaxesPerFavor + (result.Cleared ? ClearBonus : 0) + result.Stars * PerStar;
}
