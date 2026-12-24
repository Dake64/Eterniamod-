// THE WHIPS redrawn (D-069, 2026-12-17): the Summoner's fifteen whips and the three promotion whips --
// each its own object: its own coil (a ring, a double coil, an S, a tall oval, an angular loop, a
// spiral of beads...), its own lash (rope, braid, sinew, chain, plates, hide, cable, energy, vine), its
// own grip and its own tip, with the life WeaponAnimationSystem names. (The Thorn Lash is the D-069
// sample's: ThornLash.js.) Only the ITEM is drawn here; each lash projectile keeps its own sheet
// (tools/gen_whips.ps1, D-065), and these icons wear that lash's colours.
//   The icon: a 20x20 art frame, the grip on the diagonal bottom-left (pommel at the corner), the lash
// coiled above it, its tip loose at the top right. The lash is a tube drawn along a spline, lit from
// the top-left, so a loop's near side and far side shade as a cord does.
"use strict";
const K = require("../weapon-kit.js");
const { P4 } = require("../weapon-ranged.js");

const N = 20, G = [6.5, 13.5], POMMEL = [1.6, 18.4];
const sprites = [];

// ---- colour: a material's four tones from one colour, highlights warm and shadows cool -------------
const h2 = (h) => [0, 2, 4].map((i) => parseInt(h.slice(i, i + 2), 16));
const toH = (c) => c.map((v) => Math.max(0, Math.min(255, Math.round(v))).toString(16).padStart(2, "0")).join("").toUpperCase();
const mixH = (a, b, t) => { const x = h2(a), y = h2(b); return toH(x.map((v, i) => v + (y[i] - v) * t)); };
const ramp = (k, base, warm = "FFF2D8", cool = "0E1428") => P4(k, mixH(base, cool, 0.62), mixH(base, cool, 0.3), base, mixH(base, warm, 0.45));
const T = (m, lit) => m + (lit > 0.5 ? "4" : lit > -0.15 ? "3" : lit > -0.65 ? "2" : "1");

// ---- the path: Catmull-Rom through control points, walked by arc length --------------------------
function walk(cp, per = 28) {
  const pts = [];
  for (let i = 0; i < cp.length - 1; i++) {
    const p0 = cp[Math.max(0, i - 1)], p1 = cp[i], p2 = cp[i + 1], p3 = cp[Math.min(cp.length - 1, i + 2)];
    for (let k = 0; k < per; k++) {
      const t = k / per, t2 = t * t, t3 = t2 * t;
      const f = (a, b, c, d) => 0.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t2 + (3 * b - a - 3 * c + d) * t3);
      pts.push([f(p0[0], p1[0], p2[0], p3[0]), f(p0[1], p1[1], p2[1], p3[1])]);
    }
  }
  pts.push(cp[cp.length - 1]);
  let L = 0; const d = [0];
  for (let i = 1; i < pts.length; i++) { L += Math.hypot(pts[i][0] - pts[i - 1][0], pts[i][1] - pts[i - 1][1]); d.push(L); }
  return pts.map((p, i) => {
    const a = pts[Math.max(0, i - 1)], b = pts[Math.min(pts.length - 1, i + 1)];
    const tx = b[0] - a[0], ty = b[1] - a[1], l = Math.hypot(tx, ty) || 1;
    return { x: p[0], y: p[1], s: d[i] / L, len: d[i], L, nx: -ty / l, ny: tx / l };
  });
}
// A tube along a path: half-width w (a number or w(s)); mat(p, lit, k) gives each pixel's key -- lit
// is +1 on the side toward the light (top-left), -1 away; k the offset across.
function tube(g, path, w, mat) {
  for (const p of path) {
    const hw = typeof w === "function" ? w(p.s) : w;
    for (let k = -hw; k <= hw + 1e-6; k += 0.2) {
      const lit = hw > 0 ? (-(p.nx + p.ny) * k) / (Math.SQRT2 * hw) : 0;
      const key = mat(p, lit, k);
      if (key) K.put(g, Math.floor(p.x + p.nx * k), Math.floor(p.y + p.ny * k), key);
    }
  }
}
// The lash itself: a cord two pixels thick, so a loop keeps its hole (a whip icon is a cord, not a ring);
// its pattern still reads k in the units its mat was written in.
const THIN = 0.62;
function lash(g, path, w, mat) { tube(g, path, typeof w === "function" ? (s) => w(s) * THIN : w * THIN, (p, lit, k) => mat(p, lit, k / THIN)); }
const at = (path, s) => path[Math.min(path.length - 1, Math.max(0, Math.round(s * (path.length - 1))))];
const art = (g, x, y, rows, map = {}) => rows.forEach((r, j) => [...r].forEach((c, i) => { if (c !== ".") K.put(g, x + i, y + j, map[c] || c); }));
const circle = (cx, cy, rx, ry, a0, a1, n = 9) => Array.from({ length: n + 1 }, (_, i) => { const a = a0 + ((a1 - a0) * i) / n; return [cx + Math.cos(a) * rx, cy + Math.sin(a) * ry]; });
// the grip: pommel to ferrule on the diagonal, its own material by mat(p, lit); the ferrule a band
function grip(g, mat, w = 1.0) { tube(g, walk([POMMEL, G], 12), w, mat); }
const DEG = Math.PI / 180;
const whip = (o, palette, dark, glow, draw, bare = []) => sprites.push({ path: o.path, W: N, H: N, frames: o.frames, ticks: o.ticks, palette, dark, glow, bare, draw });

