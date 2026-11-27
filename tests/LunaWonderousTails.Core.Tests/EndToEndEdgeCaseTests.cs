using LunaWonderousTails.Core;
using Xunit;

namespace LunaWonderousTails.Core.Tests;

/// <summary>
/// Why: nothing else drives a real OddsEngine result through RerollAdvisor and OverlayText together.
/// Expected per-million values come from an independent brute force (not from this code's own helpers).
/// </summary>
public class EndToEndEdgeCaseTests
{
    private static long PerMillion(long count, long total) => (long)Math.Round(count * 1_000_000.0 / total);

    private static (OddsResult Odds, RerollAdvice Advice) Run(ushort mask, uint points)
    {
        var odds = new OddsEngine().Compute(mask);
        return (odds, RerollAdvisor.Decide(odds, points));
    }

    [Fact]
    public void TopRowThreeStickers_KeepBeatsShuffle_AndFormatsAllTiers()
    {
        var (odds, advice) = Run(0x0007, 2);
        Assert.Equal(688811, PerMillion(odds.Keep.CountAtLeast(1), odds.Keep.Total));
        Assert.Equal(584615, PerMillion(odds.Shuffle.CountAtLeast(1), odds.Shuffle.Total));
        Assert.Equal(AdviceKind.Keep, advice.Kind);
        Assert.Equal("-10.4%", OverlayText.TierLine(1, odds, advice));
        Assert.Equal("-4.8%", OverlayText.TierLine(2, odds, advice));
        Assert.Equal("-0.1%", OverlayText.TierLine(3, odds, advice));
        Assert.Equal("Don't shuffle (numbers show the change a shuffle makes)", OverlayText.VerdictLine(advice));
    }

    [Fact]
    public void ScatteredThreeStickers_ShuffleBeatsKeep()
    {
        var (odds, advice) = Run(0x0043, 2);
        Assert.Equal(565851, PerMillion(odds.Keep.CountAtLeast(1), odds.Keep.Total));
        Assert.Equal(584615, PerMillion(odds.Shuffle.CountAtLeast(1), odds.Shuffle.Total));
        Assert.Equal(AdviceKind.Shuffle, advice.Kind);
        Assert.Equal("+1.9%", OverlayText.TierLine(1, odds, advice));
        Assert.Equal("-0.1%", OverlayText.TierLine(2, odds, advice));
        Assert.Equal("0.0%", OverlayText.TierLine(3, odds, advice));
        Assert.Equal("Shuffle (numbers show the change a shuffle makes)", OverlayText.VerdictLine(advice));
    }

    [Fact]
    public void OnlyOnePoint_IsOddsOnly_WithPointsReason()
    {
        var (odds, advice) = Run(0x0007, 1);
        Assert.Equal(AdviceKind.OddsOnly, advice.Kind);
        Assert.Equal("Shuffle needs 2 points.", advice.Reason);
        Assert.Equal("68.9%", OverlayText.TierLine(1, odds, advice));
        Assert.Equal("Your current odds. Shuffle needs 2 points.", OverlayText.VerdictLine(advice));
    }

    [Fact]
    public void ZeroStickers_IsOddsOnly_WithStickerReason()
    {
        var (odds, advice) = Run(0x0000, 5);
        Assert.Equal(AdviceKind.OddsOnly, advice.Kind);
        Assert.Equal("Shuffle needs 3+ stickers.", advice.Reason);
        Assert.Equal("Your current odds. Shuffle needs 3+ stickers.", OverlayText.VerdictLine(advice));
        Assert.DoesNotContain("|", OverlayText.TierLine(1, odds, advice));
    }

    [Fact]
    public void OneSticker_IsOddsOnly_ShowingTheCurrentChance()
    {
        var (odds, advice) = Run(0x0001, 5);
        Assert.Equal(AdviceKind.OddsOnly, advice.Kind);
        Assert.Equal("Your current odds. Shuffle needs 3+ stickers.", OverlayText.VerdictLine(advice));
        Assert.Equal("60.7%", OverlayText.TierLine(1, odds, advice));
    }

    [Fact]
    public void SevenStickers_ShowsTheMinusFigureSeenInGame()
    {
        // Seen in game: 7 stickers, "Don't shuffle", 1 Line -11.0%. Mask 0x007F keeps the best 1-line chance of the 7-sticker boards.
        var (odds, advice) = Run(0x007F, 5);
        Assert.Equal(AdviceKind.Keep, advice.Kind);
        Assert.StartsWith("-", OverlayText.TierLine(1, odds, advice));
    }
}
