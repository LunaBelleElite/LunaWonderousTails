using System.Globalization;

namespace LunaWonderousTails.Core;

/// <summary>
/// Text drawn on the book. With a verdict, tier k shows how a shuffle changes P(at least k lines). The shuffle average
/// alone never changes with the board, so it is not shown. The wording is provisional.
/// </summary>
public static class OverlayText
{
    public static string Percent(long count, long total) => Percent((double)count / total);

    public static string Percent(double probability)
        => (probability * 100.0).ToString("0.0", CultureInfo.InvariantCulture) + "%";

    /// <summary>
    /// With a verdict, the change a shuffle makes to the chance of at least <paramref name="lines"/> lines, in points
    /// (shuffle minus now), so a plus sign means a shuffle helps. Without a verdict, the current chance.
    /// </summary>
    public static string TierLine(int lines, OddsResult odds, RerollAdvice advice)
    {
        ArgumentNullException.ThrowIfNull(odds);
        ArgumentNullException.ThrowIfNull(advice);
        var now = (double)odds.Keep.CountAtLeast(lines) / odds.Keep.Total;
        if (advice.Kind == AdviceKind.OddsOnly) return Percent(now);
        var after = (double)odds.Shuffle.CountAtLeast(lines) / odds.Shuffle.Total;
        var points = Math.Round((after - now) * 100.0, 1);
        if (points == 0) return "0.0%";
        return points.ToString("+0.0;-0.0", CultureInfo.InvariantCulture) + "%";
    }

    public static string VerdictLine(RerollAdvice advice)
    {
        ArgumentNullException.ThrowIfNull(advice);
        return advice.Kind switch
        {
            AdviceKind.Keep => "Don't shuffle (numbers show the change a shuffle makes)",
            AdviceKind.Shuffle => "Shuffle (numbers show the change a shuffle makes)",
            _ => $"Your current odds. {advice.Reason}",
        };
    }
}
