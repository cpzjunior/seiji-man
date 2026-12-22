using System.Linq;
using System.Numerics;
using SeijiMan.Core;
using SeijiMan.Core.Arena;
using SeijiMan.Core.Chasers;
using SeijiMan.Core.Events;
using Xunit;

namespace SeijiMan.Tests;

public class RunTests
{
    private static readonly Vector2 Right = new(1f, 0f);

    [Fact]
    public void Collecting_every_coin_clears_the_stage()
    {
        var (run, events) = TestMazes.Start(TestMazes.Of("#@...#"), wish: Right);

        TestMazes.Play(run, 2f, Right);

        Assert.Equal(RunPhase.Over, run.Phase);
        Assert.True(run.Result!.Cleared);
        Assert.Equal(3 * Scoring.TaxValue, run.Money);
        Assert.Equal(3, events.OfType<TaxCollected>().Count());
        Assert.Single(events.OfType<RunEnded>());
    }

    [Fact]
    public void Evidence_can_only_be_destroyed_under_immunity()
    {
        var (without, eventsWithout) = TestMazes.Start(TestMazes.Of("#@ d .#"), wish: Right);
        TestMazes.Play(without, 2f, Right);
        var (with, eventsWith) = TestMazes.Start(TestMazes.Of("#@od .#"), wish: Right);
        TestMazes.Play(with, 2f, Right);

        Assert.Single(eventsWithout.OfType<EvidenceTouched>());
        Assert.False(without.Result!.CleanRecordStar);
        Assert.Equal(Scoring.FinePerEvidence, without.Result.Fine);
        Assert.Single(eventsWith.OfType<EvidenceShredded>());
        Assert.True(with.Result!.CleanRecordStar);
        Assert.Equal(0, with.Result.Fine);
    }

    [Fact]
    public void Immunity_runs_out_and_the_decree_is_reissued()
    {
        var rules = TestMazes.Quiet with { ImmunitySeconds = 1f, ImmunityReissueSeconds = 2f };
        var (run, events) = TestMazes.Start(TestMazes.Of("#@o   ##.#"), rules, Right);

        TestMazes.Play(run, 0.5f, Right);
        Assert.True(run.ImmunityLeft > 0f);
        Assert.False(run.Immunities[0].IsReady);

        TestMazes.Play(run, 1f, Right);
        Assert.Equal(0f, run.ImmunityLeft);
        Assert.Single(events.OfType<ImmunityEnded>());

        TestMazes.Play(run, 1.5f, Right);
        Assert.True(run.Immunities[0].IsReady);
    }

    [Fact]
    public void An_arrest_costs_a_life_and_the_coins_stay_collected()
    {
        // A parked car right in the way.
        var map = TestMazes.Of("#@.. C#", "########", "#.#");
        var (run, events) = TestMazes.Start(map, TestMazes.Quiet with { Lives = 2 }, Right);

        for (var i = 0; i < 600 && !events.OfType<PlayerArrested>().Any(); i++)
        {
            run.Update(TestMazes.Frame, new RunCommand(Right));
        }

        Assert.Equal(1, run.LivesLeft);
        Assert.Equal(RunPhase.Arrested, run.Phase);
        var left = run.TaxesLeft;

        while (run.Phase != RunPhase.Running)
        {
            run.Update(TestMazes.Frame, RunCommand.None);
        }

        Assert.Equal(map.PlayerStart, run.Player.Cell);
        Assert.Equal(left, run.TaxesLeft);

        TestMazes.Play(run, 10f, Right);
        Assert.Equal(EndCause.Arrested, run.Result!.Cause);
        Assert.Equal(ChaserKind.PatrolCar, events.OfType<RunEnded>().Single().Catcher);
    }

    [Fact]
    public void Under_immunity_people_are_transferred_but_a_car_is_not()
    {
        var rules = TestMazes.Quiet with { ImmunitySeconds = 8f, ReleaseSeconds = 0f };
        var map = TestMazes.Of("#@o     C#", "########-#", "#.######I#");
        var (run, events) = TestMazes.Start(map, rules, Right);

        TestMazes.Play(run, 6f, Right);

        Assert.Empty(events.OfType<PlayerArrested>());
        var transfer = Assert.Single(events.OfType<ChaserTransferred>().Take(1));
        Assert.Equal(ChaserKind.Investigator, transfer.Kind);
        Assert.Equal(Scoring.TransferValue, transfer.Money);
        Assert.DoesNotContain(events.OfType<ChaserTransferred>(), e => e.Kind == ChaserKind.PatrolCar);
    }

    [Fact]
    public void Transfers_in_a_row_double_their_value()
    {
        Assert.Equal(new[] { 200, 400, 800, 1600 }, Enumerable.Range(1, 4).Select(Scoring.TransferMoney));
    }

    [Fact]
    public void Barriers_take_turns()
    {
        var rules = TestMazes.Quiet with { BarrierPeriodSeconds = 1f };
        var (run, events) = TestMazes.Start(TestMazes.Of("#@ B b .#"), rules);
        var first = new Cell(3, 1);
        var second = new Cell(5, 1);

        Assert.True(run.IsBarrierClosed(first));
        Assert.False(run.IsBarrierClosed(second));
        TestMazes.Play(run, 1.1f);

        Assert.False(run.IsBarrierClosed(first));
        Assert.True(run.IsBarrierClosed(second));
        Assert.Single(events.OfType<BarriersMoved>());
    }

    [Fact]
    public void A_closed_barrier_stops_seiji_man()
    {
        var (run, _) = TestMazes.Start(TestMazes.Of("#@ B  .#"), wish: Right);

        TestMazes.Play(run, 1f, Right);

        Assert.Equal(new Cell(2, 1), run.Player.Cell);
    }

    [Fact]
    public void The_cash_bag_pays_and_disappears()
    {
        var (run, events) = TestMazes.Start(TestMazes.Of("#@   ##.#"), wish: Right);
        run.AddBag(new Cell(3, 1));

        TestMazes.Play(run, 1f, Right);

        Assert.Null(run.Bag);
        Assert.Equal(Scoring.BagValue, run.Money);
        Assert.Single(events.OfType<BagCollected>());
    }

    [Fact]
    public void Chasers_take_coffee_breaks()
    {
        var rules = TestMazes.Quiet with { ChaseSeconds = 1f, CoffeeSeconds = 1f };
        var (run, events) = TestMazes.Start(TestMazes.Of("#@ #.#"), rules);

        TestMazes.Play(run, 1.1f);
        Assert.True(run.IsCoffeeBreak);
        TestMazes.Play(run, 1f);

        Assert.False(run.IsCoffeeBreak);
        Assert.Equal(new[] { true, false }, events.OfType<CoffeeBreak>().Select(e => e.Started));
    }

    [Fact]
    public void Score_adds_time_and_lives_and_subtracts_the_fine()
    {
        var result = new RunResult(EndCause.Cleared, 3000, 180, 180, 1, 2, 60f, 75f, 2);

        Assert.Equal(3000 - 250 + 1000 + 15 * 20 + 2 * 300, result.Score);
        Assert.Equal(2, result.Stars);
        Assert.Equal(0, (result with { Cause = EndCause.Arrested, Money = 100 }).Score);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Debug_keys_end_the_run_through_the_normal_event(bool cleared)
    {
        var (run, events) = TestMazes.Start(TestMazes.Of("#@ ...#"));

        run.ForceEnd(cleared);

        Assert.Equal(cleared, run.Result!.Cleared);
        Assert.Single(events.OfType<RunEnded>());
    }
}
