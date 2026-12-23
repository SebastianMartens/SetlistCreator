## Context

See proposal.md for the motivation. Current state of the Web UI (`src/SetlistCreator.Web`):

- **No Bootstrap is shipped.** `wwwroot/` holds only `app.css`, `app.js` and `favicon.png`. `app.css` (about 370 lines) is a hand-written subset of Bootstrap class names (`.row`, `.col-md-6`, `.btn-*`, `.form-control`, `.list-group`, `.table`, `.alert-*`, spacing and flex utilities) with hard-coded colours. Some classes used in markup are not defined at all (for example `small`, `p-0`, `mb-0`, `mt-4`, `ps-4`, `btn-link`, `text-decoration-none`, `text-danger`).
- **Layout** is the Blazor template: `MainLayout.razor` holds a `.sidebar` (gradient) with `NavMenu`, plus `<main><article class="content px-4">`. `NavMenu.razor` has a checkbox `navbar-toggler` and an inline `onclick` that clicks it, and icons as SVG data URIs in `NavMenu.razor.css`. The sidebar becomes a top block below 641 px.
- **Pages** use inline styles in a few places (`Home.razor`: search result list `max-height:240px`, greyed-out `<option>` colour, `style="flex:1"` on break lines; the same `flex:1` in `PrintSetlist.razor`). No page except `PrintSetlist` has a scoped stylesheet.
- **Print View**: `PrintSetlist.razor.css` holds the screen preview, the `@media print` A4 rules and the `body.setlist-print-sizing` rules that `window.setlistPrint` (`app.js`) turns on before measuring. `MainLayout.razor.css` hides `.sidebar`/`.top-row` in print. The fitting script measures in the *screen* layout, where the sheet takes the content column's width (window width minus the 250 px sidebar), not the printed 180 mm.
- `App.razor` links `app.css` and the generated `SetlistCreator.Web.styles.css` (scoped CSS bundle) through `@Assets[...]`.
- There are no UI tests. CI runs `dotnet build`, `dotnet test` and `openspec validate --all`.

This change touches only the Web project's markup and styles. It changes no domain behaviour, adds no glossary terms (app bar and navigation buttons are UI chrome, not domain language) and adds no new feature folder.

## Goals / Non-Goals

**Goals:**
- One token file that drives every colour, font, spacing and radius, so that the surfits.de values can be dropped in later without touching component styles.
- A layout without a sidebar, with always-visible navigation buttons, usable from 360 px to 1920 px.
- The three pages restyled and usable on a phone. Behaviour as in the specs, apart from the deltas in this change.
- A printed A4 sheet that is unchanged, and font fitting that no longer depends on the window width.

**Non-Goals:**
- Adopting a CSS framework or a CSS build step.
- New features, touch reordering, quick mobile editing, dark mode (tokens are structured so a theme can be added later, but none is built).
- Restructuring the Web project into feature folders (not part of this change; that would be its own refactoring issue).
- UI or visual regression test infrastructure.

## Decisions

### D1. Layout option: TBD, see mockups

Sebastian picks the navigation and layout structure from at least three example layouts (screenshots) before task group 4 is built. All options share the following, which the specs already fix:
- no sidebar, no hamburger toggler;
- a top app bar with the brand "Setlist Creator" and the note icon, linking to `/`;
- three always-visible navigation buttons with the existing labels and routes, the current one highlighted (`NavLink`, `Match="NavLinkMatch.All"` for `/`);
- page content in a centred column, `max-width: var(--content-max-width)`;
- all chrome hidden in print.

Candidate options for the mockups (suggestions, not decisions):
- **A. App bar plus bottom tab bar.** From 768 px up, the buttons sit in the app bar, right-aligned. Below 768 px, a fixed bottom bar holds three icon-and-label buttons (thumb reach, room for a later mobile editing action).
- **B. Segmented control under the app bar.** A sticky full-width row of three pill buttons (segmented control) under the brand bar at every width. Simple, and the same at every width.
- **C. Floating pill bar.** A rounded floating button bar, centred at the bottom of the viewport at every width, with the brand bar on top. The most "app-like" look.

A layout that hides the navigation behind a start screen or a menu would not satisfy the "Navigation Menu" delta. If Sebastian prefers such a layout, the delta has to change.

Implementation rules that hold for any option:
- `NavMenu.razor` renders the brand-free `<nav>` with the three `NavLink`s once. `MainLayout.razor` places the brand and `NavMenu`. One `<nav>` landmark, with its placement done by CSS (no second copy of the links for mobile).
- The checkbox toggler, the inline `onclick` and the `.nav-scrollable`/`.top-row` template styles are removed.
- The icons stay inline SVG (Bootstrap Icons, MIT, as today) in `NavMenu.razor.css`, coloured with `currentColor` or a token.
- A fixed bar reserves its space: `main` gets matching padding, `env(safe-area-inset-bottom)` is respected, and `App.razor`'s viewport meta gets `viewport-fit=cover`. `#blazor-error-ui` is lifted above a fixed bottom bar (z-index and offset), so the "Responsive Layout" scenario holds.

