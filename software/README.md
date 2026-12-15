# Sengoku Rance Translator — technical notes

Technical/build notes for contributors. For downloading, installing and everyday use of the app, see the main [README](../README.md).

## Build and run from source

Requires the .NET 10 SDK. From the repository root:

```powershell
dotnet run --project .\software\SengokuRanceTranslator\SengokuRanceTranslator.csproj -c Release
```

Self-tests (write reports to `%TEMP%`):

```powershell
dotnet run --project .\software\SengokuRanceTranslator\SengokuRanceTranslator.csproj -c Release -- --selftest
dotnet run --project .\software\SengokuRanceTranslator\SengokuRanceTranslator.csproj -c Release -- --catalog-selftest
```

- `--selftest` builds the main window without showing it (GUI initialization check).
- `--catalog-selftest` runs the catalog merge/export/status logic on a temporary database.

Portable publish (run with the app closed):

```powershell
dotnet publish .\software\SengokuRanceTranslator\SengokuRanceTranslator.csproj -c Release -r win-x64 --self-contained true -o .\software\SengokuRanceTranslator\dist
```

This produces a self-contained `dist\` folder with `SengokuRanceTranslator.exe`. For a single-file executable, add `-p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true`.

## Project layout

- `MainForm.Designer.cs` — controls, layout and event wiring (designer/editable in Visual Studio with `Shift+F7`).
- `MainForm.cs` — window logic, paths, AliceTools pipeline actions.
- `MainForm.Grid.cs` — grid columns, paging, filters, bulk actions and the Original/Translation side panel.
- `MainForm.ScrollBars.cs` — installation and synchronization of the dark scrollbar overlays.
- `Services/CatalogDb.cs` — canonical SQLite catalog (schema, merge, queries, export).
- `Services/DumpCatalog.cs` — AliceTools dump parsing/writing and placeholder counting.
- `Services/Classifier.cs` — automatic `todo`/`skip` classification starting point.
- `Services/AliceRunner.cs` — runs `alice.exe`, captures output and exit code.
- `Services/ProjectPaths.cs` — default path detection from the executable location.
- `Models/` — catalog entry/row and purpose label definitions.
- `Theme.cs` plus custom controls (`FlatButton`, `ColumnsButton`, `FilterDropdownButton`, `ModernCheckBox`, `PageCounter`, `DarkScrollBar`, `DoubleBufferedDataGridView`).
- `Program.cs` — entry point and diagnostic command-line options (`--selftest`, `--catalog-selftest`, `--purpose-counts`, `--build-catalog`, `--check-keys`).

## Canonical catalog (technical reference)

One record per key (`s:<id>` / `m:<id>`), immutable original next to the translation:

| Field | Description |
|---|---|
| `key`, `type`, `id` | key and type (string/message) |
| `section` | function of first occurrence |
| `occurrences` | how many times the key appears in the dump |
| `original` | original dump text, **never overwritten** |
| `translation` | translation (empty = not exported) |
| `translatable` | 0/1 automatic, editable by hand |
| `status` | `todo` / `translated` / `approved` / `skip` |
| `purpose` | `ui` / `error` / `debug` / `name` / `format` / `technical` / `unknown` |
| `notes` | free-text notes |

Non-destructive merge: new keys are added, `original`/occurrences are updated only if missing, translations and status are preserved. Export includes only `status = approved` with a non-empty translation. Automatic classification only assigns `todo`/`skip`; entering a translation on a `todo` row moves it to `translated`, `approved` is the export gate.

Purpose codes used by the grid: `ui` (player-facing), `error` (diagnostic, usually `skip`), `debug` (log/menu entry, usually `skip`), `name` (proper name), `format` (placeholders/separators only), `technical` (path/URL/extension/internal ID), `unknown` (not classified yet).

## Dump format (technical reference)

AliceTools string syntax: `s[<id>] = "<text>"` (or `m[<id>]`); backslash starts an escape. Counts in the current dump: `@` 1,115 occurrences in 951 `s` values (none in `m`); `\"` 17,724; `\n` 538; `\\` 42; `\r` 9. Full glossary: [`docs/text-glossary.md`](../docs/text-glossary.md). Fullwidth reference, including how to insert those characters in Windows: [`docs/fullwidth.md`](../docs/fullwidth.md).