// ================================================================================================
// TRAINING WHIP -- the starter: a twisted rope on a plain wooden grip, a knot at its end; the knot's
// tail swings.
{ const pal = { ...ramp("r", "9070B8"), ...ramp("w", "8A6A48") };
  const path = walk([G, [9.5, 13], [12.5, 13.6], [14.6, 11], [14, 7.4], [11, 5.6], [8.2, 7.2], [8.6, 10.2], [11.4, 9.8], [14, 6.6], [16.2, 4]]);
  sprites.push({ path: "Content/Items/Weapons/Summoner/TrainingWhip", W: N, H: N, frames: 4, ticks: 9, palette: pal, dark: "1E1430", glow: [], draw: (f) => {
    const g = K.grid(N, N);
    lash(g, path, 1.05, (p, lit, k) => (K.mod(Math.floor(p.len * 1.1 + k * 1.4), 3) === 0 ? T("r", lit - 0.9) : T("r", lit)));   // the twist
    grip(g, (p, lit) => (K.mod(Math.floor(p.len * 1.4), 4) === 0 ? "w1" : T("w", lit)));
    art(g, 15, 2, ["rr", "rr"], { r: "r3" }); K.put(g, 15, 2, "r4");                        // the knot
    const sw = [0, 1, 0, -1][f];
    K.put(g, 17, 1 + (sw < 0 ? 0 : 0), "r2"); K.put(g, 18 + Math.max(0, sw), 0 + (sw < 0 ? 1 : 0), "r2"); K.put(g, 17, 4 + sw, "r2"); K.put(g, 17 + (sw > 0 ? 1 : 0), 5 + sw, "r1");   // its tails
    return g; } }); }

// LEATHER LASH -- braided leather coiled twice, the way a whip is hung; the popper at its end flicks
// open.
{ const pal = { ...ramp("l", "A85E2C"), ...ramp("h", "5A3018"), ...ramp("c", "C08048") };
  const path = walk([G, [9.4, 13.4], [13, 13.4], [15.4, 10.6], [14.6, 6.4], [10.6, 4.8], [7.4, 7.2], [7.8, 11], [11, 11.8], [13.4, 9.6], [12.6, 6.8], [15, 4.4], [17, 3]]);
  whip({ path: "Content/Items/Weapons/Summoner/LeatherLash", frames: 4, ticks: 8 }, pal, "1E0E06", [], (f) => {
    const g = K.grid(N, N);
    lash(g, path, (s) => 1.1 - s * 0.45, (p, lit, k) => (K.mod(Math.floor(p.len * 1.3) + (k > 0 ? 1 : 0), 2) ? T("l", lit) : T("l", lit - 0.7)));   // the braid
    grip(g, (p, lit) => (K.mod(Math.floor(p.len * 1.5), 3) === 0 ? T("c", lit) : T("h", lit)));   // the wrap
    const POP = [["c.", ".c"], ["c..", ".cc"], ["c.c", ".c.", "c.."], [".c", "c."]][f];
    art(g, 17, 1, POP, { c: "c3" });                                                        // the popper
    return g; }); }

