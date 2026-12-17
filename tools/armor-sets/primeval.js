// tools/armor-sets/primeval.js -- the Primeval, the Beast Tamer's last rung.
// Redrawn 2026-12-16 as its own set (D-067).
//
// The first beast's skull worn as the whole head: a bone skull over the face with its socket lit
// green, a dark nose hole and a row of teeth, crowned with two branching antlers; a jade plate under
// a bone collar with a green vein glowing through it, a bone belt, jade tassets; a great jade
// pauldron rimmed in bone; bone cuffs; jade greaves with a bone knee and a green seam.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("2E6A5A"),
  ...K.ramp("2E6A5A", "12345"),
  ...K.ramp("D8C890", "bBC"),
  x: [10, 30, 24], G: [96, 240, 176], g: [60, 170, 120],
};

const HELM = K.art({
  0: [[2, "o"], [6, "o"], [12, "o"], [14, "o"]],
  1: [[1, "oCo"], [5, "oCo"], [11, "oCo"], [13, "oCo"]],
  2: [[1, "oCo"], [5, "oCo"], [10, "oCCCo"]],
  3: [[0, "oCCCCCCCo"], [9, "oCo"]],
  4: [[0, "ooooo"], [5, "oBCCCCBo"]],
  5: [4, "obBCCCCCBBo"],
  6: [3, "obBBBCCCCBBBo"],
  7: [3, "obBBBBBBBBBBo"],
  8: [3, "o2bBBBBBxGxBo"],
  9: [3, "o2bBBBBBBxBBo"],
  10: [3, "o12bBBBBBBxBo"],
  11: [3, "o12bbbbbbbbbo"],
  12: [4, "o12oCoCoCoo"],
  13: [[8, "o"], [10, "o"], [12, "o"]],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "obBCCCBbo"],
  15: [6, "o2345G43o"],
  16: [6, "o234G443o"],
  17: [6, "o23G432o"],
  18: [6, "obBCCBbo"],
  19: [6, "o234432o"],
  20: [6, "o123321o"],
});
const TASSETS = K.art({
  21: [8, "o3443o"],
  22: [8, "obBBbo"],
  23: [9, "oooo"],
});

const PAULDRON = K.art({
  12: [3, "ooooo"],
  13: [2, "o45554o"],
  14: [2, "o34443o"],
  15: [2, "obBBBbo"],
  16: [3, "ooooo"],
});

module.exports = {
  name: "Primeval",
  helmItem: "PrimevalSkull", bodyItem: "PrimevalPlate", legsItem: "PrimevalGreaves",
  main: "2E6A5A", accent: "60F0B0",
  palette,
  glow: "gG", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO, TASSETS),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.3, ["C", "B", "b"]], [1.01, ["4", "3", "2"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["4", "3", "2"], boot: ["3", "2", "1"], knee: "C", toe: "B", shinLine: "G" }),
};
