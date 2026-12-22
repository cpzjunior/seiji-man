using System;
using Microsoft.Xna.Framework;
using SeijiMan.Core;
using SeijiMan.Core.Arena;
using SeijiMan.Core.Chasers;
using SeijiMan.Core.Stages;

namespace SeijiMan.Rendering;

/// <summary>
/// Draws the maze and what is in it. Everything is a rectangle or a circle; the look of a stage
/// comes from its palette plus one decoration of the walls.
/// </summary>
public static class MazeArt
{
    private const float Size = StageMap.CellSize;

    /// <summary>Height of the visible front of a wall.</summary>
    private const float WallFront = 9f;

    /// <summary>The barriers blink during this last fraction of their period.</summary>
    private const float BarrierWarning = 0.78f;

    /// <summary>Draws floor, walls, station, barriers and belts.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="run">The run.</param>
    /// <param name="stage">Which look.</param>
    /// <param name="time">Seconds, for the animations.</param>
    /// <param name="shake">Offset of the screen shake.</param>
    public static void DrawMaze(Renderer renderer, StageRun run, StageId stage, float time, Vector2 shake)
    {
        var palette = StagePalettes.Get(stage);
        for (var row = 0; row < StageMap.Rows; row++)
        {
            for (var column = 0; column < StageMap.Columns; column++)
            {
                var cell = new Cell(column, row);
                var tile = run.Map.TileAt(cell);
                if (tile == Tile.Wall)
                {
                    continue;
                }

                var corner = Corner(cell, shake);
                var floor = (column + row) % 2 == 0 ? palette.Floor : palette.FloorAlt;
                if (StageMap.IsStation(tile))
                {
                    floor = (column + row) % 2 == 0 ? new Color(44, 58, 84) : new Color(50, 64, 92);
                }

                renderer.FillRect(corner.X, corner.Y, Size, Size, floor);
                switch (tile)
                {
                    case Tile.Gate:
                        DrawGate(renderer, corner, time);
                        break;
                    case Tile.BarrierA or Tile.BarrierB:
                        DrawBarrier(renderer, run, cell, corner, time);
                        break;
                    default:
                        if (StageMap.BeltDirection(tile) is { } direction)
                        {
                            DrawBelt(renderer, corner, direction, time);
                        }

                        break;
                }
            }
        }

        // Walls go last, so their front covers the floor behind them.
        for (var row = 0; row < StageMap.Rows; row++)
        {
            for (var column = 0; column < StageMap.Columns; column++)
            {
                var cell = new Cell(column, row);
                if (run.Map.TileAt(cell) == Tile.Wall)
                {
                    DrawWall(renderer, run.Map, cell, Corner(cell, shake), palette, stage);
                }
            }
        }
    }

    /// <summary>Draws coins, decrees, evidence and the cash bag.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="run">The run.</param>
    /// <param name="time">Seconds, for the animations.</param>
    /// <param name="shake">Offset of the screen shake.</param>
    public static void DrawPickups(Renderer renderer, StageRun run, float time, Vector2 shake)
    {
        for (var row = 0; row < StageMap.Rows; row++)
        {
            for (var column = 0; column < StageMap.Columns; column++)
            {
                var cell = new Cell(column, row);
                if (run.HasTax(cell))
                {
                    PickupArt.Draw(renderer, PickupKind.Tax, Center(cell, shake), 0f);
                }
            }
        }

        foreach (var spot in run.Immunities)
        {
            var center = Center(spot.Cell, shake);
            if (spot.IsReady)
            {
                PickupArt.Draw(renderer, PickupKind.Immunity, center, time);
                continue;
            }

            // Waiting for the reissue: an empty frame that fills up.
            var progress = 1f - spot.ReissueLeft / run.Rules.ImmunityReissueSeconds;
            renderer.FillRect(center.X - 8f, center.Y - 10f, 16f, 20f, Color.White * 0.12f);
            renderer.FillRect(center.X - 8f, center.Y + 10f - 20f * progress, 16f, 20f * progress, Color.White * 0.22f);
        }

        foreach (var cell in run.Evidence)
        {
            var center = Center(cell, shake);
            if (run.ImmunityLeft > 0f)
            {
                // "Now or never": evidence can only be destroyed under immunity.
                renderer.DrawRing(center, 17f + MathF.Sin(time * 9f) * 2f, 2.5f, new Color(255, 90, 80));
            }

            PickupArt.Draw(renderer, PickupKind.Evidence, center, time);
        }

        if (run.Bag is { } bag && (bag.SecondsLeft > 2.5f || time * 8f % 2f < 1.2f))
        {
            PickupArt.Draw(renderer, PickupKind.Bag, Center(bag.Cell, shake), time, 1.1f);
        }
    }

