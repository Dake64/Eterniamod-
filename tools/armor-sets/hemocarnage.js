// tools/armor-sets/hemocarnage.js -- Hemocarnage, the Swordsman's first Hardmode rung (Adamantite).
// Redrawn 2026-12-16 as its own set (D-067).
//
// "Armour that bleeds: plates like a ribcage over bone": a blood-red sallet with one bone horn swept
// back from the temple, a burning red slit and a bone jaw of fangs; a ribcage of bone across the
// chest with the red glowing between the ribs; a blood pauldron with two bone spikes; bone bracers;
// greaves with a red seam, a bone knee and bone toes.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("8A1420"),
  ...K.ramp("8A1420", "12345"),
  ...K.ramp("B0A488", "bBC"),
  R: [255, 96, 112], W: [255, 208, 200],
};

const HELM = K.art({
  1: [3, "oo"],
  2: [2, "oCo"],
  3: [[5, "oooooo"], [2, "oCBo"]],
  4: [[4, "oo3455543oo"], [3, "oBbo"]],
  5: [[3, "o2345555432o"], [4, "oBb"]],
  6: [3, "o12344444321o"],
  7: [3, "o1233333333o"],
  8: [3, "o123333RRWRo"],
  9: [3, "o1223333333o"],
  10: [3, "o1222CCCCCo"],
  11: [3, "o1122CoCoCo"],
  12: [4, "o112ooooo"],
  13: [5, "oooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o234CC43o"],
  15: [6, "o2BBCBB3o"],
  16: [6, "o23RCR32o"],
  17: [6, "o2BBCBBo"],
  18: [6, "o2bbCbbo"],
  19: [6, "o122R21o"],
  20: [6, "o112221o"],
});
const TASSETS = K.art({
  21: [8, "o2BB2o"],
  22: [8, "oooooo"],
});

const PAULDRON = K.art({
  10: [[3, "o"], [6, "o"]],
  11: [[2, "oCo"], [5, "oCo"]],
  12: [2, "oBooBo"],
  13: [2, "o45554o"],
  14: [2, "o34443o"],
  15: [2, "o2RRR2o"],
  16: [3, "ooooo"],
});

module.exports = {
  name: "Hemocarnage",
  helmItem: "HemocarnageHelm", bodyItem: "HemocarnageChest", legsItem: "HemocarnageGreaves",
  main: "8A1420", accent: "FF6070",
  palette,
  glow: "RW", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO, TASSETS),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.35, ["C", "B", "b"]], [1.01, ["3", "2", "1"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["4", "3", "2"], boot: ["2", "1", "1"], knee: "C", toe: "B", shinLine: "R" }),
};
