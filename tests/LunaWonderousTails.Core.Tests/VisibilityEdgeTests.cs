namespace LunaWonderousTails.Core.Tests;

public class VisibilityEdgeTests
{
    [Fact]
    public void First_hidden_frame_is_no_edge() => Assert.Equal(Edge.None, new VisibilityEdge().Update(false));

    [Fact]
    public void First_visible_frame_is_a_rising_edge() => Assert.Equal(Edge.Rising, new VisibilityEdge().Update(true));

    [Fact]
    public void Staying_visible_is_no_edge()
    {
        var e = new VisibilityEdge();
        e.Update(true);
        Assert.Equal(Edge.None, e.Update(true));
    }

    [Fact]
    public void Going_hidden_is_a_falling_edge()
    {
        var e = new VisibilityEdge();
        e.Update(true);
        Assert.Equal(Edge.Falling, e.Update(false));
        Assert.Equal(Edge.None, e.Update(false));
    }

    [Fact]
    public void Reappearing_is_a_second_rising_edge()
    {
        var e = new VisibilityEdge();
        e.Update(true);
        e.Update(false);
        Assert.Equal(Edge.Rising, e.Update(true));
    }
}
