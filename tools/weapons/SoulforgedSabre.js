// Soulforged Sabre -- Prototype-01's (D-069, reforged in D-078), in 01's colours: lavender bone, dark
// armour, violet light. Four armoured claws hold a caged Soul for a guard; the blade is three plates
// of bone jointed like 01's arm, one circuit running from the Soul to the point; a chip is missing
// from its back: 01 was never finished.
// Light from the top-left: the spine side (low v).
"use strict";
const F = require("../weapon-forge.js");
const N = 34;

const palette = {
  ...F.ramp("b", ["3A2E5C", "6A5C94", "9C90C2", "CCC2E4", "F0EAFA", "FFFFFF"]),    // lavender bone
  ...F.ramp("d", ["171226", "2C2444", "4A4068", "746A94", "A8A0C0"]),              // dark armour
  V: "8A34E8", H: "C884FF", W: "FBEAFF",                                           // the Soul (glow)
};
const JOINTS = [17, 25.4, 33.6, 46.4];

function draw(f) {
  const s = F.forge(N, palette);
  s.tube([[4.4, 0], [14, 0]], 1.3, ({ t, d }) => (F.mod(Math.round((t - d) * 1.4142), 5) < 1 ? "d1" : "d" + (d < -0.4 ? 5 : d < 0.4 ? 3 : 2)));
  s.plate([[2, 0], [4.2, -2.1], [6, -1.2], [6, 1.2], [4.2, 2.1]], "b", { bevel: 1, face: 3, tones: [5, 4, 2, 2] });
  // the blade: three plates of a curved line, each tucked under the next
  const path = [[17, 0], [27, -1.3], [36, -1], [45.2, 0.5]];
  const wide = [[[0, 2.6], [20, 2.6], [25.6, 1.7], [29.6, 0]], [[0, 2.6], [18, 3], [25, 2.2], [29.6, 0.2]]];
  s.blade({
    path, wide,
    skin: ({ t, d, a, b, u }) => {
      const j = u + d * 0.8;
      if (Math.abs(j - JOINTS[1]) < 0.55 || Math.abs(j - JOINTS[2]) < 0.55) return "d2";     // the joints
      if (d < -a + 1.5 && t > 20.4 && t < 22.6) return "";                                    // the chip
      if (d > b - 0.8) return "b6";
      if (d < -a + 0.75) return "b5";
      const past = j > JOINTS[2] ? j - JOINTS[2] : j > JOINTS[1] ? j - JOINTS[1] : j - JOINTS[0];
      if (past < 1.8) return d < 0 ? "b3" : "b2";                                             // the shadow each plate lies in
      return d < 0 ? (past > 4 && past < 5.8 ? "b5" : "b4") : "b3";
    },
  });
  // the circuit, its light running to the point
  const c = F.curve(path);
  s.lay((u, v) => { const q = F.near(c, u, v), step = q.t > 5 && q.t < 11 ? 0.7 : q.t > 17 && q.t < 22 ? -0.7 : 0; if (q.past > 0.3 || q.t > 26 || Math.abs(q.d - step) > 0.42) return ""; const p = F.mod(q.t - f * 6.5, 26); return p < 3.4 ? "W" : p < 8 ? "H" : "V"; }, { ink: 0 });
  // the claws: two long ones that close over the Soul, two short ones behind it
  for (const k of [-1, 1]) {
    s.tube([[12.8, 0.8 * k], [11, 3.4 * k], [8.8, 5 * k]], [[0, 1.6], [3, 1.2], [6, 0.3]], "d");
    s.tube([[13, 0.8 * k], [12.8, 4.6 * k], [16.6, 6.6 * k], [21, 4.6 * k]], [[0, 1.9], [5, 1.7], [9, 1.2], [13.4, 0.3]], "d");
  }
  // the Soul
  const r = [2.1, 2.3, 2.6, 2.3][f];
  s.ball(15.6, 0, 3.3, "d");
  s.ball(15.6, 0, r, ({ du, dv, m }) => (m < 0.5 && dv < 0.3 ? "W" : dv < 0.35 ? "H" : "V"), { ink: 0 });
  return s.g;
}

module.exports = {
  name: "SoulforgedSabre",
  sprites: [{ path: "Content/Items/Weapons/Boss/SoulforgedSabre", W: N, H: N, frames: 4, ticks: 8, palette, dark: "0E0A1C", rim: [0.6, 0.78], glow: "VHW", draw }],
};
