using System;
using System.Linq;
using System.Threading.Tasks;
using SeijiMan.Core.Controllers;
using SeijiMan.Core.Events;
using SeijiMan.Core.Shop;
using SeijiMan.Core.Stages;

namespace SeijiMan.Core.Simulation;

/// <summary>Summary of many simulated runs of one bot on one stage.</summary>
/// <param name="Stage">Stage played.</param>
/// <param name="Bot">Bot profile name.</param>
/// <param name="Runs">Runs simulated.</param>
/// <param name="ClearRate">Fraction that cleared the maze (0 to 1).</param>
/// <param name="AverageStars">Average stars per run.</param>
/// <param name="AverageSeconds">Average length of the successful runs.</param>
/// <param name="CleanRate">Fraction that left no evidence behind.</param>
/// <param name="AverageScore">Average score per run.</param>
/// <param name="AverageFavors">Average favors (shop money) earned per run.</param>
/// <param name="TimedOut">Runs stopped at the time limit.</param>
public sealed record BalanceReport(
    StageId Stage,
    string Bot,
    int Runs,
    double ClearRate,
    double AverageStars,
    double AverageSeconds,
    double CleanRate,
    double AverageScore,
    double AverageFavors,
    int TimedOut);

/// <summary>
/// Plays stages with bots, without graphics, as fast as the CPU allows. Used to tune the stage
/// numbers: the first stage must be easy even for the weak bot, and the last one still hard for
/// the strong bot.
/// </summary>
public static class BalanceSimulator
{
    /// <summary>Simulated runs stop after this many seconds of play (counted as failures).</summary>
    public const float TimeLimitSeconds = 300f;

    private const float StepSeconds = 1f / 60f;

    /// <summary>Plays one run to the end.</summary>
    /// <param name="stage">Stage to play.</param>
    /// <param name="bot">Bot profile.</param>
    /// <param name="seed">Seed of the run and of the bot.</param>
    /// <param name="rules">Rules to use instead of the stage rules, if any.</param>
    /// <returns>The result, or null if the time limit was reached.</returns>
    public static RunResult? PlayOnce(StageDefinition stage, BotProfile bot, int seed, RunRules? rules = null)
    {
        var run = new StageRun(stage.CreateMap(), rules ?? stage.Rules, new EventBus(), seed);
        var controller = new PlayerBot(bot, new Random(seed ^ 0x2F6B));
        while (run.Phase != RunPhase.Over && run.ElapsedSeconds < TimeLimitSeconds)
        {
            run.Update(StepSeconds, controller.GetCommand(run, StepSeconds));
        }

        return run.Result;
    }

    /// <summary>Plays many runs with consecutive seeds and summarizes them.</summary>
    /// <param name="stage">Stage to play.</param>
    /// <param name="bot">Bot profile.</param>
    /// <param name="runs">How many runs.</param>
    /// <param name="rules">Rules to use instead of the stage rules, if any.</param>
    public static BalanceReport Measure(StageDefinition stage, BotProfile bot, int runs, RunRules? rules = null)
    {
        // Each run has its own seed and shares nothing, so the order they finish in is irrelevant.
        var results = new RunResult?[runs];
        Parallel.For(0, runs, i => results[i] = PlayOnce(stage, bot, i + 1, rules));

        var finished = results.OfType<RunResult>().ToList();
        var cleared = finished.Where(result => result.Cleared).ToList();
        return new BalanceReport(
            stage.Id,
            bot.Name,
            runs,
            cleared.Count / (double)runs,
            finished.Sum(result => result.Stars) / (double)runs,
            cleared.Count == 0 ? 0 : cleared.Average(result => result.Seconds),
            finished.Count(result => result.CleanRecordStar) / (double)runs,
            finished.Sum(result => result.Score) / (double)runs,
            finished.Sum(result => Favors.ForRun(result)) / (double)runs,
            runs - finished.Count);
    }
}
