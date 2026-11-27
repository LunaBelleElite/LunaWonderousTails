using Dalamud.Plugin.Services;
using LunaWonderousTails.Core;
using LunaWonderousTails.Core.Duties;
using LunaWonderousTails.Game;

namespace LunaWonderousTails.Ui;

/// <summary>Builds the open-slot duty rows for the window. Read-only: it never writes to game memory.</summary>
internal sealed class DutyListController
{
    private readonly IDataManager data;
    private readonly IUnlockState unlock;
    private readonly IClientState clientState;
    private readonly IPluginLog log;
    private readonly DutyResolver resolver = new(DutyRuleIds.Default);
    private readonly HashSet<int> warnedTypes = [];

    private BookSnapshot? lastSnapshot;
    private bool faulted;

    public DutyListController(IDataManager data, IUnlockState unlock, IClientState clientState, IPluginLog log)
    {
        this.data = data;
        this.unlock = unlock;
        this.clientState = clientState;
        this.log = log;
    }

    public IReadOnlyList<SlotDutyView> Rows { get; private set; } = [];

    public string? Message { get; private set; }

    public void Refresh(bool force)
    {
        if (faulted) return;
        try
        {
            RefreshCore(force);
        }
        catch (Exception ex)
        {
            faulted = true;
            Rows = [];
            Message = "Luna Wondrous Tails hit an error; see /xllog.";
            log.Error(ex, "[lwt] Duty list disabled after an error. Reload the plugin to retry.");
        }
    }

    private void RefreshCore(bool force)
    {
        var snapshot = clientState.IsLoggedIn ? BookReader.Read() : BookSnapshot.NoJournal;
        if (!force && snapshot.Equals(lastSnapshot)) return;
        lastSnapshot = snapshot;

        if (!snapshot.IsUsable)
        {
            Rows = [];
            Message = "No active Wondrous Tails journal.";
            return;
        }

        var catalog = DutyCatalogBuilder.Build(data, unlock);
        var rows = DutyListBuilder.Build(snapshot, id => DutyCatalogBuilder.ObjectiveFor(data, id), catalog, resolver);
        foreach (var row in rows)
        {
            if (row.UnsupportedType is { } type && warnedTypes.Add(type))
                log.Warning("[lwt] Unsupported duty type {Type} in slot {Slot}.", type, row.SlotIndex + 1);
        }

        Rows = rows;
        Message = null;
    }
}
