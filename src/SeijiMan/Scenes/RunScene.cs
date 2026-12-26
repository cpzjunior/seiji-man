using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SeijiMan.Audio;
using SeijiMan.Core;
using SeijiMan.Core.Arena;
using SeijiMan.Core.Chasers;
using SeijiMan.Core.Controllers;
using SeijiMan.Core.Events;
using SeijiMan.Core.Shop;
using SeijiMan.Core.Stages;
using SeijiMan.Input;
using SeijiMan.Rendering;
using SeijiMan.Settings;
using SeijiMan.UI;

namespace SeijiMan.Scenes;

/// <summary>What to play and where to go afterwards.</summary>
/// <param name="Stage">Stage (maze and look).</param>
/// <param name="Rules">Rules (the stage's own, or changed by quick play).</param>
/// <param name="IsCareer">True for career runs: only these record stars.</param>
/// <param name="Seed">Seed of the run.</param>
/// <param name="ReturnTo">Scene the result screen goes back to.</param>
public sealed record RunSetup(StageId Stage, RunRules Rules, bool IsCareer, int Seed, IScene ReturnTo);

/// <summary>
/// Hosts one <see cref="StageRun"/>: feeds it the controller's commands, listens to its events for
/// sound and visual feedback, and draws it. The rules live in Core, not here.
/// </summary>
public sealed class RunScene : Scene
{
    private const float EndDelaySeconds = 1.8f;
    private const float BannerSeconds = 2f;
    private const float TrailPuffSeconds = 0.09f;

    /// <summary>How dark the maze is outside the light, from 0 to 1.</summary>
    private const float Darkness = 0.93f;

    /// <summary>Radius of the glow around whoever carries a flashlight.</summary>
    private const float CarrierGlow = 52f;

    /// <summary>How fast a flashlight swings toward where its owner goes, in radians per second.</summary>
    private const float FlashlightTurnSpeed = 7f;

    private static readonly Color MoneyColor = new(255, 222, 110);

    private readonly RunSetup _setup;
    private readonly EventBus _events = new();
    private readonly StageRun _run;
    private readonly Menu _pauseMenu;
    private readonly RunEffects _effects = new();
    private readonly List<IDisposable> _subscriptions = new();
    private readonly float[] _flashlightAngles;
    private readonly List<LightSpot> _lights = new();
    private readonly List<LightRay> _rays = new();
    private readonly List<VertexPositionColor> _beams = new();

    private IPlayerController _controller = null!;
    private bool _paused;
    private float _time;
    private float _endTimer;
    private float _trailTimer;
    private string? _banner;
    private Color _bannerColor;
    private float _bannerTimer;
    private float _evidenceHintTimer;
    private RunEnded? _ending;

    /// <summary>Creates the run described by the setup.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="setup">What to play.</param>
    public RunScene(GameServices services, RunSetup setup)
        : base(services)
    {
        _setup = setup;
        _run = new StageRun(StageCatalog.Get(setup.Stage).CreateMap(), setup.Rules, _events, setup.Seed);
        _flashlightAngles = new float[_run.Chasers.Count];
        for (var i = 0; i < _flashlightAngles.Length; i++)
        {
            _flashlightAngles[i] = AngleOf(_run.Chasers[i]);
        }

        _pauseMenu = new Menu { Top = 300f, OnBack = Resume }
            .Add(new ButtonItem(() => Text.Get("pause.resume"), Resume))
            .Add(new ButtonItem(() => Text.Get("pause.restart"), Restart))
            .Add(new ButtonItem(() => Text.Get("pause.options"), () => Services.Scenes.Switch(new OptionsScene(Services, this))))
            .Add(new ButtonItem(() => Text.Get("pause.quit"), () => Services.Scenes.Switch(_setup.ReturnTo)));
    }

    /// <inheritdoc />
    public override bool PlaysMenuMusic => _paused;