When the option is chosen, the "Navigation Menu" delta gets its placement sentence made specific, and tasks 4.x are refined.

### D2. CSS approach: keep hand-written CSS, organise it around tokens (no Bootstrap)

Options considered:
- *Add real Bootstrap 5 and theme it with its CSS variables*: brings a 200 KB+ dependency and a second naming system for the few components the app uses, and theming Bootstrap toward an external brand fights its defaults.
- *Tailwind or another utility framework*: needs a Node build step in a .NET-only repo and CI.
- *Keep hand-written CSS* (chosen): the markup already uses Bootstrap-style class names, so existing classes can be restyled with almost no markup churn. There is no dependency and no build step, and it is small enough to own.

Rules:
- **`wwwroot/tokens.css`** (new): only `:root` custom properties (D3). It is linked in `App.razor` before `app.css`.
- **`wwwroot/app.css`**: global base (reset, typography, links, focus ring), shared components (`.btn*`, `.form-*`, `.list-group*`, `.table*`, `.alert*`, `.card`, `.import-list*`, `.drag-*`, `.setlist-break-line`) and the utilities actually used. It is ordered in those sections, and every value comes from a token.
- **Scoped `*.razor.css`** for layout and page-specific rules: `MainLayout.razor.css` (shell, app bar, content column, print hiding), `NavMenu.razor.css` (navigation buttons), new `Home.razor.css`, `Setlists.razor.css` and `ImportAlbums.razor.css` (page layout and the former inline styles), `PrintSetlist.razor.css` (unchanged ownership). Child component elements (`NavLink`, `InputDate`) need `::deep`.
- **No colour, font or pixel literals outside `tokens.css`**, except in the print sheet rules in `PrintSetlist.razor.css` (D6) and `0`/`1px` borders. A reviewer can check this by searching for `#` and `rgb(` in the CSS files.
- **No inline `style=` attributes** in the pages. They move to classes.
- **Utility audit**: every class used in a `.razor` file is either defined in `app.css` or a scoped file, or removed from the markup. Dead classes in `app.css` (`.ps-3`, `.navbar`, `.container-fluid`, `.darker-border-checkbox` and similar) are deleted.

### D3. Design tokens (values provisional until Sebastian confirms the surfits.de look)

I can't read www.surfits.de from here, so no brand value below is presented as Surfits'. The **provisional** value of each token is the colour or font the app uses today, so that the first build looks familiar and nothing is invented. When Sebastian supplies the brand colours and fonts (proposal Open Question 2), only the values in `tokens.css` change. Each token gets a short comment saying what it is for.

