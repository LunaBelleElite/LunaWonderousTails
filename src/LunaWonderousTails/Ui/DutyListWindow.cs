using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Windowing;
using LunaWonderousTails.Core.Duties;

namespace LunaWonderousTails.Ui;

/// <summary>
/// Lists the duties that can fill each open slot, one card per slot. Draws only; the data comes from the controller.
/// While the book is open the window is docked beside it: <see cref="Dock"/> is called every frame with the target
/// rectangle and the window follows it.
/// </summary>
internal sealed class DutyListWindow : Window
{
    /// <summary>Window width before the global UI scale.</summary>
    public const float BaseWidth = 340f;

    // Dalamud's own id for the title-bar menu popup (a private constant in Dalamud's WindowHost, read from its source).
    private const string DalamudMenuPopupName = "WindowSystemContextActions";

    private const float CardPad = 8f;
    private const ImGuiWindowFlags FloatingFlags = ImGuiWindowFlags.NoCollapse;
    private const ImGuiWindowFlags DockedFlags = ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.NoMove | ImGuiWindowFlags.NoResize;

    private readonly DutyListController controller;
    private MoogleTheme.Scope? scope;

    public DutyListWindow(DutyListController controller)
        : base("Luna Wondrous Tails: open slots###LunaWonderousTailsDutyList", FloatingFlags)
    {
        this.controller = controller;
        Undock();
    }

    /// <summary>Follow the book: fixed position and size, no moving, resizing or collapsing.</summary>
    public void Dock(Vector2 position, Vector2 size)
    {
        Flags = DockedFlags;
        Position = position;
        PositionCondition = ImGuiCond.Always;
        // Dalamud multiplies Window.Size by the global scale itself, so hand it the unscaled size.
        Size = size / ImGuiHelpers.GlobalScale;
        SizeCondition = ImGuiCond.Always;
    }

    /// <summary>No book to follow (the window was opened by /lwt with the book closed): a normal movable window.</summary>
    public void Undock()
    {
        Flags = FloatingFlags;
        Position = null;
        PositionCondition = ImGuiCond.None;
        Size = new Vector2(BaseWidth, 420f);
        SizeCondition = ImGuiCond.FirstUseEver;
    }

    public override void PreDraw() => scope = MoogleTheme.PushWindow();

    public override void PostDraw()
    {
        scope?.Dispose();
        scope = null;
    }

    public override void Draw()
    {
        DrawContent();

        // Dalamud opens its title-bar menu popup right after Draw, at ImGui's default spot (where the button was
        // clicked, inside this window's right edge). Ask for it just past the edge instead. Nothing in DrawContent
        // opens a window, so the request is still pending when the popup is drawn.
        if (ImGui.IsPopupOpen(DalamudMenuPopupName))
        {
            var pos = ImGui.GetWindowPos();
            var x = pos.X + ImGui.GetWindowWidth() + 4f * ImGuiHelpers.GlobalScale;
            ImGui.SetNextWindowPos(new Vector2(x, pos.Y), ImGuiCond.Appearing);
        }
    }

    private void DrawContent()
    {
        controller.Refresh(false);

        if (controller.Message is { } message)
            ImGui.TextWrapped(message);

        if (controller.Rows.Count == 0)
        {
            if (controller.Message is null) ImGui.TextWrapped("Every slot has a sticker, kupo!");
            return;
        }

        foreach (var row in controller.Rows) DrawCard(row);
    }

    private static void DrawCard(SlotDutyView row)
    {
        var list = ImGui.GetWindowDrawList();
        var width = ImGui.GetContentRegionAvail().X;
        var topLeft = ImGui.GetCursorScreenPos();
        var pad = CardPad * ImGuiHelpers.GlobalScale;

        // Background goes in channel 0 so it sits behind the content, which is only measured once it is drawn.
        list.ChannelsSplit(2);
        list.ChannelsSetCurrent(1);
        ImGui.BeginGroup();
        ImGui.Dummy(new Vector2(0f, pad * 0.25f));
        ImGui.Indent(pad);
        ImGui.PushTextWrapPos(ImGui.GetCursorPos().X + width - pad * 3f);

        ImGui.TextWrapped(row.Header);
        if (row.Note is { } note) ImGui.TextDisabled(note);
        foreach (var line in row.DutyLines) ImGui.BulletText(line);
        if (row.Roulette is { } roulette)
        {
            DrawBadge($"{roulette} roulette");
            ImGui.TextDisabled(SlotTooltipText.RouletteLine(roulette));
        }

        ImGui.PopTextWrapPos();
        ImGui.Unindent(pad);
        ImGui.Dummy(new Vector2(0f, pad * 0.5f));
        ImGui.EndGroup();

        var bottomRight = new Vector2(topLeft.X + width, ImGui.GetItemRectMax().Y);
        list.ChannelsSetCurrent(0);
        list.AddRectFilled(topLeft, bottomRight, MoogleTheme.Cream, 8f * ImGuiHelpers.GlobalScale);
        list.AddRect(topLeft, bottomRight, MoogleTheme.SoftPink, 8f * ImGuiHelpers.GlobalScale, ImDrawFlags.None, 1.5f);
        MoogleTheme.DrawPomPom(list, topLeft + new Vector2(width - pad * 1.2f, pad * 1.2f), 4f * ImGuiHelpers.GlobalScale);
        list.ChannelsMerge();
    }

    /// <summary>A small moogle-red pill with gold text, drawn in the flow of the window.</summary>
    private static void DrawBadge(string text)
    {
        var list = ImGui.GetWindowDrawList();
        var size = ImGui.CalcTextSize(text);
        var padX = 6f * ImGuiHelpers.GlobalScale;
        var padY = 1f * ImGuiHelpers.GlobalScale;
        var pos = ImGui.GetCursorScreenPos();
        var textPos = MoogleTheme.DrawPill(list, pos, size, padX, padY, MoogleTheme.MoogleRed);
        list.AddText(textPos, MoogleTheme.Gold, text);
        ImGui.Dummy(new Vector2(size.X + padX * 2f, size.Y + padY * 2f));
    }
}