// BLOODFANG WHIP -- raw sinew on a bone grip in an S, a fang at its end; a drop of blood falls off the
// fang, and the gem in the pommel beats.
{ const pal = { ...ramp("s", "B01830"), ...ramp("b", "E0D8C0"), d: "8A0A1A", R: "FF6070", r: "B02838" };
  const path = walk([G, [9.4, 11.4], [8.4, 8], [10.4, 5.4], [13.4, 6.4], [14.4, 9.6], [16.4, 8.4], [17, 5.4], [16.6, 3.2]]);
  whip({ path: "Content/Items/Weapons/Summoner/BloodfangWhip", frames: 4, ticks: 8 }, pal, "2A0610", ["R"], (f) => {
    const g = K.grid(N, N);
    lash(g, path, (s) => 1.3 - s * 0.55, (p, lit, k) => (K.mod(Math.floor(p.len * 0.7), 3) === 0 && Math.abs(k) < 0.5 ? "s4" : T("s", lit)));   // sinew, its veins
    grip(g, (p, lit) => (K.mod(Math.floor(p.len * 1.2), 3) === 0 ? "b1" : T("b", lit)));      // the knuckled bone
    K.put(g, 1, 18, f % 2 ? "R" : "r"); K.put(g, 2, 18, "b2");
    art(g, 16, 0, ["bb", ".b", ".b"], { b: "b4" }); K.put(g, 17, 3, "b3");                  // the fang
    const dy = [0, 1, 3, -1][f]; if (dy >= 0) K.put(g, 18, 3 + dy, "d");                    // the drop, falling
    return g; }); }

// MOLTEN LASH -- hellstone chain, link by link, thrown in a wide loop, a spike at its end; heat runs
// down the links.
{ const pal = { ...ramp("c", "6A3A2A"), ...ramp("m", "4A3A3A"), x: "140806", L: "FFD060", M: "FF8020" };
  const path = walk([G, ...circle(11.2, 9.2, 5.6, 4.2, 140 * DEG, 470 * DEG, 12), [16.6, 3.6]]);
  whip({ path: "Content/Items/Weapons/Summoner/MoltenLash", frames: 4, ticks: 7 }, pal, "1E0A06", ["L", "M"], (f) => {
    const g = K.grid(N, N);
    lash(g, path, 1.15, (p, lit, k) => {
      const i = Math.floor(p.len / 1.7), hot = K.mod(i - f * 3, 9);
      if (i % 2 === 0) return Math.abs(k) < 0.45 ? "x" : hot < 2 ? (hot ? "M" : "L") : T("c", lit);   // a link seen face on, its hole
      return Math.abs(k) < 0.6 ? (hot < 2 ? "M" : T("c", lit + 0.3)) : null;                        // a link edge on
    });
    grip(g, (p, lit) => (K.mod(Math.floor(p.len * 1.2), 3) === 0 ? "c3" : T("m", lit)));
    art(g, 16, 0, [".ss", "ss.", "s.."], { s: "m4" }); K.put(g, 17, 1, "M");                // the spike
    return g; }); }

