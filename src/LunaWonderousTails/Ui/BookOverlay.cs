using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.GameFonts;
using Dalamud.Interface.ManagedFontAtlas;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Component.GUI;
using LunaWonderousTails.Core;
using LunaWonderousTails.Game;

namespace LunaWonderousTails.Ui;

/// <summary>
/// Draws the odds over the Wondrous Tails book with Dalamud's ImGui. Read-only: it never writes to a game
/// struct. The addon is looked up again every frame and its pointer is never kept.
/// </summary>
internal sealed unsafe class BookOverlay : IDisposable
{
    // Nominal text size in points. The game's Axis font is baked at 9.6, 12, 14, 18 and 36, so 11 does not
    // exist; 12 is the nearest baked size above it. The label nodes are 16 px tall, which matches 12 pt text.
    private const float FontPt = 12f;
    private const float GapPx = 6f;
    private const float PadXPx = 5f;
    private const float PadYPx = 1f;

    private readonly IUiBuilder uiBuilder;
    private readonly IGameGui gameGui;
    private readonly IPluginLog log;
    private readonly IFontHandle fontHandle;
    private readonly float fontPx;
    private readonly OddsEngine engine = new();

    private BookSnapshot? lastSnapshot;
    private string[]? tierLines;
    private string? verdictLine;
    private bool faulted;
    private bool loggedMissingNode;

    public BookOverlay(IDalamudPluginInterface pluginInterface, IGameGui gameGui, IPluginLog log)
    {
        uiBuilder = pluginInterface.UiBuilder;
        this.gameGui = gameGui;
        this.log = log;
        var style = new GameFontStyle(GameFontFamily.Axis, FontPt);
        fontPx = style.BaseSizePx;
        fontHandle = uiBuilder.FontAtlas.NewGameFontHandle(style);
        uiBuilder.Draw += Draw;
    }

    public void Dispose()
    {
        uiBuilder.Draw -= Draw;
        fontHandle.Dispose();
    }

    private void Draw()
    {
        if (faulted) return;
        try
        {
            DrawCore();
        }
        catch (Exception ex)
        {
            faulted = true;
            log.Error(ex, "[lwt] Overlay disabled after an error. Reload the plugin to retry.");
        }
    }

    private void DrawCore()
    {
        var addonPtr = gameGui.GetAddonByName(WeeklyBingoLayout.AddonName);
        if (addonPtr.IsNull || !addonPtr.IsReady || !addonPtr.IsVisible) return;
        var addon = (AtkUnitBase*)addonPtr.Address;
        if (addon == null) return;

        RefreshText();
        if (tierLines == null || verdictLine == null) return;

        var labels = new AtkResNode*[WeeklyBingoLayout.TierLabelNodeIds.Length];
        for (var k = 0; k < labels.Length; k++)
        {
            labels[k] = BookNodes.FindNode(addon, WeeklyBingoLayout.TierLabelNodeIds[k]);
            if (labels[k] == null)
            {
                if (!loggedMissingNode)
                {
                    loggedMissingNode = true;
                    log.Warning("[lwt] Tier label node {Id} not found in WeeklyBingo; odds not shown.", WeeklyBingoLayout.TierLabelNodeIds[k]);
                }

                return;
            }

            if (!BookNodes.IsShown(labels[k])) return;
        }

        var origin = ImGui.GetMainViewport().Pos;

        // Work out all four pill rectangles first, so the pills can be hidden together.
        // Any visible window drawn in front of the book that overlaps any pill (the Second Chance dialog, a
        // support window, a tooltip) hides all four; they come back when it closes, moves away or the book is raised.
        Span<Vector2> pillPos = stackalloc Vector2[labels.Length + 1];
        Span<ScreenRect> pillRects = stackalloc ScreenRect[labels.Length + 1];
        for (var k = 0; k < labels.Length; k++)
        {
            var scale = BookNodes.EffectiveScale(labels[k]);
            pillPos[k] = origin + new Vector2(
                labels[k]->ScreenX + labels[k]->Width * scale + GapPx * scale,
                labels[k]->ScreenY + (labels[k]->Height * scale - PillHeight(scale)) * 0.5f);
            pillRects[k] = PillRect(tierLines[k], scale, pillPos[k], origin);
        }

        // Above the first tier row: the gap between the guaranteed reward and "1 Line" is empty. Below the
        // third row sits the reward box, which the line covered when it was drawn there.
        var first = labels[0];
        var firstScale = BookNodes.EffectiveScale(first);
        var above = origin + new Vector2(first->ScreenX, first->ScreenY - PillHeight(firstScale) - 2f * firstScale);
        pillPos[labels.Length] = above;
        pillRects[labels.Length] = PillRect(verdictLine, firstScale, above, origin);

        if (FrontWindows.CoversAnyPill(addon, pillRects)) return;

        var list = ImGui.GetBackgroundDrawList();
        ILockedImFont? locked = fontHandle.Available ? fontHandle.Lock() : null;
        try
        {
            for (var k = 0; k < labels.Length; k++)
                DrawPill(list, locked, BookNodes.EffectiveScale(labels[k]), pillPos[k], tierLines[k], MoogleTheme.Gold);

            DrawPill(list, locked, firstScale, above, verdictLine, MoogleTheme.Cream);
        }
        finally
        {
            locked?.Dispose();
        }
    }