    /// <summary>Draws every chaser; those crossing a tunnel show on both sides.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="run">The run.</param>
    /// <param name="time">Seconds, for the animations.</param>
    /// <param name="shake">Offset of the screen shake.</param>
    public static void DrawChasers(Renderer renderer, StageRun run, float time, Vector2 shake)
    {
        var calmingDown = run.ImmunityLeft is > 0f and < 1.8f;
        for (var i = 0; i < run.Chasers.Count; i++)
        {
            var chaser = run.Chasers[i];
            var center = ArenaLayout.ToScreen(chaser.Position) + shake;

            // A different phase for each one, or they would all march in step.
            var phase = time + i * 0.37f;
            ForBothSides(center, at =>
                ChaserArt.Draw(renderer, chaser.Profile.Kind, at, chaser.Walker.Direction, chaser.State, phase, calmingDown));
            if (chaser.State == ChaserState.Transferred)
            {
                ChaserArt.DrawDesk(renderer, center);
            }
        }
    }

    /// <summary>Runs a drawing at a position and, near the side edges, also on the opposite side.</summary>
    /// <param name="center">Position on the virtual screen.</param>
    /// <param name="draw">Draws something at a position.</param>
    public static void ForBothSides(Vector2 center, Action<Vector2> draw)
    {
        draw(center);
        if (center.X < Size)
        {
            draw(center + new Vector2(StageMap.Width, 0f));
        }
        else if (center.X > StageMap.Width - Size)
        {
            draw(center - new Vector2(StageMap.Width, 0f));
        }
    }

    private static Vector2 Corner(Cell cell, Vector2 shake) =>
        new(ArenaLayout.Origin.X + cell.Column * Size + shake.X, ArenaLayout.Origin.Y + cell.Row * Size + shake.Y);

    private static Vector2 Center(Cell cell, Vector2 shake) => ArenaLayout.ToScreen(StageMap.CenterOf(cell)) + shake;

    private static void DrawWall(Renderer renderer, StageMap map, Cell cell, Vector2 corner, StagePalette palette, StageId stage)
    {
        bool IsOpen(int dx, int dy)
        {
            var neighbor = new Cell(cell.Column + dx, cell.Row + dy);
            return StageMap.IsInside(neighbor) && map.TileAt(neighbor) != Tile.Wall;
        }

        renderer.FillRect(corner.X, corner.Y, Size, Size, palette.Wall);
        DrawDecoration(renderer, cell, corner, palette, stage);

        const float edge = 3f;
        if (IsOpen(0, 1))
        {
            renderer.FillRect(corner.X, corner.Y + Size - WallFront, Size, WallFront, palette.WallSide);
            renderer.FillRect(corner.X, corner.Y + Size - WallFront - edge, Size, edge, palette.WallEdge);
        }

        if (IsOpen(0, -1))
        {
            renderer.FillRect(corner.X, corner.Y, Size, edge, palette.WallEdge);
        }

        if (IsOpen(-1, 0))
        {
            renderer.FillRect(corner.X, corner.Y, edge, Size, palette.WallEdge);
        }

        if (IsOpen(1, 0))
        {
            renderer.FillRect(corner.X + Size - edge, corner.Y, edge, Size, palette.WallEdge);
        }
    }

    private static void DrawDecoration(Renderer renderer, Cell cell, Vector2 corner, StagePalette palette, StageId stage)
    {
        var x = corner.X;
        var y = corner.Y;
        var detail = palette.Detail;
        switch (stage)
        {
            case StageId.Council:
                // Rows of seats.
                renderer.FillRect(x + 8f, y + 8f, 24f, 5f, detail);
                renderer.FillCircle(new Vector2(x + 14f, y + 20f), 5f, new Color(176, 52, 56));
                renderer.FillCircle(new Vector2(x + 27f, y + 20f), 5f, new Color(176, 52, 56));
                break;
            case StageId.PublicWorks:
                // Bricks.
                renderer.FillRect(x, y + 13f, Size, 2f, detail);
                renderer.FillRect(x, y + 27f, Size, 2f, detail);
                renderer.FillRect(x + 19f, y, 2f, 13f, detail);
                renderer.FillRect(x + 8f, y + 15f, 2f, 12f, detail);
                renderer.FillRect(x + 30f, y + 15f, 2f, 12f, detail);
                break;
            case StageId.Customs:
                // Corrugated containers, two cells per color.
                var color = ((cell.Column / 2 + cell.Row * 3) % 4) switch
                {
                    0 => new Color(176, 72, 52),
                    1 => new Color(208, 152, 56),
                    2 => new Color(66, 132, 96),
                    _ => palette.Wall,
                };
                renderer.FillRect(x, y, Size, Size, color);
                for (var i = 0; i < 4; i++)
                {
                    renderer.FillRect(x + 4f + i * 10f, y + 4f, 3f, 30f, Color.Black * 0.16f);
                }

                break;
            case StageId.Archive:
                // Filing cabinets.
                for (var i = 0; i < 2; i++)
                {
                    renderer.FillRect(x + 5f, y + 4f + i * 14f, 30f, 12f, detail);
                    renderer.FillRect(x + 7f, y + 6f + i * 14f, 26f, 8f, palette.Wall);
                    renderer.FillRect(x + 15f, y + 9f + i * 14f, 10f, 2.5f, new Color(222, 226, 214));
                }

                break;
            case StageId.Palace:
                // Marble slabs with a gold stud.
                renderer.FillRect(x + 7f, y + 6f, 26f, 2f, detail);
                renderer.FillRect(x + 7f, y + 25f, 26f, 2f, detail);
                renderer.FillRotatedRect(new Vector2(x + 20f, y + 16.5f), new Vector2(8f, 8f), MathF.PI / 4f, new Color(226, 178, 72));
                break;
            default:
                // Windows of a public office; some still have the light on.
                var lit = (cell.Column * 7 + cell.Row * 13) % 5 == 0;
                renderer.FillRect(x + 9f, y + 7f, 22f, 16f, detail);
                renderer.FillRect(x + 11f, y + 9f, 8f, 12f, lit ? new Color(250, 222, 130) : new Color(108, 132, 156));
                renderer.FillRect(x + 21f, y + 9f, 8f, 12f, lit ? new Color(250, 222, 130) : new Color(108, 132, 156));
                break;
        }
    }

