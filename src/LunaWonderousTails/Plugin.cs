using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.Interface.Utility;
using Dalamud.IoC;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using LunaWonderousTails.Core;
using LunaWonderousTails.Game;
using LunaWonderousTails.Ui;

namespace LunaWonderousTails;

public sealed class Plugin : IDalamudPlugin
{
    internal const string CommandName = "/lwt";
    private const float DockGapPx = 8f;
    private const string Usage = "/lwt (toggle the duty window) | /lwt snapshot | /lwt orders | /lwt duties | /lwt cells | /lwt addons";

    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; private set; } = null!;
    [PluginService] internal static IPluginLog Log { get; private set; } = null!;
    [PluginService] internal static ICommandManager CommandManager { get; private set; } = null!;
    [PluginService] internal static IDataManager DataManager { get; private set; } = null!;
    [PluginService] internal static IUnlockState UnlockState { get; private set; } = null!;
    [PluginService] internal static IClientState ClientState { get; private set; } = null!;
    [PluginService] internal static IGameGui GameGui { get; private set; } = null!;

    private readonly DiagnosticCommands diagnostics;
    private readonly BookOverlay overlay;
    private readonly WindowSystem windowSystem = new("LunaWonderousTails");
    private readonly DutyListController dutyList;
    private readonly DutyListWindow dutyWindow;
    private readonly SlotHoverTooltip hoverTooltip;
    private readonly VisibilityEdge bookEdge = new();

    public Plugin()
    {
        diagnostics = new DiagnosticCommands(Log, DataManager, UnlockState, ClientState, GameGui);
        overlay = new BookOverlay(PluginInterface, GameGui, Log);
        dutyList = new DutyListController(DataManager, UnlockState, ClientState, Log);
        dutyWindow = new DutyListWindow(dutyList);
        hoverTooltip = new SlotHoverTooltip(GameGui, dutyList);
        windowSystem.AddWindow(dutyWindow);
        PluginInterface.UiBuilder.Draw += OnDraw;
        PluginInterface.UiBuilder.OpenMainUi += ToggleWindow;
        CommandManager.AddHandler(CommandName, new CommandInfo(OnCommand)
        {
            HelpMessage = "Luna Wondrous Tails: toggle the duty window, or diagnostics: " + Usage,
        });
    }

    public void Dispose()
    {
        CommandManager.RemoveHandler(CommandName);
        PluginInterface.UiBuilder.OpenMainUi -= ToggleWindow;
        PluginInterface.UiBuilder.Draw -= OnDraw;
        windowSystem.RemoveAllWindows();
        overlay.Dispose();
    }

    private void ToggleWindow()
    {
        if (!dutyWindow.IsOpen) dutyList.Refresh(true);
        dutyWindow.IsOpen = !dutyWindow.IsOpen;
    }

    private void OnDraw()
    {
        // Follow the book without addon lifecycle events: open on the frame it appears, close when it goes.
        var book = GameGui.GetAddonByName(WeeklyBingoLayout.AddonName);
        var visible = !book.IsNull && book.IsReady && book.IsVisible;
        switch (bookEdge.Update(visible))
        {
            case Edge.Rising:
                dutyList.Refresh(true);
                dutyWindow.IsOpen = true;
                break;
            case Edge.Falling:
                dutyWindow.IsOpen = false;
                break;
        }

        DockWindow(visible);
        windowSystem.Draw();
        hoverTooltip.Draw();
    }

    // Dock beside the book, from its live rectangle, every frame. The book is looked up again each time.
    private void DockWindow(bool bookVisible)
    {
        if (!bookVisible || !BookNodes.TryGetBookRect(GameGui, out var bookPos, out var bookSize))
        {
            dutyWindow.Undock();
            return;
        }

        var viewport = ImGui.GetMainViewport();
        var scale = ImGuiHelpers.GlobalScale;
        var width = DutyListWindow.BaseWidth * scale;
        var left = DockPlacement.LeftEdge(viewport.Pos.X + bookPos.X, bookSize.X, width, DockGapPx * scale, viewport.Pos.X);
        dutyWindow.Dock(new Vector2(left, viewport.Pos.Y + bookPos.Y), new Vector2(width, bookSize.Y));
    }

    private void OnCommand(string command, string arguments)
    {
        try
        {
            var argument = arguments.Trim();
            if (argument.Length == 0)
            {
                ToggleWindow();
                return;
            }

            if (!diagnostics.Run(argument))
                Log.Information("[lwt] Usage: " + Usage);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "[lwt] Command failed.");
        }
    }
}