    /// <inheritdoc />
    public override void Enter()
    {
        // Re-read on every entry: the player may have changed controls in pause → options.
        _controller = PlayerControllerFactory.Create(Services.Settings.Control, Input);
        _effects.MotionEnabled = Services.Settings.VisualEffects;
        var theme = Services.Renderer.Theme;

        Listen<CountdownTicked>(_ => Services.Audio.Play(SoundCue.Countdown));
        Listen<RunStarted>(_ => Services.Audio.Play(SoundCue.Go));
        Listen<TaxCollected>(tax =>
        {
            // Two alternating notes: hundreds of identical blips would tire the ear.
            Services.Audio.Play(SoundCue.Tax, pitch: tax.Collected % 2 == 0 ? 0f : 0.2f);
            _effects.Burst(ArenaLayout.ToScreen(tax.Position), MoneyColor, 2, 50f);
        });
        Listen<BagAppeared>(_ => Services.Audio.Play(SoundCue.BagAppears));
        Listen<BagCollected>(bag =>
        {
            Services.Audio.Play(SoundCue.Bag);
            Gain(bag.Position, bag.Money, 18);
        });
        Listen<ImmunityStarted>(immunity =>
        {
            Services.Audio.Play(SoundCue.Immunity);
            _effects.Burst(ArenaLayout.ToScreen(immunity.Position), new Color(255, 240, 180), 24, 190f);
            ShowBanner(Text.Get("run.immunity"), theme.Accent);
        });
        Listen<ImmunityEnded>(_ => Services.Audio.Play(SoundCue.ImmunityEnds));
        Listen<EvidenceShredded>(evidence =>
        {
            Services.Audio.Play(SoundCue.Shred);
            Gain(evidence.Position, evidence.Money, 0);
            _effects.Burst(ArenaLayout.ToScreen(evidence.Position), Color.White, 26, 150f);
            ShowBanner(evidence.Left == 0 ? Text.Get("run.cleanRecord") : Text.Get("run.shredded"), theme.Good);
        });
        Listen<EvidenceTouched>(_ => HintAboutEvidence());
        Listen<ChaserTransferred>(transfer =>
        {
            Services.Audio.Play(SoundCue.Transfer);
            _effects.Shake(4f);
            Gain(transfer.Position, transfer.Money, 16);
            ShowBanner(Text.Get($"run.transferred.{transfer.Kind}"), theme.Good);
        });
        Listen<CoffeeBreak>(coffee =>
        {
            if (coffee.Started)
            {
                Services.Audio.Play(SoundCue.Coffee);
                ShowBanner(Text.Get("run.coffee"), theme.Accent);
            }
        });
        Listen<BarriersMoved>(_ => PlayBarrierSound());
        Listen<PlayerArrested>(arrest =>
        {
            Services.Audio.Play(SoundCue.Arrest);
            _effects.Shake(10f);
            _effects.Burst(ArenaLayout.ToScreen(arrest.Position), theme.Bad, 20, 170f);
            if (arrest.LivesLeft > 0)
            {
                ShowBanner(Text.Get("run.habeasCorpus"), theme.Bad);
            }
        });
        Listen<RunEnded>(OnEnded);
    }

