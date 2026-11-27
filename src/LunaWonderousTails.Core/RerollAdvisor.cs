namespace LunaWonderousTails.Core;

public enum AdviceKind
{
    Keep,
    Shuffle,
    OddsOnly,
}

public sealed record RerollAdvice(AdviceKind Kind, string? Reason);

/// <summary>Verdict about securing at least one line. Shuffle costs 2 points and needs 3 to 7 stickers (the game's own text: "between three and seven").</summary>
public static class RerollAdvisor
{
    public const int MinStickers = 3;
    public const int MaxStickers = 7;
    public const uint ShuffleCost = 2;

    public static RerollAdvice Decide(OddsResult odds, uint secondChancePoints)
    {
        ArgumentNullException.ThrowIfNull(odds);
        return Decide(odds.StickersPlaced, secondChancePoints, odds.Keep, odds.Shuffle);
    }

    public static RerollAdvice Decide(int stickersPlaced, uint secondChancePoints, LineDistribution keep, LineDistribution shuffle)
    {
        ArgumentNullException.ThrowIfNull(keep);
        ArgumentNullException.ThrowIfNull(shuffle);
        if (stickersPlaced < MinStickers)
            return new RerollAdvice(AdviceKind.OddsOnly, "Shuffle needs 3+ stickers.");
        if (stickersPlaced > MaxStickers)
            return new RerollAdvice(AdviceKind.OddsOnly, "No shuffle at 8+ stickers.");
        if (secondChancePoints < ShuffleCost)
            return new RerollAdvice(AdviceKind.OddsOnly, "Shuffle needs 2 points.");

        // Exact comparison: s1/sT > k1/kT  <=>  s1 * kT > k1 * sT. Largest product is about 1.5e6 * 1.2e4.
        var shuffleSide = shuffle.CountAtLeast(1) * keep.Total;
        var keepSide = keep.CountAtLeast(1) * shuffle.Total;
        return new RerollAdvice(shuffleSide > keepSide ? AdviceKind.Shuffle : AdviceKind.Keep, null);
    }
}
