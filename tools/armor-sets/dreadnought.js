// tools/armor-sets/dreadnought.js -- the Dreadnought, the Tech Summoner's last rung.
// Redrawn 2026-12-16 as its own set (D-067).
//
// A war machine's head: a gunmetal box bigger than a skull, riveted in steel, two exhaust stubs at
// the back, a dark slot across the front with one red eye burning in it and a vent grill for a jaw;
// a gunmetal chassis between steel collars with the same red eye in a slot on the chest, steel-rimmed
// tassets; a great square pauldron; steel cuffs; gunmetal greaves with a steel knee and a red seam.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("3C4458", 0.06),
  ...K.ramp("3C4458", "12345"),
  ...K.ramp("A8B0BC", "sS", { mid: 1 }),
  x: [14, 16, 24], r: [180, 40, 30], R: [255, 74, 58],
};

const HELM = K.art({
  0: [4, "ooo"],
  1: [4, "oSo"],
  2: [3, "ooooooooooooo"],
  3: [3, "o4S555555S54o"],
  4: [3, "o34444444443o"],
  5: [3, "o23333333332o"],
  6: [3, "o23333333332o"],
  7: [3, "o23333xxxxRxo"],
  8: [3, "o22222xxxxrxo"],
  9: [3, "o12222222222o"],
  10: [3, "o12xSxSxSx21o"],
  11: [3, "o11111111111o"],
  12: [3, "ooooooooooooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "osSSSSSso"],
  15: [6, "o2345543o"],
  16: [6, "o23xRx43o"],
  17: [6, "o234432o"],
  18: [6, "osSSSSso"],
  19: [6, "o234432o"],
  20: [6, "o123321o"],
});
const TASSETS = K.art({
  21: [8, "o3S43o"],
  22: [8, "o2332o"],
  23: [9, "oooo"],
});

const PAULDRON = K.art({
  11: [3, "oooooo"],
  12: [2, "o4S554o"],
  13: [2, "o344443o"],
  14: [2, "o233332o"],
  15: [2, "osSSSso"],
  16: [3, "ooooo"],
});

module.exports = {
  name: "Dreadnought",
  helmItem: "DreadnoughtHelm", bodyItem: "DreadnoughtChassis", legsItem: "DreadnoughtGreaves",
  main: "3C4458", accent: "FF4A3A",
  palette,
  glow: "R", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO, TASSETS),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.3, ["S", "s", "s"]], [1.01, ["4", "3", "2"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["5", "3", "2"], boot: ["S", "s", "s"], knee: "S", toe: "S", shinLine: "r" }),
};
