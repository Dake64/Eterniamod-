// tools/armor-sets/gunslingerrig.js -- the Gunslinger Rig, the Gunslinger's second rung (the RHYTHM).
// Redrawn 2026-12-16 as its own set (D-067). The head is a HAT: the hair shows under it (DrawHatHair).
//
// "A powder rig with brass fittings, straps and cartridges": a dark brown wide-brimmed hat, its brim
// curling up at both ends, an orange band; a long open duster with a bandolier of orange shells on
// brass across the chest, a brass gun belt, the duster's panels hanging past the knees; a layered
// shoulder cape; leather gloves; dark trousers into boots with brass spurs.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("4A4038"),
  ...K.ramp("4A4038", "12345"),
  ...K.ramp("A07A30", "aAY", { mid: 1 }),
  q: [255, 144, 48], Q: [255, 204, 130],
};

const HELM = K.art({
  2: [6, "oooooo"],
  3: [5, "o345543o"],
  4: [5, "o3455443o"],
  5: [5, "o2344332o"],
  6: [[0, "oo"], [4, "oaqQqqqqao"], [15, "oo"]],
  7: [0, "o34444444444443o"],
  8: [1, "oo2222222222oo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o23444aqo"],
  15: [6, "o2344aq3o"],
  16: [6, "o234aq43o"],
  17: [6, "o23aq32o"],
  18: [6, "oaaYAaao"],
  19: [6, "o2343a2o"],
  20: [6, "o1232a1o"],
});
const DUSTER = K.art({
  21: [[5, "o32o"], [13, "o2o"]],
  22: [[5, "o32o"], [13, "o2o"]],
  23: [[5, "o21o"], [13, "o1o"]],
  24: [[5, "oooo"], [13, "ooo"]],
});

const PAULDRON = K.art({
  12: [4, "oooo"],
  13: [3, "o4554o"],
  14: [2, "o34443o"],
  15: [2, "o23332o"],
  16: [3, "ooooo"],
});

module.exports = {
  name: "GunslingerRig",
  helmItem: "GunslingerRigHelm", bodyItem: "GunslingerRigChest", legsItem: "GunslingerRigGreaves",
  main: "4A4038", accent: "FF9030",
  hair: "hat",
  palette,
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO, DUSTER),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.45, ["3", "2", "1"]], [1.01, ["2", "1", "1"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["4", "3", "2"], boot: ["5", "3", "2"], bootRows: 3, spur: "Y", knee: "a", toe: "Y" }),
};
