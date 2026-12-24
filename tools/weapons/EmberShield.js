// Ember Shield -- the SLAM (D-078): the door of a furnace, black iron on its hinges, riveted, with a grate
// in it. The fire behind the grate is what it holds: embers, a flame for each blow it took, and with three
// it licks out over the top (ERUPTION).
"use strict";
const F = require("../weapon-forge.js");
const { ramp, clamp } = F;
const N = 20;
const palette = {
  ...ramp("k", ["1C1418", "3A2C32", "5C484C", "866C68", "B89C8C", "E8D4BC"]), ...ramp("h", ["5A1810", "9A2C14", "D85420"]),
  e: "2A0A0A", D: "8C1E10", L: "F06A1C", M: "FFC040", W: "FFF6C8",
};

function draw(f) {
  const s = F.flat(N, N, palette), tone = F.bulge(10, 11, 8.5, 9, 0.8);
  if (f > 1) for (const [x, h] of f === 3 ? [[6.4, 3], [9.4, 4.6], [12.6, 3.6]] : [[8.8, 2.6], [12, 3]])       // out over the top
    s.tube([[x, 5.4], [x + (x % 2 ? 0.6 : -0.4), 5.4 - h]], [[0, 1.7], [h, 0.45]], ({ t }) => (t < 1.5 ? "M" : "L"), { ink: 0 });
  s.tube([[2.6, 8], [2.6, 10]], 1.5, "k"); s.tube([[2.6, 14], [2.6, 16]], 1.5, "k"); s.tube([[17.2, 10.6], [17.2, 13.2]], 1.2, "k");      // hinges, latch
  s.plate([[3.2, 7.6], [5.6, 5], [10, 4], [14.4, 5], [16.8, 7.6], [16.8, 17], [15, 19], [5, 19], [3.2, 17]], "k", {
    bevel: 1.2, tones: [5, 4, 2, 1], face: ({ u, v }) => "k" + clamp(tone(u, v) - 1, 2, 3),
  });
  const hot = f === 3 ? "h3" : f === 2 ? "h2" : f === 1 ? "h1" : "k1";
  const mouth = (u, v, o) => u > 6 - o && u < 14 + o && v < 16.6 + o && v > 8.6 - o + Math.abs(u - 10) ** 2 * 0.09;
  s.lay((u, v) => (mouth(u, v, 1) ? hot : ""), { ink: 0 });                                  // its lip takes the heat
  s.lay((u, v) => {
    if (!mouth(u, v, 0)) return "";
    const lick = [1, 3, 0, 2.4, 0.4, 2, 3.4, 1][(Math.floor(u - 6) + f * 3) % 8] * (f ? 1 : 0.5), high = 16.6 - [0.6, 2.2, 4.4, 7][f] - lick, w = (v - high) / (16.6 - high);
    return v < high - 1 ? "e" : w < 0.14 ? "D" : w < 0.55 ? "L" : w < 0.86 || f < 2 ? "M" : "W";
  }, { ink: 0 });
  for (const x of [8.5, 11.5]) s.lay((u, v) => (Math.abs(u - x) < 0.4 && mouth(u, v, 0) ? "k" + (f > 1 ? 1 : 3) : ""), { ink: 0 });
  s.lay((u, v) => (Math.abs(v - 12.5) < 0.5 && mouth(u, v, 0) ? "k" + (f > 1 ? 2 : 4) : ""), { ink: 0 });
  for (const [u, v] of [[4.5, 8.5], [15.5, 8.5], [4.5, 17.5], [15.5, 17.5], [10, 5.6]]) s.dot(u, v, "k6");
  return s.g;
}
module.exports = { name: "EmberShield", sprites: [{ path: "Content/Items/Weapons/Guardian/EmberShield", W: N, H: N, frames: 4, ticks: 6, palette, dark: "140808", glow: "DLMW", draw }] };
