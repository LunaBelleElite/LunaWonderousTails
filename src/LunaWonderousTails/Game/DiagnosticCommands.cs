using Dalamud.Plugin.Services;
using LunaWonderousTails.Ui;
using LunaWonderousTails.Core;
using LunaWonderousTails.Core.Duties;

namespace LunaWonderousTails.Game;

/// <summary>Logs book, objective and duty data for checking by hand.</summary>
internal sealed class DiagnosticCommands
{
    private readonly IPluginLog log;
    private readonly IDataManager data;
    private readonly IUnlockState unlock;
    private readonly IClientState clientState;
    private readonly IGameGui gameGui;
    private readonly OddsEngine engine = new();
    private readonly DutyResolver resolver = new(DutyRuleIds.Default);

    public DiagnosticCommands(IPluginLog log, IDataManager data, IUnlockState unlock, IClientState clientState, IGameGui gameGui)
    {
        this.log = log;
        this.data = data;
        this.unlock = unlock;
        this.clientState = clientState;
        this.gameGui = gameGui;
    }

    public bool Run(string subcommand)
    {
        switch (subcommand)
        {
            case "snapshot":
                LogSnapshot();
                return true;
            case "orders":
                LogOrders();
                return true;
            case "duties":
                LogDuties();
                return true;
            case "cells":
                BookNodeDump.Run(gameGui, log);
                return true;
            case "addons":
                VisibleAddonList.Run(log);
                return true;
            default:
                return false;
        }
    }

    private BookSnapshot? ReadBook()
    {
        if (!clientState.IsLoggedIn)
        {
            log.Information("[lwt] Not logged in.");
            return null;
        }

        var snapshot = BookReader.Read();
        if (!snapshot.HasJournal)
        {
            log.Information("[lwt] No Wondrous Tails journal held.");
            return null;
        }

        return snapshot;
    }

    private void LogSnapshot()
    {
        var s = ReadBook();
        if (s is null) return;

        var maskStickers = Grid.StickerCount(s.PlacedMask);
        var claimedTasks = string.Join(",", Enumerable.Range(0, Grid.SlotCount).Where(i => s.Slots[i] == SlotStatus.Claimed));
        log.Information(
            "[lwt] snapshot: journal={Journal} expired={Expired} reportedStickers={Reported} maskStickers={MaskStickers} stickerFlagMask=0x{Mask:X4} (used by the odds) claimedTaskIndices=[{Claimed}] points={Points}",
            s.HasJournal, s.IsExpired, s.StickersPlacedReported, maskStickers, s.PlacedMask, claimedTasks, s.SecondChancePoints);
        for (var i = 0; i < Grid.SlotCount; i++)
        {
            log.Information(
                "[lwt] slot {Index:00} row {Row} col {Col} status={Status} orderRow={Order}",
                i, i / Grid.Size + 1, i % Grid.Size + 1, s.Slots[i], s.OrderDataRowIds[i]);
        }

        if (maskStickers > Grid.StickersPerBook)
        {
            log.Warning("[lwt] More than {Max} stickers in the mask; odds skipped.", Grid.StickersPerBook);
            return;
        }

        var odds = engine.Compute(s.PlacedMask);
        var advice = RerollAdvisor.Decide(odds, s.SecondChancePoints);
        log.Information(
            "[lwt] tier 1: {T1} | tier 2: {T2} | tier 3: {T3} | {Verdict}",
            OverlayText.TierLine(1, odds, advice),
            OverlayText.TierLine(2, odds, advice),
            OverlayText.TierLine(3, odds, advice),
            OverlayText.VerdictLine(advice));
    }

    private void LogOrders()
    {
        var s = ReadBook();
        if (s is null) return;

        var catalog = DutyCatalogBuilder.Build(data, unlock);
        for (var i = 0; i < Grid.SlotCount; i++)
        {
            var objective = DutyCatalogBuilder.ObjectiveFor(data, s.OrderDataRowIds[i]);
            if (objective is null)
            {
                log.Information("[lwt] slot {Index:00} orderRow={Order}: row not found", i, s.OrderDataRowIds[i]);
                continue;
            }

            log.Information(
                "[lwt] slot {Index:00} orderRow={Order} type={Type} data={Data} min={Min} -> {Description}",
                i, s.OrderDataRowIds[i], objective.Type, objective.Data, objective.MinLevel, resolver.Describe(objective, catalog));
        }

        foreach (var group in catalog.Duties.GroupBy(d => d.ContentTypeId).OrderBy(g => g.Key))
        {
            log.Information(
                "[lwt] contentType {Id}: {Count} duties, e.g. {Examples}",
                group.Key, group.Count(), string.Join(", ", group.Take(3).Select(d => d.Name)));
        }

        foreach (var group in catalog.Duties
                     .Where(d => d.ContentTypeId == resolver.Ids.RaidContentTypeId)
                     .GroupBy(d => d.ContentMemberTypeId)
                     .OrderBy(g => g.Key))
        {
            log.Information(
                "[lwt] raid memberType {Id}: {Count} duties, e.g. {Examples}",
                group.Key, group.Count(), string.Join(", ", group.Take(3).Select(d => d.Name)));
        }

        foreach (var group in catalog.Duties.GroupBy(d => d.InstanceContentTypeId).OrderBy(g => g.Key))
        {
            log.Information(
                "[lwt] instanceContentType {Id}: {Count} duties, e.g. {Examples}",
                group.Key, group.Count(), string.Join(", ", group.Take(3).Select(d => d.Name)));
        }
    }

    private void LogDuties()
    {
        var s = ReadBook();
        if (s is null) return;

        var catalog = DutyCatalogBuilder.Build(data, unlock);
        for (var i = 0; i < Grid.SlotCount; i++)
        {
            if (s.Slots[i] == SlotStatus.Claimed) continue;

            var objective = DutyCatalogBuilder.ObjectiveFor(data, s.OrderDataRowIds[i]);
            if (objective is null)
            {
                log.Information("[lwt] slot {Index:00}: objective row {Order} not found", i, s.OrderDataRowIds[i]);
                continue;
            }

            var result = resolver.Resolve(objective, catalog, includeLocked: true);
            log.Information(
                "[lwt] slot {Index:00} ({Status}): {Description} -> {Kind}, {Count} duties",
                i, s.Slots[i], resolver.Describe(objective, catalog), result.Kind, result.Duties.Count);
            foreach (var d in result.Duties)
            {
                log.Information(
                    "[lwt]     [{State}] {Name} (Lv {Level}) cfc={Cfc} ic={Ic}",
                    d.Unlocked ? "unlocked" : "LOCKED", d.Name, d.LevelRequired, d.ContentFinderConditionId, d.InstanceContentId);
            }
        }
    }
}
