using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Component.GUI;
using LunaWonderousTails.Core;
using LunaWonderousTails.Core.Duties;

namespace LunaWonderousTails.Ui;

/// <summary>
/// While the book is shown, a themed ImGui tooltip over each left-page duty tile. Read-only: the addon is looked up
/// again every frame, its pointer is never kept, and nothing is written to a game struct.
/// </summary>
internal sealed unsafe class SlotHoverTooltip
{
    private const int MaxDuties = 12;

    private readonly IGameGui gameGui;
    private readonly DutyListController controller;
    private bool faulted;

    public SlotHoverTooltip(IGameGui gameGui, DutyListController controller)
    {
        this.gameGui = gameGui;
        this.controller = controller;
    }

    public void Draw()
    {
        if (faulted) return;
        try
        {
            DrawCore();
        }
        catch (Exception ex)
        {
            faulted = true;
            Plugin.Log.Error(ex, "[lwt] Hover tooltips disabled after an error. Reload the plugin to retry.");
        }
    }

    private void DrawCore()
    {
        // Another ImGui window (ours included) has the mouse: no tooltip.
        if (ImGui.GetIO().WantCaptureMouse) return;

        var addonPtr = gameGui.GetAddonByName(WeeklyBingoLayout.AddonName);
        if (addonPtr.IsNull || !addonPtr.IsReady || !addonPtr.IsVisible) return;
        var addon = (AtkUnitBase*)addonPtr.Address;
        if (addon == null) return;

        var origin = ImGui.GetMainViewport().Pos;
        var rects = new List<SlotRect>(WeeklyBingoLayout.TileCount);
        for (var slot = 0; slot < WeeklyBingoLayout.TileCount; slot++)
        {
            var node = BookNodes.FindNode(addon, WeeklyBingoLayout.FirstTileNodeId + (uint)slot);
            if (node == null || !BookNodes.IsShown(node)) continue;
            var (pos, size) = BookNodes.ScreenRect(node);
            var min = origin + pos;
            rects.Add(new SlotRect(slot, min.X, min.Y, min.X + size.X, min.Y + size.Y));
        }

        if (SlotHit.Find(ImGui.GetMousePos(), rects) is not { } hit) return;

        controller.Refresh(false);
        SlotDutyView? view = null;
        foreach (var row in controller.Rows)
        {
            if (row.SlotIndex == hit) view = row;
        }

        var lines = SlotTooltipText.Build(view, MaxDuties);
        if (lines.Count == 0) return;

        using (MoogleTheme.PushTooltip())
        {
            ImGui.BeginTooltip();
            ImGui.TextColored(MoogleTheme.MoogleRed, lines[0]);
            for (var i = 1; i < lines.Count; i++) ImGui.TextUnformatted(lines[i]);
            ImGui.EndTooltip();
        }
    }
}
