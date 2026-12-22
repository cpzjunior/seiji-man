using System;
using Microsoft.Xna.Framework;
using SeijiMan.Core.Arena;
using SeijiMan.Core.Chasers;

namespace SeijiMan.Rendering;

/// <summary>
/// Draws everyone after Seiji-Man. All of them are generic characters: no real agency, uniform or
/// person is depicted.
/// </summary>
public static class ChaserArt
{
    private static readonly Color Skin = new(222, 172, 134);
    private static readonly Color DarkSkin = new(150, 100, 72);
    private static readonly Color Ink = new(28, 26, 34);
    private static readonly Color Pale = new(168, 204, 255);

    /// <summary>Draws a chaser.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="kind">Who.</param>
    /// <param name="center">Center, on the virtual screen.</param>
    /// <param name="direction">Where it goes.</param>
    /// <param name="state">What it is doing.</param>
    /// <param name="time">Seconds, for the animations.</param>
    /// <param name="calmingDown">True shortly before the immunity ends: the scared color blinks.</param>
    /// <param name="opacity">0 (invisible) to 1.</param>
    /// <param name="scale">Size; 1 in the maze.</param>
    public static void Draw(Renderer renderer, ChaserKind kind, Vector2 center, Direction direction, ChaserState state, float time, bool calmingDown, float opacity = 1f, float scale = 1f)
    {
        var scared = state == ChaserState.Fleeing;
        var pen = new Pen(renderer, center, scale, opacity);
        if (scared)
        {
            pen.Shift(MathF.Sin(time * 45f) * 0.8f, 0f);
            pen.Tint = Pale;
            pen.TintAmount = calmingDown && time * 8f % 2f < 1f ? 0f : 0.6f;
        }

        if (kind == ChaserKind.PatrolCar)
        {
            DrawCar(pen, direction, time, scared);
            return;
        }

        var isWalking = state is ChaserState.Chasing or ChaserState.OnBreak or ChaserState.Fleeing;
        var stride = isWalking ? MathF.Sin(time * 13f) : 0f;
        pen.Rect(-9f, 16f, 18f, 3f, Color.Black * 0.25f);
        pen.Rect(-6f, 9f - MathF.Max(0f, stride) * 3f, 5f, 8f, Ink);
        pen.Rect(1f, 9f - MathF.Max(0f, -stride) * 3f, 5f, 8f, Ink);
        pen.Shift(0f, MathF.Abs(stride) * -1f);

        var side = direction == Direction.Left ? -1f : 1f;
        switch (kind)
        {
            case ChaserKind.Prosecutor:
                DrawProsecutor(pen, side);
                break;
            case ChaserKind.Auditor:
                DrawAuditor(pen, side);
                break;
            default:
                DrawInvestigator(pen, side);
                break;
        }

        DrawEyes(pen, Core.Arena.Directions.VectorOf(direction), scared);
        if (scared)
        {
            // Sweat drops flying off.
            var drop = time * 2.5f % 1f;
            pen.Circle(-10f - drop * 4f, -14f + drop * 6f, 1.6f, new Color(90, 170, 255) * (1f - drop));
            pen.Circle(10f + drop * 4f, -14f + drop * 6f, 1.6f, new Color(90, 170, 255) * (1f - drop));
        }
        else if (state == ChaserState.OnBreak)
        {
            DrawCoffee(pen, time);
        }
    }

    /// <summary>A desk full of paper in front of a transferred chaser.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Center of the chaser, on the virtual screen.</param>
    public static void DrawDesk(Renderer renderer, Vector2 center)
    {
        var pen = new Pen(renderer, center, 1f, 1f);
        pen.Rect(-17f, 4f, 34f, 4f, new Color(150, 104, 62));
        pen.Rect(-15f, 8f, 30f, 10f, new Color(112, 74, 44));
        for (var i = 0; i < 4; i++)
        {
            pen.Rect(5f + (i % 2), 1.5f - i * 2f, 9f, 1.6f, new Color(240, 238, 228));
            pen.Rect(-14f - (i % 2), 1.5f - i * 2f, 9f, 1.6f, new Color(226, 222, 206));
        }
    }

    private static void DrawInvestigator(Pen pen, float side)
    {
        var coat = new Color(196, 160, 108);
        var coatDark = new Color(158, 122, 76);
        pen.Circle(0f, 3f, 9.5f, coat);
        pen.Rect(-9.5f, 3f, 19f, 10f, coat);
        pen.Rect(-9.5f, 6f, 19f, 2.2f, coatDark);
        pen.Rect(-0.6f, -2f, 1.2f, 15f, coatDark);
        pen.Circle(0f, -8.5f, 7.6f, Skin);

        // Fedora.
        pen.Rect(-6f, -20f, 12f, 7f, new Color(92, 70, 52));
        pen.Rect(-6f, -15.4f, 12f, 1.8f, Ink);
        pen.Rect(-11f, -13.8f, 22f, 2.4f, new Color(78, 58, 42));

        // Magnifying glass.
        pen.Line(side * 9f, 8f, side * 12.5f, 3f, 2.4f, new Color(96, 60, 34));
        pen.Circle(side * 14.5f, 0f, 4.4f, new Color(190, 226, 240));
        pen.Ring(side * 14.5f, 0f, 4.6f, 1.6f, new Color(70, 74, 86));
    }