    /// <inheritdoc />
    public override void Exit()
    {
        foreach (var subscription in _subscriptions)
        {
            subscription.Dispose();
        }

        _subscriptions.Clear();
        Services.SetMouseVisible(true);
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        var dt = MathF.Min(deltaSeconds, StageRun.MaxStepSeconds);
        Services.SetMouseVisible(_paused || Services.Settings.Control != ControlScheme.Mouse || _run.Phase == RunPhase.Over);

        if (_paused)
        {
            _pauseMenu.Update(Input, Services.Audio);
            return;
        }

        if ((Input.Pause || PauseButtonTapped()) && _run.Phase != RunPhase.Over)
        {
            Pause();
            return;
        }

        if (GameInfo.IsDebugBuild && (Input.DebugForceWin || Input.DebugForceLoss))
        {
            _run.ForceEnd(Input.DebugForceWin);
        }

        _time += dt;
        _run.Update(dt, _controller.GetCommand(_run, dt));
        _effects.Update(dt);
        TurnFlashlights(dt);
        _bannerTimer = MathF.Max(0f, _bannerTimer - dt);
        _evidenceHintTimer = MathF.Max(0f, _evidenceHintTimer - dt);
        LeaveTrail(dt);

        if (_ending is { } ending)
        {
            _endTimer += dt;
            if (_endTimer > EndDelaySeconds)
            {
                Services.Scenes.Switch(new ResultScene(Services, _setup, ending));
            }
        }
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        var shake = _effects.ShakeOffset;
        MazeArt.DrawMaze(renderer, _run, _setup.Stage, _time, shake);
        MazeArt.DrawPickups(renderer, _run, _time, shake);
        _effects.DrawParticles(renderer);
        MazeArt.DrawChasers(renderer, _run, _time, shake);
        DrawPlayer(renderer, shake);

        if (_run.Rules.VisionRadius > 0f)
        {
            DrawDarkness(renderer, shake);
        }

        _effects.DrawTexts(renderer);
        RunHud.Draw(renderer, Text, _run, _setup, Services.PlayerLook, _time, hasPauseButton: ShowsTouchControls);
        DrawTouchControls(renderer);
        DrawCenterMessages(renderer);

        if (GameInfo.IsDebugBuild)
        {
            // On a dark strip: the walls of some stages are as light as the text.
            const float scale = 0.45f;
            var hint = Text.Get("debug.hint");
            var width = renderer.MeasureWidth(renderer.UiFont, hint, scale) + 16f;
            renderer.FillRect(1280f - width, 698f, width, 22f, Color.Black * 0.65f);
            renderer.DrawText(renderer.UiFont, hint, new Vector2(1272f, 700f), new Color(246, 200, 84), TextAlign.Right, scale);
        }

        if (_paused)
        {
            ScreenDrawing.Dim(renderer);
            renderer.DrawText(renderer.TitleFont, Text.Get("pause.title"), new Vector2(640f, 170f), Color.White, TextAlign.Center, 0.8f);
            _pauseMenu.Draw(renderer);
            ScreenDrawing.DrawFooter(renderer, Text.Get(ControlSchemes.HelpKey(Services.Settings.Control)));
        }
    }

    /// <summary>Opens the pause menu, unless the run is over or already paused.</summary>
    public void Pause()
    {
        if (_paused || _run.Phase == RunPhase.Over)
        {
            return;
        }

        _paused = true;
        _pauseMenu.Select(0);
        Services.Audio.Play(SoundCue.MenuBack);
    }

    /// <summary>True if the touch controls are on the screen.</summary>
    private bool ShowsTouchControls => Services.Settings.Control == ControlScheme.Touch || Input.UsingTouch;

    /// <summary>True on the frame a finger taps the pause button.</summary>
    private bool PauseButtonTapped() => Input.Touches.Any(touch => touch.Started && TouchLayout.IsOnPause(touch.Position));

    /// <summary>The pause button and, only while a finger is down, the stick: the maze needs all the room.</summary>
    private void DrawTouchControls(Renderer renderer)
    {
        if (!ShowsTouchControls)
        {
            return;
        }

        if (!_paused && _controller is TouchPlayerController { Stick: { IsHeld: true } stick })
        {
            renderer.DrawRing(stick.Center, TouchStick.Radius, 4f, Color.White * 0.25f);
            renderer.FillCircle(stick.Finger, 24f, Color.White * 0.25f);
        }

        var theme = renderer.Theme;
        renderer.FillCircle(TouchLayout.Pause, TouchLayout.PauseRadius, theme.Line);
        renderer.FillRect(TouchLayout.Pause.X - 10f, TouchLayout.Pause.Y - 11f, 7f, 22f, theme.Text);
        renderer.FillRect(TouchLayout.Pause.X + 3f, TouchLayout.Pause.Y - 11f, 7f, 22f, theme.Text);
    }

    private static float AngleOf(Chaser chaser) => Geometry.AngleOf(Directions.VectorOf(chaser.Walker.Direction));

    private void Listen<TEvent>(Action<TEvent> handler) => _subscriptions.Add(_events.Subscribe(handler));

