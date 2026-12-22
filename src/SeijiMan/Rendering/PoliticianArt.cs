using System;
using Microsoft.Xna.Framework;
using SeijiMan.Core.Arena;
using SeijiMan.Core.Shop;

namespace SeijiMan.Rendering;

/// <summary>
/// Draws Seiji-Man with rectangles and circles: a little man in a suit, always facing the camera,
/// with slicked hair, a very white smile and a briefcase. The shop previews reuse the same code
/// at a bigger scale, so what the player buys is exactly what runs through the maze.
/// </summary>
public static class PoliticianArt
{
    private static readonly Color Skin = new(238, 190, 150);
    private static readonly Color SkinShade = new(214, 162, 122);
    private static readonly Color Hair = new(44, 32, 30);
    private static readonly Color Ink = new(28, 24, 30);
    private static readonly Color Gold = new(250, 204, 82);

    /// <summary>Draws him.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Center of the body, on the virtual screen.</param>
    /// <param name="direction">Where he runs: his eyes and briefcase follow it.</param>
    /// <param name="look">What he wears.</param>
    /// <param name="time">Seconds, for the running animation.</param>
    /// <param name="isMoving">False to stand still.</param>
    /// <param name="opacity">0 (invisible) to 1.</param>
    /// <param name="scale">1 in the maze; bigger in the shop.</param>
    public static void Draw(Renderer renderer, Vector2 center, Direction direction, Outfit look, float time, bool isMoving, float opacity = 1f, float scale = 1f)
    {
        var pen = new Pen(renderer, center, scale, opacity);
        var stride = isMoving ? MathF.Sin(time * 16f) : 0f;
        var side = direction == Direction.Left ? -1f : 1f;
        var glance = Core.Arena.Directions.VectorOf(direction);
        var suit = SuitColor(look.Suit, time);
        var suitDark = Color.Lerp(suit, Color.Black, 0.35f);

        // Shadow and legs; one foot is always lifted while running.
        pen.Rect(-9f, 16f, 18f, 3f, Color.Black * 0.25f);
        pen.Rect(-6f, 9f - MathF.Max(0f, stride) * 3f, 5f, 8f, suitDark);
        pen.Rect(1f, 9f - MathF.Max(0f, -stride) * 3f, 5f, 8f, suitDark);
        pen.Rect(-7f, 15f - MathF.Max(0f, stride) * 3f, 6f, 3f, Ink);
        pen.Rect(1f, 15f - MathF.Max(0f, -stride) * 3f, 6f, 3f, Ink);

        // Everything above the waist bobs a little.
        pen.Shift(0f, isMoving ? MathF.Abs(stride) * -1.2f : 0f);

        // Arms: the free one swings, the other holds the briefcase tight.
        pen.Line(-side * 8f, 1f, -side * 12f, 7f + stride * 2f, 4f, suitDark);
        pen.Circle(-side * 12f, 8f + stride * 2f, 2.2f, Skin);
        pen.Line(side * 8f, 1f, side * 12f, 6f, 4f, suitDark);

        // Suit jacket, shirt and tie.
        pen.Circle(0f, 3f, 9.5f, suit);
        pen.Rect(-9.5f, 3f, 19f, 8f, suit);
        if (look.Suit == Suit.Pinstripe)
        {
            for (var x = -7f; x <= 7f; x += 3.5f)
            {
                pen.Rect(x, -2f, 0.7f, 13f, Color.White * 0.55f);
            }
        }

        pen.Rect(-3f, -4f, 6f, 9f, Color.White);
        pen.Line(-3.5f, -4f, 0f, 6f, 2f, suitDark);
        pen.Line(3.5f, -4f, 0f, 6f, 2f, suitDark);
        DrawTie(pen, look.Tie);

        // Briefcase, bursting with money.
        pen.Rect(side * 14f - 6f, 3.5f, 12f, 3f, new Color(120, 190, 120));
        pen.Rect(side * 14f - 2f, 2f, 4f, 2f, Ink);
        pen.Rect(side * 14f - 7f, 5f, 14f, 9f, new Color(104, 62, 34));
        pen.Rect(side * 14f - 7f, 8f, 14f, 1.2f, new Color(70, 40, 22));
        pen.Rect(side * 14f - 1.5f, 7f, 3f, 3f, Gold);
        pen.Circle(side * 13f, 3f, 2.2f, Skin);

        DrawHead(pen, look, glance);
    }