    private static void DrawProsecutor(Pen pen, float side)
    {
        var robe = new Color(36, 34, 44);
        pen.Circle(0f, 3f, 9.8f, robe);
        pen.Rect(-10f, 3f, 20f, 8f, robe);
        pen.Rect(-11.5f, 9f, 23f, 6f, robe);
        pen.Line(-6f, 4f, -8f, 14f, 1f, new Color(74, 70, 88));
        pen.Line(6f, 4f, 8f, 14f, 1f, new Color(74, 70, 88));

        // Silver hair in a bun, and the white jabot.
        pen.Circle(0f, -18.5f, 3.6f, new Color(196, 198, 210));
        pen.Circle(0f, -11.5f, 8.4f, new Color(210, 212, 222));
        pen.Circle(0f, -8f, 7.2f, DarkSkin);
        pen.RotatedRect(-1.6f, 1f, 2.6f, 7f, 0.2f, Color.White);
        pen.RotatedRect(1.6f, 1f, 2.6f, 7f, -0.2f, Color.White);

        // Case file under the arm.
        pen.Rect(side * 13f - 4.5f, 0f, 9f, 11f, new Color(172, 38, 52));
        pen.Rect(side * 13f - 3f, 2.5f, 6f, 1.4f, Color.White);
        pen.Rect(side * 13f - 3f, 5f, 6f, 1.4f, Color.White);
    }

    private static void DrawAuditor(Pen pen, float side)
    {
        var shirt = new Color(238, 236, 226);
        var vest = new Color(36, 122, 96);
        pen.Circle(0f, 3f, 9.5f, shirt);
        pen.Rect(-9.5f, 3f, 19f, 8f, shirt);
        pen.Rect(-6.5f, -2f, 5f, 13f, vest);
        pen.Rect(1.5f, -2f, 5f, 13f, vest);
        pen.Circle(0f, -11f, 8f, new Color(176, 84, 40));
        pen.Circle(0f, -8.5f, 7.4f, Skin);

        // The accountant's visor.
        pen.Rect(-8f, -15f, 16f, 2.4f, Ink);
        pen.Rect(-9.5f, -13f, 19f, 2.6f, new Color(70, 200, 130));

        // Calculator.
        pen.Rect(side * 13f - 4f, -1f, 8f, 11f, new Color(72, 78, 92));
        pen.Rect(side * 13f - 3f, 0.4f, 6f, 2.6f, new Color(170, 230, 150));
        for (var i = 0; i < 4; i++)
        {
            pen.Rect(side * 13f - 2.8f + (i % 2) * 3.2f, 4.2f + i / 2 * 2.6f, 2.2f, 1.6f, new Color(220, 222, 230));
        }
    }

    private static void DrawEyes(Pen pen, Vector2 glance, bool scared)
    {
        var size = scared ? 2.4f : 1.9f;
        pen.Circle(-2.9f, -8.6f, size, Color.White);
        pen.Circle(2.9f, -8.6f, size, Color.White);
        pen.Circle(-2.9f + glance.X * 1.2f, -8.6f + glance.Y, 1f, Ink);
        pen.Circle(2.9f + glance.X * 1.2f, -8.6f + glance.Y, 1f, Ink);
        if (scared)
        {
            pen.Circle(0f, -4f, 2f, Ink);
        }
        else
        {
            pen.Rect(-2.4f, -4.4f, 4.8f, 1.1f, Ink);
        }
    }

    private static void DrawCoffee(Pen pen, float time)
    {
        pen.Rect(-4f, -29f, 8f, 6.5f, Color.White);
        pen.Rect(-4f, -29f, 8f, 1.6f, new Color(104, 62, 34));
        pen.Ring(5f, -26f, 2.2f, 1f, Color.White);
        for (var i = -1; i <= 1; i++)
        {
            pen.Circle(i * 2.2f + MathF.Sin(time * 4f + i) * 0.8f, -31.5f - (time * 4f + i + 1f) % 3f, 0.9f, Color.White * 0.6f);
        }
    }

    private static void DrawCar(Pen pen, Direction direction, float time, bool scared)
    {
        // Seen from above; "along" and "across" turn the drawing with the car.
        var forward = Core.Arena.Directions.VectorOf(direction);
        var angle = MathF.Atan2(forward.Y, forward.X);
        var body = new Color(226, 232, 240);
        var trim = new Color(38, 92, 104);

        void Part(float along, float across, float length, float width, Color color) =>
            pen.RotatedRect(forward.X * along - forward.Y * across, forward.Y * along + forward.X * across, length, width, angle, color);

        void Dot(float along, float across, float radius, Color color) =>
            pen.Circle(forward.X * along - forward.Y * across, forward.Y * along + forward.X * across, radius, color);

        foreach (var wheel in new[] { -10f, 9f })
        {
            Part(wheel, -9.5f, 7f, 3f, Ink);
            Part(wheel, 9.5f, 7f, 3f, Ink);
        }

        Part(0f, 0f, 35f, 19f, trim);
        Part(0f, 0f, 33f, 15f, body);
        Part(11f, 0f, 9f, 15f, trim);
        Part(3f, 0f, 5f, 13f, new Color(70, 96, 120));
        Part(-9f, 0f, 4f, 12f, new Color(70, 96, 120));
        Dot(16f, -6f, 2f, new Color(255, 244, 180));
        Dot(16f, 6f, 2f, new Color(255, 244, 180));

        // The light bar: two lamps taking turns. Off while the driver panics.
        var left = time * 6f % 2f < 1f;
        Part(-3f, 0f, 4f, 13f, Ink);
        Dot(-3f, -4f, 3f, scared ? Color.Gray : left ? new Color(255, 150, 40) : new Color(120, 70, 20));
        Dot(-3f, 4f, 3f, scared ? Color.Gray : left ? new Color(20, 90, 110) : new Color(70, 220, 250));
    }
}
