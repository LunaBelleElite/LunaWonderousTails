namespace LunaWonderousTails.Core.Tests;

public class ScreenRectTests
{
    private static readonly ScreenRect Book = new(1089f, 88f, 1335f, 900f);

    [Fact]
    public void Partial_overlap_intersects() =>
        Assert.True(Book.Intersects(new ScreenRect(1366f, 461f, 780f, 618f)));

    [Fact]
    public void Intersection_is_symmetric() =>
        Assert.True(new ScreenRect(1366f, 461f, 780f, 618f).Intersects(Book));

    [Fact]
    public void Contained_rectangle_intersects() =>
        Assert.True(Book.Intersects(new ScreenRect(1200f, 200f, 10f, 10f)));

    [Fact]
    public void Containing_rectangle_intersects() =>
        Assert.True(new ScreenRect(1200f, 200f, 10f, 10f).Intersects(Book));

    [Fact]
    public void Disjoint_does_not_intersect() =>
        Assert.False(Book.Intersects(new ScreenRect(12f, 998f, 849f, 379f)));

    [Fact]
    public void Touching_right_edge_does_not_intersect() =>
        Assert.False(new ScreenRect(0f, 0f, 100f, 100f).Intersects(new ScreenRect(100f, 0f, 50f, 100f)));

    [Fact]
    public void Touching_left_edge_does_not_intersect() =>
        Assert.False(new ScreenRect(100f, 0f, 50f, 100f).Intersects(new ScreenRect(0f, 0f, 100f, 100f)));

    [Fact]
    public void Touching_bottom_edge_does_not_intersect() =>
        Assert.False(new ScreenRect(0f, 0f, 100f, 100f).Intersects(new ScreenRect(0f, 100f, 100f, 50f)));

    [Fact]
    public void Touching_top_edge_does_not_intersect() =>
        Assert.False(new ScreenRect(0f, 100f, 100f, 50f).Intersects(new ScreenRect(0f, 0f, 100f, 100f)));

    [Fact]
    public void Overlap_by_one_pixel_intersects() =>
        Assert.True(new ScreenRect(0f, 0f, 100f, 100f).Intersects(new ScreenRect(99f, 99f, 50f, 50f)));

    [Fact]
    public void Zero_width_never_intersects() =>
        Assert.False(new ScreenRect(50f, 50f, 0f, 10f).Intersects(new ScreenRect(0f, 0f, 100f, 100f)));

    [Fact]
    public void Zero_height_never_intersects() =>
        Assert.False(new ScreenRect(0f, 0f, 100f, 100f).Intersects(new ScreenRect(50f, 50f, 10f, 0f)));

    [Fact]
    public void Negative_size_never_intersects() =>
        Assert.False(new ScreenRect(50f, 50f, -10f, -10f).Intersects(new ScreenRect(0f, 0f, 100f, 100f)));

    [Fact]
    public void Full_screen_rectangle_intersects_a_pill() =>
        Assert.True(new ScreenRect(0f, 0f, 3840f, 2160f).Intersects(new ScreenRect(2000f, 300f, 200f, 20f)));

    // Tooltip dump 2026-11-27: ItemDetail (1919,698,564,375), Tooltip (1656,610,496.5,36), book (1089,88,1335,900).
    // The pill rectangles below are illustrative sizes (about 200x20 px, like a 1.5x tier pill), not measured positions.
    private static readonly ScreenRect ItemDetail = new(1919f, 698f, 564f, 375f);
    private static readonly ScreenRect Tooltip = new(1656f, 610f, 496.5f, 36f);

    [Fact]
    public void Pill_under_the_item_detail_window_intersects() =>
        Assert.True(new ScreenRect(1900f, 700f, 200f, 20f).Intersects(ItemDetail));

    [Fact]
    public void Pill_under_the_tooltip_strip_intersects() =>
        Assert.True(new ScreenRect(1700f, 615f, 200f, 20f).Intersects(Tooltip));

    [Fact]
    public void Pill_just_below_the_tooltip_strip_and_left_of_the_item_detail_window_intersects_neither()
    {
        var pill = new ScreenRect(1700f, 650f, 200f, 20f);
        Assert.False(pill.Intersects(Tooltip));
        Assert.False(pill.Intersects(ItemDetail));
    }
}
