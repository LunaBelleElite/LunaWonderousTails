using LunaWonderousTails.Core;

namespace LunaWonderousTails.Core.Tests;

public class BookSnapshotTests
{
    private static SlotStatus[] Statuses(params int[] claimed)
    {
        var s = new SlotStatus[16];
        foreach (var i in claimed) s[i] = SlotStatus.Claimed;
        return s;
    }

    private static uint[] Orders() => Enumerable.Range(1, 16).Select(i => (uint)i).ToArray();

    private static BookSnapshot Make(SlotStatus[]? slots = null, uint points = 2, bool journal = true, bool expired = false, ushort mask = 0x0007)
        => new(journal, expired, slots ?? Statuses(0, 1, 2), Orders(), mask, 3, points);

    [Fact]
    public void Equal_when_every_field_matches()
    {
        var a = Make();
        var b = Make();
        Assert.Equal(a, b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void Differs_when_one_slot_differs() => Assert.NotEqual(Make(), Make(Statuses(0, 1, 3)));

    [Fact]
    public void Differs_when_points_differ() => Assert.NotEqual(Make(points: 2), Make(points: 3));

    [Fact]
    public void No_journal_is_not_usable() => Assert.False(BookSnapshot.NoJournal.IsUsable);

    [Fact]
    public void Expired_is_not_usable() => Assert.False(Make(expired: true).IsUsable);

    [Fact]
    public void Active_journal_is_usable() => Assert.True(Make().IsUsable);

    [Fact]
    public void Placed_mask_is_the_one_given_not_derived_from_statuses()
        => Assert.Equal((ushort)0x0801, Make(Statuses(6, 7), mask: 0x0801).PlacedMask);

    [Fact]
    public void Differs_when_only_the_mask_differs()
    {
        var a = Make(mask: 0x0801);
        var b = Make(mask: 0x00C0);
        Assert.NotEqual(a, b);
        Assert.NotEqual(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void Odds_follow_the_sticker_mask_not_the_claimed_tasks()
    {
        // Literals from an independent python brute force over the 3432 nine-sticker boards holding each mask.
        var engine = new OddsEngine();
        var fromStickers = engine.Compute(Make(Statuses(6, 7), mask: 0x0801).PlacedMask).Keep;
        var fromTasks = engine.Compute(Make(Statuses(6, 7), mask: 0x00C0).PlacedMask).Keep;
        Assert.Equal(new long[] { 1513, 1594, 319, 6 }, Enumerable.Range(0, 4).Select(fromStickers.Count).ToArray());
        Assert.Equal(new long[] { 1334, 1702, 388, 8 }, Enumerable.Range(0, 4).Select(fromTasks.Count).ToArray());
    }

    [Fact]
    public void Rejects_wrong_lengths()
    {
        Assert.Throws<ArgumentException>(() => new BookSnapshot(true, false, new SlotStatus[15], Orders(), 0, 0, 0));
        Assert.Throws<ArgumentException>(() => new BookSnapshot(true, false, new SlotStatus[16], new uint[15], 0, 0, 0));
    }
}
