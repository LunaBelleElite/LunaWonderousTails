using System.Globalization;
using LunaWonderousTails.Core;

namespace LunaWonderousTails.Core.Tests;

public class OverlayTextTests
{
    [Theory]
    [InlineData(24, 11440, "0.2%")]
    [InlineData(6688, 11440, "58.5%")]
    [InlineData(1, 1, "100.0%")]
    [InlineData(0, 5, "0.0%")]
    public void Percent_has_one_decimal(int count, int total, string expected)
        => Assert.Equal(expected, OverlayText.Percent(count, total));

    [Fact]
    public void Percent_ignores_the_current_culture()
    {
        var saved = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");
            Assert.Equal("58.5%", OverlayText.Percent(6688, 11440));
        }
        finally
        {
            CultureInfo.CurrentCulture = saved;
        }
    }

    [Theory]
    [InlineData(1, "-10.4%")]
    [InlineData(2, "-4.8%")]
    [InlineData(3, "-0.1%")]
    public void Tier_line_shows_the_change_a_shuffle_makes_when_a_verdict_is_offered(int lines, string expected)
    {
        var odds = new OddsEngine().Compute(0x0007);
        var advice = RerollAdvisor.Decide(odds, 2);
        Assert.Equal(expected, OverlayText.TierLine(lines, odds, advice));
    }

    [Fact]
    public void Tier_line_shows_current_odds_when_odds_only()
    {
        var odds = new OddsEngine().Compute(0x0003);
        // 2026-11-26: was Decide(odds, 9), OddsOnly because 2 stickers were below the old 3-sticker minimum.
        // Now OddsOnly comes from having only 1 point; the asserted tier values are unchanged.
        var advice = RerollAdvisor.Decide(odds, 1);
        Assert.Equal("61.1%", OverlayText.TierLine(1, odds, advice));
        Assert.Equal("11.5%", OverlayText.TierLine(2, odds, advice));
        Assert.Equal("0.2%", OverlayText.TierLine(3, odds, advice));
    }

    [Fact]
    public void Verdict_line_keep()
        => Assert.Equal("Don't shuffle (numbers show the change a shuffle makes)",
            OverlayText.VerdictLine(new RerollAdvice(AdviceKind.Keep, null)));

    [Fact]
    public void Verdict_line_shuffle()
        => Assert.Equal("Shuffle (numbers show the change a shuffle makes)",
            OverlayText.VerdictLine(new RerollAdvice(AdviceKind.Shuffle, null)));

    [Fact]
    public void Verdict_line_odds_only_gives_the_reason()
        => Assert.Equal("Your current odds. Shuffle needs 2 points.",
            OverlayText.VerdictLine(new RerollAdvice(AdviceKind.OddsOnly, "Shuffle needs 2 points.")));
}
