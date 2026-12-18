---
name: "design"
description: "Visual design authority for every {Brand} product — web (PHP / ASP.NET) and C# WPF. One identity: the Craft look (vivid hues, moving space backdrop, glow, glass cards) on the the Craft web identity (`kit-web`) shell: Cairo font, light AND dark themes (dark first), Arabic AND English with RTL/LTR, collapsible icon sidebar, the split sign-in screen (logo, contact and social links from Settings), the compact About window, strict alignment, soft motion, the effects layer (glass, spectral hues, 3D dashboard scene, image blocks with backdrops), strict responsive fit. Use for ANY screen, page, window, form, table, dialog, theme, XAML, CSS, color, size, icon, layout, animation, effect, background image or style work — even when the request sounds purely functional (\"add a suppliers screen\"). Part of the code · product · design set."
---

# Design — how every {Brand} product looks

`code` routes and owns code rules · `product` owns workflow, product layer, printing,
packaging · `design` owns every visual decision and wins on any visual value (report a conflict
in one line). Design never loads the other two.

**Never invent a value.** Not here and not in the live source → ask the owner.

| Read | When |
|---|---|
| `references/web.md` | Any web view, CSS or JS UI: tokens, components, motion, breakpoints, traps |
| `references/wpf.md` | Any XAML: the `Shared` theme, style keys, height grid, startup order, traps |
| `references/wpf-traps.md` | A WPF render looks wrong and the cause is not obvious |
| `references/ui-structure.md` | Menus, status bar, context actions, localization, accessibility — tags `[UI-n]` |
| `references/effects.md` | Effects, glass, spectral hues, the 3D scene, image blocks — [DS-18] [DS-19] in detail |
| `assets/backdrops.html` | Generating a backdrop image for a block (open it in a browser) [DS-19] |

## [DS-0] Owner decisions — fixed

1. **Reference look = the Craft look**: the vivid hues, the deep space
   backdrop, the glow, the moving backdrop and the glass cards and blocks the Craft look are **the identity of every product**, not an optional extra [DS-18]. the Craft web identity (`kit-web`) stays
   the reference for **structure** (shell, sidebar, sign-in, About, control radii); `kit-web`
   1.1 for motion and status display. Every product is a sibling: same font, shell, login, About,
   radii, shadows, icons, and the same look.
2. **Light and dark themes, always — both carry the Craft look**.
   Same token names, two value sets. **A new user starts in dark** until they choose; the choice
   is saved per user [PRD-5]. Switch in the top bar (WPF: the View menu) and on the sign-in screen;
   the switch is **instant**, never "at the next start" [DS-7].
3. **Arabic and English, always**, switched at run time; direction from the language.
4. **Cairo**, embedded/self-hosted, the only typeface; sizes from the platform ramp; never a setting.
5. **Alignment is a first-class rule** [DS-16].
6. **Delight, not decoration («دلع»)**: soft visible motion and finished details on every
   screen [DS-6] — the product must feel made with care, never a bare admin template. Depth,
   light, glow and colour come from the Craft look [DS-18] and image blocks [DS-19]; the
   structure of the shell comes from the Craft web identity (`kit-web`) [DS-0] #1. A flat white-and-grey product is a defect.
7. **Color = identity, state = shape**; on a collision the state gives up its color.
8. **One primary button per view or dialog.**
9. **Original identity only**; no third-party logos or trade dress.
10. **No mixed identities.** A product on an older identity keeps it in TRACK B edits; moving
    it to this identity is its own planned change, then [DS-13] on every screen.
11. **No popup windows** once the main window is open: forms, confirmations and About appear
    inside it [DS-17]. **Cairo is the one thing that never changes**.

## [DS-1] Sources of truth

| Platform | Live source | Rule |
|---|---|---|
| Web | the product's `assets/css/tokens.css` (started from `kit-web`'s) | Colors and sizes only there; a literal elsewhere is a defect, enforced by a test |
| WPF | `Shared/{Brand}.Ui/Themes/Spectrum/AppTheme.xaml` + `Theming/*` | Merge `AppTheme.xaml` only; never copy a theme file |

