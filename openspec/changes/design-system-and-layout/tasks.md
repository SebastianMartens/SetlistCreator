Run the app locally with `$env:Setlist__DatabasePath = "$env:TEMP\setlists-issue8.db"; dotnet run --project src/SetlistCreator.Web` (http://localhost:5218). Use browser dev tools device emulation for the widths. Keep screenshots and PDFs outside the repo; don't commit them. No infra, CI or deploy tasks in this change.

## 1. Baseline (before changing anything)

- [ ] 1.1 On the unchanged branch, create test data: import one album, then two Saved Setlists: "Short" (5 Songs) and "Long" (12 Songs, one Break, one Song title of 40+ characters), one with and one without a Gig Date. Verify: both appear on `/setlists`.
- [ ] 1.2 Print both Setlists to PDF (Chrome, A4, default margins) from a 1440 px wide window, and print "Long" again from a 400 px wide window. Verify: three one-page PDFs saved as the baseline. Note whether the two "Long" PDFs differ (they show the current dependence on the window width).
- [ ] 1.3 Take screenshots of `/`, `/setlists`, `/import` and `/print/{id}` at 360 px and 1440 px. Verify: eight baseline screenshots saved.

## 2. Tokens and base styles

- [ ] 2.1 Add `src/SetlistCreator.Web/wwwroot/tokens.css` with the tokens from design.md D3 (provisional values, one comment per token, a header comment saying that the values are provisional until the surfits.de values are confirmed, and the breakpoint constants 768 px and 1024 px from D4). Link it in `App.razor` before `app.css` through `@Assets["tokens.css"]`. Verify: `dotnet build SetlistCreator.slnx` succeeds and dev tools show the custom properties on `:root`.
- [ ] 2.2 Rewrite the base section of `wwwroot/app.css` (body font, colour and background, headings, links, a `:focus-visible` ring with `--color-focus`, the input font size of 1rem or more) using tokens only. Verify: searching `app.css` for `#` colour literals and `rgb(` finds no matches outside comments; the pages render with the system font.

## 3. Shared components and utility audit

- [ ] 3.1 Restyle `.btn*`, `.form-label`, `.form-control`, `.form-select`, `.list-group*`, `.table*`, `.sort-header`, `.alert*`, `.import-list*`, `.drag-*` and `.setlist-break-line` in `app.css` with tokens. Add a `.panel` card style. Apply `--control-min-height` below 768 px. Verify: at 360 px, buttons and inputs on `/` measure at least 44 px high in dev tools; at 1440 px the controls are compact.
- [ ] 3.2 Utility audit: list every class used in `Components/**/*.razor`. Define each one that is missing (for example `small`, `p-0`, `mb-0`, `mt-4`, `ps-4`, `btn-link`, `text-decoration-none`, `text-danger`) or remove it from the markup. Delete the classes in `app.css` that nothing uses any more (template `.navbar`, `.container-fluid`, `.darker-border-checkbox`, `.row`/`.col-md-6`/`.g-4` once task 5.1 replaces them). Verify: a grep for each class name in the final `app.css` finds a use in a `.razor` file, and vice versa.

## 4. App shell and navigation (blocked until Sebastian picks the layout option, design.md D1)

- [ ] 4.1 Record the chosen layout option in design.md D1. Make the placement sentence of the "Navigation Menu" delta in `specs/app-navigation/spec.md` specific, and refine 4.3 to match. Verify: `openspec validate --all` passes.
- [ ] 4.2 In `MainLayout.razor`, replace the sidebar with the app bar (brand "Setlist Creator", note icon, link to `/`) and a centred content column (`--content-max-width`). In `NavMenu.razor`, render one `<nav>` with the three `NavLink`s and their icons. Remove the checkbox toggler, the inline `onclick`, `.nav-scrollable`, `.top-row` and the gradient styles. Verify: at 360 px and 1440 px no sidebar or toggler is shown, all three buttons are visible, the current one is highlighted on each page, and "Setlist Builder" is highlighted only on `/`.
- [ ] 4.3 Place the navigation buttons per the chosen option at narrow, medium and wide widths in `MainLayout.razor.css` and `NavMenu.razor.css`. For a fixed bar, reserve its space on `main`, honour `env(safe-area-inset-bottom)`, add `viewport-fit=cover` to the viewport meta in `App.razor`, and lift `#blazor-error-ui` above the bar. Verify: at 360 px the last element of a long page is not covered by the bar; with `#blazor-error-ui` forced to `display:block` in dev tools, the banner and its "Reload" link are fully visible.
- [ ] 4.4 Hide all app chrome in `@media print` and remove the content padding and `max-width` there (replaces the `.sidebar`/`.top-row` print rule). Verify: Chrome's print preview of `/` and `/print/{id}` shows no app bar and no navigation buttons.
- [ ] 4.5 Restyle `ReconnectModal.razor.css` with tokens (colours only, behaviour unchanged). Verify: stopping the app while a page is open shows the reconnect dialog, styled and not covered by the navigation.

## 5. Pages

- [ ] 5.1 `Home.razor` plus a new `Home.razor.css`: two `.panel`s in a grid, stacked below 1024 px (picker first), side by side from 1024 px. Move the inline `max-height` of the search results, the greyed-out `<option>` colour and the `flex:1` on break lines into classes. `@code` unchanged. Verify: at 360 px, adding a song from an album, from the search, a Break and a Manual Song all work without sideways scrolling, and the Duplicate Song Marker is still visible; at 1440 px the panels are side by side; drag and drop reordering still works on desktop.
- [ ] 5.2 `Setlists.razor` plus a new `Setlists.razor.css`: add `data-label` with the column name to each `<td>`. Below 768 px, show rows as cards and the header row as a wrapping sort bar (CSS only, `@code` unchanged). Verify: at 360 px each card shows labelled Date, Venue name, Items and Total duration and all four actions, there is no sideways scrolling, and selecting "Total duration" in the sort bar sorts and shows ▲, then ▼; at 1024 px the normal table is shown; "Save details", "Copy", "Delete" and "Open in builder" behave as before.
- [ ] 5.3 `ImportAlbums.razor` plus a new `ImportAlbums.razor.css`: source buttons as a wrapping segmented group, artist input and Search button stacked below 768 px, album rows with title, toggle and import button wrapping cleanly. Verify: at 360 px, searching an artist on MusicBrainz, expanding a Tracklist Preview and importing an album work without sideways scrolling; "Imported ✓" is shown in the success colour.
- [ ] 5.4 `NotFound.razor` and `Error.razor`: only the base styles, plus class fixes from 3.2 (for example `text-danger`). Verify: `/does-not-exist` returns 404 and the styled Not Found page is shown at 360 px and 1440 px.

## 6. Print View

- [ ] 6.1 In `PrintSetlist.razor.css`, pin the sheet typography in both `@media print` and `body.setlist-print-sizing` (font family "Helvetica Neue", Helvetica, Arial, sans-serif; black on white; existing header sizes and greys), and add `width: 180mm` to `.setlist-print-page` under `body.setlist-print-sizing`. Restyle the on-screen print controls with the shared button styles. Remove the inline `flex:1` in `PrintSetlist.razor`. `app.js` unchanged. Verify: `/print/{id}` on screen shows the restyled controls and the scrolling preview (at most 45 % of the viewport height).
- [ ] 6.2 Print "Short" and "Long" to PDF from a 1440 px window, and "Long" again from a 400 px window. Verify: each PDF is one A4 page with no app bar or navigation; the font family, black text, header and row dividers match the baseline from 1.2; the two "Long" PDFs now have the same font size.
- [ ] 6.3 Compare the new PDFs with the baseline side by side and note any font size difference in the PR (expected only where long names wrap differently because of the fixed 180 mm width). Verify: a difference note (or "identical") is in the PR description.

## 7. Verification

- [ ] 7.1 `dotnet build SetlistCreator.slnx` and `dotnet test SetlistCreator.slnx` pass. Verify: both succeed with all tests green.
- [ ] 7.2 `openspec validate --all` passes. Verify: the command reports all items valid.
- [ ] 7.3 Width matrix: open `/`, `/setlists`, `/import`, `/print/{id}` and `/does-not-exist` at 360, 390, 768, 1024 and 1440 px (and one check at 1920 px). Verify: no sideways page scrolling at any width, the content is centred with limited width at 1920 px, and the navigation is reachable everywhere. Attach screenshots at 360 px and 1440 px to the PR next to the baseline from 1.3.
- [ ] 7.4 Accessibility checks: tab through each page and confirm the visible focus ring; check the text and muted-text contrast of the final tokens against their backgrounds with the dev tools contrast checker. Verify: every focused control is marked, and every checked pair is 4.5:1 or more.
- [ ] 7.5 Check for literals: search the CSS files for `#[0-9a-fA-F]{3,6}` and `rgb(`. Verify: matches only in `tokens.css` and in the pinned print rules of `PrintSetlist.razor.css`; no `style=` attributes remain in `Components/Pages/*.razor`.
- [ ] 7.6 Real phone check (Sebastian or the reviewer, if a phone can reach the dev machine): open the app on a phone browser. Verify: navigation, adding items in the builder and the Manage Setlists cards work by touch (drag reordering is known not to, see proposal Open Question 4).
