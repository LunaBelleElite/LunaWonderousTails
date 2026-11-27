namespace LunaWonderousTails.Ui;

/// <summary>
/// Node ids inside the WeeklyBingo addon. These are not published anywhere: they were observed in the user's
/// live window on 2026-11-25 through the earlier node dump, which logged one line per node (prefixed with a bracketed tag and a hash index) into
/// the Dalamud log. The three lines this relies on, verbatim:
///   #54 id=78  type="Text" x=0 y=4 w=216 h=16 parent=77 text="1 Line"
///   #43 id=89  type="Text" x=0 y=4 w=216 h=16 parent=88 text="2 Lines"
///   #32 id=100 type="Text" x=0 y=4 w=216 h=16 parent=99 text="3 Lines"
/// Each label sits in a parent node (77, 88, 99) inside node 62, inside the window root (id 1). The x and y in
/// those lines are relative to the parent, not screen coordinates.
/// </summary>
internal static class WeeklyBingoLayout
{
    public const string AddonName = "WeeklyBingo";

    /// <summary>
    /// Observed 2026-11-27 with /lwt addons: the Second Chance dialog (Retry and Shuffle) is its own window. It was the
    /// only window in the visible list with the dialog open and absent with it closed: x=1366 y=461 scale=1.5.
    /// </summary>
    public const string SecondChanceDialogAddonName = "WeeklyBingoBonusInfo";

    /// <summary>Observed 2026-11-25: the "1 Line" reward tier label.</summary>
    public const uint TierOneLabelNodeId = 78;

    /// <summary>Observed 2026-11-25: the "2 Lines" reward tier label.</summary>
    public const uint TierTwoLabelNodeId = 89;

    /// <summary>Observed 2026-11-25: the "3 Lines" reward tier label.</summary>
    public const uint TierThreeLabelNodeId = 100;

    public static readonly uint[] TierLabelNodeIds = [TierOneLabelNodeId, TierTwoLabelNodeId, TierThreeLabelNodeId];

    /// <summary>
    /// Observed 2026-11-25 in a live dump of the open WeeklyBingo window (addon root x=682 y=182 Scale=1.5, root
    /// size 890x600): the sixteen left-page duty tiles are node ids 12 to 27, type 1006, all in the addon's own
    /// node list, row-major 4x4, so slot index = id - 12 (id 12 is row 1 col 1, id 15 row 1 col 4, id 16 row 2
    /// col 1, id 27 row 4 col 4). Raw size 72x44. Screen positions seen: id 12 at (792,350), id 13 at (900,350),
    /// id 16 at (792,421). ScreenX and ScreenY are final screen pixels.
    /// </summary>
    public const uint FirstTileNodeId = 12;

    /// <summary>Number of left-page duty tiles (ids 12 to 27).</summary>
    public const int TileCount = 16;

    /// <summary>
    /// Observed 2026-11-25 in the same dump: the right-page sticker cells are ids 44 to 59, type 1010, slot = id - 44.
    /// Not used yet.
    /// </summary>
    public const uint FirstStickerCellNodeId = 44;
}
