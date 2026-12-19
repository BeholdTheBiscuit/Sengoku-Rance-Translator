# Sengoku Rance Translator V1.0

First release of the Sengoku Rance Translator, a Windows desktop app for translating text from your own copy of *Sengoku Rance* (`Rance7.ain`) with AliceTools.

## Highlights

- Extract text from the AIN with AliceTools (`alice ain dump -t`)
- Create/update a canonical SQLite catalog (one row per key, immutable original + separate translation)
- Edit translations in the grid or in the side Original/Translation panel (convenient for long strings)
- Status workflow: `todo → translated → approved` (only `approved` rows are exported), plus `skip`
- Search/filter (type, status, purpose), paging, hide/show columns via the Columns menu
- Bulk actions on multi-selection (status changes and clear translation) with selection preserved
- Compile AIN, validate by diffing against the base AIN, and install to the test copy with automatic backup
- Dark UI with custom scrollbars; fullwidth characters can be inserted with the Windows Japanese IME, Character Map, or clipboard snippets (see `docs/fullwidth.md`)

## Notes

- **Text only:** the app does not handle images. For images, export/edit/reimport manually with ALDExplorer on your test copy.
- Accented characters are currently avoided (apostrophe-based ASCII spelling was accepted in-game); full accent/encoding support is postponed.
- Purpose values are intentionally not populated yet: they remain `unknown` until classification is done separately.
- This program was built entirely with AI-assisted development (“vibe coding”); the initial `todo`/`skip` catalog classification was likewise AI-assisted, with manual spot-checks on doubtful strings.

---

## ⚠️ Context not shown

The catalog contains raw strings only — no speaker names, no window/scene grouping (A/R markers), no rendered line breaks, no script offsets. For real translation you must read the script in **sys4lang** (or the original game) to know who says what and which lines share a window. This is an infrastructure 1.0; whether and how context-aware features will be added is **undecided** (may require restructuring the pipeline to use sys4lang instead of AliceTools) and there is no timeline.

## Requirements

- Windows 10/11
- Your own copy of *Sengoku Rance* (game files are not included)
- `alice.exe` from AliceTools (0.13.0 tested), selectable in the Paths panel
- No .NET installation required for the portable build

## Installation

Download and extract the zip, put `alice.exe` in `tools\alice-tools\` (or set its path in the app), place your game copy in `game-base\` / `game-test\` (or set those paths in the app), then run `SengokuRanceTranslator.exe`.
