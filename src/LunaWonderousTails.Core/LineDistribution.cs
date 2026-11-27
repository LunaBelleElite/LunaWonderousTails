namespace LunaWonderousTails.Core;

/// <summary>Exact outcome counts for exactly 0, 1, 2 and 3 completed lines.</summary>
public sealed class LineDistribution
{
    private readonly long[] counts;

    public LineDistribution(long[] exactCounts)
    {
        ArgumentNullException.ThrowIfNull(exactCounts);
        if (exactCounts.Length != 4)
            throw new ArgumentException("Expected counts for exactly 0, 1, 2 and 3 lines.", nameof(exactCounts));
        foreach (var c in exactCounts)
        {
            if (c < 0) throw new ArgumentException("Counts cannot be negative.", nameof(exactCounts));
        }
        counts = (long[])exactCounts.Clone();
        Total = counts.Sum();
        if (Total == 0) throw new ArgumentException("At least one outcome is required.", nameof(exactCounts));
    }

    public long Total { get; }

    public long Count(int lines) => counts[CheckLines(lines)];

    public long CountAtLeast(int lines)
    {
        CheckLines(lines);
        long sum = 0;
        for (var k = lines; k < 4; k++) sum += counts[k];
        return sum;
    }

    public double Probability(int lines) => (double)Count(lines) / Total;

    public double ProbabilityAtLeast(int lines) => (double)CountAtLeast(lines) / Total;

    private static int CheckLines(int lines)
        => (uint)lines <= 3 ? lines : throw new ArgumentOutOfRangeException(nameof(lines));
}
