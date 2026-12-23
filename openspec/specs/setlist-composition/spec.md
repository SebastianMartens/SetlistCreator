# setlist-composition Specification

## Purpose

The backend rules for putting Songs and Breaks onto a working Setlist, moving them within it, and computing its Total Duration. Adding and the total are implemented in `InMemorySetlistService` (`AddSong`, `AddBreak`, `CalculateTotalDuration`) and delegated to by `LiteDbSetlistService`; moving an item is a method on the model (`Setlist.MoveItem`). Models are `Setlist`, `SetlistItem`, `SetlistItemType`, `Song`. These operations only change the in-memory `Setlist` object passed in; persistence is described in `setlist-persistence`.

## Requirements

### Requirement: Setlist Model
A `Setlist` SHALL have an `Id` (`Guid`, a new random value on creation), a `VenueName` (string, empty by default), an optional `GigDate` (`DateOnly?`) and an ordered list of `SetlistItem`s. A `SetlistItem` SHALL consist of a type (`Song` or `Break`), a name and a duration.

#### Scenario: New setlist defaults
- **WHEN** a `Setlist` is created with no arguments
- **THEN** it has a fresh non-empty id, an empty venue name, no gig date and no items

### Requirement: Adding A Song
`AddSong(setlist, song)` SHALL reject a null setlist or song with `ArgumentNullException` and otherwise append a Setlist Item of type `Song` whose name is the Song's title and whose duration is the Song's duration. The item SHALL NOT retain the Song's id or album name. Adding the same Song (or a Song with the same title) twice is allowed and results in two items.

#### Scenario: Adding an imported song
- **WHEN** a Song titled "Wipe Out" lasting 2:40 is added to a Setlist
- **THEN** the Setlist has a new last item of type Song with name "Wipe Out" and duration 2:40

#### Scenario: Same song twice
- **WHEN** the same Song is added twice
- **THEN** the Setlist contains two separate items for it

### Requirement: Adding A Break
`AddBreak(setlist, name, duration)` SHALL reject a null setlist with `ArgumentNullException`, reject a null/empty/whitespace name with `ArgumentException` ("Break name is required."), and reject a duration of zero or less with `ArgumentOutOfRangeException` ("Duration must be greater than zero."). Otherwise it SHALL append a Setlist Item of type `Break` with the trimmed name and the given duration.

#### Scenario: Valid break
- **WHEN** a break named " Pause " of 10 minutes is added
- **THEN** a last item of type Break with name "Pause" and duration 10:00 is appended

#### Scenario: Invalid break
- **WHEN** a break is added with a whitespace name, or with a duration of zero
- **THEN** `ArgumentException` respectively `ArgumentOutOfRangeException` is thrown and the Setlist is unchanged

### Requirement: Total Duration
`CalculateTotalDuration(setlist)` SHALL reject a null setlist with `ArgumentNullException` and otherwise return the sum of the durations of all Setlist Items, Songs and Breaks alike (zero for an empty Setlist).

#### Scenario: Songs and breaks are summed
- **WHEN** a Setlist has a 3:00 song and a 15:00 break
- **THEN** the total duration is 18:00

### Requirement: Moving A Setlist Item
A `Setlist` SHALL offer `MoveItem(fromIndex, toIndex)`. It moves the item at `fromIndex` so that it ends up at position `toIndex`, while all other items keep their relative order. Items are addressed by position, not by value, because a Setlist can hold the same Song twice (see the Duplicate Song Marker) and equal Setlist Items can't be told apart by value. Songs and Breaks SHALL move in the same way. `fromIndex == toIndex` SHALL leave the order unchanged. An index outside `0` to `Items.Count - 1` SHALL throw `ArgumentOutOfRangeException` and leave the items unchanged; this is a programming error, because the UI disables moves past the ends. The operation only changes the in-memory `Setlist`; saving is the caller's job (see `setlist-persistence`).

#### Scenario: Moving up one position
- **WHEN** a Setlist has items A, B, C and `MoveItem(2, 1)` is called
- **THEN** the items are A, C, B

#### Scenario: Moving down one position
- **WHEN** a Setlist has items A, B, C and `MoveItem(0, 1)` is called
- **THEN** the items are B, A, C

#### Scenario: Others keep their relative order
- **WHEN** a Setlist has items A, B, C, D and `MoveItem(0, 3)` is called
- **THEN** the items are B, C, D, A

#### Scenario: A Break moves like a Song
- **WHEN** a Setlist has Song A, Break X, Song B and `MoveItem(1, 0)` is called
- **THEN** the items are Break X, Song A, Song B

#### Scenario: Same index
- **WHEN** `MoveItem(1, 1)` is called on a Setlist with three items
- **THEN** the order is unchanged

#### Scenario: Index out of range
- **WHEN** `MoveItem(0, 3)` is called on a Setlist with three items, or `MoveItem(-1, 0)`
- **THEN** an `ArgumentOutOfRangeException` is thrown and the items are unchanged
