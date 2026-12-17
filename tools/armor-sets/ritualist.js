// tools/armor-sets/ritualist.js -- Ritualist, the Cursed Mage's pre-Hardmode rung (the Dark Ritual).
// Redrawn 2026-12-16 as its own set (D-067).
//
// A charcoal hood with a string of bone beads across the brow, one violet eye in its shadow, and a
// veil hanging from it over the face and past the chin, fringed with bone; a charcoal robe under a
// bone-trimmed mantle, a violet sigil glowing on the chest, a bone belt; a mantle shoulder with a
// bone charm; bone cuffs; a charcoal skirt with a bone hem and a violet line.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("3A3440", 0.06),
  ...K.ramp("3A3440", "12345", { mid: 1 }),
  ...K.ramp("C8B898", "bBC"),
  n: [52, 44, 62], N: [78, 68, 92], x: [16, 12, 20],
  v: [176, 112, 240], V: [224, 190, 255],
};

const HELM = K.art({
  3: [6, "oooooo"],
  4: [4, "oo345543oo"],
  5: [3, "o2345555432o"],
  6: [3, "o2345555443o"],
  7: [3, "o1CoCoCoCoCo"],
  8: [3, "o123332xvVxo"],
  9: [3, "o12221nnnnno"],
  10: [3, "o1221nNnnNno"],
  11: [3, "o121nnnnnnno"],
  12: [4, "o1nNnnNnno"],
  13: [5, "onnnnnno"],
  14: [6, "onNnno"],
  15: [7, "oCoCo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o2344443o"],
  15: [6, "obBCCBbbo"],
  16: [6, "o234v432o"],
  17: [6, "o23vVv2o"],
  18: [6, "o234v32o"],
  19: [6, "obBCCBbo"],
  20: [6, "o122221o"],
});

const PAULDRON = K.art({
  12: [4, "ooo"],
  13: [3, "o345o"],
  14: [3, "o2344o"],
  15: [3, "obBCbo"],
  16: [4, "oooo"],
  17: [5, "oCo"],
});

module.exports = {
  name: "Ritualist",
  helmItem: "RitualistHood", bodyItem: "RitualistRobe", legsItem: "RitualistLeggings",
  main: "3A3440", accent: "B070F0",
  robe: true,
  palette,
  glow: "vV", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["3", "2", "1"], [[0.45, ["C", "B", "b"]], [1.01, ["3", "2", "1"]]]),
  legs: (m, l) => K.robeLegs(m, l, { cloth: ["3", "2", "1"], hem: ["C", "B", "b"], feet: "1", centre: "v" }),
};
