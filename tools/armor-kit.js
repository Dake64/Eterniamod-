// tools/armor-kit.js -- what every codixel armour set shares (D-067). Required by
// tools/gen_armor_sets.js; each set lives in tools/armor-sets/<set>.js and draws itself.
//
// Why a second armour pipeline: the 48 sets of gen_armor.ps1 are built from shared families
// (one helm shell, a dozen chests, five greaves) recoloured per set, and they read as one mould
// (owner, 2026-12-16: "que se sientan unicas y no solo un molde que cambia pocas cosas"). Here a
// set is its own drawing: the kit only knows the game's poses, the light and the file layout.
//
// The rules it keeps from gen_armor.ps1 / vanilla-masks.ps1:
//   - THE POSES come from the player's own part sheets and the copper set, decoded from your
//     Terraria install into %TEMP%\eternia_vanilla (Re-Logic's textures never enter the repo;
//     only their silhouettes are read, plus where the copper greaves draw the line between the
//     two legs).
//   - THE SCALE: art is drawn on a 20x28 grid per frame and written as 2x2 blocks (D-028).
//   - THE LAYOUT: _Head and _Legs are 40x1120 (20 frames of 40x56); _Body is the 360x224
//     composite sheet (9 columns x 4 rows of 40x56 cells): torso (0,0) (1,0) (0,2) (1,2),
//     front shoulder (0,1) (0,3), arms in columns 2-8. Icons are the pieces as worn, but
//     the greaves stand as a pair (a set with robe: true shows its skirt instead).
//   - THE LIGHT comes from the top left.
"use strict";
const fs = require("fs");
const os = require("os");
const path = require("path");
const cp = require("child_process");
const P = require("./codixel/pixel.js");

const W = 20, H = 28;                      // art grid of one frame
const VANILLA = path.join(process.env.TEMP || os.tmpdir(), "eternia_vanilla");
const NEEDED = ["Player_0_0", "Player_0_1", "Player_0_2", "Player_0_3", "Player_0_7", "Player_0_9", "Player_0_10", "Armor_Head_1", "Armor_Legs_1", "Armor_1"];

// ---- the game's sheets ------------------------------------------------------------------
function ensureVanilla(repo) {
  if (NEEDED.every((n) => fs.existsSync(path.join(VANILLA, n + ".rgba")))) return;
  // vanilla-masks.ps1 decodes the armour's sheets; the eyes (Player_0_1/2) only feed the preview.
  const ps = `. '${path.join(repo, "tools", "vanilla-masks.ps1")}'; Initialize-VanillaMasks '${repo}'`;
  cp.execFileSync("powershell", ["-NoProfile", "-ExecutionPolicy", "Bypass", "-Command", ps], { stdio: "inherit" });
  const eyes = ["Player_0_1", "Player_0_2"].filter((n) => !fs.existsSync(path.join(VANILLA, n + ".rgba")));
  if (eyes.length) {
    const images = process.env.TERRARIA_IMAGES || "D:\\Steam\\steamapps\\common\\Terraria\\Content\\Images";
    const files = eyes.map((n) => { const dst = path.join(VANILLA, n + ".xnb"); fs.copyFileSync(path.join(images, n + ".xnb"), dst); return dst; });
    cp.execFileSync("dotnet", ["run", "--project", path.join(repo, "tools", "xnbdump"), "--", ...files], { stdio: "inherit" });
  }
}
const cache = {};
function sheet(name) {
  if (!cache[name]) {
    const [w, h] = fs.readFileSync(path.join(VANILLA, name + ".dim"), "utf8").trim().split(/\s+/).map(Number);
    cache[name] = { w, h, d: fs.readFileSync(path.join(VANILLA, name + ".rgba")) };
  }
  return cache[name];
}
// one 40x56 cell as a 20x28 mask (1 = drawn); cell origin in texture pixels
function mask(name, ox, oy) {
  const s = sheet(name), m = new Uint8Array(W * H);
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    const tx = ox + x * 2, ty = oy + y * 2;
    if (tx < s.w && ty < s.h && s.d[(ty * s.w + tx) * 4 + 3] > 8) m[y * W + x] = 1;
  }
  return m;
}
// brightness 0..255 of one cell (for where the copper greaves separate the legs)
function lum(name, ox, oy) {
  const s = sheet(name), l = new Float32Array(W * H).fill(-1);
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    const tx = ox + x * 2, ty = oy + y * 2;
    if (tx >= s.w || ty >= s.h) continue;
    const i = (ty * s.w + tx) * 4;
    if (s.d[i + 3] > 8) l[y * W + x] = 0.3 * s.d[i] + 0.59 * s.d[i + 1] + 0.11 * s.d[i + 2];
  }
  return l;
}
// the pixel colours of one cell, as an art canvas of [r,g,b] (preview body only)
function pixels(name, ox, oy, tint) {
  const s = sheet(name), c = new Array(W * H).fill(null);
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    const tx = ox + x * 2, ty = oy + y * 2;
    if (tx >= s.w || ty >= s.h) continue;
    const i = (ty * s.w + tx) * 4;
    if (s.d[i + 3] > 8) c[y * W + x] = tint ? [(s.d[i] * tint[0]) / 255, (s.d[i + 1] * tint[1]) / 255, (s.d[i + 2] * tint[2]) / 255] : [s.d[i], s.d[i + 1], s.d[i + 2]];
  }
  return c;
}

