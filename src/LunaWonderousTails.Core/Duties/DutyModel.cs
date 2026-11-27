namespace LunaWonderousTails.Core.Duties;

/// <summary>One slot's objective from the WeeklyBingoOrderData row: Type, Data (raw row id or level), Unknown2 (min level).</summary>
public sealed record SlotObjective(int Type, uint Data, int MinLevel);

/// <summary>One ContentFinderCondition row that links to an InstanceContent row, flattened by the plugin.</summary>
public sealed record DutyInfo(
    uint ContentFinderConditionId,
    string Name,
    uint ContentTypeId,
    int LevelRequired,
    uint ContentMemberTypeId,
    bool HighLevelRoulette,
    bool NormalRaidRoulette,
    bool LevelingRoulette,
    uint InstanceContentId,
    uint InstanceContentTypeId,
    bool Unlocked);

public sealed class DutyCatalog
{
    public DutyCatalog(IEnumerable<DutyInfo> duties, IReadOnlyDictionary<uint, IReadOnlyList<uint>> multipleOrders)
    {
        ArgumentNullException.ThrowIfNull(duties);
        ArgumentNullException.ThrowIfNull(multipleOrders);
        Duties = duties.ToList();
        MultipleOrders = multipleOrders;
    }

    public IReadOnlyList<DutyInfo> Duties { get; }

    /// <summary>WeeklyBingoMultipleOrder row id to its InstanceContent row ids.</summary>
    public IReadOnlyDictionary<uint, IReadOnlyList<uint>> MultipleOrders { get; }
}

/// <summary>
/// Sheet ids the rule table depends on. Default is provisional: not yet confirmed
/// against the game's data.
/// </summary>
public sealed record DutyRuleIds(
    uint DungeonContentTypeId,
    uint TrialContentTypeId,
    uint RaidContentTypeId,
    uint AllianceMemberTypeId)
{
    public static DutyRuleIds Default { get; } = new(2, 4, 5, 4);
}

public enum ResolutionKind
{
    Duties,
    UnsupportedType,
}

public sealed record DutyResolution(ResolutionKind Kind, int Type, IReadOnlyList<DutyInfo> Duties);
