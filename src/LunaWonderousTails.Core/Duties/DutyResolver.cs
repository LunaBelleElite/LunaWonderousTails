namespace LunaWonderousTails.Core.Duties;

/// <summary>
/// Table-driven: one entry per WeeklyBingoOrderData.Type. Types 0 and 4 follow the sheet schema.
/// Types 1-3 and 5-9 come from one unverified source.
/// </summary>
public sealed class DutyResolver
{
    private readonly IReadOnlyDictionary<int, Rule> rules;

    public DutyResolver(DutyRuleIds ids)
    {
        ArgumentNullException.ThrowIfNull(ids);
        Ids = ids;

        bool Dungeon(DutyInfo d) => d.ContentTypeId == ids.DungeonContentTypeId;

        rules = new Dictionary<int, Rule>
        {
            [0] = new(
                (o, c) => c.Duties.FirstOrDefault(d => d.InstanceContentId == o.Data)?.Name ?? $"Duty #{o.Data}",
                (o, _) => d => d.InstanceContentId == o.Data),
            [1] = new(
                (o, _) => $"Dungeons, Lv {o.Data}",
                (o, _) => d => Dungeon(d) && d.LevelRequired == o.Data),
            [2] = new(
                (o, _) => $"Dungeons, Lv {o.MinLevel} to {o.Data}",
                (o, _) => d => Dungeon(d) && InRange(d, o)),
            [3] = new(
                (o, _) => $"Instance content type {o.Data}",
                (o, _) => d => d.InstanceContentTypeId == o.Data),
            [4] = new(
                (o, c) => $"One of {(c.MultipleOrders.TryGetValue(o.Data, out var list) ? list.Count : 0)} listed duties",
                (o, c) =>
                {
                    var set = c.MultipleOrders.TryGetValue(o.Data, out var list) ? new HashSet<uint>(list) : new HashSet<uint>();
                    return d => set.Contains(d.InstanceContentId);
                }),
            [5] = new(
                (o, _) => $"Leveling dungeons, Lv {o.MinLevel} to {o.Data}",
                (o, _) => d => Dungeon(d) && InRange(d, o) && !(d.LevelRequired >= 50 && d.LevelRequired % 10 == 0)),
            [6] = new(
                (o, _) => $"High-level dungeons, Lv {o.MinLevel} to {o.Data}",
                (o, _) => d => Dungeon(d) && d.HighLevelRoulette && d.LevelRequired % 10 == 0 && InRange(d, o)),
            [7] = new(
                (o, _) => $"Trials, Lv {o.MinLevel} to {o.Data}",
                (o, _) => d => d.ContentTypeId == ids.TrialContentTypeId && InRange(d, o)),
            [8] = new(
                (o, _) => $"Alliance raids, Lv {o.MinLevel} to {o.Data}",
                (o, _) => d => d.ContentTypeId == ids.RaidContentTypeId && d.ContentMemberTypeId == ids.AllianceMemberTypeId && InRange(d, o)),
            [9] = new(
                (o, _) => $"Normal raids, Lv {o.MinLevel} to {o.Data}",
                (o, _) => d => d.NormalRaidRoulette && InRange(d, o)),
        };
    }

    public DutyRuleIds Ids { get; }

    public DutyResolution Resolve(SlotObjective objective, DutyCatalog catalog, bool includeLocked = false)
    {
        ArgumentNullException.ThrowIfNull(objective);
        ArgumentNullException.ThrowIfNull(catalog);
        if (!rules.TryGetValue(objective.Type, out var rule))
            return new DutyResolution(ResolutionKind.UnsupportedType, objective.Type, []);

        var matches = rule.Matcher(objective, catalog);
        var duties = catalog.Duties
            .Where(d => (includeLocked || d.Unlocked) && matches(d))
            .OrderBy(d => d.LevelRequired)
            .ThenBy(d => d.Name, StringComparer.Ordinal)
            .ThenBy(d => d.ContentFinderConditionId)
            .ToList();
        return new DutyResolution(ResolutionKind.Duties, objective.Type, duties);
    }

    public string Describe(SlotObjective objective, DutyCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(objective);
        ArgumentNullException.ThrowIfNull(catalog);
        return rules.TryGetValue(objective.Type, out var rule)
            ? rule.Describe(objective, catalog)
            : $"Unsupported duty type {objective.Type}";
    }

    private static bool InRange(DutyInfo d, SlotObjective o) => d.LevelRequired >= o.MinLevel && d.LevelRequired <= o.Data;

    private sealed record Rule(
        Func<SlotObjective, DutyCatalog, string> Describe,
        Func<SlotObjective, DutyCatalog, Func<DutyInfo, bool>> Matcher);
}
