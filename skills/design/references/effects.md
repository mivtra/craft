# Effects and image blocks — web detail for [DS-18] [DS-19]

Built ready in the web starter (`code/templates/web`, Pro edition): `public/assets/css/effects.css` (after `motion.css`),
`public/assets/js/effects.js` (deferred, after `app.js`), `public/assets/js/space.js` (deferred,
the moving backdrop on every page), `public/assets/js/scene.js` (loaded on demand), `public/assets/img/blocks/`, and `tests/EffectsTest.php`, which fails the build on a
literal colour, a one-theme token, a keyframe that moves layout, a second loop or a missing image.
A product copies these files as they are and changes values in `tokens.css` only. Without the
starter, build the same contract from this page.

## Tokens (`tokens.css`, both themes)

| Token | Role | Light · Dark |
|---|---|---|
| `--hue-1` … `--hue-4` | identity hues: amber · cyan · violet · emerald | `#d97706 #0891b2 #7c3aed #059669` · `#f59e0b #22d3ee #a78bfa #34d399` |
| `--hue-n-soft` | the hue's tile fill | 12 % · 14–16 % alpha |
| `--sidebar-hue-1…4` | the hues on the sidebar, which is dark in both themes | the bright set, once in `:root` |
| `--spectrum` | thin accent lines | gradient of the four hues, once in `:root` |
| `--glass` `--glass-strong` | translucent card and raised top-bar fill | white 74 % / 90 % · deep navy 62 % / 86 % |
| `--glass-border` `--glass-edge` | card border and its lit top edge | |
| `--glass-blur` | backdrop blur | `18px` |
| `--spot` | pointer spotlight | blue 10 % · white 7 % |
| `--scan-line` | the arrival scan | cyan |
| `--page-mesh` `--vignette` | the page backdrop: three soft hue glows; a dark frame in dark only | |
| `--media-opacity` | picture opacity in a block | `1` · `.85` |
| `--scrim-block` `--scrim-side` | the veil under text on a picture | near-white · near-black |
| `--scrim-angle` | side scrim direction | `90deg`, `270deg` in RTL |
| `--scene-grid` `--scene-ink` | 3D floor grid and building faces | slate · amber grid on navy |
| `--shadow-lg` | lift and dialogs | |
| `--space-bg` `--space-bg-2` | the backdrop base and its top glow [DS-18] #10 | `#f3f6fb #e6ecf6` · `#05070e #080c16` |
| `--space-grid` `--space-grid-accent` | floor grid lines and the centre accent line | `#cbd5e5`, amber 40 % · `#0e172a`, amber 25 % |
| `--space-skyline` `--space-vignette` | the city silhouette; the dark frame | `#dbe3ef`, pale · `#090f1d`, near-black 85 % |
| `--glow-size` `--glow-alpha` | blur radius and strength of the hue glow [DS-18] #11 | `26px 45%` · `30px 80%` |

The dark base is deeper than before so light reads: `--bg #05070e`, `--surface #0c1222`,
`--surface-2 #0a1020`, `--border #1a2336`, `--sidebar #04060b`.

## Class contract

| Class / attribute | Effect |
|---|---|
| `<html data-fx="full\|soft\|off">` | the level; an inline head script sets it before first paint |
| `.fx-stage` (+ `.fx-stage__canvas`) | fixed backdrop behind the page; the canvas only when the view passes `'scene' => true` |
| `.card`, `.topbar` | glass automatically unless `off` |
| `.hue-1…4` | sets `--tint`, `--tint-soft` for icons, tiles, top lines and links inside |
| `[data-hue="n"]` on a sidebar `<details>` group | the group's hue on its icon and active marker |
| `.metric.hue-n` | hue icon tile + spectrum top line |
| `.fx-spot` | spotlight following the pointer (`--mx`, `--my` set by JS) |
| `.fx-tilt` | tilt and lift (`--rx`, `--ry`, `--lift`), `full` and a real pointer only |
| `.fx-holo` | spectrum border via mask — one per page; at `full` it flows (8 s) |
| `.fx-stage__space` | the moving backdrop canvas inside `.fx-stage`, drawn by `space.js` on every page [DS-18] #10 |
| `.fx-live` `.fx-live__dot` | the «live» chip; the dot pings at `full` while a process runs |
| `.portal` + `.hue-n` `.fx-spot` `.fx-tilt` | the portal card [DS-18] #12; parts `__top` `__room` `__next` `__agent` `__face` `__lamp--ok\|warn\|bad` `__who` `__now` `__bar` `__foot` `__go` |
| `.fx-floor` | the portal grid: 3 → 2 (< 1024 px) → 1 (≤ 560 px) columns |
| `.fx-scan` | a single scan pass on arrival (uses `::after`, so not with `.fx-spot` on one element) |
| `.fx-dive` | arrival from depth, `full` only |
| `.fx-line` | static spectrum underline |
| `.fx-beam` | flowing beam for a live process — the only infinite animation |
| `[data-count="n"]` | counts up to `n` once when seen; the element already holds `n` |
| `[data-anchor="0…3"]` | which 3D node lights while the pointer is on this block |
| `.media` `.media__img` `.media__img--mirror` `.media__scrim` `.media__body` `.media__title` `.media__text` `.media__foot` `.media__go` | the image block [DS-19]; `.media--side` = side scrim for wide heroes |
| `.hero` `.hero__eyebrow` `.hero__title` `.hero__lead` `.hero__actions` `.hero__chip` | the dashboard hero |
| `.media-grid` | 4 → 2 (< 1280 px) → 1 (≤ 560 px) columns |
| `[data-fx-level]` `[data-fx-sound]` | the two top-bar buttons; labels from `data-label-*` |
| `.cover-upload` | the cover preview and upload in Settings |

