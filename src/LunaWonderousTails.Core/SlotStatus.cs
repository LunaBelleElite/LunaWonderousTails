namespace LunaWonderousTails.Core;

/// <summary>Mirror of the game's per-slot state. Claimable = duty done, sticker not yet placed.</summary>
public enum SlotStatus
{
    Open,
    Claimable,
    Claimed,
}
