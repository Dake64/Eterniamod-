"use strict";
// The nine pairs of wings (D-096). One wing is an arm (a curve from the shoulder) and what hangs from it; the pair is that wing
// and its other side, smaller, as the game's own are seen: from three quarters behind. The worn sheet is the game's, 31 art
// pixels high (and 61 wide, not 43: the game centres any width), a pose each: shut (standing), half open (gliding), spread, folding. The icon is the same pair, small, beating.
const F = require("../weapon-forge.js");
const lerp = (a, b, k) => a + (b - a) * k, RAD = Math.PI / 180;

// where the arm goes and how its feathers hang, a pose: arm [elbow, tip] from the shoulder; from/to the angle of the first and
// last feather (90 is down, 180 is away from the body); long their lengths, by the shoulder, in the middle and at the tip
const POSES = [
  { arm: [[-3, -4], [-5, 2]], from: 88, to: 98, long: [11, 17, 14] },
  { arm: [[-7, -6], [-12, 0]], from: 84, to: 112, long: [10, 17, 15] },
  { arm: [[-8, -5], [-16, -5]], from: 92, to: 164, long: [10, 17, 12] },
  { arm: [[-7, -4], [-14, 4]], from: 78, to: 104, long: [10, 15, 13] },
];
// a wing: at its shoulder, side (+1 to the left, behind the back; -1 to the right), its size, a pose and a skin
function wing(s, [x, y], side, size, pose, skin, f) {
  const at = ([u, v]) => [x + u * side * size, y + v * size], arm = [[0, 0], ...pose.arm], c = F.curve(arm.map(at)), n = size < 0.6 && skin.count > 4 ? skin.count - 1 : skin.count;
  const feather = (i) => {
    const k = n === 1 ? 0 : i / (n - 1), t = lerp(0.08, 1, k) * c.long; let j = 1; while (j < c.at.length - 1 && c.at[j] < t) j++;
    const [l0, l1, l2] = pose.long, long = (k < 0.5 ? lerp(l0, l1, k * 2) : lerp(l1, l2, k * 2 - 1)) * size * (skin.long || 1), a = lerp(pose.from, pose.to, k) * RAD;
    return { i, k, from: c.p[j], dir: [Math.cos(a) * side, Math.sin(a)], long, side, size, f, pose, lobes: pose.lobes };
  };
  for (let i = 0; i < n; i++) skin.feather(s, feather(skin.outward ? i : n - 1 - i));
  if (skin.arm) s.tube(arm.map(at), [[0, skin.thick * size], [c.long * 0.6, skin.thick * 0.8 * size], [c.long, 0.7]], skin.arm);
  if (skin.over) skin.over(s, at, f, size);
}
// a feather cut like a blade: base, shoulders, point
const vane = (q, w0, tip = 0.35, bend = 0) => {
  const wide = Math.max(w0, 1.25);   // (never thinner than a feather can be drawn)
  const [dx, dy] = q.dir, nx = -dy * q.side, ny = dx * q.side, p = (t, w) => [q.from[0] + dx * q.long * t + nx * (w + bend * t * t * q.long), q.from[1] + dy * q.long * t + ny * (w + bend * t * t * q.long)];
  return [p(0, -wide * 0.7), p(0.45, -wide), p(1 - tip * 0.5, -wide * 0.6), p(1, 0), p(1 - tip, wide * 0.9), p(0.4, wide), p(0, wide * 0.7)];
};
const mid = (q, t) => [q.from[0] + q.dir[0] * q.long * t, q.from[1] + q.dir[1] * q.long * t];
const { iron, steel, black, gold, bone, bronze } = F.METAL;
const FIRE = { ...F.ramp("R", ["8E2416", "E0481A", "FF8436", "FFC46E", "FFF0CC"]), ...F.ramp("U", ["1050A0", "1C8CE8", "5CC4FF", "B4ECFF", "F2FDFF"]), ...F.ramp("E", ["1C7830", "36C840", "86F05C", "D0FF9C", "F8FFE4"]), ...F.ramp("T", ["7A1CA0", "C832D8", "F474E8", "FFBCF2", "FFF0FC"]) };
const LIT = ["R", "U", "E", "T"].flatMap((m) => [2, 3, 4, 5].map((n) => m + n));

