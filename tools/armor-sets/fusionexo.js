// tools/armor-sets/fusionexo.js -- the Fusion Exo, the Energy Gunner's definitive rung (the RED LINE).
// Redrawn 2026-12-16 as its own set (D-067).
//
// A closed white helm with one wide orange visor across the face and a dark grey vented jaw; white
// plates joined by dark seams with an orange core at the heart, a dark grey waist, white tassets; a
// great white pauldron striped orange; dark cuffs, white gauntlets; white greaves with an orange
// knee, dark seams and bright toes.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("4A505C"),
  ...K.ramp("C8CCD6", "12345", { mid: 3 }),
  ...K.ramp("4A505C", "dD", { mid: 1 }),
  q: [255, 112, 48], Q: [255, 192, 124],
};

const HELM = K.art({
  3: [6, "oooooo"],
  4: [4, "oo455554oo"],
  5: [3, "o3455555543o"],
  6: [3, "o2345555543o"],
  7: [3, "o2344444443o"],
  8: [3, "o233QqqqqQqo"],
  9: [3, "o222qqqqqqqo"],
  10: [3, "o1d2222222o"],
  11: [3, "o1dDDDDDdo"],
  12: [4, "o1ddddo"],
  13: [5, "ooooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o3455543o"],
  15: [6, "o34d5d43o"],
  16: [6, "o23dQd32o"],
  17: [6, "o23dqd2o"],
  18: [6, "oDDDDDDo"],
  19: [6, "o234432o"],
  20: [6, "o123321o"],
});
const TASSETS = K.art({
  21: [8, "o4dd4o"],
  22: [8, "oooooo"],
});

const PAULDRON = K.art({
  11: [4, "oooo"],
  12: [3, "o4554o"],
  13: [2, "o345543o"],
  14: [2, "oqqQQqqo"],
  15: [2, "o233332o"],
  16: [3, "oooooo"],
});

module.exports = {
  name: "FusionExo",
  helmItem: "FusionExoHelm", bodyItem: "FusionExoPlate", legsItem: "FusionExoGreaves",
  main: "C8CCD6", accent: "FF7030",
  palette,
  glow: "qQ", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO, TASSETS),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.3, ["D", "d", "d"]], [1.01, ["4", "3", "2"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["4", "3", "2"], boot: ["D", "d", "d"], knee: "q", shinLine: "d", toe: "Q" }),
};