// REVENITE LASH -- a green soul-metal cord in a tall oval, its red stones set along it, waking one by
// one.
{ const pal = { ...ramp("g", "2E6A44"), ...ramp("m", "3A4A40"), r: "6A1A1A", R: "E65050", Z: "FFB0A0" };
  const path = walk([G, ...circle(11.4, 9, 3.8, 5.8, 120 * DEG, 445 * DEG, 12), [16.4, 2.8]]);
  const STONES = [0.16, 0.34, 0.52, 0.7, 0.86];
  whip({ path: "Content/Items/Weapons/Summoner/ReveniteLash", frames: 4, ticks: 8 }, pal, "0C1410", ["R", "Z"], (f) => {
    const g = K.grid(N, N);
    lash(g, path, 0.95, (p, lit) => T("g", lit));
    grip(g, (p, lit) => (K.mod(Math.floor(p.len * 1.2), 3) === 0 ? "g3" : T("m", lit)));
    STONES.forEach((s, j) => { const p = at(path, s); K.put(g, Math.floor(p.x), Math.floor(p.y), f === 3 ? "Z" : j <= f * 2 ? "R" : "r"); });   // the stones waking
    art(g, 16, 0, [".m", "mm"], { m: "m4" }); K.put(g, 17, 0, "g4");
    return g; }); }

// NULLSTEEL LASH -- a void-dark cord of plates in an angular loop, a void blade at its end; a light
// runs down the plates.
{ const pal = { ...ramp("n", "4A3670"), ...ramp("m", "2A1E40"), V: "D090FF", v: "B060FF", Z: "F4E0FF" };
  const path = walk([G, [10.4, 14.2], [14.6, 12.6], [15.4, 8.4], [12.4, 5.2], [8.4, 6.4], [7.6, 10.2], [11.4, 10.4], [14.6, 6.2], [16.4, 3.6]], 22);
  whip({ path: "Content/Items/Weapons/Summoner/NullsteelLash", frames: 4, ticks: 7 }, pal, "0C0814", ["V", "v", "Z"], (f) => {
    const g = K.grid(N, N);
    lash(g, path, 1.15, (p, lit, k) => {
      const i = Math.floor(p.len / 2.1), fr = p.len / 2.1 - i;
      if (fr < 0.18) return Math.abs(k) < 0.4 ? "m1" : null;                               // the gap between plates
      return K.mod(i - f * 2, 8) === 0 && Math.abs(k) < 0.5 ? "v" : T("n", lit);
    });
    grip(g, (p, lit) => (K.mod(Math.floor(p.len * 1.3), 3) === 0 ? "v" : T("m", lit + 0.3)));
    art(g, 16, 0, ["..Z", ".VV", "VV.", "n.."]); if (f === 1) K.put(g, 18, 0, "Z"); else K.put(g, 18, 0, "V");   // the blade, glinting
    return g; }); }

// BEASTCALLER WHIP -- the first Hardmode tamer whip: leather with tufts of fur out of its ring, a bone
// grip with a green charm, three claws at its end; the tufts stir and the charm glows.
{ const pal = { ...ramp("l", "8A6A3A"), ...ramp("b", "E8E0C8"), ...ramp("u", "B49A70"), C: "7CD060", c: "3E8A30" };
  const path = walk([G, ...circle(11.6, 8.8, 4.8, 4.6, 150 * DEG, 470 * DEG, 12), [16.4, 3.2]]);
  whip({ path: "Content/Items/Weapons/Summoner/BeastcallerWhip", frames: 4, ticks: 9 }, pal, "22180A", ["C"], (f) => {
    const g = K.grid(N, N);
    lash(g, path, 1.0, (p, lit) => T("l", lit));
    for (let j = 0; j < 7; j++) { const p = at(path, 0.12 + j * 0.11), o = 1.8 + ((j + f) % 2) * 0.6; K.put(g, Math.floor(p.x - p.nx * o), Math.floor(p.y - p.ny * o), j % 2 ? "u4" : "u3"); }   // tufts, stirring
    grip(g, (p, lit) => (K.mod(Math.floor(p.len * 1.2), 3) === 0 ? "b1" : T("b", lit)));
    K.put(g, 4, 16, f < 2 ? "C" : "c");                                                     // the charm
    art(g, 16, 0, ["b.b", ".bb", "b.."], { b: "b4" }); K.put(g, 18, 2, "b3");               // three claws
    return g; }); }

