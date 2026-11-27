using System.Numerics;

namespace LunaWonderousTails.Core.Tests;

public class SlotHitTests
{
    private static readonly SlotRect[] Rects =
    [
        new(0, 100f, 200f, 172f, 244f),
        new(1, 208f, 200f, 280f, 244f),
    ];

    [Fact]
    public void Point_inside_returns_that_slot() => Assert.Equal(1, SlotHit.Find(new Vector2(250f, 220f), Rects));

    [Fact]
    public void Top_left_corner_is_inside() => Assert.Equal(0, SlotHit.Find(new Vector2(100f, 200f), Rects));

    [Fact]
    public void Bottom_right_corner_is_outside() => Assert.Null(SlotHit.Find(new Vector2(172f, 244f), Rects));

    [Fact]
    public void Just_inside_bottom_right_hits() => Assert.Equal(0, SlotHit.Find(new Vector2(171.9f, 243.9f), Rects));

    [Fact]
    public void Gap_between_tiles_is_no_hit() => Assert.Null(SlotHit.Find(new Vector2(190f, 220f), Rects));

    [Fact]
    public void Empty_list_is_no_hit() => Assert.Null(SlotHit.Find(new Vector2(1f, 1f), []));

    [Fact]
    public void Slot_number_comes_from_the_rect_not_the_position()
    {
        SlotRect[] rects = [new(7, 0f, 0f, 10f, 10f)];
        Assert.Equal(7, SlotHit.Find(new Vector2(5f, 5f), rects));
    }
}
