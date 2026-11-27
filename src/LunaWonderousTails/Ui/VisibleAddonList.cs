using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace LunaWonderousTails.Ui;

/// <summary>
/// Logs the name, position and scale of every visible game window (addon), so the Second Chance dialog can be told
/// apart from the book. Read-only: it only reads fields and keeps no pointer past the call.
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

        var list = &stage->RaptureAtkUnitManager->AtkUnitManager.AllLoadedUnitsList;
        var logged = 0;
        for (var i = 0; i < list->Count; i++)
        {
            var unit = list->Entries[i].Value;
            if (unit == null || !unit->IsVisible) continue;
            logged++;
            log.Information(
                "[lwt] addons: {Name} x={X} y={Y} scale={S}",
                unit->NameString, unit->X, unit->Y, unit->Scale);
        }

        log.Information("[lwt] addons: done, {Count} visible of {Total} loaded.", logged, list->Count);
    }
}