    private static void DrawGate(Renderer renderer, Vector2 corner, float time)
    {
        for (var i = 0; i < 4; i++)
        {
            renderer.FillRect(corner.X + 3f + i * 10f, corner.Y + 14f, 5f, 12f, new Color(240, 200, 90) * (0.75f + 0.25f * MathF.Sin(time * 3f)));
        }
    }

    private static void DrawBarrier(Renderer renderer, StageRun run, Cell cell, Vector2 corner, float time)
    {
        var orange = new Color(244, 128, 36);
        var closed = run.IsBarrierClosed(cell);
        var changing = run.BarrierProgress > BarrierWarning && time * 10f % 2f < 1f;
        if (closed)
        {
            renderer.FillRect(corner.X + 1f, corner.Y + 5f, Size - 2f, 30f, Color.White);
            for (var i = 0; i < 4; i++)
            {
                renderer.FillRotatedRect(new Vector2(corner.X + 6f + i * 9.5f, corner.Y + 20f), new Vector2(5f, 32f), 0.35f, orange);
            }

            renderer.FillRect(corner.X + 1f, corner.Y + 2f, Size - 2f, 4f, new Color(70, 70, 78));
            renderer.FillRect(corner.X + 1f, corner.Y + 34f, Size - 2f, 4f, new Color(70, 70, 78));
        }
        else
        {
            // Open: four cones in the corners mark where it will close.
            foreach (var (dx, dy) in new[] { (6f, 6f), (34f, 6f), (6f, 34f), (34f, 34f) })
            {
                renderer.FillCircle(new Vector2(corner.X + dx, corner.Y + dy), 5f, orange);
                renderer.FillCircle(new Vector2(corner.X + dx, corner.Y + dy), 2.5f, Color.White);
            }
        }

        if (changing)
        {
            renderer.FillRect(corner.X, corner.Y, Size, Size, new Color(255, 230, 90) * 0.4f);
        }
    }

    private static void DrawBelt(Renderer renderer, Vector2 corner, Direction direction, float time)
    {
        renderer.FillRect(corner.X, corner.Y, Size, Size, new Color(34, 36, 44));
        var forward = Core.Arena.Directions.VectorOf(direction);
        var ahead = new Vector2(forward.X, forward.Y);
        var side = new Vector2(-forward.Y, forward.X);
        var center = corner + new Vector2(Size / 2f);
        renderer.DrawLine(center - ahead * 20f + side * 18f, center + ahead * 20f + side * 18f, 3f, new Color(120, 126, 140));
        renderer.DrawLine(center - ahead * 20f - side * 18f, center + ahead * 20f - side * 18f, 3f, new Color(120, 126, 140));

        // Arrows sliding along; they stay inside the cell so the walls never cover half an arrow.
        for (var i = 0; i < 2; i++)
        {
            var tip = center + ahead * ((time * 45f + i * 20f) % 40f - 17f);
            var fade = 1f - MathF.Abs(Vector2.Dot(tip - center, ahead)) / 24f;
            renderer.DrawLine(tip, tip - ahead * 7f + side * 8f, 3.5f, new Color(250, 206, 80) * (0.8f * fade));
            renderer.DrawLine(tip, tip - ahead * 7f - side * 8f, 3.5f, new Color(250, 206, 80) * (0.8f * fade));
        }
    }
}
