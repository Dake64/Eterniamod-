// tools/weapon-kit.js -- the kit behind tools/gen_weapons.js: the weapons redrawn one by one with
// codixel (D-069). It carries over the rules of tools/weapon-kit.ps1 (D-060), so a redrawn weapon
// sits beside the rest of the arsenal:
//
//   * A design is a GRID OF PALETTE KEYS at art resolution. Every tone is placed by the design
//     (codixel's rule: each tone patch has a reason you can name); the kit lights nothing itself.
//   * The DIAGONAL LATTICE. A held weapon lies on the anti-diagonal, pommel bottom-left, point
//     top-right. On an N x N grid each pixel has
//        a = x - y + (N-1)   how far along the weapon (0 at the bottom-left corner, 2N-2 at the top-right)
//        b = x + y - (N-1)   across it (0 on the axis; + toward the edge, down-right; - toward the spine)
//     A fixed b is one 45-degree line of pixels, so a range of b is a blade with clean staircase
//     sides. a and b always share their parity.
//   * The SELECTIVE OUTLINE goes OUTSIDE the shape (an empty pixel touching a solid one, 4-way), so
//     thin parts keep their colour. Each rim pixel is the MATERIAL it touches (the key with its tone
//     suffix cut off) sunk toward the weapon's dark -- less on the lit top-left side. Glows cast none.
//   * Near-twin colours fold into one over the whole sheet (nothing flickers between frames).
//   * SHEETS stack the frames top to bottom; every art pixel is a 2x2 block (D-028). A _Glow sheet
//     holds the glow keys alone; the game draws it at full brightness over the weapon.
"use strict";
const P = require("./codixel/pixel.js");

// ---- grids ----------------------------------------------------------------------------------
function grid(w, h) { return { w, h, k: new Array(w * h).fill("") }; }
const get = (g, x, y) => (x < 0 || y < 0 || x >= g.w || y >= g.h ? "" : g.k[y * g.w + x]);
function put(g, x, y, key) { x = Math.floor(x); y = Math.floor(y); if (x >= 0 && y >= 0 && x < g.w && y < g.h) g.k[y * g.w + x] = key; }
function clone(g) { return { w: g.w, h: g.h, k: g.k.slice() }; }
function over(base, ...tops) { const o = clone(base); for (const t of tops) for (let i = 0; i < o.k.length; i++) if (t.k[i]) o.k[i] = t.k[i]; return o; }
function shift(g, dx, dy) { const o = grid(g.w, g.h); for (let y = 0; y < g.h; y++) for (let x = 0; x < g.w; x++) if (g.k[y * g.w + x]) put(o, x + dx, y + dy, g.k[y * g.w + x]); return o; }

// A picture typed as rows of characters; "." is empty. `map` turns a character into a key (a
// character the map lacks is its own key), so a design can type one letter per tone.
function pic(lines, map = {}) {
  const w = Math.max(...lines.map((l) => l.length)), g = grid(w, lines.length);
  lines.forEach((l, y) => { for (let x = 0; x < l.length; x++) if (l[x] !== ".") g.k[y * w + x] = map[l[x]] ?? l[x]; });
  return g;
}
// The same rows laid over a grid at (x0, y0); "." leaves the pixel alone.
function stamp(g, x0, y0, lines, map = {}) {
  lines.forEach((l, r) => { for (let c = 0; c < l.length; c++) if (l[c] !== ".") put(g, x0 + c, y0 + r, map[l[c]] ?? l[c]); });
  return g;
}

// ---- the diagonal lattice --------------------------------------------------------------------
// fn(a, b) returns a key or "" for every pixel of an n x n grid.
function lat(n, fn) {
  const g = grid(n, n);
  for (let y = 0; y < n; y++) for (let x = 0; x < n; x++) { const k = fn(x - y + n - 1, x + y - n + 1, x, y); if (k) g.k[y * n + x] = k; }
  return g;
}
const xyOf = (n, a, b) => [(a + b) / 2, (b - a) / 2 + n - 1];
// a lattice step in pixels (one pixel right or down moves a and b by 1 each)
const pxd = (da, db) => Math.hypot(da, db) / Math.SQRT2;

