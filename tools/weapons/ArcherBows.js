// THE ARCHER'S BOWS, drawn a second time (D-078, 2026-12-24): nineteen bows, each a thing of its own and not a D of
// another colour, and every one of them DRAWN: their frames are the string (HeldFrame in the C# of each).
// The first is the bow at rest, the second has the arrow nocked, and the last is the whole draw: the limbs
// bend back, the string makes its V, the arrow comes in; and what each bow has of its own wakes with it -- the
// falcon folds its wings, the lava runs up, the heart swells, the skull opens its jaws.
//
// A bow stands upright on a flat sheet, its string on the archer's side (left). rig() bends it: a limb is a line
// of points from the grip to the tip, and a point comes back and in by how far out it is, squared.
"use strict";
const F = require("../weapon-forge.js");
const { ramp, clamp, mod, METAL } = F;
const STRING = { t: "D9CFC0", T: "FFFDF4" };
const BONE = ["5A4438", "94795C", "C8AE86", "EBDCB4", "FFFBEA"];
const sprites = [];
const TAU = Math.PI * 2;

// ---- the draw --------------------------------------------------------------------------------------
// o = { cy, xs (the string at rest), gx (the grip), up: [[dx, dy], ...], dn (the same unless given), bend, dip, pull }
function rig(o, p) {
  const bend = o.bend === undefined ? 2.6 : o.bend, dip = o.dip === undefined ? 1.7 : o.dip, pull = o.pull === undefined ? 6 : o.pull;
  const side = (list, e) => {
    let far = 0; const at = [0];
    for (let i = 1; i < list.length; i++) { far += Math.hypot(list[i][0] - list[i - 1][0], list[i][1] - list[i - 1][1]); at.push(far); }
    return list.map(([x, y], i) => { const k = at[i] / far; return [o.gx + x - bend * p * k * k, o.cy + e * (y - dip * p * k * k)]; });
  };
  const up = side(o.up, -1), dn = side(o.dn || o.up, 1);
  const line = { "-1": F.curve(up), 1: F.curve(dn) };
  // the point k of the way out on a limb, `out` off it toward the target, `on` further along
  const at = (e, k, out = 0, on = 0) => {
    const c = line[e], want = clamp(k, 0, 1) * c.long;
    let i = 1; while (i < c.p.length - 1 && c.at[i] < want) i++;
    const [ax, ay] = c.p[i - 1], [bx, by] = c.p[i], l = Math.hypot(bx - ax, by - ay) || 1, q = (want - c.at[i - 1]) / l;
    const dx = (bx - ax) / l, dy = (by - ay) / l, s = -e;                        // (the normal toward the target)
    return [ax + dx * l * q + dx * on + -dy * s * out, ay + dy * l * q + dy * on + dx * s * out];
  };
  const way = (e, k) => { const a = at(e, k), b = at(e, k, 0, 1); return Math.atan2(b[1] - a[1], b[0] - a[0]); };
  const nock = [o.xs - pull * p, o.cy];
  return { up, dn, line, at, way, nock, p, cy: o.cy, gx: o.gx, tip: { "-1": up[up.length - 1], 1: dn[dn.length - 1] } };
}
const string = (s, r, key = "t", from = null) => {
  const a = from ? from[0] : r.tip["-1"], b = from ? from[1] : r.tip[1];
  s.stroke([a, r.nock, b], key, { free: true });
};
const limbs = (s, r, wide, mat, opt = {}) => { for (const e of [-1, 1]) s.tube(e < 0 ? r.up : r.dn, wide, typeof mat === "function" ? (q) => mat(q, e) : mat, opt); };

// The arrow on the string: { long, shaft, feather, head(s, x, y) or key }.
function arrow(s, r, a) {
  const y = Math.floor(r.cy), x0 = Math.round(r.nock[0]), x1 = x0 + a.long, put = (x, dy, k) => { if (k) s.at(x, y + dy, k); };
  for (let x = x0; x <= x1; x++) put(x, 0, mod(x, 4) < 1 ? a.shaft[1] : a.shaft[0]);
  for (let i = 0; i < (a.plume || 3); i++) { put(x0 + 1 + i, -1, a.feather[0]); put(x0 + 1 + i, 1, a.feather[1]); }
  if (typeof a.head === "function") a.head(put, x1);
  else { put(x1, -1, a.head[1]); put(x1, 1, a.head[0]); put(x1 + 1, 0, a.head[1]); put(x1, 0, a.head[1]); put(x1 - 1, -1, a.head[0]); put(x1 - 1, 1, a.head[0]); put(x1 + 2, 0, a.head[1]); }
}

// A bow: its sheet, how far each of its five frames is drawn, its rig, and what paints it.
const PULL5 = [0, 0.08, 0.38, 0.7, 1];
function bow(W, H, o, palette, draw, more = {}) {
  o.cy = o.cy === undefined ? Math.floor(H / 2) + 0.5 : o.cy;
  return { palette: { ...STRING, ...palette }, dark: more.dark || "140C10",
    bare: ["t", "T", ...(more.bare || [])], glow: more.glow || "", held: { grip: [Math.round(o.gx), Math.floor(o.cy)], muzzle: [Math.round(o.gx + 4), Math.floor(o.cy)] },
    draw: (f) => { const s = F.flat(W, H, palette), r = rig(o, PULL5[f]); draw(s, r, PULL5[f], f, f > 0); return s.g; } };
}
const binding = (m, turn = 2.4) => ({ t, d, tone }) => m + clamp(mod(t + d * 0.8, turn) < 0.9 ? 1 : tone, 1, 5);
const star = (s, u, v, r, a, b) => { for (let i = -r; i <= r; i++) { s.dot(u + i, v, Math.abs(i) < r * 0.5 ? a : b, { free: true }); s.dot(u, v + i, Math.abs(i) < r * 0.5 ? a : b, { free: true }); } };

// ---- TRAINING BOW -- a bent ash stick, a red rag for a grip, and a brass clicker on the belly that snaps
// up when the string is where it should be.
{ const o = { xs: 7, gx: 13, up: [[0, 0], [0.4, 4], [-1.6, 8.6], [-6, 11.4]] };
  const pal = { ...ramp("w", ["7A5230", "A8784A", "CFA06C", "EDCB96", "FFF0CC"]), ...ramp("r", ["5C1418", "962426", "CC4434", "F07C58", "FFB48C"]), ...ramp("y", ["8A5A18", "D09830", "FFE080", "FFF8D0", "FFFFFF"]) };
  sprites.push({ path: "Content/Items/Weapons/Ranger/TrainingBow", W: 22, H: 27, frames: 5, ticks: 11,
    ...bow(22, 27, o, pal, (s, r, p, f, nocked) => {
    string(s, r);
    limbs(s, r, [[0, 1.7], [8, 1.5], [14, 1]], "w");
    for (const e of [-1, 1]) { s.stroke([r.at(e, 0.42, -1.4), r.at(e, 0.42, 1.4)], "w1"); s.stroke([r.at(e, 0.92, -1), r.at(e, 0.92, 1)], "r3"); }
    s.tube([[13, o.cy - 3], [13.2, o.cy], [13, o.cy + 3]], 2.2, binding("r"));
    s.stroke([[15, o.cy + 3], [16.4, o.cy + 4.4], [16 - p, o.cy + 6.6]], "r3", { free: true });                       // the rag's end
    if (nocked) arrow(s, r, { long: 13, shaft: ["w3", "w2"], feather: ["r4", "r2"], head: ["w2", "w5"] });
    const up = p >= 1; s.stroke([[14.5, o.cy - 4], [up ? 17.4 : 16.4, o.cy - (up ? 5.4 : 2.6)]], "y2", { free: true }); s.dot(up ? 17.4 : 16.4, o.cy - (up ? 5.4 : 2.6), "y3", { free: true });
    if (up) star(s, 17.5, o.cy - 6.5, 1, "y5", "y3");
  }, { glow: ["y5"] }) });
}

