// tools/armor-sets/packmaster.js -- the Packmaster, the Summoner's pre-Hardmode set.
// Redrawn 2026-12-16 as its own set (D-067).
//
// The pack's keeper: a hide hood with a beast's bleached upper jaw worn as a visor over the brow,
// its fangs hanging, one horn sweeping back from the crown; a hide tunic under a fur collar, a
// leather strap with a red bead token, a leather belt with a bone buckle; a fur shoulder; bone-wrapped
// legs; a hide cape with a fur collar.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("7A6A4A"),
  ...K.ramp("7A6A4A", "12345"),
  ...K.ramp("C0B492", "bBC"),
  r: [192, 80, 48], R: [240, 140, 100],
};

const HELM = K.art({
  0: [2, "oo"],
  1: [2, "oCoo"],
  2: [3, "oBCoo"],
  3: [5, "obBoooo"],
  4: [4, "o34bCCCCoo"],
  5: [3, "o2345BBBBCCo"],
  6: [3, "o2345oBBBBBCo"],
  7: [3, "o12344obbbbboo"],
  8: [[2, "o123334o"], [11, "C"], [14, "C"]],
  9: [2, "o123332o"],
  10: [2, "o122222o"],
  11: [2, "o122221o"],
  12: [3, "o1221o"],
  13: [4, "oo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "obBCCCBbo"],
  15: [6, "o2344143o"],
  16: [6, "o23414r3o"],
  17: [6, "o231432o"],
  18: [6, "o11C111o"],
  19: [6, "o234432o"],
  20: [6, "o123321o"],
});

const PAULDRON = K.art({
  12: [4, "ooo"],
  13: [3, "oBCBo"],
  14: [3, "obBBbo"],
  15: [3, "o2332o"],
  16: [4, "oooo"],
});

module.exports = {
  name: "Packmaster",
  helmItem: "PackmasterHood", bodyItem: "PackmasterChest", legsItem: "PackmasterLeggings",
  main: "7A6A4A", accent: "C05030",
  palette,
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.45, ["4", "3", "2"]], [0.55, "b"], [1.01, ["3", "2", "1"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["4", "3", "2"], stripes: { every: 2, at: 0, key: "b" }, boot: ["2", "1", "1"], toe: "B" }),
  cape: (f) => K.cape(f, { cloth: ["3", "2", "1"], collar: ["C", "B", "b"], hem: "b", fold: "1" }),
};
