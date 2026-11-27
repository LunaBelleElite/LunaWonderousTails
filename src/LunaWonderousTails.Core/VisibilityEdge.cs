namespace LunaWonderousTails.Core;

public enum Edge { None, Rising, Falling }

/// <summary>Turns a per-frame visible/hidden signal into rising and falling edges.</summary>
public sealed class VisibilityEdge
{
    private bool wasVisible;

    public Edge Update(bool visible)
    {
        var edge = visible == wasVisible ? Edge.None : visible ? Edge.Rising : Edge.Falling;
        wasVisible = visible;
        return edge;
    }
}
