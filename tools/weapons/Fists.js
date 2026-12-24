// The Fighter's fists, drawn again (D-078, 2026-12-24): thirteen hands, and each one's shape says how
// it fights -- the rope of muay thai, a boxing glove, one iron block, a thumb with a coin on it, claws,
// a boulder full of lava, a mouth, a hammer of ice, a wing of light, a hand half gone into shadow, two
// stiff fingers, an open palm with a sphere in it, a fist with a crown of blades.
//
// One drawing, three pictures of it:
//   <Name>.png        the item: the gauntlet with its cuff, punching right (4 frames)
//   <Name>_Worn.png   the hand alone, as big as a hand: what each arm wears (4 frames; WornFist)
//   <Name>_Punch.png  the punch it throws, knuckles up (1 frame)
// A design draws round its WRIST: u goes to the knuckles (10 is their front), v to the thumb's side;
// `q.k` is the size of that picture and `q.kind` which one it is ("item", "worn", "punch").
//
// FRAMES THAT MEAN SOMETHING (the code picks them; on the shelf they turn): Iron Knuckles, breaths held;
// Molten, how hot; Hallowed, how long the row of flashes is; Eternal Fury, how many pairs of arms.
"use strict";
const F = require("../weapon-forge.js");
const { K, METAL, ramp, mod } = F;

// (the wrist of every worn hand is at the same place, which is where WornFist puts the arm's end)
const ITEM = { W: 20, H: 18 }, WORN = { W: 17, H: 16, wrist: [4.5, 9] }, PUNCH = 18;
const sprites = [];

// A forge seen from the wrist: every part's measures times k, from (u0, v0).
function part(s, u0, v0, k, kind) {
  const p = (pts) => pts.map(([u, v]) => [u0 + u * k, v0 + v * k]);
  const r = (x) => (typeof x === "number" ? Math.max(0.55, x * k) : x.map(([t, w]) => [t * k, w * k]));
  const q = {
    s, k, kind,
    tube: (pts, w, m, o) => (s.tube(p(pts), r(w), m, o), q),
    ball: (u, v, w, m, o) => (s.ball(u0 + u * k, v0 + v * k, Math.max(0.7, w * k), m, o), q),
    plate: (pts, m, o = {}) => (s.plate(p(pts), m, o), q),
    stroke: (pts, key, o) => (s.stroke(p(pts), key, o), q),
    dot: (u, v, key, o = { free: true }) => (s.dot(u0 + u * k, v0 + v * k, key, o), q),
    lay: (fn, o) => (s.lay((u, v, x, y) => fn((u - u0) / k, (v - v0) / k, x, y), o), q),
  };
  return q;
}

// path: the item's; ticks: how long each frame shows on the shelf; draw(q, f, kind); o.glow: the keys that
// shine; o.at: where the wrist is and how big the hand (k) in the item, the worn hand and the punch.
function fist({ path, ticks }, pal, o, draw) {
  const base = { ticks, palette: pal, dark: o.dark || "14101A", glow: o.glow, ol: o.ol, rim: o.rim };
  const at = o.at || {};
  const item = (f) => { const s = F.flat(ITEM.W, ITEM.H, pal); draw(part(s, ...(at.item || [7, 9.5]), at.ik || 1, "item"), f, "item"); return s.g; };
  const worn = (f) => { const s = F.flat(WORN.W, WORN.H, pal); draw(part(s, ...WORN.wrist, at.wk || 0.74, "worn"), f, "worn"); return s.g; };
  const punch = () => { const s = F.flat(PUNCH, PUNCH, pal, { up: true }); draw(part(s, ...(at.punch || [4, 9]), at.pk || 1.05, "punch"), at.pf || 0, "punch"); return s.g; };
  sprites.push({ path, W: ITEM.W, H: ITEM.H, frames: 4, ...base, draw: item });
  sprites.push({ path: `${path}_Worn`, W: WORN.W, H: WORN.H, frames: 4, ...base, ticks: 0, draw: worn });
  sprites.push({ path: `${path}_Punch`, W: PUNCH, H: PUNCH, frames: 1, ...base, ticks: 0, glow: null, light: o.glow, draw: punch });
}

// ---- the pieces most hands are made of ---------------------------------------------------------------

// The back of the hand: a rounded plate from the wrist to the knuckles.
const back = (q, m, o = {}) => q.plate([[-0.6, -2.7], [2, -3.7], [6, -4.4], [7.4, -3.6], [7.4, 3.8], [5.5, 4.2], [1.5, 3.4], [-0.6, 2.6]], m, { bevel: 1.05 * Math.max(0.8, q.k), ...o });
// Four fingers folded down: the knuckles in front.
const fingers = (q, m, o = {}) => { const { from = 6.2, to = 9.2, r = 1.18, n = 4, gap = 2.12 } = o; for (let i = 0; i < n; i++) { const v = (i - (n - 1) / 2) * gap - 0.1; q.tube([[from, v], [to - (i === 0 || i === n - 1 ? 0.5 : 0), v * 0.98]], r, m, { ink: q.kind === "worn" ? 1 : 2 }); } return q; };
const thumb = (q, m, o = {}) => q.tube(o.path || [[1.2, 3.6], [4, 5], [7, 4.5]], o.r || 1.25, m, { ink: 2 });
// The cuff: a cone that opens back toward the elbow (the flying punch has none).
const cuff = (q, m, o = {}) => (q.kind === "punch" ? q : q.plate([[-(o.long || 5.4) * (q.kind === "worn" ? 0.75 : 1), -(o.flare || 4)], [0.4, -3], [0.4, 3], [-(o.long || 5.4) * (q.kind === "worn" ? 0.75 : 1), o.flare || 4]], m, { bevel: 1 }));
const band = (q, u, half, m, o = {}) => q.tube([[u, -half], [u, half]], o.r || 0.9, m, { ink: 1, ...o });

