## MODIFIED Requirements

### Requirement: Print Content
The sheet SHALL show a header with the venue name (or "Setlist" when empty) and a details line consisting of the Gig Date formatted as `d MMMM yyyy` in the server's current culture (only when a date is set) and "Total: mm:ss", joined with " | ". Below it SHALL list every Setlist Item in order: Songs as "{n}. {name}" (numbering counting Songs only), and Breaks as a divider with only the Break name and no number. No individual Song or Break duration SHALL be shown, neither on screen nor in the printout; the Total Duration in the header is the only duration.

#### Scenario: Header details
- **WHEN** a Setlist with venue "Grand Hall", date 2026-06-01 and 31:00 total duration is shown
- **THEN** the header reads "Grand Hall" and the details line reads "1 June 2026 | Total: 31:00" (month name in the server culture)

#### Scenario: No date
- **WHEN** the Setlist has no Gig Date
- **THEN** the details line is only "Total: mm:ss"

#### Scenario: No item durations
- **WHEN** a Setlist with Songs and a Break is shown in the Print View
- **THEN** each Song row reads only "{n}. {name}", the Break divider shows only the Break name, and no per-item `mm:ss` duration appears on screen or in the printout; the only duration shown is the Total in the header details line