| Token | Purpose | Provisional value (source) |
|---|---|---|
| `--color-bg` | page background | `#ffffff` |
| `--color-surface` | cards, panels | `#ffffff` |
| `--color-surface-alt` | striped rows, subtle panels | `#f5f6f8` (close to today's stripes and hover) |
| `--color-text` | body text | `#212529` (today) |
| `--color-text-muted` | secondary text, Duplicate Song Marker | `#6c757d` (today, 4.7:1 on white) |
| `--color-border` | borders, dividers | `#dee2e6` (today) |
| `--color-primary` / `--color-primary-hover` / `--color-on-primary` | primary buttons, active navigation | `#1b6ec2` / `#1761aa` / `#ffffff` (today) |
| `--color-accent` | highlights, selected list item edge | to confirm (Surfits accent); provisional = primary |
| `--color-highlight` | selected/active list item background | `#e8f0fe` (today) |
| `--color-app-bar-bg` / `--color-app-bar-text` | app bar (and nav bar) | `#052767` / `#ffffff` (today's sidebar start colour) |
| `--color-danger`, `--color-danger-bg`, `--color-danger-text` | remove/delete, error alert | `#dc3545`, `#f8d7da`, `#842029` (today) |
| `--color-success`, `--color-success-bg`, `--color-success-text` | "Imported ✓", success alert | `#198754`, `#d1e7dd`, `#0f5132` (today) |
| `--color-focus` | focus ring | `#258cfb` (today) |
| `--font-family-base` / `--font-family-heading` | body / headings | system stack `system-ui, -apple-system, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif` for both (to confirm) |
| `--font-size-sm/base/lg/xl/2xl` | type scale | `0.875rem / 1rem / 1.25rem / 1.5rem / 2rem` |
| `--font-weight-normal/semibold/bold` | weights | `400 / 600 / 700` |
| `--line-height-base` | body line height | `1.5` |
| `--space-1 … --space-6` | spacing scale (4 px base) | `0.25 / 0.5 / 0.75 / 1 / 1.5 / 2rem` |
| `--radius-sm/md/lg` | corner radii | `0.25 / 0.375 / 0.75rem` |
| `--shadow-sm/md` | card and bar elevation | `0 1px 2px rgb(0 0 0 / .08)` / `0 4px 12px rgb(0 0 0 / .12)` |
| `--control-min-height` | buttons and inputs on narrow screens | `44px` |
| `--content-max-width` | centred content column | `1200px` |
| `--app-bar-height` | app bar height, for offsets | `3.5rem` |

Webfonts: none until Sebastian names one. If one is chosen, it is self-hosted as `woff2` under `wwwroot/fonts/` with its licence file. No Google Fonts or other CDN (privacy, and no external requests from the app).

### D4. Responsive breakpoints

Custom properties don't work inside `@media`, so the two breakpoints are constants, documented in a comment in `tokens.css` and used literally in media queries (mobile-first, `min-width`):
- **narrow**: below 768 px. Single column, `--control-min-height` applied, Manage Setlists as cards.
- **medium**: `@media (min-width: 768px)`. Manage Setlists as a table. Builder panels still stacked.
- **wide**: `@media (min-width: 1024px)`. Builder panels side by side (`grid-template-columns: 1fr 1fr`).

Navigation placement per width follows the chosen layout option (D1). Manual checks run at 360, 390, 768, 1024 and 1440 px.

### D5. How the pages map to the new layout

| Page | Navigation button | Layout in this change |
|---|---|---|
| Setlist Builder `/` | "Setlist Builder" (exact match) | Two `.panel` cards (song picker, "Current setlist") in a CSS grid. Stacked below 1024 px, picker first (proposal Open Question 3). The "Print view" button stays in the "Current setlist" panel header. The search result list scrolls inside its panel (class instead of inline `max-height`). Break lines lose the inline `flex:1`. The greyed-out `<option>` uses a class with `--color-text-muted`. |
| Manage Setlists `/setlists` | "Manage Setlists" | Below 768 px, the same `<table>` markup is shown as cards, with CSS only: rows `display: grid`, each `<td>` carries `data-label="<column>"` shown through `::before`, and the `<thead>` row becomes a horizontal, wrapping sort bar with the existing header buttons. No change to `@code`, so sorting and editing stay identical. |
| Import Albums `/import` | "Import Albums" | Source buttons as a wrapping segmented group. The artist search input and button stack below 768 px. Lists keep `.import-list` restyled with tokens. |
| Print View `/print/{id}` | none (unchanged) | App chrome on screen, print controls restyled. See D6. |
| Not Found, Error | none | Restyled through the base styles only. |

`FocusOnNavigate` keeps selecting `h1`. Every routable page that has an `h1` keeps it.

### D6. Print View: affected on screen only, printed sheet pinned

- The new chrome classes (app bar, navigation) are hidden in `@media print` in `MainLayout.razor.css`, and the content column loses padding and `max-width` in print. This replaces today's `.sidebar`/`.top-row` rule.
- `PrintSetlist.razor.css` pins the sheet's typography in both `@media print` and `body.setlist-print-sizing`: `font-family: "Helvetica Neue", Helvetica, Arial, sans-serif`, `color: #000`, `background: #fff`, and the existing header sizes and `#444`/`#ccc` greys. These are the only literals allowed outside `tokens.css`, because the sheet must not change when the brand tokens do.
- In `body.setlist-print-sizing` the `.setlist-print-page` gets `width: 180mm` (210 mm minus 2 × 15 mm margins), so the measurement in `app.js` sees the printed line width. This only adds a CSS rule; `app.js` is unchanged.
- The `list-group` restyle in `app.css` must not leak into the printed list. The print rules in `PrintSetlist.razor.css` already override borders and padding; the before/after PDF check (task 6.3) proves it.

### D7. Behaviour and code stay put

No `@code` block changes, except where markup needs a class value. `data-label` attributes are static strings that equal the column names. The specs that this change doesn't modify (`album-import`, the rest of `setlist-builder` and `setlist-management`) must keep holding. The manual checks walk their scenarios at phone width.

## Risks / Trade-offs

- [Restyled `.list-group`/`.btn` change the printed sheet] → Print typography is pinned in `PrintSetlist.razor.css`, and the tasks compare a before and an after PDF of the same Setlist.
- [The 180 mm measuring width changes fitted font sizes for Setlists with long names] → This is intended (fitting now matches the printed width). The PDF comparison documents the difference.
- [A fixed bottom bar, if chosen, covers content or the error banner] → Padding and safe-area offset on `main`, error banner offset. Manual check at 360 px with the banner forced visible.
- [CSS-only cards in Manage Setlists hurt accessibility (a table shown as a grid)] → Keep the `<table>` semantics, and use `data-label` only for the visual label. Checked by navigating with the keyboard.
- [Provisional tokens look "unbranded"] → Accepted. Swapping the values is isolated in `tokens.css`.
- [Drag and drop reordering stays unusable on most phones] → Out of scope (proposal Open Question 4). Documented.
- [No UI tests, so regressions are only caught by hand] → Explicit manual check tasks per page and width. The reviewer runs the app.

## Migration Plan

Pure front-end change, deployed with the normal deploy script (agents don't run it). Rollback is reverting the merge commit. No data or configuration migration.

## Open Questions

The blocking questions are listed in proposal.md (Open Questions). Of those, only the layout option (1) blocks a task group (4). The brand values (2) change only `tokens.css`. Questions 3 to 7 have proposed defaults that the tasks follow. If Sebastian picks a different answer, the affected task is adjusted.