// ---- PADDED FISTS: the rope of muay thai -- hemp wound round the hand, its coils heaped on the
// knuckles, the wrap going up the forearm, its loose end in the wind (FLURRY; fist, elbow, knee).
{ const pal = { ...ramp("c", ["54402E", "86694A", "B8976A", "DDC190", "F4E4BC"]), ...ramp("r", ["5E3A26", "935F36", "C28B4C", "E6B970", "FBE2A6"]), ...ramp("k", ["5A1620", "8E2430", "C23E3E", "E87862"]), W: "FFF8E4" };
  const END = [[[-4, 3.4], [-6, 5], [-7, 4.4]], [[-4, 3.4], [-6, 4.4], [-7.4, 3.2]], [[-4, 3.4], [-6, 4], [-7.2, 5]], [[-4, 3.4], [-6, 5.2], [-7, 6]]];
  fist({ path: "Content/Items/Weapons/Fighter/PaddedFists", ticks: 9 }, pal, { glow: "W", dark: "241814" }, (q, f, kind) => {
    if (kind !== "punch") {
      q.tube([[-6, 0], [0, 0]], 2.9, "c");
      for (let u = -5; u < 0; u += 1.7) q.stroke([[u, -3], [u + 1.2, 3]], "c2");
      q.tube(END[f].map(([u, v]) => [u, v]), 0.7, "k", { top: 4 });
    } else q.tube([[-2.5, 3], [-3.4, 5]], 0.7, "k", { top: 4 });
    back(q, "c", { face: 3 });
    q.stroke([[0.8, 2.4], [3.6, -3]], "c2");
    q.stroke([[2.8, 3.2], [5, -1.4]], "c2");
    thumb(q, "c");
    // the coils: three thick turns of rope across the knuckles, its strands lying slantwise
    for (let i = 0; i < 3; i++) q.tube([[5 + i * 1.9, -4.5 + i * 0.25], [5.7 + i * 1.9, 0], [5 + i * 1.9, 4.2 - i * 0.25]], 1.15, ({ t, d, tone }) => "r" + Math.max(1, Math.min(5, (tone > 3 ? 4 : tone) + (mod(t - d, 3) < 1 * q.k ? -1 : 0) + (i === 2 ? 1 : 0))), { ink: 2 });
    band(q, 0.4, 3, "k", { top: 4 });
    q.dot(kind === "worn" ? 8.6 : 9.4, -2.4 + f * 1.4, "W", {}); }); }

// ---- TRAINING GAUNTLET: a boxing glove, round and shining, laced white cuff (FOOTWORK; boxing).
{ const pal = { ...ramp("r", ["4A0E20", "86182A", "C42A34", "EE5648", "FFA088"]), ...ramp("w", ["6A7088", "A2AABC", "D6DCE4", "F6F8FA", "FFFFFF"]), ...ramp("g", ["7A4A18", "C48A2A", "F4C84C", "FFF0A4"]), W: "FFFFFF" };
  fist({ path: "Content/Items/Weapons/Fighter/TrainingGauntlet", ticks: 9 }, pal, { glow: "W", dark: "1C0812" }, (q, f, kind) => {
    cuff(q, "w", { flare: 3.6, long: 5.6 });
    if (kind === "item") for (let i = 0; i < 3; i++) { q.stroke([[-4.6 + i * 1.6, -1.6], [-3.6 + i * 1.6, 0.4]], "r3"); q.stroke([[-3.6 + i * 1.6, -1.6], [-4.6 + i * 1.6, 0.4]], "r3"); }
    q.tube([[0, -0.4], [3, -0.5]], 3.8, "r", { ink: 2 });
    q.ball(5.6, -0.4, 4.9, "r", { ink: 1 });
    q.tube([[0.8, 3.4], [4, 5.2], [6.4, 4.2]], 1.7, "r", { ink: 3 });
    band(q, -0.4, 3.2, "g", { top: 4 });
    // its shine goes round it
    const S = [[4, -3.4], [5, -3.8], [6, -3.6], [5, -3.8]][f];
    q.dot(S[0], S[1], "W"); q.dot(S[0] + 1.1, S[1] + 0.3, "W");
    if (kind !== "worn") { q.stroke([[7.4, -2.4], [8.2, 0], [7.4, 2.2]], "r2"); } }); }

