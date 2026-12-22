using System;
using Microsoft.Xna.Framework;
using SeijiMan.Core.Arena;
using SeijiMan.Core.Shop;

namespace SeijiMan.Rendering;

/// <summary>
/// Draws Seiji-Man with rectangles and circles: a round little man in a suit, with a proud quiff,
/// half-closed eyes, a grin with a gold tooth and a briefcase that never quite closes. He turns
/// with his direction: front view going down, side view going left or right, and his back going
/// up. The shop previews reuse the same code at a bigger scale, so what the player buys is
/// exactly what runs through the maze.
/// </summary>
/// <remarks>
/// Every big shape is drawn twice: first a little larger in ink, then in color. The dark outline
/// that remains keeps him readable on any floor, from red carpet to asphalt.
/// </remarks>
public static class PoliticianArt
{
    private static readonly Color Skin = new(244, 196, 156);
    private static readonly Color SkinShade = new(218, 158, 118);
    private static readonly Color Hair = new(58, 38, 34);
    private static readonly Color HairShine = new(132, 96, 78);
    private static readonly Color Ink = new(28, 24, 34);
    private static readonly Color Gold = new(250, 204, 82);
    private static readonly Color Leather = new(140, 84, 44);

    /// <summary>Width of the dark outline.</summary>
    private const float Outline = 1.1f;

    /// <summary>How far the face moves toward the side he looks at.</summary>
    private const float FaceTurn = 2.4f;

    /// <summary>Draws him.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Center of the body, on the virtual screen.</param>
    /// <param name="direction">Where he runs: decides the view.</param>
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
        var turn = direction switch
        {
            Direction.Left => -1f,
            Direction.Right => 1f,
            _ => 0f,
        };
        var isBack = direction == Direction.Up;
        var suit = SuitColor(look.Suit, time);
        var suitDark = Color.Lerp(suit, Color.Black, 0.38f);
        var suitLight = Color.Lerp(suit, Color.White, 0.22f);

        // A soft oval shadow, made of strips that do not overlap.
        pen.Rect(-7f, 16.5f, 14f, 1f, Color.Black * 0.28f);
        pen.Rect(-10f, 17.5f, 20f, 1.6f, Color.Black * 0.28f);
        pen.Rect(-7f, 19.1f, 14f, 1f, Color.Black * 0.28f);
        DrawLegs(pen, turn, stride, suitDark);

        // Everything above the waist bobs and, in side view, leans into the run.
        pen.Shift(isMoving ? turn * 1f : 0f, MathF.Abs(stride) * -1.4f);

        // From behind, the briefcase is on the far side of the body.
        if (isBack)
        {
            DrawBriefcase(pen, side, stride);
        }

        DrawFreeArm(pen, side, stride, suitDark);
        DrawJacket(pen, look.Suit, suit, suitDark);
        if (isBack)
        {
            // Center seam and vent of the jacket.
            pen.Rect(-0.5f, -2f, 1f, 14f, suitDark);
        }
        else
        {
            DrawShirtFront(pen, look, turn, suitLight);
        }

        if (!isBack)
        {
            pen.Line(side * 7.5f, 0.5f, side * 12f, 5f, 4.6f, Ink);
            pen.Line(side * 7.5f, 0.5f, side * 12f, 5f, 3.2f, suitDark);
            DrawBriefcase(pen, side, stride);
        }

