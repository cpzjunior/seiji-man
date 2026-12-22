using System;
using System.Linq;
using Microsoft.Xna.Framework;
using SeijiMan.Core.Arena;
using SeijiMan.Core.Stages;
using SeijiMan.Rendering;
using SeijiMan.UI;

namespace SeijiMan.Scenes;

/// <summary>
/// The career map: one row per stage with its stars, a panel describing the highlighted stage,
/// and the reset option. Locked stages show how many stars they need.
/// </summary>
public sealed class CareerScene : Scene
{
    private const float MenuTop = 130f;
    private const float RowHeight = 56f;

    /// <summary>Width of a stage row.</summary>
    internal const float RowWidth = 640f;

    /// <summary>Text size of a stage row.</summary>
    internal const float RowTextScale = 0.8f;
    private const float ConfirmSeconds = 3f;

    private readonly IScene _back;
    private readonly Menu _menu;
    private float _resetConfirm;

    /// <summary>Builds the stage list.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="back">Scene to go back to.</param>
    public CareerScene(GameServices services, IScene back)
        : base(services)
    {
        _back = back;
        _menu = new Menu { CenterX = 400f, Top = MenuTop, Width = RowWidth, RowHeight = RowHeight, TextScale = RowTextScale, OnBack = GoBack };

        foreach (var stage in StageCatalog.All)
        {
            var id = stage.Id;
            _menu.Add(new ButtonItem(
                () => StageName(id),
                () => Open(id),
                () => StageStatus(id),
                () => Services.Career.IsUnlocked(id)));
        }

        _menu.Add(new ButtonItem(
            () => Text.Get(_resetConfirm > 0f ? "career.resetConfirm" : "career.reset"),
            Reset));
        _menu.Add(new ButtonItem(() => Text.Get("career.back"), GoBack));

        // Start on the first stage that still has stars to win, where the player most likely wants to go.
        var index = 0;
        for (var i = 0; i < StageCatalog.All.Count; i++)
        {
            var stage = StageCatalog.All[i];
            if (Services.Career.IsUnlocked(stage.Id))
            {
                index = i;
                if (Services.Career.RecordOf(stage.Id).Stars < StageCatalog.StarsPerStage)
                {
                    break;
                }
            }
        }

        _menu.Select(index);
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        _resetConfirm = MathF.Max(0f, _resetConfirm - deltaSeconds);
        Services.Backdrop.Update(deltaSeconds);
        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer, Services.PlayerLook);
        ScreenDrawing.DrawTitle(renderer, Text.Get("career.title"), 36f);
        _menu.Draw(renderer);

        // Stars next to each stage row (drawn, because the fonts have no star character).
        for (var i = 0; i < StageCatalog.All.Count; i++)
        {
            var stage = StageCatalog.All[i];
            if (!Services.Career.IsUnlocked(stage.Id))
            {
                continue;
            }

            var y = MenuTop + i * RowHeight + (RowHeight - 8f) / 2f;
            ScreenDrawing.DrawStarRow(renderer, new Vector2(746f, y), Services.Career.RecordOf(stage.Id).Stars, StageCatalog.StarsPerStage, 11f);
        }

        DrawPanel(renderer);
        ScreenDrawing.DrawFooter(renderer, Text.Get("menu.hint"));
    }

    /// <summary>The right-hand panel: what the highlighted stage is about, and its records.</summary>
    private void DrawPanel(Renderer renderer)
    {
        var theme = renderer.Theme;
        var panel = new Rectangle(830, 130, 420, 480);
        renderer.FillRect(panel, theme.Panel * 0.85f);
        renderer.DrawRectOutline(panel, theme.Line, 2);

        var font = renderer.UiFont;
        var centerX = panel.Center.X;
        ScreenDrawing.DrawStar(renderer, new Vector2(centerX - 60f, 168f), 16f, theme.Accent);
        renderer.DrawText(font, $"{Services.Career.TotalStars}/{StageCatalog.MaxStars}", new Vector2(centerX - 36f, 152f), theme.Text, TextAlign.Left, 0.9f);

        var index = _menu.SelectedIndex;
        if (index >= StageCatalog.All.Count)
        {
            renderer.DrawWrapped(font, Text.Get(index == StageCatalog.All.Count ? "career.reset.help" : "career.help"), centerX, 230f, 380f, theme.TextDim, 0.7f);
            return;
        }

        var stage = StageCatalog.All[index];
        renderer.DrawText(font, StageName(stage.Id), new Vector2(centerX, 220f), theme.Accent, TextAlign.Center, 0.9f);
        if (!Services.Career.IsUnlocked(stage.Id))
        {
            var text = Text.Format(StarsKey("career.locked.help", stage.StarsToUnlock), stage.StarsToUnlock);
            renderer.DrawWrapped(font, text, centerX, 280f, 380f, theme.TextDim, 0.7f);
            return;
        }

        var height = renderer.DrawWrapped(font, Text.Get($"stage.{stage.Id}.description"), centerX, 270f, 380f, theme.Text, 0.68f);
        var record = Services.Career.RecordOf(stage.Id);
        var y = 290f + height;
        renderer.DrawText(font, Text.Format("career.evidence", stage.CreateMap().CellsOf(Spawn.Evidence).Count()), new Vector2(centerX, y), theme.TextDim, TextAlign.Center, 0.6f);
        renderer.DrawText(font, Text.Format("career.par", ScreenDrawing.Clock(stage.Rules.ParSeconds)), new Vector2(centerX, y + 30f), theme.TextDim, TextAlign.Center, 0.6f);
        if (record.Attempts > 0)
        {
            renderer.DrawText(font, Text.Format("career.best", record.BestScore), new Vector2(centerX, y + 70f), theme.Text, TextAlign.Center, 0.62f);
            var best = record.BestSeconds > 0f ? ScreenDrawing.Clock(record.BestSeconds) : "-";
            renderer.DrawText(font, Text.Format("career.bestTime", best), new Vector2(centerX, y + 100f), theme.Text, TextAlign.Center, 0.62f);
        }
    }

    /// <summary>Name of a stage. Locked stages show theirs too, so the player knows what comes next.</summary>
    private string StageName(StageId id) => Text.Get($"stage.{id}");

    /// <summary>Right-hand text of a stage row: the stars it needs, if locked.</summary>
    private string? StageStatus(StageId id)
    {
        var needed = StageCatalog.Get(id).StarsToUnlock;
        return Services.Career.IsUnlocked(id) ? null : Text.Format(StarsKey("career.needs", needed), needed);
    }

    /// <summary>
    /// Key of a text with a number of stars. "1 star" is a text of its own (<c>.one</c>): all
    /// five languages change the noun, and some change the rest of the sentence too.
    /// </summary>
    /// <param name="key">Key of the plural text.</param>
    /// <param name="stars">How many stars.</param>
    internal static string StarsKey(string key, int stars) => stars == 1 ? key + ".one" : key;

    /// <summary>Opens a stage: its intro page first, then the run.</summary>
    private void Open(StageId id) => Services.Scenes.Switch(new StageIntroScene(Services, id, this));

    /// <summary>First press asks for confirmation; the second, within a few seconds, erases the career.</summary>
    private void Reset()
    {
        if (_resetConfirm <= 0f)
        {
            _resetConfirm = ConfirmSeconds;
            return;
        }

        _resetConfirm = 0f;
        Services.ResetCareer();
        Services.Scenes.Switch(new CareerScene(Services, _back));
    }

    private void GoBack() => Services.Scenes.Switch(_back);
}
