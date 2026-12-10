# Effects and image blocks — web detail for [DS-18] [DS-19]

Built ready in the web starter (`code/templates/web`, Pro edition): `public/assets/css/effects.css` (after `motion.css`),
`public/assets/js/effects.js` (deferred, after `app.js`), `public/assets/js/scene.js` (loaded on
demand), `public/assets/img/blocks/`, and `tests/EffectsTest.php`, which fails the build on a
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
| `.fx-holo` | spectrum border via mask — one per page |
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