// FERAL LASH -- hallowed and mighty: hide striped like a great cat's in a big ring, its tip curled in
// like a fern, a tooth at its end that glints.
{ const pal = { ...ramp("h", "D07828"), ...ramp("l", "6A3A1A"), x: "2A1006", t: "F8F0E0", Z: "FFFFFF" };
  const path = walk([G, ...circle(11.2, 9.6, 5.9, 5.4, 140 * DEG, 420 * DEG, 12), [15.6, 4.4], [17.4, 2.4], [18.4, 3.6], [17.4, 4.4], [16.8, 3.6]]);
  whip({ path: "Content/Items/Weapons/Summoner/FeralLash", frames: 4, ticks: 8 }, pal, "2E160A", ["Z"], (f) => {
    const g = K.grid(N, N);
    lash(g, path, (s) => 1.2 - s * 0.6, (p, lit, k) => (K.mod(Math.floor(p.len * 0.85), 3) === 0 && k > -0.6 ? "x" : T("h", lit)));   // the stripes
    grip(g, (p, lit) => (K.mod(Math.floor(p.len * 1.4), 3) === 0 ? "l1" : T("l", lit)));
    art(g, 18, 0, ["t", "t"]); K.put(g, 18, 0, f === 2 ? "Z" : "t");                        // the tooth
    return g; }); }

// SAVAGE LASH -- chlorophyte and bone: a lash of bone plates bound with green sinew, and a jaw at its
// end that snaps shut and open, dripping poison.
{ const pal = { ...ramp("b", "E8E0C8"), ...ramp("s", "C86A20"), ...ramp("g", "3E8A2A"), P: "A0FF50", p: "5AC028", x: "1A0C04" };
  const path = walk([G, [10, 14.6], [14, 13.4], [15.4, 9.6], [13.4, 6.6], [9.4, 7], [8.6, 10.4], [11.6, 11.2], [14.4, 8], [15.4, 5]]);
  whip({ path: "Content/Items/Weapons/Summoner/SavageLash", frames: 4, ticks: 7 }, pal, "2A1408", ["P", "p"], (f) => {
    const g = K.grid(N, N);
    lash(g, path, 1.2, (p, lit, k) => (K.mod(Math.floor(p.len / 1.5), 2) ? T("b", lit) : Math.abs(k) < 0.8 ? T("g", lit) : null));   // plates bound in sinew
    grip(g, (p, lit) => (K.mod(Math.floor(p.len * 1.2), 3) === 0 ? "s2" : T("b", lit)));
    const open = [0, 1, 2, 1][f];
    art(g, 15, 3 - open, ["bbb", "..b"], { b: "b4" }); art(g, 15, 4, ["bbb"], { b: "b2" }); if (open) K.put(g, 17, 4 - open + 1, "x");   // the jaw
    const d = [0, 6, 7, 8][f]; if (d) K.put(g, 16, d, d === 6 ? "P" : "p");                 // poison dripping
    return g; }); }

// ALPHA'S LASH -- the endgame tamer whip: gold-orange plates of the Solar fragments in a wide ring, a
// skull for a pommel, a great claw at its end in a flare of sunfire.
{ const pal = { ...ramp("a", "E89030"), ...ramp("b", "F0E8D0"), y: "FFD060", x: "1E0E06", F: "FFF0A0", f: "FF9030" };
  const path = walk([G, ...circle(11, 9, 5.6, 5.2, 145 * DEG, 470 * DEG, 12), [16, 3.4]]);
  whip({ path: "Content/Items/Weapons/Summoner/AlphasLash", frames: 4, ticks: 6 }, pal, "2E180A", ["F", "f", "y"], (fr) => {
    const g = K.grid(N, N);
    lash(g, path, 1.35, (p, lit, k) => { const fr2 = p.len / 1.8 - Math.floor(p.len / 1.8); return fr2 < 0.22 && k < 0.2 ? "x" : fr2 < 0.4 && lit > 0.2 ? "y" : T("a", lit); });   // the plates, gold-edged
    grip(g, (p, lit) => T("b", lit - 0.2));
    art(g, 0, 16, [".bb.", "bxbx", "bbbb", ".b.b"], { b: "b3", x: "x" });                   // the skull pommel
    art(g, 15, 0, ["..bb", ".b..", "bb..", "b..."], { b: "b4" });                          // the great claw
    const FL = [[[18, 1, "F"], [19, 0, "f"]], [[18, 2, "F"], [19, 1, "F"], [19, 3, "f"]], [[17, 2, "f"], [18, 1, "F"]], [[19, 2, "F"], [18, 3, "f"], [19, 0, "f"]]][fr];
    for (const [x, y, k] of FL) K.put(g, x, y, k);                                          // the sunfire flare
    return g; }); }

