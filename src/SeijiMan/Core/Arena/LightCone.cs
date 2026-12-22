using System;
using System.Collections.Generic;
using System.Numerics;

namespace SeijiMan.Core.Arena;

/// <summary>One ray of a <see cref="LightCone"/>.</summary>
/// <param name="End">Where the ray stops: at a wall or at the end of its range.</param>
/// <param name="Strength">How much light reaches the end: 1 is full light, 0 is none.</param>
public readonly record struct LightRay(Vector2 End, float Strength);

/// <summary>
/// The beam of a flashlight: a fan of straight rays that stop at walls, so light never leaks
/// into the next room. It only computes the shape; the renderer draws it.
/// </summary>
public static class LightCone
{
    /// <summary>Rays in a beam. More rays follow the wall corners more closely.</summary>
    public const int RayCount = 41;

    /// <summary>Half the opening angle of a beam, in radians (about 26 degrees to each side).</summary>
    public const float HalfAngle = 0.45f;

    /// <summary>How far light enters the wall it hits, so the player sees the wall and not only the floor before it.</summary>
    public const float WallDepth = 10f;

    /// <summary>Distance between two checks along a ray: short enough to never step over a corner that matters.</summary>
    private const float MarchStep = 2f;

    /// <summary>Traces a beam.</summary>
    /// <param name="map">The level; the walls stop the light.</param>
    /// <param name="origin">Where the flashlight is.</param>
    /// <param name="angle">Where it points, in radians.</param>
    /// <param name="range">How far it reaches in the open.</param>
    /// <param name="rays">Cleared and filled with the rays, from one side of the beam to the other.</param>
    public static void Trace(StageMap map, Vector2 origin, float angle, float range, List<LightRay> rays)
    {
        rays.Clear();
        for (var i = 0; i < RayCount; i++)
        {
            // From -1 (one side) through 0 (the middle) to 1 (the other side).
            var side = 2f * i / (RayCount - 1) - 1f;
            var direction = Geometry.Direction(angle + side * HalfAngle);
            var length = Reach(map, origin, direction, range);

            // Fades with the distance and toward both sides, so the beam has no hard edges.
            var strength = (1f - length / range) * (1f - side * side);
            rays.Add(new LightRay(origin + direction * length, strength));
        }
    }

    /// <summary>Distance a ray travels before a wall stops it.</summary>
    private static float Reach(StageMap map, Vector2 origin, Vector2 direction, float range)
    {
        for (var distance = 0f; distance < range; distance += MarchStep)
        {
            if (StageMap.IsBlocking(map.TileAt(origin + direction * distance)))
            {
                return MathF.Min(range, distance + WallDepth);
            }
        }

        return range;
    }
}