// ---- IRON KNUCKLES: one block of iron across the whole hand (THROUGH; one punch). Its frames are the
// BREATHS held: the three bars cut in the block fill with light, one by one.
{ const pal = { ...ramp("i", METAL.iron), ...ramp("l", METAL.leather), ...ramp("b", METAL.bronze), E: "3A3848", H: "FFD27A", W: "FFF6D8" };
  fist({ path: "Content/Items/Weapons/Fighter/IronKnuckles", ticks: 14 }, pal, { glow: "HW", dark: "15121E", at: { pf: 0 } }, (q, f, kind) => {
    cuff(q, "l", { flare: 3.8 });
    if (kind === "item") for (const u of [-4, -2]) band(q, u, 3.4, "b", { r: 0.7, top: 4 });
    back(q, "l");
    thumb(q, "l");
    q.plate([[1.4, -3.4], [5, -4], [5, 3.6], [1.4, 3]], "i", { bevel: 1 });
    // the block
    q.plate([[5, -5.4], [9.4, -5.4], [10.6, -4.2], [10.6, 4], [9.4, 5.2], [5, 5.2]], "i", { bevel: 1.2, tones: [6, 5, 2, 1], face: ({ u }) => "i" + (u > 8.6 ? 4 : 3) });
    for (let i = 0; i < 3; i++) { const v = -3 + i * 3, on = f > 2 - i; q.stroke([[6.4, v], [9.2, v]], on ? (f === 3 ? "W" : "H") : "E"); }
    q.dot(3, -2, "i5"); q.dot(3, 1.8, "i2"); }); }

// ---- PROSPECTOR'S GAUNTLETS: a miner's glove with the thumb up and a coin on it, always turning
// (GOLD FEVER; the coin in the air).
{ const pal = { ...ramp("l", ["2A1810", "553018", "885426", "B47E3C", "DCAE68"]), ...ramp("y", ["6A3410", "B06E1C", "ECB030", "FFE074", "FFFBD0"]), G: "FFF0A0" };
  const COIN = [1.9, 1.2, 0.35, 1.2], UP = [0, -0.8, -1.4, -0.8];
  fist({ path: "Content/Items/Weapons/Fighter/ProspectorsGauntlets", ticks: 7 }, pal, { glow: "G", dark: "1C0E08", at: { item: [7, 11.2], punch: [3, 10], pk: 0.95 } }, (q, f, kind) => {
    cuff(q, "l", { flare: 3.7 });
    if (kind === "item") for (let i = 0; i < 3; i++) q.dot(-4.6 + i * 1.8, -2.6 + i * 0.4, "y3");
    back(q, "l");
    fingers(q, "l", { to: 8.8 });
    // knuckles of gold
    for (let i = 0; i < 4; i++) q.ball(8, (i - 1.5) * 2.12, 1.05, "y", { top: 4, ink: 1 });
    // the thumb on the near side, and the coin over it
    q.tube([[2.2, -3], [3.9, -4.7], [5.2, -4.8]], 1.2, "l", { ink: 2 });
    const cu = 6.2, cv = -8.6 + UP[f] * 0.6;
    q.lay((u, v) => { const x = (u - cu) / Math.max(0.75, COIN[f] * 1.15), y = (v - cv) / 2.1, m = Math.hypot(x, y); return m > 1 ? "" : m > 0.62 ? (x + y < 0 ? "y4" : "y2") : f === 2 ? "G" : x + y < -0.2 ? "y5" : "y3"; }, { ink: 0 });
    if (f === 0) q.dot(cu - 1, cv - 1, "G"); }); }

// ---- THORNFIST GAUNTLETS: three long thorns off the back of the hand, bound in vine (BRAMBLE; claws
// that climb).
{ const pal = { ...ramp("w", ["2C1C14", "54361F", "86602E", "B48C48", "D8BC78"]), ...ramp("v", ["16321E", "2C5A24", "508A2C", "8ABE42", "CDEB7C"]), ...ramp("t", ["6E5A34", "B09C5C", "E8DCA2", "FFFCE0"]), S: "DCFF7C" };
  const SP = [[-3, -5], [2, -6], [-1, -6], [4, -5.6]];
  fist({ path: "Content/Items/Weapons/Fighter/ThornfistGauntlets", ticks: 8 }, pal, { glow: "S", dark: "120E08", at: { item: [5.6, 9.6], wk: 0.7, punch: [2.4, 9], pk: 0.95 } }, (q, f, kind) => {
    cuff(q, "v", { flare: 3.8, long: 4.6 });
    back(q, "w", { face: ({ u, v }) => (mod(u - v * 0.8, 4) < 1 ? "v3" : "w3") });
    fingers(q, "w", { to: 8.2 });
    thumb(q, "w", { path: [[1.2, 3.6], [4, 4.9], [6.4, 4.5]] });
    // the thorns: they come off the back of the hand and curve in
    for (let i = 0; i < 3; i++) { const v = -3.3 + i * 2.9; q.tube([[3.2, v - 0.4], [8, v - 0.9 + i * 0.2], [13.4, v + 0.5 - i * 0.2]], [[0, 1.25], [6, 0.95], [10.4, 0.35]], ({ t, tone }) => (t < 2.4 * q.k ? "v" + Math.min(5, tone) : "t" + Math.max(1, Math.min(4, tone - 0))), { ink: 2, top: 4 }); }
    q.dot(SP[f][0] + 2, SP[f][1], "S"); }); }