// ---- masks and canvases (a canvas is W*H palette keys, "" = empty) ----------------------
const at = (x, y) => (x < 0 || y < 0 || x >= W || y >= H ? -1 : y * W + x);
const has = (m, x, y) => at(x, y) >= 0 && !!m[at(x, y)];
const union = (...ms) => { const u = new Uint8Array(W * H); for (const m of ms) for (let i = 0; i < u.length; i++) if (m[i]) u[i] = 1; return u; };
const count = (m) => m.reduce((n, v) => n + (v ? 1 : 0), 0);
function box(m) {
  let x0 = W, x1 = -1, y0 = H, y1 = -1;
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) if (m[y * W + x]) { x0 = Math.min(x0, x); x1 = Math.max(x1, x); y0 = Math.min(y0, y); y1 = Math.max(y1, y); }
  return { x0, x1, y0, y1 };
}
// a pixel of the mask that touches the outside on one of its four sides
const edge = (m, x, y) => has(m, x, y) && (!has(m, x - 1, y) || !has(m, x + 1, y) || !has(m, x, y - 1) || !has(m, x, y + 1));
const canvas = () => new Array(W * H).fill("");
// a drawing written as rows of 20 characters: { 12: "....oo..." }, "." = empty
function rows(spec) {
  const c = canvas();
  for (const [k, s] of Object.entries(spec)) {
    const y = Number(k);
    if (s.length !== W) throw new Error(`row ${y} is ${s.length} wide, not ${W}: "${s}"`);
    for (let x = 0; x < W; x++) if (s[x] !== ".") c[y * W + x] = s[x];
  }
  return c;
}
// The same, written from a column: { 5: [3, "o3455o"] } or several pieces { 5: [[1, "oo"], [9, "oAo"]] }
function art(spec) {
  const c = canvas();
  for (const [k, v] of Object.entries(spec)) {
    const y = Number(k), segs = typeof v[0] === "number" ? [v] : v;
    for (const [x0, s] of segs) for (let i = 0; i < s.length; i++) {
      if (s[i] === ".") continue;
      if (x0 + i < 0 || x0 + i >= W) throw new Error(`row ${y}: "${s}" from column ${x0} leaves the frame`);
      c[y * W + x0 + i] = s[i];
    }
  }
  return c;
}

