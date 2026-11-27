using LunaWonderousTails.Core;
using LunaWonderousTails.Core.Duties;

namespace LunaWonderousTails.Core.Tests.Duties;

public class DutyListBuilderTests
{
    private static readonly DutyResolver Resolver = new(DutyRuleIds.Default);

    // Slot 0 and 6-15 claimed; slot 2 claimable; slots 1, 3, 4, 5 open. Order row for slot i is 100 + i.
    private static BookSnapshot Snapshot()
    {
        var slots = new SlotStatus[16];
        for (var i = 6; i < 16; i++) slots[i] = SlotStatus.Claimed;
        slots[0] = SlotStatus.Claimed;
        slots[2] = SlotStatus.Claimable;
        var orders = Enumerable.Range(0, 16).Select(i => (uint)(100 + i)).ToArray();
        return new BookSnapshot(true, false, slots, orders, 0, 11, 2);
    }

    private static SlotObjective? Lookup(uint orderRow) => orderRow switch
    {
        101 => new SlotObjective(1, 16, 0),
        102 => new SlotObjective(0, 1001, 0),
        103 => new SlotObjective(10, 0, 0),
        104 => null,
        105 => new SlotObjective(7, 70, 60),
        _ => new SlotObjective(1, 15, 0),
    };

    private static IReadOnlyList<SlotDutyView> Build()
        => DutyListBuilder.Build(Snapshot(), Lookup, DutyFixtures.Catalog(), Resolver);

    [Fact]
    public void Claimed_slots_are_not_listed() => Assert.Equal(new[] { 1, 2, 3, 4, 5 }, Build().Select(r => r.SlotIndex));

    [Fact]
    public void Open_slot_lists_unlocked_duties()
    {
        var row = Build()[0];
        Assert.Equal("Slot 2 (row 1, col 2): Dungeons, Lv 16", row.Header);
        Assert.Null(row.Note);
        Assert.Equal(new[] { "Dungeon Lv16 (Lv 16)" }, row.DutyLines);
        Assert.Null(row.UnsupportedType);
    }

    [Fact]
    public void Claimable_slot_says_place_the_sticker()
    {
        var row = Build()[1];
        Assert.Equal("Slot 3 (row 1, col 3): Dungeon Lv15", row.Header);
        Assert.Equal("Duty done: place the sticker.", row.Note);
        Assert.Empty(row.DutyLines);
    }

    [Fact]
    public void Unsupported_type_is_flagged()
    {
        var row = Build()[2];
        Assert.Equal("Slot 4 (row 1, col 4): Unsupported duty type 10", row.Header);
        Assert.Equal("Unsupported duty type 10.", row.Note);
        Assert.Equal(10, row.UnsupportedType);
    }

    [Fact]
    public void Missing_objective_is_reported()
    {
        var row = Build()[3];
        Assert.Equal("Slot 5 (row 2, col 1): Unknown objective", row.Header);
        Assert.Equal("Objective not found in game data.", row.Note);
    }

    [Fact]
    public void Slot_with_no_unlocked_duty_says_so()
    {
        var row = Build()[4];
        Assert.Equal("Slot 6 (row 2, col 2): Trials, Lv 60 to 70", row.Header);
        Assert.Equal("No unlocked duty fits this slot.", row.Note);
        Assert.Empty(row.DutyLines);
    }

    [Theory]
    [InlineData(5, "Leveling")]
    [InlineData(6, "High-level dungeons")]
    [InlineData(7, "Trials")]
    [InlineData(8, "Alliance Raid")]
    [InlineData(9, "Normal Raid")]
    public void Category_slots_name_their_roulette(int type, string roulette)
        => Assert.Equal(roulette, RouletteFor(new SlotObjective(type, 70, 50)));

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void Specific_duty_slots_have_no_roulette(int type)
        => Assert.Null(RouletteFor(new SlotObjective(type, 1001, 0)));

    [Fact]
    public void Open_slot_with_no_matching_duty_still_names_its_roulette()
    {
        var row = Build()[4];
        Assert.Equal("Trials", row.Roulette);
    }

    [Fact]
    public void Claimable_slot_has_no_roulette() => Assert.Null(Build()[1].Roulette);

    // A one-open-slot book whose single open slot has the given objective.
    private static string? RouletteFor(SlotObjective objective)
    {
        var slots = new SlotStatus[16];
        for (var i = 1; i < 16; i++) slots[i] = SlotStatus.Claimed;
        var orders = Enumerable.Range(0, 16).Select(i => (uint)(100 + i)).ToArray();
        var snapshot = new BookSnapshot(true, false, slots, orders, 0, 11, 2);
        var rows = DutyListBuilder.Build(snapshot, _ => objective, DutyFixtures.Catalog(), Resolver);
        return Assert.Single(rows).Roulette;
    }

    [Fact]
    public void No_journal_gives_no_rows()
        => Assert.Empty(DutyListBuilder.Build(BookSnapshot.NoJournal, Lookup, DutyFixtures.Catalog(), Resolver));
}