    private void DrawPlayer(Renderer renderer, Vector2 shake)
    {
        // Blinks during the pause after an arrest.
        if (_run.Phase == RunPhase.Arrested && _time * 10f % 2f < 1f)
        {
            return;
        }

        var center = ArenaLayout.ToScreen(_run.Player.Position) + shake;
        MazeArt.ForBothSides(center, at =>
        {
            if (_run.ImmunityLeft > 0f)
            {
                var ending = _run.ImmunityLeft < 1.8f && _time * 8f % 2f < 1f;
                renderer.FillCircle(at, 23f + MathF.Sin(_time * 8f) * 2f, new Color(255, 214, 90) * (ending ? 0.15f : 0.4f));
                renderer.DrawRing(at, 22f + MathF.Sin(_time * 8f) * 2f, 2.5f, new Color(255, 226, 130));
            }

            PoliticianArt.Draw(renderer, at, _run.Player.Direction, Services.PlayerLook, _time, _run.Phase == RunPhase.Running && _run.Player.IsMoving);
        });
    }

    /// <summary>
    /// Swings every flashlight toward where its owner goes. A chaser turns at once at a corner; a
    /// beam that jumped with it would flicker across the whole corridor.
    /// </summary>
    private void TurnFlashlights(float dt)
    {
        for (var i = 0; i < _flashlightAngles.Length; i++)
        {
            // WrapAngle picks the short way around.
            var turn = MathHelper.WrapAngle(AngleOf(_run.Chasers[i]) - _flashlightAngles[i]);
            _flashlightAngles[i] += Math.Clamp(turn, -FlashlightTurnSpeed * dt, FlashlightTurnSpeed * dt);
        }
    }

    /// <summary>
    /// The power cut: a glow around Seiji-Man and the flashlights of the chasers. Light only
    /// shows things to the player; the chasers know where he is without it.
    /// </summary>
    private void DrawDarkness(Renderer renderer, Vector2 shake)
    {
        _lights.Clear();
        _beams.Clear();
        _lights.Add(new LightSpot(ArenaLayout.ToScreen(_run.Player.Position) + shake, _run.Rules.VisionRadius));

        // Decrees and evidence shine a little: a goal nobody can see is not a goal.
        foreach (var spot in _run.Immunities)
        {
            if (spot.IsReady)
            {
                _lights.Add(new LightSpot(ArenaLayout.ToScreen(StageMap.CenterOf(spot.Cell)) + shake, 34f));
            }
        }

        foreach (var cell in _run.Evidence)
        {
            _lights.Add(new LightSpot(ArenaLayout.ToScreen(StageMap.CenterOf(cell)) + shake, 30f));
        }

        if (_run.Rules.FlashlightRange > 0f)
        {
            Span<Vector2> ends = stackalloc Vector2[LightCone.RayCount];
            Span<float> strengths = stackalloc float[LightCone.RayCount];
            for (var i = 0; i < _run.Chasers.Count; i++)
            {
                var chaser = _run.Chasers[i];
                if (chaser.State is ChaserState.Waiting or ChaserState.Transferred)
                {
                    continue;
                }

                LightCone.Trace(_run.Map, chaser.Position, _flashlightAngles[i], _run.Rules.FlashlightRange, _rays);
                for (var ray = 0; ray < _rays.Count; ray++)
                {
                    ends[ray] = ArenaLayout.ToScreen(_rays[ray].End) + shake;
                    strengths[ray] = _rays[ray].Strength;
                }

                var center = ArenaLayout.ToScreen(chaser.Position) + shake;
                _lights.Add(new LightSpot(center, CarrierGlow));
                Renderer.AddBeam(_beams, center, ends, strengths);
            }
        }

        renderer.DrawDarkness(ArenaLayout.Bounds, Darkness, _lights, _beams);
    }