// ---- palettes: a material's ramp from one colour ---------------------------------------------
// Shadows lean cool (towards blue), lights warm (towards yellow), the way vanilla shades metal;
// `keys` run dark to light and the given colour sits at `mid` (default: the middle key).
const hexRgb = (h) => [0, 2, 4].map((i) => parseInt(h.slice(i, i + 2), 16));
function rgbHsl([r, g, b]) {
  r /= 255; g /= 255; b /= 255;
  const mx = Math.max(r, g, b), mn = Math.min(r, g, b), l = (mx + mn) / 2;
  if (mx === mn) return [0, 0, l];
  const d = mx - mn, s = l > 0.5 ? d / (2 - mx - mn) : d / (mx + mn);
  let h = mx === r ? ((g - b) / d) % 6 : mx === g ? (b - r) / d + 2 : (r - g) / d + 4;
  h *= 60; if (h < 0) h += 360;
  return [h, s, l];
}
function hslRgb(h, s, l) {
  const c = (1 - Math.abs(2 * l - 1)) * s, x = c * (1 - Math.abs(((h / 60) % 2) - 1)), m = l - c / 2;
  const [r, g, b] = h < 60 ? [c, x, 0] : h < 120 ? [x, c, 0] : h < 180 ? [0, c, x] : h < 240 ? [0, x, c] : h < 300 ? [x, 0, c] : [c, 0, x];
  return [r, g, b].map((v) => Math.round(Math.min(1, Math.max(0, v + m)) * 255));
}
const toward = (h, goal, amt) => { const d = ((goal - h + 540) % 360) - 180; return (h + Math.sign(d) * Math.min(Math.abs(d), amt) + 360) % 360; };
function ramp(hex, keys, o = {}) {
  const [h, s, l] = rgbHsl(hexRgb(hex)), n = keys.length, mid = o.mid ?? Math.floor((n - 1) / 2), out = {};
  const down = mid ? Math.min(o.step ?? 0.11, (l - 0.07) / mid) : 0, up = n - 1 - mid ? Math.min(o.step ?? 0.12, (0.93 - l) / (n - 1 - mid)) : 0;
  for (let i = 0; i < n; i++) {
    const k = i - mid;
    const hh = s < 0.06 ? h : k < 0 ? toward(h, 240, -k * 7) : toward(h, 55, k * 6);
    const ss = s < 0.06 ? s : Math.min(1, k < 0 ? s + 0.04 * -k : s * (1 - 0.1 * k));
    out[keys[i]] = hslRgb(hh, ss, k < 0 ? l + k * down : l + k * up);
  }
  return out;
}
// the outline of a set: its main colour taken almost to black, a little cooler
function ink(hex, l = 0.08) { const [h, s] = rgbHsl(hexRgb(hex)); return hslRgb(toward(h, 240, 15), Math.min(0.6, s * 0.7 + 0.1), l); }

function shift(c, dx, dy) {
  const o = canvas();
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) if (c[y * W + x] && at(x + dx, y + dy) >= 0) o[at(x + dx, y + dy)] = c[y * W + x];
  return o;
}
function over(...cs) { const o = canvas(); for (const c of cs) for (let i = 0; i < o.length; i++) if (c[i]) o[i] = c[i]; return o; }
// Light on a region: an inner pixel takes `lit` when its top or left neighbour is not part of
// the region, `shade` when its bottom or right one is not, `body` otherwise.
function light(c, region, x, y, tones) {
  const ins = (xx, yy) => has(region, xx, yy);
  if (!ins(x, y - 1) || !ins(x - 1, y)) return tones[0];
  if (!ins(x, y + 1) || !ins(x + 1, y)) return tones[2];
  return tones[1];
}
// ---- the torso: one drawing fitted to every torso cell ---------------------------------------
// `design` is drawn on the copper torso of cell (0,0). A cell's pixel takes the drawing's key
// there; one the drawing lacks takes the nearest drawn key of its row (never an outline); the
// drawing's own inner seams stay; the cell's own edge is the outline. `extras` (a tabard, a
// skirt hanging over the legs) go on top as drawn.
function stampTorso(m, design, extras) {
  const c = canvas();
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    if (!has(m, x, y)) continue;
    let k = design[at(x, y)];
    if (!k || k === "o") {
      k = "";
      for (let d = 1; d < W && !k; d++) for (const xx of [x - d, x + d]) { const t = at(xx, y) >= 0 ? design[at(xx, y)] : ""; if (t && t !== "o" && !k) k = t; }
      if (design[at(x, y)] === "o") k = "o";
      if (!k) k = "2";
    }
    c[at(x, y)] = edge(m, x, y) ? "o" : k;
  }
  return extras ? over(c, extras) : c;
}