// ---- HUNTER'S BRANCH -- a branch off a tree, its fork still on it, its leaves still green, bound at the grip
// with gel: it was never made to stand still.
{ const o = { xs: 6, gx: 12, up: [[0, 0], [1.6, 3.4], [0.2, 6.6], [-2.4, 9.8], [-6, 11.8]], dn: [[0, 0], [0.6, 3.6], [2, 6.4], [-1, 9.4], [-6, 11.6]] };
  const pal = { ...ramp("b", ["2E1C16", "573626", "80543A", "AC7A50", "D6A878"]), ...ramp("l", ["1E4A1C", "37812A", "62B93A", "A6E45C", "E2FFA4"]), ...ramp("g", ["1C3C9A", "2F6CD8", "5CA6F6", "A6DCFF", "F0FFFF"]) };
  const leaf = (s, u, v, a, long, wide) => { const c = Math.cos(a), q = Math.sin(a); s.lay((x, y) => { const t = (x - u) * c + (y - v) * q, d = -(x - u) * q + (y - v) * c, w = wide * Math.sin(clamp(t / long, 0, 1) * Math.PI); return t > 0 && t < long && Math.abs(d) < w ? "l" + (Math.abs(d) < 0.5 ? 2 : d < 0 ? 4 : 3) : ""; }, { ink: 1 }); };
  sprites.push({ path: "Content/Items/Weapons/Ranger/HuntersBranch", W: 23, H: 32, frames: 5, ticks: 10,
    ...bow(23, 32, o, pal, (s, r, p, f, nocked) => {
    const flap = [0, 0.1, 0.25, 0.4, 0.55][f];
    string(s, r);
    s.tube([r.at(-1, 0.42), r.at(-1, 0.42, 3.4, 2.4), r.at(-1, 0.42, 5.2, 5.6)], [[0, 1.2], [7, 0.7]], "b");           // the fork
    s.tube([r.at(1, 0.55), r.at(1, 0.55, 3.2, 1.6)], [[0, 1.1], [4, 0.6]], "b");
    limbs(s, r, [[0, 1.8], [5, 1.7], [7, 2], [9, 1.4], [15, 0.9]], ({ t, d, tone }) => "b" + clamp(mod(t * 0.8 + d * 1.6, 5) < 1 ? tone - 1 : tone, 1, 5));
    s.ball(...r.at(1, 0.44, 0.4), 1.2, ({ m, tone }) => (m < 0.5 ? "b1" : "b" + tone));                                  // a knot
    leaf(s, ...r.at(-1, 0.42, 5, 5), -1.9 + flap, 5, 1.8); leaf(s, ...r.at(-1, 0.42, 4.4, 4), -0.5 + flap * 1.4, 4.6, 1.6);
    leaf(s, ...r.at(1, 0.55, 3, 1.4), 0.9 + flap, 4.8, 1.7); leaf(s, ...r.at(-1, 0.86, 0.6), -1.1 + flap, 3.6, 1.4);
    s.tube([[12, o.cy - 2.4], [12.4, o.cy], [12, o.cy + 2.4]], 2.4, ({ tone, d }) => "g" + clamp(d > 1.4 ? 2 : tone, 1, 5));
    s.dot(11.2, o.cy - 1.4, "g5"); s.stroke([[11, o.cy + 4], [11, o.cy + 5 + p]], "g3", { free: true });                 // the gel, and a drip of it
    if (nocked) arrow(s, r, { long: 13, shaft: ["b4", "b3"], feather: ["l4", "l3"], head: ["b2", "g4"] });
  }, {}) });
}

// ---- WOODLAND LONGBOW -- two vines that grew round each other, their tips curled up like ferns, a white flower
// open where the hand goes; it opens wider the farther it is drawn.
{ const o = { xs: 6, gx: 12, bend: 3, up: [[0, 0], [1.4, 5], [0, 10], [-4, 13.6], [-6, 14.6]] };
  const pal = { ...ramp("w", ["5A4A34", "8E7C58", "C2B084", "EADCB2", "FFFBE4"]), ...ramp("g", ["17391C", "2A6A2C", "4C9C3C", "86D058", "CEF694"]), ...ramp("f", ["B06A8A", "E8A8C0", "FFDCE6", "FFFFFF", "FFFFFF"]), Y: "FFE070" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/WoodlandLongbow", W: 24, H: 35, frames: 5, ticks: 11,
    ...bow(24, 35, o, pal, (s, r, p, f, nocked) => {
    string(s, r);
    const vine = (e, ph) => Array.from({ length: 13 }, (_, i) => r.at(e, i / 12, Math.sin(i * 1.05 + ph) * 1.35));
    for (const e of [-1, 1]) {
      const [tu, tv] = r.tip[e], c = Array.from({ length: 9 }, (_, i) => { const a = -e * (0.2 + i * 0.62), q = 2.9 - i * 0.27; return [tu + 2.6 + q * Math.cos(a + Math.PI) , tv - e * 0 + e * 0.6 + q * Math.sin(a + Math.PI)]; });
      s.tube(c, [[0, 0.9], [9, 0.55]], "g");                                                                              // the fern's curl
      s.tube(vine(e, 0), [[0, 1.3], [16, 0.8]], "w"); s.tube(vine(e, Math.PI), [[0, 1.2], [16, 0.7]], "g", { ink: 1 });
      for (const [k, q] of [[0.36, 1], [0.72, 1]]) { const [u, v] = r.at(e, k, q > 0 ? 2.6 : 2.2, q); s.oval(u + 0.6, v, 1.9, 1.15, ({ dv, m }) => "g" + (dv < -0.1 ? 5 : m > 0.8 ? 3 : 4), { ink: 1 }); }
    }
    const wide = 1.9 + p * 0.9;
    for (let i = 0; i < 5; i++) { const a = -Math.PI / 2 + (i * TAU) / 5 + 0.3; s.ball(13 + wide * Math.cos(a), o.cy + wide * Math.sin(a), 1.5, ({ m, dv }) => "f" + (m > 0.75 ? 2 : dv < 0 ? 4 : 3), { ink: 0 }); }
    if (nocked) arrow(s, r, { long: 14, shaft: ["w4", "w3"], feather: ["g4", "g3"], head: ["w2", "w5"] });
    s.ball(13, o.cy, 1.1, () => "Y", { ink: 0 });
  }, { glow: ["Y"] }) });
}

// ---- REVENITE LONGBOW -- a siege engine for one: green plates bolted end over end, a ratchet at the grip, soul-stones
// that light one by one as it is winched, and a stake where the arrow should be.
{ const o = { xs: 8, gx: 14, bend: 2.2, dip: 1.4, pull: 6.5, up: [[0, 0], [2, 4.5], [1, 9], [-6, 13]] };
  const pal = { ...ramp("s", ["1C2E2A", "35584C", "57907A", "90C6A6", "DAF6D8"]), ...ramp("k", ["17131C", "2E2834", "4A4250", "6E6474", "A69CA6"]), ...ramp("b", ["6A5030", "A48450", "D8BC80", "F8E8BC", "FFFFFF"]), ...ramp("e", ["5A1C1C", "9A2C28", "DC4C3A", "FF8C66", "FFD8B8"]), o: "1E4A34", O: "3CE88C", Q: "D6FFE4" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/ReveniteLongbow", W: 25, H: 31, frames: 5, ticks: 11,
    ...bow(25, 31, o, pal, (s, r, p, f, nocked) => {
    string(s, r, "k5"); s.stroke([[r.tip["-1"][0], r.tip["-1"][1] + 1.6], [r.nock[0] + 0.8, r.nock[1]], [r.tip[1][0], r.tip[1][1] - 1.6]], "k3", { free: true });
    let n = 0;
    for (const e of [-1, 1]) {
      for (const [a, b, w0, w1] of [[0.66, 1.03, 2, 1.1], [0.34, 0.74, 2.7, 2.1], [0.02, 0.44, 3, 2.8]])
        s.plate([r.at(e, a, -w0), r.at(e, a, w0), r.at(e, b, w1), r.at(e, b, -w1)], "s", { bevel: 1, face: 3, ink: 2 });
      for (const k of [0.4, 0.71]) { s.dot(...r.at(e, k, -1), "b4"); s.dot(...r.at(e, k, 1.4), "b3"); }
      for (const k of [0.24, 0.56, 0.86]) { const lit = f > (k < 0.3 ? 1 : k < 0.6 ? 2 : 3); s.ball(...r.at(e, k, 0.2), 1.1, () => (lit ? (k < 0.3 ? "Q" : "O") : "o"), { ink: 1 }); n++; }
      s.tube([r.at(e, 0.36, 2.4), r.at(e, 0.36, 5, e < 0 ? 1.6 : 1.6)], [[0, 1.1], [3.4, 0.5]], "b");                     // a spike off the shoulder
    }
    s.ball(15.6, o.cy + 0, 3, ({ du, dv, m, tone }) => (m > 0.72 ? (mod(Math.atan2(dv, du) + p * 1.6, TAU / 8) < TAU / 16 ? "k4" : "k2") : m < 0.3 ? "b4" : "k" + tone));                   // the ratchet
    if (nocked) arrow(s, r, { long: 13, plume: 2, shaft: ["b3", "b2"], feather: ["k4", "k3"], head: (put, x) => { for (let i = 0; i < 5; i++) { put(x - 1 + i, 0, i < 3 ? "e4" : "e5"); if (i < 3) { put(x - 1 + i, -1, i < 2 ? "e4" : "e3"); put(x - 1 + i, 1, "e2"); } if (i < 1) { put(x - 1, -2, "e3"); put(x - 1, 2, "e1"); } } } });
  }, { glow: ["O", "Q"] }) });
}

