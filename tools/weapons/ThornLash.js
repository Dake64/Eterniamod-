// Thorn Lash -- the Summoner's Jungle whip; it poisons what it tags (D-069 sample). A living vine
// cut from the Jungle: a wooden grip with a knot for a pommel and a collar of leaves where the vine
// grows out of it, the vine twisted and set with poison thorns (magenta -- Snapthorn's are green)
// and a hornet's stinger for a tip, a bead of venom shining at its point (its recipe takes
// Stingers and Jungle Spores).
//   * the item: the whip coiled, a wave of light running round the vine, the venom bead pulsing.
//   * the lash (ThornWhipProjectile): vanilla's whip layout, five frames of 11x14 art stacked --
//     the handle (pommel up, the hand 4 px down), three lengths of vine thick to thin, the tip.
//     BaseEterniaWhipProjectile lays one frame along each control point. Its outline is drawn by
//     hand (`o`) so the joins between lengths carry no dark cap.
"use strict";
const K = require("../weapon-kit.js");

const palette = {
  v: "3A6420", v1: "1E3A12", v2: "3A6420", v3: "5E9030", v4: "94C454",   // vine
  p: "8A2E4E", p1: "4A1830", p2: "8A2E4E", p3: "D2588A",                 // poison thorns
  l: "4E9A2C", l1: "4E9A2C", l2: "8ED050",                               // leaves
  w: "5E3C22", w1: "3A2414", w2: "5E3C22", w3: "8A5C30",                 // wood
  s: "C89A28", s1: "6A4A10", s2: "C89A28", s3: "F0D060", n: "1C160A",    // stinger, its needle
  V: "B8FF50", W: "F2FFC8",                                              // venom (glow)
  o: "10200A",
};
const MAP = { a: "v1", b: "v2", c: "v3", d: "v4", p: "p1", q: "p2", r: "p3", l: "l1", L: "l2", 1: "w1", 2: "w2", 3: "w3", s: "s1", t: "s2", u: "s3" };

// ---- the item: the whip coiled round once, grip bottom-left, stinger top-right ----------------
const N = 22, CX = 11.5, CY = 11, RAD = 5.2;
function icon(f) {
  const g = K.grid(N, N);
  // the grip, on the diagonal from the pommel knot to the leaf collar
  const grip = K.lat(N, (a, b) => {
    if (a >= 3 && a <= 5 && Math.abs(b) <= 1) return b < 0 ? "w3" : "w2";            // the knot
    if (a >= 6 && a <= 14 && Math.abs(b) <= 1) return K.mod(a, 3) === 0 ? "w1" : b < 0 ? "w3" : b === 0 ? "w2" : "w1";
    return "";
  });
  // the vine's coil: a ring of radius RAD round (CX, CY), 2 px thick, a wave of light running round
  // it frame by frame; the thorns stand out from it every 50 degrees
  const wave = (f * Math.PI) / 2;
  for (let y = 0; y < N; y++) for (let x = 0; x < N; x++) {
    const dx = x + 0.5 - CX, dy = y + 0.5 - CY, r = Math.hypot(dx, dy), ang = Math.atan2(dy, dx);
    if (r >= RAD - 1 && r <= RAD + 0.9) {

      const lit = (dx + dy) / r < -0.3, inner = r < RAD;
      const near = Math.abs(Math.atan2(Math.sin(ang - wave), Math.cos(ang - wave))) < 0.45;
      K.put(g, x, y, near ? "v4" : lit && !inner ? "v3" : inner ? "v1" : "v2");
    } else if (r > RAD + 0.9 && r <= RAD + 2.1) {
      const step = Math.round(ang / 0.87);
      if (Math.abs(ang - step * 0.87) < 0.16 && !(ang > -1.3 && ang < -0.4)) K.put(g, x, y, r > RAD + 1.5 ? "p3" : "p2");
    }
  }
  // two leaves on the coil, stirring
  K.stamp(g, 5, 9 + (f % 2), ["Ll", ".l"], MAP);
  K.stamp(g, 15, 13 - (f % 2), ["l.", "lL"], MAP);
  // the tail, out of the coil's top-right to the stinger: an amber venom sac, a black needle and a
  // bead of venom at its point, pulsing
  K.line(g, 15, 6, 16, 5, "v2");
  K.stamp(g, 16, 2, ["..u", ".ut", "tts", "s.."], MAP);
  K.put(g, 19, 1, "n");
  K.put(g, 20, 0, f % 2 ? "W" : "V");
  return K.over(g, grip);
}

