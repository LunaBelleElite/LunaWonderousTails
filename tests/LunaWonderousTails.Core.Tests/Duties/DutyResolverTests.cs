using LunaWonderousTails.Core.Duties;

namespace LunaWonderousTails.Core.Tests.Duties;

public class DutyResolverTests
{
    private static readonly DutyResolver Resolver = new(DutyRuleIds.Default);

    private static string[] Names(int type, int data, int min = 0, bool includeLocked = false)
    {
        var result = Resolver.Resolve(new SlotObjective(type, (uint)data, min), DutyFixtures.Catalog(), includeLocked);
        Assert.Equal(ResolutionKind.Duties, result.Kind);
        return result.Duties.Select(d => d.Name).ToArray();
    }

    [Fact]
    public void Type0_is_one_specific_instance_content() => Assert.Equal(new[] { "Dungeon Lv16" }, Names(0, 1002));

    [Fact]
    public void Type0_locked_duty_is_hidden() => Assert.Empty(Names(0, 1003));

    [Fact]
    public void Type1_is_dungeons_at_exactly_that_level() => Assert.Equal(new[] { "Dungeon Lv16" }, Names(1, 16));

    [Fact]
    public void Include_locked_shows_locked_duties_too()
        => Assert.Equal(new[] { "Dungeon Lv16", "Dungeon Lv16 Locked" }, Names(1, 16, includeLocked: true));

    [Fact]
    public void Type2_is_dungeons_in_the_level_range() => Assert.Equal(new[] { "Dungeon Lv15", "Dungeon Lv16" }, Names(2, 16, 15));

    [Fact]
    public void Type3_is_instance_content_type() => Assert.Equal(new[] { "Guildhest Lv15" }, Names(3, 7));

    [Fact]
    public void Type4_is_the_listed_instance_contents_sorted_by_level_then_name()
        => Assert.Equal(new[] { "Dungeon Lv15", "Alliance Raid Lv50", "Trial Lv50" }, Names(4, 1));

    [Fact]
    public void Type4_with_a_missing_row_matches_nothing() => Assert.Empty(Names(4, 2));

    [Fact]
    public void Type5_excludes_level_50_and_above_multiples_of_ten()
        => Assert.Equal(new[] { "Dungeon Lv15", "Dungeon Lv16", "Dungeon Lv51" }, Names(5, 60, 1));

    [Fact]
    public void Type6_is_high_level_roulette_dungeons_at_multiples_of_ten()
        => Assert.Equal(new[] { "Dungeon Lv50", "Dungeon Lv60" }, Names(6, 60, 50));

    [Fact]
    public void Type7_is_trials_in_range() => Assert.Equal(new[] { "Trial Lv50", "Trial Lv57" }, Names(7, 60, 50));

    [Fact]
    public void Type8_is_alliance_raids_in_range() => Assert.Equal(new[] { "Alliance Raid Lv50" }, Names(8, 60, 50));

    [Fact]
    public void Type9_is_normal_raid_roulette_raids_in_range() => Assert.Equal(new[] { "Normal Raid Lv50" }, Names(9, 60, 50));

    [Theory]
    [InlineData(60, 50, new[] { "Normal Raid Lv50" })]
    [InlineData(61, 49, new[] { "Normal Raid Lv49", "Normal Raid Lv50", "Normal Raid Lv61" })]
    [InlineData(50, 50, new[] { "Normal Raid Lv50" })]
    public void Type9_excludes_normal_raids_below_min_and_above_data(int data, int min, string[] expected)
        => Assert.Equal(expected, Names(9, data, min));

    [Theory]
    [InlineData(10)]
    [InlineData(-1)]
    [InlineData(255)]
    public void Unknown_types_are_unsupported(int type)
    {
        var result = Resolver.Resolve(new SlotObjective(type, 0, 0), DutyFixtures.Catalog());
        Assert.Equal(ResolutionKind.UnsupportedType, result.Kind);
        Assert.Equal(type, result.Type);
        Assert.Empty(result.Duties);
    }

    [Fact]
    public void Default_rule_ids_are_pinned() => Assert.Equal(new DutyRuleIds(2, 4, 5, 4), DutyRuleIds.Default);

    [Theory]
    [InlineData(1, 16, 0, "Dungeons, Lv 16")]
    [InlineData(2, 16, 15, "Dungeons, Lv 15 to 16")]
    [InlineData(3, 7, 0, "Instance content type 7")]
    [InlineData(4, 1, 0, "One of 5 listed duties")]
    [InlineData(5, 60, 1, "Leveling dungeons, Lv 1 to 60")]
    [InlineData(6, 60, 50, "High-level dungeons, Lv 50 to 60")]
    [InlineData(7, 60, 50, "Trials, Lv 50 to 60")]
    [InlineData(8, 60, 50, "Alliance raids, Lv 50 to 60")]
    [InlineData(9, 60, 50, "Normal raids, Lv 50 to 60")]
    [InlineData(10, 0, 0, "Unsupported duty type 10")]
    public void Describe_names_each_type(int type, int data, int min, string expected)
        => Assert.Equal(expected, Resolver.Describe(new SlotObjective(type, (uint)data, min), DutyFixtures.Catalog()));

    [Fact]
    public void Describe_type0_uses_the_duty_name()
        => Assert.Equal("Dungeon Lv15", Resolver.Describe(new SlotObjective(0, 1001, 0), DutyFixtures.Catalog()));

    [Fact]
    public void Describe_type0_unknown_id_falls_back_to_the_id()
        => Assert.Equal("Duty #424242", Resolver.Describe(new SlotObjective(0, 424242, 0), DutyFixtures.Catalog()));
}
