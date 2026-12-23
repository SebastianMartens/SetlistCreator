## Context

See proposal.md for the motivation. Current state of the Web UI (`src/SetlistCreator.Web`):

- **No Bootstrap is shipped.** `wwwroot/` holds only `app.css`, `app.js` and `favicon.png` (plus `images/surfits-logo.png`, added for this change). `app.css` (about 370 lines) is a hand-written subset of Bootstrap class names (`.row`, `.col-md-6`, `.btn-*`, `.form-control`, `.list-group`, `.table`, `.alert-*`, spacing and flex utilities) with hard-coded colours. Some classes used in markup are not defined at all (for example `small`, `p-0`, `mb-0`, `mt-4`, `ps-4`, `btn-link`, `text-decoration-none`, `text-danger`).
- **Layout** is the Blazor template: `MainLayout.razor` holds a `.sidebar` (gradient) with `NavMenu`, plus `<main><article class="content px-4">`. `NavMenu.razor` has the brand "Setlist Creator", a checkbox `navbar-toggler` with an inline `onclick`, and icons as SVG data URIs in `NavMenu.razor.css`.
- **Pages**:
  - Inline styles in a few places: in `Home.razor`, the search result list `max-height:240px`, the greyed-out `<option>` colour and `style="flex:1"` on break lines; the same `flex:1` in `PrintSetlist.razor`.
  - No page except `PrintSetlist` has a scoped stylesheet.
  - The builder's forms are ordered Album songs, Break, Manual song.
  - Tab titles: `Home` "Setlist Creator", `Setlists` "Manage Setlists", `ImportAlbums` "Import Albums", `Error` "Error"; `NotFound` has none.
- **Reordering** happens only in the page: `Home.razor` `OnDrop` removes the dragged item from `setlist.Items` and inserts it before the drop target, then calls `AutoSave()`. Neither `Setlist` nor `ISetlistService` has a move or reorder operation, and no test covers reordering.
- **Print View**:
  - `PrintSetlist.razor.css` holds the screen preview, the `@media print` A4 rules and the `body.setlist-print-sizing` rules that `window.setlistPrint` (`app.js`) turns on before measuring. `MainLayout.razor.css` hides `.sidebar`/`.top-row` in print.
  - The fitting script measures in the *screen* layout, where the sheet takes the content column's width, not the printed 180 mm.
  - The sheet inherits the body font and colour today. With a dark base, that inheritance would print light text, so the sheet must be pinned.
  - The sheet shows no app name.
  - `PrintSetlist.razor` builds the sheet from *shared* classes (`.list-group`, `.list-group-item`, `.d-flex`, `.fw-semibold`, `.setlist-break-line`, `.text-muted` on the break name). After a restyle these would carry dark-theme colours and padding onto paper (for example, the break name would print `#9db2c8` on white).
  - The item box model (`flex: 1`, row lines) is set only under `@media print`, not under `body.setlist-print-sizing`, so measuring and printing don't use identical rules.
  - Width media queries are evaluated against the printed page (about 180 mm, under 768 px) when printing, but against the window while measuring. Responsive rules can therefore differ between the two.
- **Scoped CSS**: selectors in a `.razor.css` file get the component's scope attribute on their last element. The `html, body { margin: 0 }` rule in `PrintSetlist.razor.css` therefore never matches, so global print rules belong in `app.css`.
- There are no UI tests. CI runs `dotnet build`, `dotnet test` and `openspec validate --all`.

The navigation labels "Builder", "Setlists" and "Import albums" are short labels for the glossary's pages (Setlist Builder, Manage Setlists, Import Albums). The app name "Surfits Setlists" is a product name, not a domain term. The glossary is therefore unchanged (see proposal.md, Impact, for issue #7's dummy album name).

## Goals / Non-Goals

**Goals:**
- One token file that drives every colour, font, spacing and radius.
- The chosen mockup layout, with permanent navigation and usable from 360 px to 1920 px.
- On wide screens the builder shows the current setlist and all three add forms at once.
- Reordering that works by touch and keyboard, with the move rule in the domain model.
- The UI name "Surfits Setlists" everywhere.
- The printed A4 sheet stays unchanged, and font fitting no longer depends on the window width.

