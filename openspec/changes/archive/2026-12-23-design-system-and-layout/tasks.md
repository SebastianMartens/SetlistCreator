Run the app locally with `$env:Setlist__DatabasePath = "$env:TEMP\setlists-issue8.db"; dotnet run --project src/SetlistCreator.Web` (http://localhost:5218). Use browser dev tools device emulation for the widths. Keep screenshots and PDFs outside the repo; don't commit them. The visual reference is `mockups/builder.html` (open it in a browser); the specs win where they differ (design.md D1). The logo (`wwwroot/images/surfits-logo.png`) and the fonts (`wwwroot/fonts/`) are already committed. There are no infra, CI or deploy tasks in this change.

## 1. Baseline (before changing anything)

- [x] 1.1 On the unchanged code, create test data: import one album, then two Saved Setlists: "Short" (5 Songs) and "Long" (12 Songs, one Break, one Song title of 40+ characters), one with and one without a Gig Date. Verify: both appear on `/setlists`.
- [x] 1.2 Print both Setlists to PDF (Chrome, A4, default margins) from a 1440 px wide window, and print "Long" again from a 400 px wide window. Verify: three one-page PDFs saved as the baseline. Note whether the two "Long" PDFs differ. (Result, headless Chrome `Page.printToPDF`: the unchanged code prints each sheet on **two** pages, because the default 8 px body margin is added to the 267 mm sheet; the `html, body { margin: 0 }` rule in `PrintSetlist.razor.css` never matches, see design.md Context. The baseline therefore also holds `-m0` PDFs with the body margin removed, which are one page. The two "Long" PDFs do not differ here, both are fitted to 63 px.)
- [x] 1.3 Take screenshots of `/`, `/setlists`, `/import` and `/print/{id}` at 360 px and 1440 px. Verify: eight baseline screenshots saved.

## 2. Domain: moving a Setlist Item

- [x] 2.1 Add `tests/SetlistCreator.Backend.Tests/SetlistTests.cs` with behaviour-named tests for `Setlist.MoveItem(int fromIndex, int toIndex)`, one per scenario of the `setlist-composition` delta "Moving A Setlist Item":
  - up one position;
  - down one position;
  - the other items keep their relative order (`MoveItem(0, 3)` on A, B, C, D gives B, C, D, A);
  - a Break moves like a Song;
  - the same index is a no-op;
  - an out-of-range `fromIndex` or `toIndex` (including -1 and `Count`) throws `ArgumentOutOfRangeException` and leaves `Items` unchanged.

  Verify: the tests fail before 2.2.
- [x] 2.2 Implement `MoveItem` in `src/SetlistCreator.Backend/Models/Setlist.cs` (guard clauses, then remove and insert), with an XML doc comment. Verify: `dotnet test SetlistCreator.slnx` is green, including the new tests.
- [x] 2.3 Change `OnDrop` in `Home.razor` to call `setlist.MoveItem(from, from < index ? index - 1 : index)` instead of editing `Items` itself (design.md D9). Verify, by hand on desktop before any restyle: A, B, C, D with A dropped on C gives B, A, C, D; D dropped on B gives A, D, B, C; dropping on itself changes nothing; each change is autosaved (reload `/?setlistId=<id>`).

## 3. Print sheet decoupling (before any shared restyle, design.md D6)

- [x] 3.1 In `PrintSetlist.razor`, render the sheet only with its own classes: `.print-sheet`, `.print-sheet-header`, `.print-sheet-list` (keeping `setlist-print-content` as the `app.js` hook), `.print-sheet-item`, `.print-sheet-number`, `.print-sheet-break`. No `.list-group*`, `.d-flex`, `.fw-semibold`, `.text-muted`, `.setlist-break-line` or inline `style=` remain inside the sheet.

  In `PrintSetlist.razor.css`, write the sheet rules once for `@media print` and `body.setlist-print-sizing` together, with identical declarations:
  - the item box model;
  - the pinned typography: "Helvetica Neue", Helvetica, Arial, sans-serif; `#000` on `#fff`; `text-transform: none`, `letter-spacing: normal`;
  - the header sizes and greys;
  - `height: 267mm`, plus `width: 180mm` under `body.setlist-print-sizing`.

  Keep the screen preview rule (0.9rem, at most 45 % of the viewport height) as screen-only. `app.js` and the `<PageTitle>` are unchanged.

  Verify: a grep for `list-group|d-flex|fw-semibold|text-muted|setlist-break-line|style=` in `PrintSetlist.razor` finds nothing inside the sheet markup; `/print/{id}` still renders on screen.
- [x] 3.2 Print "Short" and "Long" to PDF from a 1440 px window, and "Long" from a 400 px window (still with the old app styles). Verify: the PDFs match the baseline from 1.2 (header, font, black text, row dividers); the two "Long" PDFs now have the same font size. (Result: header, font, black text, grey break name and row dividers match. Font sizes differ from the baseline, as the spec allows: "Long" 63 to 56 px, "Short" 100 to 93 px, because the fitting now measures the printed 180 mm width; the baseline clipped the last row of "Long" and of "Short". Both "Long" PDFs are 56 px.)

## 4. Fonts, tokens and base styles

- [x] 4.1 Add the `@font-face` rules at the top of `wwwroot/app.css` for the committed fonts (design.md D8): Lora and Open Sans, two rules each (latin and latin-ext, `unicode-range` from `wwwroot/fonts/README.md`), `font-weight: 400 700`, `font-display: swap`. Verify: dev tools' Network tab shows the woff2 files loaded from `localhost` (no request to any Google host), and the Computed tab shows the rendered font "Lora" for headings and "Open Sans" for body text.
- [x] 4.2 Add `wwwroot/tokens.css` with the tokens from design.md D3 (one comment per token, a header comment "derived from surfits.de, confirm in review", and the breakpoint constants 768 px and 1024 px from D4). Link it in `App.razor` before `app.css` through `@Assets["tokens.css"]`, and add `viewport-fit=cover` to the viewport meta. Verify: `dotnet build SetlistCreator.slnx` succeeds and dev tools show the custom properties on `:root`.
- [x] 4.3 Rewrite the base section of `app.css`:
  - body gradient, text colour, base and heading fonts (uppercase Lora headings), links;
  - a `:focus-visible` ring in `--color-accent`, inputs at 1rem or more;
  - the global `@media print` reset: `html, body { margin: 0; padding: 0; min-height: 0; background: #fff; color: #000; }` plus `:root { color-scheme: light }` (found while checking the PDFs: without `margin: 0` the browser's 8 px body margin pushes the 267 mm sheet over the page, and `color-scheme: dark` paints the paper margins dark);
  - the allow-listed framework/JS classes (`.valid.modified`, `.invalid`, `.validation-message`, `.blazor-error-boundary`, `h1:focus`, `.active`, `body.setlist-print-sizing`) with token colours.

  Verify: searching `app.css` for colour literals finds only the print reset and comments; the pages render with the dark base; a print preview of `/print/{id}` is still black on white.

## 5. Shared components

- [x] 5.1 Restyle the shared components in `app.css` with tokens: `.btn*` as pills, `.btn-icon`, `.form-label`, `.form-control`, `.form-select`, `.list-group*`, `.table*` and `.alert*`. Add `.panel`, `.segmented` and `.visually-hidden`. Apply `--control-min-height` below 768 px. Move `.import-list*`, `.drag-*`, `.setlist-break-line` and `.sort-header` out of `app.css` into the scoped files that use them (design.md D2): `ImportAlbums.razor.css`, `Home.razor.css` and `Setlists.razor.css`. Verify:
  - at 360 px, buttons and inputs on `/` measure at least 44 px high;
  - at 1440 px the controls are compact and match the mockup's look;
  - a print preview of `/print/{id}` is unchanged from 3.2.
- [x] 5.2 Class audit, first half: list every class written in `Components/**/*.razor` and define each one that is missing (for example `small`, `p-0`, `mb-0`, `mt-4`, `ps-4`, `btn-link`, `text-decoration-none`, `text-danger`), or remove it from the markup. Don't delete anything yet (that is 9.1). Verify: every class in the markup has a rule in `app.css` or the component's scoped file.

## 6. App shell and navigation (design.md D1, D10)

- [x] 6.1 In `MainLayout.razor`, replace the sidebar with the sticky app bar:
  - The bar is deep navy at .92 to .97 opacity, with **no `backdrop-filter`, `filter` or `transform`**.
  - The brand is a link to `/` holding `images/surfits-logo.png` (`alt="Surfits"`, explicit `width`/`height`, height `--logo-height`, `--logo-height-narrow` below 768 px) and the text "Setlists".
  - Add the checker stripe along the bar's lower edge and the centred content column.
  - Remove the note icon and "Setlist Creator".

  Verify: at 1440 px and 360 px the brand reads "SURFITS Setlists", the stripe is visible, and the brand links to `/`.
- [x] 6.2 In `NavMenu.razor`, render one `<nav>` with three `NavLink`s ("Builder" with `Match="NavLinkMatch.All"`, "Setlists", "Import albums", the narrow label "Import"), each with an inline SVG icon. Remove the checkbox toggler, the inline `onclick`, `.nav-scrollable`, `.top-row` and the template styles. Verify: there is no sidebar or toggler at any width; the current entry is highlighted on each page, and "Builder" only on `/` (also with `?setlistId=`, but not on `/setlists`).
- [x] 6.3 Place the navigation with `MainLayout.razor.css` and `NavMenu.razor.css`: pill buttons in the app bar from 768 px; below 768 px a fixed bottom tab bar (icon above label, entries at least 44 px, `env(safe-area-inset-bottom)`), with `main` reserving the bar's height and `#blazor-error-ui` lifted above the bar. Verify:
  - at 768 px and 1440 px the buttons are in the app bar and there is no tab bar;
  - at 360 px the tab bar shows "Builder", "Setlists" and "Import" with icons;
  - **the tab bar stays at the bottom of the viewport while a long page scrolls**, and the last element of the page is not covered;
  - with `#blazor-error-ui` forced to `display:block`, the banner and "Reload" are fully visible above the bar.
- [x] 6.4 Hide all app chrome in `@media print` (app bar, logo, stripe, buttons, tab bar) and remove the content padding, `max-width` and the tab bar padding there. This replaces the `.sidebar`/`.top-row` print rule. Verify: Chrome's print preview of `/` and `/print/{id}` shows no app chrome.
- [x] 6.5 Restyle `ReconnectModal.razor.css` with tokens (colours only, behaviour unchanged). Verify: stopping the app while a page is open shows the reconnect dialog, styled and above the tab bar.

## 7. Pages

- [x] 7.1 `Home.razor` plus `Home.razor.css`, layout (design.md D5, D7):
  - `<PageTitle>` and `h1` become "Surfits Setlists".
  - Two `.panel`s, the "Current setlist" panel **first in the DOM**, then the add panel. The add panel holds the "Album song" form (with the search), then "Manual song" and "Break" as one-row forms with visually hidden labels.
  - From 1024 px, `grid-template-areas: "add setlist"` (`5fr 7fr`) puts the add panel on the left. Below 1024 px they are stacked in DOM order.
  - Move the inline `max-height`, the greyed-out `<option>` colour and `flex:1` into classes.

  Verify:
  - at 1440 px the search, the manual song form, the break form and the current setlist are all visible without a click;
  - at 360 px the setlist is above the add panel;
  - adding from an album, from the search (focus returns to the search box), a Break and a Manual Song still works, with the same error messages for an invalid duration;
  - the Duplicate Song Marker is visible.
- [x] 7.2 Add-form switch in `Home.razor` (design.md D7): the `AddForm` enum, the `visibleAddForm` field, `ShowAddForm`, a `.segmented` switch with `aria-pressed` buttons "Album song", "Manual song" and "Break", and the `add-form--hidden` class with `display: none` only below 1024 px. Verify, against the "Add Form Switch On Narrow Screens" scenarios:
  - at 360 px only the selected form is shown;
  - switching doesn't change or save the Setlist (the `/setlists` item count is unchanged);
  - the selection stays after adding a manual song;
  - text typed in a hidden form is still there after switching back;
  - widening to 1280 px shows all forms and hides the switch.
- [x] 7.3 Item rows and move buttons in `Home.razor` (design.md D9):
  - One `<li>` per item, with the shared drag attributes and one action group (▲ `aria-label="Move up"`, disabled on the first item; ▼ `aria-label="Move down"`, disabled on the last; ✕). Only the content is switched by item type.
  - `MoveItemUp`/`MoveItemDown` call `setlist.MoveItem` and then `AutoSave()`.
  - Below 768 px: no grip, rows not draggable (D9: `matchMedia` hook in `app.js`, or the CSS-only fallback), the duration as a second line, and 44 × 44 px buttons.

  Verify, against the "Reordering With Move Buttons" and "Reordering By Drag And Drop" scenarios:
  - A, B, C → "Move up" on C gives A, C, B, and "Move down" on A gives B, A, C;
  - first and last disable correctly, and with one item both are disabled;
  - moving a Break renumbers the songs;
  - after each move, reloading `/?setlistId=<id>` shows the new order;
  - at 360 px the buttons are 44 × 44 px, there is no grip, a long press on a row in touch emulation starts no drag, and there is no sideways scrolling;
  - from 768 px drag and drop still works as in 2.3;
  - Tab and Enter on ▲/▼ reorder without a mouse.
- [x] 7.4 `Setlists.razor` plus `Setlists.razor.css`: `<PageTitle>` "Manage Setlists · Surfits Setlists", and `data-label` with the column name on each `<td>`. Below 768 px, show rows as cards and the header row as a wrapping sort bar (CSS only, `@code` unchanged). Verify:
  - at 360 px each card shows labelled Date, Venue name, Items and Total duration and all four actions, with no sideways scrolling;
  - selecting "Total duration" in the sort bar sorts and shows ▲, then ▼;
  - at 1024 px the normal table is shown;
  - "Save details", "Copy", "Delete" and "Open in builder" behave as before.
- [x] 7.5 `ImportAlbums.razor` plus `ImportAlbums.razor.css`: `<PageTitle>` "Import Albums · Surfits Setlists", source buttons as a `.segmented` group, the artist input and Search button stacked below 768 px, and album rows that wrap cleanly. Verify: at 360 px, searching an artist on MusicBrainz (checked with Deezer in headless Chrome, because MusicBrainz answered 503 at the time; the page code is source-independent), expanding a Tracklist Preview and importing an album work without sideways scrolling; "Imported ✓" is shown in the success colour.
- [x] 7.6 `NotFound.razor` gets `<PageTitle>Not Found · Surfits Setlists</PageTitle>`, and `Error.razor` gets "Error · Surfits Setlists". Both use the base styles. Verify: `/does-not-exist` returns 404 and the styled Not Found page shows that tab title at 360 px and 1440 px.

## 8. Print View, final

- [x] 8.1 Restyle the on-screen print controls (outside `.print-sheet`) as pills with the shared button classes. Verify: `/print/{id}` on screen shows the new controls and the scrolling preview; the sheet markup still contains only `print-sheet*` classes.
- [x] 8.2 Print "Short" and "Long" to PDF from a 1440 px window and "Long" again from a 400 px window, now with the full restyle. Verify: each PDF is one A4 page with no app chrome, no logo and no app name; black text on white; the font family, header (not uppercase) and row dividers match the baseline from 1.2; the two "Long" PDFs have the same font size. (Result: all PDFs are one A4 page without chrome, logo or app name; header not uppercase, Helvetica/Arial, black text, #444 header detail, #ccc dividers and #6c757d break name as in the baseline. "Long" is 56 px from both the 1440 px and the 400 px window.)
- [x] 8.3 Compare the PDFs from 8.2 with the baseline from 1.2 and those from 3.2, and note any font size difference in the PR (expected only where long names wrap differently because of the fixed 180 mm width). Verify: a difference note (or "identical") is in the PR description. (Result for the PR: identical typography and colours; font size "Long" 63 to 56 px and "Short" 100 to 93 px against the baseline, the same as after 3.2 and unchanged by the restyle. The baseline clipped the last row of both sheets, because it fitted in the wide screen layout and printed at 180 mm.)

## 9. Clean-up and verification

- [x] 9.1 Class audit, second half: delete the rules in `app.css` and the scoped files that no markup uses any more (for example `.row`, `.col-md-6`, `.g-4`, `.navbar`, `.container-fluid`, `.darker-border-checkbox`, `.ps-3`), keeping the allow-list from design.md D2. Verify: every class rule outside the allow-list is used in a `.razor` file; the pages look unchanged after the deletion.
- [x] 9.2 `dotnet build SetlistCreator.slnx` and `dotnet test SetlistCreator.slnx` pass. Verify: both succeed with all tests green, including `SetlistTests`.
- [x] 9.3 `openspec validate --all` passes. Verify: the command reports all items valid.
- [x] 9.4 Width matrix: open `/`, `/setlists`, `/import`, `/print/{id}` and `/does-not-exist` at 360, 390, 768, 1024, 1440 and 1920 px. Verify: no sideways page scrolling at any width, the content is centred with limited width at 1920 px, and the navigation is reachable everywhere. Attach screenshots at 360 px and 1440 px to the PR next to the baseline from 1.3. (Result: measured in headless Chrome with device emulation; no sideways scroll, navigation reachable and the column centred (1200 px) at all six widths on all five pages. Screenshots at 360, 1440 and 1920 px are kept outside the repo.)
- [x] 9.5 Accessibility: tab through each page and confirm the visible focus ring. Check the contrast of text, muted text, accent text, danger text, the Duplicate Song Marker and the break row against their real backgrounds with the dev tools contrast checker, and the input and icon-button borders for 3:1. Verify: every focused control is marked, every text pair is 4.5:1 or more, and every boundary is 3:1 or more; adjust a token in `tokens.css` if not. (Result: contrast computed from the rendered colours composited over the lightest gradient end, not with the DevTools checker. All text pairs are 4.65:1 or more (break row 4.98, muted 5.89, Duplicate Song Marker 5.89, placeholder 4.65) and all control borders 3.44:1 or more. No token had to change. Tab focus shows a 2 px accent ring on every control; only the native calendar button inside the date field shows the browser's own focus mark.)
- [x] 9.6 Literal and rename checks. Verify:
  - searching the CSS files for `#[0-9a-fA-F]{3,6}` and `rgb(` finds matches only in `tokens.css`, the print rules (D6) and the checker stripe;
  - no `style=` attributes remain in `Components/Pages/*.razor`;
  - `grep -rn "Setlist Creator" src/SetlistCreator.Web/Components` returns nothing.
- [ ] 9.7 Real phone check (Sebastian or the reviewer, if a phone can reach the dev machine). Verify: the tab bar stays at the bottom while scrolling, adding items works through each form of the switch, ▲/▼ reorder with autosave and a long press starts no drag, and the Manage Setlists cards work by touch. (Open: needs a real phone; headless Chrome checks of the tab bar, the switch, the move buttons and the cards are done.)

## 10. Review fixes

- [x] 10.1 Move and remove handlers in `Home.razor` ignore indices that no longer exist (a stale click after the list changed), and focus follows the moved item to its new row. Verify: a fast ✕ then ▼ leaves the circuit alive; ▲ then Enter on the focused button moves the same song up again.
- [x] 10.2 The print sheet rules are written once (`PrintSetlist.razor.css`), the screen preview overrides them in `@media screen` while `body.setlist-print-sizing` is absent. Verify: the PDFs have byte-identical content streams to those before the change (one page, 56 and 93 px, from the 400 px and the 1440 px window).
- [x] 10.3 Shared `.segmented--fill` for the Builder and Import switches, `max-width` media queries for narrow-only rules, token clean-ups (`--font-weight-medium`, `--color-danger-solid`, `--color-bar` from `--color-surface-deep`), `window.setlistBuilder`, tidier `@code` order, test nits. Verify: build, tests and `openspec validate --all` pass.
- [x] 10.4 Highlight the row of the item that was just moved (▲/▼ and drag and drop), so a repeated tap is easy to aim: `movedIndex` and a move counter in `Home.razor`, CSS animation `.is-moved` driven by `--color-highlight` (a darkening tint, so every text on the row stays at 4.5:1 or more at the peak) and a 4 px accent bar, alternating between two identical keyframes so a second move onto the same row restarts it, static (step-end) under `prefers-reduced-motion`. A remove, an add or opening another Setlist clears it; no save and no data change. Verify: the class is on the moved row after ▲, follows a second move, is cleared by remove and add, and the 44 px buttons are unchanged.