// FUSION LASH -- the first Hardmode legion whip: beads of light strung in a spiral, pulsing down it, a
// crystal spike at its end, runes on its grip.
{ const pal = { ...ramp("e", "60C8C0"), ...ramp("h", "2A4A5A"), L: "E0FFF8", M: "90F0E8", N: "3A8A84", Z: "FFFFFF" };
  const path = walk([G, [10, 13], [13.6, 12], [14.6, 8.6], [12, 6.4], [9.4, 8], [10.4, 10.4], [12.6, 9.4], [13, 7], [15.4, 4.6], [17, 2.6]]);
  whip({ path: "Content/Items/Weapons/Summoner/FusionLash", frames: 4, ticks: 6 }, pal, "0E2026", ["L", "M", "N", "Z"], (f) => {
    const g = K.grid(N, N);
    lash(g, path, 0.35, () => "e2");                                                        // the thread
    for (let j = 0; j < 9; j++) { const p = at(path, 0.06 + j * 0.105), lit = K.mod(j - f * 2, 8) < 2; const x = Math.floor(p.x), y = Math.floor(p.y); K.put(g, x, y, lit ? "L" : "M"); K.put(g, x + 1, y, lit ? "M" : "N"); K.put(g, x, y + 1, "N"); }   // the beads
    grip(g, (p, lit) => (K.mod(Math.floor(p.len * 1.3), 3) === 0 ? (f % 2 ? "M" : "N") : T("h", lit)));
    art(g, 17, 0, [".Z", "LM", "M."]);                                                      // the crystal
    return g; }, ["e"]); }

// LEGION LASH -- the endgame legion whip: a cord of violet energy, its core burning, a blade at its end
// that glints, runes on its grip.
{ const pal = { ...ramp("v", "B090FF"), ...ramp("h", "4A3A80"), V: "F0E0FF", Z: "FFFFFF", r: "D0B0FF" };
  const path = walk([G, ...circle(11.4, 9.2, 5.2, 4.8, 145 * DEG, 470 * DEG, 12), [15.8, 4], [17.2, 2.6]]);
  whip({ path: "Content/Items/Weapons/Summoner/LegionLash", frames: 4, ticks: 7 }, pal, "1E1440", ["V", "Z", "r"], (f) => {
    const g = K.grid(N, N);
    lash(g, path, 1.0, (p, lit, k) => (Math.abs(k) < 0.3 ? "V" : T("v", lit)));            // the burning core
    grip(g, (p, lit) => (K.mod(Math.floor(p.len * 1.3), 3) === 0 ? "r" : T("h", lit)));
    art(g, 16, 0, ["..vv", ".vv.", "vv..", "v..."], { v: "v4" });                          // the blade
    const gl = [[19, 0], [18, 1], [17, 2], null][f]; if (gl) K.put(g, gl[0], gl[1], "Z");  // its glint
    return g; }); }

// CIRCUIT LASH -- the first Hardmode fleet whip: a grey-green cable, banded, in a rounded square;
// light runs down it to the node at its end.
{ const pal = { ...ramp("c", "3A5A44"), ...ramp("h", "2E3A34"), b: "1A2420", L: "B0FFC8", M: "60FF90", N: "2A8A4A" };
  const path = walk([G, [10, 14], [14.6, 13.6], [15.4, 8.6], [14.6, 5.4], [9.6, 5.2], [8, 8.6], [9, 11], [12.6, 10.6], [13.6, 7.4], [16.4, 3.6]], 20);
  whip({ path: "Content/Items/Weapons/Summoner/CircuitLash", frames: 4, ticks: 6 }, pal, "0E1810", ["L", "M", "N"], (f) => {
    const g = K.grid(N, N);
    lash(g, path, 1.0, (p, lit, k) => { const i = Math.floor(p.len / 2.6); const band = p.len / 2.6 - i < 0.25; return band ? (K.mod(i - f * 2, 8) === 0 ? "M" : "b") : T("c", lit); });   // bands; the light
    grip(g, (p, lit) => (Math.floor(p.len) === 3 ? "N" : T("h", lit + 0.2)));
    art(g, 16, 1, ["cc", "cc"], { c: "c4" }); K.put(g, 17, 1, f === 3 ? "L" : "N"); K.put(g, 18, 0, "c3");   // the node
    return g; }); }

