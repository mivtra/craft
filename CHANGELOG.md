# Changelog — Mivtra Craft

## 1.4.0

- `design`: the Craft look becomes the reference identity, in both themes.
  - Vivid hues, a moving space backdrop on every page, glow, glass cards and blocks, the portal card.
  - A new user starts in dark; levels full, soft and off (full on a desktop pointer, soft on touch).
  - A flat white-and-grey product is now a defect in the design check.
  - WPF gets the look as far as it allows: hue glow, spectrum line, glass card by gradient, a rotating
    holo border on the hero, a star-field backdrop and the portal card.
- Web starter (Pro): space tokens and glow in both themes, `space.js`, `.portal`, default theme dark.
- WPF starter: four vivid hues, `GlassCard`, `PortalCard`, `StarField` and the dashboard hero.

## 1.3.2

- `design`: tables align by what they hold.
  - Text columns (header and cells) start at the reading start; number, date, amount and code
    columns are centered. The header always follows its cells. This replaces the all-centered
    rule.
  - Status pills take one fixed width per product and language (the widest label plus padding),
    never sized by their own text. WPF gets a `StatusPill` style with a `StatusPillWidth`
    resource.
  - At least 12 px on each side of every cell, header, pill and badge, on screen and in print.
- `product`: printed tables follow the same alignment and padding [PRT-5].

## 1.3.1

- `studio`: videos speak.
  - Voiceover is the default for every animated post and short video, TikTok included. No
    platform is assumed to want a silent video; silent only on explicit request.
  - A still end card for the last 3–4 s carries the call to action and the download or purchase
    links the brief names, read out by the voice.
  - Voice scripts are checked before generation: common, familiar words, a clear order (hook,
    idea, proof, call), and a full grammar and language review of the written version.
  - The spoken version never contains ta marbuta (ة): a silent h at a pause, an open t in a
    construct. Count must be zero before generating.
  - The first frame is the cover when the publishing tool sends none, so the first scene shows
    in full from 0 s.

## 1.3.0

- `studio`: posts are designed, not stacked.
  - Type scale at 1080 wide: headline 56–72 px in two lines at most; at most 30 words of text
    covering at most 35% of the frame. The rest goes in the caption.
  - Three layers in every post: a realistic photo, a gradient or light over the text area, and
    one focal element (device screen, big number, before / after, the person). Flat colour with
    stacked cards is banned, and templates vary across a series.
  - The animated post is the default: a 6–10 s 4:5 MP4 with a staggered reveal (photo first,
    then badge, headline word by word, focal element, points) and a still cover. A still image
    only on explicit request.
  - Safe margin 100 px at the sides and 110 px top and bottom, 40 px inside cards, measured on
    every element.
  - A quality gate of eight checks: one failed check means redesign, never delivery with a note.

- `design` [DS-18] new — **effects layer**: three levels (full · soft · off) chosen per device
  before first paint, glass cards and top bar over a soft colour backdrop, four spectral identity
  hues shared by a sidebar group and everything in it, pointer spotlight and tilt, a single scan
  and a dive on arrival, numbers that count up once, a flowing beam for live processes only, a
  3D scene for dashboards (plain WebGL, no library, loaded lazily, paused when hidden), and
  synthesized click sounds that stay off until turned on. Reduced motion and reduced
  transparency are honoured; print drops all of it.
- `design` [DS-19] new — **image blocks**: pictures behind the dashboard hero and section cards
  under a mandatory scrim that follows the theme and the reading direction; the owner's own
  cover first, then bundled backdrops, then licensed stock downloaded into the product — never
  hotlinked. `design/assets/backdrops.html` generates original backdrops (city, grid, orbit,
  aurora, waves) for both themes.
- `design`: a deeper dark theme, hue tokens for the web, the top bar gains the effects and sound
  buttons, new fail checks in [DS-13], and `references/effects.md` with tokens, classes and traps.
- Web starter (Pro): the effects layer, a dashboard with a hero and section blocks, a cover
  picture upload in Settings, and a new `EffectsTest` (13 test files).

## 1.2.0

