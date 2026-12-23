# setlist-builder Specification

## Purpose

The Setlist Builder is the app's home page (`Components/Pages/Home.razor`, route `/`): a person assembles a Setlist from Imported Album songs, Breaks and Manual Songs, orders it, edits Gig Info and sees the Total Duration. Every modification is autosaved to the Saved Setlists. Backend rules for adding items are in `setlist-composition`; storage is in `setlist-persistence`.

## Requirements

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

### Requirement: Opening A Saved Setlist
The builder SHALL accept an optional `setlistId` (GUID) query parameter. When present and different from the already loaded id, it SHALL load that Saved Setlist as the working Setlist and show "Saved setlist opened in builder.". If no Saved Setlist has that id it SHALL show the error "Unable to load setlist. It may have been deleted or does not exist." and keep the empty working Setlist; any other load failure SHALL show the exception message.

#### Scenario: Opening from Manage Setlists
- **WHEN** a person selects "Open in builder" for a Saved Setlist
- **THEN** the builder shows that setlist's venue, date and items and the success message

#### Scenario: Unknown id
- **WHEN** a person opens `/?setlistId=<GUID of a deleted setlist>`
- **THEN** the error "Unable to load setlist. It may have been deleted or does not exist." is shown

### Requirement: Adding Songs From An Album
When no search text is entered, the "Album song" form in the add panel SHALL show an "Album" drop-down listing all Imported Albums (in library order) with the first album preselected, and a "Song" drop-down listing the selected album's songs with their durations (`Title (mm:ss)`) with the first song preselected. Changing the album SHALL reload the song list. "Add selected song" SHALL append the selected Song to the working Setlist and autosave. If no song is selected (for example no albums are imported) it SHALL show the error "Please select a song to add.".

#### Scenario: Add selected song
- **WHEN** a person selects an album and a song and chooses "Add selected song"
- **THEN** a Song item with that title and duration is appended to the working Setlist and the Setlist is saved

#### Scenario: No albums imported
- **WHEN** the album library is empty and a person chooses "Add selected song"
- **THEN** the error "Please select a song to add." is shown and the Setlist is unchanged

### Requirement: Searching Songs Across Albums
A "Search songs" text box SHALL filter songs across all Imported Albums as the person types. When the text is not empty/whitespace the album and song drop-downs SHALL be hidden and the page SHALL list up to 25 songs whose title contains the text (case-insensitive), each shown as title, " — album name (mm:ss)" with an "Add" button; if none match it SHALL show "No songs found.". Adding from the results SHALL append the song, autosave, clear the search text and move focus back to the search box.

#### Scenario: Search hit
- **WHEN** a person types "wipe" and an imported song is titled "Wipe Out"
- **THEN** the song is listed with its album name and duration, and "Add" appends it to the Setlist

#### Scenario: More than 25 matches
- **WHEN** more than 25 songs match the search text
- **THEN** only the first 25 (in album, then song order) are listed

### Requirement: Duplicate Song Marker
Songs (in the song drop-down and the search results) whose title equals (case-sensitive, exact) the name of a Song item already on the working Setlist SHALL be shown greyed out. Greyed-out songs SHALL remain selectable and addable.

#### Scenario: Song already on the setlist
- **WHEN** "Wipe Out" is already on the working Setlist and appears again in the search results
- **THEN** its row is greyed out but its "Add" button still works and adds a second item

### Requirement: Adding Breaks
The "Break" form SHALL have "Break name" (default "Break") and "Duration (mm:ss)" (default "1:00") inputs and an "Add break" button that appends a Break item and autosaves. Failures (invalid duration text or the backend rules in `setlist-composition`) SHALL be shown as an error alert with the exception's message.

#### Scenario: Default break
- **WHEN** a person chooses "Add break" without editing the defaults
- **THEN** a Break item named "Break" lasting 01:00 is appended

#### Scenario: Invalid duration text
- **WHEN** a person enters "abc" as the break duration and chooses "Add break"
- **THEN** the error "Enter duration as mm:ss (e.g. 3:30)." is shown and nothing is added

### Requirement: Duration Input Format
Duration text for breaks and manual songs SHALL be parsed as `m:ss` / `mm:ss` (seconds 0 to 59) or as a single positive integer meaning whole minutes. Any other text, including seconds of 60 or more, a lone "0", or more than one colon, SHALL fail with the message "Enter duration as mm:ss (e.g. 3:30).". A parsed duration of zero or less (for example "0:00") SHALL be rejected by the backend with "Duration must be greater than zero. (Parameter 'duration')".

#### Scenario: Minutes only
- **WHEN** the duration text is "5"
- **THEN** the duration is 5 minutes

#### Scenario: Seconds out of range
- **WHEN** the duration text is "3:75"
- **THEN** the format error message is shown

### Requirement: Adding Manual Songs From The Builder
The "Manual song" form SHALL have "Song title" (empty) and "Duration (mm:ss)" (default "4:00") inputs and an "Add manual song" button that creates a Manual Song (see `manual-songs`), appends it to the working Setlist as a Song item, clears the title box (the duration text stays) and autosaves. Failures SHALL be shown as an error alert with the exception's message.

#### Scenario: Add a manual song
- **WHEN** a person enters "Home Grown" with duration "3:30" and chooses "Add manual song"
- **THEN** a Song item "Home Grown" lasting 03:30 is appended, the title box is cleared and the Setlist is saved

#### Scenario: Missing title
- **WHEN** the title is blank and "Add manual song" is chosen
- **THEN** the error "Title is required. (Parameter 'title')" is shown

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

### Requirement: Autosave
The builder SHALL save the working Setlist through `ISetlistService.SaveSetlist` after adding a song, break or manual song, after removing or reordering an item, and after a committed Gig Info change. A save failure SHALL be shown as an error alert with the exception's message. There is no explicit "Save" button in the UI.

#### Scenario: First change creates the saved setlist
- **WHEN** a person adds the first item to a fresh working Setlist
- **THEN** a Saved Setlist with the working Setlist's id now exists and appears on the Manage Setlists page

### Requirement: Opening The Print View
The "Print view" button SHALL be disabled (tooltip "Add at least one item to print.") while the working Setlist has no items. When enabled (tooltip "Save and open print view") it SHALL save the Setlist and navigate to `/print/{id}`; a failure SHALL be shown as an error alert.

#### Scenario: Printing an empty setlist
- **WHEN** the working Setlist has no items
- **THEN** the "Print view" button is disabled

#### Scenario: Printing
- **WHEN** a person selects "Print view" on a Setlist with items
- **THEN** the Setlist is saved and the browser navigates to `/print/{setlist id}`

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
