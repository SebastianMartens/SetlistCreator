## Why

The Web UI looks unfinished: the default Blazor template sidebar with its blue/purple gradient, hand-copied Bootstrap-like classes with hard-coded colours, and pages that were never tuned for phones. Sebastian wants it to look good, to carry the Surfits look (www.surfits.de) under the new app name "Surfits Setlists", and to work on a mobile phone, because quick mobile setlist editing is planned next (issue #8). Changing the song order is a frequent action when a copied setlist is adapted for the next venue. It must work on phones, where drag and drop is unreliable. This change gives the app a small design system and a modern, mobile-friendly layout for the features that exist today. The one functional addition is move-up/move-down buttons for reordering.

## What Changes

- **App name "Surfits Setlists"** (UI text only):
  - The builder heading and every browser tab title use the new name: "Surfits Setlists" on the builder, "{page} · Surfits Setlists" elsewhere.
  - The Print View keeps "{venue} — Print", because browsers can print the title in the page header.
  - "Setlist Creator" no longer appears in the UI.
  - Solution, project, namespace, repository, README and Azure resource names stay "SetlistCreator". The printed sheet never showed the app name and is unchanged.
- **Design system**: one set of design tokens (colour, typography, spacing, radius, shadow) as CSS custom properties. Every page and component style uses only these tokens. The palette and fonts are derived from surfits.de (to confirm in review): a dark navy base with a gradient, translucent navy panels, light-blue accent, Lora for uppercase headings, Open Sans for body text, rounded 12 px cards, pill buttons and a black/white checker stripe under the app bar. Some colours are adjusted so that everything meets WCAG AA. The fonts are self-hosted, with no CDN.
- **Surfits logo**: the app bar brand is the SURFITS wordmark (`wwwroot/images/surfits-logo.png`, already committed; alt text "Surfits") followed by the text "Setlists", together linking to `/`. On phones the wordmark is shown smaller. The favicon is unchanged.
- **Layout and navigation**: chosen from the mockups (`mockups/builder-desktop.png`, `mockups/builder-mobile.png`, `mockups/builder.html`). **BREAKING (visual)**: the sidebar and the hamburger toggler go, and the navigation is permanent on every page:
  - Wide screens: three buttons "Builder", "Setlists" and "Import albums" in the app bar next to the brand.
  - Phones: a fixed bottom tab bar with an icon and a label per screen, and the app bar shows only the brand.
- **Setlist Builder**:
  - Wide screens: two columns. The left column holds all three add forms, always visible and stacked: song from album (with the search) on top, then manual song and break as compact one-row forms. The right column holds the current setlist (venue, gig date, items, total, "Print view").
  - Narrower screens: the current setlist comes first (confirmed; people add songs to the end of the setlist), and the add card is below it. In the add card, a segmented switch ("Album song" / "Manual song" / "Break") picks which one add form is shown. The switch is screen state only; adding items behaves exactly as before.
- **Reordering with move buttons (new, requested by Sebastian)**:
  - Every Setlist item (Songs and Breaks) gets "Move up" and "Move down" buttons at every width. On phones they are 44 px touch targets; on desktop they also make reordering possible with the keyboard.
  - The first item can't move up and the last can't move down.
  - A move renumbers the Songs and autosaves, like drag and drop does today.
  - After a move (buttons or drag and drop), the moved item's row is briefly highlighted at its new position (about 1.4 s fade, static under reduced motion), so it is easy to find and tap again on a phone. The highlight is screen state only and keeps text at AA contrast.
  - Drag and drop stays from 768 px. On phones rows are not draggable and show no drag handle, so the move buttons are the only way to reorder there.
  - The move rule goes into the domain model as `Setlist.MoveItem`, with xunit tests. Drag and drop uses the same method.
- **Manage Setlists**: on phones each Saved Setlist is shown as a card with labelled fields, and the column headers become a sort bar. Behaviour as before.
- **Import Albums, Not Found, Error**: restyled and readable on phones. Only their tab titles change in behaviour.
- **Print View**: affected only on screen. The printed A4 sheet must look as it does today: black on white, today's font stack, no logo and no checker stripe. All app chrome is hidden when printing. While the fitting script measures, the sheet gets the printable A4 width (180 mm), so the font fitting no longer depends on the browser window's width.
- **Not in scope**:
  - any other new feature, including the mockup's "● Saved" indicator, the "5 songs · 1 break" count and any "recent setlists" list;
  - other quick mobile editing (a later change);
  - a light theme;
  - UI tests;
  - renaming code, the repo or Azure resources.
- **Follow-ups** (separate issues, not done here):
  - #26: move the other Setlist item operations (`AddSong`, `AddBreak`, remove) onto `Setlist` and replace the JS `eval` focus call with `ElementReference.FocusAsync`;
  - #27: a CI check for inline `style=` and colour literals outside `tokens.css`;
  - builder error handling that shows raw exception text, and a 2× or SVG Surfits wordmark: not filed.

## Capabilities

### New Capabilities

None. The design system is an implementation concern. Its user-visible effects are specified in `app-navigation` and the page capabilities.

### Modified Capabilities

- `app-navigation`:
  - "Navigation Menu" becomes an app bar with the Surfits wordmark and "Setlists", navigation buttons on wide screens and a bottom tab bar on phones.
  - New requirements: "App Name", "Responsive Layout" and "Consistent Visual Style".
- `setlist-builder`:
  - "Builder Page And Working Setlist": page title and heading "Surfits Setlists", the panel arrangement and the form order.
  - "Adding Songs From An Album", "Current Setlist Display" and "Editing Gig Info In The Builder" say "add panel" and "Current setlist panel" instead of left and right column. On phones the duration may be shown as a second line.
  - "Reordering By Drag And Drop": only from 768 px.
  - New requirements: "Add Form Switch On Narrow Screens" and "Reordering With Move Buttons".
- `setlist-composition`: new requirement "Moving A Setlist Item" (`Setlist.MoveItem`). Its Purpose line is updated in the main spec.
- `setlist-management`:
  - "Saved Setlist Table": new page title, and the card layout on phones.
  - "Sorting": the sort bar on phones.
- `album-import`: "Import Albums Page" gets the new page title.
- `setlist-printing`: "One-Page A4 Print Layout" names the app chrome that is hidden when printing, pins the sheet's typography and fixes the measuring width.

`manual-songs`, `setlist-persistence`, `album-library`, `music-service-sources`, `app-configuration` and `azure-hosting` are unchanged.

## Impact

- Backend: `src/SetlistCreator.Backend/Models/Setlist.cs` gets one method, `MoveItem(int fromIndex, int toIndex)`. New tests in `tests/SetlistCreator.Backend.Tests/SetlistTests.cs`. `ISetlistService` and persistence are unchanged.
- Web: `Components/App.razor` (stylesheet links, viewport meta), `Components/Layout/MainLayout.razor(.css)`, `Components/Layout/NavMenu.razor(.css)`, `Components/Layout/ReconnectModal.razor.css` (tokens only). `<PageTitle>` in `Home.razor`, `Setlists.razor`, `ImportAlbums.razor` and `Error.razor`; a new `<PageTitle>` in `NotFound.razor`.
- Styles: `wwwroot/app.css` (restructured) and a new `wwwroot/tokens.css`. New scoped stylesheets `Home.razor.css`, `Setlists.razor.css` and `ImportAlbums.razor.css`, which take over the inline styles in those pages.
- Assets:
  - `wwwroot/images/surfits-logo.png` (already on the branch).
  - `wwwroot/fonts/` with the Lora and Open Sans variable `woff2` files (latin and latin-ext), their OFL licence texts and a README (already on the branch).
- Markup of the pages: class names, wrappers and `data-label` attributes. `Home.razor`'s `@code` gets the add-form switch state and the move handlers, and `OnDrop` calls `Setlist.MoveItem`. No other `@code` changes.
- `PrintSetlist.razor` and `PrintSetlist.razor.css`: the sheet gets its own classes, pinned print typography and a fixed measuring width.
- `wwwroot/app.js` gains `window.setlistBuilder.watchDragging`/`unwatchDragging`, a `matchMedia` hook that turns dragging off below 768 px. The print-fitting logic (`window.setlistPrint`) is unchanged.
- No persistence, configuration, infra or CI changes. No new NuGet or npm packages and no CDN.
- Glossary: new entries **Add Form** (UI) and **Move (a Setlist Item)** (Setlists). The app name is not a glossary term. Issue #7's planned dummy album "Setlist Creator Manual Songs" (GLOSSARY.md, Manual Song) still carries the old name. Whether it should follow the rename is decided in issue #7, not here.
- No automated UI tests exist, so the tasks include manual checks at phone and desktop widths and a before/after comparison of the printed PDF.

## Open Questions (for Sebastian, to confirm in PR review)

1. **Palette and fonts derived from surfits.de.** Confirm the values in design.md D3. Three text colours and the input border were adjusted for contrast (design.md D3).
2. **Navigation labels.** The mockup uses short labels: "Builder", "Setlists", "Import albums" in the app bar and "Import" in the bottom tab bar. OK, or should the buttons use the full page names ("Setlist Builder", "Manage Setlists", "Import Albums")?
3. **Item rows on phones.** To fit ▲, ▼ and ✕ as 44 px buttons in a 360 px row, the duration moves under the item name as a small second line on narrow screens (design.md D9). OK?
4. **Manage Setlists on phones.** Proposed: cards with a sort bar, instead of a sideways-scrolling table.
5. **Light theme.** The base is now dark. Proposed: no light theme; the tokens would allow one later. Is one ever needed?
6. **No dragging on phones.** Lead's default: rows are not draggable below 768 px, so a long press doesn't fight with scrolling, and the move buttons are the way to reorder there (in the spec). OK?
7. **Mockup extras.** The "● Saved" indicator and the "5 songs · 1 break" count in the mockup are new features and are not built here. Should they become a follow-up issue?
