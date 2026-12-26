using System;
using System.Linq;
using SeijiMan.Core.Stages;
using SeijiMan.Rendering;
using SeijiMan.Settings;
using SeijiMan.UI;

namespace SeijiMan.Scenes;

/// <summary>
/// Quick play: any unlocked stage with custom rules. The choices are remembered between
/// sessions. Quick play earns favors but no stars, so the career keeps its meaning.
/// </summary>
public sealed class QuickPlayScene : Scene
{
    private static readonly bool[] OnOff = { false, true };

    private readonly IScene _back;
    private readonly Menu _menu;
    private readonly MenuItem[] _rows;
    private readonly string[] _helpKeys;

    /// <summary>Builds the quick play menu.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="back">Scene to go back to.</param>
    public QuickPlayScene(GameServices services, IScene back)
        : base(services)
    {
        _back = back;
        var quick = services.Settings.QuickPlay;
        var unlocked = StageCatalog.All.Where(stage => services.Career.IsUnlocked(stage.Id)).Select(stage => stage.Id).ToArray();
        if (!unlocked.Contains(quick.Stage))
        {
            quick.Stage = StageId.CityHall;
        }

        _rows = new MenuItem[]
        {
            new ChoiceItem<StageId>(() => Text.Get("quick.stage"), unlocked, () => quick.Stage, value => Change(() => quick.Stage = value), stage => Text.Get($"stage.{stage}")),
            new ChoiceItem<GameSpeed>(() => Text.Get("quick.speed"), Enum.GetValues<GameSpeed>(), () => quick.Speed, value => Change(() => quick.Speed = value), speed => Text.Get($"speed.{speed}")),
            new ChoiceItem<ChaserLevel>(() => Text.Get("quick.chasers"), Enum.GetValues<ChaserLevel>(), () => quick.Chasers, value => Change(() => quick.Chasers = value), level => Text.Get($"chasers.{level}")),
            new ChoiceItem<ImmunityLevel>(() => Text.Get("quick.immunity"), Enum.GetValues<ImmunityLevel>(), () => quick.Immunity, value => Change(() => quick.Immunity = value), level => Text.Get($"immunity.{level}")),
            new SliderItem(() => Text.Get("quick.lives"), () => quick.Lives, value => Change(() => quick.Lives = value), 1, QuickPlaySettings.MinLives, QuickPlaySettings.MaxLives, value => value.ToString(Text.Culture)),
            new ChoiceItem<bool>(() => Text.Get("quick.bags"), OnOff, () => quick.Bags, value => Change(() => quick.Bags = value), on => Text.Get(on ? "options.on" : "options.off")),
            new ButtonItem(() => Text.Get("quick.start"), Start),
            new ButtonItem(() => Text.Get("quick.back"), GoBack),
        };
        _helpKeys = new[] { "quick.stage.help", "quick.speed.help", "quick.chasers.help", "quick.immunity.help", "quick.lives.help", "quick.bags.help", "quick.start.help", "quick.back.help" };

        _menu = new Menu { Top = 130f, Width = services.Input.UsingTouch ? TouchLayout.MenuRoom : 960f, RowHeight = 54f, TextScale = 0.85f, OnBack = GoBack };
        foreach (var row in _rows)
        {
            _menu.Add(row);
        }

        _menu.Select(_rows.Length - 2);
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        Services.Backdrop.Update(deltaSeconds);
        _menu.Update(Input, Services.Audio);
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        Services.Backdrop.Draw(renderer, Services.PlayerLook);
        ScreenDrawing.DrawTitle(renderer, Text.Get("quick.title"), 36f);
        _menu.Draw(renderer);
        renderer.DrawWrapped(renderer.UiFont, Text.Get(_helpKeys[_menu.SelectedIndex]), 640f, 580f, 1000f, renderer.Theme.TextDim, 0.68f);
        ScreenDrawing.DrawFooter(renderer, Services.Hint("menu.hint"));
    }

    /// <summary>Applies a change and saves it, so the choices survive a restart.</summary>
    private void Change(Action change)
    {
        change();
        Services.SaveSettings();
    }

    private void Start()
    {
        var quick = Services.Settings.QuickPlay;
        var stage = StageCatalog.Get(quick.Stage);
        Services.Scenes.Switch(new RunScene(Services, new RunSetup(stage.Id, quick.ToRules(stage), IsCareer: false, GameServices.NewSeed(), this)));
    }

    private void GoBack() => Services.Scenes.Switch(_back);
}
