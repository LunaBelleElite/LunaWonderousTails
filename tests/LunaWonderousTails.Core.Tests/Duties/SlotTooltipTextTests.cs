using LunaWonderousTails.Core.Duties;

namespace LunaWonderousTails.Core.Tests.Duties;

public class SlotTooltipTextTests
{
    private const string Header = "Slot 2 (row 1, col 2): Any dungeon";

    private static string[] Duties(int n) => Enumerable.Range(1, n).Select(i => $"Duty {i} (Lv {i})").ToArray();

    [Fact]
    public void Claimed_slot_has_no_view_and_no_lines() => Assert.Empty(SlotTooltipText.Build(null, 12));

    [Fact]
    public void Claimable_slot_shows_header_then_place_the_sticker()
    {
        var view = new SlotDutyView(1, Header, "Duty done: place the sticker.", [], null);
        Assert.Equal([Header, "Duty done: place the sticker."], SlotTooltipText.Build(view, 12));
    }

    [Fact]
    public void Open_slot_lists_header_duties_in_order()
    {
        var view = new SlotDutyView(1, Header, null, Duties(2), null);
        Assert.Equal([Header, "Duty 1 (Lv 1)", "Duty 2 (Lv 2)"], SlotTooltipText.Build(view, 12));
    }

    [Fact]
    public void Exactly_at_the_cap_has_no_more_line()
    {
        var lines = SlotTooltipText.Build(new SlotDutyView(1, Header, null, Duties(12), null), 12);
        Assert.Equal(13, lines.Count);
        Assert.Equal("Duty 12 (Lv 12)", lines[^1]);
    }

    [Fact]
    public void Over_the_cap_truncates_and_counts_the_rest()
    {
        var lines = SlotTooltipText.Build(new SlotDutyView(1, Header, null, Duties(15), null), 12);
        Assert.Equal(14, lines.Count);
        Assert.Equal("Duty 12 (Lv 12)", lines[12]);
        Assert.Equal("+3 more", lines[13]);
    }

    [Fact]
    public void Roulette_line_comes_last_after_the_more_line()
    {
        var lines = SlotTooltipText.Build(new SlotDutyView(1, Header, null, Duties(13), null, "Trials"), 12);
        Assert.Equal("+1 more", lines[^2]);
        Assert.Equal("Or queue the Trials roulette, if it picks a duty that fits.", lines[^1]);
    }

    [Fact]
    public void Note_without_duties_is_shown_and_roulette_follows()
    {
        var view = new SlotDutyView(1, Header, "No unlocked duty fits this slot.", [], null, "Leveling");
        Assert.Equal([Header, "No unlocked duty fits this slot.", "Or queue the Leveling roulette, if it picks a duty that fits."], SlotTooltipText.Build(view, 12));
    }
}
