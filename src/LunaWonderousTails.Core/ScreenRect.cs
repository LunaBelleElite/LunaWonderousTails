namespace LunaWonderousTails.Core;

/// <summary>A rectangle in screen pixels.</summary>
public readonly record struct ScreenRect(float X, float Y, float Width, float Height)
{
    /// <summary>True when the two rectangles share area. Edges that merely touch do not count, and a rectangle with no area never intersects.</summary>
    public bool Intersects(ScreenRect other) =>
        Width > 0f && Height > 0f && other.Width > 0f && other.Height > 0f
        && X < other.X + other.Width && other.X < X + Width
        && Y < other.Y + other.Height && other.Y < Y + Height;
}
