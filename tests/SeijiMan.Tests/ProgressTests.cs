using System.Linq;
using SeijiMan.Core;
using SeijiMan.Core.Events;
using SeijiMan.Core.Stages;
using SeijiMan.Settings;
using Xunit;

namespace SeijiMan.Tests;

public class CareerProgressTests
{
    private static RunResult Run(int stars) => stars switch
    {
        0 => new RunResult(EndCause.Arrested, 900, 90, 170, 0, 2, 40f, 75f, 0),
        1 => new RunResult(EndCause.Cleared, 1700, 170, 170, 0, 2, 90f, 75f, 1),
        2 => new RunResult(EndCause.Cleared, 1700, 170, 170, 0, 2, 60f, 75f, 1),
        _ => new RunResult(EndCause.Cleared, 2500, 170, 170, 2, 2, 60f, 75f, 3),
    };

    [Fact]
    public void Only_the_first_stage_is_open_at_the_start()
    {
        var career = new CareerProgress();

        Assert.True(career.IsUnlocked(StageId.CityHall));
        Assert.All(StageCatalog.All.Skip(1), stage => Assert.False(career.IsUnlocked(stage.Id)));
    }

    [Fact]
    public void Stars_count_only_once_per_stage_and_open_new_stages()
    {
        var career = new CareerProgress();

        var first = career.Record(StageId.CityHall, Run(1));
        var again = career.Record(StageId.CityHall, Run(1));
        var better = career.Record(StageId.CityHall, Run(3));

        Assert.Equal(1, first.NewStars);
        Assert.Equal(new[] { StageId.Council }, first.Unlocked);
        Assert.Equal(0, again.NewStars);
        Assert.Empty(again.Unlocked);
        Assert.Equal(2, better.NewStars);
        Assert.Equal(new[] { StageId.PublicWorks }, better.Unlocked);
        Assert.Equal(3, career.TotalStars);
    }

    [Fact]
    public void A_failed_run_counts_as_an_attempt_but_not_as_a_best_time()
    {
        var career = new CareerProgress();

        career.Record(StageId.CityHall, Run(0));
        career.Record(StageId.CityHall, Run(2));
        career.Record(StageId.CityHall, Run(1));

        var record = career.RecordOf(StageId.CityHall);
        Assert.Equal(3, record.Attempts);
        Assert.Equal(2, record.Clears);
        Assert.Equal(60f, record.BestSeconds);
        Assert.Equal(2, record.Stars);
    }

    [Fact]
    public void Sanitize_repairs_hand_edited_values()
    {
        var career = new CareerProgress();
        career.Records[StageId.Council] = new StageRecord { Stars = 9, BestScore = -5, BestSeconds = float.NaN, Clears = 3, Attempts = 1 };
        career.Records[(StageId)99] = new StageRecord { Stars = 3 };
        career.SeenIntros.AddRange(new[] { StageId.Council, StageId.Council, (StageId)42 });

        career.Sanitize();

        var record = career.RecordOf(StageId.Council);
        Assert.Equal(StageCatalog.StarsPerStage, record.Stars);
        Assert.Equal(0, record.BestScore);
        Assert.Equal(0f, record.BestSeconds);
        Assert.Equal(3, record.Attempts);
        Assert.False(career.Records.ContainsKey((StageId)99));
        Assert.Equal(new[] { StageId.Council }, career.SeenIntros);
    }
}

public class QuickPlayTests
{
    [Fact]
    public void Normal_choices_keep_the_stage_rules()
    {
        var stage = StageCatalog.Get(StageId.Customs);

        Assert.Equal(stage.Rules, new QuickPlaySettings { Stage = StageId.Customs }.ToRules(stage));
    }

    [Fact]
    public void Every_choice_changes_its_rule()
    {
        var stage = StageCatalog.Get(StageId.Customs);
        var quick = new QuickPlaySettings
        {
            Speed = GameSpeed.Fast,
            Chasers = ChaserLevel.Relentless,
            Immunity = ImmunityLevel.Short,
            Lives = 1,
            Bags = false,
        };

        var rules = quick.ToRules(stage);

        Assert.True(rules.PlayerSpeed > stage.Rules.PlayerSpeed);
        Assert.True(rules.ChaserSpeedFactor > stage.Rules.ChaserSpeedFactor);
        Assert.True(rules.ChaserMistakeChance < stage.Rules.ChaserMistakeChance);
        Assert.True(rules.ImmunitySeconds < stage.Rules.ImmunitySeconds);
        Assert.Equal(1, rules.Lives);
        Assert.Equal(0f, rules.BagIntervalSeconds);
    }

    [Fact]
    public void Sanitize_clamps_the_lives_and_unknown_values()
    {
        var quick = new QuickPlaySettings { Lives = 99, Speed = (GameSpeed)7, Stage = (StageId)12 };

        quick.Sanitize();

        Assert.Equal(QuickPlaySettings.MaxLives, quick.Lives);
        Assert.Equal(GameSpeed.Normal, quick.Speed);
        Assert.Equal(StageId.CityHall, quick.Stage);
    }
}