// OMEGA LASH -- the endgame fleet whip: black cable banded in gold coiled twice, cyan light racing down
// it to an emitter whose prongs arc.
{ const pal = { ...ramp("c", "2E2E38"), ...ramp("o", "E0B040"), L: "D8FAFF", M: "78E6FF" };
  const path = walk([G, [9.4, 13.4], [13, 13.4], [15.4, 10.6], [14.6, 6.4], [10.6, 4.8], [7.4, 7.2], [7.8, 11], [11, 11.8], [13.4, 9.6], [12.6, 6.8], [15, 4.6], [16.4, 3.6]]);
  whip({ path: "Content/Items/Weapons/Summoner/OmegaLash", frames: 4, ticks: 5 }, pal, "0E0E14", ["L", "M"], (f) => {
    const g = K.grid(N, N);
    lash(g, path, 1.0, (p, lit) => { const i = Math.floor(p.len / 2.2), band = p.len / 2.2 - i < 0.28; const fast = K.mod(i - f * 3, 6); return band ? T("o", lit) : fast === 0 && lit > -0.5 ? "M" : T("c", lit); });
    grip(g, (p, lit) => (K.mod(Math.floor(p.len * 1.2), 3) === 0 ? T("o", lit) : T("c", lit)));
    art(g, 16, 1, ["oo.", "o.o"], { o: "o3" }); art(g, 18, 0, ["o", "."], { o: "o4" }); art(g, 18, 2, ["o"], { o: "o2" });   // the emitter's prongs
    const ARC = [[[19, 1, "L"]], [[19, 1, "M"], [19, 2, "L"]], [[18, 1, "L"], [19, 0, "M"]], [[19, 2, "M"]]][f]; for (const [x, y, k] of ARC) K.put(g, x, y, k);
    return g; }); }

// WILDMEND LASH -- the tamer whip that heals: a living vine in a loose wave, leaves along it, a pink
// bloom at its end opening and closing, shedding a mote of light.
{ const pal = { ...ramp("v", "3E9E4E"), ...ramp("w", "6A4A2A"), ...ramp("p", "F4A6C0"), y: "FFE070", H: "FFF4B0" };
  const path = walk([G, [9.6, 12.6], [10, 9.4], [12.6, 8], [13.6, 10.6], [15.8, 10], [16, 7], [14.4, 4.8], [15.6, 3.2]]);
  whip({ path: "Content/Items/Weapons/Summoner/WildmendLash", frames: 4, ticks: 9 }, pal, "102A14", ["H", "y"], (f) => {
    const g = K.grid(N, N);
    lash(g, path, (s) => 1.0 - s * 0.35, (p, lit) => T("v", lit));
    for (const [s, side] of [[0.22, 1], [0.48, -1], [0.72, 1]]) { const p = at(path, s); const x = Math.floor(p.x + p.nx * side * 1.8), y = Math.floor(p.y + p.ny * side * 1.8); K.put(g, x, y, "v4"); K.put(g, x + side, y, "v3"); }   // leaves
    grip(g, (p, lit) => (K.mod(Math.floor(p.len * 1.4), 4) === 0 ? "w1" : T("w", lit)));
    const BLOOM = [["pp", "pp"], [".p.", "pyp", ".p."], ["p.p", ".y.", "p.p"], [".p.", "pyp", ".p."]][f];
    art(g, 16, 0, BLOOM, { p: "p3" });                                                       // the bloom
    if (f === 2) K.put(g, 19, 4, "H");
    return g; }); }

