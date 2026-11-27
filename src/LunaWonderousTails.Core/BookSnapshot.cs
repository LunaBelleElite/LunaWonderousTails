namespace LunaWonderousTails.Core;

/// <summary>Plain copy of the book state read from the game. Compared by value.</summary>
public sealed class BookSnapshot : IEquatable<BookSnapshot>
{
    private readonly SlotStatus[] slots;
    private readonly uint[] orderDataRowIds;

    public BookSnapshot(
        bool hasJournal,
        bool isExpired,
        IReadOnlyList<SlotStatus> slots,
        IReadOnlyList<uint> orderDataRowIds,
        ushort placedMask,
        int stickersPlacedReported,
        uint secondChancePoints)
    {
        ArgumentNullException.ThrowIfNull(slots);
        ArgumentNullException.ThrowIfNull(orderDataRowIds);
        if (slots.Count != Grid.SlotCount)
            throw new ArgumentException($"Expected {Grid.SlotCount} slot statuses.", nameof(slots));
        if (orderDataRowIds.Count != Grid.SlotCount)
            throw new ArgumentException($"Expected {Grid.SlotCount} order data row ids.", nameof(orderDataRowIds));
        HasJournal = hasJournal;
        IsExpired = isExpired;
        this.slots = slots.ToArray();
        this.orderDataRowIds = orderDataRowIds.ToArray();
        PlacedMask = placedMask;
        StickersPlacedReported = stickersPlacedReported;
        SecondChancePoints = secondChancePoints;
    }

    public static BookSnapshot NoJournal { get; } =
        new(false, false, new SlotStatus[Grid.SlotCount], new uint[Grid.SlotCount], 0, 0, 0);

    public bool HasJournal { get; }

    public bool IsExpired { get; }

    public bool IsUsable => HasJournal && !IsExpired;

    public IReadOnlyList<SlotStatus> Slots => slots;

    public IReadOnlyList<uint> OrderDataRowIds => orderDataRowIds;

    /// <summary>The game's own sticker count. The odds use <see cref="PlacedMask"/>, not this.</summary>
    public int StickersPlacedReported { get; }

    public uint SecondChancePoints { get; }

    /// <summary>Bit i set when board cell i (row-major, 0-based) holds a sticker, from the game's sticker flags. Independent of task statuses.</summary>
    public ushort PlacedMask { get; }

    public bool Equals(BookSnapshot? other)
        => other is not null
           && HasJournal == other.HasJournal
           && IsExpired == other.IsExpired
           && PlacedMask == other.PlacedMask
           && StickersPlacedReported == other.StickersPlacedReported
           && SecondChancePoints == other.SecondChancePoints
           && slots.SequenceEqual(other.slots)
           && orderDataRowIds.SequenceEqual(other.orderDataRowIds);

    public override bool Equals(object? obj) => Equals(obj as BookSnapshot);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(HasJournal);
        hash.Add(IsExpired);
        hash.Add(PlacedMask);
        hash.Add(StickersPlacedReported);
        hash.Add(SecondChancePoints);
        foreach (var s in slots) hash.Add(s);
        foreach (var id in orderDataRowIds) hash.Add(id);
        return hash.ToHashCode();
    }
}
