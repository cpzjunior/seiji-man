using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using SeijiMan.Audio;
using SeijiMan.Core;
using SeijiMan.Core.Chasers;
using SeijiMan.Core.Events;
using SeijiMan.Core.Shop;
using SeijiMan.Core.Stages;
using SeijiMan.Input;
using SeijiMan.Localization;
using SeijiMan.Rendering;
using SeijiMan.Scenes;
using SeijiMan.Settings;
using Xunit;

namespace SeijiMan.Tests;

public class EventBusTests
{
    private sealed record Ping(int Value);

    [Fact]
    public void Subscribers_receive_events_until_disposed()
    {
        var bus = new EventBus();
        var received = new List<int>();
        var subscription = bus.Subscribe<Ping>(ping => received.Add(ping.Value));

        bus.Publish(new Ping(1));
        subscription.Dispose();
        bus.Publish(new Ping(2));

        Assert.Equal(new[] { 1 }, received);
    }

    [Fact]
    public void Publishing_without_subscribers_is_a_no_op()
    {
        new EventBus().Publish(new Ping(1));
    }
}

public class LocalizationTests
{
    private static string LangFile(string code) => Path.Combine(AppContext.BaseDirectory, "Lang", $"{code}.json");

    private static IReadOnlyDictionary<string, string> Table(string code)
    {
        using var stream = File.OpenRead(LangFile(code));
        return Localizer.ParseTable(stream);
    }

    private static Localizer LoadLocalizer(string code) =>
        Localizer.Load(language => File.OpenRead(LangFile(language)), code);

    /// <summary>The sprite fonts contain Basic Latin and Latin-1 only (see Content/Fonts/*.spritefont).</summary>
    private static bool IsSupportedByFont(char character) =>
        character is >= ' ' and <= '~' or >= '\u00A0' and <= '\u00FF';

    [Fact]
    public void Every_language_has_exactly_the_same_keys_as_english()
    {
        var englishKeys = Table(LanguageCatalog.English.Code).Keys.OrderBy(k => k).ToArray();

        foreach (var language in LanguageCatalog.All)
        {
            Assert.Equal(englishKeys, Table(language.Code).Keys.OrderBy(k => k).ToArray());
        }
    }

    [Fact]
    public void Placeholders_match_in_every_language()
    {
        var english = Table(LanguageCatalog.English.Code);
        foreach (var language in LanguageCatalog.All)
        {
            var table = Table(language.Code);
            foreach (var (key, text) in english)
            {
                Assert.True(Placeholders(text) == Placeholders(table[key]), $"{language.Code}: '{key}' has different placeholders.");
            }
        }
    }

    [Fact]
    public void Every_key_built_from_game_data_exists()
    {
        // Many keys are built at runtime from enum names (e.g. $"stage.{stage}"), so a typo or
        // a new enum value would only show up as [missing.key] on screen. This test lists them all.
        var keys = new List<string>();
        foreach (var stage in Enum.GetValues<StageId>())
        {
            keys.AddRange(new[] { $"stage.{stage}", $"stage.{stage}.description", $"stage.{stage}.help", $"intro.{stage}", $"outro.{stage}", $"news.cleared.{stage}" });
        }

        keys.AddRange(Enum.GetValues<PickupKind>().SelectMany(kind => new[] { $"pickup.{kind}", $"pickup.{kind}.help" }));
        keys.AddRange(Enum.GetValues<ChaserKind>().SelectMany(kind => new[] { $"news.arrested.{kind}", $"result.arrested.{kind}" }));
        keys.AddRange(Enum.GetValues<ChaserKind>().Where(kind => ChaserCatalog.Get(kind).CanBeTransferred).Select(kind => $"run.transferred.{kind}"));
        keys.AddRange(Enum.GetValues<GameSpeed>().Select(speed => $"speed.{speed}"));
        keys.AddRange(Enum.GetValues<ChaserLevel>().Select(level => $"chasers.{level}"));
        keys.AddRange(Enum.GetValues<ImmunityLevel>().Select(level => $"immunity.{level}"));
        keys.AddRange(Enum.GetValues<ThemeId>().Select(theme => $"theme.{theme}"));
        keys.AddRange(Enum.GetValues<ControlScheme>().SelectMany(scheme => new[] { ControlSchemes.NameKey(scheme), ControlSchemes.HelpKey(scheme) }));
        keys.AddRange(Enum.GetValues<ShopCategory>().Select(category => $"shelf.{category}"));
        keys.AddRange(ShopCatalog.All.Select(item => $"item.{item.Id}"));
        keys.AddRange(new[] { "capture.screenshotSaved", "capture.recordingStarted", "capture.videoSaved", "capture.ffmpegMissing", "capture.failed" });
        keys.AddRange(new[] { "career.needs.one", "career.locked.help.one" });

        var table = Table(LanguageCatalog.English.Code);
        var missing = keys.Where(key => !table.ContainsKey(key)).ToArray();

        Assert.True(missing.Length == 0, "Missing keys: " + string.Join(", ", missing));
    }