    /// <summary>A small portrait (the lives on the HUD).</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Center of the head.</param>
    /// <param name="look">What he wears.</param>
    /// <param name="scale">Size.</param>
    public static void DrawPortrait(Renderer renderer, Vector2 center, Outfit look, float scale)
    {
        var pen = new Pen(renderer, center + new Vector2(0f, 9f * scale), scale, 1f);
        DrawHead(pen, look with { Hat = Hat.None }, Vector2.Zero);
    }

    /// <summary>Color of a suit; the golden one shimmers.</summary>
    /// <param name="suit">Which suit.</param>
    /// <param name="time">Seconds, for the shimmer.</param>
    public static Color SuitColor(Suit suit, float time) => suit switch
    {
        Suit.Charcoal => new Color(74, 78, 88),
        Suit.Burgundy => new Color(134, 36, 56),
        Suit.Cream => new Color(222, 208, 176),
        Suit.Emerald => new Color(28, 128, 92),
        Suit.Purple => new Color(104, 60, 156),
        Suit.Pinstripe => new Color(34, 34, 42),
        Suit.Gold => Color.Lerp(new Color(224, 164, 36), new Color(255, 226, 120), 0.5f + 0.5f * MathF.Sin(time * 4f)),
        _ => new Color(42, 66, 128),
    };

    private static void DrawTie(Pen pen, Tie tie)
    {
        var color = tie switch
        {
            Tie.Blue => new Color(50, 110, 220),
            Tie.Stripes => new Color(40, 60, 130),
            Tie.Dots => new Color(160, 40, 110),
            Tie.BowTie => new Color(190, 30, 50),
            Tie.Banknote => new Color(96, 170, 100),
            _ => new Color(214, 44, 52),
        };
        if (tie == Tie.BowTie)
        {
            pen.RotatedRect(-2.6f, -2.5f, 4.4f, 4.4f, MathF.PI / 4f, color);
            pen.RotatedRect(2.6f, -2.5f, 4.4f, 4.4f, MathF.PI / 4f, color);
            pen.Circle(0f, -2.5f, 1.4f, Color.Lerp(color, Color.Black, 0.3f));
            return;
        }

        pen.Rect(-1.5f, -4f, 3f, 2.5f, Color.Lerp(color, Color.Black, 0.25f));
        pen.Rect(-1.8f, -2f, 3.6f, 10f, color);
        for (var i = 0; i < 3; i++)
        {
            var y = -0.5f + i * 3f;
            switch (tie)
            {
                case Tie.Stripes:
                    pen.RotatedRect(0f, y + 0.5f, 3.6f, 1.1f, 0.4f, new Color(240, 210, 110));
                    break;
                case Tie.Dots:
                    pen.Circle(i % 2 == 0 ? -0.7f : 0.7f, y + 0.5f, 0.7f, Color.White);
                    break;
                case Tie.Banknote:
                    pen.Circle(0f, y + 0.6f, 1.1f, new Color(220, 245, 210));
                    break;
            }
        }
    }

    private static void DrawHead(Pen pen, Outfit look, Vector2 glance)
    {
        // Ears, slicked hair and face.
        pen.Circle(-8f, -9f, 2.2f, SkinShade);
        pen.Circle(8f, -9f, 2.2f, SkinShade);
        pen.Circle(0f, -11.5f, 8.6f, Hair);
        pen.Circle(0f, -8.5f, 7.8f, Skin);
        pen.Rect(-6.5f, -17f, 13f, 3.6f, Hair);
        pen.Line(-3f, -16.5f, 3.5f, -14.5f, 1f, new Color(110, 92, 86));

        // Eyes follow the direction; the eyebrows are always up to something.
        var x = glance.X * 1.3f;
        var y = glance.Y * 1.1f;
        pen.Circle(-3f, -9.5f, 2f, Color.White);
        pen.Circle(3f, -9.5f, 2f, Color.White);
        pen.Circle(-3f + x, -9.5f + y, 1.1f, Ink);
        pen.Circle(3f + x, -9.5f + y, 1.1f, Ink);
        pen.Line(-5f, -12.6f, -1.6f, -11.8f, 1.1f, Hair);
        pen.Line(1.6f, -12.6f, 5f, -13f, 1.1f, Hair);

        // The official smile.
        pen.Rect(-4f, -5.6f, 8f, 3f, new Color(120, 40, 44));
        pen.Rect(-3.4f, -5.2f, 6.8f, 1.9f, Color.White);

        DrawFaceItem(pen, look.Face);
        DrawHat(pen, look.Hat);
    }

