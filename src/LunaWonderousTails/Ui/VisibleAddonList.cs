using System.Collections.Generic;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace LunaWonderousTails.Ui;

/// <summary>
/// Logs the name, position, scale, depth layer and screen rectangle of every visible game window (addon), so a window
/// drawn over the book can be told apart from one behind it. Read-only: it only reads fields and keeps no pointer
/// past the call.
/// </summary>
internal static unsafe class VisibleAddonList
{
    public static void Run(IPluginLog log)
    {
        var stage = AtkStage.Instance();
        if (stage == null || stage->RaptureAtkUnitManager == null)
        {
            log.Information("[lwt] addons: game UI not ready.");
            return;
        }

        var manager = &stage->RaptureAtkUnitManager->AtkUnitManager;

        // Where each window sits in the game's depth layers: the layer number and its position in that layer's list.
        var placement = new Dictionary<nint, (int Layer, int Index)>();
        var layers = manager->DepthLayers;
        for (var layer = 0; layer < layers.Length; layer++)
        {
            var list = layers[layer];
            for (var i = 0; i < list.Count; i++)
            {
                var unit = list.Entries[i].Value;
                if (unit != null) placement[(nint)unit] = (layer, i);
            }
        }

        var all = &manager->AllLoadedUnitsList;
        var logged = 0;
        for (var i = 0; i < all->Count; i++)
        {
            var unit = all->Entries[i].Value;
            if (unit == null || !unit->IsVisible) continue;
            logged++;
            var layerText = placement.TryGetValue((nint)unit, out var p) ? $"layer={p.Layer} index={p.Index}" : "layer=none";
            if (unit->RootNode != null)
            {
                var (pos, size) = BookNodes.ScreenRect(unit->RootNode);
                log.Information(
                    "[lwt] addons: {Name} x={X} y={Y} scale={S} {Layer} rect=({RX},{RY},{RW},{RH})",
                    unit->NameString, unit->X, unit->Y, unit->Scale, layerText, pos.X, pos.Y, size.X, size.Y);
            }
            else
            {
                log.Information(
                    "[lwt] addons: {Name} x={X} y={Y} scale={S} {Layer} rect=none",
                    unit->NameString, unit->X, unit->Y, unit->Scale, layerText);
            }
        }

        log.Information("[lwt] addons: done, {Count} visible of {Total} loaded.", logged, all->Count);
    }
}
