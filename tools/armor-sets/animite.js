// tools/armor-sets/animite.js -- the Animite set, tier 2 soul-metal (mid pre-Hardmode). Redrawn
// 2026-12-16 as its own set (D-067), not a family; the owner approved the concept the same day.
//
// "Brass, the first metal with shine": a legionary of the Soul. An open brass galea with an ivory
// plume that runs front to back and falls down the back like a tail, an ivory brow band with a
// lit rune; a brass cuirass with an ivory rune on the chest, a leather belt and pteruges (leather
// strips) over the thighs; a pauldron of brass lames; leather sleeves, brass vambraces with an
// ivory band; brass greaves with a polished knee, leather boots.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: [40, 22, 12],
  1: [80, 46, 26], 2: [134, 86, 38], 3: [192, 144, 46], 4: [226, 190, 96], 5: [250, 236, 176], // brass, red-brown -> yellow-white
  l: [56, 32, 22], L: [94, 58, 36], M: [136, 92, 56],                                          // leather
  i: [150, 136, 112], I: [222, 212, 182], J: [250, 246, 228],                                  // ivory
  W: [255, 250, 200],                                                                          // the rune's light
};

const HELM = K.rows({
  1: "......oooooo........",
  2: ".....oJIJIJIJo......",
  3: "....oIiIiIiIiIo.....",
  4: "...oIooo4554ooo.....",
  5: "...oIoo345543o......",
  6: "...oio34433221o.....",
  7: "...oIo23332211o.....",
  8: "...oio2iIIIIJWo.....",
  9: "...oIo2o34o.........",
  10: "...oio1o3Io.........",
  11: "....oo1o34o.........",
  12: "....o321o2o.........",
  13: ".....oooooo.........",
});
const TORSO = K.rows({
  13: "......oo.....o......",
  14: "......o1o34554o.....",
  15: "......o1234I43o.....",
  16: "......o123IWI3o.....",
  17: "......o1233I2o......",
  18: "......o12o232o......",
  19: "......olLoL5Lo......",
  20: "......oloLMLMo......",
});
const PTERUGES = K.rows({
  21: "........oLoMoLo.....",
  22: "........oLoMoLo.....",
  23: "........ooooooo.....",
});
const torso = (m) => K.stampTorso(m, TORSO, PTERUGES);

const PAULDRON = K.rows({
  12: "....oooo............",
  13: "...o4554o...........",
  14: "...o3443o...........",
  15: "...o1221o...........",
  16: "...oiIIio...........",
  17: "....oooo............",
});

const arm = (armM, handM) => K.limb(armM, handM, ["M", "L", "l"], [[0.34, ["5", "4", "3"]], [0.6, "I"], [1.01, ["M", "L", "l"]]]);

function legs(m, copperLum) {
  const { c, inner, box: b, legs: each } = K.legBase(m, copperLum);
  for (let y = 0; y < K.H; y++) for (let x = 0; x < K.W; x++) {
    const i = K.at(x, y);
    if (!inner[i]) continue;
    c[i] = y >= b.y1 - 1 ? K.light(c, inner, x, y, ["M", "L", "l"]) : K.light(c, inner, x, y, ["4", "3", "2"]);
  }
  for (const leg of each) {
    const top = Math.min(...leg.map((p) => p[1])), bottom = Math.max(...leg.map((p) => p[1]));
    if (bottom - top < 2) continue;
    const kneeRow = leg.filter((p) => p[1] === top + 1);
    if (!kneeRow.length) continue;
    const front = kneeRow.reduce((a, p) => (p[0] > a[0] ? p : a));
    c[K.at(front[0], front[1])] = "5";
  }
  return c;
}

module.exports = {
  name: "Animite",
  helmItem: "AnimiteHelm", bodyItem: "AnimiteChest", legsItem: "AnimiteGreaves",
  palette,
  glow: "W", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso,
  shoulder: () => PAULDRON,
  arm,
  legs,
};