// ---- shapes in screen space (pixel centres tested) ----------------------------------------------
function disc(g, cx, cy, r0, r1, fn) {
  for (let y = 0; y < g.h; y++) for (let x = 0; x < g.w; x++) {
    const dx = x + 0.5 - cx, dy = y + 0.5 - cy, r = Math.hypot(dx, dy);
    if (r >= r0 && r <= r1) { const k = typeof fn === "string" ? fn : fn(dx, dy, r); if (k) g.k[y * g.w + x] = k; }
  }
  return g;
}
// a 1-pixel line, one pixel per step of the longer axis (no L-shaped corners)
function line(g, x0, y0, x1, y1, key) {
  const dx = x1 - x0, dy = y1 - y0, n = Math.max(Math.abs(dx), Math.abs(dy));
  if (n < 1) { put(g, x0, y0, key); return g; }
  for (let i = 0; i <= n; i++) put(g, Math.round(x0 + (dx * i) / n), Math.round(y0 + (dy * i) / n), typeof key === "function" ? key(i, n) : key);
  return g;
}
const mod = (v, m) => ((v % m) + m) % m;
// glow keys: a string of one-letter keys ("EMLW") or an array of keys (["F3", "F4"])
const glows = (glow, k) => !!k && !!glow && (Array.isArray(glow) ? glow.includes(k) : k.length === 1 && glow.includes(k));

// ---- colour ------------------------------------------------------------------------------------
const hex = (h) => [0, 2, 4].map((i) => parseInt(h.slice(i, i + 2), 16));
const mix = (a, b, u) => a.map((v, i) => Math.round(v + (b[i] - v) * u));
// the material a tone belongs to: its key with a tone suffix (L, D, M, W, Hot, Lit, a digit) cut off
const material = (k, pal) => { const base = k.replace(/(L|D|M|W|Hot|Lit|[0-9])$/, ""); return base !== k && pal[base] ? base : k; };

// A grid to colours: [r,g,b] per pixel or null, with the selective outline around it.
//   opt.dark   the hex every rim sinks toward          opt.glow  keys that cast no rim
//   opt.rim    [lit side, shadow side] sink (0..1)     opt.ol    key -> the key whose colour its rim takes
//   opt.outline false: no rim (a projectile that is all light)
//   opt.bare   keys that cast no rim but are not light (a bowstring, a cable: a 1-pixel line has no outline)
function colours(g, pal, opt = {}) {
  const dark = hex(opt.dark || "0C0A10"), glow = opt.glow || "", rim = opt.rim || [0.66, 0.8], ol = opt.ol || {};
  const col = (k) => { if (!pal[k]) throw new Error(`the palette has no colour '${k}'`); return typeof pal[k] === "string" ? hex(pal[k]) : pal[k]; };
  const out = g.k.map((k) => (k ? col(k) : null));
  if (opt.outline === false) return out;
  for (let y = 0; y < g.h; y++) for (let x = 0; x < g.w; x++) {
    if (g.k[y * g.w + x]) continue;
    let hit = "", shadow = false;
    for (const [dx, dy, sh] of [[1, 0, false], [0, 1, false], [-1, 0, true], [0, -1, true]]) {
      const k = get(g, x + dx, y + dy);
      if (k && !glows(glow, k) && !glows(opt.bare || "", k)) { if (!hit) hit = k; if (sh) shadow = true; }
    }
    if (!hit) continue;
    const src = ol[hit] || material(hit, pal);
    out[y * g.w + x] = mix(col(src), dark, shadow ? rim[1] : rim[0]);
  }
  return out;
}
// Near-twin colours (every channel within t) become the most used one of their group, over all
// the frames of a sheet at once.
function merge(frames, t = 10) {
  const count = new Map();
  for (const f of frames) for (const c of f) if (c) { const k = c.join(); count.set(k, (count.get(k) || 0) + 1); }
  const reps = [], map = new Map();
  for (const k of [...count.keys()].sort((p, q) => count.get(q) - count.get(p) || (p < q ? -1 : 1))) {
    const c = k.split(",").map(Number), hit = reps.find((r) => Math.max(...r.map((v, i) => Math.abs(v - c[i]))) <= t);
    if (hit) map.set(k, hit); else reps.push(c);
  }
  return frames.map((f) => f.map((c) => (c && map.has(c.join()) ? map.get(c.join()) : c)));
}
// Frames of colours (each w x h) stacked into one sheet at 2x.
function sheet(frames, w, h) {
  const b = new P.Buf(w * 2, h * 2 * frames.length);
  frames.forEach((f, i) => { for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const c = f[y * w + x]; if (c) b.rect(x * 2, i * h * 2 + y * 2, x * 2 + 2, i * h * 2 + y * 2 + 2, P.rgb(c[0], c[1], c[2])); } });
  return b;
}
// The glow keys alone, as a sheet laid out like the weapon's; null when nothing is lit.
function glowFrames(grids, pal, keys) {
  if (!keys || !grids.some((g) => g.k.some((k) => glows(keys, k)))) return null;
  return grids.map((g) => colours({ w: g.w, h: g.h, k: g.k.map((k) => (glows(keys, k) ? k : "")) }, pal, { outline: false }));
}