// ---- FALCON BOW -- the bird itself: its head for a grip, its wings for limbs, spread at rest and folded for the stoop.
{ const o = { xs: 6, gx: 12, up: [[0, 0], [2, 3.6], [1.4, 7.6], [-2, 11], [-6, 12.2]] };
  const pal = { ...ramp("e", ["3A2016", "6A3E24", "9C6434", "CC9450", "F0CC88"]), ...ramp("k", ["17121A", "2C232C", "473A42", "6E5C60", "A08C88"]), ...ramp("c", ["8A7458", "C8B08A", "F0E0BC", "FFF8E4", "FFFFFF"]), ...ramp("y", ["9A5A10", "E0981C", "FFD248", "FFF2A4", "FFFFFF"]), Z: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/FalconBow", W: 26, H: 37, frames: 5, ticks: 10,
    ...bow(26, 37, o, pal, (s, r, p, f, nocked) => {
    string(s, r);
    for (const e of [-1, 1]) for (let i = 0; i < 6; i++) {
      // the feathers, longest at the wrist: out toward the target at rest, laid back along the wing when it is drawn
      const k = 0.2 + i * 0.145, long = [4, 5.6, 7, 7.6, 7, 5.6][i] + p * 0.6, spread = e * (0.34 + i * 0.17), fold = r.way(e, k), turn = Math.atan2(Math.sin(fold - spread), Math.cos(fold - spread));
      const w = spread + turn * p * 0.42, [u, v] = r.at(e, k, 0.4), c = Math.cos(w), q = Math.sin(w);
      s.lay((x, y) => { const t = (x - u) * c + (y - v) * q, d = -(x - u) * q + (y - v) * c, h = 1.3 * Math.min(1, (long - t) / 2); return t > 0 && t < long && Math.abs(d) < h ? (t > long - 2 ? "k2" : t > long - 3.2 ? "c3" : d * e > 0 ? "e4" : "e3") : ""; }, { ink: 2 });
    }
    limbs(s, r, [[0, 2], [7, 1.7], [15, 0.9]], ({ t, tone }) => (t > 12.6 ? "k" : "e") + clamp(tone, 1, 5));
    for (const e of [-1, 1]) for (const k of [0.3, 0.5, 0.7]) s.dot(...r.at(e, k, -0.6), "c4");
    if (nocked) arrow(s, r, { long: 15, shaft: ["c3", "c2"], feather: ["e4", "e2"], head: ["k4", "c5"] });
    s.oval(13, o.cy, 3.1, 3.4, ({ du, dv, tone }) => (dv < -0.1 - du * 0.3 ? "k" + clamp(tone, 1, 4) : "c" + clamp(tone, 2, 5)));          // the head: a dark cap, a pale cheek
    s.plate([[15.4, o.cy - 1.8], [18.4, o.cy - 0.4], [18, o.cy + 1.8], [15.4, o.cy + 0.9]], "y", { bevel: 0.8, face: 3 });
    s.dot(13.8, o.cy - 0.6, "y3"); s.dot(14.4, o.cy - 0.6, p >= 1 ? "Z" : "k1"); s.stroke([[13, o.cy + 1], [13, o.cy + 2.4]], "k2");
  }, { glow: ["Z"] }) });
}

// ---- WIND WHISPER -- a gust that was caught and bent: a crescent as thin as a blade, its tips rolled into curls, and the
// air that streams off it, more of it the harder it is drawn.
{ const o = { xs: 5, gx: 12, bend: 3, up: [[0, 0], [1.6, 4], [0.4, 8.6], [-3.6, 12], [-7, 13.2]] };
  const pal = { ...ramp("s", ["35507E", "6A93C4", "A4CCEC", "DCF4FF", "FFFFFF"]), ...ramp("b", ["1C2C5C", "2E4C94", "4E7ACC", "86B0F0", "C8E4FF"]), ...ramp("g", ["6A5420", "B4923C", "F0D474", "FFF6C4", "FFFFFF"]), q: "8CC8F0", Q: "E6FAFF" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/WindWhisper", W: 25, H: 32, frames: 5, ticks: 8,
    ...bow(25, 32, o, pal, (s, r, p, f, nocked) => {
    string(s, r, "Q");
    for (const e of [-1, 1]) {
      for (let i = 0; i < 3; i++) {                                                                                       // the air, off the back of the limb
        const k = 0.3 + i * 0.2, [u, v] = r.at(e, k, 2.2), long = 3 + p * 3.4 - i * 0.4, rise = e * (1.2 + i * 0.7);
        s.stroke(Array.from({ length: 6 }, (_, j) => [u + (long * j) / 5, v + rise * Math.sin((j / 5) * 2 + f * 0.7)]), (j, m) => (j < 2 ? "Q" : "q"), { free: true });
      }
      const [tu, tv] = r.tip[e], c = Array.from({ length: 11 }, (_, i) => { const a = Math.PI + e * (0.3 - i * 0.55), q = 3.5 - i * 0.28; return [tu + 3.2 + q * Math.cos(a), tv - e * 1.1 + q * Math.sin(a)]; });
      s.tube(c, [[0, 1.1], [6, 0.8], [12, 0.45]], "s", { ink: 0 });
    }
    limbs(s, r, [[0, 1.5], [6, 2.2], [11, 1.5], [16, 0.7]], ({ d, r: w, tone }) => (d * 1 > w * 0.35 && false ? "b3" : "s" + tone));
    for (const e of [-1, 1]) s.stroke([r.at(e, 0.2, -0.4), r.at(e, 0.4, -0.7), r.at(e, 0.62, -0.5)], "b4");
    s.tube([[12, o.cy - 3], [12.4, o.cy], [12, o.cy + 3]], 2.2, binding("b"));
    for (const v of [-3.6, 3.6]) s.tube([[10, o.cy + v], [14.6, o.cy + v]], 0.8, "g");
    s.ball(14.4, o.cy, 1.5, ({ tone }) => "g" + tone);
    if (nocked) arrow(s, r, { long: 15, shaft: ["s4", "s3"], feather: ["Q", "q"], head: ["s3", "s5"] });
  }, { glow: ["Q", "q"], bare: ["Q", "q"] }) });
}

// ---- JUNGLE STINGER -- two hornets back to back: their bellies, banded, are the limbs and their stings the tips; the
// hand holds a piece of their comb. Drawn, their wings go up, and there is venom on the stings.
{ const o = { xs: 6, gx: 12, bend: 2.8, up: [[0, 0], [2.8, 3.8], [2, 8], [-1.8, 11.4], [-6, 13.2]] };
  const pal = { ...ramp("y", ["8A4A0C", "D08A14", "FFC42C", "FFE874", "FFFBD4"]), ...ramp("k", ["120C10", "241A18", "3C2C24", "5E4836", "8C7050"]), ...ramp("h", ["5E3410", "9C6420", "D09A3C", "F4CE74", "FFF2BC"]), a: "FFB020", A: "FFF0A0", v: "7CE43C", V: "E4FFB0", w: "7FB4D8", W: "D8F4FF" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/JungleStinger", W: 26, H: 31, frames: 5, ticks: 9,
    ...bow(26, 31, o, pal, (s, r, p, f, nocked) => {
    string(s, r);
    for (const e of [-1, 1]) for (const [a0, long, wide, k] of [[0.35, 9.4, 2.3, 0.2], [0.95, 7.4, 1.9, 0.3]]) {
      const w = e * (a0 + p * 0.36), [u, v] = r.at(e, k, 1.4), c = Math.cos(w), q = Math.sin(w);                        // the wings
      s.lay((x, y) => { const t = (x - u) * c + (y - v) * q, d = -(x - u) * q + (y - v) * c, h = wide * Math.pow(Math.sin(clamp(t / long, 0, 1) * Math.PI * 0.86 + 0.2), 0.7); return t > 0 && t < long && Math.abs(d) < h ? (Math.abs(d) > h - 0.9 || mod(t, 3.4) < 0.9 ? "w" : "W") : ""; }, { ink: 0 });
    }
    limbs(s, r, [[0, 1.6], [4.6, 2.7], [9, 2.2], [12.6, 1.2], [16, 0.5]], ({ t, tone }) => (t > 12 ? "k" + clamp(tone, 2, 5) : mod(t - 0.6, 3.4) < 1.5 ? "k" + clamp(tone, 1, 4) : "y" + clamp(tone, 2, 5)));
    if (p >= 0.7) for (const e of [-1, 1]) { const [u, v] = r.tip[e]; s.dot(u - 0.6, v, "V", { free: true }); s.dot(u - 0.6, v + 1, "v", { free: true }); if (p >= 1) s.dot(u - 0.6, v + 2, "v", { free: true }); }
    s.oval(12.4, o.cy, 2.9, 4, "h");
    for (const [u, v] of [[11.6, -2], [13.4, -1.2], [11.6, 0], [13.4, 1.2], [11.6, 2.2]]) { s.dot(u, o.cy + v, "h1"); if (f > 1) s.dot(u, o.cy + v, p >= 1 ? "A" : "a"); }
    if (nocked) arrow(s, r, { long: 14, shaft: ["k4", "k3"], feather: ["W", "w"], head: ["y2", "y4"] });
  }, { glow: ["A", "V"], bare: ["W", "w"] }) });
}