A WPF token change is a `Shared` change: render in `{Brand}.Ui.Probe`, then build every sibling.

## [DS-2] Token roles (nearest equivalents across platforms)

| Role | Web var | WPF key |
|---|---|---|
| Page | `--bg` | `BgBase` |
| Card, dialog | `--surface` | `BgLayer2` |
| Bars, table head | `--surface-2` | `BgLayer1` |
| Lines | `--border` · `--border-strong` | `Divider` · `FieldBorder` |
| Text | `--text` · `--text-secondary` · `--text-muted` | `Text` · `TextSecondary` · `TextDisabled`/`Placeholder` |
| Accent | `--primary` · `-hover` · `-soft` | `Accent` · `AccentHover` · `Selection` |
| On accent | `--text-on-primary` | `OnAccent` |
| States | `--success` `--warning` `--danger` `--info` (+`-soft`, `-border`) | `Positive` `Notice` `Negative` `Informative` |
| Identity hues [DS-4] #1 | `--hue-1…4` (+`-soft`) · sidebar `--sidebar-hue-1…4` | `HueBlue` … `HueSlate`, `HueTile` |
| Accent line | `--spectrum` | — |
| Glass surface [DS-18] | `--glass` `--glass-strong` `--glass-border` `--glass-edge` `--glass-blur` | — (web only) |
| Page backdrop | `--page-mesh` · `--vignette` | — |
| Pointer light · scan | `--spot` · `--scan-line` | — |
| Image veil [DS-19] | `--scrim-block` `--scrim-side` `--media-opacity` | a `Border` over an `ImageBrush` |
| 3D scene | `--scene-grid` `--scene-ink` (+ the four hues) | — |
| Deep shadow (lift, dialogs) | `--shadow-lg` | — |

A new color = a role first, then a value in **both** themes (WPF: also a High Contrast role).

## [DS-3] Typography

Cairo Regular / SemiBold / Bold. Ramps in the platform file; no size outside them. **Line-box
law:** a fixed height holding text ≥ `1.874 × font size` + borders.

## [DS-4] App shell — every product with more than one screen

1. **Sidebar** at the start edge, **full height — a fixed rule**: it
   spans the screen from top to bottom at every scroll position, and its column runs the whole
   length of the page however long (web: `position: fixed; inset-block: 0` plus the same colour
   painted on `.shell::before`; WPF: it stretches down its grid row to the bottom edge, never a
   fixed height). Its width moves only when the user collapses it, never on a window resize.
   Brand mark + name + company (the logo links to the dashboard) · icon + label items ·
   collapsible groups, one open at a time, a badge stays visible on a closed group · active
   item = accent icon tile + start-edge marker · **collapse button** → icon rail with tooltips;
   state saved and applied before first paint.
   - **Group colors for identification** are allowed: each sidebar group may
     carry one hue, shown in its icon tile and active marker, and carried into the page header
     tile [DS-4.5] and the dialog header tile [DS-17] of every screen in that group. A hue is
     identity only, never a state [DS-0] #7; with no hue the accent is used. WPF values: `kit-wpf`
     `Themes/AppStyles.xaml` (`HueBlue` … `HueSlate`, `HueTile`) until they move to `Shared`;
     web: `--hue-1…4` in `tokens.css` (amber · cyan · violet · emerald, deeper tones in light);
     a group carries `data-hue="n"`, its pages, metric cards and dashboard block `.hue-n`, and
     its 3D node the same hue [DS-18] #2.
   - WPF accordion: the items of a collapsed `Expander` are outside the visual tree, so
     `RadioButton.GroupName` does **not** uncheck them. When navigation selects an item from
     outside the sidebar (dashboard, badge, theme rebuild), uncheck every other item by hand,
     check the target, then expand its group (wpf.md trap 16).
