## MODIFIED Requirements

### Requirement: Saved Setlist Table
The Web app SHALL expose the page at `/setlists` (Interactive Server render mode, page title "Manage Setlists · Surfits Setlists", heading "Manage Setlists"). It SHALL load all Saved Setlists when the page opens and show them in a table with columns "Date", "Venue name", "Items" (item count, songs and breaks), "Total duration" (`mm:ss`, minutes not capped at 59) and "Actions". On narrow screens (below 768 px) each Saved Setlist SHALL instead be shown as a card that holds the same fields and actions, each value labelled with its column name. The column headers SHALL then be shown above the cards as a sort bar. When there are none it SHALL show "No saved setlists yet.".

#### Scenario: Setlists exist
- **WHEN** two Saved Setlists exist
- **THEN** the table shows two rows with editable date and venue fields, the item count and total duration

#### Scenario: Setlists on a phone
- **WHEN** two Saved Setlists exist and the page is shown 360 px wide
- **THEN** two cards are shown, each with labelled "Date", "Venue name", "Items" and "Total duration" values and the "Save details", "Open in builder", "Copy" and "Delete" actions, and the page does not scroll sideways

#### Scenario: No setlists
- **WHEN** no Saved Setlist exists
- **THEN** the page shows "No saved setlists yet." instead of a table

### Requirement: Sorting
Clicking the "Date", "Venue name", "Items" or "Total duration" column header (in the sort bar on narrow screens) SHALL sort the rows by that column ascending; clicking the active header again SHALL toggle between ascending and descending. The active header SHALL show ▲ (ascending) or ▼ (descending). The initial sort SHALL be "Date" ascending. For the date column, Setlists without a Gig Date SHALL always be listed after those with a date, in both directions. Sorting happens in the page only; the stored data is unchanged.

#### Scenario: Default order
- **WHEN** the page opens with dated and undated Setlists
- **THEN** dated Setlists appear first in ascending date order, followed by undated ones

#### Scenario: Toggling direction
- **WHEN** a person clicks the "Venue name" header twice
- **THEN** the rows are sorted by venue name ascending, then descending, and the header indicator changes from ▲ to ▼

#### Scenario: Sorting on a phone
- **WHEN** the page is shown 360 px wide and a person selects "Total duration" in the sort bar
- **THEN** the cards are sorted by total duration ascending and the sort bar shows ▲ next to "Total duration"
