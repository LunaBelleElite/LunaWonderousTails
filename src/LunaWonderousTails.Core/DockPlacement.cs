namespace LunaWonderousTails.Core;

/// <summary>Chooses which side of the book the docked window goes on.</summary>
public static class DockPlacement
{
    /// <summary>Left edge of the window: just left of the book, or just right of it when the left side would leave the viewport.</summary>
    public static float LeftEdge(float bookLeft, float bookWidth, float windowWidth, float gap, float viewportLeft)
    {
        var left = bookLeft - windowWidth - gap;
        return left >= viewportLeft ? left : bookLeft + bookWidth + gap;
    }
}
