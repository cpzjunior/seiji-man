using System;
using System.Collections.Generic;
using System.Linq;
using SeijiMan.Core;
using SeijiMan.Core.Arena;
using SeijiMan.Core.Chasers;
using SeijiMan.Core.Events;
using SeijiMan.Core.Stages;
using Xunit;

namespace SeijiMan.Tests;

public class StageTests
{
    public static IEnumerable<object[]> EveryStage => Enum.GetValues<StageId>().Select(id => new object[] { id });

    private static IEnumerable<Cell> Corridors(StageMap map) =>
        from row in Enumerable.Range(0, StageMap.Rows)
        from column in Enumerable.Range(0, StageMap.Columns)
        let cell = new Cell(column, row)
        where map.TileAt(cell) != Tile.Wall && !StageMap.IsStation(map.TileAt(cell))
        select cell;

    [Theory]
    [MemberData(nameof(EveryStage))]
    public void Every_corridor_can_be_reached_and_left(StageId id)
    {
        // Belts are one-way, so reaching a corridor does not guarantee a way back.
        var map = StageCatalog.Get(id).CreateMap();
        var paths = new MazePaths();
        foreach (var from in Corridors(map))
        {
            paths.Explore(from, (cell, direction) => map.AllowsStep(cell, direction, false));
            var lost = Corridors(map).Where(cell => paths.DistanceTo(cell) == MazePaths.Unreachable).ToArray();
            Assert.True(lost.Length == 0, $"From {from}: {string.Join(", ", lost)}.");
        }
    }

    [Theory]
    [MemberData(nameof(EveryStage))]
    public void Either_group_of_barriers_may_close_without_cutting_the_maze(StageId id)
    {
        var map = StageCatalog.Get(id).CreateMap();
        foreach (var closed in new[] { Tile.BarrierA, Tile.BarrierB })
        {
            var paths = new MazePaths();
            paths.Explore(map.PlayerStart, (cell, direction) =>
                map.AllowsStep(cell, direction, false) && map.TileAt(StageMap.Neighbor(cell, direction)) != closed);

            Assert.All(
                Corridors(map).Where(cell => map.TileAt(cell) != closed),
                cell => Assert.NotEqual(MazePaths.Unreachable, paths.DistanceTo(cell)));
        }
    }

    [Theory]
    [MemberData(nameof(EveryStage))]
    public void Corridors_have_no_dead_ends_and_no_open_squares(StageId id)
    {
        // A dead end is an arrest nobody could avoid; a 2x2 square breaks the corridor feeling.
        var map = StageCatalog.Get(id).CreateMap();
        bool Open(Cell cell) => map.TileAt(cell) != Tile.Wall && !StageMap.IsStation(map.TileAt(cell));

        foreach (var cell in Corridors(map))
        {
            var exits = Enum.GetValues<Direction>().Count(direction => Open(StageMap.Neighbor(cell, direction)));
            Assert.True(exits >= 2, $"Dead end at {cell}.");

            var right = new Cell(cell.Column + 1, cell.Row);
            var below = new Cell(cell.Column, cell.Row + 1);
            Assert.False(Open(right) && Open(below) && Open(new Cell(cell.Column + 1, cell.Row + 1)), $"Open square at {cell}.");
        }
    }

    [Theory]
    [MemberData(nameof(EveryStage))]
    public void Every_stage_has_coins_evidence_decrees_and_chasers(StageId id)
    {
        var map = StageCatalog.Get(id).CreateMap();

        Assert.InRange(map.CellsOf(Spawn.Tax).Count(), 150, 210);
        Assert.InRange(map.CellsOf(Spawn.Evidence).Count(), 2, 4);
        Assert.Equal(4, map.CellsOf(Spawn.Immunity).Count());
        Assert.Contains(map.Spawns, spawn => ChaserCatalog.FromSpawn(spawn.Kind) is not null);
    }

    [Theory]
    [MemberData(nameof(EveryStage))]
    public void No_chaser_starts_next_to_seiji_man(StageId id)
    {
        var run = new StageRun(StageCatalog.Get(id).CreateMap(), StageCatalog.Get(id).Rules, new EventBus(), 1);

        Assert.All(run.Chasers.Where(chaser => !StageMap.IsStation(run.Map.TileAt(chaser.Walker.Cell))), chaser =>
            Assert.True(MazeWalker.Distance(chaser.Position, run.Player.Position) > 8 * StageMap.CellSize));
    }

    [Fact]
    public void Every_stage_adds_something()
    {
        static bool Has(StageId id, Func<Tile, bool> wanted)
        {
            var map = StageCatalog.Get(id).CreateMap();
            return Corridors(map).Any(cell => wanted(map.TileAt(cell)));
        }

        static bool HasSpawn(StageId id, Spawn spawn) => StageCatalog.Get(id).CreateMap().CellsOf(spawn).Any();

        Assert.False(HasSpawn(StageId.CityHall, Spawn.Prosecutor));
        Assert.True(HasSpawn(StageId.Council, Spawn.Prosecutor));
        Assert.True(Has(StageId.PublicWorks, tile => tile == Tile.BarrierA));
        Assert.True(Has(StageId.Customs, tile => StageMap.BeltDirection(tile) is not null));
        Assert.True(HasSpawn(StageId.Customs, Spawn.PatrolCar));
        Assert.True(StageCatalog.Get(StageId.Archive).Rules.VisionRadius > 0f);
        Assert.Equal(2, StageCatalog.Get(StageId.Palace).CreateMap().CellsOf(Spawn.Investigator).Count());
    }

    [Fact]
    public void Difficulty_and_requirements_only_go_up()
    {
        var stages = StageCatalog.All;
        for (var i = 1; i < stages.Count; i++)
        {
            Assert.True(stages[i].StarsToUnlock > stages[i - 1].StarsToUnlock);
            Assert.True(stages[i].StarsToUnlock <= i * StageCatalog.StarsPerStage, $"{stages[i].Id} can never open.");
            Assert.True(stages[i].Rules.ImmunitySeconds <= stages[i - 1].Rules.ImmunitySeconds);
        }
    }

    [Fact]
    public void Typos_in_a_maze_are_reported()
    {
        var rows = StageCatalog.Get(StageId.CityHall).Rows.ToArray();
        rows[4] = rows[4].Replace("..........", "....?.....");

        Assert.Throws<FormatException>(() => StageMap.Parse(rows));
        Assert.Throws<FormatException>(() => StageMap.Parse(rows.Take(3).ToArray()));
    }
}
