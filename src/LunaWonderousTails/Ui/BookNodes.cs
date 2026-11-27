using System.Numerics;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace LunaWonderousTails.Ui;

/// <summary>Read-only helpers over an addon's node tree. Nothing here writes to a game struct or keeps a pointer.</summary>
internal static unsafe class BookNodes
{
    /// <summary>Scans the addon's node list for an id. Reads only.</summary>
    public static AtkResNode* FindNode(AtkUnitBase* addon, uint nodeId)
    {
        var count = addon->UldManager.NodeListCount;
        var list = addon->UldManager.NodeList;
        if (list == null) return null;
        for (var i = 0; i < count; i++)
        {
            var node = list[i];
            if (node != null && node->NodeId == nodeId) return node;
        }

        return null;
    }

    /// <summary>True when the node and every ancestor are flagged visible.</summary>
    public static bool IsShown(AtkResNode* node)
    {
        for (var n = node; n != null; n = n->ParentNode)
        {
            if (!n->IsVisible()) return false;
        }

        return true;
    }

    /// <summary>Product of the node's and its ancestors' scale: the root node carries the addon's scale.</summary>
    public static float EffectiveScale(AtkResNode* node)
    {
        var scale = 1f;
        for (var n = node; n != null; n = n->ParentNode) scale *= n->ScaleX;
        return scale;
    }

    /// <summary>The node's drawn rectangle in screen pixels (before any viewport offset): position and size.</summary>
    public static (Vector2 Pos, Vector2 Size) ScreenRect(AtkResNode* node)
    {
        var scale = EffectiveScale(node);
        return (new Vector2(node->ScreenX, node->ScreenY), new Vector2(node->Width * scale, node->Height * scale));
    }

    /// <summary>
    /// The book window's root rectangle in screen pixels, looked up fresh (nothing is kept). False when the addon is
    /// missing, not ready or not visible.
    /// </summary>
    public static bool TryGetBookRect(IGameGui gameGui, out Vector2 pos, out Vector2 size)
    {
        pos = default;
        size = default;
        var addonPtr = gameGui.GetAddonByName(WeeklyBingoLayout.AddonName);
        if (addonPtr.IsNull || !addonPtr.IsReady || !addonPtr.IsVisible) return false;
        var addon = (AtkUnitBase*)addonPtr.Address;
        if (addon == null || addon->RootNode == null) return false;
        (pos, size) = ScreenRect(addon->RootNode);
        return true;
    }
}
