// Bonewarden Sabre -- the dungeon warden's own spine (D-069, reforged in D-078). The blade IS a row of
// vertebrae, each with its thorn behind and its cutting tooth in front, held in line by a cord of old
// blood that smoulders between them, and a fang for a point: it looks like it comes apart, and it does
// (VertebraLash). It grows out of a skull whose eyes kindle; the pommel is the knuckle of a thigh bone.
// Light from the top-left: the spine side (low v).
"use strict";
const F = require("../weapon-forge.js");
const K = F.K, N = 34;

const palette = {
  ...F.ramp("o", F.METAL.bone.slice(0, 5)),
  t: "FFFDEE", t1: "C8B088",                                              // teeth
  k: "241820",                                                            // hollows
  R: "D84020", Q: "FF9048",                                               // the cord of blood (glow)
  E: "FF5A28", F: "FFD070",                                               // the eyes (glow)
};
const PATH = [[17, 0], [25, -1.9], [34, -2.1], [41, 0.4]];

function draw(f, hilt) {
  const s = F.forge(N, palette);
  const c = F.curve(PATH), ember = f === 3 ? "Q" : "R";
  const at = (t) => { let i = c.at.findIndex((q) => q >= t); if (i < 1) i = 1; const [a, b] = [c.p[i - 1], c.p[i]], l = Math.hypot(b[0] - a[0], b[1] - a[1]); return { u: b[0], v: b[1], du: (b[0] - a[0]) / l, dv: (b[1] - a[1]) / l }; };
  const from = (q, x, y) => [q.u + q.du * x - q.dv * y, q.v + q.dv * x + q.du * y];
  // the grip: a thigh bone, its knuckle the pommel
  s.tube([[4.4, 0], [12, 0]], [[0, 1.5], [2.5, 1.1], [7, 1.1], [9, 1.5]], "o");
  s.ball(4.4, -1.4, 1.6, "o", { ink: 0 }); s.ball(4.4, 1.4, 1.6, "o", { ink: 0 });
  if (!hilt) {
  // the cord
  s.tube(PATH, 0.95, ({ t }) => (F.mod(t - f * 1.5, 6) < 1.6 ? "Q" : ember));
  // the fang at the end
  s.blade({ path: [[37.4, -1], [41.4, 0.4], [44.6, 3.4]], wide: [[[0, 2], [4, 1.6], [8, 0.2]], [[0, 2.2], [4, 1.2], [8, 0.2]]], skin: ({ t, d }) => (t < 1 ? "o3" : d < -0.4 ? "t" : d < 0.6 ? "o4" : "o3") });
  // the vertebrae, the far ones first
  for (let i = 4; i >= 0; i--) {
    const q = at(2.9 + i * 4.6), k = 1 - i * 0.05;
    s.tube([from(q, 0.4, -1), from(q, -0.8, -3 * k), from(q, -2.6, -4.4 * k)], [[0, 1.3], [2, 1], [4.2, 0.35]], "o", { ink: 0 });   // the thorn behind
    s.plate([from(q, -1.6, 1), from(q, 1.7, 1), from(q, 1.5, 4.3 * k)], "o", { bevel: 0.8, tones: [5, 5, 4, 4], face: 4, ink: 0 });    // the tooth in front
    s.plate([from(q, -1.5, -1.7), from(q, 1.4, -1.9), from(q, 1.7, 1.6), from(q, -1.3, 1.8)], "o", { bevel: 0.9, face: 3, tones: [5, 4, 2, 1], ink: 0 });
  }
  }
  // the skull the blade grows from: brow, cheeks, sockets, teeth
  s.ball(14.6, 0, 4, "o");
  s.tube([[11.4, -1.5], [11.4, 1.5]], 1.7, "o", { ink: 0 });
  for (const v of [-1.9, 1.9]) { s.ball(13.4, v, 1.15, () => "k", { ink: 0 }); s.dot(13.5, v, f % 2 ? "F" : "E"); }
  s.dot(11.6, 0, "k");
  for (const v of [-1.5, 0, 1.5]) s.dot(9.9, v, "t");
  for (const v of [-0.75, 0.75]) s.dot(9.9, v, "o1");
  return s.g;
}

// What it comes apart into (Projectiles/Warrior/Moves/VertebraLash, D-077): a vertebra, a small one
// for the end of the spine, and the fang at its point. They point right, the crest up.
const map = { 1: "o2", 2: "o3", 3: "o4", 4: "o5", t: "t", u: "t1", R: "R" };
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
    { path: "Content/Items/Weapons/Warrior/BonewardenSabre", W: N, H: N, frames: 4, ticks: 9, palette, dark: "1C1018", rim: [0.6, 0.78], ol: { t: "o", k: "o" }, glow: "RQEF", draw },
    { path: "Content/Items/Weapons/Warrior/BonewardenSabre_Hilt", W: N, H: N, palette, dark: "1C1018", rim: [0.6, 0.78], ol: { t: "o", k: "o" }, glow: "RQEF", draw: () => draw(0, true) },   // for the moves where the blade is somewhere else
    { path: "Content/Projectiles/Warrior/Moves/VertebraLash", W: 12, H: 12, frames: 3, ticks: 0, palette, dark: "221812", draw: (f) => spine[f] },
  ],
};