- **LAN starter** `lan` (Pro) in `code/templates/`: an ASP.NET Core (.NET 10) server product for
  a company network. One installer puts PostgreSQL 16 and the web server on a company PC as
  Windows services; a tray Server Manager sets them up, shows their status, backs up and shows a
  QR code for phones. Split sign-in screen, users, roles × permissions, password policy, an audit
  trail with a hash chain the database itself protects, settings (identity, contact, social
  links, logo, print paper), backups, About, a sample list screen with search, sort, print, PDF
  and CSV, both themes and languages, and domain, setup and integration tests.

## 1.1.0

- **Bundled starters** in `code/templates/`: every new product starts from a complete, running
  product instead of an empty folder or another product's repository.
  - `wpf` (free and Pro): shell with collapsible sidebar, dark and light themes switched
    instantly, Arabic and English, in-window dialogs, a list screen with search and
    Excel / PDF / print per page, settings, backups, About, printing (logo, letterhead, paper,
    margins — one PDF layout for file, preview and printer), publish script and installer,
    `new-product.ps1`, and a snapshot mode that renders every page, tab and dialog to PNG + PDF.
  - `web` (Pro): PHP installer, split sign-in screen, users, roles × permissions, settings
    (identity, contact, nine social links, light/dark logo), backups, About, list screen,
    12 test files, local run on SQLite.
- `design` [DS-12] #6: icon + label cells keep their icons on one vertical line.
- `design` [DS-15]: the sign-in screen is a full-screen split — brand side at the start with the
  company logo from Settings, form at the end with language and theme, and a footer with contact
  details, social links, copyright and version; it fits every screen from 360 px.
- Web starter accent is blue, the same as its sign-in screen.
- Browser confirm popups replaced by an in-page dialog in the web starter.

## 1.0.5

- `studio`: mandatory safe margin in every frame and format — only the background photo is
  full-bleed; text, cards, screenshots, chips and logo stay at least 90 px from the sides at
  1080 wide (80 px on still images), measured at the extreme of every animation, and checked
  with `getBoundingClientRect()` on test frames before the full render.
- `studio`: the voiceover starts 0.6 s after the video (was 0.15 s) — the first word is no longer
  lost to the platform's audio start, and the opening title is fully on screen before it is spoken.

## 1.0.4

- `design` [DS-16] #10: numbers never break across lines — amounts with currency, phones,
  dates and codes are one unbreakable unit (found on the test page: `+966` split from its number).
- `design` web fonts: `local("Cairo")` first, font files shipped with the product, a safe fallback
  stack — a page never falls back to the browser default font.

## 1.0.3

- `studio`: the pre-production interview asks only what the brief is missing (platform, details,
  audience, dialect, output, visuals), at most five questions, each as choices with the
  recommended one first — answer with codes like «2أ 3ب».
- `design`: every form validates in place — required marks, the message under its field,
  focus on the first invalid field, no message boxes.
- Both found by a with/without test of all three skills and re-tested after the fix.
- Repository: SECURITY.md and issue templates.

## 1.0.2

- `install.ps1` installs directly, with nothing to upload by hand: the plugin in Claude Code
  when it is found (also the CLI bundled with the Claude desktop app), otherwise personal skills
  in `~/.claude/skills`. It checks the result, removes duplicate copies, and records what it
  installed so `-Uninstall` removes exactly that. The zip for claude.ai chat is now opt-in (`-Zip`).

## 1.0.1

- The plugin now sits at the repository root, so GitHub's "Download ZIP" and the release zip
  both upload to the Claude app (the 1.0.0 layout failed with "plugin.json must be at
  .claude-plugin/plugin.json").
- `install.ps1`: one PowerShell command installs or updates the plugin in Claude Code and saves
  the zip for the Claude app; `-Uninstall` removes it.
- Each release carries `mivtra-craft.zip`.

## 1.0.0

First public release: one plugin, `mivtra-craft`, nine skills.

- `code` — entry point: routes every task to its skill, code, security and review rules.
- `product` — plan, project memory, product layer (About, licensing, backups, demo data, login,
  roles, installer, signed updates), printing, packaging.
- `design` — one identity for WPF and web: RTL/LTR, light + dark, shell, login, About, motion,
  alignment, responsive fit.
- `studio` — Arabic posts, ads, designs, short video and voiceover for the Gulf market.
- `audit`, `api`, `tests`, `office`, `it` — audits, API design, unit tests, Office documents,
  plant IT.
- Owner decisions are asked as choices, never as typed answers.
- Brand values are placeholders filled once in `skills/code/references/brand.md`.
