## MODIFIED Requirements

### Requirement: Builder Page And Working Setlist
The Web app SHALL expose the builder at `/` (Interactive Server render mode, page title "Surfits Setlists", heading "Surfits Setlists"). Opening it without a `setlistId` query parameter SHALL start a new working Setlist (new id, no items, empty venue, no date) that is not stored until the first autosave. The page SHALL have two panels: a "Current setlist" panel and an add panel. The add panel holds the three add forms in this order: "Album song" (the song search and the album/song drop-downs), "Manual song" and "Break".
- On wide screens (1024 px and up), the add panel SHALL be the left column and the "Current setlist" panel the right column. All three add forms SHALL be visible at the same time as the current setlist, without any click to reveal them: no side panel, no tabs and no button that opens a form.
- On narrower screens, the "Current setlist" panel SHALL come first and the add panel below it, with one add form shown at a time (see "Add Form Switch On Narrow Screens").

#### Scenario: Fresh builder
- **WHEN** a person opens `/`
- **THEN** the "Current setlist" panel shows empty "Venue name" and "Gig date" fields, "No items added yet." and a total duration of 00:00, and nothing has been written to the database yet

#### Scenario: Everything visible on a wide screen
- **WHEN** a person opens `/` in a window 1440 px wide
- **THEN** the song search, the manual song form, the break form and the current setlist are all visible without any further click

#### Scenario: Builder on a phone
- **WHEN** a person opens `/` in a viewport 360 px wide
- **THEN** the "Current setlist" panel is shown full width above the add panel, and the shown form and its buttons can be used without sideways scrolling

### Requirement: Adding Songs From An Album
When no search text is entered, the "Album song" form in the add panel SHALL show an "Album" drop-down listing all Imported Albums (in library order) with the first album preselected, and a "Song" drop-down listing the selected album's songs with their durations (`Title (mm:ss)`) with the first song preselected. Changing the album SHALL reload the song list. "Add selected song" SHALL append the selected Song to the working Setlist and autosave. If no song is selected (for example no albums are imported) it SHALL show the error "Please select a song to add.".

#### Scenario: Add selected song
- **WHEN** a person selects an album and a song and chooses "Add selected song"
- **THEN** a Song item with that title and duration is appended to the working Setlist and the Setlist is saved

#### Scenario: No albums imported
- **WHEN** the album library is empty and a person chooses "Add selected song"
- **THEN** the error "Please select a song to add." is shown and the Setlist is unchanged

### Requirement: Current Setlist Display
The "Current setlist" panel SHALL list the working Setlist's items in order. Song items SHALL show a running number counting only Song items ("1.", "2.", ...), the name and the duration as `mm:ss` (minutes are not capped at 59). Break items SHALL be shown as a divider-styled row with the name and the duration as `mm:ss`, and no number. On narrow screens (below 768 px) the duration of Songs and Breaks MAY be shown as a second line under the name instead of beside it. The page SHALL show "Total duration (songs + breaks): mm:ss". Each item SHALL have a remove (✕) button that removes it and autosaves.

#### Scenario: Numbering skips breaks
- **WHEN** the Setlist is Song A, Break, Song B
- **THEN** Song A is numbered "1.", the break has no number, and Song B is numbered "2."

#### Scenario: Removing an item
- **WHEN** a person selects ✕ on an item
- **THEN** it is removed from the Setlist, the numbering and total are updated and the Setlist is saved

#### Scenario: Duration on a phone
- **WHEN** the Setlist is shown 360 px wide
- **THEN** every Song and Break still shows its duration as `mm:ss`, beside or under its name

### Requirement: Reordering By Drag And Drop
On medium and wide screens (768 px and up) each item row SHALL be draggable and show a drag handle. Dropping a dragged item on another row SHALL move it to the position directly before the row it was dropped on and autosave. Dropping an item on itself SHALL have no effect. Dropping after the last item is not possible (an item can only be placed before another row). On narrow screens (below 768 px) rows SHALL NOT be draggable and no drag handle is shown, so that a long press doesn't fight with scrolling. There, the move buttons are the way to reorder (see "Reordering With Move Buttons").

#### Scenario: Moving an item down
- **WHEN** items are A, B, C, D and A is dropped on C
- **THEN** the order becomes B, A, C, D

#### Scenario: Moving an item up
- **WHEN** items are A, B, C, D and D is dropped on B
- **THEN** the order becomes A, D, B, C

#### Scenario: No dragging on a phone
- **WHEN** the Setlist is shown 360 px wide
- **THEN** the item rows are not draggable and no drag handle is shown

### Requirement: Editing Gig Info In The Builder
The "Current setlist" panel SHALL show a "Venue name" text box and a "Gig date" date input bound to the working Setlist; a committed change of either (on change, i.e. when the field loses focus or a date is picked) SHALL autosave.

#### Scenario: Entering a venue
- **WHEN** a person types a venue name and leaves the field
- **THEN** the Setlist (even if it has no items yet) is saved with that venue name

## ADDED Requirements

### Requirement: Add Form Switch On Narrow Screens
On screens narrower than 1024 px, the add panel SHALL show a segmented switch with the options "Album song", "Manual song" and "Break". Only the add form of the selected option SHALL be shown. "Album song" SHALL be selected when the page opens. The selection SHALL be screen state only:
- It SHALL NOT be saved, and SHALL NOT change the working Setlist or trigger an autosave.
- It SHALL stay as chosen while the person adds items.
- Text entered in a hidden form SHALL be kept until the page is left.