2. **Top bar**: search · language (other language written in itself) · theme (sun/moon) ·
   effects level and sound (web, icon buttons with tooltips [DS-18]) · user. Below 1024 px the
   user's name hides behind the avatar so the bar stays one row.
   WPF: the **menu bar (File · Tools · Help …) stays** above it [UI-28]; never replace it with
   icons. No permanent export or backup icons in the top bar: export lives in each page
   header [DS-4.5], backup in Settings [PRD-5].
3. `<1024px` sidebar = drawer with backdrop; `<768px` a bottom tab bar with the 4–5 main
   destinations + more.
4. **Tabs fold**: overflow goes into a "more" menu; never a second row, never sideways scroll.
5. **Page title** = section icon in a soft-accent tile (or its group hue) + name, identical on
   every screen; the dashboard may open with a hero image block instead [DS-19] #8. **Every page that shows a table has an `Excel` and a `PDF` button in its
   header**, at the end of the title row before the page actions; they export what the table
   shows (current filter). Pages without a table have none.
6. Bars and rails span the full window edge to edge; nothing floats short of its container.
7. WPF: same shell for navigation-heavy products; Workspace/Form layouts in `wpf.md` for tools.

## [DS-5] Controls

Contracts: `web.md` (classes), `wpf.md` (style keys). Both: rounded controls; hover, focus,
pressed, disabled from tokens; neutral buttons have a clearly visible edge; icon + field +
trailing action inside one frame; **every password field has the eye toggle**.
**Every form validates in place**: a required mark on required fields, the message directly
under its field in the danger color (from resources [UI-31]), the field's edge in danger, focus
moved to the first invalid field, and the primary button stays enabled so the check can run.
No message boxes for validation.

## [DS-6] Motion — soft, visible, never in the way

1. Tokens (web): `--t-fast 120ms` · `--t-base 180ms` · `--t-slow 260ms` · `--t-enter 480ms` ·
   `--ease-out cubic-bezier(.23,1,.32,1)` · `--ease-spring cubic-bezier(.34,1.45,.64,1)`.
   Interactions stay under 300ms; only first-entry sequences use `--t-enter`.
2. Vocabulary: page content **rises** in (opacity + 6–18px) · list rows and cards **stagger** ·
   menus and dialogs **pop** · cards and buttons **lift** 1–4px on hover with a deeper shadow ·
   press = `scale(.97)` · chevrons and theme icon **turn** · sidebar width and drawer **slide** ·
   progress and status marks **draw** in (the approval ladder climbs rung by rung) · skeleton
   shimmer while loading · page changes use View Transitions where supported.
3. Motion explains state (arrived, saved, opened, next step); it never delays input, loops only
   on a live "current" marker, and never moves layout the user is reading. **Owner exception:** the Craft look's ambient loops — the moving
   backdrop, the holo border, the pulse and the breathing tile [DS-18] #5 #10 #12 — run at level
   `full` only, never on a form field or a table row, and stop under reduced motion.
4. `prefers-reduced-motion` turns all of it off. Check end states with transitions disabled.
5. WPF: what `Shared` ships (popup fade, state transitions), plus the in-window dialog motion
   [DS-17] and the theme fade [DS-7.2]; no other per-product storyboards.
6. Focus ring always visible on keyboard focus: accent, 2px. Disabled = muted fill + text.
7. The effects layer adds its own moves under the same laws — pointer light, tilt, dive, one
   scan, count-up, the live beam [DS-18] #5 — and `prefers-reduced-motion` stops them too.

## [DS-7] Themes — mechanics

1. Web: `data-theme` on `<html>`, rendered server-side from the saved choice (user record after
   login, cookie before); instant toggle; hover and selected fills are checked in **both**
   themes (a dark hover on a light table was shipped once).
2. WPF: at start, `ThemePreference.Initialize` → `HighContrast.ApplyIfActive` → the saved
   palette applied before the first window. **A theme change applies instantly**: rebuild the app's resource dictionaries from their
   sources with the new palette (`Shared` `LightTheme.Palette` for light), then recreate the
   main window in place — same bounds, state and section — fading in over ~180ms, and close
   the old one. The Windows caption follows the theme both ways. No switch while High
   Contrast is on or a dialog is open. Reference: `kit-wpf` `Services/ThemeSwitcher.cs` +
   `App.SwitchTheme` (wpf.md § Theme switch).

