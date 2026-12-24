"use strict";
// tools/gen_eternal.js -- the Eternal (the mod's town NPC), drawn with codixel (D-067's kit).
//
//   Content/NPCs/EternalNPC.png       40x1400: 25 frames of 40x56, the 1.4 town-NPC layout
//   Content/NPCs/EternalNPC_Head.png  32x28: the map / minimap / housing icon
//
//   node tools/gen_eternal.js                 writes both into Content/NPCs
//   node tools/gen_eternal.js --out <dir>     writes them (and a preview) into <dir> instead, to
//                                             show the owner before it enters the game
//
// Frame roles, the 1.4 layout for a 25-frame town NPC (ExtraFramesCount 9, AttackFrameCount 4):
//     0 standing, 1 falling, 2-15 walking (14), 16 sitting, 17-20 talking, 21-24 attacking
//     (wind-up, wind-up, throw, release). Vanilla NPC sheets face LEFT: the front is the low x.
//
// WHAT THE ETERNAL IS (owner, 2026-12-05; docs/DECISIONES.md D-050): a being WITHOUT FORM that
// makes you wonder, in ITS OWN fourteen colours ($pal of the old gen_eternal.ps1, the same here in
// C) and no others. No body: no shoulders, arms, hands, waist, legs or feet. It floats. The one
// bright thing is the soul in its lantern.
//
// This drawing (2026-12-20, the owner: "cambiarle el diseño del sprite ya que tienes mejores
// skills"; of three concepts the owner chose B, "el manto vacío"):
//   - THE SHROUD HANGS OPEN ON NOTHING. A cowl whose peak folds back into a drooping tip, a brim
//     over the void, and below it the cloth hangs open down its whole front: the void runs from
//     the face to the hem, and nothing is inside. Its two calm lights sit in the top of it.
//   - The light comes from the front (the lantern) and the top: the front and the lapel right of
//     the opening catch it, the back falls to shadow, folds run down the back half.
//   - The hem tears into tongues that give out as smoke; the smoke thins and curls back and never
//     reaches the ground line (art row 26): it floats.
//   - The lantern hangs from a tendril of shadow out of the cloth's front edge -- not an arm.
//   - Every tone is a palette key (shade() picks from LADDER); nothing outside C is ever written.
// What it fixed of the 2026-12-05 drawing (D-030): a round blob of one dark purple that read as a
// generic ghost; a face of two specks; a 1-pixel stick to the lantern; smoke ending in dots that
// looked like dirt; an icon that was a ball with two dots.
//
// The earlier drawing lives in tools/gen_eternal.ps1 (kept until the owner says it can go).
const fs = require("fs");
const path = require("path");
const P = require("./codixel/pixel.js");

const repo = path.dirname(__dirname);
const argOut = process.argv.indexOf("--out");
const outDir = argOut > 0 ? path.resolve(process.argv[argOut + 1]) : path.join(repo, "Content", "NPCs");

const hex = (h) => [parseInt(h.slice(0, 2), 16), parseInt(h.slice(2, 4), 16), parseInt(h.slice(4, 6), 16)];
const C = {
  O: hex("0A0812"), S: hex("1C1630"), K: hex("2E2648"), M: hex("4A3E68"), H: hex("6E6090"), W: hex("9C90B8"),   // the shroud, darkest to lightest
  B0: hex("463C26"), B: hex("6A5A3A"), B1: hex("8E7C56"),                                                     // worn leather: the lantern's loop
  A0: hex("8C7CC8"), A: hex("C8B8FF"), A1: hex("E8E0FF"), L: hex("FFFFFF"),                                   // the soul-light, and its eyes
  F: hex("120E20"),                                                                                           // the void
};
const LADDER = ["O", "S", "K", "M", "H", "W"];
const W = 20, H = 28;

