using FFXIVClientStructs.FFXIV.Component.GUI;
using LunaWonderousTails.Core;

namespace LunaWonderousTails.Ui;

/// <summary>
/// Tells whether another visible game window is drawn in front of the Wondrous Tails book and covers any of the
/// pills. Read-only: it only reads fields, keeps no pointer past the call and allocates nothing unless a window
/// actually covers a pill.
/// </summary>
internal static unsafe class FrontWindows
{
    // The mouse cursor is its own window and its rectangle follows the mouse, so it would hide the pills on hover.
    private const string CursorAddonName = "CursorAddon";

    /// <summary>
    /// True when a visible window in front of <paramref name="book"/> overlaps any of <paramref name="pills"/> (screen
    /// pixels, without the viewport origin). False when nothing does, or when the book is in no depth layer.
    /// </summary>
    public static bool CoversAnyPill(AtkUnitBase* book, ReadOnlySpan<ScreenRect> pills)
    {
        if (book == null) return false;
        var stage = AtkStage.Instance();
        if (stage == null || stage->RaptureAtkUnitManager == null) return false;
        var layers = stage->RaptureAtkUnitManager->AtkUnitManager.DepthLayers;

        // Pass one: where the book sits. Depth layers are ordered, a higher layer is in front, and within a layer a lower index is.
        var bookLayer = -1;
        var bookIndex = -1;
        for (var layer = 0; layer < layers.Length && bookLayer < 0; layer++)
        {
            var list = layers[layer];
            for (var i = 0; i < list.Count; i++)
            {
                if (list.Entries[i].Value != book) continue;
                bookLayer = layer;
                bookIndex = i;
                break;
            }
        }

        if (bookLayer < 0) return false;

        // Pass two: any other visible window in front of the book that overlaps a pill.
        for (var layer = bookLayer; layer < layers.Length; layer++)
        {
            var list = layers[layer];
            for (var i = 0; i < list.Count; i++)
            {
                if (!WindowStacking.IsInFront(layer, i, bookLayer, bookIndex)) continue;
                var unit = list.Entries[i].Value;
                if (unit == null || unit == book || !unit->IsVisible || unit->RootNode == null) continue;

                var (pos, size) = BookNodes.ScreenRect(unit->RootNode);
                var rect = new ScreenRect(pos.X, pos.Y, size.X, size.Y);
                var covers = false;
                foreach (var pill in pills)
                {
                    if (!rect.Intersects(pill)) continue;
                    covers = true;
                    break;
                }

                if (covers && unit->NameString != CursorAddonName) return true;
            }
        }

        return false;
    }
}