// ---- CORRUPT HUNTER -- a devourer, bent: its rings are the limbs, it has a head at each end, and the string is what
// the two of them are pulling at. The orb in its middle fills as it is drawn, and its eyes open one by one.
{ const o = { xs: 7, gx: 13, bend: 3, up: [[0, 0], [2.6, 4], [1.6, 8.6], [-2.4, 11.6], [-5, 12.4]] };
  const pal = { ...ramp("p", ["2A1838", "513266", "7C5496", "AC84C4", "E2C4F0"]), ...ramp("b", ["5A4A44", "988470", "D4C09C", "F6E8C4", "FFFFF0"]), ...ramp("o", ["2C0E58", "5A22B0", "9A50F0", "D49CFF", "FCECFF"]), g: "B8E83C", G: "F4FFB0", t: "D8B8EC" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/CorruptHunter", W: 28, H: 36, frames: 5, ticks: 10,
    ...bow(28, 36, o, pal, (s, r, p, f, nocked) => {
    string(s, r);
    let n = 0;
    for (const e of [-1, 1]) {
      for (const k of [0.3, 0.52, 0.74]) s.tube([r.at(e, k, 1.6), r.at(e, k + 0.03, 4 + p), r.at(e, k + 0.1, 5.4 + p)], [[0, 1], [3, 0.7], [6, 0.4]], "p", { ink: 0 });      // the cilia
      for (let i = 6; i >= 1; i--) s.ball(...r.at(e, 0.12 + i * 0.125), 2.7 - i * 0.12, ({ tone, m }) => "p" + clamp(m > 0.86 ? 1 : tone, 1, 5), { ink: 2 });
      const [u, v] = r.at(e, 1), open = 0.5 + p * 0.45;                                                                 // a head, its jaws on the string
      for (const q of [-1, 1]) { const a = Math.PI + q * open, m1 = [u + 2.6 * Math.cos(a), v + 2.6 * Math.sin(a)]; s.tube([m1, [m1[0] - 2.2, m1[1] + q * 0.5], [m1[0] - 3.8, m1[1] - q * 1.2]], [[0, 1], [3, 0.6], [5, 0.3]], "b"); }
      s.ball(u, v, 2.7, ({ tone, m }) => "p" + clamp(m > 0.9 ? 1 : tone + 0, 1, 5), { ink: 2 });
      for (const [k, at] of [[1, 1], [0.62, 2], [0.37, 3]]) { const [x, y] = r.at(e, k, 0.7); s.dot(x, y, f >= at ? "G" : "p1"); if (k === 1 && f) s.dot(x + 1, y, "g"); n++; }
    }
    s.ball(14, o.cy, 3.4, ({ m, dv, du }) => (m > 0.8 ? "o1" : m < 0.25 + p * 0.5 ? (m < p * 0.45 ? "o5" : "o4") : dv + du < -0.2 ? "o3" : "o2"));
    if (nocked) arrow(s, r, { long: 15, shaft: ["p4", "p3"], feather: ["o3", "o2"], head: ["b3", "b5"] });
  }, { glow: ["o4", "o5", "G"] }) });
}

// ---- CRIMSON HUNTER -- a ribcage with the heart still in it. Its string is a sinew; every pull is a beat, and the
// heart fills, and the ribs open round it.
{ const o = { xs: 7, gx: 13, bend: 2.8, up: [[0, 0], [1, 4], [0.4, 8], [-2.4, 11.4], [-6, 13]] };
  const pal = { ...ramp("c", ["3A0A16", "701422", "AC2A30", "E05848", "FFA488"]), ...ramp("b", BONE), ...ramp("h", ["7A0C24", "C41C34", "F43C48", "FF8C80", "FFE4D4"]), t: "E8505A" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/CrimsonHunter", W: 27, H: 32, frames: 5, ticks: 8,
    ...bow(27, 32, o, pal, (s, r, p, f, nocked) => {
    string(s, r);
    const beat = [3, 3.2, 3.5, 3.9, 4.4][f];
    for (const e of [-1, 1]) for (const [k, long, turn] of [[0.36, 8, 0.3], [0.56, 6.6, 0.66], [0.75, 5, 1]]) {
      const [u, v] = r.at(e, k, 0.6), a = e * (turn + p * 0.22), up = [u + long * 0.62 * Math.cos(a - e * -0.36), v + long * 0.62 * Math.sin(a - e * -0.36)];
      s.tube([[u, v], up, [u + long * Math.cos(a - e * 0.1), v + long * Math.sin(a - e * 0.16)]], [[0, 1.1], [long * 0.6, 0.9], [long + 1, 0.45]], "b");                     // a rib
    }
    limbs(s, r, [[0, 1.8], [6, 2], [12, 1.4], [16, 0.8]], ({ t, d, tone }) => "c" + clamp(mod(t * 0.9 + d * 2, 4) < 1 ? tone - 1 : tone, 1, 5));
    s.tube([[16, o.cy - 4.8], [17.6, o.cy - 2.6]], 0.9, "c"); s.tube([[19, o.cy - 5.4], [18.6, o.cy - 2.6]], 0.7, "c");      // its two pipes
    s.lay((u, v) => { const x = (u - 18.4) / beat, y = (v - o.cy + 0.3) / beat, a = Math.hypot(Math.abs(x) - 0.44, y + 0.32), in1 = a < 0.62, in2 = y > -0.3 && Math.abs(x) < 1.02 - (y + 0.3) * 0.82; if (!in1 && !in2) return ""; const q = -x * 0.6 - y * 0.8; return "h" + (q > 0.72 ? 5 : q > 0.38 ? 4 : q > -0.12 ? 3 : q > -0.55 ? 2 : 1); });
    for (const e of [-1, 1]) for (let i = 0; i < 2 + f; i++) s.dot(...r.at(e, 0.16 + i * 0.13, (i % 2) * 1 - 0.5), "h" + (i === 1 + f ? 5 : 4));                                 // blood going out along it
    for (const e of [-1, 1]) s.tube([r.at(e, 0.93), r.at(e, 1, 0, 1)], 1, "b");
    if (nocked) arrow(s, r, { long: 15, shaft: ["b3", "b2"], feather: ["h3", "h2"], head: ["c2", "h5"] });
  }, { glow: ["h5"] }) });
}