## [DS-8] Icons

1. Wherever a user scans: nav items, page and section titles, toolbar and row actions, typed
   fields (user, lock, mail, search), tabs, empty states, status messages.
2. Web: inline SVG line icons, 24 grid, `currentColor`, one registry; unknown name renders
   nothing. WPF: Font Awesome keys in `Shared`. One meaning = one icon across products.
3. Monochrome; icon-only controls have a tooltip and accessible label.
4. Only directional icons mirror in RTL. An icon never overlaps its text: reserve its space.

## [DS-9] Interaction

1. Frequent commands have shortcuts shown in tooltips and menus.
2. Work over ~1 s shows non-blocking progress.
3. Empty state: icon + one line + one action.
4. Danger buttons live in confirmation dialogs only (WPF: the in-window card [DS-17]); no
   native `MessageBox` / `alert`.
5. Row actions in a fixed order — view · print · edit · delete — view (eye) first, with
   padding before and after; the same order in every list and attachment row.
6. Every list: search/filter row, count, pager or virtualization, empty state.
7. A notice disappears when its cause is gone (an "update available" badge after updating).

## [DS-10] Traps

With their platform: `web.md` § Traps, `wpf.md` § Traps (numbered as the code cites them).

## [DS-11] About — compact card + activation tabs

Width 380–420, no scrollbar; Help → About (WPF) or user menu / sidebar footer (web). Desktop:
a centered in-window card [DS-17] with the layout of `Shared` `{Brand}.Ui.Views.AboutWindow`
(reference: `kit-wpf` `Views/Dialogs/AboutWindow` on `DialogBase`).
1. **Developer card FIRST**, above everything. One centred column in its own soft panel: label «الدعم الفني والتطوير / برمجة وتطوير» ·
   {Brand} logo (light file on light theme, `-dark` file on dark — a dark logo on a dark
   theme is a defect; source `{LogoFolder}`; at least 56px high, never a thumbnail) ·
   «{BrandAr}» (bold) · `{Brand}` (muted, LTR) · `{BrandEmail}` as a mailto link (LTR). No copy box.
2. Header row: product mark tile · name + company · version badge; then License (state badge +
   until date). The client's own logo, when the product has one, sits under the developer card.
3. Footer: `© year · Terms · Privacy` at the start; `Manage license` + `Close` (primary) at the end.
4. When not activated, or on `Manage license`: tabs `About` · `Activation` · `System` (admins).
   Activation = installation ID (LTR mono, copy) + token box (LTR) + `Activate`. Data: [PRD-1], [PRD-2].

## [DS-12] Direction

1. **Every editable field inherits the UI direction** — login name, email, password, search,
   numbers. Never `dir="auto"`/`dir="ltr"` on an input, never a per-field `FlowDirection`.
2. Read-only Latin values (emails, codes, IDs, paths) sit in `<bdi>` / `dir="ltr"` spans or
   LTR read-only text.
3. Displayed user text in lists may follow its first strong character; labels never do.
4. Logical sides only (`inline-start`, `text-align:start`; WPF start = `Left`). Never branch a
   side per language.