// ---- limbs: what a set paints on, in every pose ---------------------------------------------
// An arm cell: the outline of arm+hand, the upper arm's inner pixels, and the hand's inner pixels
// each with t = 0 at the wrist end nearest the shoulder .. 1 at the fingertips (measured from the
// arm's pixel farthest from the hand). `upper` are [lit, body, shade] keys; `bands` is a list of
// [tEnd, key-or-[lit, body, shade]] painted along the hand in order.
function limb(armM, handM, upper, bands) {
  const u = union(armM, handM), c = canvas(), inner = union(u);
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) if (edge(u, x, y)) { c[at(x, y)] = "o"; inner[at(x, y)] = 0; }
  const handPx = [], armPx = [];
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) { if (has(handM, x, y)) handPx.push([x, y]); else if (has(armM, x, y)) armPx.push([x, y]); }
  let sx = 0, sy = 0;
  if (handPx.length) {
    const hx = handPx.reduce((s, p) => s + p[0], 0) / handPx.length, hy = handPx.reduce((s, p) => s + p[1], 0) / handPx.length;
    let best = -1;
    for (const [x, y] of armPx.length ? armPx : handPx) { const d = (x - hx) ** 2 + (y - hy) ** 2; if (d > best) { best = d; sx = x; sy = y; } }
  } else if (armPx.length) [sx, sy] = armPx[0];
  const sleeve = new Uint8Array(W * H), metal = new Uint8Array(W * H);
  for (const [x, y] of armPx) if (inner[at(x, y)]) sleeve[at(x, y)] = 1;
  const innerHand = handPx.filter(([x, y]) => inner[at(x, y)]);
  for (const [x, y] of innerHand) metal[at(x, y)] = 1;
  for (const [x, y] of armPx) if (sleeve[at(x, y)]) c[at(x, y)] = light(c, sleeve, x, y, upper);
  if (innerHand.length) {
    const ds = innerHand.map(([x, y]) => Math.hypot(x - sx, y - sy)), d0 = Math.min(...ds), d1 = Math.max(...ds);
    innerHand.forEach(([x, y], i) => {
      const t = d1 > d0 ? (ds[i] - d0) / (d1 - d0) : 1;
      const band = bands.find((b) => t < b[0]) || bands[bands.length - 1];
      c[at(x, y)] = typeof band[1] === "string" ? band[1] : light(c, metal, x, y, band[1]);
    });
  }
  return c;
}
// A leg frame: its outline plus the line the copper greaves draw between the two legs, the
// inner pixels, the frame's box, and each leg's inner pixels as a separate list.
function legBase(m, copperLum) {
  const c = canvas(), inner = new Uint8Array(W * H);
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    if (!has(m, x, y)) continue;
    const i = at(x, y);
    if (edge(m, x, y) || (copperLum[i] >= 0 && copperLum[i] < 56)) c[i] = "o"; else inner[i] = 1;
  }
  const legs = [], seen = new Set();
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    const i = at(x, y);
    if (!inner[i] || seen.has(i)) continue;
    const comp = [], stack = [[x, y]];
    seen.add(i);
    while (stack.length) {
      const [px, py] = stack.pop();
      comp.push([px, py]);
      for (const [nx, ny] of [[px + 1, py], [px - 1, py], [px, py + 1], [px, py - 1]]) {
        const j = at(nx, ny);
        if (j >= 0 && inner[j] && !seen.has(j)) { seen.add(j); stack.push([nx, ny]); }
      }
    }
    legs.push(comp);
  }
  return { c, inner, box: box(m), legs };
}

