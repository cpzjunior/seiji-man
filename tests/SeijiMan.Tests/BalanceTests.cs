using SeijiMan.Core.Controllers;
using SeijiMan.Core.Simulation;
using SeijiMan.Core.Stages;
using Xunit;

namespace SeijiMan.Tests;

/// <summary>
/// Quick versions of the balance simulation (the full one, with hundreds of runs per stage, is
/// described in the stages chapter). They guard the difficulty curve against accidental
/// changes: a "harmless" tweak that makes the first stage hard fails here.
/// </summary>
public class BalanceTests
{
    private const int Runs = 30;

    [Fact]
    public void The_first_stage_is_easy_even_for_the_weak_bot()
    {
        var report = BalanceSimulator.Measure(StageCatalog.Get(StageId.CityHall), BotProfile.Weak, Runs);

        Assert.True(report.ClearRate >= 0.75, $"The weak bot cleared only {report.ClearRate:P0}.");
    }

    [Fact]
    public void Skill_matters_in_the_middle_of_the_career()
    {
        var stage = StageCatalog.Get(StageId.Customs);
        var weak = BalanceSimulator.Measure(stage, BotProfile.Weak, Runs);
        var strong = BalanceSimulator.Measure(stage, BotProfile.Strong, Runs);

        Assert.True(strong.ClearRate > weak.ClearRate + 0.2, $"Strong {strong.ClearRate:P0}, weak {weak.ClearRate:P0}.");
    }

    [Fact]
    public void The_palace_is_hard_but_possible()
    {
        var stage = StageCatalog.Get(StageId.Palace);
        var medium = BalanceSimulator.Measure(stage, BotProfile.Medium, Runs);
        var strong = BalanceSimulator.Measure(stage, BotProfile.Strong, Runs);

        Assert.InRange(medium.ClearRate, 0.15, 0.8);
        Assert.InRange(strong.ClearRate, 0.45, 0.98);
    }

    [Fact]
    public void A_simulated_run_is_repeatable()
    {
        var stage = StageCatalog.Get(StageId.PublicWorks);

        Assert.Equal(BalanceSimulator.PlayOnce(stage, BotProfile.Medium, 7), BalanceSimulator.PlayOnce(stage, BotProfile.Medium, 7));
    }
}