Adding items through any form SHALL behave as specified in the other requirements of this capability. On wide screens the switch SHALL NOT be shown and all forms are visible.

#### Scenario: Switching to the break form
- **WHEN** a person on a 360 px wide screen selects "Break" in the switch
- **THEN** the break form ("Break name", "Duration (mm:ss)", "Add break") is shown, the "Album song" and "Manual song" forms are hidden, and the working Setlist is unchanged

#### Scenario: Selection survives adding
- **WHEN** a person on a narrow screen has "Manual song" selected and adds a manual song
- **THEN** the manual song form is still shown afterwards

#### Scenario: Widening the window
- **WHEN** the window is widened from 600 px to 1280 px while "Break" is selected
- **THEN** the switch disappears and all three add forms are shown

### Requirement: Reordering With Move Buttons
Each item row of the working Setlist (Songs and Breaks alike) SHALL have a "Move up" (▲) and a "Move down" (▼) button, at every screen width, next to the remove (✕) button. Each button SHALL have the accessible name "Move up" or "Move down" and be operable with the keyboard. On narrow screens (below 768 px) each button SHALL be at least 44 × 44 px; there, the move buttons are the only way to reorder.
- "Move up" SHALL swap the item with the one directly above it.
- "Move down" SHALL swap it with the one directly below it.
- "Move up" SHALL be disabled on the first item and "Move down" on the last item. With a single item both are disabled.

After a move, the numbering (Songs only) SHALL be updated and the working Setlist SHALL be autosaved, exactly as after a drag and drop reorder. The move follows the rule "Moving A Setlist Item" in `setlist-composition`. A move or remove click for a position that no longer exists (for example a second click before the list was redrawn) SHALL be ignored: nothing moves, nothing is removed and nothing is saved. After a move, keyboard focus SHALL follow the moved item: it lands on the same button (▲ or ▼) on the item's new row, or on the other move button if that one is now disabled because the item reached the first or last position.

#### Scenario: Moving an item up
- **WHEN** items are A, B, C and a person selects "Move up" on C
- **THEN** the order becomes A, C, B and the Setlist is saved

#### Scenario: Moving an item down
- **WHEN** items are A, B, C and a person selects "Move down" on A
- **THEN** the order becomes B, A, C and the Setlist is saved

#### Scenario: First and last position
- **WHEN** the Setlist has items A, B, C
- **THEN** "Move up" is disabled on A, "Move down" is disabled on C, and both are enabled on B

#### Scenario: Moving a break renumbers the songs
- **WHEN** items are Song A, Break, Song B and a person selects "Move up" on the Break
- **THEN** the order becomes Break, Song A, Song B, Song A is numbered "1." and Song B "2.", and the Setlist is saved

#### Scenario: Reordering on a phone
- **WHEN** a person on a 360 px wide screen selects "Move down" on the first item
- **THEN** the item moves one position down and the change is saved

#### Scenario: Focus follows the moved item
- **WHEN** items are A, B, C and a person presses Enter on "Move down" of A with the keyboard
- **THEN** the order becomes B, A, C and focus is on "Move down" of A in its new (second) row, so a second Enter moves A to the last position, after which focus is on "Move up" of A

#### Scenario: Stale click
- **WHEN** a click on "Move down" arrives for a position beyond the end of the list, because the list changed before it was redrawn
- **THEN** the Setlist is unchanged and no save happens

### Requirement: Moved Item Highlight
After an item of the working Setlist is moved, by "Move up", "Move down" or drag and drop, its row SHALL be highlighted at its new position for about 1.4 seconds, fading out, so that it can be found and tapped again easily on a phone. The highlight SHALL be screen state only: it SHALL NOT change any item and SHALL NOT cause a save. Only the most recently moved item is highlighted. When reduced motion is requested by the operating system or browser, the highlight SHALL be shown without a fade (static) for the same period and then disappear. While a row is highlighted, all text on it SHALL keep a contrast ratio of at least 4.5:1.

#### Scenario: Highlight at the new position
- **WHEN** items are A, B, C and a person selects "Move down" on A
- **THEN** the row of A, now in second position, is highlighted and fades out within about 1.4 seconds

#### Scenario: Moving the same item again
- **WHEN** A was just moved and is still highlighted, and a person moves A again
- **THEN** the highlight follows A to its newer position and starts again from full strength

#### Scenario: Drag and drop
- **WHEN** a person drags D onto B in A, B, C, D on a wide screen
- **THEN** D's row is highlighted in its new second position

#### Scenario: Remove or add clears it
- **WHEN** a row is highlighted and a person removes an item or adds a Song, Manual Song or Break
- **THEN** no row is highlighted any more

#### Scenario: Dropping an item on itself
- **WHEN** a person drops an item on its own row
- **THEN** nothing moves, nothing is highlighted and nothing is saved

#### Scenario: Reduced motion
- **WHEN** the system requests reduced motion and a person moves an item
- **THEN** its row shows the highlight without a fade for about 1.4 seconds, and then the highlight disappears

#### Scenario: Highlight is not data
- **WHEN** an item is moved and its row is highlighted
- **THEN** exactly one save happens (for the move itself), and reloading the Setlist shows the new order with no highlight

#### Scenario: Contrast while highlighted
- **WHEN** a Song row or a Break row is highlighted
- **THEN** its number, name and duration have a contrast of at least 4.5:1 against the highlighted background
