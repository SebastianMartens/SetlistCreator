using SetlistCreator.Backend.Models;

namespace SetlistCreator.Backend.Tests;

public sealed class SetlistTests
{
    [Fact]
    public void Moving_an_item_up_one_position_swaps_it_with_the_item_above()
    {
        var setlist = SetlistOf("A", "B", "C");

        setlist.MoveItem(2, 1);

        Assert.Equal(["A", "C", "B"], Names(setlist));
    }

    [Fact]
    public void Moving_an_item_down_one_position_swaps_it_with_the_item_below()
    {
        var setlist = SetlistOf("A", "B", "C");

        setlist.MoveItem(0, 1);

        Assert.Equal(["B", "A", "C"], Names(setlist));
    }

    [Fact]
    public void Moving_an_item_keeps_the_relative_order_of_the_other_items()
    {
        var setlist = SetlistOf("A", "B", "C", "D");

        setlist.MoveItem(0, 3);

        Assert.Equal(["B", "C", "D", "A"], Names(setlist));
    }

    [Fact]
    public void Moving_a_break_works_like_moving_a_song()
    {
        var setlist = new Setlist();
        setlist.Items.Add(Song("A"));
        setlist.Items.Add(SetlistItem.FromBreak("X", TimeSpan.FromMinutes(15)));
        setlist.Items.Add(Song("B"));

        setlist.MoveItem(1, 0);

        Assert.Equal(["X", "A", "B"], Names(setlist));
        Assert.Equal(SetlistItemType.Break, setlist.Items[0].Type);
    }

    [Fact]
    public void Moving_an_item_to_its_own_position_changes_nothing()
    {
        var setlist = SetlistOf("A", "B", "C");

        setlist.MoveItem(1, 1);

        Assert.Equal(["A", "B", "C"], Names(setlist));
    }

    [Fact]
    public void Moving_one_of_two_equal_items_addresses_it_by_position()
    {
        // The same Song can be on a Setlist twice; equal items are told apart by position only.
        var setlist = SetlistOf("A", "B", "A");

        setlist.MoveItem(2, 0);

        Assert.Equal(["A", "A", "B"], Names(setlist));
    }

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(3, 1)]
    [InlineData(1, -1)]
    [InlineData(1, 3)]
    public void Moving_with_an_index_out_of_range_throws_and_leaves_the_items_unchanged(int fromIndex, int toIndex)
    {
        var setlist = SetlistOf("A", "B", "C");

        Assert.Throws<ArgumentOutOfRangeException>(() => setlist.MoveItem(fromIndex, toIndex));

        Assert.Equal(["A", "B", "C"], Names(setlist));
    }

    private static Setlist SetlistOf(params string[] songTitles)
    {
        var setlist = new Setlist();
        foreach (var title in songTitles)
        {
            setlist.Items.Add(Song(title));
        }

        return setlist;
    }

    private static SetlistItem Song(string title) => new(SetlistItemType.Song, title, TimeSpan.FromMinutes(3));

    private static string[] Names(Setlist setlist) => setlist.Items.Select(item => item.Name).ToArray();
}