// A key or [lit, body, shade] tones, resolved for one pixel of a region.
const tone = (t, c, region, x, y) => (typeof t === "string" ? t : light(c, region, x, y, t));
const frontOf = (pts) => (pts.length ? pts.reduce((a, p) => (p[0] > a[0] ? p : a)) : null);
const backOf = (pts) => (pts.length ? pts.reduce((a, p) => (p[0] < a[0] ? p : a)) : null);

// Greaves as a list of choices instead of a painter (the sets after Soulstone and Animite):
//   shin, boot, thigh      tones (a key or [lit, body, shade]); boot covers the last `bootRows`
//                          rows (default 2), thigh the first `thighRows` (default 1)
//   knee, toe, heel        a key on each leg's front pixel of its knee row / front and back of
//                          its last row; kneeRow "top" (row 1 of the leg, default) or "mid"
//   shinLine               a key down the front of each shin, from under the knee to the boot
//   stripes                { every, at, key }: wrapped bands across the shin
//   spur                   a key on the heel corner of the back foot (on the boot's edge: one pixel
//                          outside it read as a stray dot, 2026-12-16)
//   extra(c, info)         anything else, on the finished frame
function greaves(m, copperLum, o) {
  const { c, inner, box: b, legs: each } = legBase(m, copperLum);
  const bootRows = o.bootRows ?? 2, thighRows = o.thighRows ?? 1, bootFrom = b.y1 - bootRows + 1;
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    const i = at(x, y);
    if (!inner[i]) continue;
    let t = o.shin;
    if (o.boot && y >= bootFrom) t = o.boot;
    else if (o.thigh && y < b.y0 + thighRows) t = o.thigh;
    else if (o.stripes && (y - b.y0) % o.stripes.every === (o.stripes.at ?? 1)) t = o.stripes.key;
    c[i] = tone(t, c, inner, x, y);
  }
  for (const leg of each) {
    const top = Math.min(...leg.map((p) => p[1])), bottom = Math.max(...leg.map((p) => p[1]));
    const row = (yy) => leg.filter((p) => p[1] === yy);
    if (o.toe) { const p = frontOf(row(bottom)); if (p) c[at(p[0], p[1])] = o.toe; }
    if (o.heel) { const p = backOf(row(bottom)); if (p) c[at(p[0], p[1])] = o.heel; }
    if (bottom - top < 2) continue;
    const kneeY = o.kneeRow === "mid" ? top + Math.floor((bottom - top) / 2) : top + 1;
    if (o.knee) { const p = frontOf(row(kneeY)); if (p) c[at(p[0], p[1])] = o.knee; }
    if (o.shinLine) for (let yy = kneeY + 1; yy < Math.min(bottom, bootFrom); yy++) { const p = frontOf(row(yy)); if (p) c[at(p[0], p[1])] = o.shinLine; }
  }
  if (o.spur) { let lx = W; for (let x = 0; x < W; x++) if (has(m, x, b.y1)) { lx = x; break; } if (lx < W) c[at(lx, b.y1)] = o.spur; }
  if (o.extra) o.extra(c, { inner, box: b, legs: each, bootFrom });
  return c;
}

