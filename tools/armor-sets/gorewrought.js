// tools/armor-sets/gorewrought.js -- Gorewrought, the Swordsman's second Hardmode rung (Hallowed).
// Redrawn 2026-12-16 as its own set (D-067).
//
// "Wine plate with bone straps and a golden plume sweeping back": a long-tailed sallet with a dark
// visor slit and a golden plume streaming from its crest; a wine breastplate held by two bone straps
// with gold buckles, a bone belt, gold-trimmed tassets; a rounded pauldron with a gold rim over a
// second lame; gold cuffs; wine greaves with a gold knee and bone toes.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("6E1A34"),
  ...K.ramp("6E1A34", "12345"),
  ...K.ramp("D8C4A0", "bBC"),
  ...K.ramp("F0C050", "aAY", { mid: 1 }),
};

const HELM = K.art({
  2: [3, "ooooo"],
  3: [1, "ooYYYAoo"],
  4: [[5, "oooooo"], [0, "oYAAao"]],
  5: [[4, "o34555543o"], [0, "oAao"]],
  6: [[3, "o2345555543o"], [0, "oao"]],
  7: [[3, "o12344444443o"], [1, "o"]],
  8: [3, "o1233aoooooo"],
  9: [2, "oo122333333o"],
  10: [1, "oo1122333333o"],
  11: [0, "o21112233333o"],
  12: [0, "oo11122223o"],
  13: [3, "oooooooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o23C45C3o"],
  15: [6, "o23C44C3o"],
  16: [6, "o23Y43Y2o"],
  17: [6, "o23C33Co"],
  18: [6, "oCBYYBCo"],
  19: [6, "o123321o"],
  20: [6, "o112211o"],
});
const TASSETS = K.art({
  21: [8, "o3443o"],
  22: [8, "oaYYao"],
  23: [9, "oooo"],
});

const PAULDRON = K.art({
  11: [4, "ooooo"],
  12: [3, "o34554o"],
  13: [2, "o234554o"],
  14: [2, "oC3443Co"],
  15: [2, "oaYYYYao"],
  16: [3, "o2332o"],
  17: [4, "oooo"],
});

module.exports = {
  name: "Gorewrought",
  helmItem: "GorewroughtHelm", bodyItem: "GorewroughtChest", legsItem: "GorewroughtGreaves",
  main: "6E1A34", accent: "F0C050",
  palette,
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO, TASSETS),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.3, ["Y", "A", "a"]], [1.01, ["4", "3", "2"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["5", "3", "2"], boot: ["3", "2", "1"], knee: "Y", toe: "C", shinLine: "a" }),
};
