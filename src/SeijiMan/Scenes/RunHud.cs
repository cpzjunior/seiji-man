using System;
using Microsoft.Xna.Framework;
using SeijiMan.Core;
using SeijiMan.Core.Shop;
using SeijiMan.Localization;
using SeijiMan.Rendering;

namespace SeijiMan.Scenes;

/// <summary>
/// The bar above the maze: stage name, money, coins left, evidence, time against par, lives and
/// the immunity in effect. Everything the player needs at a glance, and nothing else.
/// </summary>
public static class RunHud
{
    /// <summary>Draws the HUD.</summary>
    /// <param name="renderer">Where to draw.</param>
    /// <param name="text">Translations.</param>
    /// <param name="run">The run.</param>
    /// <param name="setup">What is being played.</param>
    /// <param name="look">What Seiji-Man wears (for the lives).</param>
    /// <param name="time">Seconds, for blinking.</param>
    /// <param name="hasPauseButton">True if the corner belongs to the pause button.</param>
    public static void Draw(Renderer renderer, Localizer text, StageRun run, RunSetup setup, Outfit look, float time, bool hasPauseButton)
    {
        var theme = renderer.Theme;
        var font = renderer.UiFont;
        renderer.FillRect(0f, 0f, renderer.Width, ArenaLayout.HudHeight, theme.Panel);
        renderer.FillRect(0f, ArenaLayout.HudHeight - 3f, renderer.Width, 3f, theme.Line);

        renderer.DrawText(font, text.Get($"stage.{setup.Stage}"), new Vector2(20f, 12f), theme.Text, TextAlign.Left, 0.7f);
        renderer.DrawText(font, text.Get(setup.IsCareer ? "hud.career" : "hud.quickPlay"), new Vector2(20f, 44f), theme.TextDim, TextAlign.Left, 0.55f);

        // Money, and under it how much of the maze is already empty.
        renderer.DrawText(font, ScreenDrawing.Money(run.Money, text.Culture), new Vector2(330f, 8f), theme.Accent, TextAlign.Left, 0.9f);
        var done = 1f - run.TaxesLeft / (float)run.TaxesTotal;
        renderer.FillRect(330f, 52f, 220f, 12f, theme.Line);
        renderer.FillRect(330f, 52f, 220f * done, 12f, theme.Good);

        DrawEvidence(renderer, text, run, time);

        // Time: it turns red once the par has passed, since the speedy star is gone.
        var overPar = run.ElapsedSeconds > run.Rules.ParSeconds;
        renderer.DrawText(font, ScreenDrawing.Clock(run.ElapsedSeconds), new Vector2(835f, 10f), overPar ? theme.Bad : theme.Text, TextAlign.Center, 0.9f);
        renderer.DrawText(font, text.Format("hud.par", ScreenDrawing.Clock(run.Rules.ParSeconds)), new Vector2(835f, 46f), theme.TextDim, TextAlign.Center, 0.5f);

        var right = hasPauseButton ? 1200f : 1260f;
        if (run.ImmunityLeft > 0f)
        {
            DrawImmunity(renderer, text, run, time, right);
        }
        else
        {
            DrawLives(renderer, text, run, look, right);
        }
    }

    /// <summary>One folder per piece of evidence: crossed out once destroyed.</summary>
    private static void DrawEvidence(Renderer renderer, Localizer text, StageRun run, float time)
    {
        var theme = renderer.Theme;
        var shredded = run.EvidenceTotal - run.Evidence.Count;

        // Few coins left and evidence still around: this is the last chance to go for it.
        var hurry = run.Evidence.Count > 0 && run.TaxesLeft <= 20 && time * 3f % 2f < 1f;
        renderer.DrawText(renderer.UiFont, text.Get("hud.evidence"), new Vector2(660f, 10f), hurry ? theme.Bad : theme.TextDim, TextAlign.Center, 0.5f);
        var left = 660f - (run.EvidenceTotal - 1) * 17f;
        for (var i = 0; i < run.EvidenceTotal; i++)
        {
            var center = new Vector2(left + i * 34f, 50f);
            PickupArt.Draw(renderer, PickupKind.Evidence, center, 0f);
            if (i < shredded)
            {
                renderer.FillRect(center.X - 14f, center.Y - 12f, 28f, 24f, theme.Panel * 0.65f);
                renderer.DrawLine(center + new Vector2(-10f, 0f), center + new Vector2(-3f, 8f), 4f, theme.Good);
                renderer.DrawLine(center + new Vector2(-4f, 8f), center + new Vector2(11f, -9f), 4f, theme.Good);
            }
        }
    }

    private static void DrawLives(Renderer renderer, Localizer text, StageRun run, Outfit look, float right)
    {
        renderer.DrawText(renderer.UiFont, text.Get("hud.lives"), new Vector2(right, 10f), renderer.Theme.TextDim, TextAlign.Right, 0.5f);
        for (var i = 0; i < run.LivesLeft; i++)
        {
            PoliticianArt.DrawPortrait(renderer, new Vector2(right - 14f - i * 30f, 52f), look, 1.15f);
        }
    }

    private static void DrawImmunity(Renderer renderer, Localizer text, StageRun run, float time, float right)
    {
        var theme = renderer.Theme;
        const float width = 290f;
        var ending = run.ImmunityLeft < 1.8f && time * 8f % 2f < 1f;
        var name = text.Get("hud.immunity");
        var scale = MathF.Min(0.6f, width / renderer.MeasureWidth(renderer.UiFont, name));
        renderer.DrawText(renderer.UiFont, name, new Vector2(right, 12f), theme.Accent, TextAlign.Right, scale);
        renderer.FillRect(right - width, 46f, width, 16f, theme.Line);
        var left = Math.Clamp(run.ImmunityLeft / run.Rules.ImmunitySeconds, 0f, 1f);
        renderer.FillRect(right - width * left, 46f, width * left, 16f, ending ? theme.Bad : theme.Accent);
    }
}
