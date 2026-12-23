## MODIFIED Requirements

### Requirement: One-Page A4 Print Layout
Printing SHALL use A4 portrait with 15 mm page margins. All app chrome (the app bar with the brand, the navigation buttons wherever they are placed, and any other fixed bar) SHALL be hidden when printing, and the content padding and maximum width removed. The print page container SHALL be 267 mm high and the list of items SHALL fill it, with each item row sharing the height equally and separated by a thin grey line. The header (venue and details) SHALL be hidden on screen and shown when printing. The printed sheet SHALL keep its own typography, independent of the app's visual style: black text on white, font family "Helvetica Neue", Helvetica, Arial, sans-serif, with the header sizes unchanged (venue 2rem, details 1.1rem in dark grey). While `setlist-print-sizing` is active, the print page container SHALL be 180 mm wide (the printable A4 width), so that the font fitting measures the same line width that is printed, whatever the width of the browser window.

#### Scenario: Printing hides navigation
- **WHEN** the page is printed
- **THEN** the app bar, the navigation buttons and the Print/Back controls are not part of the output

#### Scenario: Printed sheet looks as before
- **WHEN** a Setlist with 12 Songs and one Break is printed to PDF before and after this change
- **THEN** both PDFs are one A4 page and show the same header, the same font family, black text and the same row division (the font size may differ by at most a few pixels where line wrapping changed because of the fixed measuring width)

#### Scenario: Measuring does not depend on the window width
- **WHEN** the same Setlist is printed from a 400 px wide window and from a 1600 px wide window
- **THEN** the fitted font size is the same in both printouts
