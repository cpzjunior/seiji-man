using System;
using Microsoft.Xna.Framework;
using SeijiMan.Core.Arena;
using SeijiMan.Core.Chasers;
using SeijiMan.Core.Shop;
using SeijiMan.Rendering;

namespace SeijiMan.Scenes;

/// <summary>
/// Dim "attract mode" behind the menus: the whole game in one line. Seiji-Man crosses the screen
/// with everybody after him, and then comes back with everybody running away from him.
/// </summary>
public sealed class Backdrop
{
    // Small and at the very bottom, below the hint line every menu shows.
    private const float Speed = 90f;
    private const float Scale = 1.1f;
    private const float Opacity = 0.55f;

    /// <summary>Distance between two chasers.</summary>
    private const float Gap = 56f;

    private readonly int _width;
    private readonly int _height;
    private float _time;

    /// <summary>Creates the backdrop for a screen size.</summary>
    /// <param name="width">Virtual screen width.</param>
    /// <param name="height">Virtual screen height.</param>
    public Backdrop(int width, int height)
    {
        _width = width;
        _height = height;
    }

    /// <summary>Moves the parade.</summary>
    /// <param name="deltaSeconds">Frame duration.</param>
    public void Update(float deltaSeconds) => _time += deltaSeconds;

    /// <summary>Draws the faint floor and the parade.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="look">What Seiji-Man wears (the player's cosmetics).</param>
    public void Draw(Renderer renderer, Outfit look)
    {
        var line = renderer.Theme.Line * 0.18f;
        for (var x = 0; x < _width; x += 80)
        {
            renderer.FillRect(x, 0f, 2f, _height, line);
        }

        for (var y = 0; y < _height; y += 80)
        {
            renderer.FillRect(0f, y, _width, 2f, line);
        }

        // One crossing: from off screen to off screen, with room for the whole parade.
        var kinds = Enum.GetValues<ChaserKind>();
        var length = _width + Gap * (kinds.Length + 3);
        var distance = _time * Speed;
        var isEscaping = (int)(distance / length) % 2 == 0;
        var progress = distance % length - Gap;
        var floor = _height - 12f;
        var direction = isEscaping ? Direction.Right : Direction.Left;

        float ScreenX(float along) => isEscaping ? along : _width - along;

        if (isEscaping)
        {
            PoliticianArt.Draw(renderer, new Vector2(ScreenX(progress), floor), direction, look, _time, isMoving: true, Opacity, Scale);
        }

        for (var i = 0; i < kinds.Length; i++)
        {
            var along = progress - Gap * (isEscaping ? i + 1.4f : i);
            var state = isEscaping ? ChaserState.Chasing : ChaserState.Fleeing;
            ChaserArt.Draw(renderer, kinds[i], new Vector2(ScreenX(along), floor), direction, state, _time + i * 0.4f, calmingDown: false, Opacity, Scale);
        }

        if (!isEscaping)
        {
            var last = progress - Gap * (kinds.Length + 0.4f);
            PoliticianArt.Draw(renderer, new Vector2(ScreenX(last), floor), direction, look, _time, isMoving: true, Opacity, Scale);
        }
    }
}

/// <summary>Drawing helpers shared by every screen.</summary>
public static class ScreenDrawing
{
    /// <summary>Darkens everything drawn so far, for overlays and pause screens.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="amount">0 (no change) to 1 (black).</param>
    public static void Dim(Renderer renderer, float amount = 0.65f) =>
        renderer.FillRect(0f, 0f, renderer.Width, renderer.Height, Color.Black * amount);

    /// <summary>Screen title in the standard position.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="title">Text of the title.</param>
    /// <param name="y">Top of the title.</param>
    public static void DrawTitle(Renderer renderer, string title, float y = 60f) =>
        renderer.DrawText(renderer.TitleFont, title, new Vector2(renderer.Width / 2f, y), renderer.Theme.Text, TextAlign.Center, 0.8f);

    /// <summary>Small dim text centered near the bottom of the screen (hints, help).</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="text">Text to draw.</param>
    /// <param name="y">Top of the text.</param>
    public static void DrawFooter(Renderer renderer, string text, float y = 665f) =>
        renderer.DrawText(renderer.UiFont, text, new Vector2(renderer.Width / 2f, y), renderer.Theme.TextDim, TextAlign.Center, 0.7f);

    /// <summary>
    /// A five-pointed star made of five petals. The fonts only have Latin-1 characters, so the
    /// stars on screen are drawn, not typed.
    /// </summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="center">Center of the star.</param>
    /// <param name="radius">Distance from the center to a tip.</param>
    /// <param name="color">Fill color.</param>
    public static void DrawStar(Renderer renderer, Vector2 center, float radius, Color color)
    {
        for (var i = 0; i < 5; i++)
        {
            var angle = -MathF.PI / 2f + i * MathF.Tau / 5f;
            var direction = new Vector2(MathF.Cos(angle), MathF.Sin(angle));
            renderer.FillRotatedRect(center + direction * radius * 0.5f, new Vector2(radius, radius * 0.42f), angle, color);
        }

        renderer.FillCircle(center, radius * 0.42f, color);
    }

    /// <summary>A row of stars: earned ones in the accent color, the rest dim.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="left">Center of the first star.</param>
    /// <param name="earned">Stars earned.</param>
    /// <param name="total">Stars in the row.</param>
    /// <param name="radius">Size of each star.</param>
    /// <param name="spacing">Distance between star centers; 0 packs them close together.</param>
    public static void DrawStarRow(Renderer renderer, Vector2 left, int earned, int total, float radius, float spacing = 0f)
    {
        var step = spacing > 0f ? spacing : radius * 2.4f;
        for (var i = 0; i < total; i++)
        {
            var color = i < earned ? renderer.Theme.Accent : renderer.Theme.Line;
            DrawStar(renderer, left + new Vector2(i * step, 0f), radius, color);
        }
    }

    /// <summary>An amount of money, such as "$ 1,250", with the separators of the language.</summary>
    /// <param name="amount">The amount.</param>
    /// <param name="culture">Culture of the current language.</param>
    public static string Money(int amount, System.Globalization.CultureInfo culture) => "$ " + amount.ToString("N0", culture);

    /// <summary>A time as minutes and seconds, such as "1:05" (rounded up, like a countdown).</summary>
    /// <param name="seconds">Time in seconds.</param>
    public static string Clock(float seconds)
    {
        var whole = (int)MathF.Ceiling(MathF.Max(0f, seconds));
        return $"{whole / 60}:{(whole % 60).ToString("00", System.Globalization.CultureInfo.InvariantCulture)}";
    }

    /// <summary>A gold seal (one favor) with an amount next to it.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="right">Right edge of the text.</param>
    /// <param name="y">Top of the text.</param>
    /// <param name="amount">Number shown.</param>
    /// <param name="scale">Text size.</param>
    public static void DrawFavors(Renderer renderer, float right, float y, int amount, float scale = 0.8f)
    {
        var text = amount.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var width = renderer.MeasureWidth(renderer.UiFont, text, scale);
        renderer.DrawText(renderer.UiFont, text, new Vector2(right, y), renderer.Theme.Accent, TextAlign.Right, scale);
        var coin = new Vector2(right - width - 18f, y + renderer.UiFont.LineSpacing * scale / 2f);
        renderer.FillCircle(coin, 11f, new Color(206, 146, 40));
        renderer.FillCircle(coin, 8f, new Color(250, 204, 82));
        DrawStar(renderer, coin, 5f, new Color(176, 116, 24));
    }
}
