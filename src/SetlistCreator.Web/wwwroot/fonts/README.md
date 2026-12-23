# Fonts

Self-hosted web fonts for the Surfits look (issue #8, change `design-system-and-layout`).
Both are licensed under the SIL Open Font License 1.1 (see the `*-OFL.txt` files next to them).

The files are variable fonts: one file covers all weights that the app uses
(Lora 500 and 600, Open Sans 400, 600 and 700). Each family is split into two subsets;
declare both with the same `font-family` and their `unicode-range`.

| File | Family | Subset | Source (Google Fonts, downloaded 2026-12-23) |
|---|---|---|---|
| `lora-latin.woff2` | Lora | latin | https://fonts.gstatic.com/s/lora/v37/0QIvMX1D_JOuMwr7Iw.woff2 |
| `lora-latin-ext.woff2` | Lora | latin-ext | https://fonts.gstatic.com/s/lora/v37/0QIvMX1D_JOuMwT7I-NP.woff2 |
| `open-sans-latin.woff2` | Open Sans | latin | https://fonts.gstatic.com/s/opensans/v44/memvYaGs126MiZpBA-UvWbX2vVnXBbObj2OVTS-muw.woff2 |
| `open-sans-latin-ext.woff2` | Open Sans | latin-ext | https://fonts.gstatic.com/s/opensans/v44/memvYaGs126MiZpBA-UvWbX2vVnXBbObj2OVTSGmu1aB.woff2 |

Licences: `Lora-OFL.txt` and `OpenSans-OFL.txt` from https://github.com/google/fonts
(`ofl/lora/OFL.txt`, `ofl/opensans/OFL.txt`).

`unicode-range` values (as served by Google Fonts, same for both families):

- latin: `U+0000-00FF, U+0131, U+0152-0153, U+02BB-02BC, U+02C6, U+02DA, U+02DC, U+0304, U+0308, U+0329, U+2000-206F, U+20AC, U+2122, U+2191, U+2193, U+2212, U+2215, U+FEFF, U+FFFD`
- latin-ext: `U+0100-02BA, U+02BD-02C5, U+02C7-02CC, U+02CE-02D7, U+02DD-02FF, U+0304, U+0308, U+0329, U+1D00-1DBF, U+1E00-1E9F, U+1EF2-1EFF, U+2020, U+20A0-20AB, U+20AD-20C4, U+2113, U+2C60-2C7F, U+A720-A7FF`