const SKINS = {
  // the Warrior: blades of iron, a rivet where each is hung; then the same iron burnt black, fire down every edge
  IronfeatherWings: { pal: { ...F.ramp("s", steel), ...F.ramp("g", bronze) }, dark: "14121C", count: 6, arm: "g", thick: 1.25,
    feather(s, q) { s.plate(vane(q, 1.6 * q.size, 0.3), "s", { face: q.i % 2 ? 3 : 4, bevel: 0.8, tones: [6, 5, 3, 2] }); } },
  MeteorfallWings: { pal: { ...F.ramp("s", black), ...F.ramp("g", ["3A1418", "7A2A20", "B8502C", "E88A3C", "FFC870", "FFF0C0"]), ...FIRE }, dark: "120A10", count: 7, arm: "g", thick: 1.3,
    feather(s, q) { s.plate(vane(q, 1.6 * q.size, 0.45, 0.04), "s", { face: 3, bevel: 0.7, tones: [5, 4, 2, 2] }); s.stroke([mid(q, 0.25), mid(q, 0.62), mid(q, 0.96)], (j, m) => (j > m * 0.45 || (q.i + q.f) % 4 === 0 ? "R4" : "R3")); } },
  // the Mage: pages, written on both sides; then a night sky cut like them, its writing alight
  VellumWings: { pal: { ...F.ramp("p", ["6E5648", "A88C6C", "D8C298", "F0E2BC", "FBF4DC", "FFFEF4"]), ...F.ramp("g", gold), ...F.ramp("k", ["2A3A78", "4058A8", "6C88D0"]) }, dark: "20161A", count: 5, arm: "g", thick: 1.15,
    feather(s, q) { s.plate(vane(q, 2.3 * q.size, 0.14), "p", { face: q.i % 2 ? 4 : 5, bevel: 0.7, tones: [6, 5, 3, 2] }); if (q.size > 0.6) for (const t of [0.35, 0.55, 0.75]) { const [x, y] = mid(q, t); s.stroke([[x - 1, y], [x + 1, y]], t === 0.55 ? "k3" : "k2"); } } },
  StarwrittenWings: { pal: { ...F.ramp("p", ["0C1030", "161E4E", "233A84", "3660B4", "5C92DC", "A4D0F8"]), ...F.ramp("g", gold), ...FIRE }, dark: "080A1E", count: 6, arm: "g", thick: 1.2,
    feather(s, q) { s.plate(vane(q, 2.1 * q.size, 0.3), "p", { face: q.i % 2 ? 3 : 2, bevel: 0.7, tones: [5, 4, 2, 1] }); s.stroke([mid(q, 0.55), mid(q, 0.97)], "U3"); const [x, y] = mid(q, 0.3 + ((q.i * 3 + q.f) % 4) * 0.13); s.dot(x, y, "U5"); if (q.size > 0.6 && q.i % 2) { s.dot(x + 1, y, "U3"); s.dot(x - 1, y, "U3"); s.dot(x, y + 1, "U3"); s.dot(x, y - 1, "U3"); } } },
  // the Ranger: a kestrel's barred feathers; then the wind they were reading
  KestrelWings: { pal: { ...F.ramp("f", ["3A1F1A", "6E3C24", "A8622E", "D09048", "EEC484", "FBE8C0"]), ...F.ramp("n", ["1E1A24", "3A3440", "5C5460"]), ...F.ramp("g", gold) }, dark: "1C1010", count: 7, arm: "f", thick: 1.25,
    feather(s, q) { s.plate(vane(q, 1.6 * q.size, 0.5, -0.03), "f", { face: q.i % 2 ? 4 : 3, bevel: 0.7, tones: [6, 5, 3, 2] }); s.stroke([mid(q, 0.86), mid(q, 1)], "n2"); if (q.size > 0.6) for (const t of [0.42, 0.64]) { const [x, y] = mid(q, t); s.stroke([[x - 0.6, y], [x + 0.6, y]], "n2"); } } },
  WindreaderWings: { pal: { ...F.ramp("f", ["0A2A2A", "14504A", "227A68", "3CA88A", "78D4B0", "C8F6DC"]), ...F.ramp("g", bone), ...FIRE }, dark: "081A1C", count: 7, arm: "g", thick: 1.15, long: 1.06,
    feather(s, q) { s.plate(vane(q, 1.6 * q.size, 0.6, 0.06), "f", { face: q.i % 2 ? 4 : 3, bevel: 0.7, tones: [6, 5, 3, 2] }); s.stroke([mid(q, 0.5), mid(q, 0.98)], (j, m) => (j > m * 0.5 ? "E4" : "E3")); } },
};
// the Summoner's are insects': an upper and a lower lobe of membrane from the shoulder itself, veined; no arm, no feathers.
// [angle, length, half width] of each, by pose
const LOBES = [[[104, 19, 4], [84, 13, 3]], [[138, 18, 5.4], [98, 14, 4.4]], [[184, 20, 7], [122, 15, 5.2]], [[150, 18, 5.8], [104, 14, 4.4]]];
const insect = (o) => ({ ...o, count: 1, feather(s, q) {
  const shape = q.lobes || LOBES[POSES.indexOf(q.pose)];
  for (const low of [true, false]) {
    const [deg, l, h] = shape[low ? 1 : 0], a = deg * RAD, ca = Math.cos(a) * q.side, sa = Math.sin(a), long = l * q.size, half = h * q.size, turn = q.side;
    const at = (t, w) => [q.shoulder[0] + ca * long * t + sa * w * turn, q.shoulder[1] + sa * long * t - ca * w * turn];
    s.plate([at(0, -0.9), at(0.3, -half * 0.55), at(0.62, -half * 0.95), at(0.88, -half * 0.85), at(1, -half * 0.2), at(0.95, half * 0.55), at(0.7, half), at(0.36, half * 0.72), at(0, 0.9)], "m", { face: low ? 3 : 4, bevel: 0.9, tones: [6, 5, 2, 2] });
    o.mark(s, at, half, q, low);
  }
} });
SKINS.BroodmothWings = insect({ pal: { ...F.ramp("m", ["2C1A38", "4C2C58", "74486E", "A27488", "D0A8A4", "F2DCC8"]), ...F.ramp("d", ["1E1024", "38203E"]), ...F.ramp("y", ["8E5220", "E0A83C", "FFE48C"]), ...FIRE }, dark: "180E20",
  mark(s, at, half, q, low) {
    for (const w of [-0.55, 0.1, 0.6]) s.stroke([at(0.06, w), at(0.5, half * w)], "m2");
    for (const w of [-0.6, -0.2, 0.25, 0.65]) s.dot(...at(0.9, half * w), "m6");
    const e = at(0.68, 0), r = (low ? 1.5 : 2.1) * q.size; s.ball(...e, r + 0.7, "d", { ink: 0, top: 2 }); s.ball(...e, r * 0.7, "y", { ink: 0, top: 3 }); } });