// ---- the three promotion whips -----------------------------------------------------------------
// BEAST WHIP (the Beast Tamer's promotion) -- pale hide in a low oval, a bone grip, one great curved
// claw at its end; the fur along it stirs.
{ const pal = { ...ramp("h", "C89860"), ...ramp("b", "E8E0C8"), Z: "FFFFFF" };
  const path = walk([G, ...circle(11.4, 10, 6, 3.6, 150 * DEG, 470 * DEG, 12), [16.2, 4.4]]);
  whip({ path: "Content/Items/Weapons/Promotion/BeastWhip", frames: 4, ticks: 9 }, pal, "2E1E0C", ["Z"], (f) => {
    const g = K.grid(N, N);
    lash(g, path, 1.1, (p, lit, k) => (K.mod(Math.floor(p.len * 1.6) + f, 4) === 0 && k < -0.5 ? "h4" : T("h", lit)));   // the fur, stirring
    grip(g, (p, lit) => (K.mod(Math.floor(p.len * 1.2), 3) === 0 ? "b1" : T("b", lit)));
    art(g, 16, 1, ["..bb", ".b..", "b..."], { b: "b4" }); K.put(g, 17, 1, "b3");           // the claw
    if (f === 1) K.put(g, 19, 1, "Z");
    return g; }); }

// FUSION WHIP (the Advanced Summoner's promotion) -- two strands of pale energy twisted round each
// other, a crystal at its end that pulses.
{ const pal = { ...ramp("e", "8AA0D0"), ...ramp("h", "4A5A80"), L: "E0F0FF", M: "A8C8FF", Z: "FFFFFF" };
  const path = walk([G, ...circle(11.2, 9.2, 5.2, 5, 145 * DEG, 470 * DEG, 12), [16.4, 3.4]]);
  whip({ path: "Content/Items/Weapons/Promotion/FusionWhip", frames: 4, ticks: 7 }, pal, "16203A", ["L", "M", "Z"], (f) => {
    const g = K.grid(N, N);
    lash(g, path, 1.1, (p, lit, k) => { const ph = Math.sin(p.len * 1.4); return Math.abs(k - ph * 0.7) < 0.3 ? "L" : Math.abs(k + ph * 0.7) < 0.3 ? "e3" : null; });   // the two strands
    grip(g, (p, lit) => (K.mod(Math.floor(p.len * 1.3), 3) === 0 ? "M" : T("h", lit)));
    const C = [["M"], ["L"], ["Z"], ["L"]][f][0];
    art(g, 17, 0, [".C", "CC", "C."], { C }); if (f === 2) K.put(g, 19, 0, "M");          // the crystal
    return g; }, ["e"]); }

// TECH WHIP (the Tech Summoner's promotion) -- a grey cable, banded, in a small tight loop, a node at
// its end whose light pulses.
{ const pal = { ...ramp("c", "5A6470"), ...ramp("h", "3A424C"), b: "20262E", L: "C0F8FF", M: "40E0FF", N: "1A6A7A" };
  const path = walk([G, [10.4, 13.6], [13.6, 12.6], [14, 9.4], [11.6, 8], [9.6, 9.6], [10.6, 11.4], [13, 10.6], [14.4, 7.4], [16, 4.4]], 22);
  whip({ path: "Content/Items/Weapons/Promotion/TechWhip", frames: 4, ticks: 6 }, pal, "121820", ["L", "M", "N"], (f) => {
    const g = K.grid(N, N);
    lash(g, path, 1.0, (p, lit) => (p.len / 2.4 - Math.floor(p.len / 2.4) < 0.25 ? "b" : T("c", lit)));
    grip(g, (p, lit) => (Math.floor(p.len) === 2 ? "M" : T("h", lit + 0.2)));
    art(g, 15, 1, [".cc", "cNc", "cc."], { c: "c4" }); K.put(g, 16, 2, ["N", "M", "L", "M"][f]);   // the node
    return g; }); }

module.exports = { name: "SummonerWhips", sprites };