    private static void DrawFaceItem(Pen pen, Face face)
    {
        switch (face)
        {
            case Face.Mustache:
                pen.RotatedRect(-2.6f, -6.4f, 5.4f, 2.2f, 0.25f, Hair);
                pen.RotatedRect(2.6f, -6.4f, 5.4f, 2.2f, -0.25f, Hair);
                break;
            case Face.Glasses:
                pen.Ring(-3f, -9.5f, 2.9f, 0.9f, Ink);
                pen.Ring(3f, -9.5f, 2.9f, 0.9f, Ink);
                break;
            case Face.Monocle:
                pen.Ring(3f, -9.5f, 3f, 1f, Gold);
                pen.Line(5.6f, -8.5f, 7f, -1f, 0.6f, Gold);
                break;
            case Face.Sunglasses:
                pen.Rect(-6f, -11.5f, 5.4f, 4f, Ink);
                pen.Rect(0.6f, -11.5f, 5.4f, 4f, Ink);
                pen.Rect(-7f, -11.5f, 14f, 1.1f, Ink);
                pen.Rect(-5f, -10.8f, 1.6f, 1f, Color.White * 0.6f);
                break;
            case Face.Mask:
                pen.Rect(-7.6f, -11.8f, 15.2f, 1.6f, Ink);
                pen.Rect(-7.4f, -8.4f, 14.8f, 1.4f, Ink);
                pen.Rect(-0.9f, -11f, 1.8f, 3.2f, Ink);
                pen.Rect(-7.4f, -11f, 2f, 3.2f, Ink);
                pen.Rect(5.4f, -11f, 2f, 3.2f, Ink);
                break;
        }
    }

    private static void DrawHat(Pen pen, Hat hat)
    {
        switch (hat)
        {
            case Hat.Cap:
                pen.Circle(0f, -15f, 7f, new Color(214, 60, 50));
                pen.Rect(-7.4f, -15f, 17f, 2.6f, new Color(170, 40, 36));
                pen.Circle(0f, -17.5f, 2f, Color.White);
                break;
            case Hat.Panama:
                pen.Rect(-6f, -22f, 12f, 7f, new Color(240, 226, 186));
                pen.Rect(-6f, -17.6f, 12f, 2.2f, Ink);
                pen.Rect(-12f, -15.6f, 24f, 2.4f, new Color(228, 210, 164));
                break;
            case Hat.PartyHat:
                for (var i = 0; i < 6; i++)
                {
                    var width = 11f - i * 1.8f;
                    pen.Rect(-width / 2f, -17f - i * 2.2f, width, 2.3f, i % 2 == 0 ? new Color(240, 80, 130) : new Color(90, 200, 230));
                }

                pen.Circle(0f, -30f, 1.8f, Gold);
                break;
            case Hat.TopHat:
                pen.Rect(-6f, -27f, 12f, 12f, Ink);
                pen.Rect(-6f, -18f, 12f, 2f, new Color(180, 40, 60));
                pen.Rect(-10.5f, -15.6f, 21f, 2.2f, Ink);
                break;
            case Hat.Halo:
                pen.Rect(-7f, -22.6f, 14f, 1.4f, Gold);
                pen.Rect(-7f, -19.4f, 14f, 1.4f, Gold);
                pen.Rect(-8.4f, -21.8f, 1.6f, 3f, Gold);
                pen.Rect(6.8f, -21.8f, 1.6f, 3f, Gold);
                break;
            case Hat.Crown:
                pen.Rect(-6.5f, -18f, 13f, 4f, Gold);
                for (var i = -1; i <= 1; i++)
                {
                    pen.RotatedRect(i * 4.6f, -18.5f, 4f, 4f, MathF.PI / 4f, Gold);
                    pen.Circle(i * 4.6f, -21.4f, 1.1f, new Color(224, 50, 70));
                }

                break;
        }
    }
}
