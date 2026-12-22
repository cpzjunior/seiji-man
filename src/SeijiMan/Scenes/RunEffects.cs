using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SeijiMan.Core.Shop;
using SeijiMan.Rendering;

namespace SeijiMan.Scenes;

/// <summary>
/// Visual feedback that is not part of the rules: particles (coins, paper, confetti),
/// floating texts ("+$300") and screen shake. When the player turns motion effects off,
/// particles and shake are skipped but floating texts stay, because they carry information.
/// </summary>
public sealed class RunEffects
{
    private const int MaxParticles = 400;

    private readonly List<Particle> _particles = new();
    private readonly List<FloatingText> _texts = new();
    private readonly Random _random = new();
    private float _shake;

    /// <summary>True to show particles and shake.</summary>
    public bool MotionEnabled { get; set; } = true;

    /// <summary>Current shake offset to add to everything drawn in the arena.</summary>
    public Vector2 ShakeOffset { get; private set; }

    /// <summary>Starts a shake (the strongest request wins).</summary>
    /// <param name="strength">Pixels of shake.</param>
    public void Shake(float strength) => _shake = MathF.Max(_shake, strength);

    /// <summary>Throws a few particles in every direction.</summary>
    /// <param name="position">Screen position.</param>
    /// <param name="color">Particle color.</param>
    /// <param name="count">How many.</param>
    /// <param name="speed">Typical speed in pixels per second.</param>
    public void Burst(Vector2 position, Color color, int count, float speed = 120f)
    {
        if (!MotionEnabled)
        {
            return;
        }

        for (var i = 0; i < count && _particles.Count < MaxParticles; i++)
        {
            var angle = (float)(_random.NextDouble() * Math.Tau);
            var velocity = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * speed * (0.4f + (float)_random.NextDouble());
            _particles.Add(new Particle(position, velocity, color, 0.5f + (float)_random.NextDouble() * 0.4f, 2.5f + (float)_random.NextDouble() * 2.5f, Trail.None, 0));
        }
    }

    /// <summary>Leaves one trail particle behind Seiji-Man, styled after his trail cosmetic.</summary>
    /// <param name="position">Screen position (his feet).</param>
    /// <param name="trail">Which trail.</param>
    public void TrailPuff(Vector2 position, Trail trail)
    {
        if (!MotionEnabled || trail == Trail.None || _particles.Count >= MaxParticles)
        {
            return;
        }

        var jitter = new Vector2((float)_random.NextDouble() * 12f - 6f, (float)_random.NextDouble() * 12f - 6f);
        var velocity = new Vector2((float)_random.NextDouble() * 24f - 12f, trail == Trail.Coins ? 0f : -22f);
        _particles.Add(new Particle(position + jitter, velocity, Color.White, 0.9f, 1f, trail, _random.Next(6)));
    }

    /// <summary>Draws one piece of a trail (also used by the shop preview).</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="trail">Which trail.</param>
    /// <param name="position">Screen position.</param>
    /// <param name="variant">Any number; gives each piece its own angle and color.</param>
    /// <param name="time">Seconds, for the fluttering.</param>
    /// <param name="scale">Size.</param>
    /// <param name="opacity">0 (invisible) to 1.</param>
    public static void DrawTrailPiece(Renderer renderer, Trail trail, Vector2 position, int variant, float time, float scale, float opacity)
    {
        var angle = variant * 1.1f + MathF.Sin(time * 5f + variant) * 0.5f;
        switch (trail)
        {
            case Trail.Papers:
                renderer.FillRotatedRect(position, new Vector2(7f, 9f) * scale, angle, new Color(244, 242, 232) * opacity);
                renderer.FillRotatedRect(position, new Vector2(4.5f, 1f) * scale, angle, new Color(130, 130, 140) * opacity);
                break;
            case Trail.Coins:
                renderer.FillCircle(position, 3.6f * scale, new Color(206, 146, 40) * opacity);
                renderer.FillCircle(position, 2.6f * scale, new Color(250, 204, 82) * opacity);
                break;
            case Trail.Confetti:
                var color = (variant % 4) switch
                {
                    0 => new Color(240, 80, 110),
                    1 => new Color(80, 200, 230),
                    2 => new Color(250, 210, 80),
                    _ => new Color(120, 220, 120),
                };
                renderer.FillRotatedRect(position, new Vector2(5f, 3f) * scale, angle, color * opacity);
                break;
            case Trail.Banknotes:
                renderer.FillRotatedRect(position, new Vector2(12f, 7f) * scale, angle, new Color(96, 170, 100) * opacity);
                renderer.FillRotatedRect(position, new Vector2(10f, 5f) * scale, angle, new Color(170, 220, 160) * opacity);
                renderer.FillCircle(position, 1.8f * scale, new Color(66, 130, 76) * opacity);
                break;
        }
    }

