using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace LunaWonderousTails.Ui;

/// <summary>
/// Logs the WeeklyBingo node tree with screen rectangles, so the slot cells can be located. Read-only:
/// it only reads node fields and never keeps a pointer past the call.
/// </summary>
internal static unsafe class BookNodeDump
{
    private const int MaxDepth = 1;
    private const int MaxLines = 1500;

    public static void Run(IGameGui gameGui, IPluginLog log)
    {
        var ptr = gameGui.GetAddonByName(WeeklyBingoLayout.AddonName);
        if (ptr.IsNull || !ptr.IsReady || !ptr.IsVisible)
        {
            log.Information("[lwt] cells: open the Wondrous Tails book first.");
            return;
        }

        var addon = (AtkUnitBase*)ptr.Address;
        if (addon == null) return;

        log.Information(
            "[lwt] cells: addon x={X} y={Y} scale={S}",
            addon->X, addon->Y, addon->Scale);
        var lines = 0;
        Walk(&addon->UldManager, 0, log, ref lines);
        log.Information("[lwt] cells: done, {Lines} nodes logged.", lines);
    }

    private static void Walk(AtkUldManager* manager, int depth, IPluginLog log, ref int lines)
    {
        if (manager == null || manager->NodeList == null) return;
        for (var i = 0; i < manager->NodeListCount; i++)
        {
            var node = manager->NodeList[i];
            if (node == null) continue;
            if (lines++ >= MaxLines) return;

            var type = (int)node->Type;
            log.Information(
                "[lwt] cells: {Indent}id={Id} type={Type} vis={Vis} screen=({X:0},{Y:0}) size={W:0}x{H:0} scale={S:0.##} parent={Parent}",
                new string(' ', depth * 2), node->NodeId, type, node->IsVisible(),
                node->ScreenX, node->ScreenY, node->Width, node->Height, node->ScaleX,
                node->ParentNode == null ? 0 : node->ParentNode->NodeId);

            if (type >= 1000 && depth < MaxDepth)
            {
                var component = ((AtkComponentNode*)node)->Component;
                if (component != null) Walk(&component->UldManager, depth + 1, log, ref lines);
            }
        }
    }
}