    [Fact]
    public void Every_displayed_text_fits_the_font_character_set()
    {
        var texts = LanguageCatalog.All.SelectMany(language => Table(language.Code).Values)
            .Concat(LanguageCatalog.All.Select(language => language.NativeName))
            .Append(GameInfo.Title);

        foreach (var text in texts)
        {
            var unsupported = text.Where(c => !IsSupportedByFont(c)).ToArray();
            Assert.True(unsupported.Length == 0, $"'{text}' has unsupported characters: {new string(unsupported)}");
        }
    }

    [Fact]
    public void Translates_and_switches_language_at_runtime()
    {
        var localizer = LoadLocalizer("en");
        Assert.Equal("Quick play", localizer.Get("menu.quickPlay"));

        localizer.SetLanguage("pt-BR");

        Assert.Equal("Jogo rápido", localizer.Get("menu.quickPlay"));
        Assert.Equal("Dinheiro: $ 10", localizer.Format("result.money", "$ 10"));
        Assert.Equal("Elige tu idioma", localizer.GetIn("es", "language.choose"));
    }

    [Fact]
    public void Unknown_key_is_shown_in_brackets()
    {
        Assert.Equal("[nope]", LoadLocalizer("en").Get("nope"));
    }

    [Fact]
    public void Unknown_language_falls_back_to_english()
    {
        Assert.Equal(LanguageCatalog.English, LoadLocalizer("xx").Current);
    }

    [Fact]
    public void Stage_help_and_goal_fit_their_panel_in_every_language()
    {
        foreach (var language in LanguageCatalog.All)
        {
            var text = LoadLocalizer(language.Code);
            foreach (var stage in StageCatalog.All)
            {
                var goal = text.Format("intro.goal", ScreenDrawing.Clock(stage.Rules.ParSeconds), 4);
                var helpLines = Lines(text.Get($"stage.{stage.Id}.help"), StageIntroScene.HelpWidth, StageIntroScene.HelpScale);
                var goalLines = Lines(goal, StageIntroScene.HelpWidth, StageIntroScene.GoalScale);

                var bottom = StageIntroScene.PanelBottom(helpLines, goalLines, UiLineSpacing);

                Assert.True(bottom <= StageIntroScene.PanelBottomLimit, $"{language.Code}: the help of {stage.Id} is too long ({helpLines} lines).");
            }
        }
    }

    [Fact]
    public void Stage_names_do_not_touch_the_stars_they_need_in_any_language()
    {
        // The menu leaves 24 pixels on each side of a row; the two texts need a gap between them.
        const float room = CareerScene.RowWidth - 2f * 24f - 24f;
        const float touchRoom = CareerScene.TouchRowWidth - 2f * 24f - 70f;
        foreach (var language in LanguageCatalog.All)
        {
            var text = LoadLocalizer(language.Code);
            foreach (var stage in StageCatalog.All.Where(stage => stage.StarsToUnlock > 0))
            {
                var characters = text.Get($"stage.{stage.Id}").Length + text.Format(CareerScene.StarsKey("career.needs", stage.StarsToUnlock), stage.StarsToUnlock).Length;

                Assert.True(characters * UiCharacterWidth * CareerScene.RowTextScale <= room, $"{language.Code}: the row of {stage.Id} is too long.");
                Assert.True(Table(language.Code)[$"stage.{stage.Id}"].Length * UiCharacterWidth * CareerScene.TouchRowTextScale <= touchRoom, $"{language.Code}: the narrow row of {stage.Id} is too long.");
            }
        }
    }

