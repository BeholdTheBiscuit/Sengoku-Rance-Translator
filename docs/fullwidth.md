# Fullwidth letters (全角) — reference

Fullwidth characters occupy a whole cell and look “narrow” in the game font. They are not markup: they are ordinary Unicode characters from the **Halfwidth and Fullwidth Forms** block (U+FF01–U+FF5E) plus the ideographic space U+3000. Copy/paste them to keep the same look; using ASCII (`LV`, `HP`, `GAME OVER`) gives the normal Latin font.

## How to insert fullwidth characters in Windows

You do not need a custom keyboard in the translator. Windows already provides three simple ways:

### 1. Japanese IME — type letters and digits directly as fullwidth (recommended)

Microsoft IME for Japanese can type fullwidth alphanumeric characters:

1. Open **Settings → Time & language → Language & region → Add a language** and add **Japanese** (install the Microsoft IME).
2. In the taskbar, switch the input language to **Japanese (Microsoft IME)**.
3. Click the IME icon (`あ` / `A`) in the system tray and select **全角英数** (“fullwidth alphanumeric”).
4. Place the cursor in the Translation field and type normally: letters and digits now come out fullwidth.
5. Switch back to your usual language (for example Italian) from the taskbar when you are done.

### 2. Character Map — for punctuation and symbols

For fullwidth punctuation or the ideographic space (U+3000), which the IME mode may not produce conveniently:

1. Press `Win+R`, type `charmap`, and press Enter.
2. Search for `fullwidth` or for a Unicode code point from the tables below (for example `FF21` for `Ａ`).
3. Select the character, click **Copy**, then paste it into the Translation field.

Tip: pin Character Map to the taskbar for quick access.

### 3. Clipboard history — pin ready-made snippets

For strings used repeatedly (such as `ＬＶ　`, `ＨＰ　`, `ＧＡＭＥＯＶＥＲ`):

1. Copy a snippet from the [Quick copy](#quick-copy) block at the bottom of this file.
2. Press `Win+V` to open clipboard history (enable it if Windows asks) and click the pin icon on the snippet.
3. Later, press `Win+V`, choose the pinned snippet, and it is pasted at the cursor.

## Uppercase A–Z

| Character | Code point |
|---|---|
| Ａ | U+FF21 |
| Ｂ | U+FF22 |
| Ｃ | U+FF23 |
| Ｄ | U+FF24 |
| Ｅ | U+FF25 |
| Ｆ | U+FF26 |
| Ｇ | U+FF27 |
| Ｈ | U+FF28 |
| Ｉ | U+FF29 |
| Ｊ | U+FF2A |
| Ｋ | U+FF2B |
| Ｌ | U+FF2C |
| Ｍ | U+FF2D |
| Ｎ | U+FF2E |
| Ｏ | U+FF2F |
| Ｐ | U+FF30 |
| Ｑ | U+FF31 |
| Ｒ | U+FF32 |
| Ｓ | U+FF33 |
| Ｔ | U+FF34 |
| Ｕ | U+FF35 |
| Ｖ | U+FF36 |
| Ｗ | U+FF37 |
| Ｘ | U+FF38 |
| Ｙ | U+FF39 |
| Ｚ | U+FF3A |

## Lowercase a–z

| Character | Code point |
|---|---|
| ａ | U+FF41 |
| ｂ | U+FF42 |
| ｃ | U+FF43 |
| ｄ | U+FF44 |
| ｅ | U+FF45 |
| ｆ | U+FF46 |
| ｇ | U+FF47 |
| ｈ | U+FF48 |
| ｉ | U+FF49 |
| ｊ | U+FF4A |
| ｋ | U+FF4B |
| ｌ | U+FF4C |
| ｍ | U+FF4D |
| ｎ | U+FF4E |
| ｏ | U+FF4F |
| ｐ | U+FF50 |
| ｑ | U+FF51 |
| ｒ | U+FF52 |
| ｓ | U+FF53 |
| ｔ | U+FF54 |
| ｕ | U+FF55 |
| ｖ | U+FF56 |
| ｗ | U+FF57 |
| ｘ | U+FF58 |
| ｙ | U+FF59 |
| ｚ | U+FF5A |

## Digits 0–9

| Character | Code point |
|---|---|
| ０ | U+FF10 |
| １ | U+FF11 |
| ２ | U+FF12 |
| ３ | U+FF13 |
| ４ | U+FF14 |
| ５ | U+FF15 |
| ６ | U+FF16 |
| ７ | U+FF17 |
| ８ | U+FF18 |
| ９ | U+FF19 |

## Punctuation and symbols

| Character | Code point |
|---|---|
| ！ | U+FF01 |
| ＂ | U+FF02 |
| ＃ | U+FF03 |
| ＄ | U+FF04 |
| ％ | U+FF05 |
| ＆ | U+FF06 |
| ＇ | U+FF07 |
| （ | U+FF08 |
| ） | U+FF09 |
| ＊ | U+FF0A |
| ＋ | U+FF0B |
| ， | U+FF0C |
| － | U+FF0D |
| ． | U+FF0E |
| ／ | U+FF0F |
| ： | U+FF1A |
| ； | U+FF1B |
| ＜ | U+FF1C |
| ＝ | U+FF1D |
| ＞ | U+FF1E |
| ？ | U+FF1F |
| ＠ | U+FF20 |
| ［ | U+FF3B |
| ＼ | U+FF3C |
| ］ | U+FF3D |
| ＾ | U+FF3E |
| ＿ | U+FF3F |
| ｀ | U+FF40 |
| ｛ | U+FF5B |
| ｜ | U+FF5C |
| ｝ | U+FF5D |
| ～ | U+FF5E |

## Space

| Character | Code point |
|---|---|
| 　 | U+3000 |

## Strings used in the game

| Text | Code point |
|---|---|
| ＬＶ　 | U+FF2C U+FF36 U+3000 |
| ＨＰ　 | U+FF28 U+FF30 U+3000 |
| ＧＡＭＥＯＶＥＲ | U+FF27 U+FF21 U+FF2D U+FF25 U+FF2F U+FF36 U+FF25 U+FF32 |
| 　ｖｓ　 | U+3000 U+FF56 U+FF53 U+3000 |

## Quick copy

```
ＡＢＣＤＥＦＧＨＩＪＫＬＭＮＯＰＱＲＳＴＵＶＷＸＹＺ
ａｂｃｄｅｆｇｈｉｊｋｌｍｎｏｐｑｒｓｔｕｖｗｘｙｚ
０１２３４５６７８９
ＬＶ　
ＨＰ　
ＧＡＭＥＯＶＥＲ
　ｖｓ　
```
