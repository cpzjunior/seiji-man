using System;
using System.Linq;
using Microsoft.Xna.Framework;
using SeijiMan.Core.Arena;
using SeijiMan.Core.Stages;
using SeijiMan.Input;
using SeijiMan.Rendering;
using SeijiMan.UI;

namespace SeijiMan.Scenes;

/// <summary>
/// The page of the plot before a stage: what is happening, what is new in this stage and
/// how to play. The text appears letter by letter; any key shows it all at once.
/// </summary>
public sealed class StageIntroScene : Scene
{
    /// <summary>Letters per second of the typewriter effect.</summary>
    private const float LettersPerSecond = 70f;

    /// <summary>Top of the help panel, below the longest intro text in any language.</summary>
    private const float PanelTop = 316f;

    /// <summary>Lowest the help panel may reach: the legend of items starts right below.</summary>
    internal const float PanelBottomLimit = 462f;

    /// <summary>Space between the edge of the help panel and its text.</summary>
    private const float PanelPadding = 10f;

    /// <summary>Width of the lines in the help panel.</summary>
    internal const float HelpWidth = 940f;

    /// <summary>Text size of the help.</summary>
    internal const float HelpScale = 0.64f;

    /// <summary>Text size of the goal line under the help.</summary>
    internal const float GoalScale = 0.56f;

    private readonly StageId _stage;
    private readonly IScene _back;
    private readonly Menu _menu;
    private readonly string _introKey;
    private float _letters;

    /// <summary>Prepares the page.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="stage">Stage about to be played.</param>
    /// <param name="back">Scene to go back to.</param>
    public StageIntroScene(GameServices services, StageId stage, IScene back)
        : base(services)
    {
        _stage = stage;
        _back = back;
        _introKey = $"intro.{stage}";
        _menu = new Menu { Top = 562f, RowHeight = 46f, OnBack = GoBack }
            .Add(new ButtonItem(() => Text.Get("intro.start"), Start))
            .Add(new ButtonItem(() => Text.Get("intro.back"), GoBack));

        // Seen before: no need to wait for the typewriter again.
        if (Services.Career.SeenIntros.Contains(stage))
        {
            _letters = float.MaxValue;
        }
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        Services.Backdrop.Update(deltaSeconds);
        var length = Text.Get(_introKey).Length;
        if (_letters < length)
        {
            _letters += deltaSeconds * LettersPerSecond;
            if (Input.Confirm || Input.LeftClicked)
            {
                // The first press finishes the text; the next ones go to the menu.
                _letters = length;
            }

            return;
        }

        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer, Services.PlayerLook);
        var theme = renderer.Theme;
        var definition = StageCatalog.Get(_stage);
        var index = 1 + StageCatalog.All.IndexOfStage(_stage);

        renderer.DrawText(renderer.UiFont, Text.Format("intro.chapter", index), new Vector2(640f, 40f), theme.TextDim, TextAlign.Center, 0.8f);
        ScreenDrawing.DrawTitle(renderer, Text.Get($"stage.{_stage}"), 80f);

        var intro = Text.Get(_introKey);
        var shown = intro[..(int)Math.Clamp(_letters, 0f, intro.Length)];
        renderer.DrawWrapped(renderer.UiFont, shown, 640f, 160f, 980f, theme.Text, 0.78f);

        if (_letters >= intro.Length)
        {
            var help = Text.Get($"stage.{_stage}.help");
            var goal = Text.Format("intro.goal", ScreenDrawing.Clock(definition.Rules.ParSeconds), definition.CreateMap().CellsOf(Spawn.Evidence).Count());

            // Languages need different numbers of lines, so the goal follows the help and the
            // panel is as tall as both.
            var lineSpacing = renderer.UiFont.LineSpacing;
            var helpLines = Renderer.WrapLines(renderer.UiFont, help, HelpWidth, HelpScale).Count;
            var goalLines = Renderer.WrapLines(renderer.UiFont, goal, HelpWidth, GoalScale).Count;
            renderer.FillRect(150f, PanelTop, 980f, PanelHeight(helpLines, goalLines, lineSpacing), theme.Panel * 0.85f);
            var helpHeight = renderer.DrawWrapped(renderer.UiFont, help, 640f, PanelTop + PanelPadding, HelpWidth, theme.Accent, HelpScale);
            renderer.DrawWrapped(renderer.UiFont, goal, 640f, PanelTop + PanelPadding + helpHeight, HelpWidth, theme.TextDim, GoalScale);
            DrawItemLegend(renderer);
            _menu.Draw(renderer);
        }

        ScreenDrawing.DrawFooter(renderer, Text.Get(ControlSchemes.HelpKey(Services.Settings.Control)));
    }

    /// <summary>Bottom edge of the help panel for a number of text lines (the tests check every language).</summary>
    /// <param name="helpLines">Lines of the help.</param>
    /// <param name="goalLines">Lines of the goal.</param>
    /// <param name="lineSpacing">Height of a line at scale 1.</param>
    internal static float PanelBottom(int helpLines, int goalLines, float lineSpacing) =>
        PanelTop + PanelHeight(helpLines, goalLines, lineSpacing);

    private static float PanelHeight(int helpLines, int goalLines, float lineSpacing) =>
        PanelPadding * 2f + (helpLines * HelpScale + goalLines * GoalScale) * lineSpacing;

    /// <summary>The four things lying in the corridors, each with its icon and what it does.</summary>
    private void DrawItemLegend(Renderer renderer)
    {
        // With a finger, the buttons of the menu stand at both ends of the legend.
        var columnWidth = Input.UsingTouch ? 222f : 245f;
        var kinds = Enum.GetValues<PickupKind>();
        var left = 640f - columnWidth * kinds.Length / 2f;
        for (var i = 0; i < kinds.Length; i++)
        {
            var x = left + i * columnWidth;
            PickupArt.Draw(renderer, kinds[i], new Vector2(x + 22f, 494f), 0f, 1.3f);
            renderer.DrawText(renderer.UiFont, Text.Get($"pickup.{kinds[i]}"), new Vector2(x + 46f, 470f), renderer.Theme.Text, TextAlign.Left, 0.5f);
            renderer.DrawWrapped(renderer.UiFont, Text.Get($"pickup.{kinds[i]}.help"), x + 46f + (columnWidth - 55f) / 2f, 492f, columnWidth - 55f, renderer.Theme.TextDim, 0.42f);
        }
    }

    private void Start()
    {
        if (!Services.Career.SeenIntros.Contains(_stage))
        {
            Services.Career.SeenIntros.Add(_stage);
            Services.SaveCareer();
        }

        var definition = StageCatalog.Get(_stage);
        Services.Scenes.Switch(new RunScene(Services, new RunSetup(_stage, definition.Rules, IsCareer: true, GameServices.NewSeed(), _back)));
    }

    private void GoBack() => Services.Scenes.Switch(_back);
}

/// <summary>Small lookups over the stage list.</summary>
public static class StageListExtensions
{
    /// <summary>Position of a stage in the career (0 for the first).</summary>
    /// <param name="stages">The stage list.</param>
    /// <param name="id">The stage to find.</param>
    public static int IndexOfStage(this System.Collections.Generic.IReadOnlyList<StageDefinition> stages, StageId id)
    {
        for (var i = 0; i < stages.Count; i++)
        {
            if (stages[i].Id == id)
            {
                return i;
            }
        }

        return -1;
    }
}