// A robe's skirt: every row of the legs filled from its leftmost to its rightmost pixel, so it
// covers both legs; the last row stays the feet.
//   cloth, hem, waist, feet   tones; hem covers `hemRows` rows above the feet (default 1)
//   centre                    a key down the front opening (column `centreX`, default 10)
//   extra(c, info)            anything else
function robeLegs(m, copperLum, o) {
  const b = box(m), sk = new Uint8Array(W * H), c = canvas(), inner = new Uint8Array(W * H);
  for (let y = b.y0; y < b.y1; y++) {
    let lo = W, hi = -1;
    for (let x = 0; x < W; x++) if (has(m, x, y)) { lo = Math.min(lo, x); hi = Math.max(hi, x); }
    for (let x = lo; x <= hi; x++) sk[at(x, y)] = 1;
  }
  for (let x = 0; x < W; x++) if (has(m, x, b.y1)) sk[at(x, b.y1)] = 1;
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) { if (!has(sk, x, y)) continue; if (edge(sk, x, y)) c[at(x, y)] = "o"; else inner[at(x, y)] = 1; }
  const hemRows = o.hemRows ?? 1;
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    if (!inner[at(x, y)]) continue;
    let t = o.cloth;
    if (y === b.y1 && o.feet) t = o.feet;
    else if (o.hem && y >= b.y1 - hemRows) t = o.hem;
    else if (o.waist && y === b.y0 + 1) t = o.waist;
    c[at(x, y)] = tone(t, c, inner, x, y);
  }
  if (o.centre) { const cx = o.centreX ?? 10; for (let y = b.y0 + 2; y < b.y1 - hemRows; y++) if (inner[at(cx, y)]) c[at(cx, y)] = o.centre; }
  if (o.extra) o.extra(c, { inner, skirt: sk, box: b });
  return c;
}

// A cape (the body's _Back sheet): it hangs off the back of the torso, widens to the hem and
// sways with the walk (gen_armor.ps1's DrawCape: the same rows, lean and sway table).
//   top, bottom, x0, x1, flare   its shape (defaults 13, 24, 2, 7, 2)
//   cloth, collar, hem, fold     tones / keys; fold is a key down column 4 (the fold of the cloth)
//   cut(x, y, t)                 true removes a pixel (a ragged hem); t = 0 at the collar .. 1
//   extra(c, info)               anything else
const SWAY = [0, -1, -1, 0, 0, 1, 1, 0, 0, -1, -1, 0, 0, 1];
function cape(f, o) {
  const top = o.top ?? 13, bottom = o.bottom ?? 24, x0 = o.x0 ?? 2, x1 = o.x1 ?? 7, flare = o.flare ?? 2, dy = bob(f);
  const sway = f === 5 ? -2 : f >= 6 ? SWAY[(f - 6) % 14] : 0;
  const m = new Uint8Array(W * H), lean = new Int8Array(H);
  for (let y = top; y <= bottom; y++) {
    const t = (y - top) / (bottom - top), l = Math.round(sway * t);
    lean[Math.min(H - 1, Math.max(0, y + dy))] = l;
    for (let x = x0 - Math.floor(t * flare) + l; x <= x1 + l; x++) if (at(x, y + dy) >= 0 && !(o.cut && o.cut(x - l, y, t))) m[at(x, y + dy)] = 1;
  }
  const c = canvas(), inner = new Uint8Array(W * H);
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) { if (!has(m, x, y)) continue; if (edge(m, x, y)) c[at(x, y)] = "o"; else inner[at(x, y)] = 1; }
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    if (!inner[at(x, y)]) continue;
    const yy = y - dy;
    let t = o.cloth;
    if (o.collar && yy <= top + 1) t = o.collar;
    else if (o.hem && yy >= bottom - (o.hemRows ?? 1)) t = o.hem;
    c[at(x, y)] = tone(t, c, inner, x, y);
    if (o.fold && x - lean[y] === 4 && yy > top + 1 && yy < bottom - 1) c[at(x, y)] = o.fold;
  }
  if (o.extra) o.extra(c, { inner, dy, lean, top, bottom });
  return c;
}

// Frame bob follows the player's own head: frames 7-9 and 14-16 sit one art pixel higher.
const bob = (f) => ((f >= 7 && f <= 9) || (f >= 14 && f <= 16) ? -1 : 0);