        if (isBack)
        {
            DrawHeadFromBehind(pen, look);
        }
        else
        {
            DrawHead(pen, look, turn, direction == Direction.Down ? 1f : 0f);
        }
    }

    /// <summary>A small portrait (the lives on the HUD).</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Center of the head.</param>
    /// <param name="look">What he wears.</param>
    /// <param name="scale">Size.</param>
    public static void DrawPortrait(Renderer renderer, Vector2 center, Outfit look, float scale)
    {
        var pen = new Pen(renderer, center + new Vector2(0f, 9f * scale), scale, 1f);
        DrawHead(pen, look with { Hat = Hat.None }, turn: 0f, lookDown: 0f);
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

    private static void DrawLegs(Pen pen, float turn, float stride, Color trousers)
    {
        for (var leg = -1; leg <= 1; leg += 2)
        {
            var swing = stride * leg;
            var lift = MathF.Max(0f, swing) * 3f;

            // Side view: the legs open and close. Front and back: the feet go up and down.
            var hip = turn == 0f ? leg * 3.4f : leg * 1.2f;
            var foot = turn == 0f ? leg * 3.6f : leg * 1.6f + swing * turn * 4.6f;
            pen.Line(hip, 9f, foot, 16f - lift, 6f, Ink);
            pen.Line(hip, 9f, foot, 15.5f - lift, 4.2f, trousers);

            // Polished shoes; in side view the toe points forward.
            var toe = foot + (turn == 0f ? leg * 0.6f : turn * 1.8f);
            pen.Circle(toe, 16.2f - lift, 2.6f, Ink);
            pen.Rect(MathF.Min(foot - 2.4f, toe - 2.4f), 15.8f - lift, MathF.Abs(toe - foot) + 4.8f, 3f, Ink);
            pen.Circle(toe - 0.6f, 15.6f - lift, 0.8f, Color.White * 0.55f);
        }
    }

    private static void DrawFreeArm(Pen pen, float side, float stride, Color sleeve)
    {
        var handX = -side * 11.6f;
        var handY = 7f + stride * 2.6f;
        pen.Line(-side * 7f, 0f, handX, handY, 5f, Ink);
        pen.Circle(handX, handY + 1f, 3f, Ink);
        pen.Line(-side * 7f, 0f, handX, handY, 3.4f, sleeve);
        pen.Circle(handX, handY + 0.2f, 2.1f, Color.White);
        pen.Circle(handX, handY + 1.2f, 2.1f, Skin);
    }

    /// <summary>Shoulders and a belly well fed by public banquets.</summary>
    private static void DrawJacket(Pen pen, Suit kind, Color suit, Color suitDark)
    {
        for (var pass = 0; pass < 2; pass++)
        {
            var grow = pass == 0 ? Outline : 0f;
            var color = pass == 0 ? Ink : suitDark;
            pen.Circle(-5.6f, 0.4f, 4f + grow, color);
            pen.Circle(5.6f, 0.4f, 4f + grow, color);
            pen.Circle(0f, 4.4f, 9.2f + grow, color);
            pen.Rect(-7.6f - grow, 6f, 15.2f + grow * 2f, 6.4f + grow, color);
        }

        // The lit part, shifted to the top left; what stays uncovered is the shade.
        pen.Circle(-5.8f, 0f, 3.6f, suit);
        pen.Circle(4.8f, 0f, 3.6f, suit);
        pen.Circle(-0.7f, 3.8f, 8.3f, suit);
        pen.Rect(-7.4f, 6f, 13.4f, 5.4f, suit);
        if (kind == Suit.Pinstripe)
        {
            for (var x = -7f; x <= 7f; x += 2.8f)
            {
                pen.Rect(x, 0f, 0.6f, 11f, Color.White * 0.5f);
            }
        }
    }

    private static void DrawShirtFront(Pen pen, Outfit look, float turn, Color lapel)
    {
        // A square standing on its corner makes the V of the shirt.
        var x = turn * 2.2f;
        pen.Shift(x, 0f);
        pen.RotatedRect(0f, 0.8f, 7.6f, 7.6f, MathF.PI / 4f, Color.White);
        pen.Line(-5.4f, 0.4f, 0f, 6.8f, 1.5f, lapel);
        pen.Line(5.4f, 0.4f, 0f, 6.8f, 1.5f, lapel);
        pen.Shift(0f, 2.6f);
        DrawTie(pen, look.Tie);
        pen.Shift(0f, -2.6f);
        
        // Pocket square, on the side the briefcase does not cover.
        pen.RotatedRect(turn < 0f ? 6f : -6f, 2.6f, 2.2f, 2.2f, MathF.PI / 4f, Color.White);
        pen.Shift(-x, 0f);
    }

    /// <summary>The briefcase never closes: the notes inside flutter as he runs.</summary>
    private static void DrawBriefcase(Pen pen, float side, float stride)
    {
        var x = side * 13.5f;
        for (var i = -1; i <= 1; i++)
        {
            pen.RotatedRect(x + i * 3.4f, 4.6f, 4f, 6f, i * 0.3f + stride * 0.14f, new Color(62, 128, 76));
            pen.RotatedRect(x + i * 3.4f, 4.6f, 2.8f, 4.8f, i * 0.3f + stride * 0.14f, new Color(150, 212, 142));
        }

        pen.Rect(x - 7.6f, 5.2f, 15.2f, 10.4f, Ink);
        pen.Rect(x - 6.6f, 6.2f, 13.2f, 8.4f, Leather);
        pen.Rect(x - 6.6f, 6.2f, 13.2f, 1.4f, new Color(184, 122, 70));
        pen.Rect(x - 6.6f, 9.4f, 13.2f, 0.9f, new Color(92, 52, 28));
        pen.Rect(x - 1.5f, 8.4f, 3f, 3f, Gold);
        pen.Rect(x - 0.5f, 9.4f, 1f, 1f, Ink);
        pen.Rect(x - 6.6f, 12.8f, 1.8f, 1.8f, Gold);
        pen.Rect(x + 4.8f, 12.8f, 1.8f, 1.8f, Gold);
        pen.Circle(side * 12.4f, 5.2f, 3f, Ink);
        pen.Circle(side * 12.4f, 5.2f, 2.1f, Skin);
    }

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

    private static void DrawHead(Pen pen, Outfit look, float turn, float lookDown)
    {
        var x = turn * FaceTurn;

        // Ears: in side view only the far one from the nose shows.
        for (var ear = -1; ear <= 1; ear += 2)
        {
            if (turn != ear)
            {
                pen.Circle(ear * 7.8f + x * 0.3f, -8.2f, 3f, Ink);
                pen.Circle(ear * 7.8f + x * 0.3f, -8.2f, 2f, SkinShade);
            }
        }

        // Outline, hair and a face with full cheeks.
        pen.Circle(0f, -11.8f, 8f + Outline, Ink);
        pen.Circle(x * 0.4f, -7.4f, 7.2f + Outline, Ink);
        pen.Circle(0f, -11.8f, 8f, Hair);
        DrawQuiff(pen, look.Hat, turn);
        pen.Circle(x * 0.4f, -7.4f, 7.2f, SkinShade);
        pen.Circle(x * 0.5f, -8f, 7f, Skin);
        pen.Circle(x * 0.5f, -9.2f, 6.6f, Skin);

        DrawSmile(pen, x * 0.75f);

        // Half-closed eyes: he has heard that question before.
        for (var eye = -1; eye <= 1; eye += 2)
        {
            var eyeX = x * 0.15f + eye * 3f;
            pen.Circle(eyeX, -9.4f, 2.4f, Color.White);
            pen.Circle(eyeX + turn * 0.9f, -9f + lookDown * 0.5f, 1.25f, Ink);
            pen.Circle(eyeX + turn * 0.9f + 0.4f, -9.4f + lookDown * 0.5f, 0.4f, Color.White);
            pen.Rect(eyeX - 2.5f, -12f, 5f, 1.7f, Skin);
            pen.Rect(eyeX - 2.4f, -10.5f, 4.8f, 0.7f, SkinShade);
        }

        // One eyebrow flat, the other one up to something.
        var brow = x * 0.15f;
        pen.Line(brow - 5f, -12.2f, brow - 1.4f, -12f, 1.3f, Hair);
        pen.Line(brow + 1.4f, -13f, brow + 3.2f, -14f, 1.3f, Hair);
        pen.Line(brow + 3f, -14f, brow + 5.2f, -13f, 1.3f, Hair);


        DrawNose(pen, turn);
        pen.Shift(x * 0.15f, 0f);
        DrawFaceItem(pen, look.Face);
        pen.Shift(x * -0.15f, 0f);
        DrawHat(pen, look.Hat);
    }

    /// <summary>
    /// The official smile: a wide half circle, flat on top. That shape still reads as a smile when
    /// the whole head is 20 pixels tall; thin curves do not.
    /// </summary>
    private static void DrawSmile(Pen pen, float x)
    {
        const float top = -5.6f;
        var lip = new Color(112, 36, 44);
        var crease = new Color(176, 112, 82);

        // Full circles first; the skin over their upper half leaves the half circle.
        pen.Circle(x, top, 5.1f, lip);
        pen.Circle(x, top, 4.2f, new Color(176, 58, 66));
        pen.Rect(x - 5.3f, top - 5.3f, 10.6f, 4.6f, Skin);
        pen.Rect(x - 5.1f, top - 0.7f, 10.2f, 0.9f, lip);

        // Upper teeth, one of them of gold, and cheeks pushed up by the corners of the mouth.
        pen.Rect(x - 4f, top + 0.2f, 8f, 2.1f, Color.White);
        pen.Rect(x + 1.2f, top + 0.2f, 1.5f, 2.1f, Gold);
        pen.Line(x - 5f, top + 0.1f, x - 5.7f, top - 1.2f, 0.8f, crease);
        pen.Line(x + 5f, top + 0.1f, x + 5.7f, top - 1.2f, 0.8f, crease);
    }

    /// <summary>A small button from the front; in side view it sticks out of the face.</summary>
    private static void DrawNose(Pen pen, float turn)
    {
        var light = new Color(252, 212, 178);
        if (turn == 0f)
        {
            pen.Circle(0f, -7.6f, 2f, new Color(192, 124, 88));
            pen.Circle(0f, -8.1f, 1.8f, light);
            return;
        }

        var x = turn * 8.2f;
        pen.Circle(x, -7.2f, 1.8f + Outline, Ink);
        pen.Circle(x, -7.2f, 1.8f, SkinShade);
        pen.Circle(x - turn * 0.3f, -7.5f, 1.5f, light);

        // Joins the nose to the face, over the outline of the head.
        pen.Rect(MathF.Min(x, x - turn * 2.6f), -8.6f, 2.6f, 2.3f, Skin);
    }

    private static void DrawHeadFromBehind(Pen pen, Outfit look)
    {
        // White collar, neck, ears and a very well combed nape.
        pen.Rect(-4f, -3f, 8f, 3f, Color.White);
        for (var ear = -1; ear <= 1; ear += 2)
        {
            pen.Circle(ear * 8.4f, -8.4f, 3f, Ink);
            pen.Circle(ear * 8.4f, -8.4f, 2f, SkinShade);
        }

        pen.Circle(0f, -11.2f, 8.4f + Outline, Ink);
        pen.Circle(0f, -7f, 7.6f + Outline, Ink);
        pen.Circle(0f, -7f, 7.6f, SkinShade);
        pen.Circle(0f, -11.2f, 8.4f, Hair);
        pen.Rect(-6f, -7f, 12f, 3f, Hair);
        pen.Line(-3.6f, -15f, -4.6f, -7f, 0.8f, HairShine);
        pen.Line(0f, -16f, 0f, -7f, 0.8f, HairShine);
        pen.Line(3.6f, -15f, 4.6f, -7f, 0.8f, HairShine);
        DrawQuiff(pen, look.Hat, 0f);
        DrawHat(pen, look.Hat);
    }

    /// <summary>The wave of hair on top; it goes under any hat but the halo.</summary>
    private static void DrawQuiff(Pen pen, Hat hat, float turn)
    {
        if (hat is not (Hat.None or Hat.Halo))
        {
            return;
        }

        // It always rises toward where he looks.
        var way = turn < 0f ? -1f : 1f;
        for (var pass = 0; pass < 2; pass++)
        {
            var grow = pass == 0 ? Outline : 0f;
            var color = pass == 0 ? Ink : Hair;
            pen.Circle(way * -4.6f, -16.2f, 2.8f + grow, color);
            pen.Circle(way * -0.6f, -17.2f, 3.4f + grow, color);
            pen.Circle(way * 4f, -17.4f, 3.2f + grow, color);
        }

        pen.Rect(-6.6f, -17f, 13.2f, 3.4f, Hair);
        pen.Line(way * -4.8f, -16.8f, way * 0.6f, -18.6f, 1f, HairShine);
        pen.Line(way * 0.6f, -18.6f, way * 4.6f, -18.4f, 1f, HairShine);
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
                pen.Rect(-7f, -26.6f, 14f, 1.4f, Gold);
                pen.Rect(-7f, -23.4f, 14f, 1.4f, Gold);
                pen.Rect(-8.4f, -25.8f, 1.6f, 3f, Gold);
                pen.Rect(6.8f, -25.8f, 1.6f, 3f, Gold);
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
