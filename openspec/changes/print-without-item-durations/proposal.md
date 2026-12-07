## Why

The Print View should be as simple and readable as possible on a stage floor. Only the Total Duration (header) is useful there; the duration next to every Song and Break adds visual noise (issue #18).

## What Changes

- The Print View no longer shows per-item durations: Songs are shown as "{n}. {name}" without the right-hand `mm:ss`, Breaks as a divider with just the Break name (no "(mm:ss)").
- Applies to the screen preview and the printout alike, because the screen view is the print preview.
- The header details line (Gig Date and "Total: mm:ss") is unchanged.
- Row markup/CSS that only existed to place the duration at the right is removed.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `setlist-printing`: the "Print Content" requirement no longer lists a duration for Songs and Breaks.

## Impact

- `src/SetlistCreator.Web/Components/Pages/PrintSetlist.razor` and `PrintSetlist.razor.css`.
- No change to `app.js`, the backend, persistence or other specs. The Total Duration is still calculated and shown in the header.
