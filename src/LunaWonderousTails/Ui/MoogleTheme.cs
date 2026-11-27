using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace LunaWonderousTails.Ui;

/// <summary>
/// One shared palette: 'pom-pom' (cream, soft pink, moogle red, gold) mixed with 'book' (parchment and ink).
/// Colours are ABGR (0xAABBGGRR). All information text stays ink on a pale panel, or gold or cream on moogle red.
/// </summary>
internal static class MoogleTheme
{
    // Pom-pom side.
    public const uint Cream = 0xFFE1F6FF;      // RGB 255,246,225
    public const uint SoftPink = 0xFFE0D6FF;   // RGB 255,214,224
    public const uint MoogleRed = 0xFF3420A8;  // RGB 168,32,52
    public const uint Gold = 0xFF40D0FF;       // RGB 255,208,64

    // Book side.
    public const uint Parchment = 0xFFC8E8F4;      // RGB 244,232,200
    public const uint ParchmentDark = 0xFFA8D0E2;  // RGB 226,208,168
    public const uint Ink = 0xFF1E2636;            // RGB 54,38,30
    public const uint InkSoft = 0xFF283246;        // RGB 70,50,40, still readable on parchment and cream

    /// <summary>Pushes the window colours and style vars. Dispose pops them. Call before Begin, pop after End.</summary>
    public static Scope PushWindow()
    {
        ImGui.PushStyleColor(ImGuiCol.Text, Ink);
        ImGui.PushStyleColor(ImGuiCol.TextDisabled, InkSoft);
        ImGui.PushStyleColor(ImGuiCol.WindowBg, Parchment);
        ImGui.PushStyleColor(ImGuiCol.Border, MoogleRed);
        ImGui.PushStyleColor(ImGuiCol.TitleBg, SoftPink);
        ImGui.PushStyleColor(ImGuiCol.TitleBgActive, SoftPink);
        ImGui.PushStyleColor(ImGuiCol.TitleBgCollapsed, SoftPink);
        ImGui.PushStyleColor(ImGuiCol.ScrollbarBg, ParchmentDark);
        ImGui.PushStyleColor(ImGuiCol.ScrollbarGrab, MoogleRed);
        ImGui.PushStyleColor(ImGuiCol.Separator, ParchmentDark);
        // The title-bar menu is a popup that would keep Dalamud's dark background under our ink text.
        ImGui.PushStyleColor(ImGuiCol.PopupBg, Cream);
        ImGui.PushStyleColor(ImGuiCol.FrameBg, ParchmentDark);
        ImGui.PushStyleColor(ImGuiCol.FrameBgHovered, SoftPink);
        ImGui.PushStyleColor(ImGuiCol.FrameBgActive, SoftPink);
        ImGui.PushStyleColor(ImGuiCol.Button, SoftPink);
        ImGui.PushStyleColor(ImGuiCol.ButtonHovered, Gold);
        ImGui.PushStyleColor(ImGuiCol.ButtonActive, Gold);
        ImGui.PushStyleColor(ImGuiCol.CheckMark, MoogleRed);
        ImGui.PushStyleColor(ImGuiCol.SliderGrab, MoogleRed);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding, 10f);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 2f);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(10f, 10f));
        ImGui.PushStyleVar(ImGuiStyleVar.ScrollbarRounding, 8f);
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new Vector2(8f, 8f));
        return new Scope(19, 5);
    }

    /// <summary>Pushes the tooltip colours and style vars (tooltips are windows with a popup background).</summary>
    public static Scope PushTooltip()
    {
        ImGui.PushStyleColor(ImGuiCol.Text, Ink);
        ImGui.PushStyleColor(ImGuiCol.TextDisabled, InkSoft);
        ImGui.PushStyleColor(ImGuiCol.PopupBg, Cream);
        ImGui.PushStyleColor(ImGuiCol.WindowBg, Cream);
        ImGui.PushStyleColor(ImGuiCol.Border, MoogleRed);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding, 8f);
        ImGui.PushStyleVar(ImGuiStyleVar.PopupRounding, 8f);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 1.5f);
        ImGui.PushStyleVar(ImGuiStyleVar.PopupBorderSize, 1.5f);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(10f, 8f));
        return new Scope(5, 5);
    }

    /// <summary>A small pom-pom: a soft pink ball with a gold-ringed cream highlight.</summary>
    public static void DrawPomPom(ImDrawListPtr list, Vector2 center, float radius)
    {
        list.AddCircleFilled(center, radius, MoogleRed);
        list.AddCircleFilled(center, radius * 0.72f, SoftPink);
        list.AddCircleFilled(center + new Vector2(-radius * 0.2f, -radius * 0.2f), radius * 0.28f, Cream);
    }

    /// <summary>Draws a rounded pill behind text of the given size. Returns where the text should start.</summary>
    public static Vector2 DrawPill(ImDrawListPtr list, Vector2 pos, Vector2 textSize, float padX, float padY, uint background)
    {
        var size = new Vector2(textSize.X + padX * 2f, textSize.Y + padY * 2f);
        list.AddRectFilled(pos, pos + size, background, size.Y * 0.5f);
        return pos + new Vector2(padX, padY);
    }

    /// <summary>Pops what a Push call pushed.</summary>
    public readonly struct Scope(int colors, int vars) : IDisposable
    {
        public void Dispose()
        {
            ImGui.PopStyleVar(vars);
            ImGui.PopStyleColor(colors);
        }
    }
}
