using LunaWonderousTails.Core;

namespace LunaWonderousTails.Core.Tests;

public class RerollAdvisorTests
{
    private static readonly LineDistribution Global = OddsEngine.KeepDistribution(0);

    // The game's own text: shuffle is "only available when current seal count is between three and seven".
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void Fewer_than_three_stickers_gives_odds_only(int placed)
    {
        var advice = RerollAdvisor.Decide(placed, 5, Global, Global);
        Assert.Equal(AdviceKind.OddsOnly, advice.Kind);
        Assert.Equal("Shuffle needs 3+ stickers.", advice.Reason);
    }

    // Boards with one or two stickers stay odds-only even when a shuffle would plainly be better or worse.
    [Theory]
    [InlineData(0x0001)]
    [InlineData(0x0010)]
    [InlineData(0x0003)]
    [InlineData(0x0102)]
    public void One_or_two_real_stickers_never_get_a_verdict(int mask)
        => Assert.Equal(AdviceKind.OddsOnly, RerollAdvisor.Decide(new OddsEngine().Compute((ushort)mask), 2).Kind);

    [Fact]
    public void Three_stickers_is_the_first_to_get_a_verdict()
        => Assert.NotEqual(AdviceKind.OddsOnly, RerollAdvisor.Decide(new OddsEngine().Compute(0x0007), 2).Kind);

    [Fact]
    public void Three_stickers_without_points_is_odds_only_for_points()
    {
        var advice = RerollAdvisor.Decide(new OddsEngine().Compute(0x0007), 1);
        Assert.Equal(AdviceKind.OddsOnly, advice.Kind);
        Assert.Equal("Shuffle needs 2 points.", advice.Reason);
    }

    [Fact]
    public void Eight_stickers_do_not_shuffle_but_seven_do()
    {
        Assert.NotEqual(AdviceKind.OddsOnly, RerollAdvisor.Decide(new OddsEngine().Compute(0x0877), 2).Kind);
        Assert.Equal(AdviceKind.OddsOnly, RerollAdvisor.Decide(new OddsEngine().Compute(0x08FF), 2).Kind);
    }

    [Theory]
    [InlineData(8)]
    [InlineData(9)]
    public void Eight_or_more_stickers_gives_odds_only(int placed)
    {
        var advice = RerollAdvisor.Decide(placed, 5, Global, Global);
        Assert.Equal(AdviceKind.OddsOnly, advice.Kind);
        Assert.Equal("No shuffle at 8+ stickers.", advice.Reason);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void Fewer_than_two_points_gives_odds_only(int points)
    {
        var advice = RerollAdvisor.Decide(5, (uint)points, Global, Global);
        Assert.Equal(AdviceKind.OddsOnly, advice.Kind);
        Assert.Equal("Shuffle needs 2 points.", advice.Reason);
    }

    [Fact]
    public void Keep_when_keeping_is_better()
    {
        // 0x0007: keep P(>=1) = 1182/1716 = 68.9%, shuffle 6688/11440 = 58.5%.
        var advice = RerollAdvisor.Decide(new OddsEngine().Compute(0x0007), 2);
        Assert.Equal(AdviceKind.Keep, advice.Kind);
        Assert.Null(advice.Reason);
    }

    [Fact]
    public void Shuffle_when_shuffling_is_better()
    {
        // 0x0043: keep P(>=1) = 971/1716 = 56.6% < 58.5%.
        var advice = RerollAdvisor.Decide(new OddsEngine().Compute(0x0043), 2);
        Assert.Equal(AdviceKind.Shuffle, advice.Kind);
        Assert.Null(advice.Reason);
    }

    [Fact]
    public void Tie_means_keep()
    {
        var advice = RerollAdvisor.Decide(5, 2, new LineDistribution([1, 1, 0, 0]), new LineDistribution([2, 2, 0, 0]));
        Assert.Equal(AdviceKind.Keep, advice.Kind);
    }

    [Fact]
    public void Seven_stickers_still_gets_a_verdict_keep()
        => Assert.Equal(AdviceKind.Keep, RerollAdvisor.Decide(new OddsEngine().Compute(0x007F), 2).Kind);

    [Fact]
    public void Seven_stickers_still_gets_a_verdict_shuffle()
        // 0x0877: keep P(>=1) = 19/36 = 52.8% < 58.5%.
        => Assert.Equal(AdviceKind.Shuffle, RerollAdvisor.Decide(new OddsEngine().Compute(0x0877), 2).Kind);
}