// ---- the lash: five frames of 11x14 --------------------------------------------------------------
const HANDLE = [
  "...ooooo...",
  "..o33221o..",
  "..o32211o..",
  "...o321o...",
  "...o321o...",
  "...o111o...",
  "...o321o...",
  "...o321o...",
  "...o111o...",
  "..oo321oo..",
  ".oLlcbbalLo",
  "..ollcbaoo.",
  "...ocbao...",
  "...ocbao...",
];
// a length of vine, `w` wide (3 or 2), a twist of light running down it, thorns pointing back
// toward the handle (up the sheet) at the rows given, and a leaf
function length(w, thorns, leaf) {
  const rows = [];
  for (let y = 0; y < 9; y++) {
    const row = Array(11).fill(".");
    const x0 = w === 3 ? 4 : 5;
    row[x0 - 1] = "o"; row[x0 + w] = "o";
    for (let i = 0; i < w; i++) row[x0 + i] = i === K.mod(y, w + 1) ? "d" : i === 0 ? "c" : i === w - 1 ? "a" : "b";
    for (const [ty, side] of thorns) {
      if (y === ty) row[side < 0 ? x0 - 2 : x0 + w + 1] = "q";
      if (y === ty - 1) row[side < 0 ? x0 - 3 : x0 + w + 2] = "r";
    }
    if (leaf && y === leaf[0]) { const lx = leaf[1] < 0 ? x0 - 3 : x0 + w + 1; row[lx] = "L"; row[lx + 1] = "l"; }
    rows.push(row.join(""));
  }
  while (rows.length < 14) rows.push("...........");
  return rows;
}
const TIP = [
  "...ocbao...",
  "...ocbao...",
  "..oLlbalo..",
  "...ottso...",
  "..otuutso..",
  "..ottttso..",
  "...otsso...",
  "...osnso...",
  "....ono....",
  "....ono....",
  "....oVo....",
  ".....W.....",
  "...........",
  "...........",
];
const LASH = [HANDLE, length(3, [[2, -1], [6, 1]], [4, -1]), length(3, [[3, 1]], [7, -1]), length(2, [[4, -1]], null), TIP];

// ---- a BARB of the right-click volley (ThornLashBarb), flying right ------------------------------
// A thorn torn off the vine: a stub of green vine behind, two hooks at its base, the magenta thorn
// tapering to the black needle and a bead of venom at the point (the glow).
const BARB = [
  "...........",
  "...pq......",
  ".bcqrrrnnV.",
  "...pq......",
  "...........",
];

module.exports = {
  name: "ThornLash",
  sprites: [
    { path: "Content/Items/Weapons/Summoner/ThornLash", W: N, H: N, frames: 4, ticks: 8, palette, dark: "0E1A08", glow: "VW", draw: icon },
    { path: "Content/Projectiles/Summoner/ThornWhipProjectile", W: 11, H: 14 * 5, frames: 1, palette, glow: "VW", outline: false,
      draw: () => K.pic(LASH.flat(), MAP) },
    { path: "Content/Projectiles/Summoner/ThornLashBarb", W: 11, H: 5, frames: 1, palette, dark: "0E1A08", glow: "VW", draw: () => K.pic(BARB, MAP) },
  ],
};
