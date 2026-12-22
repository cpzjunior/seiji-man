using System;
using System.Numerics;

namespace SeijiMan.Core;

/// <summary>
/// Small math helpers shared by the rules. Everything is in arena pixels, with (0,0) at the
/// top-left corner of the playing field and Y growing downward, like the screen.
/// </summary>
public static class Geometry
{
    /// <summary>Unit vector pointing at an angle (0 = right, π/2 = down).</summary>
    /// <param name="angle">Angle in radians.</param>
    public static Vector2 Direction(float angle) => new(MathF.Cos(angle), MathF.Sin(angle));

    /// <summary>Angle of a vector, in radians.</summary>
    /// <param name="vector">Any non-zero vector.</param>
    public static float AngleOf(Vector2 vector) => MathF.Atan2(vector.Y, vector.X);

    /// <summary>Point of a rectangle closest to a point (the point itself if it is inside).</summary>
    /// <param name="point">The point.</param>
    /// <param name="left">Left edge.</param>
    /// <param name="top">Top edge.</param>
    /// <param name="right">Right edge.</param>
    /// <param name="bottom">Bottom edge.</param>
    public static Vector2 ClosestPointOnRect(Vector2 point, float left, float top, float right, float bottom) =>
        new(Math.Clamp(point.X, left, right), Math.Clamp(point.Y, top, bottom));

    /// <summary>True if a circle overlaps an axis-aligned rectangle.</summary>
    /// <param name="center">Circle center.</param>
    /// <param name="radius">Circle radius.</param>
    /// <param name="left">Left edge.</param>
    /// <param name="top">Top edge.</param>
    /// <param name="right">Right edge.</param>
    /// <param name="bottom">Bottom edge.</param>
    public static bool CircleOverlapsRect(Vector2 center, float radius, float left, float top, float right, float bottom) =>
        Vector2.DistanceSquared(center, ClosestPointOnRect(center, left, top, right, bottom)) < radius * radius;

    /// <summary>True if two circles overlap.</summary>
    /// <param name="a">First center.</param>
    /// <param name="radiusA">First radius.</param>
    /// <param name="b">Second center.</param>
    /// <param name="radiusB">Second radius.</param>
    public static bool CirclesOverlap(Vector2 a, float radiusA, Vector2 b, float radiusB)
    {
        var reach = radiusA + radiusB;
        return Vector2.DistanceSquared(a, b) < reach * reach;
    }
}