// ---- MOLTEN KNUCKLES: a boulder for a fist, split by what is inside it (HEAT; the rain of blows). Its
// frames are the HEAT: dark, red, orange, white.
{ const pal = { ...ramp("o", ["180E16", "33202A", "583A3C", "866056", "B89078"]), D: "4A1410", R: "D8341C", O: "FF8A26", Y: "FFD45C", W: "FFFBE0" };
  const HEAT = [["D", "D", "R"], ["R", "R", "O"], ["O", "O", "Y"], ["Y", "Y", "W"]];
  const ROCK = [[0.4, -3], [2.4, -4.8], [5.2, -4.4], [7, -5.6], [9.8, -4.4], [10.8, -1.4], [10.2, 1.6], [10.6, 3.6], [8, 5.4], [5, 4.6], [2.6, 5], [0.4, 3]];
  // two great cracks that part the rock in four, and one small
  const CRACK = [[[0.6, 1], [3.4, 0.4], [5.4, -0.8], [7.6, 0.4], [10.4, -0.4]], [[5.4, -0.8], [5, -2.8], [6, -4.6]], [[7.6, 0.4], [7, 2.4], [8, 4.8]]];
  fist({ path: "Content/Items/Weapons/Fighter/MoltenKnuckles", ticks: 11 }, pal, { glow: ["R", "O", "Y", "W"], dark: "120810", at: { item: [6.6, 10], punch: [3.2, 9], pf: 2 } }, (q, f, kind) => {
    const [deep, line, hot] = HEAT[f];
    // the flames first: they stand behind the rock
    if (f >= 2) { const H = f === 3 ? [2.6, 4.4, 3] : [1.2, 2.6, 1.6]; H.forEach((h, i) => { const u = 2.6 + i * 2.8; q.tube([[u, -3.6], [u - 0.8, -4.4 - h * 0.6], [u - 1.6, -4.6 - h]], [[0, 1.2], [h * 0.7, 0.8], [h + 1.4, 0.3]], ({ t }) => (t < 1.8 * q.k ? "Y" : "O"), { ink: 0 }); }); }
    cuff(q, "o", { flare: 3.6, long: 4.8 });
    if (kind !== "punch") band(q, -2.4, 3.2, () => deep, { r: 0.7, ink: 0 });
    q.plate(ROCK, "o", { bevel: 1.3, face: ({ u, v, deep: d }) => (f === 3 && d > 2.8 ? "O" : "o" + (v < -0.4 ? (u < 5.4 ? 4 : 3) : u < 7.4 ? 3 : 2)) });
    for (const c of CRACK) q.stroke(c, line);
    q.dot(5.4, -0.8, hot); q.dot(7.6, 0.4, hot); }); }

// ---- BLOODFEAST GAUNTLETS: the hand is a mouth (FEAST; it grabs, and it bites). It opens and shuts.
{ const pal = { ...ramp("f", ["2A0614", "560E22", "8C1A2C", "C43A3E", "EE7A64"]), ...ramp("b", METAL.bone), M: "16040C", T: "FFF6E2", E: "FFD23C", V: "FF3A48", B: "D41A2C" };
  const OPEN = [0.42, 0.62, 0.42, 0.12];
  fist({ path: "Content/Items/Weapons/Fighter/BloodfeastGauntlets", ticks: 8 }, pal, { glow: ["E", "V"], dark: "17040C", at: { item: [6.6, 9.6], punch: [3, 9], pf: 1, wk: 0.72 }, ol: { T: "f1" } }, (q, f, kind) => {
    const a = OPEN[f];
    cuff(q, "b", { flare: 3.9 });
    if (kind === "item") for (const u of [-3.8, -1.8]) band(q, u, 3.2, "b", { r: 0.6, top: 3 });
    // the throat, then the two jaws either side of it
    q.ball(4, 0, 3.6, () => "M", { ink: 0 });
    const jaw = (side) => {
      const c = Math.cos(a * side), s = Math.sin(a * side), at = (u, v) => [1.4 + u * c - v * s, side * 0.5 + u * s + v * c];
      q.tube([at(-0.6, side * 1.5), at(3.6, side * 2.3), at(8.4, side * 0.9)], [[0, 2.1], [4, 2.05], [9, 1]], "f", { ink: 1 });
      for (let i = 0; i < (kind === "worn" ? 3 : 4); i++) q.tube([at(3 + i * (kind === "worn" ? 2.4 : 1.8), side * 0.5), at(3.3 + i * (kind === "worn" ? 2.4 : 1.8), -side * (f === 3 ? 0.4 : 0.9))], [[0, 0.75], [1.4, 0.35]], () => "T", { ink: 0 });
    };
    jaw(1); jaw(-1);
    q.dot(3.6, -3.4 - a, "E"); q.dot(4.6, -3.3 - a, "E");
    if (kind !== "worn") { q.dot(1.8, -2.6, "V"); q.dot(0.8, -1.8, "V"); }
    if (f < 3) q.dot(9 - f * 0.4, 4.4 + a * 3 + f * 0.4, "B"); }); }