**Non-Goals:**
- Adopting a CSS framework or a CSS build step.
- Other new features (the mockup's "● Saved" indicator and "5 songs · 1 break" count are not built), a light theme.
- Renaming code, projects, namespaces, the repo or Azure resources.
- Restructuring the Web project into feature folders (that would be its own refactoring issue).
- UI or visual regression test infrastructure.

**Follow-ups (separate issues, not done here):**
- #26: move the Setlist item operations (`AddSong`, `AddBreak`, remove) onto `Setlist` and replace the JS `eval` focus call with `ElementReference.FocusAsync`;
- #27: a CI check for inline `style=` and colour literals outside `tokens.css`;
- builder error handling that shows raw exception text, and a 2× or SVG Surfits wordmark: not filed.

## Decisions

### D1. Layout: app bar with navigation buttons on wide screens, bottom tab bar on phones (chosen)

Sebastian chose this layout from the mockups. The reference files are in this change folder:
- `mockups/builder-desktop.png` and `mockups/builder-mobile.png` (screenshots);
- `mockups/builder.html` with `mockups/shared.css` (static HTML, open it in a browser and resize it).

The mockup is the visual reference for spacing, shapes and colours. **The specs win where they differ.** These items in the mockup are corrected or extended:
- It shows the brand as a note icon and "Setlist Creator". The brand is the SURFITS wordmark followed by "Setlists" (D10).
- It shows grip handles only. The ▲/▼ move buttons (D9) and the remove (✕) button are **additions to the mockup**.
- It shows no album/song drop-downs. They stay, and show when the search is empty.
- Its sample break lasts 15:00. The default stays 1:00.
- "● Saved" and "5 songs · 1 break" are not built.

Structure:
- **App bar** (`MainLayout.razor`), sticky at the top, deep navy at .92 to .97 opacity. **Rule: no `backdrop-filter`, `filter` or `transform` on the app bar or any ancestor of the navigation.** Any of them makes that element the containing block for `position: fixed`, so the bottom tab bar would stick to the header instead of the viewport. The opacity alone gives the translucent look. NavMenu is rendered inside the app bar, so this rule applies to the app bar.
  - The brand on the left: `<img src="images/surfits-logo.png" alt="Surfits">` followed by the text "Setlists" (Lora, uppercase), both inside one link to `/`. The logo is 541×88 px, white lettering and an 8-ball on a transparent background, made for the navy base.
  - The checker stripe (`.checker`, 8 px, `repeating-linear-gradient`) along its lower edge.
- **Navigation** (`NavMenu.razor`): one `<nav>` with three `NavLink`s ("Builder" with `Match="NavLinkMatch.All"`, "Setlists", "Import albums"), each with an inline SVG icon (the mockup's stroke icons, `currentColor`) and a label. The narrow label of the third entry is "Import": two `<span>`s toggled by CSS, so that there is still only one set of links.
- **Placement**, by CSS on the same `<nav>`:
  - From 768 px up: pill buttons in the app bar to the right of the brand. The active button gets the accent-soft background and an accent outline. Icons are hidden.
  - Below 768 px: a fixed bottom tab bar. Each entry has the icon above the label and is at least 44 px high. The active entry is in the accent text colour. The app bar keeps only the brand, with the logo at `--logo-height-narrow`.
- **Fixed-bar offsets**: below 768 px, `main` gets `padding-bottom: calc(var(--tab-bar-height) + env(safe-area-inset-bottom))`. The tab bar's own padding includes `env(safe-area-inset-bottom)`, and `App.razor`'s viewport meta gets `viewport-fit=cover`. `#blazor-error-ui` sits above the tab bar (`bottom` offset and higher `z-index`). It keeps its light yellow look. The reconnect dialog is a modal `<dialog>` and is drawn above everything.
- Removed: `.sidebar`, the checkbox toggler, the inline `onclick`, `.nav-scrollable`, `.top-row`, the note icon and the template nav styles.
- **Content column**: `main` centred, `max-width: var(--content-max-width)`, padding `--space-5` (wide) and `--space-3` (narrow).

### D2. CSS approach: keep hand-written CSS, organise it around tokens (no Bootstrap)

Options considered:
- *Add real Bootstrap 5 and theme it with its CSS variables*: brings a 200 KB+ dependency and a second naming system for the few components the app uses. A dark, pill-shaped brand look fights Bootstrap's defaults.
- *Tailwind or another utility framework*: needs a Node build step in a .NET-only repo and CI.
- *Keep hand-written CSS* (chosen): the markup already uses Bootstrap-style class names, so they can be restyled with little markup churn. There is no dependency and no build step, and it is small enough to own.

Where the styles live:
- **`wwwroot/tokens.css`** (new): only `:root` custom properties (D3), with the breakpoint constants (D4) in a comment. Linked in `App.razor` before `app.css`.
- **`wwwroot/app.css`**, in sections:
  - `@font-face` (D8);
  - global base: body background gradient, typography, the uppercase Lora headings, links, the `:focus-visible` ring, global `@media print` rules for `html`/`body` (D6);
  - shared components: `.btn*` as pills, `.btn-icon` (square icon buttons for ▲/▼/✕), `.form-*`, `.list-group*`, `.table*`, `.alert*`, `.panel` (the mockup's card), `.segmented` (the switch) with the `.segmented--fill` modifier (segments share the full width), both used by the builder's add-form switch and the Import Albums source switch, `.visually-hidden`;
  - framework- and JS-applied classes, restyled with tokens (allow-list below);
  - the utilities that are actually used.
- **Rule for where a style lives**: a style goes in `app.css` when two or more components use it, or when the framework or JavaScript applies the class. Everything else goes in the component's scoped `.razor.css`:
  - `MainLayout.razor.css`: shell, app bar, checker stripe, content column, print hiding.
  - `NavMenu.razor.css`: buttons and tab bar.
  - New `Home.razor.css`: the builder grid, `.drag-*`, `.setlist-break-line`, item rows, the add forms.
  - New `Setlists.razor.css`: `.sort-header`, the cards.
  - New `ImportAlbums.razor.css`: `.import-list*`.
  - `PrintSetlist.razor.css`: the print sheet's own classes (D6).

  Child component elements (`NavLink`, `InputDate`) need `::deep`.
- **Allow-list of classes applied by the framework or JS.** The class audit must not delete these, and they get token colours:
  - In `app.css`: `.valid.modified`, `.invalid`, `.validation-message`, `.blazor-error-boundary`, `h1:focus`. `.valid.modified` and `.invalid` had colour literals; they now use tokens.
  - `.active`: `NavLink` renders the `<a>` and sets it, so it is styled in `NavMenu.razor.css` as `::deep .nav-link.active`.
  - `body.setlist-print-sizing`: set by `app.js`, used in `PrintSetlist.razor.css` (D6).
- **No colour or font literals outside `tokens.css`**, except:
  - the pinned print sheet rules (D6);
  - the global print reset in `app.css`;
  - the checker stripe's pure black and white (`#fff`/`#111`).

  A reviewer checks this by searching for `#` and `rgb(`.
- **No inline `style=` attributes** in the pages.
- **Class audit**: it covers classes written in markup. Every class used in a `.razor` file is defined, or it is removed from the markup. Classes that no markup uses any more are deleted, except for the allow-list. Deleting happens only after the pages are restyled (task 9.1), so nothing disappears mid-way.

### D3. Design tokens (derived from surfits.de, confirm in review)

Sebastian read these values off www.surfits.de in a browser. They are *derived from surfits.de, to confirm in review*. A contrast check (WCAG 2.x relative luminance) against the composited backgrounds gave the following:
- The panel is `rgba(11,54,96,.78)`. Over the page gradient it composites to about `#0b335a` at the dark end and `#0f3862` at the light end.
- The break row (accent at 16 % over the panel) is about `#1c4873`.
- Every ratio below is the worst case, the light end of the gradient.

| Token | Value | Use | Contrast (worst case) |
|---|---|---|---|
| `--color-bg-start` / `--color-bg-end` | `#1b4167` / `#0a2846` | page background (radial gradient, light at the top) | – |
| `--color-surface` | `rgba(11, 54, 96, .78)` | panels (cards) | – |
| `--color-surface-deep` | `#071d33` | inputs, segmented switch track | – |
| `--color-bar` | `color-mix(in srgb, var(--color-surface-deep) 95%, transparent)` | app bar and tab bar (translucent by opacity only, no `backdrop-filter`, D1) | – |
| `--color-text` | `#eef2f6` | body text | 10.6:1 on panel |
| `--color-text-muted` | `#9db2c8` | labels, secondary text, durations, Duplicate Song Marker, drag grip, ▲/▼ icons | 5.5:1 on panel, 4.8:1 on page |
| `--color-placeholder` | `#6f88a3` | input placeholders (on `--color-surface-deep` only) | 4.65:1 on input |
| `--color-border` | `rgba(255, 255, 255, .09)` | dividers (decorative only) | – |
| `--color-input-border` | `#6a87a6` | form field and icon-button borders (**adjusted**: `.09` white is only 1.3:1, and a control boundary needs 3:1) | 3.2:1 on panel |
| `--color-accent` | `#5f9acf` | primary button fill, active switch segment, focus ring, outline-button border | navy text on it 5.7:1; 4.0:1 against the panel (passes 3:1 for UI) |
| `--color-accent-soft` | `rgba(95, 154, 207, .16)` | active nav pill, break row background | – |
| `--color-highlight` | `color-mix(in srgb, var(--color-surface-deep) 50%, transparent)` | start tint of the moved-item highlight (D9). It *darkens* the row: any accent tint dropped the break row's text below 4.5:1 (it is only 4.65:1 without a tint). It is paired with a 4 px bar in `--color-accent-text` | text on a highlighted row stays at or above its normal ratio |
| `--color-accent-text` | `#8cbbe3` | accent-coloured *text*: panel headings (h2), outline-button labels, break name and duration, active tab bar entry (**adjusted**: `#5f9acf` as text is only 4.0:1 on the panel and 3.2:1 on the break row) | 5.9:1 on panel, 4.65:1 on break row |
| `--color-on-accent` | `#071d33` | text on accent fills | 5.7:1 |
| `--color-danger` | `#e0645c` | danger button border and fill | 3.5:1 (UI) |
| `--color-danger-text` | `#f2938c` | danger text: ✕ and delete labels, error alert text (**adjusted**: `#e0645c` as text is 3.5:1) | 5.3:1 on panel, 4.7:1 on page |
| `--color-success` | `#5cc28a` | "Imported ✓", success alert text | 5.4:1 on panel |
| `--color-danger-solid` / `--color-on-danger-solid` | `#b32121` / `#fff` | Blazor error boundary (solid red box, white text) | – |
| `--color-notice-bg` / `--color-notice-text` | `#ffffe0` / `#1b1b1b` | Blazor error banner (`#blazor-error-ui`), keeps its light notice look | – |
| `--color-backdrop` | `rgba(0, 0, 0, .6)` | dimmed page behind the reconnect dialog | – |
| `--font-family-heading` | `"Lora", Georgia, serif` | h1 to h3, brand text, total duration. Uppercase, `letter-spacing: .06em`, weight 500 | – |
| `--font-family-base` | `"Open Sans", "Segoe UI", Arial, sans-serif` | everything else | – |
| `--font-size-sm/base/lg/xl/2xl` | `0.8125rem / 1rem / 1.125rem / 1.375rem / 1.75rem` | type scale (inputs at least 1rem) | – |
| `--font-weight-normal/medium/semibold/bold` | `400 / 500 / 600 / 700` | medium: headings, brand text | – |
| `--line-height-base` | `1.5` | – | – |
| `--space-1 … --space-6` | `0.25 / 0.5 / 0.75 / 1 / 1.5 / 2rem` | spacing scale | – |
| `--radius-sm` / `--radius-md` / `--radius-lg` / `--radius-pill` | `6px / 8px / 12px / 999px` | icon buttons, badges / inputs / panels / buttons, nav pills, switch | – |
| `--shadow-panel` | `0 10px 30px rgba(0, 0, 0, .25)` | panels | – |
| `--control-min-height` | `44px` | controls on narrow screens (also the ▲/▼/✕ width there) | – |
| `--content-max-width` | `1200px` | content column | – |
| `--app-bar-height` / `--tab-bar-height` | `3.5rem / 4rem` | offsets | – |
| `--logo-height` / `--logo-height-narrow` | `32px / 20px` | wordmark height (about 197 px and 123 px wide) | – |

The Duplicate Song Marker uses `--color-text-muted` instead of the mockup's dimmer `#6f88a3` (3.25:1, fails). It stays distinguishable from the normal `--color-text` rows. Muted text on the break row is 4.3:1, which fails, so the break row's name and duration use `--color-accent-text`. The final contrast check (task 9.5) re-measures in the browser.

### D4. Responsive breakpoints

Custom properties don't work inside `@media`, so the breakpoints are constants, written literally. Mobile-first `min-width` queries (768 px, 1024 px) are the default. Rules that apply to the narrower range only may use `max-width: 767.98px` or `max-width: 1023.98px`; the `.98` avoids a gap or overlap at fractional widths. The `tokens.css` header comment documents both forms. The width classes:
- **narrow**: below 768 px.
  - Bottom tab bar, brand-only app bar, `--control-min-height`.
  - Manage Setlists as cards.
  - Builder with the setlist first and the add-form switch, item rows with the duration as a second line (D9), drag handle hidden.
- **medium**: `@media (min-width: 768px)`.
  - Navigation buttons in the app bar, Manage Setlists as a table.
  - The builder still has the setlist first and the switch, because the one-row add forms need more than half of a 768 px screen.
  - Item rows on one line, drag handle shown.
- **wide**: `@media (min-width: 1024px)`. Builder in two columns (`grid-template-columns: 5fr 7fr`, add panel left), switch hidden, all forms shown.

Manual checks run at 360, 390, 768, 1024, 1440 and 1920 px.

### D5. How the pages map to the new layout

| Page | Navigation entry | Tab title | Layout |
|---|---|---|---|
| Setlist Builder `/` | "Builder" (exact match) | "Surfits Setlists" | Heading "Surfits Setlists" and the intro text (the intro is hidden below 768 px, as in the mockup). Two `.panel`s in a grid, see D7. **Add panel** (heading "Add to setlist" on wide screens): "Album song" form (search box, scrolling result list with "Add" buttons, or album/song drop-downs with "Add selected song"), then "Manual song" and "Break" as compact one-row forms (`grid-template-columns: 1fr 5.5rem auto`: title or name, `mm:ss`, button). These have small uppercase sub-headings and their labels ("Song title", "Break name", "Duration (mm:ss)") kept for screen readers through `.visually-hidden`, with placeholders shown. Button texts stay as specified ("Add manual song", "Add break"). **Current setlist panel** (first in the DOM, D7): header row with "Current setlist" and "Print view", a venue/date grid, the item list (D9), and the total, shown with the specified text and the value large in Lora. |
| Manage Setlists `/setlists` | "Setlists" | "Manage Setlists · Surfits Setlists" | From 768 px a table restyled with tokens. Below 768 px the same `<table>` is shown as cards, with CSS only: rows `display: grid`, each `<td>` carries `data-label="<column name>"` shown through `::before`, and the `<thead>` row becomes a wrapping sort bar with the existing header buttons. No change to `@code`. |
| Import Albums `/import` | "Import albums" (narrow: "Import") | "Import Albums · Surfits Setlists" | Source buttons as a `.segmented` group. The artist input and the Search button sit in one row and stack below 768 px. `.import-list` rows restyled, "Imported ✓" in the success colour. |
| Print View `/print/{id}` | none (unchanged) | "{venue} — Print" (unchanged) | App chrome on screen and the controls restyled as pills. The sheet has its own classes and no `.panel` (D6). |
| Not Found | none | "Not Found · Surfits Setlists" (new `<PageTitle>`) | Base styles only. |
| Error | none | "Error · Surfits Setlists" | Base styles only. |

`FocusOnNavigate` keeps selecting `h1`. Every routable page keeps its `h1`.

### D6. Print View: affected on screen only, printed sheet decoupled and pinned

**Own classes.** First step, before any shared component is restyled: the sheet stops using shared classes.
- `PrintSetlist.razor` renders the sheet with classes that only `PrintSetlist.razor.css` defines:
  - `.print-sheet` (replaces `.setlist-print-page`);
  - `.print-sheet-header`;
  - `.print-sheet-list` (replaces `.list-group setlist-print-content`);
  - `.print-sheet-item`;
  - `.print-sheet-number`;
  - `.print-sheet-break` with its own divider lines and name.
- No `.list-group*`, `.d-flex`, `.fw-semibold`, `.text-muted`, `.setlist-break-line` or `.panel` on or inside the sheet.
- `app.js` queries `.setlist-print-content`. That one class name stays on the list as a plain hook, with no styles of its own except those in `PrintSetlist.razor.css`, so the print-fitting logic in `app.js` stays unchanged.
- The print controls stay outside `.print-sheet` and may use shared button classes.

**One rule set for measuring and printing.** The sheet rules, the item box model (`flex: 1`, row lines, padding 0) included, are written once, unconditionally (no media query, no body class). So the layout that `app.js` measures is exactly the layout that prints. The rules are:
- `font-family: "Helvetica Neue", Helvetica, Arial, sans-serif`;
- `color: #000`, `background: #fff`;
- `text-transform: none; letter-spacing: normal` on the header;
- the existing header sizes and `#444`/`#ccc` greys.

**What is conditional.**
- *Screen preview*: inside `@media screen`, under `body:not(.setlist-print-sizing)`. It overrides the sheet rules: header hidden, list at most 45 % of the viewport height and scrolling, 0.9rem. While `app.js` measures, the body class switches the preview off, so the unconditional sheet rules apply.
- *Measuring width*: only `width: 180mm` sits under `body.setlist-print-sizing`. It is the only width input while measuring; on paper the sheet fills the 180 mm content box of the page. `height: 267mm` is part of the unconditional rules.
- *Print only*: `@page` (A4 portrait, 15 mm margins) and hiding the print controls sit under `@media print`.
- No other media query in the app targets the sheet's classes, so the narrow (below 768 px) rules that apply when printing can't change the sheet.

**Chrome and page.**
- `MainLayout.razor.css` `@media print`: hide the app bar (logo, brand, checker stripe) and the navigation (app bar buttons and tab bar), and remove the content padding, `max-width` and the bottom padding reserved for the tab bar.
- `app.css` global `@media print { html, body { background: #fff; color: #000; } }`, so that the dark base never reaches the paper.

**Unchanged:**
- No logo and no app name on the sheet.
- The tab title stays "{venue} — Print", because Chrome and Edge print the title in the page header when headers are on.
- The before/after PDF comparison (tasks 1.2, 3.2 and 8.2) proves the sheet looks the same. One intended difference: on main, the fitting measured at the window's width and could choose a size at which the last row was clipped on paper. Now the measurement uses the printed width, so the fitted font can come out somewhat smaller than on main, and the sheet always fits on one page.

### D7. Builder add-form switch (UI state in `Home.razor`)

- `Home.razor` gets a private enum `AddForm { AlbumSong, ManualSong, Break }`, a field `visibleAddForm = AddForm.AlbumSong` and a `ShowAddForm(AddForm)` method.
- The switch renders three `<button type="button" aria-pressed="…">` inside `.segmented`.
- Each form wrapper gets the class `add-form--hidden` unless it is the visible one. `Home.razor.css` applies `display: none` to that class only below 1024 px. From 1024 px the switch is hidden and every form is shown.
- No switch handler touches the Setlist or calls `AutoSave`. Form fields keep their bound values, because hidden forms are still rendered, only not displayed.
- **DOM order: the "Current setlist" panel first, the add panel second.** That is "setlist first", as Sebastian decided. Narrow and medium screens show the DOM order. From 1024 px, `grid-template-areas: "add setlist"` with `grid-area` on both panels puts the add panel in the left column. The only mismatch between visual and Tab order is then on wide screens, between two headed regions, which is acceptable (Risks).

### D8. Fonts: the committed self-hosted woff2 files, no CDN

- The fonts are committed in `wwwroot/fonts/` (commit `51f3ca4`): `lora-latin.woff2`, `lora-latin-ext.woff2`, `open-sans-latin.woff2`, `open-sans-latin-ext.woff2`, `Lora-OFL.txt`, `OpenSans-OFL.txt` and a `README.md` with sources and `unicode-range` values.
- The files are variable fonts. One file per subset covers all weights that the app uses (Lora 500/600, Open Sans 400/600/700).
- `@font-face` rules at the top of `app.css`: two per family (latin and latin-ext), the same `font-family`, `font-weight: 400 700` (a range, because the fonts are variable), `font-display: swap`, and the `unicode-range` values from `fonts/README.md`.
- The fallback stacks stay in the tokens (Georgia; Segoe UI, Arial), but no task depends on missing files.
- Rejected: linking Google Fonts (the mockup's `@import`). It makes an external request to Google on every page load, which is a GDPR concern and breaks the "no external requests" rule.

### D9. Reordering with move buttons (addition to the mockup)

**Domain.** The move rule belongs with the data it changes (coding guidelines section 2). `Setlist` gets:

```csharp
/// Moves the item at fromIndex so that it ends up at toIndex; the other items keep their relative order.
public void MoveItem(int fromIndex, int toIndex)
```

- **Why the key is the index, not the item:** `SetlistItem` is a record with value equality, and the Duplicate Song Marker allows the same Song on a Setlist twice. Two equal items can't be told apart by value, so the position is the only reliable key.
- It throws `ArgumentOutOfRangeException` when either index is outside `0..Items.Count-1`. A wrong index is a programming error (the UI disables ▲ on the first and ▼ on the last item), so an exception is right here, not a result type.
- `fromIndex == toIndex` is a no-op.
- It mutates `Items` like every other Setlist change today (`Setlist` is a mutable class; `ISetlistService` and persistence are unchanged).
- No up/down convenience methods: "up" is `MoveItem(i, i - 1)`, and keeping one method keeps one rule.
- The existing drag and drop drop handler is changed to call `setlist.MoveItem(from, from < index ? index - 1 : index)`. This is the same arithmetic it does inline today, so both paths share the rule. The "Reordering By Drag And Drop" scenarios still hold.
- Tests: `tests/SetlistCreator.Backend.Tests/SetlistTests.cs`, named as behaviour, matching the `setlist-composition` delta "Moving A Setlist Item": up, down, others keep their relative order, a Break moves like a Song, same index is a no-op, and out of range throws and leaves the items unchanged.
- **Ownership.** Item-list operations belong on `Setlist`. Today `ISetlistService.AddSong`/`AddBreak` and the page-level `Items.RemoveAt` live elsewhere. They move onto `Setlist` in follow-up issue #26. This change only adds `MoveItem` in the right place and doesn't move `RemoveItem`. No ADR.

**Web** (`Home.razor`):
- `MoveItemUp(int index)` and `MoveItemDown(int index)` call `setlist.MoveItem(...)` and then `AutoSave()`, the same path as the drop handler and `RemoveItem`.
- **Stale clicks are ignored.** A click can arrive for a row that the server has already changed, for example a double tap or a second click before the re-render, so its index may be out of range. The page checks both indexes first and does nothing (no move, no save) if either is out of range; remove does the same. `Setlist.MoveItem` still throws for out-of-range indexes, because inside the domain that is a programming error.
- **Focus follows the moved item.** Rows have no `@key` (items are values and may repeat), so after a re-render the clicked button belongs to the neighbour. The page therefore remembers the target and, in `OnAfterRenderAsync`, focuses the same button (▲ or ▼) on the moved item's new row with `ElementReference.FocusAsync`. If that button is disabled there (the item reached the first or last position), it focuses the other move button. So repeated keyboard presses keep moving the same item.
- Song numbers are computed at render time, so they update by themselves.
- **One row template**: one `<li>` per item, carrying the shared drag attributes, and one `.btn-icon` action group written once: ▲ (`aria-label="Move up"`, `title="Move up"`, `disabled` on index 0), ▼ (`aria-label="Move down"`, `disabled` on the last index), and the existing ✕. Only the content (number and name, or break divider and name) is switched by item type. Today's two copies of the row markup become one. No separate `SetlistItemRow` component.
- **Dragging only from 768 px.** `draggable="true"` can't depend on a media query. `Home.razor.css` hides the grip below 768 px and sets `-webkit-user-drag: none; user-select: auto` there. `wwwroot/app.js` adds `window.setlistBuilder.watchDragging(dotNetReference)` / `unwatchDragging()`, a `matchMedia("(min-width: 768px)")` listener that reports changes back through a `DotNetObjectReference`. It is started in `OnAfterRenderAsync(firstRender)` and stopped on dispose, and the page renders `draggable` as `false` while the query is false.

**Shown at every width.** On wide screens they are 32 px square, muted, next to ✕. They make reordering possible with the keyboard, which drag and drop never was.

**Narrow rows** (below 768 px), to fit three 44 × 44 px buttons in a 360 px viewport (panel inner width about 300 px):
- the grip is hidden and rows are not draggable;
- the row is `number | name with the duration as a small muted second line | ▲ ▼ ✕`, as in the mockup's search result rows, and long names wrap;
- Break rows use the same structure, with the break line style kept on the name.

From 768 px rows are one line: grip, number, name, duration, buttons.

**Moved item highlight** (requirement "Moved Item Highlight"). After a move, the row is easy to lose, especially on a phone after it jumps one position. So the moved item's row is briefly highlighted at its new position, which helps to find it and tap again.
- *State in the page*: `Home.razor` keeps `movedIndex` (the moved item's new index) and a `moveCount`. `MarkMoved(newIndex)` is called after `setlist.MoveItem` in both the button path and `OnDrop`. Adding, removing and loading another Setlist clear `movedIndex`. Nothing goes into the domain or the save.
- *Fade in CSS only*: the row gets `is-moved` and `data-move-phase="moveCount % 2"`. `Home.razor.css` runs a 1.4 s `ease-out` animation, alternating between two identical keyframes (`moved-a` / `moved-b`) by phase, so that a second move of the same row restarts the animation (a CSS animation doesn't restart when only its target element stays the same). No timer, JS or re-render is needed to end it.
- *Inset box-shadows*: the animation fades an `inset 4px 0 0` bar in `--color-accent-text` and an `inset 0 0 0 100vmax` `--color-highlight` tint. The row keeps its own background (the break row's accent-soft background stays), and the layout doesn't shift.
- *Reduced motion*: under `prefers-reduced-motion: reduce`, `animation-timing-function: step-end` shows the same highlight statically for the period, then drops it.

**Focus**: see "Focus follows the moved item" above. It is specified in the "Reordering With Move Buttons" requirement.

### D10. App name "Surfits Setlists" (UI text only)

- App bar brand: the wordmark image (alt "Surfits") plus the text "Setlists". The band name is not repeated, and the brand reads as "Surfits Setlists".
- Builder heading and tab title "Surfits Setlists". Other tab titles follow "{page name} · Surfits Setlists" (D5). The Print View is the exception.
- A grep for "Setlist Creator" in `src/SetlistCreator.Web/Components` must return nothing (task 9.6).
- Not renamed: `SetlistCreator.slnx`, project and namespace names, the repo, `README.md`, the Azure scripts and resources, and `AGENTS.md`.
- The spec deltas update every baseline requirement that names visible text: app-navigation brand, builder title/heading, Manage Setlists title, Import Albums title.

## Risks / Trade-offs

- [Scope grew with a functional addition (move buttons, `Setlist.MoveItem`)] → Sebastian asked for it explicitly, because reordering on phones is frequent. It is small: one domain method with tests, two handlers, markup. It is specified in its own requirement, so the reviewer can check it on its own. It raises the size from M to M+ but not to L.
- [Changing `OnDrop` to use `MoveItem` breaks drag and drop] → Same arithmetic, covered by the domain tests. The drag and drop scenarios (A→C gives B, A, C, D; D→B gives A, D, B, C) are checked by hand on desktop (task 2.3), before any restyle.
- [The dark base or uppercase headings leak into the printed sheet] → Global print reset in `app.css`, pinned sheet typography in `PrintSetlist.razor.css`, and a before/after PDF comparison.
- [The 180 mm measuring width changes fitted font sizes for Setlists with long names] → This is intended (fitting now matches the printed width). The PDF comparison documents the difference.
- [The bottom tab bar covers content or the error banner] → Padding and safe-area offsets, the banner placed above the bar. Manual check at 360 px with the banner forced visible.
- [The surfits.de-derived palette doesn't meet AA in some uses] → Text variants for accent and danger, a muted Duplicate Song Marker, a stronger input border. The contrast is re-measured in task 9.5.
- [Narrow item rows get taller (two lines) and long setlists get longer on phones] → Accepted for reliable 44 px targets. Proposal Open Question 3.
- [CSS-only cards in Manage Setlists hurt accessibility (a table shown as a grid)] → Keep the `<table>` semantics, and use `data-label` only for the visual label.
- [On wide screens the Tab order (setlist first) differs from the visual order (add panel left)] → Both are headed regions, and the setlist-first DOM matches the phone layout and Sebastian's priority. Accepted.
- [Restyling shared classes leaks onto the printed sheet] → The sheet gets its own classes before any shared component is restyled (task group 3 comes before the restyle in group 5), and one rule set serves measuring and printing (D6).
- [`backdrop-filter` on the app bar pins the fixed tab bar to the header] → Rule in D1, and a scroll check in task 6.3.
- [The wordmark is 541×88 and gets blurry at 2× on phones] → Accepted for now. A 2× or SVG version can replace the file later.
- [No UI tests, so regressions are only caught by hand] → Explicit manual check tasks per page and width. The reviewer runs the app.

## Migration Plan

Front-end change plus one domain method, deployed with the normal deploy script (agents don't run it). Rollback is reverting the merge commit. No data or configuration migration: saved setlists are unaffected.

## Open Questions

All open questions are in proposal.md and are to be confirmed in PR review. None of them blocks a task. Each has a proposed default that the tasks follow, and a different answer changes only a token value, a label or one CSS rule.