    private void RefreshText()
    {
        var snapshot = BookReader.Read();
        if (snapshot.Equals(lastSnapshot)) return;
        lastSnapshot = snapshot;

        if (!snapshot.IsUsable)
        {
            tierLines = null;
            verdictLine = null;
            return;
        }

        var odds = engine.Compute(snapshot.PlacedMask);
        var advice = RerollAdvisor.Decide(odds, snapshot.SecondChancePoints);
        tierLines =
        [
            OverlayText.TierLine(1, odds, advice),
            OverlayText.TierLine(2, odds, advice),
            OverlayText.TierLine(3, odds, advice),
        ];
        verdictLine = OverlayText.VerdictLine(advice);
    }

    /// <summary>A pill's rectangle in screen pixels (without the viewport origin), sized as DrawPill will draw it.</summary>
    private ScreenRect PillRect(string text, float scale, Vector2 pos, Vector2 origin)
    {
        var textSize = Measure(text, scale, fontHandle.Available);
        var width = textSize.X + 2f * PadXPx * scale;
        var height = textSize.Y + 2f * PadYPx * scale;
        return new ScreenRect(pos.X - origin.X, pos.Y - origin.Y, width, height);
    }

    private float PillHeight(float scale) => (fontPx + 2f * PadYPx) * scale;

    /// <summary>Text size as it will be drawn: measured with the game font made current, then scaled by the ratio of drawn size to measured size.</summary>
    private Vector2 Measure(string text, float scale, bool gameFont)
    {
        if (!gameFont) return ImGui.CalcTextSize(text);
        using (fontHandle.Push())
        {
            var measured = ImGui.CalcTextSize(text);
            var ratio = fontPx * scale / ImGui.GetFontSize();
            return measured * ratio;
        }
    }

    private void DrawPill(ImDrawListPtr list, ILockedImFont? locked, float scale, Vector2 pos, string text, uint textColor)
    {
        var textSize = Measure(text, scale, locked != null);
        var padX = PadXPx * scale;
        var padY = PadYPx * scale;
        var textPos = MoogleTheme.DrawPill(list, pos, textSize, padX, padY, MoogleTheme.MoogleRed);
        AddText(list, locked, fontPx * scale, textPos, textColor, text);
    }

    private static void AddText(ImDrawListPtr list, ILockedImFont? locked, float size, Vector2 pos, uint color, string text)
    {
        if (locked != null) list.AddText(locked.ImFont, size, pos, color, text, 0f);
        else list.AddText(pos, color, text);
    }
}
