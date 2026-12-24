// Bonewarden Sabre -- the dungeon warden's jaw made a sabre (D-069). A curved blade of old bone,
// its edge convex and set with teeth, a fang near the point; a rune of old blood carved down its
// middle that smoulders; two ribs a side closing round the hand; a grip of stacked vertebrae; a
// skull for a pommel whose eyes kindle. The rune and the eyes glow.
// Light from the top-left: the spine side (low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 34, TIP = 62;

const palette = {
  o: "D8C8A6", o1: "7A6A4E", o2: "B4A27E", o3: "D8C8A6", o4: "F4ECD6",   // bone
  t: "F8F2E2", t1: "BEB092",                                              // teeth
  R: "D84828", Q: "FF8A50",                                               // the rune (glow)
  E: "FF5A30", F: "FFC070",                                               // the eyes (glow)
};
const curve = (a) => (a < 24 ? 0 : -Math.round(Math.pow((a - 24) / (TIP - 24), 1.8) * 6));   // it sweeps back
const sp = (a) => curve(a) - 2;
const ed = (a) => {
  const belly = a > 30 && a < 52 ? 1 : 0;                                  // a convex edge
  return a > TIP - 6 ? curve(a) + 2 - Math.round((a - (TIP - 6)) * 0.9) : curve(a) + 2 + belly;
};

function draw(f) {
  const ember = f === 3 ? "Q" : "R";
  const g = K.lat(N, (a, b) => {
    const d = (a0, b0) => K.pxd(a - a0, b - b0);
    if (d(5, 0) <= 3.2 && a >= 3) {                                                     // the skull
      if (a === 6 && Math.abs(b) === 2) return f % 2 ? "F" : "E";                         // its eyes kindle...
      if ((a === 7 || a === 5) && Math.abs(b) === 1) return "o1";                         // ...in dark sockets
      if (a === 3 && Math.abs(b) <= 1) return "t";                                        // the teeth of its jaw
      return b < 0 ? "o4" : b < 2 ? "o3" : "o1";
    }
    if (a >= 9 && a <= 17 && Math.abs(b) <= 1 + (K.mod(a, 3) === 0 ? 1 : 0)) return K.mod(a, 3) === 0 ? "o4" : b > 0 ? "o1" : "o2";   // vertebrae
    if (a >= 18 && a <= 20 && Math.abs(b) <= 4) return b < 0 ? "o4" : "o2";             // the guard bone
    if (a >= 21 && a <= TIP) {
      const s = sp(a), e = ed(a);
      if (b === e + 1 && K.mod(a, 3) === 0 && a < TIP - 6) return "t";                   // teeth standing off the edge
      if (b < s || b > e) return "";
      if (b === curve(a) && a >= 25 && a <= 50 && K.mod(a, 4) !== 3) return ember;        // the blood rune
      if (b === e) return K.mod(a, 4) === 0 ? "t" : "t1";                                 // teeth along the edge
      if (b === s) return "o4";
      return b < curve(a) ? "o3" : "o2";
    }
    return "";
  });
  // the fang, near the point, on the edge
  const [fx, fy] = K.xyOf(N, 54, ed(54) + 1);
  K.put(g, fx, fy, "t"); K.put(g, fx, fy + 1, "t1");
  // two ribs a side, bowing out round the hand from the guard to the skull
  for (const side of [-1, 1]) for (const out of [6, 4]) {
    const pts = [[19, 4], [16, out + 1], [12, out + 1], [9, 3]];
    for (let i = 1; i < pts.length; i++) {
      const [x0, y0] = K.xyOf(N, pts[i - 1][0], side * pts[i - 1][1]), [x1, y1] = K.xyOf(N, pts[i][0], side * pts[i][1]);
      K.line(g, Math.round(x0), Math.round(y0), Math.round(x1), Math.round(y1), side < 0 ? "o4" : "o2");
    }
  }  return g;
}

// What it comes apart into (Projectiles/Warrior/Moves/VertebraLash, D-077): a vertebra, a small one
// for the end of the spine, and the fang at its point. They point right, the crest up.
const map = { 1: "o1", 2: "o2", 3: "o3", 4: "o4", t: "t", u: "t1", R: "R" };
const spine = [
  K.pic([
    "............",
    ".....44.....",
    "....443.....",
    "...4332.....",
    "..4433321...",
    ".143R33221..",
    ".143R33221..",
    "..3322211...",
    "...u.u.u....",
    "...t.t.t....",
    "............",
    "............"], map),
  K.pic([
    "............",
    "............",
    ".....43.....",
    "....432.....",
    "...44321....",
    "..143R221...",
    "..1332211...",
    "...u..u.....",
    "...t..t.....",
    "............",
    "............",
    "............"], map),
  K.pic([
    "............",
    "............",
    "..44........",
    "..4443......",
    ".144334444..",
    ".1R333333t44",
    ".1R22222uut.",
    "..1222u.....",
    "...11.......",
    "............",
    "............",
    "............"], map),
];

module.exports = {
  name: "BonewardenSabre",
  sprites: [
    { path: "Content/Items/Weapons/Warrior/BonewardenSabre", W: N, H: N, frames: 4, ticks: 9, palette, dark: "221812", glow: "RQEF", draw },
    { path: "Content/Projectiles/Warrior/Moves/VertebraLash", W: 12, H: 12, frames: 3, ticks: 0, palette, dark: "221812", draw: (f) => spine[f] },
  ],
};