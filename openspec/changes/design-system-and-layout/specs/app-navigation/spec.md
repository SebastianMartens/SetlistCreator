## MODIFIED Requirements

### Requirement: Navigation Menu
Every page SHALL be rendered inside `MainLayout` with an app bar that shows the brand "Setlist Creator" (with a note icon) linking to the site root, and three navigation buttons: "Setlist Builder" (`/`, highlighted only on an exact match), "Manage Setlists" (`/setlists`) and "Import Albums" (`/import`). The button of the current page SHALL be highlighted. The navigation buttons SHALL be visible without opening a menu at every viewport width from 360 px up; there SHALL be no sidebar and no collapsible menu toggler. Where the buttons sit (in the app bar or in a separate bar) follows the layout option chosen for issue #8.

#### Scenario: Reaching each page
- **WHEN** a person selects "Manage Setlists"
- **THEN** the app navigates to `/setlists` and the "Manage Setlists" button is highlighted

#### Scenario: Navigation on a phone
- **WHEN** a page is shown in a viewport 360 px wide
- **THEN** all three navigation buttons are visible and can be selected without opening a menu, and no sidebar is shown

## ADDED Requirements

### Requirement: Responsive Layout
Every page SHALL be usable at viewport widths from 360 px to at least 1920 px. The width classes are: narrow (below 768 px), medium (768 px to 1023 px) and wide (1024 px and up). On any width, the page SHALL NOT scroll sideways, except inside an element that scrolls on its own and holds content too wide for the viewport. Buttons, links and form fields SHALL be at least 44 px high on narrow screens. Text inputs SHALL use a font size of at least 16 px, so that phone browsers do not zoom in when they get focus. On wide screens the page content SHALL be centred with a maximum width, instead of stretching across the whole window. Fixed app chrome SHALL NOT cover page content, the Blazor error banner or the reconnect dialog.

#### Scenario: No sideways scrolling on a phone
- **WHEN** any page (Setlist Builder, Manage Setlists, Import Albums, Print View, Not Found) is shown 360 px wide with typical data
- **THEN** the page does not scroll sideways and all controls can be reached

#### Scenario: Wide screen
- **WHEN** a page is shown 1920 px wide
- **THEN** the content is centred in a column of limited width

#### Scenario: Error banner on a phone
- **WHEN** the Blazor error banner appears on a narrow screen
- **THEN** it is fully visible and its "Reload" link can be selected

### Requirement: Consistent Visual Style
All pages SHALL use one shared visual style: the same colours, fonts, spacing, corner radii and button, form, list, table and alert styles. Interactive controls SHALL show a visible focus indicator when operated with the keyboard. Text and controls SHALL have a contrast ratio of at least 4.5:1 against their background (WCAG AA), muted text included. The Print View's printed sheet is excluded and keeps its own print typography (see `setlist-printing`).

#### Scenario: Same button style on every page
- **WHEN** a person looks at a primary button in the Setlist Builder and on the Import Albums page
- **THEN** both have the same colour, shape and font

#### Scenario: Keyboard focus
- **WHEN** a person moves through a page with the Tab key
- **THEN** the focused button, link or field is visibly marked
