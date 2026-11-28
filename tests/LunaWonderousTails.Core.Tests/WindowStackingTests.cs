namespace LunaWonderousTails.Core.Tests;

// Placements are from the /lwt addons dumps of 2026-11-27: book alone WeeklyBingo layer 4 index 1; dialog open
// WeeklyBingoBonusInfo 4/0 and WeeklyBingo 4/7; support window SupportDesk 4/1, dialog 4/18, book 4/19.
public class WindowStackingTests
{
    [Fact]
    public void Dialog_at_index_0_is_in_front_of_book_at_index_7() =>
        Assert.True(WindowStacking.IsInFront(4, 0, 4, 7));

    [Fact]
    public void Support_window_is_in_front_of_the_dialog() =>
        Assert.True(WindowStacking.IsInFront(4, 1, 4, 18));

    [Fact]
    public void Support_window_is_in_front_of_the_book() =>
        Assert.True(WindowStacking.IsInFront(4, 1, 4, 19));

    [Fact]
    public void Dialog_is_in_front_of_the_book_when_both_sit_behind_a_support_window() =>
        Assert.True(WindowStacking.IsInFront(4, 18, 4, 19));

    [Fact]
    public void Hud_window_above_the_book_in_the_list_is_in_front_when_its_index_is_lower() =>
        Assert.True(WindowStacking.IsInFront(4, 0, 4, 1));

    [Fact]
    public void Hud_window_below_the_book_in_the_list_is_behind() =>
        Assert.False(WindowStacking.IsInFront(4, 2, 4, 1));

    [Fact]
    public void Chat_window_behind_the_dialog_book_is_not_in_front_of_the_dialog() =>
        Assert.False(WindowStacking.IsInFront(4, 7, 4, 0));

    [Fact]
    public void The_same_slot_is_not_in_front_of_itself() =>
        Assert.False(WindowStacking.IsInFront(4, 1, 4, 1));

    [Fact]
    public void Higher_layer_is_in_front_whatever_the_index() =>
        Assert.True(WindowStacking.IsInFront(10, 50, 4, 0));

    [Fact]
    public void Cursor_layer_is_in_front() =>
        Assert.True(WindowStacking.IsInFront(12, 0, 4, 1));

    [Fact]
    public void Lower_layer_full_screen_window_is_behind_whatever_the_index() =>
        Assert.False(WindowStacking.IsInFront(0, 0, 4, 19));

    [Fact]
    public void Layer_one_window_is_behind() =>
        Assert.False(WindowStacking.IsInFront(1, 0, 4, 1));

    // Tooltip dump 2026-11-27: ItemDetail 5/0, Tooltip 5/1, book 4/17.
    [Fact]
    public void Item_detail_on_layer_5_is_in_front_of_the_book() =>
        Assert.True(WindowStacking.IsInFront(5, 0, 4, 17));

    [Fact]
    public void Tooltip_on_layer_5_is_in_front_of_the_book() =>
        Assert.True(WindowStacking.IsInFront(5, 1, 4, 17));
}
