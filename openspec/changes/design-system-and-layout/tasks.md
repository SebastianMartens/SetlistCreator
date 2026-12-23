Run the app locally with `$env:Setlist__DatabasePath = "$env:TEMP\setlists-issue8.db"; dotnet run --project src/SetlistCreator.Web` (http://localhost:5218). Use browser dev tools device emulation for the widths. Keep screenshots and PDFs outside the repo; don't commit them. The visual reference is `mockups/builder.html` (open it in a browser); the specs win where they differ (design.md D1). There are no infra, CI or deploy tasks in this change. Task 3.1 needs files that the lead provides (font download).

## 1. Baseline (before changing anything)

- [ ] 1.1 On the unchanged code, create test data: import one album, then two Saved Setlists: "Short" (5 Songs) and "Long" (12 Songs, one Break, one Song title of 40+ characters), one with and one without a Gig Date. Verify: both appear on `/setlists`.
- [ ] 1.2 Print both Setlists to PDF (Chrome, A4, default margins) from a 1440 px wide window, and print "Long" again from a 400 px wide window. Verify: three one-page PDFs saved as the baseline. Note whether the two "Long" PDFs differ.
- [ ] 1.3 Take screenshots of `/`, `/setlists`, `/import` and `/print/{id}` at 360 px and 1440 px. Verify: eight baseline screenshots saved.

## 2. Domain: moving a Setlist Item

- [ ] 2.1 Add `tests/SetlistCreator.Backend.Tests/SetlistTests.cs` with behaviour-named tests for `Setlist.MoveItem(int fromIndex, int toIndex)` (design.md D9). Cases: moving an item up one position, moving down one position, moving to the first and the last position, the same index leaves the order unchanged, a Break moves like a Song, and an out-of-range `fromIndex` or `toIndex` throws `ArgumentOutOfRangeException` and leaves `Items` unchanged. Verify: the tests fail to compile or fail before 2.2.
- [ ] 2.2 Implement `MoveItem` in `src/SetlistCreator.Backend/Models/Setlist.cs` (guard clauses, then remove and insert). Verify: `dotnet test SetlistCreator.slnx` is green, including the new tests.

## 3. Assets, tokens and base styles

- [ ] 3.1 Place the font files provided by the lead under `src/SetlistCreator.Web/wwwroot/fonts/`: Lora 500/600 and Open Sans 400/600/700, latin `woff2`, plus `OFL-Lora.txt` and `OFL-OpenSans.txt`. Add the `@font-face` rules (`font-display: swap`) at the top of `wwwroot/app.css`. Verify: in dev tools, the Network tab shows the fonts loaded from `localhost` (no request to any Google host), and the headings render in Lora. If the files are not there yet, leave the box unticked, carry on with the fallback stacks, and report it to the lead.
- [ ] 3.2 Add `wwwroot/tokens.css` with the tokens from design.md D3 (one comment per token, a header comment "derived from surfits.de, confirm in review", and the breakpoint constants 768 px and 1024 px from D4). Link it in `App.razor` before `app.css` through `@Assets["tokens.css"]`, and add `viewport-fit=cover` to the viewport meta. Verify: `dotnet build SetlistCreator.slnx` succeeds and dev tools show the custom properties on `:root`.
- [ ] 3.3 Rewrite the base section of `app.css`: body gradient, text colour, base and heading fonts (uppercase Lora headings), links, a `:focus-visible` ring in `--color-accent`, inputs at 1rem or more, and the global `@media print { html, body { background: #fff; color: #000; } }`. Use tokens only. Verify: searching `app.css` for colour literals finds only the print reset and comments; the pages render with the dark base.

## 4. Shared components and utility audit

- [ ] 4.1 Restyle `.btn*` (pills), add `.btn-icon`, and restyle `.form-label`, `.form-control`, `.form-select`, `.list-group*`, `.table*`, `.sort-header`, `.alert*`, `.import-list*`, `.drag-*` and `.setlist-break-line` in `app.css` with tokens. Add `.panel`, `.segmented` and `.visually-hidden`. Apply `--control-min-height` below 768 px. Verify: at 360 px, buttons and inputs on `/` measure at least 44 px high in dev tools; at 1440 px the controls are compact and match the mockup's look.
- [ ] 4.2 Utility audit: list every class used in `Components/**/*.razor`. Define each one that is missing (for example `small`, `p-0`, `mb-0`, `mt-4`, `ps-4`, `btn-link`, `text-decoration-none`, `text-danger`) or remove it from the markup. Delete the classes in `app.css` that nothing uses any more (template `.navbar`, `.container-fluid`, `.darker-border-checkbox`, `.row`/`.col-md-6`/`.g-4` once 6.1 replaces them). Verify: each class in the final `app.css` is used in a `.razor` file, and vice versa.

## 5. App shell and navigation (design.md D1, D10)

- [ ] 5.1 In `MainLayout.razor`, replace the sidebar with the sticky app bar. The brand is a link to `/` holding the committed `wwwroot/images/surfits-logo.png` (`alt="Surfits"`, explicit `width`/`height`, height `--logo-height`, `--logo-height-narrow` below 768 px) and the text "Setlists". Add the checker stripe along the app bar's lower edge and a centred content column (`--content-max-width`). Remove the note icon and "Setlist Creator". Verify: at 1440 px and 360 px the wordmark is sharp enough to read, the brand reads "SURFITS Setlists", the stripe is visible, and the brand links to `/`.
- [ ] 5.2 In `NavMenu.razor`, render one `<nav>` with three `NavLink`s ("Builder" with `Match="NavLinkMatch.All"`, "Setlists", "Import albums", the narrow label "Import"), each with an inline SVG icon. Remove the checkbox toggler, the inline `onclick`, `.nav-scrollable`, `.top-row` and the template styles. Verify: there is no sidebar or toggler at any width; the current entry is highlighted on each page, and "Builder" only on `/` (also with `?setlistId=`, but not on `/setlists`).
- [ ] 5.3 Place the navigation with `MainLayout.razor.css` and `NavMenu.razor.css`: pill buttons in the app bar from 768 px; below 768 px a fixed bottom tab bar (icon above label, entries at least 44 px, `env(safe-area-inset-bottom)`), with `main` reserving the bar's height and `#blazor-error-ui` lifted above the bar. Verify:
  - at 768 px and 1440 px the buttons are in the app bar and there is no tab bar;
  - at 360 px the tab bar shows "Builder", "Setlists" and "Import" with icons;
  - the last element of a long page is not covered by the bar;
  - with `#blazor-error-ui` forced to `display:block` in dev tools, the banner and "Reload" are fully visible above the bar.
- [ ] 5.4 Hide all app chrome in `@media print` (app bar, logo, stripe, buttons, tab bar) and remove the content padding, `max-width` and the tab bar padding there. This replaces the `.sidebar`/`.top-row` print rule. Verify: Chrome's print preview of `/` and `/print/{id}` shows no app chrome.
- [ ] 5.5 Restyle `ReconnectModal.razor.css` with tokens (colours only, behaviour unchanged). Verify: stopping the app while a page is open shows the reconnect dialog, styled and above the tab bar.

## 6. Pages

- [ ] 6.1 `Home.razor` plus a new `Home.razor.css`, layout (design.md D5, D7):
  - `<PageTitle>` and `h1` become "Surfits Setlists".
  - Two `.panel`s in a grid: add panel (forms in the order album song with search, manual song, break; manual song and break as one-row forms with visually hidden labels) and current setlist panel.
  - From 1024 px they sit side by side (`5fr 7fr`, add panel left). Below 1024 px the setlist comes first (CSS `order`).
  - Move the inline `max-height`, the greyed-out `<option>` colour and `flex:1` into classes.

  Verify:
  - at 1440 px the search, the manual song form, the break form and the current setlist are all visible without a click;
  - at 360 px the setlist is above the add panel;
  - adding from an album, from the search (focus returns to the search box), a Break and a Manual Song still works, with the same error messages for an invalid duration;
  - the Duplicate Song Marker is visible.
- [ ] 6.2 Add-form switch in `Home.razor` (design.md D7): the `AddForm` enum, the `visibleAddForm` field, `ShowAddForm`, a `.segmented` switch with `aria-pressed` buttons "Album song", "Manual song" and "Break", and the `add-form--hidden` class with `display: none` only below 1024 px. Verify, against the "Add Form Switch On Narrow Screens" scenarios:
  - at 360 px only the selected form is shown;
  - switching doesn't change or save the Setlist (the `/setlists` item count is unchanged);
  - the selection stays after adding a manual song;
  - text typed in a hidden form is still there after switching back;
  - widening to 1280 px shows all forms and hides the switch.
- [ ] 6.3 Move buttons in `Home.razor` (design.md D9):
  - `MoveItemUp`/`MoveItemDown` call `setlist.MoveItem` and then `AutoSave()`; `OnDrop` calls `setlist.MoveItem(from, from < index ? index - 1 : index)`;
  - each row gets ▲ (`aria-label="Move up"`, disabled on the first item), ▼ (`aria-label="Move down"`, disabled on the last item) and ✕ as `.btn-icon`s;
  - below 768 px: the grip is hidden, the duration is shown as a second line under the name, and the buttons are 44 × 44 px.

  Verify, against the "Reordering With Move Buttons" scenarios:
  - A, B, C → "Move up" on C gives A, C, B, and "Move down" on A gives B, A, C;
  - first and last disable correctly, and with one item both are disabled;
  - moving a Break renumbers the songs;
  - after each move, reloading `/?setlistId=<id>` shows the new order (autosaved);
  - at 360 px the buttons are 44 × 44 px and there is no sideways scrolling;
  - on desktop, drag and drop still gives A→C = B, A, C, D and D→B = A, D, B, C;
  - Tab and Enter on ▲/▼ reorder without a mouse.
- [ ] 6.4 `Setlists.razor` plus a new `Setlists.razor.css`: `<PageTitle>` "Manage Setlists · Surfits Setlists", and `data-label` with the column name on each `<td>`. Below 768 px, show rows as cards and the header row as a wrapping sort bar (CSS only, `@code` unchanged). Verify:
  - at 360 px each card shows labelled Date, Venue name, Items and Total duration and all four actions, with no sideways scrolling;
  - selecting "Total duration" in the sort bar sorts and shows ▲, then ▼;
  - at 1024 px the normal table is shown;
  - "Save details", "Copy", "Delete" and "Open in builder" behave as before.
- [ ] 6.5 `ImportAlbums.razor` plus a new `ImportAlbums.razor.css`: `<PageTitle>` "Import Albums · Surfits Setlists", source buttons as a `.segmented` group, the artist input and Search button stacked below 768 px, and album rows that wrap cleanly. Verify: at 360 px, searching an artist on MusicBrainz, expanding a Tracklist Preview and importing an album work without sideways scrolling; "Imported ✓" is shown in the success colour.
- [ ] 6.6 `NotFound.razor` gets `<PageTitle>Not Found · Surfits Setlists</PageTitle>`, and `Error.razor` gets "Error · Surfits Setlists". Both use the base styles plus the class fixes from 4.2. Verify: `/does-not-exist` returns 404 and the styled Not Found page shows that tab title at 360 px and 1440 px.

## 7. Print View

- [ ] 7.1 In `PrintSetlist.razor.css`, pin the sheet typography in both `@media print` and `body.setlist-print-sizing`: the font family "Helvetica Neue", Helvetica, Arial, sans-serif; black on white; `text-transform: none` and `letter-spacing: normal` on the header; the existing header sizes and greys. Add `width: 180mm` to `.setlist-print-page` under `body.setlist-print-sizing`. Restyle the on-screen controls as pills, and remove the inline `flex:1` in `PrintSetlist.razor`. `app.js` and the `<PageTitle>` stay unchanged. Verify: `/print/{id}` on screen shows the restyled controls and the scrolling preview (at most 45 % of the viewport height).
- [ ] 7.2 Print "Short" and "Long" to PDF from a 1440 px window, and "Long" again from a 400 px window. Verify: each PDF is one A4 page with no app chrome, no logo and no app name; black text on white; the font family, header (not uppercase) and row dividers match the baseline from 1.2; the two "Long" PDFs now have the same font size.
- [ ] 7.3 Compare the new PDFs with the baseline side by side and note any font size difference in the PR (expected only where long names wrap differently because of the fixed 180 mm width). Verify: a difference note (or "identical") is in the PR description.

## 8. Verification

- [ ] 8.1 `dotnet build SetlistCreator.slnx` and `dotnet test SetlistCreator.slnx` pass. Verify: both succeed with all tests green, including `SetlistTests`.
- [ ] 8.2 `openspec validate --all` passes. Verify: the command reports all items valid.
- [ ] 8.3 Width matrix: open `/`, `/setlists`, `/import`, `/print/{id}` and `/does-not-exist` at 360, 390, 768, 1024, 1440 and 1920 px. Verify: no sideways page scrolling at any width, the content is centred with limited width at 1920 px, and the navigation is reachable everywhere. Attach screenshots at 360 px and 1440 px to the PR next to the baseline from 1.3.
- [ ] 8.4 Accessibility: tab through each page and confirm the visible focus ring. Check the contrast of text, muted text, accent text, danger text, the Duplicate Song Marker and the break row against their real backgrounds with the dev tools contrast checker, and the input and icon-button borders for 3:1. Verify: every focused control is marked, every text pair is 4.5:1 or more, and every boundary is 3:1 or more; adjust a token in `tokens.css` if not.
- [ ] 8.5 Literal and rename checks. Verify:
  - searching the CSS files for `#[0-9a-fA-F]{3,6}` and `rgb(` finds matches only in `tokens.css`, the print rules (D6) and the checker stripe;
  - no `style=` attributes remain in `Components/Pages/*.razor`;
  - `grep -rn "Setlist Creator" src/SetlistCreator.Web/Components` returns nothing.
- [ ] 8.6 Real phone check (Sebastian or the reviewer, if a phone can reach the dev machine). Verify: the tab bar, adding items through each form of the switch, ▲/▼ reordering with autosave, and the Manage Setlists cards all work by touch.