5. **Tables, on screen and printed: each column aligns by what it holds, and its header
   follows its cells**:
   - **Text columns** (names, titles, descriptions, notes, addresses, any words): header and
     cells start at the **reading start** — right in Arabic, left in English — through logical
     sides only (web `text-align:start`; WPF `Left` under the window's `FlowDirection`).
   - **Number columns** (counts, amounts, quantities, percentages, dates, times, codes and IDs):
     header and cells **centered**.
   - **Status and icon + label columns**: one centered block as in #6 and [DS-16] #1.
   - A header never sits on one side while its cells sit on another; the same rule holds in
     both languages, on screen, in exports and in print.
6. **Icon + label cells (category, type, status with an icon) line their icons up in one
   vertical line**. Centering such a cell makes each icon drift with
   its label's length, which looks ragged. The cell's content is one block as wide as the
   column's widest item: the icon in a fixed-width slot at the reading start, the label after
   it. The block itself is centered in the column, so the header stays centered over it
   (web: `inline-grid; grid-template-columns: <icon> auto; justify-content: start` inside a
   centered wrapper of the column's max width; WPF: a two-column `Grid` with a fixed icon
   column in a `SharedSizeGroup`). Same icon size and tile size in every row.

## [DS-13] Verification — mandatory before delivery

1. Every changed screen × **AR and EN** × **light and dark**. Web at 360 / 768 / 1024 / 1440.
   WPF: run the product (theme changes: `{Brand}.Ui.Probe`), capture with
   `Shared/tools/capture-window.ps1`, read the `.txt` audit.
2. Arabic test text: «مجموعة تجريبية بحروف نازلة» and «حدّ وشدّة وهمزة أُولى».
3. **Fail on:** literal color/size outside the token file · second primary button · icon-only
   control without tooltip · text clipped or overlapping an icon · horizontal page scroll · an
   input with `dir` · a one-theme token · a hover/selected state unreadable in either theme ·
   anything in [DS-16] misaligned · icons in an icon + label column not on one vertical line · a bar or rail short of full height/width — the sidebar shorter than the screen or the page, or narrower than its width, in any capture · a password field
   without the eye · a flat product with none of the Craft look [DS-18] · a screen not checked in both themes and languages · a popup window opened
   after the main window exists [DS-17] · a theme change that needs a restart · an export or
   backup icon in the top bar · a table page without Excel/PDF in its header · a multi-line
   field narrower than its form · a literal color in `effects.css` · text over an image without
   its scrim, or unreadable in either theme · a hotlinked or unlicensed image · a hue used as a
   state · more than one holo border on a page · an effect still moving at `off` or under
   reduced motion · the 3D scene on a form, table or report page · sound on before the user
   turned it on.
4. What cannot be captured (hover, focus ring, open dropdown, motion) is checked by hand or
   reported `⚠ لم يُتحقق` with the reason.
5. Pages with effects: also check at each level (`full`, `soft`, `off`) and with reduced motion
   once; headless browsers draw WebGL slowly, so judge the scene's look, not its frame rate.

## [DS-14] Responsive fit — strict

1. Web: complete from **360px to 1440px+**; no horizontal page scroll; tables become
   label/value cards below 768; grids 4 → 2 → 1; touch targets ≥ 44px.
2. WPF: fits **1366×768 at 150%, Arabic**, no clipping, no vertical scrollbar on fixed content.
3. Blocks fill their container's width; a layout that only fits the developer's monitor is a defect.

## [DS-15] Login — the split screen

The sign-in screen of the proven web product, matched exactly. Built
ready in `code/templates/web/app/Views/layouts/auth.php`; WPF draws the same layout in its own
window [DS-17].
1. **Full screen, two panels**: brand side 46 % at the reading start (right in Arabic), form side
   54 % at the end. Self-contained page (its own palette and inline icons), so it renders before
   the rest of the assets.
2. **Brand side**, full height: a fixed deep gradient of the product colour that stays deep in
   **both** themes, two soft circles, then the **company logo from Settings** on a white rounded
   64 px tile (dark variant in the dark theme; no tile until one is uploaded), product name,
   tagline or company, three feature lines with a check.
3. **Form side**: language (the other language's name) + theme (moon / sun) as small bordered
   buttons at its top end; the form centred in a 440 px column: the page title, then "Login name
   or email" with a user icon · Password with lock icon and eye. Both inherit direction [DS-12].
4. `Remember me` at the start · `Forgot password?` at the end; full-width primary button with
   the login icon.
5. Errors as a danger alert above the fields; the typed name is kept.
6. **Footer pinned to the bottom of the form column**: contact details (phone, e-mail, address),
   social links as 34 px icon buttons, then © year + company and the **version**. Contact and
   social links are **Settings fields** (tab «الهوية والتواصل»); each shows only when filled.
   Links are http(s) only.
7. **Every screen**: below 760 px the brand side becomes a bar above the form (logo + name,
   features hidden); no horizontal scroll from 360 px. Check desktop, tablet and phone, both
   themes and both languages [DS-13].
8. Forgot/reset screens use the same split and footer. Desktop products with users show it in its
   own window, since it comes before the main window exists [DS-17].

## [DS-16] Alignment and spacing — «المحاذاة من أهم القواعد»

1. Things of one kind form one column: **status pills share one width** with centered text. The width is fixed once per product and
   language from the widest status label plus the padding of #11, never sized by each pill's own
   text (web `.status-pill`; WPF one `StatusPill` style with a fixed `Width` from a resource,
   never `Auto`). Table columns align by content [DS-12] #5; icons in an icon + label column form
   one vertical line [DS-12] #6; action icons share a grid.
2. A status and its indicator (progress ladder, dot, count) sit **side by side in the same
   order everywhere** that status appears — lists, cards, details, reports.
3. Labels, fields and buttons in a form share start edges and one row height; a row's controls
   are vertically centered on one line.
4. **Nothing touches an edge**: ≥16px to the window/card edge, ≥12px inside bars and table
   search rows, and visible padding before and after any icon or control at the start of a row.
5. Charts and stat cards: centered content, **full-strength series colors** (never washed-out
   tints), equal card heights in a row.
6. A fix to one element applies to every similar element in the product [WF-3].
7. **Multi-line fields (notes, address, description) stretch to the full width** of their form
   or sheet, at least two lines high (WPF `InputMultiline`, web `textarea` at 100%); never a
   narrow box beside empty space. Settings pages stay compact (several columns, side tabs), no
   large empty areas.
8. **Dialogs and sheets size to their content**: when space is free, content spreads to use it;
   a scrollbar appears only when the content truly exceeds the window (an «edit group» form with
   room to spare and a scrollbar is a defect).
9. **Numbers read like a receipt**: the currency or unit comes **after**
   the number (`1,250 ر.س`, `12 م`), decimals appear only when the value has them (`1,250` not
   `1,250.00`; `12.5` stays), one number formatter for screen, export and print.
10. **A number never breaks across lines**: amounts with their currency, phone numbers, dates,
   codes and IDs are one unbreakable unit (`white-space: nowrap`, the phone/code isolated LTR
   with `<bdi dir="ltr">` / WPF `TextWrapping="NoWrap"`). A column that cannot fit them gets
   width from a narrower text column, never from wrapping the number.
11. **Data always has breathing room on both sides**: no value touches
   the edge of its cell, pill, badge or field.
   - Table cells and headers: at least **12 px on each side** (web `padding-inline:14px`; WPF cell
     and header `Padding="12,0"`), the first and last columns included.
   - Pills and badges: at least **12 px on each side** beyond the widest label (#1).
   - Printed tables keep the same space in their units.
   - Check it in both languages, where the start side swaps [DS-13].

## [DS-17] In-window dialogs — no popup windows

1. **Add / edit / details forms = side sheet** inside the main window: full window height,
   slides in from the **end edge** (left in Arabic, right in English) over a dimmed layer
   (`OverlayBrush`). Header: hue tile [DS-4.1] + title + one-line subtitle + close (×).
   Footer bar on `BgLayer1` holds the buttons, one primary [DS-0] #8. Only the body scrolls.
2. **Confirm, alert, About = centered card** inside the window: modal radius, full border,
   grows in from 96% with a fade.
3. Behavior: everything under the top layer is disabled (no click, Enter or Esc reaches it);
   Esc = cancel unless the dialog must be answered; Enter = primary; focus moves to the first
   field; sheets stack, each closing back to the one below. Motion [DS-6]: in 260ms ease-out,
   out 160ms ease-in.
4. **A real window only before the main window exists**: first-run wizard, login [DS-15], a
   message during startup. It uses the same shell (centered, `AppWindowStyle`, no resize).
5. WPF reference: `kit-wpf` `Views/Dialogs/DialogBase.cs` (same API as a window — `ShowDialog`,
   `DialogResult`, `Close`, `Title` — so callers do not change; it falls back to a small window
   when no host is attached), `Views/Dialogs/SheetHost.cs` (layers, dim, motion, keyboard), and
   the `DialogShell` style in `Themes/AppStyles.xaml`. Keep the shell's shadow on a sibling
   Border, not on the border that holds the text (wpf.md trap 7).
6. Web: dialogs are already in-page (`web.md`); this rule changes nothing there.

## [DS-18] the Craft look — effects layer and spectral hues

The "command centre" feel — vivid hues, a deep space backdrop, glow, glass cards and blocks — is
**the identity of every product** [DS-0] #1, in both themes. The reference is the Craft web starter (its stylesheet, script and tokens); the web starter ships it ready
(`code/templates/web`, Pro edition: `effects.css`, `effects.js`, `space.js`, `scene.js`, enforced by
`tests/EffectsTest.php`); tokens, classes and traps in `references/effects.md`.

1. **Three levels** on `<html data-fx>`: `full` (everything) · `soft` (glass, hues, glow, pointer
   light, one still frame of the backdrop; no tilt, no dive, no loops, no 3D) · `off` (flat
   surfaces, for a user who asks for it). **The default is `full` on a desktop with a real
   pointer, `soft` on touch, low memory or data saver.** Chosen before first paint from the
   device's saved choice, else from the device. A top-bar button cycles them and saves per
   device, not per account.
   `prefers-reduced-motion` keeps the look and stops every movement and the 3D scene;
   `prefers-reduced-transparency` drops the glass.
2. **Four spectral hues** (`--hue-1…4`) are **identities** [DS-4] #1: a sidebar group, its pages,
   its metric cards, its dashboard block and its 3D node share one hue. Never a state [DS-0] #7:
   states keep `--success` … `--info`. The spectrum gradient (`--spectrum`) is for thin accent
   lines only (under the hero title, the top of a metric card, the holo border).
3. **Glass**: cards and the top bar turn translucent over the page backdrop (`--page-mesh`, plus
   `--vignette` in dark) with a light top edge. The dark theme is deeper (`--bg` near black) so
   light reads; contrast is checked on the glass in both themes.
4. **Light follows the hand** (real pointer only): a soft spotlight on cards (`.fx-spot`); a 3°
   tilt with a 4 px lift on clickable cards (`.fx-tilt`, `full` only). Only the card under the
   pointer moves; nothing moves under a finger.
5. **Signature moves, rationed**: one holo border (`.fx-holo`) per page, on its hero · a scan
   line passes **once** on arrival (`.fx-scan`) · the hero dives in from depth (`.fx-dive`,
   `full`) · numbers count up once when seen (`data-count`; the server already wrote the final
   value) · a flowing beam (`.fx-beam`) **only** on a live process (import, sync, backup
   running) — the one loop allowed [DS-6] #3.
6. **3D scene** (`scene.js`, plain WebGL, no library): skyline, rings, four nodes in the four
   hues joined by energy curves, drifting dust. Only on the dashboard or a display/wall page
   (`'scene' => true`), only at `full` without reduced motion; loaded after the page settles;
   paused while hidden; lowers its own quality on slow frames; mirrored in RTL; colours from
   tokens. Pointing at a dashboard block lights its node (`data-anchor`). Never on a form,
   table or report page.
7. **Sound** is off by default, turned on per device from the top bar, synthesized (no audio
   files), and plays only in answer to a click — never on load.
8. **Budgets**: keyframes move `transform` and `opacity` only; one frame of work per pointer
   move; no library, no CDN; each image ≤ 80 KB; everything still works at `off` and without JS.
   Print drops the stage, the images, the scrims and the glass.
9. **WPF: the Craft look as far as WPF allows**, in `Shared` so every
   sibling gets it (see `references/wpf.md` § Craft look): the same hue tokens in both themes ·
   hue tiles with a glow (a blurred copy behind a small tile, radius ≤ 14) · the spectrum gradient line under hero
   titles and on metric cards · the animated holo border on the one hero (a `Storyboard` moving
   the gradient stops) · translucent layered card brushes over a backdrop (the glass is **faked
   with translucent brushes**, never `BlurEffect` on a large area) · the portal card · the
   gradient-clipped title · count-up numbers · a pulsing status lamp · a light star-field
   backdrop behind the main content (≤ 30 fps, paused when the window is inactive or minimized).
   Everything off under High Contrast and when Windows animations are off
   (`SystemParameters.ClientAreaAnimation`). No WebGL scene, no sound.
10. **The moving backdrop** (web, `space.js`, plain 2D canvas, no library): a city skyline on the
    horizon, a perspective floor grid that advances slowly with one accent line, four dashed
    orbit rings, and drifting data stars in the four hues; parallax from the pointer; a short
    «dive» zoom on arrival. Fixed behind **every page** (`.fx-stage`), not only the dashboard.
    Colours are read from the `--space-*` and hue tokens so it follows the theme the moment it
    changes. ≤ 40 fps, paused while the tab is hidden or the canvas is off screen, one still frame
    at `soft` and under reduced motion, absent at `off` and in print.
11. **Glow**: a hue tile and a status face carry `0 0 0 4px <hue-soft>, 0 12px 26px -12px <hue>`;
    a progress bar carries a soft glow in its own hue; the live lamp pulses; a card under the
    pointer lights with the spotlight. Glow is identity, never a state [DS-0] #7.
12. **The portal card** (`.portal`, the office's agent card): a thin hue line on top, then the
    group chip and the next event, the glowing face with its status lamp, name and role, a
    two-line «what is happening now» box (fixed height so a row of portals is level), an
    optional progress bar, and a footer with the status and «details». The whole card is one
    link; it tilts and lights under a real pointer. Use it wherever a list of **things that act
    or live** (channels, agents, devices, branches) reads better as blocks than as rows; a list of
    records keeps the table [DS-9] #6.
13. **Light theme keeps the look**, quieter: the same hues, the soft hue tint, glass over a
    pale backdrop, glow reduced by the tokens — never a plain white page. Both themes are
    checked [DS-13].

## [DS-19] Image blocks

Blocks — the dashboard hero, section cards, empty states, previews — may carry a picture behind
their content.

1. **Source, in this order**: the owner's own picture uploaded in Settings (the cover, tab
   «الهوية والتواصل»: wide, ≥ 1600×640, no text in it) → the bundled backdrops
   (`code/templates/web/public/assets/img/blocks/`, one file per theme) or new ones made with
   `assets/backdrops.html` (city · grid · orbit · aurora · waves, in the four hues) → licensed
   stock **downloaded into the product**, its licence noted in the repository. Never hotlinked,
   never another product's screenshot, no logos, no people's faces unless the owner supplies them.
2. **A scrim is mandatory** (`.media__scrim`): `--scrim-block` rises from the bottom of a card,
   `--scrim-side` runs from the text side of a wide hero and turns with the direction. Text over
   a picture passes contrast in both themes; the picture never carries information.
3. `<img alt="">` (decorative) with `width` and `height`, `decoding="async"`, `loading="lazy"`
   below the fold, `fetchpriority="high"` on the hero. WebP ≤ 80 KB: hero 1600×640, tiles 960×540.
4. One file per theme for bundled backdrops (`block_image('tile-2')` picks it); the owner's cover
   serves both themes and the scrim adapts.
5. In RTL only abstract pictures mirror (`.media__img--mirror`); never a photo, text or logo.
6. A missing picture leaves a complete block in its hue tint; layout never waits for the image.
7. Section blocks: `.media-grid` 4 → 2 → 1 columns [DS-14], equal heights, title with its icon in
   the hue tile, one line of text, a footer with the count and an «open» link with a directional
   arrow. A block shows only to users who may open its section.
8. **The dashboard hero** (optional, replaces the page-title row): eyebrow · greeting 28 Bold ·
   spectrum line · one-line lead · the one primary action [DS-0] #8 · two live chips.
