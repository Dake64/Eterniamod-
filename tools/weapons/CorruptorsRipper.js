// Corruptor's Ripper -- grown, not forged (D-069, reforged in D-078). A jaw of Corruption flesh bites
// down on the hand's side and its tongue is the blade: a long wavy muscle with hooked spines along its
// back and one vein of cursed fire that pulses to the point. An eye in the root of the jaw blinks; the
// tip burns.
// Light from the top-left: the spine side (low v).
"use strict";
const F = require("../weapon-forge.js");
const N = 32;

const palette = {
  ...F.ramp("p", ["241038", "46205E", "6E3A92", "9A62BE", "CC9CE0"]),              // corrupt flesh
  ...F.ramp("m", ["3A1230", "6E2448", "A8486A", "DC8494"]),                        // raw meat
  t: "F6EED0", t1: "B09C8C",                                                      // teeth
  V: "7ED820", H: "C8FF4A", L: "F6FFB8",                                          // cursed fire (glow)
  E: "E8FF70",                                                                    // the eye (glow)
  k: "180A20",
};

function draw(f) {
  const s = F.forge(N, palette);
  s.tube([[4, 0], [13, 0]], [[0, 1.7], [2.6, 1.2], [8, 1.3], [10.4, 2]], ({ t, d, tone }) => (F.mod(t - d, 2.8) < 0.8 ? "m1" : "m" + Math.min(4, tone)));
  // the spines along the back
  for (const [u, v, l] of [[23.4, -2.2, 4.4], [30, -1.6, 4.6], [36.4, -2, 3.8]]) s.tube([[u + 1.2, v + 1], [u - 0.4, v - l * 0.5], [u - 2.8, v - l * 0.8]], [[0, 1.8], [l * 0.6, 1.2], [l * 1.2, 0.4]], "p", { ink: 0 });
  // the tongue of a blade
  s.blade({
    path: [[15, 0], [21, -1.6], [27.4, 0.8], [34, -0.8], [39, 0.4], [42, 0]],
    wide: [[[0, 2.4], [8, 2.6], [20, 2.2], [26, 1.2], [30, 0.2]], [[0, 2.4], [7, 2.8], [14, 3], [21, 2.4], [26, 1.3], [30, 0.2]]],
    skin: ({ t, d, a, b }) => {
      const p = F.mod(t - f * 5.5, 22);
      if (Math.abs(d - 0.2) < 0.55 && t > 3) return p < 3 ? "L" : p < 8 ? "H" : "V";
      if (d > b - 0.8) return "p4";                                                       // a wet edge
      if (d < -a + 0.75) return "p5";
      return t < 3 ? "p1" : d < 0.2 ? "p3" : "p2";
    },
  });
  // the jaws: two horns of flesh closing on it, their teeth
  for (const k of [-1, 1]) {
    s.tube([[13, 1.6 * k], [14.4, 4.6 * k], [18.6, 5.8 * k], [22, 4 * k]], [[0, 2.3], [5, 1.9], [9, 1.4], [12, 0.6]], "p");
    for (const u of [16.4, 19.4]) s.plate([[u - 1, 4.4 * k], [u + 1, 4.4 * k], [u + 0.2, 2 * k]], "t", { bevel: 0, face: "", ink: 0 });
  }
  // the eye
  s.ball(13.6, 0, 2.7, "p");
  if (f === 3) s.stroke([[13.6, -1.6], [13.6, 1.6]], "p1");
  else { s.ball(13.6, 0, 1.6, ({ dv }) => (dv < 0 ? "L" : "E"), { ink: 0 }); s.stroke([[12.9, f === 1 ? 0.7 : 0], [14.3, f === 1 ? 0.7 : 0]], "k"); }
  // the tip burns
  const [x, y] = s.xy(41.7, 0).map(Math.round);
  s.at(x, y, "L"); s.at(x + (f % 2), y - 1, "H"); if (f !== 2) s.at(x + 1, y - 2 + (f === 3 ? 1 : 0), "V");
  return s.g;
}

module.exports = {
  name: "CorruptorsRipper",
  sprites: [{ path: "Content/Items/Weapons/Warrior/CorruptorsRipper", W: N, H: N, frames: 4, ticks: 8, palette, dark: "10061C", rim: [0.6, 0.78], ol: { t: "p" }, glow: "VHLE", draw }],
};