// ---- MOLTEN LONGBOW -- slabs of obsidian with the fire of the underworld between them: it climbs from the hand to the
// tips as the string comes back, and at the full draw both ends are burning.
{ const o = { xs: 7, gx: 13, bend: 2.6, up: [[0, 0], [1.4, 5], [0.6, 10], [-3, 14], [-6, 15.4]] };
  const pal = { ...ramp("k", ["130E18", "2A2130", "463A48", "6C5C66", "A08C90"]), ...ramp("l", ["6C1410", "D03A18", "FF8420", "FFCC48", "FFF8C4"]), ...ramp("d", ["3A1C1C", "6C2E22", "A04A2C", "D87840", "FFB470"]), t: "C87848", T: "FFD050" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/MoltenLongbow", W: 25, H: 38, frames: 5, ticks: 9,
    ...bow(25, 38, o, pal, (s, r, p, f, nocked) => {
    string(s, r, p >= 1 ? "T" : "t");
    const lit = [0.16, 0.3, 0.56, 0.82, 1.1][f];
    const flame = (u, v, tall, wide) => s.lay((x, y) => { const t = (v - y) / tall, w = wide * (1 - t) * (0.75 + 0.35 * Math.sin(t * 5 + u)); return t > -0.12 && t < 1 && Math.abs(x - u - Math.sin(t * 4 + u) * 0.7) < w ? "l" + (t > 0.62 ? 2 : t > 0.3 ? 3 : Math.abs(x - u) < w * 0.45 ? 5 : 4) : ""; }, { ink: 0 });
    if (f >= 2) for (const e of [-1, 1]) for (const k of [0.34, 0.6, 0.98]) if (k < lit) { const [u, v] = r.at(e, k, k > 0.9 ? 0 : 2); flame(u, v, k > 0.9 ? 5 : 3 + p * 1.4, k > 0.9 ? 1.9 : 1.3); }
    limbs(s, r, [[0, 1.6], [9, 1.5], [17, 0.8]], ({ t, long }) => (t / long < lit ? "l" + (t / long < lit - 0.45 ? 5 : t / long < lit - 0.16 ? 4 : 3) : "l1"));                  // the fire within
    for (const e of [-1, 1]) for (const [a, b, w0, w1] of [[0.1, 0.33, 2.6, 2.5], [0.4, 0.61, 2.5, 2.1], [0.68, 0.86, 2, 1.5], [0.92, 1.06, 1.3, 0.7]])
      s.plate([r.at(e, a, -w0 + 0.4), r.at(e, a + 0.03, w0), r.at(e, b, w1 + 0.5), r.at(e, b - 0.04, -w1)], "k", { bevel: 0.95, face: 2, ink: 0 });
    s.plate([[11, o.cy - 2.6], [15.4, o.cy - 2], [16.4, o.cy], [15.4, o.cy + 2], [11, o.cy + 2.6]], "d", { bevel: 1, face: 3 });
    s.ball(13.6, o.cy, 1.3, () => (p > 0.5 ? "l5" : "l3"), { ink: 1 });
    if (nocked) arrow(s, r, { long: 14, shaft: ["k4", "k3"], feather: ["l3", "l2"], head: ["l3", "l5"] });
  }, { glow: ["l3", "l4", "l5"] }) });
}

// ---- LONGBOW -- the archer's own: one stave of yew, as tall as its archer, pale sapwood on its back and red
// heartwood on its belly, horn nocks, and three silk bands: one goes white with every breath held.
{ const o = { xs: 5.9, gx: 11.5, bend: 3.4, dip: 2, up: [[0, 0], [1, 5], [0.2, 9.8], [-2.4, 13.4], [-5.6, 15.2]] };
  const pal = { ...ramp("h", ["4A1E1A", "7C3626", "AE5632", "D88048", "F8B47C"]), ...ramp("w", ["8A6A40", "C09A5C", "E4C68A", "FBE8B8", "FFFFF0"]), ...ramp("l", ["1E1A28", "38304A", "5A4E70", "8A7CA0", "C4B8D4"]), ...ramp("n", ["2A2220", "54443C", "8C7868", "CCB8A0", "FFF6E4"]), S: "FFFFFF", s: "8C5A6C" };
  sprites.push({ path: "Content/Items/Weapons/Promotion/Longbow", W: 22, H: 35, frames: 5, ticks: 12,
    ...bow(22, 35, o, pal, (s, r, p, f, nocked) => {
    string(s, r, "T");
    limbs(s, r, [[0, 1.9], [8, 1.7], [14, 1.3], [19, 0.8]], ({ d, tone }, e) => (-e * d > 0.35 ? "w" + clamp(tone + 1, 2, 5) : "h" + clamp(tone, 2, 5)));
    for (const e of [-1, 1]) {
      s.tube([r.at(e, 0.94), r.at(e, 1), r.at(e, 1, 0.8, 1.4)], [[0, 1.2], [2.4, 0.7]], "n");
      [0.3, 0.52, 0.74].forEach((k, i) => s.stroke([r.at(e, k, -1.8), r.at(e, k, 2)], f >= i + 2 ? "S" : "s"));
    }
    s.tube([[11.6, o.cy - 3.4], [12, o.cy], [11.6, o.cy + 3.4]], 2.2, binding("l", 2));
    s.tube([[13.2, o.cy - 1], [14.8, o.cy - 1.2]], 0.7, "n");                                                            // the shelf the arrow lies on
    if (nocked) arrow(s, r, { long: 14, plume: 4, shaft: ["w3", "w2"], feather: ["T", "n4"], head: ["l3", "l5"] });
  }, { glow: ["S"] }) });
}

// ---- MYTHRIL PRECISION BOW -- a machine: a cut riser, two short limbs, a wheel at each end that turns as the cable runs off
// it, a rod to steady it and a ring to look through, whose pin comes on when it is on the mark.
{ const o = { xs: 7, gx: 14, bend: 2.4, dip: 1.8, up: [[0, 0], [1.6, 5.6], [0.6, 9.4], [-2.4, 11.8], [-5, 12.4]] };
  const pal = { ...ramp("m", ["173E46", "2C7074", "50A89C", "92DCC2", "E2FFEE"]), ...ramp("k", ["14131E", "272638", "424258", "6A6C84", "A4A8BC"]), ...ramp("s", ["3C4458", "6C7890", "A6B4C4", "DCE8EC", "FFFFFF"]), g: "36A060", G: "9CFFB0", H: "F4FFF4" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/MythrilPrecisionBow", W: 30, H: 34, frames: 5, ticks: 9,
    ...bow(30, 34, o, pal, (s, r, p, f, nocked) => {
    const [tu, tv] = r.tip["-1"], [bu, bv] = r.tip[1];
    s.stroke([[tu + 1.6, tv + 1], [bu + 0.4, bv - 1]], "k4", { free: true });                                             // the cables, wheel to wheel
    s.stroke([[tu - 2, tv], r.nock, [bu - 2, bv]], "s4", { free: true });
    s.tube([[15, o.cy + 5], [20, o.cy + 5.6], [25.4, o.cy + 5.6]], 0.8, "k"); s.ball(26.4, o.cy + 5.6, 1.9, "m");          // the rod
    for (const e of [-1, 1]) for (const out of [-1, 1.1]) s.tube([r.at(e, 0.4, out), r.at(e, 0.7, out), r.at(e, 0.98, out * 0.6)], [[0, 0.95], [9, 0.8]], "k", { ink: 1 });           // split limbs
    s.plate([[12.4, o.cy - 7.4], [17, o.cy - 6], [16.4, o.cy - 2.4], [15.2, o.cy], [16.4, o.cy + 2.4], [17, o.cy + 6], [12.4, o.cy + 7.4], [13.4, o.cy + 3], [12.2, o.cy], [13.4, o.cy - 3]], "m", { bevel: 1, face: 3 });
    for (const v of [-4.6, 4.6]) s.ball(15, o.cy + v, 0.9, () => "k1", { ink: 0 });
    s.tube([[13.4, o.cy - 1.4], [13.4, o.cy + 1.8]], 1.6, "k");
    for (const [u, v, e] of [[tu, tv, -1], [bu, bv, 1]]) {
      const a = e * p * 2.1;
      s.ball(u, v, 3.1, ({ m, du, dv }) => { const q = mod(Math.atan2(dv, du) + a, TAU / 3); return m > 0.72 ? (-du - dv > 0.2 ? "m4" : -du - dv > -0.5 ? "m3" : "m2") : m < 0.3 ? "s4" : q < 0.62 ? "s3" : "k1"; });
    }
    const on = p >= 1; s.tube([[16, o.cy - 4.6], [19, o.cy - 4.4]], 0.6, "k");                                             // the sight
    s.oval(21, o.cy - 4.4, 2.6, 2.6, ({ m }) => (m > 0.62 ? "m4" : ""), { ink: 0 });
    s.dot(21, o.cy - 4.4, on ? "H" : "g", { free: true }); if (on) for (const [x, y] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) s.dot(21 + x, o.cy - 4.4 + y, "G", { free: true });
    if (nocked) arrow(s, r, { long: 17, shaft: ["k4", "k3"], feather: ["m4", "m3"], head: ["s3", "s5"] });
  }, { glow: ["G", "H"], bare: ["k4", "s4"] }) });
}

