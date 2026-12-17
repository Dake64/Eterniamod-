// tools/armor-sets/ruinsworn.js -- Ruinsworn, the Cursed Mage's definitive rung.
// Redrawn 2026-12-16 as its own set (D-067).
//
// "A black-crimson cowl the horns have grown through": two bone horns breaking out of the cowl's
// top, the face lost in shadow with one violet eye; a black-crimson robe held by a bone clasp, a
// violet rune running down the front from a bone belt; a shoulder with a bone spike; bone cuffs
// over dark gloves; a dark skirt with a violet line; a ragged cape.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("3A1020", 0.05),
  ...K.ramp("3A1020", "12345", { mid: 1 }),
  ...K.ramp("D8C8B0", "bBC"),
  x: [18, 6, 10], v: [176, 96, 255], V: [226, 190, 255],
};

const HELM = K.art({
  0: [[4, "oo"], [12, "oo"]],
  1: [[3, "oCo"], [11, "oCo"]],
  2: [[3, "oBo"], [11, "oBo"]],
  3: [4, "oBoooooBo"],
  4: [4, "obB3443Bbo"],
  5: [3, "o2345555432o"],
  6: [3, "o2345555443o"],
  7: [2, "o12344444432o"],
  8: [2, "o1233333xxxxo"],
  9: [2, "o1223332xvVxo"],
  10: [2, "o1222222xxxxo"],
  11: [2, "o1122222xxxo"],
  12: [3, "o11222oooo"],
  13: [4, "o111o"],
  14: [5, "ooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o2345543o"],
  15: [6, "o234CCB3o"],
  16: [6, "o2343v43o"],
  17: [6, "o2343V3o"],
  18: [6, "obBCCBbo"],
  19: [6, "o1232v2o"],
  20: [6, "o1121v1o"],
});

const PAULDRON = K.art({
  11: [5, "o"],
  12: [4, "oCo"],
  13: [3, "o4B4o"],
  14: [3, "o3443o"],
  15: [3, "o2332o"],
  16: [4, "oooo"],
});

module.exports = {
  name: "Ruinsworn",
  helmItem: "RuinswornHood", bodyItem: "RuinswornRobe", legsItem: "RuinswornLeggings",
  main: "3A1020", accent: "B060FF",
  robe: true,
  palette,
  glow: "vV", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["3", "2", "1"], [[0.45, ["C", "B", "b"]], [1.01, ["2", "1", "1"]]]),
  legs: (m, l) => K.robeLegs(m, l, { cloth: ["4", "2", "1"], hem: ["C", "B", "b"], feet: "1", centre: "v" }),
  cape: (f) => K.cape(f, { cloth: ["3", "2", "1"], collar: ["C", "B", "b"], hem: "v", fold: "1", bottom: 25, cut: (x, y, t) => (t >= 1 && x % 2 === 0) || (t > 0.9 && x % 3 === 0) }),
};
