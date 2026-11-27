using System.Numerics;

namespace LunaWonderousTails.Core;

/// <summary>The 4x4 Wondrous Tails board. Slot index = row * 4 + column, 0-based.</summary>
public static class Grid
{
    public const int Size = 4;
    public const int SlotCount = 16;
    public const int StickersPerBook = 9;
    public const int LineCount = 10;

    public static IReadOnlyList<ushort> LineMasks { get; } = BuildLineMasks();

    public static int SlotIndex(int row, int column)
    {
        if ((uint)row >= Size) throw new ArgumentOutOfRangeException(nameof(row));
        if ((uint)column >= Size) throw new ArgumentOutOfRangeException(nameof(column));
        return row * Size + column;
    }

    public static int CountLines(ushort board)
    {
        var count = 0;
        foreach (var line in LineMasks)
        {
            if ((board & line) == line) count++;
        }
        return count;
    }

    public static int StickerCount(ushort board) => BitOperations.PopCount(board);

    private static ushort[] BuildLineMasks()
    {
        var masks = new List<ushort>(LineCount);
        for (var row = 0; row < Size; row++)
        {
            var mask = 0;
            for (var column = 0; column < Size; column++) mask |= 1 << SlotIndex(row, column);
            masks.Add((ushort)mask);
        }
        for (var column = 0; column < Size; column++)
        {
            var mask = 0;
            for (var row = 0; row < Size; row++) mask |= 1 << SlotIndex(row, column);
            masks.Add((ushort)mask);
        }
        var diagonal = 0;
        var antiDiagonal = 0;
        for (var i = 0; i < Size; i++)
        {
            diagonal |= 1 << SlotIndex(i, i);
            antiDiagonal |= 1 << SlotIndex(i, Size - 1 - i);
        }
        masks.Add((ushort)diagonal);
        masks.Add((ushort)antiDiagonal);
        return masks.ToArray();
    }
}