// ---- a label grid: each cell a palette key, or "" ------------------------------------------
const grid = (w = W, h = H) => Array.from({ length: h }, () => Array(w).fill(""));
function inside(pts, x, y) {
  let c = false;
  for (let i = 0, j = pts.length - 1; i < pts.length; j = i++) {
    const [xi, yi] = pts[i], [xj, yj] = pts[j];
    if ((yi > y) !== (yj > y) && x < ((xj - xi) * (y - yi)) / (yj - yi) + xi) c = !c;
  }
  return c;
}
function polyMask(pts, w = W, h = H) { const m = grid(w, h); for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) if (inside(pts, x + 0.5, y + 0.5)) m[y][x] = 1; return m; }
const ell = (cx, cy, rx, ry, x, y) => ((x + 0.5 - cx) / rx) ** 2 + ((y + 0.5 - cy) / ry) ** 2;
const on = (m, x, y) => y >= 0 && y < m.length && x >= 0 && x < m[0].length && m[y][x];
const put = (g, x, y, k) => { if (y >= 0 && y < g.length && x >= 0 && x < g[0].length) g[y][x] = k; };

// The shroud's tone: light from the front (the lantern) and the top, the back in shadow, an
// outline of the darkest key all round.
function shade(g, m, o) {
  for (let y = 0; y < m.length; y++) for (let x = 0; x < m[0].length; x++) {
    if (!m[y][x]) continue;
    if (!on(m, x - 1, y) || !on(m, x + 1, y) || !on(m, x, y - 1) || !on(m, x, y + 1)) { g[y][x] = "O"; continue; }
    let lf = 1; while (on(m, x - lf, y)) lf++;
    let rt = 1; while (on(m, x + rt, y)) rt++;
    let up = 1; while (on(m, x, y - up)) up++;
    const u = (lf - 0.5) / (lf + rt - 1);                  // 0 at the front, 1 at the back
    let v = o.base + o.front * (1 - u) * (1 - u) - o.back * u * u;
    if (up <= 1) v += o.rimTop; else if (up <= 2) v += o.rimTop * 0.45;
    if (o.lantern) { const d = Math.hypot(x + 0.5 - o.lantern[0], y + 0.5 - o.lantern[1]); v += 1.8 * Math.max(0, 1 - d / o.glow); }
    if (o.fold) v += o.fold(x, y);
    g[y][x] = LADDER[Math.max(1, Math.min(5, Math.round(v)))];
  }
}
// The brim over the void: per column, the first cloth pixel above it is W, the next H.
function brim(g, m, isVoid) {
  for (let x = 0; x < m[0].length; x++) {
    let top = -1; for (let y = 0; y < m.length; y++) if (isVoid(x, y)) { top = y; break; }
    if (top < 1) continue;
    if (m[top - 1][x] && g[top - 1][x] !== "O") g[top - 1][x] = "W";
    if (top >= 2 && m[top - 2][x] && g[top - 2][x] !== "O") g[top - 2][x] = "H";
  }
}
// Smoke under the hem: a column that thins and curls (drift + = back), by noise moving with the
// phase; K at its heart, S at its edge, and no loose specks (they read as dirt). It stops above row 27.
function smoke(g, o) {
  for (let y = o.y0; y <= 26; y++) {
    const t = (y - o.y0) / (o.y1 - o.y0);
    if (t > 1.1) break;
    const cx = o.x0 + o.drift * t * t;
    const half = o.w0 * (1 - t) + 0.5;
    for (let x = 0; x < W; x++) {
      if (g[y][x]) continue;
      const n = P.fbm(x * 0.55 + o.ph * 0.5, y * 0.55 - o.ph * 0.7, 3, 7);
      const d = Math.abs(x + 0.5 - o.x0 - (cx - o.x0)) / half;
      const dens = 1 - d + (n - 0.5) * 0.9 - t * 0.35;
      if (dens > 0.45) g[y][x] = dens > 0.75 && t < 0.6 ? "K" : "S";
    }
  }
}
// The lantern: a worn leather loop, a dark cage, the soul white at its heart.
function lantern(g, lx, ly, pulse) {
  put(g, lx, ly - 4, "B"); put(g, lx, ly - 3, "B1");
  for (let x = lx - 1; x <= lx + 1; x++) put(g, x, ly - 2, "O");
  put(g, lx, ly - 2, "K");
  for (let y = ly - 1; y <= ly + 2; y++) { put(g, lx - 2, y, "K"); put(g, lx + 2, y, "K"); for (let x = lx - 1; x <= lx + 1; x++) put(g, x, y, "A"); }
  put(g, lx - 2, ly - 1, "O"); put(g, lx + 2, ly - 1, "O"); put(g, lx - 2, ly + 2, "O"); put(g, lx + 2, ly + 2, "O");
  put(g, lx, ly, "L"); put(g, lx, ly + 1, "A1"); put(g, lx - 1, ly, "A1");
  put(g, lx + 1, ly + 2, "A0"); put(g, lx - 1, ly + 2, "A0");
  if (pulse) { put(g, lx + 1, ly, "A1"); put(g, lx - 1, ly + 1, "A1"); }   // the soul breathes
  for (let x = lx - 1; x <= lx + 1; x++) put(g, x, ly + 3, "O");
}
// A tendril of shadow: a curve, two keys wide where it leaves the cloth and one at the loop.
function tendril(g, m, a, b, c, near) {
  for (let i = 0; i <= 48; i++) {
    const t = i / 48;
    const x = (1 - t) * (1 - t) * a[0] + 2 * (1 - t) * t * b[0] + t * t * c[0];
    const y = (1 - t) * (1 - t) * a[1] + 2 * (1 - t) * t * b[1] + t * t * c[1];
    const xi = Math.floor(x), yi = Math.floor(y);
    if (yi < 0 || yi >= H || xi < 0 || xi >= W || (m[yi] && m[yi][xi])) continue;
    g[yi][xi] = Math.hypot(x - near[0], y - near[1]) < 4 ? "M" : "K";
    if (t < 0.35 && yi + 1 < H && !(m[yi + 1] && m[yi + 1][xi]) && !g[yi + 1][xi]) g[yi + 1][xi] = "S";
  }
}