// ---- writing -----------------------------------------------------------------------------
const rgb = (c) => P.rgb(c[0] | 0, c[1] | 0, c[2] | 0);
function blit(buf, c, ox, oy, pal) {
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    const k = c[y * W + x];
    if (!k) continue;
    const col = pal[k];
    if (!col) throw new Error(`the palette has no colour '${k}'`);
    buf.rect(ox + x * 2, oy + y * 2, ox + x * 2 + 2, oy + y * 2 + 2, rgb(col));
  }
}
// the drawn part of a canvas, cut to its bounds and written at 2x (an icon)
function icon(c, pal) {
  const m = c.map((k) => (k ? 1 : 0)), b = box(m), buf = new P.Buf((b.x1 - b.x0 + 1) * 2, (b.y1 - b.y0 + 1) * 2);
  blit(buf, shift(c, -b.x0, -b.y0), 0, 0, pal);
  return buf;
}

// The cells of the composite body sheet the game reads, and who fills them.
const TORSO_CELLS = [[0, 0], [1, 0], [0, 2], [1, 2]];
const SHOULDER_CELLS = [[0, 1], [0, 3]];
const BACK_SHOULDER_CELLS = [[1, 1], [1, 3]];   // drawn first of all, behind the back arm (PlayerDrawLayers, 1.4.4.9)
const ARM_CELLS = [];
for (let r = 0; r < 4; r++) for (let col = 2; col <= 8; col++) ARM_CELLS.push([col, r]);

// The greaves icon: a worn frame shows one leg in front of the other (a strip), so the icon is
// the set's own leg painter run on two standing greaves side by side, toes forward.
const PAIR = (() => {
  const m = new Uint8Array(W * H);
  // each greave, facing right: a knee cop jutting forward, the shin, a boot with heel and toe
  const span = [[1, 4], [1, 5], [1, 5], [1, 4], [1, 4], [1, 4], [1, 4], [1, 4], [0, 5], [0, 5]];
  for (let y = 0; y < span.length; y++) for (const x0 of [0, 7]) for (let x = x0 + span[y][0]; x <= x0 + span[y][1]; x++) m[y * W + x] = 1;
  return m;
})();
// A robe's leggings icon: the skirt flaring to the hem, the feet under it (a set with robe: true).
const ROBE = (() => {
  const m = new Uint8Array(W * H);
  const span = [[5, 10], [5, 10], [4, 11], [4, 11], [3, 12], [3, 12], [2, 13], [2, 13], [2, 13], [2, 13]];   // a waist, then the flare
  for (let y = 0; y < span.length; y++) for (let x = span[y][0]; x <= span[y][1]; x++) m[y * W + x] = 1;
  for (const x of [4, 5, 6, 10, 11, 12]) m[span.length * W + x] = 1;
  return m;
})();
const NO_LUM = new Float32Array(W * H).fill(-1);

