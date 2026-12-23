## ADDED Requirements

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
