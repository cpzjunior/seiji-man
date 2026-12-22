using System;
using System.Collections.Generic;
using System.Linq;
using SeijiMan.Core.Arena;

namespace SeijiMan.Core.Stages;

/// <summary>The stages of the career, in order.</summary>
public enum StageId
{
    /// <summary>City hall: quiet corridors, slow investigators and long immunity.</summary>
    CityHall,

    /// <summary>Council: tunnels on both sides, and the prosecutor.</summary>
    Council,

    /// <summary>Public works: barriers that open and close.</summary>
    PublicWorks,

    /// <summary>Customs: one-way conveyor belts, and the patrol car.</summary>
    Customs,

    /// <summary>Public archive: a power cut, flashlights and three folders.</summary>
    Archive,

    /// <summary>The palace: everybody at once, and very little immunity.</summary>
    Palace,
}

/// <summary>A stage: its maze, its rules and what opens it.</summary>
/// <param name="Id">Which stage.</param>
/// <param name="Rows">Maze as text (see <see cref="StageMap"/> for the legend).</param>
/// <param name="Rules">Rules of the stage.</param>
/// <param name="StarsToUnlock">Total stars needed to play it.</param>
public sealed record StageDefinition(StageId Id, string[] Rows, RunRules Rules, int StarsToUnlock)
{
    /// <summary>Parses the maze (each call builds a fresh one).</summary>
    public StageMap CreateMap() => StageMap.Parse(Rows);
}

/// <summary>
/// Every stage as data. Each one changes the rules, not only the maze, and the first one is really
/// easy on purpose: a player who has never played should clear it within a try or two. The
/// numbers were tuned with the balance simulation (see the stages chapter of the docs).
/// </summary>
public static class StageCatalog
{
    /// <summary>Stars a single stage can give.</summary>
    public const int StarsPerStage = 3;

