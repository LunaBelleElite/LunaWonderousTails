namespace LunaWonderousTails.Core.Tests;

public class DockPlacementTests
{
    [Fact]
    public void Fits_on_the_left_puts_the_window_left_of_the_book() =>
        Assert.Equal(682f - 340f - 8f, DockPlacement.LeftEdge(682f, 1335f, 340f, 8f, 0f));

    [Fact]
    public void Exactly_touching_the_viewport_edge_still_goes_left() =>
        Assert.Equal(0f, DockPlacement.LeftEdge(348f, 1335f, 340f, 8f, 0f));

    [Fact]
    public void Would_go_off_the_left_edge_falls_back_to_the_right_of_the_book() =>
        Assert.Equal(100f + 1335f + 8f, DockPlacement.LeftEdge(100f, 1335f, 340f, 8f, 0f));

    [Fact]
    public void A_viewport_that_starts_right_of_zero_is_respected() =>
        Assert.Equal(1100f + 500f + 8f, DockPlacement.LeftEdge(1100f, 500f, 340f, 8f, 1000f));
}