// ---- the shroud of design B --------------------------------------------------------------
// The cowl: a peak that folds back into a drooping tip, a brim over the void; then the open
// shroud, its hem torn into tongues. (x, y) on the art grid of one frame.
const SHROUD = [[4.0, 7.4], [4.4, 5.0], [5.8, 3.0], [7.8, 1.6], [10.2, 0.7], [12.8, 0.5], [15.0, 1.0], [16.8, 2.0], [18.2, 3.6], [18.0, 4.6],
  [17.0, 4.0], [15.9, 4.4], [15.7, 6.0], [16.0, 8.4], [16.8, 12], [17.8, 15.6], [18.6, 19], [17.4, 21], [16, 19.6], [14.8, 22.6], [13.2, 20.4],
  [11.8, 23], [10.4, 20.6], [9, 22.6], [7.6, 20.4], [6.2, 21.6], [5, 18.4], [4.8, 14.6], [5.2, 11.2], [4.2, 9.8]];
// The opening: from the face down to the hem, narrowing; nothing inside.
const OPENING = [[5.0, 6.0], [9.8, 5.4], [10.4, 9.4], [10.6, 13], [10.2, 17], [9.6, 21.4], [8.2, 21.4], [7.6, 17], [7.2, 13], [6.4, 10.6], [5.0, 9.0]];

// Moves a point of the shroud for a pose: the cowl leans, the cloth below ripples and drifts back.
function bend(p, [x, y]) {
  const k = Math.max(0, (18 - y) / 16);                // the lean moves the cowl most
  const body = Math.max(0, (y - 10) / 10);             // the ripple and the drift move the cloth most
  let nx = x + p.lean * k + p.trail * body * body + p.ripple * body * Math.sin(0.9 * y + p.ph);
  let ny = y + p.dy;
  if (y > 19) ny += p.hemLift + 0.45 * Math.sin(1.3 * x + p.ph);   // the tongues of the hem stir
  return [nx, ny];
}

