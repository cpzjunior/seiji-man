using System.Numerics;

namespace SeijiMan.Core;

/// <summary>
/// What a controller wants this frame. Keyboard, mouse, gamepad and the simulation bot all speak
/// this language, and <see cref="StageRun"/> applies the same limits to all of them.
/// </summary>
/// <param name="Direction">Wanted movement (any length); zero means "no news, carry on".</param>
public readonly record struct RunCommand(Vector2 Direction)
{
    /// <summary>Nothing new: keep the last wish.</summary>
    public static RunCommand None => new(Vector2.Zero);

    /// <summary>True if the controller asks for a direction.</summary>
    public bool HasDirection => Direction != Vector2.Zero;
}