    private void DrawCenterMessages(Renderer renderer)
    {
        var theme = renderer.Theme;
        if (_run.Phase == RunPhase.Countdown)
        {
            var number = ((int)MathF.Ceiling(_run.CountdownLeft)).ToString(System.Globalization.CultureInfo.InvariantCulture);
            renderer.FillRect(0f, 300f, 1280f, 200f, Color.Black * 0.55f);
            renderer.DrawTextCentered(renderer.ScoreFont, number, new Vector2(640f, 380f), new Color(246, 200, 84));
            renderer.DrawTextCentered(renderer.UiFont, Text.Get(ControlSchemes.HelpKey(Services.Settings.Control)), new Vector2(640f, 465f), Color.White, 0.75f);
            return;
        }

        if (_ending is { } ending)
        {
            var color = ending.Result.Cleared ? theme.Good : theme.Bad;
            renderer.FillRect(0f, 330f, 1280f, 100f, Color.Black * 0.7f);
            renderer.DrawTextCentered(renderer.TitleFont, Text.Get(ending.Result.Cleared ? "run.cleared" : "run.arrested"), new Vector2(640f, 380f), color);
            return;
        }

        if (_bannerTimer > 0f && _banner is not null)
        {
            var alpha = MathF.Min(1f, _bannerTimer * 2f);
            var width = renderer.MeasureWidth(renderer.UiFont, _banner, 0.75f) + 40f;
            renderer.FillRect(640f - width / 2f, 82f, width, 36f, Color.Black * 0.75f * alpha);
            renderer.DrawTextCentered(renderer.UiFont, _banner, new Vector2(640f, 100f), _bannerColor * alpha, 0.75f);
        }
    }

    /// <summary>Feedback for earning money: a floating amount and, optionally, a burst of gold.</summary>
    private void Gain(System.Numerics.Vector2 position, int money, int particles)
    {
        var at = ArenaLayout.ToScreen(position);
        _effects.Burst(at, MoneyColor, particles, 160f);
        _effects.Float(at, "+" + ScreenDrawing.Money(money, Text.Culture), MoneyColor);
    }

    /// <summary>Tells why the evidence is still there, but not every time it is crossed.</summary>
    private void HintAboutEvidence()
    {
        if (_evidenceHintTimer > 0f)
        {
            return;
        }

        _evidenceHintTimer = 8f;
        Services.Audio.Play(SoundCue.Denied);
        ShowBanner(Text.Get("run.evidenceDenied"), Services.Renderer.Theme.Bad);
    }

    /// <summary>The barrier clock runs in every stage, but only some have barriers to hear.</summary>
    private void PlayBarrierSound()
    {
        if (_run.Map.HasBarriers)
        {
            Services.Audio.Play(SoundCue.Barrier);
        }
    }

    private void OnEnded(RunEnded ended)
    {
        _ending = ended;
        _endTimer = 0f;
        Services.Audio.Play(ended.Result.Cleared ? SoundCue.Cleared : SoundCue.Lost);
        if (ended.Result.Cleared)
        {
            _effects.Burst(ArenaLayout.ToScreen(ended.Position), new Color(120, 255, 140), 40, 220f);
        }
    }

    /// <summary>Drops trail particles while Seiji-Man runs.</summary>
    private void LeaveTrail(float dt)
    {
        if (_run.Phase != RunPhase.Running || !_run.Player.IsMoving)
        {
            return;
        }

        _trailTimer -= dt;
        if (_trailTimer > 0f)
        {
            return;
        }

        _trailTimer = TrailPuffSeconds;
        _effects.TrailPuff(ArenaLayout.ToScreen(_run.Player.Position) + new Vector2(0f, 8f), Services.PlayerLook.Trail);
    }

    private void ShowBanner(string text, Color color)
    {
        _banner = text;

        // Banners sit on a dark strip in every theme, so the light theme needs brighter colors.
        _bannerColor = Color.Lerp(color, Color.White, 0.25f);
        _bannerTimer = BannerSeconds;
    }

    private void Resume()
    {
        _paused = false;
        Services.Audio.Play(SoundCue.MenuConfirm);
    }

    private void Restart() =>
        Services.Scenes.Switch(new RunScene(Services, _setup with { Seed = GameServices.NewSeed() }));
}
