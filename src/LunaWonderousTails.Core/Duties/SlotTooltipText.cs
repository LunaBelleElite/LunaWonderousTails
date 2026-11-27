namespace LunaWonderousTails.Core.Duties;

/// <summary>Builds the hover tooltip lines for a slot from its duty row.</summary>
public static class SlotTooltipText
{
    public static string RouletteLine(string roulette) => $"Or queue the {roulette} roulette, if it picks a duty that fits.";

    /// <summary>Header, note, up to <paramref name="maxDuties"/> duties, "+N more", then the roulette line. A claimed slot has no view and gets no lines.</summary>
    public static IReadOnlyList<string> Build(SlotDutyView? view, int maxDuties)
    {
        var lines = new List<string>();
        if (view is null) return lines;

        lines.Add(view.Header);
        if (view.Note is { } note) lines.Add(note);
        lines.AddRange(view.DutyLines.Take(maxDuties));
        if (view.DutyLines.Count > maxDuties) lines.Add($"+{view.DutyLines.Count - maxDuties} more");
        if (view.Roulette is { } roulette) lines.Add(RouletteLine(roulette));
        return lines;
    }
}