    /// <summary>Shows a short text that rises and fades.</summary>
    /// <param name="position">Screen position.</param>
    /// <param name="text">Already translated text.</param>
    /// <param name="color">Text color.</param>
    public void Float(Vector2 position, string text, Color color) =>
        _texts.Add(new FloatingText(position, text, color, 1.1f));

    /// <summary>Moves and ages everything.</summary>
    /// <param name="deltaSeconds">Frame duration.</param>
    public void Update(float deltaSeconds)
    {
        for (var i = _particles.Count - 1; i >= 0; i--)
        {
            var p = _particles[i];
            p.Life -= deltaSeconds;
            if (p.Life <= 0f)
            {
                _particles.RemoveAt(i);
                continue;
            }

            p.Position += p.Velocity * deltaSeconds;
            p.Velocity *= MathF.Exp(-3f * deltaSeconds);
        }

        for (var i = _texts.Count - 1; i >= 0; i--)
        {
            _texts[i].Life -= deltaSeconds;
            _texts[i].Position += new Vector2(0f, -40f * deltaSeconds);
            if (_texts[i].Life <= 0f)
            {
                _texts.RemoveAt(i);
            }
        }

        // Exponential decay: the shake fades the same way at any frame rate.
        _shake *= MathF.Exp(-10f * deltaSeconds);
        if (!MotionEnabled || _shake < 0.3f)
        {
            ShakeOffset = Vector2.Zero;
            return;
        }

        ShakeOffset = new Vector2((float)_random.NextDouble() * 2f - 1f, (float)_random.NextDouble() * 2f - 1f) * _shake;
    }

    /// <summary>Draws the particles (under the characters).</summary>
    /// <param name="renderer">Where to draw.</param>
    public void DrawParticles(Renderer renderer)
    {
        foreach (var p in _particles)
        {
            var alpha = MathF.Min(1f, p.Life * 2f);
            if (p.Trail == Trail.None)
            {
                renderer.FillCircle(p.Position, p.Size, p.Color * alpha);
            }
            else
            {
                DrawTrailPiece(renderer, p.Trail, p.Position, p.Variant, p.Life * 2f, p.Size, alpha);
            }
        }
    }

    /// <summary>Draws the floating texts (over everything in the arena).</summary>
    /// <param name="renderer">Where to draw.</param>
    public void DrawTexts(Renderer renderer)
    {
        foreach (var text in _texts)
        {
            var alpha = MathF.Min(1f, text.Life * 2f);
            renderer.DrawTextCentered(renderer.UiFont, text.Text, text.Position + new Vector2(2f, 2f), Color.Black * 0.5f * alpha, 0.8f);
            renderer.DrawTextCentered(renderer.UiFont, text.Text, text.Position, text.Color * alpha, 0.8f);
        }
    }

    private sealed class Particle
    {
        public Particle(Vector2 position, Vector2 velocity, Color color, float life, float size, Trail trail, int variant)
        {
            Position = position;
            Velocity = velocity;
            Color = color;
            Life = life;
            Size = size;
            Trail = trail;
            Variant = variant;
        }

        public Vector2 Position { get; set; }

        public Vector2 Velocity { get; set; }

        public Color Color { get; }

        public float Life { get; set; }

        public float Size { get; }

        /// <summary>The cosmetic it belongs to; None for a plain dot.</summary>
        public Trail Trail { get; }

        public int Variant { get; }
    }

    private sealed class FloatingText
    {
        public FloatingText(Vector2 position, string text, Color color, float life)
        {
            Position = position;
            Text = text;
            Color = color;
            Life = life;
        }

        public Vector2 Position { get; set; }

        public string Text { get; }

        public Color Color { get; }

        public float Life { get; set; }
    }
}
