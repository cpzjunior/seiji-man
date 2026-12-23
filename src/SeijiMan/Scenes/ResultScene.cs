using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using SeijiMan.Audio;
using SeijiMan.Core;
using SeijiMan.Core.Chasers;
using SeijiMan.Core.Events;
using SeijiMan.Core.Shop;
using SeijiMan.Core.Stages;
using SeijiMan.Rendering;
using SeijiMan.UI;

namespace SeijiMan.Scenes;

/// <summary>
/// After a run: the front page of the newspaper, the numbers, the stars (revealed one by one), the
/// favors earned and what was unlocked. The progress is recorded and saved when the screen opens.
/// </summary>
public sealed class ResultScene : Scene
{
    /// <summary>Pause between two stars appearing.</summary>
    private const float StarInterval = 0.45f;

    /// <summary>Distance between the stars, wide enough for the longest label under them.</summary>
    private const float StarSpacing = 110f;

    private readonly RunSetup _setup;
    private readonly RunResult _result;
    private readonly RunEnded _ending;
    private readonly Menu _menu;
    private readonly int _favors;
    private readonly CareerUpdate? _update;
    private float _time;
    private int _starsShown;

    /// <summary>Records the result and builds the screen.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="setup">What was played.</param>
    /// <param name="ending">How it ended.</param>
    public ResultScene(GameServices services, RunSetup setup, RunEnded ending)
        : base(services)
    {
        _setup = setup;
        _ending = ending;
        _result = ending.Result;
        _favors = Favors.ForRun(_result);
        Services.Shop.Earn(_favors);
        Services.SaveShop();
        if (setup.IsCareer)
        {
            _update = Services.Career.Record(setup.Stage, _result);
            Services.SaveCareer();
        }

        _menu = new Menu { Top = 520f, RowHeight = 46f, TextScale = 0.85f, OnBack = GoBack };
        if (NextStage() is { } next)
        {
            _menu.Add(new ButtonItem(() => Text.Format("result.next", Text.Get($"stage.{next}")), () => Services.Scenes.Switch(new StageIntroScene(Services, next, setup.ReturnTo))));
        }

        _menu.Add(new ButtonItem(() => Text.Get("result.retry"), Retry))
            .Add(new ButtonItem(() => Text.Get("result.shop"), () => Services.Scenes.Switch(new ShopScene(Services, this))))
            .Add(new ButtonItem(() => Text.Get("result.back"), GoBack));
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        _time += deltaSeconds;
        Services.Backdrop.Update(deltaSeconds);

        var due = Math.Min(_result.Stars, (int)((_time - 0.4f) / StarInterval) + 1);
        if (_time > 0.4f && due > _starsShown)
        {
            _starsShown = due;
            Services.Audio.Play(SoundCue.Star, pitch: 0.15f * _starsShown);
        }

        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer, Services.PlayerLook);
        var theme = renderer.Theme;
        var font = renderer.UiFont;

        DrawNewspaper(renderer);

        DrawStars(renderer);

        var y = 296f;
        var stats = new[]
        {
            Text.Format("result.money", ScreenDrawing.Money(_result.Money, Text.Culture)),
            _result.Fine > 0
                ? Text.Format("result.fine", _result.EvidenceTotal - _result.EvidenceShredded, ScreenDrawing.Money(_result.Fine, Text.Culture))
                : Text.Get("result.noFine"),
            Text.Format("result.time", ScreenDrawing.Clock(_result.Seconds)),
            Text.Format("result.score", _result.Score.ToString("N0", Text.Culture)),
        };
        for (var i = 0; i < stats.Length; i++)
        {
            var color = i == 1 && _result.Fine > 0 ? theme.Bad : theme.Text;
            renderer.DrawText(font, stats[i], new Vector2(640f, y), color, TextAlign.Center, 0.72f);
            y += 31f;
        }

        ScreenDrawing.DrawFavors(renderer, 690f, y + 4f, _favors, 0.75f);
        renderer.DrawText(font, "+", new Vector2(590f, y + 4f), theme.Accent, TextAlign.Center, 0.75f);
        DrawNews(renderer);

