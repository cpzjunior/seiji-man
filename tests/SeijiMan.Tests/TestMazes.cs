using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using SeijiMan.Core;
using SeijiMan.Core.Arena;
using SeijiMan.Core.Events;

namespace SeijiMan.Tests;

/// <summary>Small situations drawn on an otherwise solid maze.</summary>
internal static class TestMazes
{
    /// <summary>Frame duration used by the tests.</summary>
    public const float Frame = 1f / 60f;

    /// <summary>Rules without distractions: no bags, no breaks, no barrier changes, no mistakes.</summary>
    public static RunRules Quiet { get; } = RunRules.Default with
    {
        BagIntervalSeconds = 0f,
        CoffeeSeconds = 0f,
        BarrierPeriodSeconds = 0f,
        ChaserMistakeChance = 0f,
    };

    /// <summary>All walls, with the given rows (short rows are padded with walls) from row 1 down.</summary>
    public static StageMap Of(params string[] rows)
    {
        var solid = new string('#', StageMap.Columns);
        var lines = Enumerable.Repeat(solid, StageMap.Rows).ToArray();
        for (var i = 0; i < rows.Length; i++)
        {
            lines[i + 1] = rows[i].PadRight(StageMap.Columns, '#');
        }

        return StageMap.Parse(lines);
    }

    /// <summary>An empty room with walls around it (light tests).</summary>
    public static StageMap Room(params (int Column, int Row, char Character)[] changes)
    {
        var lines = new char[StageMap.Rows][];
        for (var row = 0; row < StageMap.Rows; row++)
        {
            var border = row is 0 or StageMap.Rows - 1;
            lines[row] = (border ? new string('#', StageMap.Columns) : "#" + new string(' ', StageMap.Columns - 2) + "#").ToCharArray();
        }

        lines[1][1] = '@';
        foreach (var (column, row, character) in changes)
        {
            lines[row][column] = character;
        }

        return StageMap.Parse(lines.Select(line => new string(line)).ToArray());
    }

    /// <summary>Center of a cell.</summary>
    public static Vector2 At(int column, int row) => StageMap.CenterOf(new Cell(column, row));

    /// <summary>A run past its countdown, with every event recorded.</summary>
    public static (StageRun Run, List<object> Events) Start(StageMap map, RunRules? rules = null, Vector2? wish = null)
    {
        var events = new EventBus();
        var log = new List<object>();
        void Record<T>() => events.Subscribe<T>(e => log.Add(e!));
        Record<TaxCollected>();
        Record<BagCollected>();
        Record<ImmunityStarted>();
        Record<ImmunityEnded>();
        Record<EvidenceShredded>();
        Record<EvidenceTouched>();
        Record<ChaserTransferred>();
        Record<CoffeeBreak>();
        Record<BarriersMoved>();
        Record<PlayerArrested>();
        Record<RunEnded>();
        var run = new StageRun(map, rules ?? Quiet, events, seed: 1);
        while (run.Phase == RunPhase.Countdown)
        {
            run.Update(Frame, new RunCommand(wish ?? Vector2.Zero));
        }

        return (run, log);
    }

    /// <summary>Plays some seconds with a fixed wish.</summary>
    public static void Play(StageRun run, float seconds, Vector2 wish = default)
    {
        for (var i = 0; i < seconds / Frame; i++)
        {
            run.Update(Frame, new RunCommand(wish));
        }
    }
}
