# app-navigation Specification

## Purpose

The shared layout of the Web app: the navigation menu, the page shell, and the not-found and error pages (`Components/Layout/*`, `Components/Routes.razor`, `Components/Pages/NotFound.razor`, `Components/Pages/Error.razor`).

## Requirements

### Requirement: Navigation Menu
Every page SHALL be rendered inside `MainLayout` with an app bar at the top. The app bar SHALL show the brand: the Surfits wordmark logo (image with the alt text "Surfits") followed by the text "Setlists", together reading as the app name "Surfits Setlists" and linking to the site root, with a black and white checker stripe along the app bar's lower edge. The app SHALL offer three navigation buttons: "Builder" (`/`, highlighted only on an exact match), "Setlists" (`/setlists`) and "Import albums" (`/import`). The button of the current page SHALL be highlighted. The navigation SHALL be permanent; there SHALL be no sidebar, no collapsible menu toggler and no start or launcher screen.
- On medium and wide screens (768 px and up), the three buttons SHALL sit in the app bar next to the brand.
- On narrow screens (below 768 px), the app bar SHALL show only the brand, with the logo scaled down to fit the app bar height. The navigation SHALL be a tab bar fixed to the bottom of the viewport, with one icon and a label per entry: "Builder", "Setlists", "Import".

#### Scenario: Reaching each page
- **WHEN** a person selects "Setlists"
- **THEN** the app navigates to `/setlists` and the "Setlists" button is highlighted

#### Scenario: Navigation on a wide screen
- **WHEN** a page is shown 1440 px wide
- **THEN** the app bar shows the Surfits logo followed by "Setlists", and the buttons "Builder", "Setlists" and "Import albums", and no bottom tab bar is shown

#### Scenario: Navigation on a phone
- **WHEN** a page is shown 360 px wide
- **THEN** the app bar shows only the brand, and a bottom tab bar with "Builder", "Setlists" and "Import" (each with an icon) is visible without opening a menu, and no sidebar is shown

#### Scenario: Builder not highlighted on other pages
- **WHEN** a person is on `/setlists`
- **THEN** "Builder" is not highlighted

### Requirement: Print Page Has No Dedicated Menu Entry
The Print View (`/print/{id}`) SHALL be reachable only from the Setlist Builder's "Print view" button (and by direct URL); it is not listed in the menu.

#### Scenario: Menu entries
- **WHEN** a person looks at the navigation menu
- **THEN** there is no entry for printing

### Requirement: Not Found Page
Unknown routes SHALL respond with HTTP 404 and render the page `/not-found` in the main layout with the heading "Not Found" and the text "Sorry, the content you are looking for does not exist.".

#### Scenario: Unknown URL
- **WHEN** a person opens `/does-not-exist`
- **THEN** the response status is 404 and the Not Found page is shown

### Requirement: Error Page
The page `/Error` SHALL show "Error." and "An error occurred while processing your request.", the request id when one is available, and a notice about the Development environment. It is the exception handler target outside the Development environment.

#### Scenario: Production exception
- **WHEN** an unhandled exception occurs on a request in the Production environment
- **THEN** the request is re-executed at `/Error` and the error page is shown

### Requirement: Blazor Error UI And Reconnect
The layout SHALL include the standard Blazor error banner ("An unhandled error has occurred." with "Reload" and dismiss controls) and the app SHALL include the standard Blazor Server reconnect modal (`ReconnectModal`) shown when the server circuit connection is lost.

#### Scenario: Unhandled client-side error
- **WHEN** an unhandled exception occurs in a component
- **THEN** the yellow banner "An unhandled error has occurred." appears with a "Reload" link

### Requirement: UI Language
All user-visible text in the app SHALL be English. Dates in the print header follow the server's current culture.

#### Scenario: Language
- **WHEN** any page is displayed
- **THEN** labels, buttons and messages are in English

### Requirement: App Name
The app's user-visible name SHALL be "Surfits Setlists". No page SHALL show the text "Setlist Creator". Browser tab titles SHALL follow one pattern:
- the Setlist Builder: "Surfits Setlists";
- every other page except the Print View: "{page name} · Surfits Setlists", that is "Manage Setlists · Surfits Setlists", "Import Albums · Surfits Setlists", "Not Found · Surfits Setlists" and "Error · Surfits Setlists".

The Print View keeps its title "{venue name} — Print" (see `setlist-printing`), because browsers can print the title in the page header. The rename is UI text only. Project, namespace, repository and hosting resource names stay "SetlistCreator".

#### Scenario: Tab title on Manage Setlists
- **WHEN** a person opens `/setlists`
- **THEN** the browser tab reads "Manage Setlists · Surfits Setlists"

#### Scenario: Old name gone
- **WHEN** a person visits every page of the app
- **THEN** the text "Setlist Creator" appears nowhere on screen or in a tab title

### Requirement: Responsive Layout
Every page SHALL be usable at viewport widths from 360 px to at least 1920 px. The width classes are: narrow (below 768 px), medium (768 px to 1023 px) and wide (1024 px and up). On any width, the page SHALL NOT scroll sideways, except inside an element that scrolls on its own and holds content too wide for the viewport. Buttons, links, tab bar entries and form fields SHALL be at least 44 px high on narrow screens. Text inputs SHALL use a font size of at least 16 px, so that phone browsers do not zoom in when they get focus. On wide screens the page content SHALL be centred with a maximum width, instead of stretching across the whole window. The bottom tab bar SHALL NOT cover page content, the Blazor error banner or the reconnect dialog, and it SHALL respect the device's safe area (for example a phone's home indicator).

#### Scenario: No sideways scrolling on a phone
- **WHEN** any page (Setlist Builder, Manage Setlists, Import Albums, Print View, Not Found) is shown 360 px wide with typical data
- **THEN** the page does not scroll sideways and all controls can be reached

#### Scenario: Last element not hidden by the tab bar
- **WHEN** a person scrolls to the end of a long page on a narrow screen
- **THEN** the last element of the page is fully visible above the bottom tab bar

#### Scenario: Wide screen
- **WHEN** a page is shown 1920 px wide
- **THEN** the content is centred in a column of limited width

#### Scenario: Error banner on a phone
- **WHEN** the Blazor error banner appears on a narrow screen
- **THEN** it is fully visible above the bottom tab bar and its "Reload" link can be selected

### Requirement: Consistent Visual Style
All pages SHALL use one shared visual style: the same colours, fonts, spacing, corner radii and button, form, list, table and alert styles. Interactive controls SHALL show a visible focus indicator when operated with the keyboard. Text SHALL have a contrast ratio of at least 4.5:1 against its background (WCAG AA), muted text and the Duplicate Song Marker included. Focus indicators, form field borders and icons that are needed to understand a control SHALL have at least 3:1. The Print View's printed sheet is excluded and keeps its own print typography (see `setlist-printing`).

#### Scenario: Same button style on every page
- **WHEN** a person looks at a primary button in the Setlist Builder and on the Import Albums page
- **THEN** both have the same colour, shape and font

#### Scenario: Keyboard focus
- **WHEN** a person moves through a page with the Tab key
- **THEN** the focused button, link or field is visibly marked