function drawFrame(p) {
  const g = grid();
  const m = polyMask(SHROUD.map((q) => bend(p, q)));
  const lc = [p.lx + 0.5, p.ly + 0.5];
  shade(g, m, { base: 2.9, front: 1.4, back: 1.5, rimTop: 1.6, lantern: lc, glow: 6.5,
    fold: (x, y) => (y > 12 + p.dy && x === 14 + Math.round(p.trail) ? -0.8 : 0) + (y > 12 + p.dy && x === 13 + Math.round(p.trail) ? 0.4 : 0) });
  // the void: the face and the open front
  const vx = 7.3 + p.lean * 0.6, vy = 8.1 + p.dy;
  const open = polyMask(OPENING.map((q) => bend(p, q)));
  const isVoid = (x, y) => m[y][x] && (ell(vx, vy, 2.6, 2.9, x, y) <= 1 || open[y][x]);
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) if (isVoid(x, y)) g[y][x] = "F";
  // the lapels: the cloth right of the opening lit, left of it in shadow
  for (let y = 9 + p.dy; y < Math.min(H, 23 + p.dy); y++) for (let x = 1; x < W - 1; x++) {
    if (g[y][x] !== "F") continue;
    if (m[y][x + 1] && g[y][x + 1] !== "F" && g[y][x + 1] !== "O") g[y][x + 1] = y - p.dy < 14 ? "W" : "H";
    if (m[y][x - 1] && g[y][x - 1] !== "F" && g[y][x - 1] !== "O") g[y][x - 1] = "S";
  }
  brim(g, m, (x, y) => m[y][x] && ell(vx, vy, 2.6, 2.9, x, y) <= 1);
  // its two calm lights
  const ex = Math.round(vx - 1.3), ey = Math.floor(vy);
  const eye = p.blink ? "S" : "A";
  put(g, ex, ey, eye); put(g, ex + 2, ey, eye);
  // smoke under the hem
  // (it starts where the hem ends, lifted or not, so it never floats free of the cloth)
  smoke(g, { y0: 21 + p.dy + Math.round(p.hemLift), y1: p.smokeEnd, x0: 12.5 + p.trail, w0: 5.4, drift: p.smokeDrift, ph: p.ph });
  // the tendril and the lantern
  tendril(g, m, [p.tx, p.ty + p.dy], [p.cx, p.cy + p.dy], [p.lx + 0.5, p.ly - 3.5], lc);
  lantern(g, p.lx, p.ly, p.pulse);
  // a mote of soul rising from the lantern, before the void (not by the ground: a speck there reads as dirt)
  if (p.moteT >= 0) { const v = p.moteT % 12; if (v < 10) { const x = p.lx - 1 + ((v >> 2) & 1), y = p.ly - 7 - (v >> 1); if (y >= 0 && !g[y][x]) g[y][x] = "A0"; } }
  if (p.orb) { put(g, 0, 12, "L"); put(g, 1, 12, "A1"); put(g, 0, 11, "A"); put(g, 0, 13, "A0"); put(g, 2, 12, "A0"); }   // the light let go
  return g;
}

function pose(f) {
  const p = { dy: 0, ph: 0.6, lean: 0, trail: 0, ripple: 0.45, hemLift: 0, lx: 3, ly: 16, tx: 4.8, ty: 13, cx: 2.2, cy: 10.6,
    smokeEnd: 26, smokeDrift: 3.5, blink: false, pulse: false, orb: false, moteT: 3 };
  if (f === 1) {                                          // falling: the hem and the smoke stream up behind
    Object.assign(p, { ph: 2.0, lean: 0.4, trail: 0.8, hemLift: -1.2, ly: 14, ty: 12, cy: 9.6, smokeEnd: 24, smokeDrift: 5.5, moteT: -1 });
  } else if (f >= 2 && f <= 15) {                         // gliding: one slow cycle over 14 frames
    const ph = ((f - 2) / 14) * 2 * Math.PI;
    const sw = ph - 1.2;                                  // the lantern swings a beat behind
    Object.assign(p, { ph, dy: Math.sin(ph) > 0.3 ? -1 : 0, lean: -0.5, trail: 0.4, smokeDrift: 4.2 + 0.8 * Math.sin(ph),
      lx: 3 + Math.round(Math.sin(sw) * 0.7), ly: 16 + Math.round(Math.cos(sw) * 0.6), moteT: f - 2 });
  } else if (f === 16) {                                  // seated: it settles, the smoke curls forward over the seat
    Object.assign(p, { dy: 1, hemLift: -0.6, ly: 15, ty: 12.6, smokeEnd: 25, smokeDrift: -1.5, moteT: 6 });
  } else if (f >= 17 && f <= 20) {                        // talking: the light breathes; one blink
    Object.assign(p, { ph: 0.6 + (f - 17) * 0.5, pulse: f % 2 === 1, blink: f === 19, moteT: 3 + (f - 17) * 2 });
  } else if (f === 21) {                                  // drawing the light in
    Object.assign(p, { lean: 0.5, lx: 5, ly: 15, tx: 5.4, ty: 12.4, cx: 3.8, cy: 10.4, moteT: -1 });
  } else if (f === 22) {                                  // up, out of its back -- it has no side it must reach from
    Object.assign(p, { lean: 0.9, lx: 16, ly: 6, tx: 16.2, ty: 11.2, cx: 19, cy: 7.4, moteT: -1 });
  } else if (f === 23) {                                  // the throw
    Object.assign(p, { lean: -1.2, trail: 1.0, lx: 2, ly: 12, tx: 5.0, ty: 11.6, cx: 2.6, cy: 7.6, smokeDrift: 5, moteT: -1 });
  } else if (f === 24) {                                  // the release
    Object.assign(p, { lean: -0.5, trail: 0.4, lx: 3, ly: 15, orb: true, moteT: -1 });
  }
  return p;
}