// ---- MYTHRIL BRAWLERS: a hammer of mythril, flat in front, ice growing off its back (ICICLES; the
// punch into the ground).
{ const pal = { ...ramp("m", ["12302E", "1E5A50", "3A8E74", "72C49A", "BCECC4"]), ...ramp("i", ["2E5EA8", "5EA8E0", "A2E0FA", "E2FAFF", "FFFFFF"]), W: "FFFFFF" };
  fist({ path: "Content/Items/Weapons/Fighter/MythrilBrawlers", ticks: 9 }, pal, { glow: "W", dark: "0A181E", at: { item: [6.4, 11], punch: [3.2, 9], pk: 1 } }, (q, f, kind) => {
    // the crystals, behind
    const G = [0, 0.5, 1, 0.5][f];
    for (const [u, v, h, l] of [[1.6, -3, 3.2, -1.6], [4.4, -3.6, 5 + G, -0.8], [7.2, -3.8, 3.4 + G * 0.6, 0.6]]) q.tube([[u, v], [u + l * 0.5, v - h * 0.6], [u + l, v - h]], [[0, 1.5], [h * 0.6, 1.2], [h + 0.4, 0.3]], "i", { ink: 1 });
    cuff(q, "m", { flare: 4 });
    if (kind === "item") band(q, -2.6, 3.4, "i", { r: 0.7, top: 3 });
    q.plate([[-0.4, -3.2], [6, -4], [6, 3.8], [-0.4, 3.2]], "m", { bevel: 1.1 });
    thumb(q, "m", { path: [[1.2, 3.8], [3.6, 4.8], [5.6, 4.6]] });
    // the face of the hammer
    q.plate([[5.8, -5], [10.4, -5], [10.4, 4.8], [5.8, 4.8]], "m", { bevel: 1.2, face: ({ u }) => "m" + (u > 8.8 ? 4 : 3) });
    for (let i = 0; i < 3; i++) q.stroke([[6.6, -2.6 + i * 2.5], [9.4, -2.6 + i * 2.5]], "m1");
    q.plate([[2, -1.6], [3.4, -2.4], [4.6, -1.2], [3.6, 0.8], [2.2, 0.4]], "i", { bevel: 0.8, ink: 1 });
    q.dot(4.4 - 0.6, -7.2 - G, "W"); }); }

// ---- HALLOWED KNUCKLES: a slim white gauntlet with a wing at the wrist (RADIANCE; the exact flash).
// Its frames are the ROW of flashes: the feathers light, one by one.
{ const pal = { ...ramp("w", ["5A4E7A", "9488B4", "CCC6DE", "F2EEF8", "FFFFFF"]), ...ramp("g", METAL.gold), ...ramp("p", ["7A2A6A", "C4549C", "F492C4", "FFD0E4"]), L: "FFE67A", W: "FFFDF0" };
  fist({ path: "Content/Items/Weapons/Fighter/HallowedKnuckles", ticks: 12 }, pal, { glow: "LW", dark: "1E1630", at: { item: [8.4, 11], punch: [4, 9], pf: 1, wk: 0.72 } }, (q, f, kind) => {
    // three feathers swept back from the wrist
    const lift = kind === "punch" ? 0.7 : 1;
    for (let i = 2; i >= 0; i--) {
      const lit = f > i, a = 0.2 + i * 0.5, l = (8.6 - i * 0.9) * (kind === "worn" ? 0.9 : 1) * lift;
      const tip = [2 - Math.cos(a) * l, -2.8 - Math.sin(a) * l], mid = [2 - Math.cos(a + 0.22) * l * 0.55, -2.8 - Math.sin(a + 0.22) * l * 0.55];
      q.tube([[2.4, -2.6], mid, tip], [[0, 1], [l * 0.6, 0.95], [l + 0.6, 0.3]], ({ tone, d }) => (lit ? (d < 0 ? "W" : "L") : "w" + tone), { ink: 2 });
    }
    cuff(q, "g", { flare: 3.4, long: 4.6 });
    back(q, "w");
    fingers(q, "w", { to: 9.4, r: 1.1 });
    thumb(q, "w");
    for (let i = 0; i < 4; i++) q.dot(6.4, (i - 1.5) * 2.1, "g4");
    band(q, 0.3, 3, "g", { r: 0.8 });
    q.ball(3.6, -0.2, 1.5, "p", { top: 4, ink: 2 });
    if (f > 0) q.dot(3.1, -0.8, "W"); }); }

