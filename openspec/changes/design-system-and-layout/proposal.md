## Why

The Web UI looks unfinished: the default Blazor template sidebar with its blue/purple gradient, hand-copied Bootstrap-like classes with hard-coded colours, and pages that were never tuned for phones. Sebastian wants it to look good and to work on a mobile phone, because quick mobile setlist editing is planned next (issue #8). This change gives the app a small design system and a modern, mobile-friendly layout for the features that exist today. It adds no new features.

## What Changes

- **Design system**: one set of design tokens (colour, typography, spacing, radius, shadow, breakpoints) as CSS custom properties, based on the look of www.surfits.de. Every page and component style uses only these tokens. The exact brand values are not known yet (see Open Questions), so the first values are today's app colours and a system font stack, marked provisional. Confirmed values replace them in one file.
- **Layout and navigation**: the left sidebar and the hamburger toggler go. **BREAKING (visual)**: the three screens ("Setlist Builder", "Manage Setlists", "Import Albums") are switched with always-visible navigation buttons. **Layout option: TBD, see mockups.** Sebastian picks one of at least three example layouts before the layout is implemented (candidates are listed in design.md). The plan and the specs only fix what all options share.
- **Responsive pages**:
  - Setlist Builder: the song picker panel and the "Current setlist" panel sit side by side on wide screens and are stacked on narrow ones.
  - Manage Setlists: on narrow screens each Saved Setlist is shown as a card with labelled fields, and the column headers become a sort bar. Sorting, editing and the actions behave as before.
  - Import Albums, Not Found and Error: restyled and readable on narrow screens, no behaviour change.
- **Print View**: affected, but only on screen. The printed A4 sheet must look as it does today. Its typography stays pinned to today's font stack and black on white, and all app chrome (app bar, navigation buttons) is hidden when printing. While the fitting script measures, the sheet gets the printable A4 width (180 mm), so the font fitting no longer depends on the browser window's width.
- Not in scope: new features, quick mobile setlist editing (a later change; the layout leaves room for it), touch reordering, dark mode, UI tests, backend changes.

## Capabilities

### New Capabilities

None. The design system is an implementation concern. Its user-visible effects (layout, navigation, responsiveness) are specified in `app-navigation`.

### Modified Capabilities

- `app-navigation`: "Navigation Menu" changes from a collapsible sidebar to always-visible navigation buttons. Their placement follows the chosen layout option, and the requirement text is made more specific once the option is chosen. New requirements: "Responsive Layout" and "Consistent Visual Style".
- `setlist-builder`: "Builder Page And Working Setlist" talks about two panels that sit side by side on wide screens and are stacked on narrow ones, instead of a left and a right column.
- `setlist-management`: "Saved Setlist Table" and "Sorting" describe the card layout and the sort bar on narrow screens.
- `setlist-printing`: "One-Page A4 Print Layout" names the app chrome that is hidden when printing, pins the sheet's typography and fixes the measuring width.

`album-import`, `setlist-composition`, `manual-songs`, `setlist-persistence`, `album-library`, `music-service-sources`, `app-configuration` and `azure-hosting` are unchanged.

## Impact

- `src/SetlistCreator.Web/Components/App.razor` (stylesheet links, viewport meta), `Components/Layout/MainLayout.razor(.css)`, `Components/Layout/NavMenu.razor(.css)`, `Components/Layout/ReconnectModal.razor.css` (tokens only).
- `wwwroot/app.css` (restructured) and a new `wwwroot/tokens.css`. New scoped stylesheets `Home.razor.css`, `Setlists.razor.css` and `ImportAlbums.razor.css`, which take over the inline styles in those pages.
- Markup of `Home.razor`, `Setlists.razor`, `ImportAlbums.razor`, `NotFound.razor` and `Error.razor`: class names, wrappers and `data-label` attributes only. No change to `@code` logic.
- `PrintSetlist.razor.css` (pinned print typography, measuring width). `wwwroot/app.js` is unchanged.
- No backend, persistence, configuration, infra or CI changes. No new NuGet or npm packages and no CDN: any webfont would be self-hosted.
- No automated UI tests exist, so the tasks include manual checks at phone and desktop widths and a before/after comparison of the printed PDF.

## Open Questions (for Sebastian)

1. **Layout option (blocking for task group 4).** Which of the example layouts (mockups, see design.md "Layout option: TBD") should be built? The answer fixes where the navigation buttons sit at each width, and the "Navigation Menu" requirement is made more specific to match.
2. **surfits.de brand values.** Which exact colours (primary, accent, background, text), light or dark base, and which fonts (heading and body) should be used? If a webfont is used, may it be self-hosted (licence)? Should the app show a Surfits logo, or keep its own note icon and the name "Setlist Creator"? Until you answer, the provisional values are used and the change can be built and reviewed. Only `tokens.css` changes when you answer.
3. **Builder order on phones.** I propose the song picker first and "Current setlist" below it (as today). Would you rather have the current setlist first?
4. **Reordering on touch screens.** Drag and drop does not work reliably on phone browsers. I propose leaving it as it is and handling it in the later mobile editing change. Is that OK, or do you need move buttons now? Move buttons would be a small new behaviour.
5. **Manage Setlists on phones.** I propose cards with a sort bar. The alternative is to keep the table and scroll it sideways. OK?
6. **Builder heading.** The page heading "Setlist Creator" repeats the brand in the app bar. Keep it (proposed, no spec change), or rename it to "Setlist Builder"?
7. **Dark mode.** Out of scope for now (proposed). Do you want it later, for example for use on stage?
