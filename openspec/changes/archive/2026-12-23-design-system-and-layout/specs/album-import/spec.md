## MODIFIED Requirements

### Requirement: Import Albums Page
The Web app SHALL expose the Import Albums page at the route `/import`, rendered with the Interactive Server render mode, with the page title "Import Albums · Surfits Setlists". The page SHALL offer four Music Source buttons in the order MusicBrainz, Discogs, iTunes, Deezer, with MusicBrainz selected when the page opens, and the selected source SHALL be highlighted.

#### Scenario: Opening the page
- **WHEN** a person navigates to `/import`
- **THEN** the page shows the heading "Import Albums", the "Imported albums" section, the "Search & import" section, and the MusicBrainz button highlighted as the active source, and the browser tab reads "Import Albums · Surfits Setlists"