    private static readonly StageDefinition[] Stages =
    {
        new(
            StageId.CityHall,
            new[]
            {
                "################################",
                "#..............##..............#",
                "#o####.###.###.##.###.###.####o#",
                "#.####.###.###.##.###.###.####.#",
                "#...........        ...........#",
                "#.###.#### ####--#### ####.###.#",
                "#.###.#### #HIHHHAHH# ####.###.#",
                "#....d#### #HHHHHHHH# ####d....#",
                "#.###.#### ########## ####.###.#",
                "#...........        ...........#",
                "#.####.###.###.##.###.###.####.#",
                "#.####.....###.@ .###.....####.#",
                "#.####.###.###.##.###.###.####.#",
                "#o####.###.###.##.###.###.####o#",
                "#..............##..............#",
                "################################",
            },
            RunRules.Default with
            {
                PlayerSpeed = 190f,
                ParSeconds = 80f,
                ChaserSpeedFactor = 0.7f,
                ChaserMistakeChance = 0.35f,
                ReleaseSeconds = 6f,
                ChaseSeconds = 14f,
                CoffeeSeconds = 7f,
                ImmunitySeconds = 7f,
            },
            StarsToUnlock: 0),
        new(
            StageId.Council,
            new[]
            {
                "################################",
                "#......#.......d........#......#",
                "#.####...####.####.####...####.#",
                "#o####.#.####.####.####.#.####o#",
                " ...#........      ........#... ",
                "###.#.####.####--####.####.#.###",
                "#...#.#d...#HIHHPHHH#...d#.#...#",
                "#.###...##.#HHHHHHAH#.##...###.#",
                "#.###.####.##########.####.###.#",
                " ............      ............ ",
                "#.##.####.####.##.####.####.##.#",
                "#.##......####.@ .####......##.#",
                "#o##.####.####.##.####.####.##o#",
                "#.##.####.####.##.####.####.##.#",
                "#..............##..............#",
                "################################",
            },
            RunRules.Default with
            {
                ParSeconds = 90f,
                ChaserSpeedFactor = 0.79f,
                ChaserMistakeChance = 0.25f,
                ReleaseSeconds = 4.5f,
                ChaseSeconds = 16f,
                CoffeeSeconds = 6f,
                ImmunitySeconds = 6.5f,
            },
            StarsToUnlock: 1),
        new(
            StageId.PublicWorks,
            new[]
            {
                "################################",
                "#....#..........d.........#....#",
                "#.##...###.##########.###...##.#",
                "#o##.#.###b##########b###.#.##o#",
                "#............      ............#",
                "#.#####B##.####--####.##B#####.#",
                "#....##.##.#HIHHPHHH#.##.##....#",
                "#.##.d.....#HHHHHHAH#.....d.##.#",
                "#.##b##.##.##########.##.##b##.#",
                "#............      ............#",
                "####B##.#####.####.#####.##B####",
                "#....##.......####.......##....#",
                "#o##.##.##b##.####.##b##.##.##o#",
                "#.##.##.##.##.####.##.##.##.##.#",
                "#..............@ ..............#",
                "################################",
            },
            RunRules.Default with
            {
                ParSeconds = 105f,
                ChaserSpeedFactor = 0.84f,
                ChaserMistakeChance = 0.2f,
                ReleaseSeconds = 4f,
                BarrierPeriodSeconds = 5f,
                ImmunitySeconds = 6f,
            },
            StarsToUnlock: 3),
        new(
            StageId.Customs,
            new[]
            {
                "################################",
                "#.....C........##..............#",
                "#o##.####.####.##.####.####.##o#",
                "#.##.####.####.##.####.####.##.#",
                "#....<<<<....      ....>>>>....#",
                "#.####.###v####--####v###.####.#",
                "#.####.###v#HIHHPHHH#v###.####.#",
                " ..d...###v#HHHHHHAH#v###...d.. ",
                "#.####^....##########....^####.#",
                "#.####^###.....d......###^####.#",
                "#......###.##########.###......#",
                "#.####.....##########.....####.#",
                "#.####.###.##########.###.####.#",
                "#o####.###.##########.###.####o#",
                "#.....>>>>.....@ .....<<<<.....#",
                "################################",
            },
            RunRules.Default with
            {
                ParSeconds = 95f,
                ChaserSpeedFactor = 0.85f,
                ChaserMistakeChance = 0.17f,
                ReleaseSeconds = 4f,
                ImmunitySeconds = 5.5f,
            },
            StarsToUnlock: 6),
        new(
            StageId.Archive,
            new[]
            {
                "################################",
                "#.....#........d.........#.....#",
                "#o###.#.####.######.####.#.###o#",
                "#.###...####.######.####...###.#",
                "#.#####......      ......#####.#",
                "#..d....##.####--####.##....d..#",
                "#.###.####.#HIHHPHHH#.####.###.#",
                " .###.####.#HHHHHHAH#.####.###. ",
                "#.###......##########......###.#",
                "#...#.##.#.....d......#.##.#...#",
                "###.#.##.#.##########.#.##.#.###",
                "#..............@ ..............#",
                "#.####.###.###.##.###.###.####.#",
                "#o####.###.###.##.###.###.####o#",
                "#..............##..............#",
                "################################",
            },
            RunRules.Default with
            {
                ParSeconds = 100f,
                ChaserSpeedFactor = 0.88f,
                ChaserMistakeChance = 0.13f,
                ReleaseSeconds = 3.5f,
                VisionRadius = 120f,
                FlashlightRange = 260f,
                ImmunitySeconds = 5.5f,
            },
            StarsToUnlock: 8),
        new(
            StageId.Palace,
            new[]
            {
                "################################",
                "#.....C..>>>...d....<<<........#",
                "#.##.###.###.######.###.###.##.#",
                "#o##.###.###.######.###.###.##o#",
                "#....#.......      .......#....#",
                "####.B.###.####--####.###.B.####",
                " .##.#.###.#HIHHPHIH#.###.#.##. ",
                "#....#..d..#HHHHHHAH#..d..#....#",
                "#.##.#.###.##########.###.#.##.#",
                "#............      ............#",
                "#.###.####b###.##.###b####.###.#",
                "#.###......###.@ .###......###.#",
                "#o###B####.###.##.###.####B###o#",
                "#.###.####.###.##.###.####.###.#",
                "#..............##..............#",
                "################################",
            },
            RunRules.Default with
            {
                ParSeconds = 105f,
                ChaserSpeedFactor = 0.94f,
                ChaserMistakeChance = 0.08f,
                ReleaseSeconds = 3f,
                ImmunitySeconds = 4.5f,
                BarrierPeriodSeconds = 6f,
            },
            StarsToUnlock: 11),
    };

    /// <summary>Every stage, in career order.</summary>
    public static IReadOnlyList<StageDefinition> All => Stages;

    /// <summary>Most stars a player can have.</summary>
    public static int MaxStars => Stages.Length * StarsPerStage;

    /// <summary>The definition of a stage.</summary>
    /// <param name="id">Which stage.</param>
    public static StageDefinition Get(StageId id) =>
        Stages.FirstOrDefault(stage => stage.Id == id) ?? throw new ArgumentOutOfRangeException(nameof(id), id, "Unknown stage.");

    /// <summary>The stage after this one, or null after the last.</summary>
    /// <param name="id">Current stage.</param>
    public static StageId? Next(StageId id)
    {
        var index = Array.FindIndex(Stages, stage => stage.Id == id);
        return index >= 0 && index + 1 < Stages.Length ? Stages[index + 1].Id : null;
    }
}
