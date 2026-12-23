## MODIFIED Requirements

### Requirement: One-Page A4 Print Layout
Printing SHALL use A4 portrait with 15 mm page margins. All app chrome SHALL be hidden when printing: the app bar with the Surfits logo, the app name and the checker stripe, the navigation buttons and the bottom tab bar. The content padding, maximum width and page background SHALL be removed. The print page container SHALL be 267 mm high and the list of items SHALL fill it, with each item row sharing the height equally and separated by a thin grey line. The header (venue and details) SHALL be hidden on screen and shown when printing. The printed sheet SHALL keep its own typography, independent of the app's visual style: black text on a white background, font family "Helvetica Neue", Helvetica, Arial, sans-serif, with the header sizes and greys unchanged, and no logo. The sheet SHALL be styled only by the Print View's own rules: the app's visual style and its width-dependent (responsive) rules SHALL NOT change the printed sheet. While `setlist-print-sizing` is active, the print page container SHALL be 180 mm wide (the printable A4 width), so that the font fitting measures the same line width that is printed, whatever the width of the browser window.

#### Scenario: Printing hides navigation
- **WHEN** the page is printed
- **THEN** the app bar (logo, app name, checker stripe), the navigation buttons, the bottom tab bar and the Print/Back controls are not part of the output

#### Scenario: Printed sheet looks as before
- **WHEN** a Setlist with 12 Songs and one Break is printed to PDF before and after this change
- **THEN** both PDFs are one A4 page and show the same header, the same font family, black text on white and the same row division. The fitted font size can be smaller than before, because the fitting now measures at the printed width instead of the window's width (which could choose a size at which the last row was clipped). All rows fit on the page.

#### Scenario: Measuring does not depend on the window width
- **WHEN** the same Setlist is printed from a 400 px wide window and from a 1600 px wide window
- **THEN** the fitted font size is the same in both printouts