SKINS.SwarmqueenWings = insect({ pal: { ...F.ramp("m", ["6A3414", "A8641C", "E8AC3C", "FBD670", "FFEEB0", "FFFBE4"]), ...F.ramp("d", ["2A1030", "4C1E54", "7A3A80"]), ...FIRE }, dark: "241008",
  mark(s, at, half, q, low) {
    s.stroke([at(0, -0.4), at(0.4, -half * 0.55), at(0.88, -half * 0.75)], "d2"); s.stroke([at(0.05, 0), at(0.55, 0), at(0.96, half * 0.1)], "m2"); s.stroke([at(0.1, 0.5), at(0.5, half * 0.6), at(0.8, half * 0.75)], "m2");
    if (q.size > 0.6) for (const t of [0.42, 0.66]) s.stroke([at(t, -half * 0.6), at(t + 0.06, 0)], "m2");
    for (const [t, w] of [[0.55, -0.32], [0.78, 0.36], [0.82, -0.3], [0.5, 0.34]].slice(0, low ? 2 : 4)) { s.dot(...at(t, half * w), (q.f + Math.round(t * 20)) % 2 ? "T4" : "T3"); if (q.size > 0.9) s.dot(...at(t + 0.05, half * w), "T3"); } } });

// both wings; for the Fourfold, four of them, each its own Soul's
const pair = (s, at, size, pose, skin, f) => {
  const own = (x) => ({ ...x, feather: (c, q) => x.feather(c, { ...q, shoulder: x.at }) });
  const right = [at[0] + 2.6 * size, at[1]], left = [at[0] - 1.4 * size, at[1]];
  wing(s, right, -1, size * 0.76, pose, own({ ...skin, at: right }), f); wing(s, left, 1, size, pose, own({ ...skin, at: left }), f);
};
const WHOLE = { pal: { ...F.ramp("p", ["0C1030", "161E4E", "233A84", "3660B4", "5C92DC", "A4D0F8"]), ...F.ramp("r", ["3A0C20", "6C1428", "A82434", "DC4A44", "FF927A", "FFD2BC"]), ...F.ramp("e", ["0A2A20", "14503A", "227A52", "3CA86A", "78D494", "C8F6D0"]), ...F.ramp("t", ["1E0C2C", "38164A", "6A2A84", "9444AC", "C47CD4", "EAB8F0"]), ...F.ramp("g", gold), ...F.ramp("b", bone), ...FIRE }, dark: "100C18" };
const blade = (mat, fire, count, long) => ({ count, long, arm: "g", thick: 1.2, feather(s, q) { s.plate(vane(q, 1.55 * q.size, 0.4, 0.03), mat, { face: q.i % 2 ? 4 : 3, bevel: 0.7, tones: [6, 5, 3, 2] }); s.stroke([mid(q, 0.6), mid(q, 0.98)], (j, m) => fire + (j > m * 0.4 ? 4 : 3)); } });
const low = (p) => ({ arm: p.arm.map(([x, y]) => [x * 0.72, y * 0.4 + 3]), from: p.from - 12, to: p.from + (p.to - p.from) * 0.42, long: p.long.map((l) => l * 0.82) });
const fourfold = (s, at, size, pose, f) => {
  const R = [at[0] + 2.6 * size, at[1]], L = [at[0] - 1.4 * size, at[1]], D = 2.4 * size, high = { ...pose, to: pose.to + 4 };
  wing(s, [R[0], R[1] + D], -1, size * 0.74, low(pose), blade("t", "T", 4, 1), f); wing(s, R, -1, size * 0.8, high, blade("e", "E", 5, 0.86), f);
  wing(s, [L[0], L[1] + D], 1, size, low(pose), blade("r", "R", 4, 1), f); wing(s, L, 1, size * 1.05, high, blade("p", "U", 6, 0.86), f);
  s.ball(at[0] + 0.6 * size, at[1] + 1.2 * size, 1.9 * size, "g"); s.dot(at[0] + 0.6 * size, at[1] + 1.2 * size, "R5");
};

