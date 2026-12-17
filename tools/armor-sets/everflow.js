// tools/armor-sets/everflow.js -- Everflow, the Infinity Mage's second rung.
// Redrawn 2026-12-16 as its own set (D-067). The head is a DIADEM: the whole hair shows (DrawFullHair).
//
// "A perpetual current; cloth that flows over pale linen": a thin silver diadem with a water drop on
// the brow, a ribbon of water running from it down the back of the hair; a teal mantle closed by a
// water drop over a linen robe banded with a wave; a teal shoulder drape; linen gloves with a wave
// at the wrist; a linen skirt with a water hem and a current down the front.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("2E7A8A"),
  ...K.ramp("2E7A8A", "12345"),
  ...K.ramp("B8C0B0", "nN", { mid: 1 }),
  s: [150, 170, 182], S: [216, 226, 232],
  c: [110, 200, 230], C: [168, 240, 255], W: [235, 252, 255],
};

const HELM = K.art({
  6: [4, "ooooooooooo"],
  7: [[3, "osSSSSSSSCWo"], [1, "oo"]],
  8: [[4, "oooooooocCo"], [1, "oCco"]],
  9: [[12, "oco"], [0, "oco"]],
  10: [[13, "o"], [0, "oCo"]],
  11: [1, "oco"],
  12: [2, "o"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o2345543o"],
  15: [6, "o2344C43o"],
  16: [6, "o1nNNNn2o"],
  17: [6, "onNNNNno"],
  18: [6, "occCCcco"],
  19: [6, "onNNNNno"],
  20: [6, "onnNNnno"],
});

const PAULDRON = K.art({
  12: [4, "ooo"],
  13: [3, "o455o"],
  14: [3, "o3443o"],
  15: [3, "o2cC2o"],
  16: [4, "oooo"],
});

module.exports = {
  name: "Everflow",
  helmItem: "EverflowCrown", bodyItem: "EverflowRobe", legsItem: "EverflowLeggings",
  main: "2E7A8A", accent: "A8F0FF",
  hair: "full",
  robe: true,
  palette,
  glow: "cCW", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.45, ["N", "n", "n"]], [0.55, "C"], [1.01, ["N", "n", "n"]]]),
  legs: (m, l) => K.robeLegs(m, l, { cloth: ["N", "N", "n"], hem: ["C", "c", "2"], feet: "1", centre: "c" }),
};
