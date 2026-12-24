// Bloodletter Blade -- the Swordsman's own katana (D-069, reforged in D-078). A long blade with a true
// curve; its temper line is a wave of blood that runs to the point; a gold collar; a red spider lily
// for a guard, its petals curled back; a black grip laced so the crimson under it shows in diamonds.
// Light from the top-left: the spine side (low v).
"use strict";
const F = require("../weapon-forge.js");
const N = 34;

const palette = {
  ...F.ramp("s", ["2A2C42", "545C76", "8E9AB0", "C6D0DA", "F0F4F4", "FFFFFF"]),    // polished steel
  ...F.ramp("z", F.METAL.gold.slice(0, 5)),
  ...F.ramp("r", ["460A20", "8A1230", "D0243A", "FF5A54", "FFA48C"]),              // the lily, the cord
  ...F.ramp("k", ["140E1A", "2C2230", "54424E"]),                                  // black silk
  V: "C8102E", H: "FF5060",                                                       // the blood (glow)
};

function draw(f, hilt) {
  const s = F.forge(N, palette);
  // the grip: black lacing, crimson diamonds
  s.tube([[4, 0.5], [9, 0], [15, 0]], 1.35, ({ t, d }) => { const m = F.mod(Math.round(t * 1.4142), 4); return Math.abs(d) < 0.5 ? (m < 2 ? "r3" : "k2") : m === 3 ? "r2" : d < 0 ? "k3" : "k1"; });
  s.tube([[3.4, 0.6], [4.6, 0.5]], 1.45, "z");
  // the blade
  if (!hilt) s.blade({
    path: [[16.4, 0.5], [25, -0.7], [35, -0.7], [45.2, 0.6]], wide: [[[0, 1.7], [24, 1.6], [27.4, 1], [30, 0]], [[0, 1.7], [24, 1.6], [28, 1.2], [30, 0.4]]],
    skin: ({ t, d, a, b, long }) => {
      if (d > b - 0.8) return long - t < 4 || t % 9 < 7 ? "s6" : "s5";
      const wave = 0.35 + Math.sin(t * 0.8) * 0.4;                                      // the temper line
      if (d > wave - 0.1 && t > 1.6 && long - t > 2.6) return F.mod(t - f * 5, 20) < 5 ? "H" : "V";
      if (d < -a + 0.75) return "s3";
      return t < 2 ? "s3" : F.mod(t - d, 14) < 3 ? "s5" : "s4";
    },
  });
  s.tube([[16.2, -1.6], [16.2, 1.9]], 1.05, "z");                                         // the collar
  // the lily: three petals a side, thrown out and curled back toward the hand
  for (const k of [-1, 1]) {
    s.tube([[14.6, 1 * k], [17.4, 3.6 * k], [17, 6.6 * k], [14.4, 7.2 * k]], [[0, 1], [5, 0.95], [10, 0.45]], "r", { ink: 1 });
    s.tube([[14.4, 1 * k], [13.6, 4 * k], [11, 5.6 * k], [8.8, 5 * k]], [[0, 1], [4, 0.95], [8, 0.45]], "r", { ink: 1 });
  }
  s.ball(14.6, 0, 1.75, "r"); s.dot(14.6, -0.5, "z5"); s.dot(14.6, 0.5, "z4");
  return s.g;
}

module.exports = {
  name: "BloodletterBlade",
  sprites: [
    { path: "Content/Items/Weapons/Promotion/BloodletterBlade", W: N, H: N, frames: 4, ticks: 6, palette, dark: "0E0814", rim: [0.6, 0.78], glow: "VH", draw },
    { path: "Content/Items/Weapons/Promotion/BloodletterBlade_Hilt", W: N, H: N, palette, dark: "0E0814", rim: [0.6, 0.78], glow: "VH", draw: () => draw(0, true) },   // for the moves where the blade is somewhere else
  ],
};
