using System.Collections.Concurrent;

namespace LunaWonderousTails.Core;

public sealed record OddsResult(ushort PlacedMask, int StickersPlaced, LineDistribution Keep, LineDistribution Shuffle);

/// <summary>
/// Exact line odds by full enumeration of all C(16,9) = 11,440 nine-sticker boards. No sampling.
/// Keep (assumption A, unverified): the remaining 9 - n stickers land on uniformly random open slots,
/// so the final board is uniform over the nine-sticker boards that contain the placed mask.
/// Shuffle (assumption B, unverified): the n placed stickers are rearranged uniformly over all C(16,n)
/// boards, then the remaining 9 - n land on uniformly random open slots. Every final board arises from
/// exactly C(9,n) equally likely (arrangement, completion) pairs, so each board is counted with that weight.
/// </summary>
public sealed class OddsEngine
{
    private static readonly ushort[] Boards;
    private static readonly byte[] BoardLines;

    private readonly ConcurrentDictionary<ushort, OddsResult> cache = new();

    static OddsEngine()
    {
        var boards = new List<ushort>(11440);
        for (var mask = 0; mask < 1 << Grid.SlotCount; mask++)
        {
            if (Grid.StickerCount((ushort)mask) == Grid.StickersPerBook) boards.Add((ushort)mask);
        }
        Boards = boards.ToArray();
        BoardLines = new byte[Boards.Length];
        for (var i = 0; i < Boards.Length; i++) BoardLines[i] = (byte)Grid.CountLines(Boards[i]);
    }

    public static IReadOnlyList<ushort> NineStickerBoards => Boards;

    public int CachedCount => cache.Count;

    public OddsResult Compute(ushort placedMask)
    {
        var placed = Grid.StickerCount(placedMask);
        if (placed > Grid.StickersPerBook)
            throw new ArgumentException($"A book holds at most {Grid.StickersPerBook} stickers; the mask has {placed}.", nameof(placedMask));
        return cache.GetOrAdd(placedMask, static mask =>
        {
            var n = Grid.StickerCount(mask);
            return new OddsResult(mask, n, KeepDistribution(mask), ShuffleDistribution(n));
        });
    }

    public static LineDistribution KeepDistribution(ushort placedMask)
    {
        var counts = new long[4];
        for (var i = 0; i < Boards.Length; i++)
        {
            if ((Boards[i] & placedMask) == placedMask) counts[BoardLines[i]]++;
        }
        return new LineDistribution(counts);
    }

    public static LineDistribution ShuffleDistribution(int stickersPlaced)
    {
        if ((uint)stickersPlaced > Grid.StickersPerBook) throw new ArgumentOutOfRangeException(nameof(stickersPlaced));
        var weight = Binomial(Grid.StickersPerBook, stickersPlaced);
        var counts = new long[4];
        for (var i = 0; i < Boards.Length; i++) counts[BoardLines[i]] += weight;
        return new LineDistribution(counts);
    }

    public static long Binomial(int n, int k)
    {
        if (k < 0 || k > n) return 0;
        long result = 1;
        for (var i = 1; i <= k; i++) result = result * (n - k + i) / i;
        return result;
    }
}
