using FFXIVClientStructs.FFXIV.Client.Game.UI;
using LunaWonderousTails.Core;

namespace LunaWonderousTails.Game;

/// <summary>The only code that reads Wondrous Tails state from game memory.</summary>
internal static unsafe class BookReader
{
    public static BookSnapshot Read()
    {
        var ps = PlayerState.Instance();
        if (ps == null || !ps->HasWeeklyBingoJournal) return BookSnapshot.NoJournal;

        var slots = new SlotStatus[Grid.SlotCount];
        var orderIds = new uint[Grid.SlotCount];
        var orderData = ps->WeeklyBingoOrderData;
        var placedMask = 0;
        for (var i = 0; i < Grid.SlotCount; i++)
        {
            slots[i] = Map(ps->GetWeeklyBingoTaskStatus(i));
            orderIds[i] = orderData[i];
            // Sticker flags, not task statuses: sticker cells are random and independent of task slots.
            if (ps->IsWeeklyBingoStickerPlaced(i)) placedMask |= 1 << i;
        }

        return new BookSnapshot(
            true,
            ps->IsWeeklyBingoExpired(),
            slots,
            orderIds,
            (ushort)placedMask,
            ps->WeeklyBingoNumPlacedStickers,
            ps->WeeklyBingoNumSecondChancePoints);
    }

    private static SlotStatus Map(PlayerState.WeeklyBingoTaskStatus status) => status switch
    {
        PlayerState.WeeklyBingoTaskStatus.Open => SlotStatus.Open,
        PlayerState.WeeklyBingoTaskStatus.Claimable => SlotStatus.Claimable,
        PlayerState.WeeklyBingoTaskStatus.Claimed => SlotStatus.Claimed,
        _ => throw new InvalidOperationException($"Unknown WeeklyBingoTaskStatus value {(int)status}."),
    };
}