// Builds one sprite of a design: its frames, their sheet and its glow sheet.
//   s = { path, W, H, frames, draw(f) -> grid, palette, dark, glow, rim, ol, outline, merge }
function build(s) {
  const n = s.frames || 1, grids = [];
  for (let f = 0; f < n; f++) {
    const g = s.draw(f);
    if (g.w !== s.W || g.h !== s.H) throw new Error(`${s.path}: frame ${f} is ${g.w}x${g.h}, not ${s.W}x${s.H}`);
    grids.push(g);
  }
  let cols = grids.map((g) => colours(g, s.palette, s));
  if (s.merge !== false) cols = merge(cols, s.merge || 10);
  const lit = glowFrames(grids, s.palette, s.glow);
  return { grids, cols, png: sheet(cols, s.W, s.H), glow: lit ? sheet(lit, s.W, s.H) : null };
}

// ---- a face-on shape (D-069, the shields): inside(x, y) says whether the art pixel whose centre is
// (x, y) is in it; skin(x, y, d, s) gives that pixel's key, d how many pixels in from the edge (1 the
// edge), s the nearer edge: -1 the top or the left (lit), +1 the bottom or the right (shaded), 0 as
// near one as the other.
function fill(g, inside, skin) {
  const m = (x, y) => x >= 0 && y >= 0 && x < g.w && y < g.h && inside(x + 0.5, y + 0.5);
  for (let y = 0; y < g.h; y++) for (let x = 0; x < g.w; x++) {
    if (!m(x, y)) continue;
    let u = 1; while (m(x, y - u)) u++;
    let l = 1; while (m(x - l, y)) l++;
    let d = 1; while (m(x, y + d)) d++;
    let r = 1; while (m(x + r, y)) r++;
    const lit = Math.min(u, l), dk = Math.min(d, r);
    const k = skin(x, y, Math.min(lit, dk), lit < dk ? -1 : dk < lit ? 1 : 0);
    if (k) put(g, x, y, k);
  }
  return g;
}
// The plain shield skin: a rim rw pixels wide (tone 4 lit top-left, 1 shaded bottom-right), a
// one-pixel bevel inside it (shaded under the lit rim, lit above the shaded one: the rim stands
// proud), then the face in tone `face`.
const rim = (d, s, rimMat, faceMat, rw = 1, face = "2") =>
  d <= rw ? rimMat + (s < 0 ? "4" : s > 0 ? "1" : "3")
  : d === rw + 1 ? faceMat + (s < 0 ? "1" : s > 0 ? "3" : face)
  : faceMat + face;
module.exports = { P, glows, grid, get, put, clone, over, shift, pic, stamp, lat, xyOf, pxd, disc, line, fill, rim, mod, hex, mix, colours, merge, sheet, glowFrames, build };
