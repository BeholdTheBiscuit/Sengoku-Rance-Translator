# Text glossary — Sengoku Rance

AliceTools dump text is raw strings: special characters must be preserved exactly. This glossary explains the main markers and how to use them in a translation.

| Marker | Name | Meaning | How to use it in a translation |
|---|---|---|---|
| `@` | at sign | **Line break inside the string.** The engine converts it to a newline on screen (`SubstituteNewLines` in `src/WordWrapper/WordWrapperSR.jaf`). | Keep `@` where you want a line break; remove it for a single line. Example: `Didididie!@Die!` → `Didididie!` / `Die!`. |
| `\n` | newline escape | Line break in the dump format. | Use it if the import format supports it; do not mix it with `@` without a reason. |
| `\r` | carriage return | Carriage return (rare). | Preserve it if present; it often appears together with `\n`. |
| `\"` | escaped quote | A literal `"` quote. | Write `\"` to insert a quote in the text. |
| `\\` | escaped backslash | A literal `\` backslash. | Write `\\` for a backslash (common in file paths). |
| `%s` | string placeholder | Replaced by the engine with a string. | Do not change it, and keep it in the original order. |
| `%d` | integer placeholder | Replaced by the engine with a number. | Do not change it. |
| `%%` | literal percent | A printed `%` character. | Preserve it. |
| `R` | scenario code | Script instruction that wraps lines in dialogue. | **Do not insert it** into these strings: use `@` or `\n`. |

## Fullwidth letters

To copy fullwidth characters (Ａ–Ｚ, ａ–ｚ, ０–９, punctuation and U+3000 space), see [`fullwidth.md`](fullwidth.md).

## Notes

- In the current dump, `@` appears in **951 values** (all of type `s`) and in **1,115 occurrences**; no `m` value uses it.
- `@` is **not** a screen-shake effect: screen shake is the `SACT_QUAKE_SCREEN` function (`src/System/SACT/SCREEN/sact_screen.jaf`) or `QUAKE_SCREEN` (`src/あべ/C_スクリ.jaf`), called from code.
- Use of `@` in function-stack names (`src/System/SACT/etc/sact_addition.jaf`) does not affect messages.
- Tabs are literal in the dump: do not convert them to `\t`.
- The software reports when `%s`/`%d` placeholders differ between original and translation.
- The grid has **Purpose** (`ui`, `error`, `debug`, `name`, `format`, `technical`, `unknown`) and **Notes** columns, with a purpose filter. Those are not populated. 
