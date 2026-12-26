using System;
using SeijiMan.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using SeijiMan.Core.Controllers;
using SeijiMan.Rendering;
using SeijiMan.Settings;
using NVector2 = System.Numerics.Vector2;

namespace SeijiMan.Input;

/// <summary>Creates the controller that matches the player's chosen <see cref="ControlScheme"/>.</summary>
public static class PlayerControllerFactory
{
    /// <summary>Returns a controller for a scheme.</summary>
    /// <param name="scheme">Chosen device.</param>
    /// <param name="input">Shared input snapshot.</param>
    public static IPlayerController Create(ControlScheme scheme, InputState input) => scheme switch
    {
        ControlScheme.Mouse => new MousePlayerController(input),
        ControlScheme.Gamepad => new GamePadPlayerController(input),
        ControlScheme.Touch => new TouchPlayerController(input),
        _ => new KeyboardPlayerController(input),
    };
}

/// <summary>
/// Arrow keys or WASD. With two keys held, the run takes the one that turns at the next opening
/// (see <c>Directions.Split</c>). Nothing pressed: the last wish stays valid.
/// </summary>
public sealed class KeyboardPlayerController : IPlayerController
{
    private readonly InputState _input;

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public KeyboardPlayerController(InputState input)
    {
        _input = input;
    }

    /// <inheritdoc />
    public RunCommand GetCommand(IRunView run, float deltaSeconds)
    {
        var direction = NVector2.Zero;
        if (_input.IsDown(Keys.W) || _input.IsDown(Keys.Up))
        {
            direction.Y -= 1f;
        }

        if (_input.IsDown(Keys.S) || _input.IsDown(Keys.Down))
        {
            direction.Y += 1f;
        }

        if (_input.IsDown(Keys.A) || _input.IsDown(Keys.Left))
        {
            direction.X -= 1f;
        }

        if (_input.IsDown(Keys.D) || _input.IsDown(Keys.Right))
        {
            direction.X += 1f;
        }

        return new RunCommand(direction);
    }
}

/// <summary>Seiji-Man runs toward the mouse cursor, one corridor at a time.</summary>
public sealed class MousePlayerController : IPlayerController
{
    /// <summary>A cursor closer than this is ignored (it would make him dance on the spot).</summary>
    private const float DeadZone = 18f;

    private readonly InputState _input;

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public MousePlayerController(InputState input)
    {
        _input = input;
    }

    /// <inheritdoc />
    public RunCommand GetCommand(IRunView run, float deltaSeconds)
    {
        var toCursor = ArenaLayout.ToArena(_input.MousePosition) - run.Player.Position;
        return toCursor.Length() < DeadZone ? RunCommand.None : new RunCommand(toCursor);
    }
}

/// <summary>The left stick or the D-pad moves Seiji-Man.</summary>
public sealed class GamePadPlayerController : IPlayerController
{
    private const float DeadZone = 0.3f;
    private readonly InputState _input;

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public GamePadPlayerController(InputState input)
    {
        _input = input;
    }

    /// <inheritdoc />
    public RunCommand GetCommand(IRunView run, float deltaSeconds)
    {
        var dpad = NVector2.Zero;
        if (_input.IsDown(Buttons.DPadUp))
        {
            dpad.Y -= 1f;
        }

        if (_input.IsDown(Buttons.DPadDown))
        {
            dpad.Y += 1f;
        }

        if (_input.IsDown(Buttons.DPadLeft))
        {
            dpad.X -= 1f;
        }

        if (_input.IsDown(Buttons.DPadRight))
        {
            dpad.X += 1f;
        }

        if (dpad != NVector2.Zero)
        {
            return new RunCommand(dpad);
        }

        // Stick Y is positive when pushed up; screen Y grows downward.
        var thumb = _input.Pad.ThumbSticks.Left;
        var stick = new NVector2(thumb.X, -thumb.Y);
        return stick.Length() < DeadZone ? RunCommand.None : new RunCommand(stick);
    }
}

/// <summary>
/// A swipe anywhere chooses where to run, and the wish stays after the finger leaves, as with a key.
/// A finger that never leaves works as a stick: whoever prefers it does not need another option.
/// </summary>
public sealed class TouchPlayerController : IPlayerController
{
    private readonly InputState _input;

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public TouchPlayerController(InputState input)
    {
        _input = input;
    }

    /// <summary>The stick, which is also drawn.</summary>
    public TouchStick Stick { get; } = new(TouchLayout.IsOnStick);

    /// <inheritdoc />
    public RunCommand GetCommand(IRunView run, float deltaSeconds)
    {
        var push = Stick.Read(_input.Touches);
        return push == Vector2.Zero ? RunCommand.None : new RunCommand(new NVector2(push.X, push.Y));
    }
}

/// <summary>Helpers to describe a control scheme on screen.</summary>
public static class ControlSchemes
{
    /// <summary>Translation key of the scheme's name.</summary>
    /// <param name="scheme">The scheme.</param>
    public static string NameKey(ControlScheme scheme) => scheme switch
    {
        ControlScheme.Mouse => "control.mouse",
        ControlScheme.Gamepad => "control.gamepad",
        ControlScheme.Keyboard => "control.keyboard",
        ControlScheme.Touch => "control.touch",
        _ => throw new ArgumentOutOfRangeException(nameof(scheme), scheme, "Unknown control scheme."),
    };

    /// <summary>Translation key of the scheme's help line.</summary>
    /// <param name="scheme">The scheme.</param>
    public static string HelpKey(ControlScheme scheme) => NameKey(scheme) + ".help";
}