    [Fact]
    public void One_star_is_singular()
    {
        var text = LoadLocalizer("pt-BR");

        Assert.Equal("Exige 1 estrela", text.Format(CareerScene.StarsKey("career.needs", 1), 1));
        Assert.Equal("Exige 3 estrelas", text.Format(CareerScene.StarsKey("career.needs", 3), 3));
    }

    [Fact]
    public void The_front_page_fits_the_newspaper_in_every_language()
    {
        // The text of the paper is 880 pixels wide and has room for three lines under the headline.
        foreach (var language in LanguageCatalog.All)
        {
            foreach (var (key, text) in Table(language.Code).Where(pair => pair.Key.StartsWith("outro.") || pair.Key.StartsWith("result.arrested.")))
            {
                Assert.True(Lines(text, 880f, 0.6f) <= 3, $"{language.Code}: '{key}' is too long.");
            }
        }
    }

    /// <summary>Width of every character of the UI font at scale 1: Anonymous Pro is monospaced.</summary>
    private const float UiCharacterWidth = 20f;

    /// <summary>Height of a line of the UI font at scale 1.</summary>
    private const float UiLineSpacing = 37f;

    private static int Lines(string text, float width, float scale) =>
        Renderer.WrapLines(text, width, line => line.Length * UiCharacterWidth * scale).Count;

    private static string Placeholders(string text) =>
        string.Join(",", Regex.Matches(text, @"\{\d+\}").Select(match => match.Value).OrderBy(value => value));
}

public class JsonFileStoreTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "seiji-tests-" + Guid.NewGuid());

    private string FilePath(string name) => Path.Combine(_directory, name);

    private FileSaves Storage() => new(new SaveFolder(_directory, IsTemporary: false));

    private JsonFileStore<GameSettings> SettingsStore() =>
        new(Storage(), "settings.json", settings => settings.Sanitize(LanguageCatalog.Codes));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void Missing_file_returns_defaults_without_language()
    {
        var settings = SettingsStore().Load();

        Assert.Null(settings.Language);
        Assert.Equal(80, settings.MasterVolume);
        Assert.Equal(ControlScheme.Keyboard, settings.Control);
    }

    [Fact]
    public void Settings_round_trip()
    {
        var store = SettingsStore();
        var original = new GameSettings
        {
            Language = "de",
            MasterVolume = 30,
            MusicVolume = 10,
            Control = ControlScheme.Gamepad,
            Theme = ThemeId.Paper,
            VisualEffects = false,
        };
        original.QuickPlay.Lives = 5;
        original.QuickPlay.Immunity = ImmunityLevel.Long;
        original.QuickPlay.Stage = StageId.Customs;
        store.Save(original);

        var loaded = store.Load();

        Assert.Equal("de", loaded.Language);
        Assert.Equal(30, loaded.MasterVolume);
        Assert.Equal(10, loaded.MusicVolume);
        Assert.Equal(ControlScheme.Gamepad, loaded.Control);
        Assert.Equal(ThemeId.Paper, loaded.Theme);
        Assert.False(loaded.VisualEffects);
        Assert.Equal(5, loaded.QuickPlay.Lives);
        Assert.Equal(ImmunityLevel.Long, loaded.QuickPlay.Immunity);
        Assert.Equal(StageId.Customs, loaded.QuickPlay.Stage);
    }

    [Fact]
    public void Corrupted_file_falls_back_to_defaults()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(FilePath("settings.json"), "{ not json");

        Assert.Equal(80, SettingsStore().Load().SfxVolume);
    }

    [Fact]
    public void Out_of_range_values_are_sanitized()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(
            FilePath("settings.json"),
            """{ "Language": "klingon", "MasterVolume": 400, "SfxVolume": -3, "QuickPlay": { "Lives": 99 } }""");

        var settings = SettingsStore().Load();

        Assert.Null(settings.Language);
        Assert.Equal(100, settings.MasterVolume);
        Assert.Equal(0, settings.SfxVolume);
        Assert.Equal(QuickPlaySettings.MaxLives, settings.QuickPlay.Lives);
    }

    [Fact]
    public void Career_and_shop_round_trip()
    {
        var careerStore = new JsonFileStore<CareerProgress>(Storage(), "career.json", career => career.Sanitize());
        var career = new CareerProgress();
        career.Record(StageId.CityHall, new RunResult(EndCause.Cleared, 2000, 170, 170, 0, 2, 50f, 75f, 3));
        career.SeenIntros.Add(StageId.CityHall);
        careerStore.Save(career);

        var shopStore = new JsonFileStore<ShopProgress>(Storage(), "shop.json", shop => shop.Sanitize());
        var shop = new ShopProgress();
        shop.Earn(400);
        shop.Buy(ShopCatalog.Find("Suit.Cream")!);
        shopStore.Save(shop);

        var loadedCareer = careerStore.Load();
        var loadedShop = shopStore.Load();

        Assert.Equal(2, loadedCareer.RecordOf(StageId.CityHall).Stars);
        Assert.Equal(new[] { StageId.CityHall }, loadedCareer.SeenIntros);
        Assert.Equal(250, loadedShop.Favors);
        Assert.Equal(Suit.Cream, loadedShop.Look.Suit);
    }
}