const DIR = "Content/Items/Accessories/Wings/", sprites = [];
// the icon beats: spread, a little up, spread, half shut
// (small, so the arms go UP and the feathers hang long from them: stretched flat they are a line)
const up = (e, t, from, to, l, a, b) => ({ arm: [e, t], from, to, long: l, lobes: [a, b] });
const MIDDLE = up([-7, -9], [-15, -13], 84, 138, [15, 27, 20], [204, 24, 8.4], [142, 18, 6.4]);
const BEAT = [MIDDLE, up([-6, -11], [-13, -18], 86, 148, [15, 28, 21], [220, 24, 8.4], [152, 18, 6.4]), MIDDLE, up([-8, -6], [-16, -7], 82, 126, [14, 25, 19], [186, 24, 8.2], [128, 18, 6.2])];
for (const name of [...Object.keys(SKINS), "FourfoldWings"]) {
  const skin = SKINS[name], S0 = skin || WHOLE, draw = (W, H, at, size, poses) => (f) => { const s = F.flat(W, H, S0.pal); if (skin) pair(s, at, size, poses[f], skin, f); else fourfold(s, at, size, poses[f], f); return s.g; };
  sprites.push({ path: DIR + name, W: 29, H: 23, frames: 4, ticks: 8, palette: S0.pal, dark: S0.dark, glow: LIT, draw: draw(29, 23, [15.6, 10.8], 0.48, BEAT) });
  sprites.push({ path: DIR + name + "_Wings", W: 61, H: 31, frames: 4, palette: S0.pal, dark: S0.dark, glow: LIT, lit: true, draw: draw(61, 31, [31, 10.5], 1, POSES) });
}

