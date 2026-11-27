using LunaWonderousTails.Core.Duties;

namespace LunaWonderousTails.Core.Tests.Duties;

/// <summary>Synthetic catalog. Ids are invented; content type ids follow DutyRuleIds.Default.</summary>
internal static class DutyFixtures
{
    public static DutyInfo Duty(
        uint cfc, string name, uint contentType, int level, uint instanceContent,
        bool unlocked = true, uint memberType = 3, bool highLevel = false, bool normalRaid = false,
        bool leveling = false, uint instanceContentType = 1)
        => new(cfc, name, contentType, level, memberType, highLevel, normalRaid, leveling,
               instanceContent, instanceContentType, unlocked);

    public static DutyCatalog Catalog() => new(
        [
            Duty(1, "Dungeon Lv15", 2, 15, 1001, leveling: true),
            Duty(2, "Dungeon Lv16", 2, 16, 1002, leveling: true),
            Duty(3, "Dungeon Lv16 Locked", 2, 16, 1003, unlocked: false),
            Duty(4, "Dungeon Lv50", 2, 50, 1004, highLevel: true),
            Duty(5, "Dungeon Lv51", 2, 51, 1005),
            Duty(6, "Dungeon Lv60", 2, 60, 1006, highLevel: true),
            Duty(7, "Dungeon Lv60 No Roulette", 2, 60, 1007),
            Duty(8, "Trial Lv50", 4, 50, 2001),
            Duty(9, "Trial Lv57", 4, 57, 2002),
            Duty(10, "Alliance Raid Lv50", 5, 50, 3001, memberType: 4),
            Duty(11, "Normal Raid Lv50", 5, 50, 3002, normalRaid: true),
            Duty(12, "Raid Lv50 No Roulette", 5, 50, 3003),
            Duty(13, "Guildhest Lv15", 3, 15, 4001, instanceContentType: 7),
            Duty(14, "Normal Raid Lv49", 5, 49, 3004, normalRaid: true),
            Duty(15, "Normal Raid Lv61", 5, 61, 3005, normalRaid: true),
        ],
        new Dictionary<uint, IReadOnlyList<uint>> { [1] = new uint[] { 1001, 2001, 3001, 9999, 1003 } });
}
