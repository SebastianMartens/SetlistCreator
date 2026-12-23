namespace SetlistCreator.Backend.Models;

public sealed class Setlist
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string VenueName { get; set; } = string.Empty;

    public DateOnly? GigDate { get; set; }

    public IList<SetlistItem> Items { get; } = [];

    /// <summary>
    /// Moves the item at <paramref name="fromIndex"/> so that it ends up at <paramref name="toIndex"/>;
    /// the other items keep their relative order. Items are addressed by position, not by value,
    /// because the same Song can be on a Setlist twice and equal items can't be told apart.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">An index is outside <c>0..Items.Count - 1</c>.</exception>
    public void MoveItem(int fromIndex, int toIndex)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(fromIndex);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(fromIndex, Items.Count);
        ArgumentOutOfRangeException.ThrowIfNegative(toIndex);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(toIndex, Items.Count);

        if (fromIndex == toIndex)
        {
            return;
        }

        var item = Items[fromIndex];
        Items.RemoveAt(fromIndex);
        Items.Insert(toIndex, item);
    }
}
