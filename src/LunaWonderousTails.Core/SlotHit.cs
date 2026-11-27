using System.Numerics;

namespace LunaWonderousTails.Core;

/// <summary>A slot's drawn rectangle in screen pixels: top-left inclusive, bottom-right exclusive.</summary>
public readonly record struct SlotRect(int Slot, float Left, float Top, float Right, float Bottom);

/// <summary>Finds which slot rectangle a point falls in.</summary>
public static class SlotHit
{
    public static int? Find(Vector2 point, IReadOnlyList<SlotRect> rects)
    {
        foreach (var r in rects)
        {
            if (point.X >= r.Left && point.X < r.Right && point.Y >= r.Top && point.Y < r.Bottom) return r.Slot;
        }

        return null;
    }
}