// Builds the three sheets and three icons of one set. The set draws; this places.
function build(set) {
  const head = new P.Buf(40, 1120), body = new P.Buf(360, 224), legs = new P.Buf(40, 1120);
  const frames = { head: [], legs: [], cells: {} };
  for (let f = 0; f < 20; f++) {
    const h = shift(set.helm(), 0, bob(f));
    frames.head.push(h);
    blit(head, h, 0, f * 56, set.palette);
  }
  for (const [cx, cy] of TORSO_CELLS) {
    const c = set.torso(mask("Armor_1", cx * 40, cy * 56), [cx, cy]);
    frames.cells[`${cx},${cy}`] = c;
    blit(body, c, cx * 40, cy * 56, set.palette);
  }
  for (const [cx, cy] of SHOULDER_CELLS) {
    const c = set.shoulder([cx, cy]);
    frames.cells[`${cx},${cy}`] = c;
    blit(body, c, cx * 40, cy * 56, set.palette);
  }
  if (set.backShoulder) for (const [cx, cy] of BACK_SHOULDER_CELLS) {
    const c = set.backShoulder([cx, cy]);
    frames.cells[`${cx},${cy}`] = c;
    blit(body, c, cx * 40, cy * 56, set.palette);
  }
  for (const [cx, cy] of ARM_CELLS) {
    const arm = mask("Player_0_7", cx * 40, cy * 56), hand = mask("Player_0_9", cx * 40, cy * 56);
    const c = count(union(arm, hand)) ? set.arm(arm, hand, [cx, cy]) : canvas();
    frames.cells[`${cx},${cy}`] = c;
    blit(body, c, cx * 40, cy * 56, set.palette);
  }
  for (let f = 0; f < 20; f++) {
    const m = union(mask("Player_0_10", 0, f * 56), mask("Armor_Legs_1", 0, f * 56));
    const c = set.legs(m, lum("Armor_Legs_1", 0, f * 56), f);
    frames.legs.push(c);
    blit(legs, c, 0, f * 56, set.palette);
  }
  // a cape, when the set wears one: the body's _Back sheet, 20 frames like the legs
  let back = null;
  if (set.cape) {
    back = new P.Buf(40, 1120);
    frames.cape = [];
    for (let f = 0; f < 20; f++) {
      const c = set.cape(f);
      frames.cape.push(c);
      blit(back, c, 0, f * 56, set.palette);
    }
  }
  // THE GLOW (2026-12-16): the keys a set calls light (`glow: "RQ"`: visors, eyes, seams, runes,
  // crystals; never gold or polished metal) written alone on sheets laid out like the piece's
  // own. EterniaArmor draws each over its piece at full brightness, in every layer the game draws
  // the piece in, so the light keeps shining in the dark. A sheet with nothing lit is left out.
  const glow = {};
  if (set.glow) {
    // a key of two letters is a material's tone (armor-forge.js): "g4" shines with "g", its outline "g0" does not
    const shines = (k) => k && set.glow.includes(k[0]) && k[1] !== "0";
    const lit = (c) => c.map((k) => (shines(k) ? k : ""));
    const any = (cs) => cs.some((c) => c.some(shines));
    const sheetOf = (cs, w) => { const b = new P.Buf(w, 1120); cs.forEach((c, f) => blit(b, lit(c), 0, f * 56, set.palette)); return b; };
    if (any(frames.head)) glow.head = sheetOf(frames.head, 40);
    if (any(frames.legs)) glow.legs = sheetOf(frames.legs, 40);
    if (frames.cape && any(frames.cape)) glow.back = sheetOf(frames.cape, 40);
    const cells = Object.entries(frames.cells);
    if (any(cells.map(([, c]) => c))) {
      glow.body = new P.Buf(360, 224);
      for (const [key, c] of cells) { const [cx, cy] = key.split(",").map(Number); blit(glow.body, lit(c), cx * 40, cy * 56, set.palette); }
    }
  }
  // icons: the pieces as worn in frame 0 (the chest with its back arm, front arm and shoulder)
  const chestWorn = over(frames.cells["1,1"] || canvas(), frames.cells["8,0"], frames.cells["0,0"], frames.cells["2,0"], frames.cells["0,1"]);
  return {
    head, body, legs, back, frames, glow,
    icons: { head: icon(frames.head[0], set.palette), body: icon(chestWorn, set.palette), legs: icon(set.legs(set.robe ? ROBE : PAIR, NO_LUM, -1), set.palette) },
  };
}

module.exports = { P, W, H, VANILLA, ensureVanilla, sheet, mask, lum, pixels, at, has, union, count, box, edge, canvas, rows, art, ramp, ink, hexRgb, shift, over, light, tone, stampTorso, limb, legBase, greaves, robeLegs, cape, bob, rgb, blit, icon, build, TORSO_CELLS, SHOULDER_CELLS, ARM_CELLS };
