using Dalamud.Plugin.Services;
using LunaWonderousTails.Core.Duties;
using Sheets = Lumina.Excel.Sheets;

namespace LunaWonderousTails.Game;

/// <summary>Flattens the Excel sheets into the plain Core catalog. Unlock state is read here.</summary>
internal static class DutyCatalogBuilder
{
    public static DutyCatalog Build(IDataManager data, IUnlockState unlock)
    {
        var duties = new List<DutyInfo>();
        foreach (var cfc in data.GetExcelSheet<Sheets.ContentFinderCondition>())
        {
            if (!cfc.Content.TryGetValue<Sheets.InstanceContent>(out var instance)) continue;
            var name = cfc.Name.ExtractText();
            if (string.IsNullOrWhiteSpace(name)) continue;
            duties.Add(new DutyInfo(
                cfc.RowId,
                name,
                cfc.ContentType.RowId,
                cfc.ClassJobLevelRequired,
                cfc.ContentMemberType.RowId,
                cfc.HighLevelRoulette,
                cfc.NormalRaidRoulette,
                cfc.LevelingRoulette,
                instance.RowId,
                // Type probe 2026-11-25 (a16): InstanceContentType is a RowRef, so read its RowId.
                instance.InstanceContentType.RowId,
                unlock.IsInstanceContentUnlocked(instance)));
        }

        var multiple = new Dictionary<uint, IReadOnlyList<uint>>();
        foreach (var row in data.GetExcelSheet<Sheets.WeeklyBingoMultipleOrder>())
        {
            var ids = new List<uint>();
            foreach (var content in row.Content)
            {
                if (content.RowId != 0) ids.Add(content.RowId);
            }
            multiple[row.RowId] = ids;
        }

        return new DutyCatalog(duties, multiple);
    }

    public static SlotObjective? ObjectiveFor(IDataManager data, uint orderDataRowId)
    {
        var row = data.GetExcelSheet<Sheets.WeeklyBingoOrderData>().GetRowOrDefault(orderDataRowId);
        if (row is not { } order) return null;
        // Type probe 2026-11-25 (a10, a12): Type and Unknown2 are uint, so cast to the int the record takes.
        return new SlotObjective((int)order.Type, order.Data.RowId, (int)order.Unknown2);
    }
}
