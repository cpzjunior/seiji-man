using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using SeijiMan.Core;
using SeijiMan.Core.Arena;
using SeijiMan.Core.Chasers;
using Xunit;

namespace SeijiMan.Tests;

public class ChaserTests
{
    /// <summary>A ring of corridors with a long middle row: always two ways to go.</summary>
    private static readonly string[] Ring =
    {
        "#                   .#",
        "# ######## ######### #",
        "#          @         #",
        "# ######## ######### #",
        "#                    #",
    };

    private static ChaserContext Context(StageMap map, Cell player, Direction direction, params Cell[] evidence)
    {
        bool Step(Cell cell, Direction way) => map.AllowsStep(cell, way, StageMap.IsStation(map.TileAt(cell)));
        var fromPlayer = new MazePaths();
        fromPlayer.Explore(player, Step);
        return new ChaserContext(player, direction, evidence, TestMazes.Quiet, Step, fromPlayer, map.TileAt);
    }

    private static Chaser Working(ChaserKind kind, Cell start, ChaserContext context, ChaserState mood = ChaserState.Chasing)
    {
        var chaser = new Chaser(ChaserCatalog.Get(kind), start, 0f);
        chaser.Update(context, new Random(1), mood, TestMazes.Frame);
        return chaser;
    }

    [Fact]
    public void The_investigator_takes_the_shortest_way()
    {
        // Down and along the bottom row: 7 steps. Along the middle row first: 15.
        var context = Context(TestMazes.Of(Ring), new Cell(6, 5), Direction.Right);

        var chaser = Working(ChaserKind.Investigator, new Cell(1, 3), context);

        Assert.Equal(Direction.Down, chaser.Walker.Direction);
    }

    [Fact]
    public void The_prosecutor_aims_ahead_of_seiji_man()
    {
        // Seiji-Man runs left along the top row: right behind him is not where she wants to be.
        var context = Context(TestMazes.Of(Ring), new Cell(9, 1), Direction.Left);

        Assert.Equal(Direction.Right, Working(ChaserKind.Investigator, new Cell(7, 3), Context(TestMazes.Of(Ring), new Cell(10, 1), Direction.Left)).Walker.Direction);
        Assert.Equal(Direction.Left, Working(ChaserKind.Prosecutor, new Cell(5, 3), context).Walker.Direction);
    }

    [Fact]
    public void The_auditor_guards_the_evidence_until_seiji_man_is_close()
    {
        var map = TestMazes.Of(Ring);
        var folder = new Cell(1, 5);

        var far = Working(ChaserKind.Auditor, new Cell(3, 3), Context(map, new Cell(20, 1), Direction.Left, folder));
        var near = Working(ChaserKind.Auditor, new Cell(3, 3), Context(map, new Cell(6, 3), Direction.Left, folder));

        Assert.Equal(Direction.Left, far.Walker.Direction);
        Assert.Equal(Direction.Right, near.Walker.Direction);
    }

    [Fact]
    public void Fleeing_turns_around_and_gets_slower()
    {
        var map = TestMazes.Of(Ring);
        var context = Context(map, new Cell(11, 3), Direction.Left);
        var chaser = Working(ChaserKind.Investigator, new Cell(4, 3), context);
        var speed = chaser.SpeedNow(context.Rules, Tile.Floor);
        Assert.Equal(Direction.Right, chaser.Walker.Direction);

        chaser.SetMood(ChaserState.Fleeing, mayReverse: true);

        Assert.Equal(Direction.Left, chaser.Walker.Direction);
        Assert.True(chaser.SpeedNow(context.Rules, Tile.Floor) < speed);
    }

    [Fact]
    public void The_patrol_car_loses_speed_at_corners()
    {
        var map = TestMazes.Of(Ring);
        var context = Context(map, new Cell(20, 3), Direction.Left);
        var car = Working(ChaserKind.PatrolCar, new Cell(2, 3), context);
        var atStart = car.SpeedNow(context.Rules, Tile.Floor);

        for (var i = 0; i < 70; i++)
        {
            car.Update(context, new Random(1), ChaserState.Chasing, TestMazes.Frame);
        }

        var onStraight = car.SpeedNow(context.Rules, Tile.Floor);
        Assert.True(onStraight > context.Rules.PlayerSpeed, "The car must be faster than Seiji-Man on a straight.");
        Assert.True(atStart < onStraight * 0.6f);
    }

    [Fact]
    public void Chasers_leave_the_station_and_do_not_come_back()
    {
        var map = TestMazes.Of("#@       .#", "# ###-### #", "# #HIH# # #", "#        #");
        var (run, _) = TestMazes.Start(map, TestMazes.Quiet with { Lives = 99 });
        var chaser = Assert.Single(run.Chasers);
        var visited = new List<Tile>();
        for (var i = 0; i < 120; i++)
        {
            run.Update(TestMazes.Frame, new RunCommand(Vector2.Zero));
            visited.Add(map.TileAt(chaser.Walker.Cell));
        }

        var leftAt = visited.FindIndex(tile => tile == Tile.Floor);
        Assert.True(leftAt > 0, "The investigator never left.");
        Assert.DoesNotContain(visited.Skip(leftAt).TakeWhile(_ => run.LivesLeft == 99), StageMap.IsStation);
    }
}