// ---- NIGHTFALL GAUNTLETS: long black fingers, a crescent moon lying on the back of the hand; toward the elbow it is only shadow
// (ECLIPSE; the shadow that fights).
{ const pal = { ...ramp("n", ["0E0A1E", "1E1838", "362C5E", "5C4E92", "9484CC"]), ...ramp("y", ["6E3A12", "C47A1E", "FFC23A", "FFEE9A"]), ...ramp("h", ["120C26", "261C48", "44346E"]), W: "FFFBE0" };
  const WISP = [[0, 1, 0.4], [0.6, 0.2, 1], [1, 0.6, 0.2], [0.4, 1, 0.6]];
  fist({ path: "Content/Items/Weapons/Fighter/NightfallGauntlets", ticks: 9 }, pal, { glow: ["y3", "y4", "W"], dark: "06040E", at: { item: [7.6, 11.8], punch: [3.4, 10.4], wk: 0.72, pk: 0.98 } }, (q, f, kind) => {
    // the forearm comes apart into three tongues of shadow
    if (kind !== "punch") for (let i = 0; i < 3; i++) { const v = -2.4 + i * 2.4, l = (4 + WISP[f][i] * 2.2) * (kind === "worn" ? 0.8 : 1); q.tube([[1, v * 0.9], [-l * 0.5, v + 0.5 - WISP[f][i]], [-l, v * 1.25 - 0.4 + WISP[f][i]]], [[0, 1.7], [l * 0.6, 1.1], [l + 1, 0.3]], ({ t, tone }) => (t > 2.6 * q.k ? "h" + Math.min(3, tone) : "n" + Math.min(4, tone)), { ink: 1 }); }
    // the moon, risen behind the hand
    q.lay((u, v) => { const m = Math.hypot(u - 3.2, v + 6.2), c = Math.hypot(u - 3.9, v + 8.6); return m <= 5 && c > 4.2 ? (m > 4 ? (u < 2 ? "y4" : "y3") : u < 3 ? "y3" : "y2") : ""; }, { ink: 0 });
    back(q, "n");
    for (let i = 0; i < 4; i++) { const v = (i - 1.5) * 2.05; q.tube([[6, v], [8.8, v * 1.08], [11.2, v * 0.9 + 0.5]], [[0, 1.15], [3, 0.95], [5.4, 0.35]], "n", { ink: 1 }); }
    thumb(q, "n", { path: [[1.2, 3.6], [4.4, 5], [7.6, 5.2]], r: [[0, 1.3], [4, 1], [7, 0.4]] });
    q.dot(3.6, -0.6, "W"); q.dot(4.6, -0.6, "y3"); }); }

// ---- PLAGUEBRINGER FISTS: two stiff fingers, needles at their tips, a vial of what they carry on the
// back of the hand (CONTAGION; the five points).
{ const pal = { ...ramp("d", ["1C0E22", "381A40", "5E2E60", "8E4E86", "C288AC"]), ...ramp("g", ["1C4418", "3C7E1E", "78C02A", "B8F04C", "ECFFA0"]), ...ramp("n", ["5A6070", "9AA2AE", "DCE2E6", "FFFFFF"]), V: "C8FF50", W: "F8FFD0" };
  const LEVEL = [0, 1, 0, -1];
  fist({ path: "Content/Items/Weapons/Fighter/PlaguebringerFists", ticks: 9 }, pal, { glow: "VW", dark: "0E0614", at: { item: [5, 9.8], punch: [2, 9.8], wk: 0.72, pk: 0.98 } }, (q, f, kind) => {
    cuff(q, "d", { flare: 3.7, long: 4.4 });
    q.plate([[-0.6, -2.7], [2, -3.6], [5.4, -4], [6.2, -3.4], [6.2, 3.8], [4.6, 4.2], [1.5, 3.4], [-0.6, 2.6]], "d", { bevel: 1 });
    // the two folded ones, short; the two that point, long
    q.tube([[5, 1.7], [6.8, 1.9]], 1.2, "d", { ink: 2 });
    q.tube([[4.8, 3.6], [6, 3.6]], 1.15, "d", { ink: 2 });
    q.tube([[5, -0.6], [10.4, -0.1]], [[0, 1.3], [5.4, 1]], ({ tone }) => "d" + Math.min(5, tone + 1), { ink: 3 });
    q.tube([[5, -3.2], [10.6, -3.9]], [[0, 1.3], [5.6, 1]], ({ tone }) => "d" + Math.min(5, tone + 1), { ink: 3 });
    q.tube([[10.8, -0.1], [13.4, 0.2]], [[0, 0.8], [2.6, 0.3]], ({ t }) => (t < 1 ? "n3" : "n4"), { ink: 0 });
    q.tube([[11, -4], [13.6, -4.4]], [[0, 0.8], [2.6, 0.3]], ({ t }) => (t < 1 ? "n3" : "n4"), { ink: 0 });
    thumb(q, "d", { path: [[1.2, 3.8], [3.8, 5], [6, 5]] });
    // the vial: glass, and the level moving in it
    q.tube([[0.6, -0.4], [3.6, -0.6]], 1.6, ({ t, d, tone }) => (d < -0.6 && t > 1 ? "W" : t < 1.6 + LEVEL[f] * 0.6 ? "g2" : tone > 3 ? "V" : "g" + Math.min(4, tone + 1)), { ink: 2 });
    band(q, -0.4, 3, "g", { r: 0.7 });
    if (kind === "item" && f < 3) q.dot(13.6, 1.6 + f * 1.3, "V"); }); }