// ---- FROSTPIERCER -- cut out of one glacier: a limb is three crystals grown into each other, and as the string comes
// back the cold runs out along it and new ones break out of its back.
{ const o = { xs: 7, gx: 13, bend: 2.4, up: [[0, 0], [3, 4.4], [1.8, 9.4], [-2.4, 13], [-6, 14.6]] };
  const pal = { ...ramp("i", ["1E3C80", "3F7CCC", "7CC0F2", "C6F0FF", "FFFFFF"]), ...ramp("n", ["26305A", "46588C", "7488B8", "AEC4E0", "F0F8FF"]), Q: "FFFFFF", q: "9CE4FF", t: "A8E8FF" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/Frostpiercer", W: 27, H: 35, frames: 5, ticks: 9,
    ...bow(27, 35, o, pal, (s, r, p, f, nocked) => {
    string(s, r);
    const shard = (u, v, a, long, wide, mat = "i") => { const c = Math.cos(a), q = Math.sin(a), at = (t, d) => [u + t * c - d * q, v + t * q + d * c]; s.plate([at(-0.6, -wide * 0.7), at(long * 0.5, -wide), at(long, 0), at(long * 0.42, wide), at(-0.6, wide * 0.7)], mat, { bevel: 1, face: 3, tones: [5, 4, 2, 2], ink: 1 }); };
    for (const e of [-1, 1]) {
      for (const [k, a, long] of [[0.24, 0.3, 4], [0.46, 0.62, 5], [0.7, 0.95, 4]]) { const g = long * (0.35 + 0.75 * clamp(p * 1.5 - k * 0.55, 0, 1)); shard(...r.at(e, k, 1.2), e * a, g + 1.6, 1.25); }
      for (const [a, b, w] of [[0.58, 1.1, 1.7], [0.28, 0.74, 2.3], [0, 0.44, 2.4]]) { const [u, v] = r.at(e, a), [x, y] = r.at(e, b); shard(u, v, Math.atan2(y - v, x - u), Math.hypot(x - u, y - v) + 1, w); }
    }
    s.plate([[12, o.cy - 4], [15, o.cy - 3], [16.6, o.cy], [15, o.cy + 3], [12, o.cy + 4], [10.8, o.cy]], "n", { bevel: 1, face: 2 });
    for (const [x, y] of [[0, 0], [1, 0], [-1, 0], [0, 1], [0, -1], ...(p > 0.5 ? [[2, 0], [-2, 0], [0, 2], [0, -2]] : [])]) s.dot(13.5 + x, o.cy + y, Math.abs(x) + Math.abs(y) < 1 + p ? "Q" : "q");
    if (p >= 1) for (const e of [-1, 1]) { const [u, v] = r.at(e, 0.46, 7.4, 3); star(s, u, v, 1, "Q", "q"); }
    if (nocked) arrow(s, r, { long: 15, shaft: ["i4", "i3"], feather: ["i5", "i2"], head: ["i2", "Q"] });
  }, { glow: ["Q"] }) });
}

// ---- CHLOROPHYTE SNIPER BOW -- held a third of the way up, as the tall bows of the east are: one stem, still growing, with
// leaves like blades, roots at its foot, and a bulb above the hand that opens on an eye when it has somebody.
{ const o = { xs: 6, gx: 13, cy: 23.5, bend: 3, up: [[0, 0], [2, 6], [1.4, 12], [-2.6, 17.4], [-7, 20]], dn: [[0, 0], [2, 4], [0.6, 8.4], [-3, 11.4], [-7, 12.6]] };
  const pal = { ...ramp("c", ["164A1C", "2A8226", "56BE34", "9CEA58", "E4FFAC"]), ...ramp("b", ["3A2418", "664426", "946A38", "C49A58", "ECCC90"]), ...ramp("p", ["7A1C50", "C23C7C", "F274A4", "FFB4CC", "FFF0F4"]), y: "FFC830", Y: "FFF8B0" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/ChlorophyteSniperBow", W: 27, H: 40, frames: 5, ticks: 10,
    ...bow(27, 40, o, pal, (s, r, p, f, nocked) => {
    string(s, r);
    const blade = (u, v, a, long, wide) => { const c = Math.cos(a), q = Math.sin(a); s.lay((x, y) => { const t = (x - u) * c + (y - v) * q, d = -(x - u) * q + (y - v) * c + Math.sin((t / long) * Math.PI) * 0.5, w = wide * Math.pow(Math.sin(clamp(t / long, 0, 1) * Math.PI), 0.7); return t > 0 && t < long && Math.abs(d) < w ? "c" + (Math.abs(d) < 0.45 ? 2 : d < 0 ? 5 : 3) : ""; }, { ink: 1 }); };
    for (const [e, k, a, long] of [[-1, 0.34, 0.5, 6], [-1, 0.56, 0.75, 7], [-1, 0.78, 1, 5.6], [1, 0.4, 0.55, 6], [1, 0.72, 0.8, 5]]) blade(...r.at(e, k, 0.6), e * (a - p * 0.34), long + p * 0.8, 1.7);
    for (const q of [0, 1, 2]) { const [u, v] = r.at(1, 0.84 + q * 0.07, 0.6); s.tube([[u, v], [u + 1 + q * 0.4, v + 2.4], [u - 0.4 + q * 1.6, v + 4]], [[0, 0.8], [5, 0.4]], "b"); }
    limbs(s, r, [[0, 1.9], [8, 1.7], [15, 1.2], [23, 0.7]], ({ t, d, tone }, e) => (e > 0 && t > 8 ? "b" : "c") + clamp(mod(t + d, 5) < 0.9 ? tone - 1 : tone, 1, 5));
    s.tube([[12.8, o.cy - 2.6], [13.4, o.cy], [12.8, o.cy + 2.6]], 2.2, binding("b", 2.2));
    const by = o.cy - 5.4, bu = 16, w = 1.4 + p * 1.7;                                                                      // the bulb
    for (let i = 0; i < 5; i++) { const a = -Math.PI / 2 + (i * TAU) / 5; s.ball(bu + w * Math.cos(a) * 0.9, by + w * Math.sin(a) * 0.9, 1.6, ({ dv, m }) => "p" + (m > 0.8 ? 2 : dv < -0.1 ? 4 : 3), { ink: i ? 0 : 2 }); }
    if (p > 0.3) s.ball(bu, by, 1 + p * 0.7, ({ m }) => (m > 0.75 ? "y" : "Y"), { ink: 0 }); if (p >= 1) s.dot(bu + 0.5, by, "p1");
    if (nocked) arrow(s, r, { long: 15, shaft: ["b4", "b3"], feather: ["c4", "c3"], head: ["c2", "c5"] });
  }, { glow: ["Y"] }) });
}

// ---- ECLIPSE RECURVE -- one limb is the sun and the other the moon, and in front of the hand hangs the disc itself: as the
// string comes back the dark goes over it, and the full draw is the ring of fire.
{ const o = { xs: 7, gx: 13, bend: 2.2, up: [[0, 0], [2.4, 4.6], [0.4, 9.6], [-4, 12.6], [-6, 14]] };
  const pal = { ...ramp("s", ["7A2C0C", "D0661A", "FFA82C", "FFDC64", "FFF8CC"]), ...ramp("m", ["141432", "2A2C5C", "4A5290", "8894C8", "DCE6FF"]), ...ramp("k", ["0A0810", "16121E", "2A2432", "483E50", "7A6C80"]), r: "FF7A1C", R: "FFE88C", W: "FFFFF4" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/EclipseRecurve", W: 30, H: 36, frames: 5, ticks: 10,
    ...bow(30, 36, o, pal, (s, r, p, f, nocked) => {
    string(s, r, p >= 1 ? "R" : "t");
    for (const e of [-1, 1]) {
      const c = e < 0 ? "s" : "m", [u, v] = r.tip[e];
      s.tube([[u, v], [u - 0.4, v + e * 1.8], [u + 2.4, v + e * 2.6], [u + 4, v + e * 1.4]], [[0, 1], [6, 0.5]], c);      // the ears turn forward
      for (const k of [0.36, 0.58, 0.8]) { const [x, y] = r.at(e, k, 1.6); if (e < 0) s.plate([r.at(e, k - 0.07, 1.4), r.at(e, k + 0.12, 5), r.at(e, k + 0.1, 1.2)], "s", { bevel: 0.7, face: 3 }); else { const [q, w] = r.at(e, k + 0.04, 3.6); s.lay((a, b) => (Math.hypot(a - q, b - w) < 1.9 && Math.hypot(a - q + 1, b - w + 0.7) > 1.5 ? "m5" : ""), { ink: 0 }); } }
    }
    limbs(s, r, [[0, 2.2], [7, 2], [13, 1.4], [17, 0.9]], ({ tone, d }, e) => (Math.abs(d) < 0.5 ? "k3" : e < 0 ? "s" + tone : "m" + tone));
    const cu = 18.6, R0 = 4.4, off = [6.4, 4.8, 2.8, 1.2, 0][f];
    if (f >= 3) for (let i = 0; i < 12; i++) { const a = (i * TAU) / 12 + 0.12, q = R0 + (i % 2 ? 1 : 2) + (p >= 1 ? 1.2 : 0); s.stroke([[cu + R0 * Math.cos(a), o.cy + R0 * Math.sin(a)], [cu + q * Math.cos(a), o.cy + q * Math.sin(a)]], i % 2 ? "r" : "R", { free: true }); }
    s.ball(cu, o.cy, R0, ({ m, tone }) => (m > 0.84 ? (f >= 3 ? "W" : "s4") : "s" + clamp(tone + 1, 3, 5)));
    s.lay((u, v) => { const m = Math.hypot(u - cu - off * 0.8, v - o.cy + off * 0.8); return m < R0 - 0.7 && Math.hypot(u - cu, v - o.cy) < R0 + 0.3 ? "k" + (m > R0 - 1.6 ? 3 : 1) : ""; }, { ink: 0 });
    if (nocked) arrow(s, r, { long: 17, shaft: ["s4", "s3"], feather: ["m4", "m3"], head: ["s3", "W"] });
  }, { glow: ["r", "R", "W", "s5"] }) });
}

