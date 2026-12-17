// tools/armor-sets/aegisbulwark.js -- Aegis Bulwark, the Guardian's second Hardmode rung (Hallowed).
// Redrawn 2026-12-16 as its own set (D-067).
//
// "Ceremonial gold over deep blue steel": a gold helm with great gold wings swept back from the
// temple, a cyan stone on the brow and a deep blue face plate with one cyan eye; a deep blue
// breastplate under a gold collar, carrying the aegis (a gold sun disc with a cyan heart), a gold
// belt and gold tassets; a gold pauldron with a cyan stone over a blue lame; blue sleeves, gold
// gauntlets; blue greaves under gold thighs, a gold knee, cyan toes.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("24406A"),
  ...K.ramp("C8A24A", "12345"),
  ...K.ramp("24406A", "dDE", { mid: 1 }),
  c: [70, 170, 210], C: [140, 228, 250], W: [235, 252, 255],
};

const HELM = K.art({
  2: [1, "ooo"],
  3: [[6, "oooooo"], [0, "o554o"]],
  4: [[5, "o3455543o"], [0, "o4543oo"]],
  5: [[4, "o234555543o"], [1, "o3432o"]],
  6: [[3, "o123455Cc32o"], [1, "oo321o"]],
  7: [[3, "o12334DEEEDo"], [3, "ooo"]],
  8: [3, "o1223DDDCCDo"],
  9: [3, "o1222DDDDDdo"],
  10: [3, "o1122dDDDdo"],
  11: [4, "o112ddddo"],
  12: [5, "o11oooo"],
  13: [6, "ooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o3455543o"],
  15: [6, "odDE454Do"],
  16: [6, "odD45C5Do"],
  17: [6, "odDE343o"],
  18: [6, "o345543o"],
  19: [6, "odDDDDdo"],
  20: [6, "oddDDddo"],
});
const TASSETS = K.art({
  21: [8, "o4554o"],
  22: [8, "o2332o"],
  23: [9, "oooo"],
});

const PAULDRON = K.art({
  11: [4, "oooo"],
  12: [3, "o4554o"],
  13: [2, "o345C43o"],
  14: [2, "o234432o"],
  15: [2, "oDEEEEDo"],
  16: [3, "oooooo"],
});

module.exports = {
  name: "AegisBulwark",
  helmItem: "AegisBulwarkHelm", bodyItem: "AegisBulwarkChest", legsItem: "AegisBulwarkGreaves",
  main: "C8A24A", accent: "6ED0F0",
  palette,
  glow: "cCW", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO, TASSETS),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["E", "D", "d"], [[0.3, ["5", "4", "3"]], [1.01, ["4", "3", "2"]]]),
  legs: (m, l) => K.greaves(m, l, { thigh: ["4", "3", "2"], shin: ["E", "D", "d"], boot: ["4", "3", "2"], knee: "5", toe: "C" }),
};
