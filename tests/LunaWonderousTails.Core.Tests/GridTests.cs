using LunaWonderousTails.Core;

namespace LunaWonderousTails.Core.Tests;

public class GridTests
{
    [Fact]
    public void There_are_ten_lines() => Assert.Equal(10, Grid.LineMasks.Count);

    [Fact]
    public void Line_masks_are_four_rows_four_columns_and_two_diagonals()
    {
        ushort[] expected = [0x000F, 0x00F0, 0x0F00, 0xF000, 0x1111, 0x2222, 0x4444, 0x8888, 0x8421, 0x1248];
        Assert.Equal(expected, Grid.LineMasks);
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(0, 3, 3)]
    [InlineData(1, 0, 4)]
    [InlineData(3, 3, 15)]
    public void Slot_index_is_row_times_four_plus_column(int row, int column, int expected)
        => Assert.Equal(expected, Grid.SlotIndex(row, column));

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(4, 0)]
    [InlineData(0, 4)]
    public void Slot_index_rejects_out_of_range(int row, int column)
        => Assert.Throws<ArgumentOutOfRangeException>(() => Grid.SlotIndex(row, column));

    [Theory]
    [InlineData(0x0000, 0)]
    [InlineData(0x000F, 1)]
    [InlineData(0x01FF, 2)]
    [InlineData(0x135F, 3)]
    [InlineData(0x0007, 0)]
    public void Counts_complete_lines(int board, int expected)
        => Assert.Equal(expected, Grid.CountLines((ushort)board));

    [Fact]
    public void Sticker_count_is_the_number_of_set_bits() => Assert.Equal(9, Grid.StickerCount(0x135F));
}
