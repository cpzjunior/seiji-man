using System;
using System.Collections.Generic;
using System.Linq;

namespace SeijiMan.Core.Stages;

/// <summary>The best a player has done on one stage.</summary>
public sealed class StageRecord
{
    /// <summary>Most stars earned in a single run (0 to 3).</summary>
    public int Stars { get; set; }

    /// <summary>Best score.</summary>
    public int BestScore { get; set; }

    /// <summary>Fastest clear in seconds; 0 if never cleared.</summary>
    public float BestSeconds { get; set; }

    /// <summary>How many times the player cleared it.</summary>
    public int Clears { get; set; }

    /// <summary>How many times the player tried.</summary>
    public int Attempts { get; set; }
}

/// <summary>What a finished run changed in the career.</summary>
/// <param name="NewStars">Stars added to the total (only stars better than the previous best count).</param>
/// <param name="NewBestScore">True if the score beat the stage record.</param>
/// <param name="Unlocked">Stages opened by the new stars.</param>
public sealed record CareerUpdate(int NewStars, bool NewBestScore, IReadOnlyList<StageId> Unlocked);

/// <summary>
/// The career progress, saved as JSON: best stars, scores and times per stage. Stars are the
/// currency of progression: stages open when the total reaches their requirement, so a
/// player stuck on one stage can go back and polish an earlier one instead.
/// </summary>
public sealed class CareerProgress
{
    /// <summary>Records per stage; a missing entry means never played.</summary>
    public Dictionary<StageId, StageRecord> Records { get; set; } = new();

    /// <summary>Stages whose intro was already shown.</summary>
    public List<StageId> SeenIntros { get; set; } = new();

    /// <summary>Sum of the best stars of every stage.</summary>
    public int TotalStars => Records.Values.Sum(record => record.Stars);

    /// <summary>Record of a stage (an empty one if never played).</summary>
    /// <param name="stage">Which stage.</param>
    public StageRecord RecordOf(StageId stage) => Records.TryGetValue(stage, out var record) ? record : new StageRecord();

    /// <summary>True if the stage can be played.</summary>
    /// <param name="stage">Which stage.</param>
    public bool IsUnlocked(StageId stage) => TotalStars >= StageCatalog.Get(stage).StarsToUnlock;

    /// <summary>Stores the result of a run and reports what changed.</summary>
    /// <param name="stage">Stage played.</param>
    /// <param name="result">How it went.</param>
    public CareerUpdate Record(StageId stage, RunResult result)
    {
        var lockedBefore = StageCatalog.All.Where(definition => !IsUnlocked(definition.Id)).Select(definition => definition.Id).ToList();
        if (!Records.TryGetValue(stage, out var record))
        {
            record = new StageRecord();
            Records[stage] = record;
        }

        record.Attempts++;
        var newStars = Math.Max(0, result.Stars - record.Stars);
        record.Stars = Math.Max(record.Stars, result.Stars);
        var newBest = result.Score > record.BestScore;
        record.BestScore = Math.Max(record.BestScore, result.Score);
        if (result.Cleared)
        {
            record.Clears++;
            record.BestSeconds = record.BestSeconds <= 0f ? result.Seconds : MathF.Min(record.BestSeconds, result.Seconds);
        }

        var unlocked = lockedBefore.Where(IsUnlocked).ToList();
        return new CareerUpdate(newStars, newBest, unlocked);
    }

    /// <summary>Fixes values that may have been hand-edited or saved by an older version.</summary>
    public void Sanitize()
    {
        Records = (Records ?? new Dictionary<StageId, StageRecord>())
            .Where(pair => Enum.IsDefined(pair.Key) && pair.Value is not null)
            .ToDictionary(pair => pair.Key, pair => pair.Value);

        foreach (var record in Records.Values)
        {
            record.Stars = Math.Clamp(record.Stars, 0, StageCatalog.StarsPerStage);
            record.BestScore = Math.Max(0, record.BestScore);
            record.BestSeconds = float.IsFinite(record.BestSeconds) ? MathF.Max(0f, record.BestSeconds) : 0f;
            record.Clears = Math.Max(0, record.Clears);
            record.Attempts = Math.Max(record.Clears, record.Attempts);
        }

        SeenIntros = (SeenIntros ?? new List<StageId>()).Where(stage => Enum.IsDefined(stage)).Distinct().ToList();
    }
}
