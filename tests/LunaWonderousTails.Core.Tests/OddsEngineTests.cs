using System.Numerics;
using LunaWonderousTails.Core;

namespace LunaWonderousTails.Core.Tests;

public class OddsEngineTests
{
    [Fact]
    public void There_are_11440_nine_sticker_boards() => Assert.Equal(11440, OddsEngine.NineStickerBoards.Count);

    [Fact]
    public void Global_line_counts_are_pinned()
    {
        var d = OddsEngine.KeepDistribution(0);
        Assert.Equal(11440, d.Total);
        Assert.Equal(4752, d.Count(0));
        Assert.Equal(5480, d.Count(1));
        Assert.Equal(1184, d.Count(2));
        Assert.Equal(24, d.Count(3));
    }

    [Theory]
    [InlineData(0x0000, 11440, 4752, 5480, 1184, 24)] // empty board: every nine-sticker board
    [InlineData(0x0001, 6435, 2526, 3149, 743, 17)]
    [InlineData(0x000F, 792, 0, 558, 228, 6)]         // already holds one full line: never 0 lines
    [InlineData(0x0007, 1716, 534, 918, 258, 6)]
    [InlineData(0x0043, 1716, 745, 788, 179, 4)]
    [InlineData(0x00FF, 8, 0, 0, 8, 0)]              // two full rows, one sticker left: always exactly 2
    [InlineData(0x01FF, 1, 0, 0, 1, 0)]              // full book with 2 lines
    [InlineData(0x135F, 1, 0, 0, 0, 1)]              // full book with 3 lines
    public void Keep_distribution_matches_exact_enumeration(int mask, int total, int c0, int c1, int c2, int c3)
    {
        var d = OddsEngine.KeepDistribution((ushort)mask);
        Assert.Equal(total, d.Total);
        Assert.Equal(c0, d.Count(0));
        Assert.Equal(c1, d.Count(1));
        Assert.Equal(c2, d.Count(2));
        Assert.Equal(c3, d.Count(3));
    }

    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    public void Shuffle_distribution_equals_brute_force_over_every_arrangement_and_completion(int placed)
    {
        var expected = BruteForceShuffle(placed);
        var actual = OddsEngine.ShuffleDistribution(placed);
        Assert.Equal(expected[4], actual.Total);
        for (var k = 0; k < 4; k++) Assert.Equal(expected[k], actual.Count(k));
    }

    [Fact]
    public void Shuffle_with_three_placed_has_the_known_pair_counts()
    {
        var d = OddsEngine.ShuffleDistribution(3);
        Assert.Equal(960960, d.Total);
        Assert.Equal(399168, d.Count(0));
        Assert.Equal(460320, d.Count(1));
        Assert.Equal(99456, d.Count(2));
        Assert.Equal(2016, d.Count(3));
    }

    [Fact]
    public void Compute_caches_by_mask()
    {
        var engine = new OddsEngine();
        var first = engine.Compute(0x0007);
        var second = engine.Compute(0x0007);
        Assert.Same(first, second);
        Assert.Equal(1, engine.CachedCount);
    }

    [Fact]
    public void Compute_rejects_more_than_nine_stickers()
        => Assert.Throws<ArgumentException>(() => new OddsEngine().Compute(0x03FF));

    [Fact]
    public void Compute_reports_sticker_count_and_both_distributions()
    {
        var r = new OddsEngine().Compute(0x0007);
        Assert.Equal(3, r.StickersPlaced);
        Assert.Equal((ushort)0x0007, r.PlacedMask);
        Assert.Equal(1716, r.Keep.Total);
        Assert.Equal(960960, r.Shuffle.Total);
    }

    [Fact]
    public void Probabilities_and_cumulative_counts()
    {
        var d = OddsEngine.KeepDistribution(0);
        Assert.Equal(11440, d.CountAtLeast(0));
        Assert.Equal(6688, d.CountAtLeast(1));
        Assert.Equal(1208, d.CountAtLeast(2));
        Assert.Equal(24, d.CountAtLeast(3));
        Assert.Equal(6688.0 / 11440.0, d.ProbabilityAtLeast(1), 12);
        Assert.Equal(4752.0 / 11440.0, d.Probability(0), 12);
    }

    [Fact]
    public void Line_distribution_rejects_bad_input()
    {
        Assert.Throws<ArgumentException>(() => new LineDistribution(new long[3]));
        Assert.Throws<ArgumentException>(() => new LineDistribution([-1, 1, 0, 0]));
        Assert.Throws<ArgumentException>(() => new LineDistribution(new long[4]));
        Assert.Throws<ArgumentOutOfRangeException>(() => OddsEngine.KeepDistribution(0).Count(4));
    }

    // Returns [count0, count1, count2, count3, total] over every (arrangement, completion) pair.
    private static long[] BruteForceShuffle(int placed)
    {
        var counts = new long[5];
        for (var s = 0; s < 1 << 16; s++)
        {
            if (BitOperations.PopCount((uint)s) != placed) continue;
            var free = ~s & 0xFFFF;
            for (var sub = free; ; sub = (sub - 1) & free)
            {
                if (BitOperations.PopCount((uint)sub) == Grid.StickersPerBook - placed)
                {
                    counts[Grid.CountLines((ushort)(s | sub))]++;
                    counts[4]++;
                }
                if (sub == 0) break;
            }
        }
        return counts;
    }
}