// ---- LUMINITE KNUCKLES: an open palm, and a sphere held in the air before it, half blue and half red
// (GRAVITY; pull and push). It turns.
{ const pal = { ...ramp("t", ["0E2A34", "1C5660", "3C9490", "7CD0B8", "CFF8E0"]), ...ramp("a", ["1A3AA0", "3C86F0", "9CD0FF"]), ...ramp("e", ["8A1430", "F0445A", "FFA8A0"]), W: "FFFFFF", P: "C88CFF" };
  fist({ path: "Content/Items/Weapons/Fighter/LuminiteKnuckles", ticks: 8 }, pal, { glow: ["a2", "a3", "e2", "e3", "W", "P"], dark: "071820", at: { item: [5.2, 9.4], punch: [2, 9], wk: 0.72, pk: 0.95 } }, (q, f, kind) => {
    cuff(q, "t", { flare: 3.9, long: 4.4 });
    if (kind === "item") q.stroke([[-3.6, -2], [-1.4, 0], [-3.6, 2]], "t5");
    q.plate([[-0.4, -2.8], [3, -4], [4.6, -3.8], [4.6, 3.6], [3, 4], [-0.4, 2.8]], "t", { bevel: 1.05 });
    // the fingers open round the sphere
    for (const [v0, v1, u1] of [[-3.4, -6, 8.4], [-1.4, -3.4, 7], [1.4, 3.2, 7], [3.2, 5.8, 8.2]]) q.tube([[3.8, v0], [5.8, (v0 + v1) / 2 + Math.sign(v0) * 0.5], [u1, v1]], [[0, 1.2], [3, 1], [6, 0.7]], "t", { ink: 1 });
    // the sphere
    const spin = (f * Math.PI) / 4, cu = 10, r = 2.9;
    q.lay((u, v) => { const x = (u - cu) / r, y = v / r, m = Math.hypot(x, y); if (m > 1) return ""; const side = x * Math.cos(spin) + y * Math.sin(spin) + 0.25 * Math.sin(y * 3 + spin); const k = side < 0 ? "a" : "e"; return m < 0.36 ? "P" : k + (m > 0.86 ? 1 : x * 0.6 + y < -0.35 ? 3 : 2); }, { ink: 0 });
    q.dot(cu - 0.9, -1.1, "W");
    const M = [[10, -5.2], [14, -3.4], [13.6, 3.6], [10, 5.2]][f];
    if (kind !== "worn") q.dot(M[0], M[1], "P");
    q.ball(1.8, -0.2, 1.1, () => "W", { ink: 2 }); }); }

// ---- ETERNAL FURY: a black and gold fist with three pairs of blades standing off it (FURY; the titan's
// arms). Its frames are how many PAIRS are out: each one lights when its arms are.
{ const pal = { ...ramp("n", ["120A1E", "281838", "482C5C", "7A4E8C", "B486BC"]), ...ramp("g", METAL.gold), ...ramp("d", ["2A1650", "4C2A86", "7446B4"]), V: "B45CFF", X: "E6B0FF", W: "FFFFFF" };
  fist({ path: "Content/Items/Weapons/Fighter/EternalFury", ticks: 12 }, pal, { glow: "VXW", dark: "0A0514", at: { item: [7.4, 9.2], punch: [4, 9], pf: 3, wk: 0.72, pk: 1 } }, (q, f, kind) => {
    // the pairs: back to front, one above and one below
    for (let i = 0; i < 3; i++) {
      const on = f > i, u = 0.2 + i * 2.5, h = 5 - Math.abs(i - 1) * 0.6;
      for (const side of [-1, 1]) q.tube([[u + 0.8, side * 2.6], [u - 0.4, side * (3 + h * 0.5)], [u - 2.4, side * (3 + h * (side < 0 ? 1 : 0.8))]], [[0, 1.3], [h * 0.5, 1], [h + 1, 0.3]], ({ t, d }) => (on ? (t > h * 0.75 * q.k ? "W" : d * side < 0 ? "X" : "V") : "d" + (d < 0 ? 3 : 2)), { ink: 0 });
    }
    cuff(q, "g", { flare: 3.6, long: 5 });
    back(q, "n");
    q.plate([[0.4, -1.8], [4.8, -2.6], [6.4, 0], [4.8, 2.4], [0.4, 1.6]], "g", { bevel: 1, face: 3, ink: 1 });
    fingers(q, "n", { to: 9.6 });
    for (let i = 0; i < 4; i++) q.tube([[8.6, (i - 1.5) * 2.1], [10.4, (i - 1.5) * 2.1]], [[0, 0.95], [1.8, 0.4]], "g", { ink: 0 });
    thumb(q, "n");
    q.ball(3, -0.1, 1.2, () => (f > 0 ? (f === 3 ? "W" : "V") : "d3"), { ink: 0 }); }); }

// ---- what fights beside them --------------------------------------------------------------------------

