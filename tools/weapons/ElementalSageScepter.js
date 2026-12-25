// ELEMENTAL SAGE SCEPTER, drawn a second time (D-078, 2026-12-24) -- Skeletron's own: a staff of knuckle
// bones, one on another, and over it a small heaven. A pale moon hangs between two hoops of gold set
// across each other, and the four elements ride the hoops like planets: a quarter of the way on in each
// frame, so that they meet, as its spells do.
"use strict";
const F = require("../weapon-forge.js");
const { ramp, mod, clamp, METAL } = F;
const N = 30;
const palette = {
  ...ramp("b", METAL.bone), ...ramp("g", METAL.gold), ...ramp("q", ["4A4A86", "8484C4", "C4C4F0", "F0F0FF", "FFFFFF"]),
  ...ramp("F", ["B0301A", "FF7A26", "FFC060", "FFF4C0"]), ...ramp("A", ["2450B0", "4A9AF0", "98D6FF", "F0FCFF"]), ...ramp("V", ["2A8464", "5CD494", "B4F6CC", "F6FFF8"]), ...ramp("T", ["6E4420", "C48A48", "F0C880", "FFF2D0"]),
};
const U = 27, R = 7.6;
// a point of a hoop: at an angle round it, and whether it is on the near side
const hoop = (which, a) => {
  const x = Math.cos(a) * R, y = Math.sin(a) * R * 0.36, t = which ? 0.78 : -0.78;
  return [U + x * Math.cos(t) - y * Math.sin(t), x * Math.sin(t) + y * Math.cos(t), Math.sin(a) * (which ? 1 : -1) > 0];
};

function draw(f) {
  const s = F.forge(N, palette);
  s.tube([[2, 0], [18.4, 0]], ({}) => 0.9, "b");
  for (let i = 0; i < 6; i++) s.oval(3 + i * 2.9, 0, 1.35, 1.55 + (i === 5 ? 0.5 : 0), "b", { ink: 2 });             // the knuckles
  s.lay((u, v) => (u > 9.4 && u < 10.8 && Math.abs(v) < 1.7 ? "g" + (v < -0.4 ? 5 : v < 0.6 ? 4 : 2) : ""), { ink: 1 });
  for (const e of [-1, 1]) s.tube([[17.6, 0], [19.4, e * 2.6], [21.8, e * 3]], [[0, 1.2], [5, 0.5]], "b", { ink: 1 });    // two fingers of bone, open under it
  const bead = (which, a, k) => { const [u, v] = hoop(which, a); s.ball(u, v, 1.75, ({ m, tone }) => k + (m < 0.45 && tone > 2 ? 4 : clamp(tone, 1, 3)), { ink: 1 }); };
  const beads = [[0, f * Math.PI / 8 + 0.5, "F"], [0, f * Math.PI / 8 + 0.5 + Math.PI, "A"], [1, -f * Math.PI / 8 + 1.1, "V"], [1, -f * Math.PI / 8 + 1.1 + Math.PI, "T"]];
  const ringOf = (which, front) => {
    for (let i = 0; i < 90; i++) { const [u, v, near] = hoop(which, (i / 90) * Math.PI * 2); if (near === front) s.dot(u, v, "g" + (front ? (v - u + U < 0 ? 5 : 4) : 2), { free: true }); }
  };
  for (const w of [0, 1]) ringOf(w, false);
  for (const [w, a, k] of beads) if (!hoop(w, a)[2]) bead(w, a, k);
  s.ball(U, 0, 2.9, ({ m, tone, u, v }) => (m < 0.99 && mod(Math.floor(u * 1.3) * 3 + Math.floor(v * 1.3) * 5, 9) === 0 && tone < 5 ? "q" + clamp(tone - 1, 1, 5) : "q" + clamp(tone, 1, 5)), { ink: 2 });      // the moon
  for (const w of [0, 1]) ringOf(w, true);
  for (const [w, a, k] of beads) if (hoop(w, a)[2]) bead(w, a, k);
  return s.g;
}
module.exports = { name: "ElementalSageScepter", sprites: [{ path: "Content/Items/Weapons/Magic/ElementalSageScepter", W: N, H: N, frames: 4, ticks: 9, palette, dark: "1A1220", glow: ["F2", "F3", "F4", "A2", "A3", "A4", "V2", "V3", "V4", "T2", "T3", "T4"], draw }] };
