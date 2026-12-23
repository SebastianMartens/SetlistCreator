## MODIFIED Requirements

### Requirement: Builder Page And Working Setlist
The Web app SHALL expose the builder at `/` (Interactive Server render mode, page title "Setlist Creator", heading "Setlist Creator"). Opening it without a `setlistId` query parameter SHALL start a new working Setlist (new id, no items, empty venue, no date) that is not stored until the first autosave. The page SHALL have two panels: a song picker panel ("Album songs", "Break", "Manual song" forms) and a "Current setlist" panel. On wide screens (1024 px and up) the panels SHALL sit side by side, with the song picker on the left. On narrower screens they SHALL be stacked, with the song picker panel first.

#### Scenario: Fresh builder
- **WHEN** a person opens `/`
- **THEN** the "Current setlist" panel shows empty "Venue name" and "Gig date" fields, "No items added yet." and a total duration of 00:00, and nothing has been written to the database yet

#### Scenario: Builder on a phone
- **WHEN** a person opens `/` in a viewport 360 px wide
- **THEN** the song picker panel is shown full width above the "Current setlist" panel, and all forms and buttons can be used without sideways scrolling
