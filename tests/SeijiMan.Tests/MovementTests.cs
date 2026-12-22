using System.Numerics;
using SeijiMan.Core;
using SeijiMan.Core.Arena;
using Xunit;

namespace SeijiMan.Tests;

public class DirectionsTests
{
    [Fact]
    public void With_two_keys_held_the_one_that_turns_comes_first()
    {
        Assert.Equal((Direction.Up, Direction.Right), Directions.Split(new Vector2(1f, -1f), Direction.Right));
        Assert.Equal((Direction.Right, Direction.Up), Directions.Split(new Vector2(1f, -1f), Direction.Up));
    }

    [Fact]
    public void An_almost_straight_stick_does_not_ask_for_a_turn()
    {
        Assert.Equal((Direction.Right, null), Directions.Split(new Vector2(1f, -0.2f), Direction.Right));
    }

    [Fact]
    public void Nothing_held_means_no_direction()
    {
        Assert.Equal((null, null), Directions.Split(Vector2.Zero, Direction.Up));
    }
}

public class PlayerMovementTests
{
    private static readonly Vector2 Left = new(-1f, 0f);
    private static readonly Vector2 Right = new(1f, 0f);
    private static readonly Vector2 Down = new(0f, 1f);

    [Fact]
    public void Runs_at_the_speed_of_the_rules()
    {
        var (run, _) = TestMazes.Start(TestMazes.Of("#@                .#"), wish: Right);
        var before = run.Player.Position.X;

        TestMazes.Play(run, 1f, Right);

        Assert.Equal(run.Rules.PlayerSpeed, run.Player.Position.X - before, 4f);
    }

    [Fact]
    public void Stops_at_a_wall()
    {
        var (run, _) = TestMazes.Start(TestMazes.Of("#.   @#"));

        TestMazes.Play(run, 1f, Right);

        Assert.Equal(new Cell(5, 1), run.Player.Cell);
        Assert.False(run.Player.IsMoving);
    }

    [Fact]
    public void A_key_tapped_early_turns_at_the_next_opening()
    {
        var map = TestMazes.Of("#@          .#", "##### ########", "##### ########", "#####  #######");
        var (run, _) = TestMazes.Start(map, wish: Right);
        TestMazes.Play(run, 0.1f, Right);

        TestMazes.Play(run, 0.02f, Down);
        TestMazes.Play(run, 1.3f);

        Assert.Equal(5, run.Player.Cell.Column);
        Assert.True(run.Player.Cell.Row > 1);
    }

    [Fact]
    public void Turning_around_does_not_wait_for_a_corner()
    {
        var (run, _) = TestMazes.Start(TestMazes.Of("#@        .#"), wish: Right);
        TestMazes.Play(run, 0.5f, Right);
        var turnedAt = run.Player.Position.X;

        TestMazes.Play(run, TestMazes.Frame * 2f, Left);

        Assert.True(run.Player.Position.X < turnedAt);
    }

    [Fact]
    public void The_tunnel_joins_both_sides_of_the_screen()
    {
        var map = TestMazes.Of(" @  ########################   .");
        var (run, _) = TestMazes.Start(map, wish: Left);

        TestMazes.Play(run, 0.5f, Left);

        Assert.True(run.Player.Cell.Column > 28, $"Still at column {run.Player.Cell.Column}.");
    }

    [Fact]
    public void Nobody_walks_against_a_belt()
    {
        var map = TestMazes.Of("#.@>>>  #");

        Assert.True(map.AllowsStep(new Cell(2, 1), Direction.Right, false));
        Assert.True(map.AllowsStep(new Cell(5, 1), Direction.Right, false));
        Assert.False(map.AllowsStep(new Cell(6, 1), Direction.Left, false));
        Assert.False(map.AllowsStep(new Cell(4, 1), Direction.Left, false));
    }

    [Fact]
    public void The_belt_cannot_be_escaped_by_turning_around()
    {
        var (run, _) = TestMazes.Start(TestMazes.Of("#.@>>>>>>    #"), wish: Right);
        TestMazes.Play(run, 0.4f, Right);
        var before = run.Player.Position.X;

        TestMazes.Play(run, 0.1f, Left);

        Assert.True(run.Player.Position.X > before);
    }

    [Fact]
    public void Seiji_man_cannot_enter_the_station()
    {
        var map = TestMazes.Of("#.@ #", "###-#", "###I#");

        Assert.False(map.AllowsStep(new Cell(3, 1), Direction.Down, mayEnterStation: false));
        Assert.True(map.AllowsStep(new Cell(3, 1), Direction.Down, mayEnterStation: true));
    }
}

public class MazePathsTests
{
    private static bool Step(StageMap map, Cell from, Direction direction) => map.AllowsStep(from, direction, false);

    [Fact]
    public void Finds_the_shortest_way_around_a_wall()
    {
        var map = TestMazes.Of("#@    #", "# ### #", "#     #");
        var paths = new MazePaths();

        paths.Explore(new Cell(1, 1), (cell, direction) => Step(map, cell, direction));

        Assert.Equal(6, paths.DistanceTo(new Cell(5, 3)));
        Assert.Equal(Direction.Right, paths.FirstStepTo(new Cell(4, 1)));
        Assert.Equal(Direction.Down, paths.FirstStepTo(new Cell(2, 3)));
    }

    [Fact]
    public void A_forbidden_first_step_takes_the_long_way()
    {
        var map = TestMazes.Of("#@    #", "# ### #", "#     #");
        var paths = new MazePaths();

        paths.Explore(new Cell(1, 1), (cell, direction) => Step(map, cell, direction), Direction.Right);

        Assert.Equal(Direction.Down, paths.FirstStepTo(new Cell(2, 1)));
    }

    [Fact]
    public void An_isolated_cell_is_unreachable()
    {
        var map = TestMazes.Of("#@ # #");
        var paths = new MazePaths();

        paths.Explore(new Cell(1, 1), (cell, direction) => Step(map, cell, direction));

        Assert.Equal(MazePaths.Unreachable, paths.DistanceTo(new Cell(4, 1)));
        Assert.Null(paths.FirstStepTo(new Cell(4, 1)));
    }
}