// ---- the icon: the cowl, the void and its two lights, the top of the open front ----------
function drawIcon() {
  const p = pose(0);
  const g = drawFrame(Object.assign({}, p, { lx: -10, ly: -10, tx: -10, ty: -10, cx: -10, cy: -10, moteT: -1 }));
  const ic = grid(16, 14);
  for (let y = 0; y < 14; y++) for (let x = 0; x < 16; x++) ic[y][x] = g[y][x + 3] || "";
  // round the cut at the bottom (cut flat it read as a box), then close it with the outline,
  // so it ends as a hood, not a slice
  for (let y = 10; y < 14; y++) for (let x = 0; x < 16; x++) if (Math.abs(x + 0.5 - 8.5) > 7.6 - 0.42 * (y - 9) * (y - 9)) ic[y][x] = "";
  const filled = (x, y) => y >= 0 && y < 14 && x >= 0 && x < 16 && ic[y][x];
  for (let y = 0; y < 14; y++) for (let x = 0; x < 16; x++) if (ic[y][x] && (y === 13 || !filled(x - 1, y) || !filled(x + 1, y) || !filled(x, y + 1))) ic[y][x] = "O";
  return ic;
}

function toBuf(g) {
  const h = g.length, w = g[0].length, b = new P.Buf(w, h);
  for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
    const k = g[y][x];
    if (!k) continue;
    if (!C[k]) throw new Error("not a palette key: " + k);
    b.px[y * w + x] = P.col(C[k]);
  }
  return b;
}

// ---- write -----------------------------------------------------------------------------
fs.mkdirSync(outDir, { recursive: true });
const frames = [];
for (let f = 0; f < 25; f++) frames.push(toBuf(drawFrame(pose(f))));
const sheet = new P.Buf(W * 2, H * 2 * 25);
frames.forEach((b, f) => sheet.sprite(b.scaled(2), 0, f * H * 2));
P.save(sheet, path.join(outDir, "EternalNPC.png"));
const icon = toBuf(drawIcon()).scaled(2);
P.save(icon, path.join(outDir, "EternalNPC_Head.png"));

// The colours written: never more than its fourteen.
const used = new Set();
for (const c of sheet.px) if (c >>> 24) used.add(c);
for (const c of icon.px) if (c >>> 24) used.add(c);
const allowed = new Set(Object.values(C).map((c) => P.col(c)));
for (const c of used) if (!allowed.has(c)) throw new Error("a colour outside the Eternal's palette");

// ---- preview: idle, fall, four glide frames, sit, talk, blink, the throw, at 4x, and the icon
const show = [0, 1, 2, 5, 9, 12, 16, 17, 19, 21, 22, 23, 24];
const Z = 4, cw = W * 2 * Z + 16;
const prev = new P.Buf(cw * show.length + 40 * Z, H * 2 * Z + 16);
for (let y = 0; y < prev.h; y++) for (let x = 0; x < prev.w; x++) prev.px[y * prev.w + x] = P.col(P.mix([70, 110, 150], [44, 70, 60], y / prev.h));
show.forEach((f, i) => prev.sprite(frames[f].scaled(2 * Z), i * cw + 8, 8));
prev.sprite(icon.scaled(Z), show.length * cw + 8, 8);
P.save(prev, path.join(argOut > 0 ? outDir : (process.env.TEMP || "."), "eternal_preview.png"));
console.log(`Eternal -> ${outDir} (25 frames at 2x, icon ${icon.w}x${icon.h}, ${used.size} colours of ${allowed.size})`);
