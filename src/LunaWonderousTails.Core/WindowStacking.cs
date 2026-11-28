namespace LunaWonderousTails.Core;

/// <summary>Which game window is drawn in front of which.</summary>
public static class WindowStacking
{
    /// <summary>
    /// True when a window at (layer, index) is drawn in front of the book at (bookLayer, bookIndex). Observed
    /// 2026-11-27 in the game's depth layers: a higher layer number is in front, and within one layer a lower index
    /// is in front.
    /// </summary>
    public static bool IsInFront(int layer, int index, int bookLayer, int bookIndex) => layer > bookLayer || (layer == bookLayer && index < bookIndex);
}
