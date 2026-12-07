## 1. Print View

- [x] 1.1 In `PrintSetlist.razor`, render Songs as "{n}. {name}" without the duration and Breaks with only the name
- [x] 1.2 Remove row layout that only placed the duration (`justify-content-between` in the razor markup, `justify-content: space-between` in `PrintSetlist.razor.css`)

## 2. Verification

- [x] 2.1 `dotnet build SetlistCreator.slnx` succeeds; `dotnet test` unchanged (known baseline, issue #13)
- [x] 2.2 `/print/{id}` renders without per-item durations; header still shows "Total: mm:ss"
- [x] 2.3 `openspec validate --all` passes