// THE NIGHTFALL'S SHADOW (Projectiles.Fighter.NightDouble): somebody like the fighter, all shadow, with
// the gauntlets' eyes and fingers; its feet are smoke. Two frames of guard, two of a punch, facing right.
{ const pal = { ...ramp("n", ["120C26", "241C48", "3A2F6A", "5E4E9A", "9A88D6"]), y: "FFD25A", W: "FFF8D8" };
  const POSE = [
    { d: 0, lean: 0, far: [[13, 12], [17, 13.4], [17.4, 9.6]], near: [[10, 12.4], [13.6, 15], [15.6, 11.6]] },
    { d: 0.7, lean: 0, far: [[13, 12], [17, 14], [17.6, 10.4]], near: [[10, 12.4], [13.4, 15.4], [15.4, 12.4]] },
    { d: 0.4, lean: 1.4, far: [[13, 12], [16, 14], [15.4, 10]], near: [[11, 12.4], [16, 12], [22, 11.6]] },
    { d: 0.6, lean: 0.9, far: [[13, 12], [18, 12], [21.4, 11.8]], near: [[10, 12.4], [13, 15], [15, 12.2]] },
  ];
  sprites.push({ path: "Content/Projectiles/Fighter/NightDouble", W: 24, H: 25, frames: 4, palette: pal, dark: "06040E", glow: null, rim: [0.2, 0.55], draw: (f) => {
    // (as tall as the fighter)
    const sheet = F.flat(24, 25, pal), s = part(sheet, 0, 0, 0.85, "shadow"), P = POSE[f], up = (pts) => pts.map(([u, v]) => [u + P.lean, v + P.d]);
    s.tube(up(P.far), [[0, 1.7], [6, 1.5]], "n", { top: 3, ink: 1 });
    { const [u, v] = up(P.far)[2]; s.ball(u, v, 2.3, "n", { top: 3, ink: 1 }); }
    // legs into smoke: three tongues that never stand the same
    [[9.4, 6.4], [12.6, 14.4], [11, 10.4]].forEach(([a, b], i) => { const w = Math.sin(f * 1.6 + i * 2.1); s.tube([[a + P.lean * 0.6, 18 + P.d], [(a + b) / 2 + w, 23], [b + w * 1.4, 27.6]], [[0, 2.4], [5, 1.7], [10, 0.4]], "n", { top: 3, ink: 1 }); });
    s.tube(up([[11, 11], [10.4, 18]]), [[0, 3.4], [7, 2.7]], "n", { ink: 1 });
    // the head, its hair blown back
    s.tube(up([[10, 4.6], [6, 3.4], [2.8, 4.6 + (f % 2)]]), [[0, 2.4], [4, 1.5], [7.6, 0.4]], "n", { top: 4, ink: 1 });
    s.ball(11.6 + P.lean, 6.2 + P.d, 3.9, "n", { ink: 1 });
    s.dot(12.6 + P.lean, 6.4 + P.d, "y"); s.dot(14.6 + P.lean, 6.4 + P.d, "y"); s.dot(13.6 + P.lean - 1, 5.4 + P.d, "n1");
    s.tube(up(P.near), [[0, 1.9], [6, 1.6]], "n", { ink: 2 });
    { const [u, v] = up(P.near)[2]; s.ball(u, v, 2.6, "n", { ink: 2 }); for (let i = -1; i <= 1; i++) s.tube([[u + 1.6, v + i * 1.5], [u + 4, v + i * 1.3]], [[0, 0.8], [2.4, 0.35]], "n", { top: 5, ink: 0 }); s.dot(u - 0.4, v, "y"); }
    return sheet.g; } }); }

// AN ARM OF THE TITAN (Projectiles.Fighter.TitanArms): violet light in the shape of an arm, a bracer and
// knuckles of gold. It points right, its shoulder at the left edge.
{ const pal = { ...ramp("v", ["3A1470", "6A2AC0", "9A4CF4", "CC92FF", "F4DEFF"]), ...ramp("g", METAL.gold), W: "FFFFFF" };
  sprites.push({ path: "Content/Projectiles/Fighter/TitanArms", W: 31, H: 15, frames: 1, palette: pal, dark: "1A0838", glow: null, draw: () => {
    const s = F.flat(31, 15, pal);
    s.tube([[0.5, 7.5], [6, 7.2], [11, 7.6]], [[0, 0.8], [5, 3], [10.5, 2.4]], "v", { ink: 0 });
    s.tube([[10.5, 7.6], [17, 7.4]], [[0, 2.6], [4, 3.3], [6.5, 3.1]], "v", { ink: 1 });
    s.plate([[12, 3.8], [17.6, 3.2], [18.6, 7.4], [17.6, 11.6], [12, 11]], "g", { bevel: 1.1, ink: 2 });
    s.stroke([[14, 5.4], [16.4, 7.4], [14, 9.4]], "v4");
    s.plate([[18.4, 4], [22, 2.8], [25, 3], [25, 12], [22, 12.2], [18.4, 11]], "v", { bevel: 1.1, ink: 2 });
    for (let i = 0; i < 4; i++) { const v = 4 + i * 2.35; s.tube([[24.4, v], [27.6, v]], 1.25, "v", { ink: 2 }); s.tube([[27.2, v], [29.2, v]], [[0, 0.9], [2, 0.4]], "g", { top: 5, ink: 0 }); }
    s.tube([[19.6, 11], [22.6, 12.7], [25.6, 12.2]], 1.25, "v", { ink: 2 });
    return s.g; } }); }

module.exports = { name: "Fists", sprites };
