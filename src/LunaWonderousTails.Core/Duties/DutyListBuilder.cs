namespace LunaWonderousTails.Core.Duties;

public sealed record SlotDutyView(int SlotIndex, string Header, string? Note, IReadOnlyList<string> DutyLines, int? UnsupportedType, string? Roulette = null);

public static class DutyListBuilder
{
    // Category slots (types 5-9) can also be filled from the matching roulette. Types 0-4 name specific duties.
    private static string? RouletteFor(int type) => type switch
    {
        5 => "Leveling",
        6 => "High-level dungeons",
        7 => "Trials",
        8 => "Alliance Raid",
        9 => "Normal Raid",
        _ => null,
    };

    public static IReadOnlyList<SlotDutyView> Build(
        BookSnapshot snapshot,
        Func<uint, SlotObjective?> objectiveForOrderRow,
        DutyCatalog catalog,
        DutyResolver resolver)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(objectiveForOrderRow);
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(resolver);

        var rows = new List<SlotDutyView>();
        if (!snapshot.IsUsable) return rows;

        for (var i = 0; i < Grid.SlotCount; i++)
        {
            var status = snapshot.Slots[i];
            if (status == SlotStatus.Claimed) continue;

            var position = $"Slot {i + 1} (row {i / Grid.Size + 1}, col {i % Grid.Size + 1})";
            var objective = objectiveForOrderRow(snapshot.OrderDataRowIds[i]);
            if (objective is null)
            {
                rows.Add(new SlotDutyView(i, $"{position}: Unknown objective", "Objective not found in game data.", [], null));
                continue;
            }

            var header = $"{position}: {resolver.Describe(objective, catalog)}";
            if (status == SlotStatus.Claimable)
            {
                rows.Add(new SlotDutyView(i, header, "Duty done: place the sticker.", [], null));
                continue;
            }

            var result = resolver.Resolve(objective, catalog);
            if (result.Kind == ResolutionKind.UnsupportedType)
            {
                rows.Add(new SlotDutyView(i, header, $"Unsupported duty type {objective.Type}.", [], objective.Type));
                continue;
            }

            if (result.Duties.Count == 0)
            {
                rows.Add(new SlotDutyView(i, header, "No unlocked duty fits this slot.", [], null, RouletteFor(objective.Type)));
                continue;
            }

            rows.Add(new SlotDutyView(i, header, null, result.Duties.Select(d => $"{d.Name} (Lv {d.LevelRequired})").ToList(), null, RouletteFor(objective.Type)));
        }

        return rows;
    }
}