// ---- TEMPLE JUDGEMENT -- built, not made: courses of lihzahrd brick stepped into two limbs, a serpent of gold at each end, a
// sun with a face where the hand goes; its glyphs light course by course, and then the face opens its eyes.
{ const o = { xs: 7, gx: 13, bend: 2, dip: 1.4, up: [[0, 0], [2.6, 5], [1.4, 10.4], [-3, 14.4], [-6, 15.4]] };
  const pal = { ...ramp("z", ["3E1C16", "6E3620", "9C562C", "CC8444", "F2BC78"]), ...ramp("g", METAL.gold.slice(0, 5)), h: "4A2418", H: "FFB428", J: "FFF6B8", t: "F0C868" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/TempleJudgement", W: 30, H: 40, frames: 5, ticks: 10,
    ...bow(30, 40, o, pal, (s, r, p, f, nocked) => {
    string(s, r);
    for (const e of [-1, 1]) {
      const [u, v] = r.tip[e];                                                                                              // the serpent
      s.tube([r.at(e, 0.84), [u, v], [u + 1.6, v + e * 2.4], [u + 5, v + e * 1.8]], [[0, 1.2], [4, 1.2], [8, 1.5]], "g"); s.plate([[u + 4, v + e * 3], [u + 8, v + e * 1.8], [u + 7, v + e * 0.4], [u + 4, v + e * 0.4]], "g", { bevel: 0.9, face: 3 }); s.dot(u + 5, v + e * 1.8, p >= 1 ? "J" : "h");
      [[0.76, 2.2], [0.56, 2.8], [0.34, 3.2], [0.13, 3.2]].forEach(([k, w], i) => {
        const [x, y] = r.at(e, k), top = y - 2.1, low = y + 2.1;
        s.plate([[x - w, top], [x + w + 0.8, top], [x + w + 0.8, low], [x - w, low]], "z", { bevel: 1, face: ({ u: a, v: b }) => "z" + (mod(Math.floor(a) + Math.floor(b), 5) ? 3 : 2), ink: 2 });
        const lit = f >= 4 - i ? "J" : f >= 3 - i ? "H" : "h";
        const g = [[[0, -1], [0, 0], [1, 0], [-1, 0]], [[-1, -1], [1, -1], [0, 0], [0, 0.9]], [[-1, 0], [0, 0], [1, 0], [1, -1]], [[-1, -1], [0, -1], [1, 0], [0, 0.9]]][i];
        for (const [dx, dy] of g) s.dot(x + 0.4 + dx, y + 0.2 + dy * -e, lit);
      });
    }
    for (let i = 0; i < 10; i++) { const a = (i * TAU) / 10, q = i % 2 ? 5 : 6.2; s.plate([[15 + 3.4 * Math.cos(a - 0.3), o.cy + 3.4 * Math.sin(a - 0.3)], [15 + q * Math.cos(a), o.cy + q * Math.sin(a)], [15 + 3.4 * Math.cos(a + 0.3), o.cy + 3.4 * Math.sin(a + 0.3)]], "g", { bevel: 0.7, face: 3, ink: 1 }); }
    s.ball(15, o.cy, 3.9, "g", { bulge: 0.8 });
    if (nocked) arrow(s, r, { long: 17, shaft: ["z4", "z3"], feather: ["g4", "g3"], head: ["g3", "J"] });
    for (const q of [13.4, 16.6]) { s.dot(q, o.cy - 1.4, p >= 1 ? "J" : "z1"); if (p >= 1) s.dot(q, o.cy - 2.4, "H"); }
    s.stroke([[14, o.cy + 2], [16.4, o.cy + 2]], "z1");
  }, { glow: ["H", "J"] }) });
}

// ---- DRAGONBONE BOW -- a spine with its spurs, and the skull still on it, looking where it is pointed: it opens its jaws as the
// string comes back, and what is down there begins to burn.
{ const o = { xs: 7, gx: 13, bend: 2.8, up: [[0, 0], [2.4, 4.6], [1.6, 9.6], [-2.4, 13.6], [-6, 15.2]] };
  const pal = { ...ramp("b", BONE), ...ramp("k", ["1C1420", "3A2A34", "5E4648", "8C6C64", "BC9C88"]), e: "1E8C9C", E: "5CF0E8", W: "F0FFFC", n: "2C1C2C" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/DragonboneBow", W: 33, H: 38, frames: 5, ticks: 9,
    ...bow(33, 38, o, pal, (s, r, p, f, nocked) => {
    string(s, r, p >= 1 ? "E" : "t");
    for (const e of [-1, 1]) {
      const [u, v] = r.tip[e]; s.tube([r.at(e, 0.86), [u, v], [u + 1, v + e * 2.2]], [[0, 1.2], [5, 0.5]], "b");
      for (let i = 5; i >= 0; i--) {
        const k = 0.2 + i * 0.135, [x, y] = r.at(e, k), w = 2.3 - i * 0.18, a = r.way(e, k);
        s.tube([r.at(e, k, w * 0.5), r.at(e, k + 0.03, w + 1.6), r.at(e, k + 0.1, w + 3.2 - i * 0.2)], [[0, 1.05], [3, 0.7], [5, 0.35]], "b");      // a spur
        s.lay((q, z) => { const t = (q - x) * Math.cos(a) + (z - y) * Math.sin(a), d = -(q - x) * Math.sin(a) + (z - y) * Math.cos(a), l = -(q - x) - (z - y); return Math.abs(t) < 1.5 && Math.abs(d) < w ? "b" + (l > w * 0.8 ? 5 : l > 0 ? 4 : l > -w * 0.8 ? 3 : 2) : ""; }, { ink: 2 });
      }
    }
    s.tube([[12.4, o.cy - 3], [13, o.cy], [12.4, o.cy + 3]], 2.2, binding("k", 2.2));
    const open = 0.05 + p * 0.36, hub = [16, o.cy + 0.5], turn = (list, a) => list.map(([x, y]) => [hub[0] + x * Math.cos(a) - y * Math.sin(a), hub[1] + x * Math.sin(a) + y * Math.cos(a)]);
    if (p > 0.3) s.lay((u, v) => { const x = u - hub[0], y = Math.abs(v - hub[1]); return x > 0 && x < 9 && y < x * Math.tan(open * 0.95) ? (x < 2 + p * 3.4 ? "W" : x < 4 + p * 4 ? "E" : "e") : ""; }, { ink: 0 });
    s.plate(turn([[-0.6, 0.2], [9.6, 0.6], [10.4, 2], [6, 3.2], [1, 3.6], [-1.4, 2.4]], open), "b", { bevel: 1, face: 3 });                       // the jaw below
    if (nocked) arrow(s, r, { long: 19, shaft: ["k5", "k4"], feather: ["E", "e"], head: ["b3", "W"] });
    s.tube(turn([[0, -3.8], [-3, -6.4], [-3.4, -9.4]], -open * 0.4), [[0, 1.3], [5, 0.9], [8, 0.4]], "k");                                          // a horn
    s.plate(turn([[-1.8, 0.2], [-2, -3.4], [1, -5.4], [4.6, -4.8], [7, -3], [11.4, -2.4], [12.4, -0.6], [10.8, 0.4]], -open), "b", { bevel: 1.05, face: ({ u, v }) => "b" + (u + v < hub[0] + hub[1] - 0.5 ? 4 : 3) });
    for (const x of [3, 5, 7, 9]) { s.dot(...turn([[x, 0.8]], -open)[0], "b5", { free: true }); if (p > 0.3) s.dot(...turn([[x + 1, 0]], open)[0], "b5", { free: true }); }
    for (const [x, y] of [[2, -2.6], [3, -2.6], [2, -1.8]]) s.dot(...turn([[x, y]], -open)[0], "n"); s.dot(...turn([[2.6, -2.4]], -open)[0], p > 0.3 ? "W" : "E"); s.dot(...turn([[10, -1.6]], -open)[0], "n");
  }, { glow: ["E", "W"] }) });
}