        _menu.Draw(renderer);
    }

    /// <summary>The front page: name of the paper, headline and what "really" happened.</summary>
    private void DrawNewspaper(Renderer renderer)
    {
        var ink = new Color(40, 36, 40);
        renderer.FillRect(166f, 26f, 960f, 172f, Color.Black * 0.35f);
        renderer.FillRect(160f, 20f, 960f, 172f, new Color(238, 232, 214));
        renderer.DrawText(renderer.UiFont, Text.Get("news.paper"), new Vector2(640f, 27f), ink, TextAlign.Center, 0.55f);
        renderer.FillRect(180f, 51f, 920f, 2f, ink);
        renderer.FillRect(180f, 55f, 920f, 1f, ink);

        var headline = Text.Get(_result.Cleared ? $"news.cleared.{_setup.Stage}" : $"news.arrested.{_ending.Catcher ?? ChaserKind.Investigator}");
        var scale = MathF.Min(0.56f, 900f / renderer.MeasureWidth(renderer.TitleFont, headline));
        renderer.DrawTextCentered(renderer.TitleFont, headline, new Vector2(640f, 85f), _result.Cleared ? ink : new Color(170, 30, 40), scale);
        var body = Text.Get(_result.Cleared ? $"outro.{_setup.Stage}" : $"result.arrested.{_ending.Catcher ?? ChaserKind.Investigator}");
        renderer.DrawWrapped(renderer.UiFont, body, 640f, 114f, 880f, ink, 0.6f);
    }

    /// <summary>
    /// Each star over its own label. Only the earned ones light up, one by one, so a player who
    /// misses the par time sees the gap in the middle.
    /// </summary>
    private void DrawStars(Renderer renderer)
    {
        var labels = new[] { "result.star.clear", "result.star.speedy", "result.star.clean" };
        var earned = new[] { _result.ClearStar, _result.SpeedyStar, _result.CleanRecordStar };
        var lit = 0;
        for (var i = 0; i < labels.Length; i++)
        {
            var x = 640f + (i - 1) * StarSpacing;
            var isLit = earned[i] && lit++ < _starsShown;
            ScreenDrawing.DrawStar(renderer, new Vector2(x, 232f), 20f, isLit ? renderer.Theme.Accent : renderer.Theme.Line);
            var color = earned[i] ? renderer.Theme.Accent : renderer.Theme.TextDim * 0.7f;
            renderer.DrawText(renderer.UiFont, Text.Get(labels[i]), new Vector2(x, 259f), color, TextAlign.Center, 0.42f);
        }
    }

    /// <summary>New best score and unlocked stages, if any.</summary>
    private void DrawNews(Renderer renderer)
    {
        if (_update is null)
        {
            renderer.DrawText(renderer.UiFont, Text.Get("result.quickPlayNote"), new Vector2(640f, 474f), renderer.Theme.TextDim, TextAlign.Center, 0.6f);
            return;
        }

        var news = new List<string>();
        if (_update.NewBestScore)
        {
            news.Add(Text.Get("result.newBest"));
        }

        news.AddRange(_update.Unlocked.Select(stage => Text.Format("result.unlocked", Text.Get($"stage.{stage}"))));
        if (news.Count > 0 && _time * 2f % 2f < 1.6f)
        {
            renderer.DrawText(renderer.UiFont, string.Join("  ·  ", news), new Vector2(640f, 474f), renderer.Theme.Accent, TextAlign.Center, 0.65f);
        }
    }

    /// <summary>The next career stage, if this was a career run and the next stage is open.</summary>
    private StageId? NextStage()
    {
        if (!_setup.IsCareer || !_result.Cleared || StageCatalog.Next(_setup.Stage) is not { } next)
        {
            return null;
        }

        return Services.Career.IsUnlocked(next) ? next : null;
    }

    private void Retry() => Services.Scenes.Switch(new RunScene(Services, _setup with { Seed = GameServices.NewSeed() }));

    private void GoBack() => Services.Scenes.Switch(_setup.ReturnTo);
}