// the Winged Terraspark Boots (D-099): a boot of night blue leather with the storm laced up it, ice on its toe and embers under its
// sole, as the four boots that went into it, and a pair of white wings at its heel, beating. (Only an icon: worn, they are the
// game's own Terraspark Boots and the wings you joined to them.)
const BOOT = { pal: { ...F.ramp("n", ["0C1836", "152A5A", "1F4688", "2C6CC0", "58A4EC", "B4E4FF"]), ...F.ramp("i", ["1C5A8C", "3C9CD0", "84D8F4", "D4F6FF", "FFFFFF"]), ...F.ramp("y", ["8A5A10", "E0A41C", "FFE050", "FFFBC0"]),
  ...F.ramp("o", ["4A1020", "8E2020", "E04A1C", "FF9A38", "FFE48C"]), ...F.ramp("g", gold), ...F.ramp("w", ["5A6284", "8E9AB8", "C4CEE0", "EEF2F8", "FFFFFF", "FFFFFF"]) }, dark: "0A0E20" };
// a heel's wing: five long quills, the highest in front, and the short ones that cover where they are hung. lift turns it up.
const QUILLS = [[46, 6.6], [22, 9.4], [-2, 12], [-25, 13.4], [-48, 12.8]];
const heel = (s, [x, y], size, lift, face) => {
  const quill = ([a, l], w, tip, mat) => { const r = (a - lift) * RAD; s.plate(vane({ from: [x, y], dir: [Math.cos(r), Math.sin(r)], side: -1, long: l * size }, w * size, tip, 0.05), "w", { face: mat, bevel: 0.7, tones: [6, 5, 3, 2], ink: 2 }); };
  for (const q of QUILLS) quill(q, 1.55, 0.45, face);
  for (const q of [[20, 4.6], [-30, 5.8]]) quill(q, 1.4, 0.6, face + 1);
};
const BEATS = [0, 20, 6, -18];
sprites.push({ path: DIR + "WingedTerrasparkBoots", W: 31, H: 25, frames: 4, ticks: 8, palette: BOOT.pal, dark: BOOT.dark, glow: ["y3", "y4", "o4", "o5"], draw(f) {
  const s = F.flat(31, 25, BOOT.pal);
  s.plate([[7.4, 6], [14.6, 6], [14.2, 11.5], [16, 15.6], [16, 20.4], [3.4, 20.4], [3.4, 18], [5.4, 15.8], [8, 14.4], [8.4, 11.4]], "n", { face: 3, bevel: 1.2, tones: [5, 4, 2, 1] });
  s.plate([[3.4, 20.4], [3.4, 17.8], [5.2, 15.9], [7.6, 15], [8.8, 17.4], [8.2, 20.4]], "i", { face: 3, bevel: 0.9, tones: [5, 4, 2, 1] });
  s.tube([[3.4, 21.6], [16, 21.6]], 1.2, "o"); for (let x = 4; x < 16; x += 3) s.dot(x + ((f * 2) % 3), 21.6, (x + f) % 2 ? "o5" : "o4");
  s.plate([[6.6, 4.2], [15.4, 4.2], [14.8, 7.2], [11, 7.9], [7.3, 7.2]], "g", { face: 3, bevel: 1, tones: [5, 4, 2, 1] });
  s.stroke([[12.2, 8.4], [10.2, 11], [12.6, 12.2], [10.6, 15.6]], (j, m) => (Math.floor((j / m) * 4) === f ? "y4" : "y3"));
  heel(s, [15, 14], 1.02, BEATS[f], 4);
  s.ball(14.8, 14, 1.5, "g");
  return s.g;
} });
module.exports = { sprites };