// ---- CELESTIAL HORIZON -- a piece of the night in a silver frame. The four stars set in it are the four pillars'; they come
// out one by one as it is drawn, the line between them is a constellation, and the rings round the hand turn.
{ const o = { xs: 7, gx: 14, bend: 3.2, up: [[0, 0], [2.8, 5.4], [1.8, 11], [-2.6, 15.6], [-7, 17]] };
  const pal = { ...ramp("n", ["0E1238", "1C2766", "304298", "5C78CC", "A4C4F4"]), ...ramp("s", ["46506E", "7E8CAC", "BCC8DC", "ECF4FC", "FFFFFF"]), a: "8A4418", A: "FFA040", b: "1A7A60", B: "50F0C0", c: "8A3A78", C: "FF90E0", d: "3A5E9E", D: "80D0FF", W: "FFFFFF", l: "8CA8F0", t: "A8D8FF" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/CelestialHorizon", W: 31, H: 40, frames: 5, ticks: 9,
    ...bow(31, 40, o, pal, (s, r, p, f, nocked) => {
    string(s, r);
    limbs(s, r, [[0, 1.9], [6, 2.9], [12, 2.4], [19, 0.9]], ({ d, r: w, t }, e) => (Math.abs(d) > w - 0.95 ? "s" + (-e * d < 0 ? 4 : 2) : "n" + clamp(1 + Math.floor(t / 5.5), 1, 3)));
    for (const e of [-1, 1]) { const [u, v] = r.tip[e]; s.plate([[u - 1.4, v + e * -0.6], [u + 1, v + e * 2.8], [u + 2.2, v - e * 0.8]], "s", { bevel: 0.8, face: 4 }); }
    const stars = [[1, 0.36, "b", "B"], [-1, 0.36, "a", "A"], [1, 0.74, "d", "D"], [-1, 0.74, "c", "C"]];
    for (const e of [-1, 1]) for (const [k, q] of [[0.2, 0.6], [0.52, -0.8], [0.6, 0.6], [0.88, 0]]) s.dot(...r.at(e, k, q), "l");
    if (f >= 2) { s.stroke([r.at(1, 0.36), r.at(-1, 0.36)].slice(0, 0).concat([r.at(-1, 0.36), r.at(-1, f >= 4 ? 0.74 : 0.5)]), "l"); s.stroke([r.at(1, 0.36), r.at(1, f >= 3 ? 0.74 : 0.5)], "l"); }
    stars.forEach(([e, k, dim, lit], i) => { const [u, v] = r.at(e, k, 0.2); if (f > i) { star(s, u, v, f >= 4 ? 2 : 1, "W", lit); if (f >= 4) for (const [x, y] of [[1, 1], [-1, -1], [1, -1], [-1, 1]]) s.dot(u + x, v + y, lit); } else s.dot(u, v, dim); });
    const ring = (ru, rv, a, key, low) => s.lay((u, v) => { const x = (u - 15) * Math.cos(a) + (v - o.cy) * Math.sin(a), y = -(u - 15) * Math.sin(a) + (v - o.cy) * Math.cos(a), m = Math.hypot(x / ru, y / rv), g = 0.75 / Math.max(1.2, Math.min(ru, rv)); return Math.abs(m - 1) < g ? (u + v < 15 + o.cy ? key : low) : ""; }, { ink: 1 });
    ring(5.6, 5.6, 0, "s4", "s2"); ring(5.6, 1.6 + 3 * Math.abs(Math.cos(p * 2.4)), -0.7 + p * 1.5, "s5", "s3");
    s.ball(15, o.cy, 1.9, ({ tone }) => "n" + clamp(tone + 1, 3, 5));
    if (nocked) arrow(s, r, { long: 18, shaft: ["s4", "s3"], feather: ["D", "n4"], head: ["C", "W"] });
  }, { glow: ["A", "B", "C", "D", "W"] }) });
}

// ---- ETERNAL HORIZON -- day above and night below, and the line between them runs through the hand. Drawing it is the dawn: the
// sun comes up over that line, and under it, in the dark, so does its reflection.
{ const o = { xs: 7, gx: 14, bend: 3, up: [[0, 0], [1.4, 5], [2.4, 10.4], [-1.4, 15.6], [-7, 16.8]], dn: [[0, 0], [1.4, 5], [2.4, 10.4], [-1.4, 15.6], [-7, 16.8]] };
  const pal = { ...ramp("y", ["8C4A24", "D08C3C", "F8CC70", "FFF0B8", "FFFFF4"]), ...ramp("v", ["120828", "2C1458", "54289C", "8E54E0", "D0A4FF"]), ...ramp("i", ["7C6448", "B89C6C", "E8D4A0", "FFF6D8", "FFFFFF"]), o: "FF8C30", O: "FFD868", W: "FFFFF0", q: "7A3CE8", Q: "D8A8FF" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/EternalHorizon", W: 34, H: 41, frames: 5, ticks: 10,
    ...bow(34, 41, o, pal, (s, r, p, f, nocked) => {
    string(s, r, p >= 1 ? "W" : "t");
    const line = Math.floor(o.cy) + 0.5, cu = 20, R0 = 5.4, up = [-3.4, -2, 0.4, 2.8, 5.2][f];
    // the sun over the line, the other one under it
    if (f >= 3) for (let i = 1; i < 6; i++) { const a = -(i * Math.PI) / 6, q = R0 + 1.2 + (i % 2) * 1.4 + (p >= 1 ? 1.4 : 0), m = R0 + 0.8; s.stroke([[cu + m * Math.cos(a), line + m * Math.sin(a)], [cu + q * Math.cos(a), line + q * Math.sin(a)]], i % 2 ? "O" : "o", { free: true }); }
    s.lay((u, v) => { const m = Math.hypot(u - cu, v - line - (R0 - up) * 0.9 + 0.2); return v < line - 0.4 && m < R0 ? (m < R0 * 0.5 ? "W" : m < R0 * 0.8 ? "O" : "o") : ""; }, { ink: 0 });
    s.lay((u, v) => { const m = Math.hypot(u - cu, v - line + (R0 - up) * 0.9 - 0.2); return v > line + 0.6 && m < R0 && (mod(Math.floor(v), 2) || m < R0 * 0.55) ? (m < R0 * 0.45 ? "Q" : m < R0 * 0.8 ? "q" : "v3") : ""; }, { ink: 0 });
    for (const e of [-1, 1]) {
      const c = e < 0 ? "y" : "v", [u, v] = r.tip[e];
      s.tube([r.at(e, 0.9), [u, v], [u - 0.2, v + e * 1.8], [u + 2.4, v + e * 2.8]], [[0, 1.3], [6, 0.5]], c);
      s.plate([r.at(e, 0.42, 1.6), r.at(e, 0.62, 4.6), r.at(e, 0.72, 1.4)], c, { bevel: 0.9, face: 3 });                       // a fin on the shoulder
    }
    limbs(s, r, [[0, 2], [9, 2.6], [14, 1.9], [21, 0.9]], ({ d, r: w, tone, t }, e) => (e < 0 ? (Math.abs(d) < 0.7 && t > 3 && t < 16 ? "y" : "i") : Math.abs(d) < 0.7 && t > 3 && t < 16 ? "v" : "v") + clamp(e > 0 && Math.abs(d) < 0.7 && t > 3 && t < 16 ? 5 : tone, 1, 5));
    for (let i = 0; i < f; i++) { s.dot(...r.at(-1, 0.24 + i * 0.15, 0), "W"); s.dot(...r.at(1, 0.24 + i * 0.15, 0), "Q"); }
    s.plate([[11.6, line - 3.4], [16.4, line - 3.4], [17.4, line], [16.4, line + 3.4], [11.6, line + 3.4], [12.4, line]], "y", { bevel: 1, face: ({ v }) => (v < line ? "y4" : "v3") });
    s.stroke([[12, line], [f ? 31 : 27, line]], (j) => (j > 5 ? (j % 2 && !f ? "o" : "O") : "W"), { free: true });
    if (nocked) arrow(s, r, { long: 20, shaft: ["W", "O"], feather: ["y4", "v4"], head: ["O", "W"] });
  }, { glow: ["o", "O", "W", "q", "Q"], bare: ["O"] }) });
}

module.exports = { name: "ArcherBows", sprites };
