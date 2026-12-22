using System;
using Microsoft.Xna.Framework;

namespace SeijiMan.Rendering;

/// <summary>Things lying in the corridors, as the player learns about them on the intro page.</summary>
public enum PickupKind
{
    /// <summary>A tax coin.</summary>
    Tax,

    /// <summary>A bag of money.</summary>
    Bag,

    /// <summary>The Parliamentary Immunity decree.</summary>
    Immunity,

    /// <summary>A folder with evidence.</summary>
    Evidence,
}

/// <summary>Draws the pickups, in the maze and in the legend.</summary>
public static class PickupArt
{
    private static readonly Color Gold = new(250, 204, 82);

    /// <summary>Draws a pickup.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="kind">Which one.</param>
    /// <param name="center">Center, on the virtual screen.</param>
    /// <param name="time">Seconds, for the animation; 0 keeps it still.</param>
    /// <param name="scale">Size; 1 in the maze.</param>
    public static void Draw(Renderer renderer, PickupKind kind, Vector2 center, float time, float scale = 1f)
    {
        var pen = new Pen(renderer, center, scale, 1f);
        switch (kind)
        {
            case PickupKind.Tax:
                pen.Circle(0f, 1f, 5f, Color.Black * 0.3f);
                pen.Circle(0f, 0f, 5f, new Color(206, 146, 40));
                pen.Circle(0f, 0f, 3.8f, Gold);
                pen.Rect(-0.7f, -2.2f, 1.4f, 4.4f, new Color(176, 116, 24));
                break;
            case PickupKind.Bag:
                pen.Shift(0f, MathF.Sin(time * 5f) * 1.5f);
                pen.Circle(0f, 5f, 10.5f, new Color(112, 78, 44));
                pen.Circle(0f, 4f, 9.5f, new Color(176, 128, 74));
                pen.Rect(-4f, -9f, 8f, 5f, new Color(176, 128, 74));
                pen.Rect(-5f, -5.5f, 10f, 2f, new Color(214, 60, 50));
                pen.Rect(-0.9f, -1f, 1.8f, 11f, new Color(60, 110, 60));
                pen.Rect(-3.4f, 0.4f, 6.8f, 1.7f, new Color(60, 110, 60));
                pen.Rect(-3.4f, 3.7f, 6.8f, 1.7f, new Color(60, 110, 60));
                pen.Rect(-3.4f, 7f, 6.8f, 1.7f, new Color(60, 110, 60));
                pen.Rect(-3.4f, 0.4f, 1.7f, 4f, new Color(60, 110, 60));
                pen.Rect(1.7f, 4.4f, 1.7f, 4f, new Color(60, 110, 60));
                break;
            case PickupKind.Immunity:
                pen.Circle(0f, 0f, 15f + MathF.Sin(time * 4f) * 2f, Gold * 0.22f);
                pen.Rect(-8f, -10f, 16f, 20f, new Color(196, 180, 130));
                pen.Rect(-7f, -9f, 14f, 18f, new Color(255, 250, 230));
                pen.Rect(-5f, -6.5f, 10f, 1.4f, new Color(120, 110, 100));
                pen.Rect(-5f, -3.5f, 10f, 1.4f, new Color(120, 110, 100));
                pen.Rect(-5f, -0.5f, 6f, 1.4f, new Color(120, 110, 100));
                pen.RotatedRect(1.6f, 9f, 2.4f, 6f, 0.3f, new Color(200, 40, 50));
                pen.RotatedRect(4.4f, 9f, 2.4f, 6f, -0.3f, new Color(200, 40, 50));
                pen.Circle(3f, 5f, 4f, Gold);
                pen.Circle(3f, 5f, 2.4f, new Color(224, 164, 36));
                break;
            default:
                pen.Rect(-10f, -9f, 9f, 4f, new Color(206, 160, 84));
                pen.Rect(-10f, -6.5f, 20f, 15f, new Color(206, 160, 84));
                pen.Rect(-7f, -8.5f, 15f, 5f, Color.White);
                pen.Rect(-10f, -4.5f, 20f, 13f, new Color(228, 184, 106));
                pen.RotatedRect(0f, 2f, 16f, 4.6f, -0.2f, new Color(200, 44, 48));
                pen.RotatedRect(0f, 2f, 13f, 1.2f, -0.2f, Color.White);
                break;
        }
    }
}