public class SaveFolderTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "seiji-man-folders-" + Guid.NewGuid());

    private string Place(string name) => Path.Combine(_root, name);

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }

    [Fact]
    public void The_first_place_that_works_is_used_and_nothing_is_left_behind()
    {
        var folder = SaveFolder.Choose(new[] { () => Place("first"), () => Place("second") }, Place("temporary"));

        Assert.Equal(new SaveFolder(Path.Combine(Place("first"), SaveFolder.FolderName), IsTemporary: false), folder);
        Assert.Empty(Directory.GetFileSystemEntries(folder.FullPath));
        Assert.False(Directory.Exists(Place("second")));
    }

    [Fact]
    public void Empty_failing_and_unusable_places_are_skipped()
    {
        Directory.CreateDirectory(_root);
        File.WriteAllText(Place("file"), "a file cannot hold a folder");

        var folder = SaveFolder.Choose(
            new Func<string>[]
            {
                () => string.Empty,
                () => throw new UnauthorizedAccessException(),
                () => throw new IOException(),
                () => Place("file"),
                () => Place("home"),
            },
            Place("temporary"));

        Assert.False(folder.IsTemporary);
        Assert.StartsWith(Place("home"), folder.FullPath, StringComparison.Ordinal);
    }

    [Fact]
    public void Without_any_place_saves_are_temporary_but_still_work()
    {
        var folder = SaveFolder.Choose(new[] { () => string.Empty }, Place("temporary"));
        var store = new JsonFileStore<GameSettings>(new FileSaves(folder), "settings.json");

        store.Save(new GameSettings { MusicVolume = 10 });

        Assert.True(folder.IsTemporary);
        Assert.Equal(10, store.Load().MusicVolume);
    }
}

public class ToneGeneratorTests
{
    [Fact]
    public void Generates_16_bit_mono_pcm_of_the_requested_length()
    {
        var buffer = ToneGenerator.Generate(440f, 440f, 0.1f);

        Assert.Equal((int)(ToneGenerator.SampleRate * 0.1f) * 2, buffer.Length);
    }

    [Fact]
    public void Samples_stay_within_the_requested_amplitude()
    {
        var buffer = ToneGenerator.Generate(300f, 900f, 0.2f, Waveform.Triangle, amplitude: 0.5f);

        for (var i = 0; i < buffer.Length; i += 2)
        {
            var sample = (short)(buffer[i] | (buffer[i + 1] << 8));
            Assert.InRange(Math.Abs((int)sample), 0, (int)(short.MaxValue * 0.5f) + 1);
        }
    }
}
