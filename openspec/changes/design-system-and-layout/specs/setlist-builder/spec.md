## MODIFIED Requirements

### Requirement: Builder Page And Working Setlist
The Web app SHALL expose the builder at `/` (Interactive Server render mode, page title "Surfits Setlists", heading "Surfits Setlists"). Opening it without a `setlistId` query parameter SHALL start a new working Setlist (new id, no items, empty venue, no date) that is not stored until the first autosave. The page SHALL have two panels: an add panel and a "Current setlist" panel. The add panel holds the three add forms in this order: "Album songs" (the search and the album/song drop-downs), "Manual song" and "Break".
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

## ADDED Requirements

### Requirement: Add Form Switch On Narrow Screens
On screens narrower than 1024 px, the add panel SHALL show a segmented switch with the options "Album song", "Manual song" and "Break". Only the add form of the selected option SHALL be shown. "Album song" SHALL be selected when the page opens. The selection SHALL be screen state only:
- It SHALL NOT be saved, and SHALL NOT change the working Setlist or trigger an autosave.
- It SHALL stay as chosen while the person adds items.
- Text entered in a hidden form SHALL be kept until the page is left.

Adding items through any form SHALL behave as specified in the other requirements of this capability. On wide screens the switch SHALL NOT be shown and all forms are visible.

#### Scenario: Switching to the break form
- **WHEN** a person on a 360 px wide screen selects "Break" in the switch
- **THEN** the break form ("Break name", "Duration (mm:ss)", "Add break") is shown, the album song and manual song forms are hidden, and the working Setlist is unchanged

#### Scenario: Selection survives adding
- **WHEN** a person on a narrow screen has "Manual song" selected and adds a manual song
- **THEN** the manual song form is still shown afterwards

#### Scenario: Widening the window
- **WHEN** the window is widened from 600 px to 1280 px while "Break" is selected
- **THEN** the switch disappears and all three add forms are shown

### Requirement: Reordering With Move Buttons
Each item row of the working Setlist (Songs and Breaks alike) SHALL have a "Move up" (▲) and a "Move down" (▼) button, at every screen width, next to the remove (✕) button. Each button SHALL have the accessible name "Move up" or "Move down" and be operable with the keyboard. On narrow screens (below 768 px) each button SHALL be at least 44 × 44 px.
- "Move up" SHALL swap the item with the one directly above it.
- "Move down" SHALL swap it with the one directly below it.
- "Move up" SHALL be disabled on the first item and "Move down" on the last item. With a single item both are disabled.

After a move, the numbering (Songs only) SHALL be updated and the working Setlist SHALL be autosaved, exactly as after a drag and drop reorder. Drag and drop (see "Reordering By Drag And Drop") stays available where the browser supports it. On narrow screens the drag handle SHALL NOT be shown, because drag and drop is not reliable on touch screens.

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
- **THEN** the item moves one position down, the change is saved, and no drag handle is shown