PHP helpers: `current_theme` and `block_image('tile-2')` → the bundled picture for the
current theme. The owner's cover: `BrandLogo::COVER`, served from `brand/logo/cover`.

## the Craft look — source and rules

The reference is the Craft look. What each part is, and where it lives in the starter:

| Part | Starter | Rule |
|---|---|---|
| Moving backdrop | `space.js` + `.fx-stage__space` | 2D canvas, colours from `--space-*` and `--hue-n`; ≤ 40 fps; one still frame at `soft` and under reduced motion; paused while hidden; read again when `data-fx` or `data-theme` changes |
| Glass cards and top bar | `effects.css` § glass | translucent fill + blur + lit top edge; opaque under `off` and `prefers-reduced-transparency` |
| Glow | `effects.css` § Craft | hue tiles, the portal face and the hero's page icon carry `0 0 0 4px soft + 0 12px var(--glow-size) -12px <hue at var(--glow-alpha)>` |
| Holo border | `.fx-holo` | one per page; flows at `full` through `background-position` (the only keyframe allowed to touch it) |
| Portal card | `.portal` | one link per card; a row of portals is level because «now» is two fixed lines |
| Default | `<html data-fx>` script + `app.default_theme = dark` | `full` on a desktop pointer; `soft` on touch, low memory, data saver; new users start dark |

Allowed loops at `full` only (EffectsTest enforces it): the holo flow, the live ping, the
portal face breathing, the lamp ping. The arrival scan stays a single pass [DS-18] #5. The one loop allowed at every level is
the beam of a live process (`.fx-beam`) [DS-6] #3. Nothing loops on a form field or a table row.

Traps: the canvas sits **inside** `.fx-stage` (`z-index: -1`), so `body` stays transparent
(trap 2); a portal inside a glass card clips its own tilt (trap 1) — put portals on the page, not
in a card; the star colours must come from the tokens, never literals, or the light theme turns
them invisible.

## Backdrop generator

`design/assets/backdrops.html` — open it in a browser, pick a style (city · grid · orbit ·
aurora · waves), theme, hue, size and seed, then Download (WebP). It draws with canvas only, so
the result is original and free of licences. `window.renderBackdrop({style, theme, accent, w, h, seed})`
returns a data URL for scripted batches. Hero 1600×640, tiles 960×540, quality 0.82.

## The 3D scene

One shader program, raw WebGL, no library. Solid faces first, then lines and points, additive
blending in dark and normal blending in light, fog by distance. The camera eases in once,
follows the pointer slightly and drifts. Quality: after 120 frames, if more than a third took
over 30 ms, the pixel ratio drops to 1, then the dust is halved. It stops on `visibilitychange`
and on `webglcontextlost`, and starts only when the level is `full`, reduced motion is off and
the body has `data-scene`.

## Traps

1. `backdrop-filter` makes an element the containing block of its `position: fixed` children —
   a menu, sheet or FAB placed inside a glass card or the top bar is clipped to it. Keep overlays
   outside glass containers (dialogs use `<dialog>.showModal`, which escapes).
2. `body` must stay transparent and the colour must sit on `html`, or the fixed stage at
   `z-index: -1` disappears behind the body.
3. A mask border needs `-webkit-mask-composite: xor` **and** `mask-composite: exclude`; `black`
   inside the mask is the only literal colour allowed.
4. `::after` is shared by `.fx-spot` and `.fx-scan`; never both on one element.
5. A scrim written for one theme (white veil in dark) — scrims are tokens with values per theme.
6. A gradient direction for the side scrim must follow `dir`, through `--scrim-angle`, never a
   second rule per language.
7. Counting from zero in markup breaks no-JS, print and screen readers: render the final number;
   JS only animates towards it.
8. A full-page capture showing the sidebar short or narrow is a real defect, not a capture quirk:
   the column must be painted on `.shell::before` and the width may animate only on a user
   collapse (web.md traps 8 and 12) [DS-4] #1.
9. Elements below the fold start hidden until scrolled into view (`.js-later`): scroll the page
   before a full-page capture.
