# Sengoku Rance Translator V1.0

Windows desktop application (C#/.NET 10, WinForms) that wraps AliceTools (`alice.exe`) to extract, catalogue, edit, compile, validate and install text strings from your own copy of *Sengoku Rance* (`Rance7.ain`).

The translator handles **text only**. It is not designed for translating images: use **ALDExplorer** for image export/import instead.

![Sengoku Rance Translator](Screenshot/Screenshot.JPG)

> **Development note:** This program was built entirely with AI-assisted development (“vibe coding”). The initial `todo`/`skip` classification of the catalog strings was likewise produced with AI assistance, with manual spot-checks on doubtful strings. The **Purpose** values are intentionally not populated yet: they remain `unknown` until classification is done separately.
>
> ⚠️ **Important limitation — read before translating:**  
> This tool only catalogues and edits **raw text strings**. It does **not** show:
> - Character/speaker names
> - Window/scene grouping markers (the A/R codes that tell you which lines appear together in the same dialogue window)
> - Visual line breaks (`@` in the dump are shown as literal text, not rendered)
> - Source context (script offsets, command codes, control codes)
>   
> For actual translation work you **must** cross-reference with **sys4lang** (or the original game script) to know who says what, where a line appears, and how lines group into windows. Translating blindly from this tool alone will produce context errors.
>   
> This is a **1.0 infrastructure release** (extract → catalogue → edit → compile → install works). Whether and how context-aware features will be added is **undecided**: it may require restructuring the pipeline to use sys4lang instead of AliceTools, and there is no timeline. If you need to translate now, use this tool only as the editing backend while reading the script in sys4lang.

## Quick start

1. Download the release build (or clone this repository and build from source, see Requirements).
2. Make sure `alice.exe` is available (for example in `tools\alice-tools\alice.exe`), and that you have your own game copy available. The repository includes empty `tools\`, `text\` and `build\` folders as placeholders: put your files there, or anywhere you like, and set the paths in the app.
3. In the release build, run `app\SengokuRanceTranslator.exe` (keep the `app` folder next to `tools\`, `text\` and `build\`), or from the repository root build and run from source:

   ```powershell
   dotnet run --project .\software\SengokuRanceTranslator\SengokuRanceTranslator.csproj -c Release
   ```

4. In the **Paths** panel, check the detected paths and fix them with the `…` browse buttons if needed: `alice.exe`, Base AIN, Test AIN, Extracts folder, Catalog folder, Build folder.
5. Click **Extract text**, then **Create/Update catalog**.
6. Edit translations in the grid or in the right-hand panel, then mark rows `translated` and finally `approved`.
7. Click **Compile AIN**, then **Validate AIN**, then **Install to game-test** and launch the test game (`game-test\System40.exe`) to verify the result in-game.

## How to use

### Paths

Paths are detected automatically from the project root and shown in the **Paths** panel. They remain editable; each field has a `…` button to browse for the file or folder. The game originals are never modified: compilation reads the base AIN and installs only into the test copy.

### Extract and catalogue

- **Extract text** runs `alice ain dump -t` on the base `Rance7.ain` and writes `text\extracted\Rance7-dump.txt`.
- **Create/Update catalog** merges the dump into the canonical SQLite catalog `text\catalog\Rance7-catalog.db`. The merge is non-destructive: new keys are added, translations and statuses are preserved, and the immutable original of each key is never overwritten. If the catalog already exists, it is loaded automatically at startup.

### Editing translations

- The grid is paged (200 rows per page). Use **Search**, **Type**, **Status** and **Purpose** filters plus **Only translatable**, then **Show**. The page bar has **Previous**/**Next**, a page-number box (type a page and press Enter to jump), and a **Columns** menu to show/hide columns.
- *Translation* edits are saved to the catalog immediately, both in the grid and in the right-hand **Original**/**Translation** panel. The side panel is the comfortable place for long strings that do not fit in the grid.
- Status workflow: typing a translation on a `todo` row moves it to `translated`; clearing a `translated` row returns it to `todo`. Only `approved` rows with a non-empty translation are exported. Rows with status `skip` are read-only in *Translation* until you check *Translatable* (which moves them to `todo`).
- The *Translatable* checkbox is the manual override of the automatic classification. **Reclassify** recomputes only rows you never touched by hand, so it will not overwrite your manual work.
- Select multiple rows and use **Mark todo / Mark translated / Mark approved / Mark skip / Clear translation**: the selection is preserved after the action. The grid also has a **Purpose** column (editable combo) and a free-text **Notes** column.

Purpose codes stored in the catalog: `ui`, `error`, `debug`, `name`, `format`, `technical`, `unknown`. Purpose values are intentionally not populated yet (they remain `unknown`); the Purpose dropdown is available, but no classification has been applied.

### Compile, Validate and Install

- **Compile AIN** exports only `approved` entries to `text\catalog\Rance7-catalog.txt` and runs `alice ain edit -t`, producing `build\Rance7.ain`. Placeholder mismatches (`%s`, `%d`, `%%`) between original and translation are reported as warnings.
- **Validate AIN** runs `alice ain compare` between base and built AIN. A difference is expected whenever translations are applied: check that only the intended strings differ.
- **Install to game-test** backs up the current test AIN to `build\Rance7.ain.bak` and copies the built AIN into the test copy. Launch the test game afterwards to verify in-game.

### Images (manual, external)

The translator does not handle images. For image translation/modification: open `Rance7GM.ald` from your test copy (for example `game-test-images\`) in ALDExplorer, export the image, edit it manually with an external image editor, then reimport it with **Import All** keeping the same name/ID and save the archive back into the same test copy. If your editor saves JPG, convert the file back to a format accepted by ALDExplorer import first; changing only the extension does not convert the file.

### Text format rules

- Keep `@` where you want an in-string line break; remove it for a single line.
- Use `\n` for a line break (note: some menus flatten or ignore it), `\"` for a literal quote, and `\\` for a literal backslash.
- Preserve placeholders (`%s`, `%d`, `%%`) and escape sequences exactly.
- Accented characters are currently avoided (apostrophe-based ASCII spelling was accepted in-game); full accent/encoding support is postponed and not claimed. See [`docs/text-glossary.md`](docs/text-glossary.md) for dump markers and [`docs/fullwidth.md`](docs/fullwidth.md) for fullwidth characters and how to insert them in Windows.

## Requirements

- Windows 10/11
- Your own copy of *Sengoku Rance* (game files must be obtained separately and are not included)
- `alice.exe` from AliceTools (0.13.0 tested locally), selectable in the Paths panel
- For the portable release build: no .NET installation required
- For building from source: .NET 10 SDK
