// tools/armor-sets/lichregalia.js -- Lich Regalia, the top of the Mage.
// Redrawn 2026-12-16 as its own set (D-067).
//
// "A crown of bone and cold fire": a dark indigo hood crowned with bone spikes (the middle one the
// tallest), and under it a skull's face with cold cyan fire in its eye; a dark robe under a collar
// of bone beads, bone chains holding a cyan phylactery at the heart, a bone belt; a bone pauldron
// with two spikes; bone cuffs and the skeletal hands of the lich; a dark skirt with a hem of cold
// fire; a dark cape.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("2A2440", 0.05),
  ...K.ramp("2A2440", "12345", { mid: 1 }),
  ...K.ramp("BCB49C", "bBC"),
  c: [60, 232, 208], C: [180, 255, 240],
};

const HELM = K.art({
  0: [9, "o"],
  1: [[6, "o"], [8, "oCo"], [12, "o"]],
  2: [5, "oCooBooCo"],
  3: [5, "obCbBbCbo"],
  4: [4, "obbbbbbbbbo"],
  5: [3, "o2345555432o"],
  6: [3, "o234555CCC3o"],
  7: [2, "o1234444CCCCo"],
  8: [2, "o1233332CocCo"],
  9: [2, "o1223322CCoCo"],
  10: [2, "o122222BCCCBo"],
  11: [2, "o11222oCoCoo"],
  12: [3, "o1122oBBo"],
  13: [4, "o111o"],
  14: [5, "ooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "oCbCbCbCo"],
  15: [6, "o234b443o"],
  16: [6, "o23bcCb3o"],
  17: [6, "o234b32o"],
  18: [6, "obBCCBbo"],
  19: [6, "o123c21o"],
  20: [6, "o112c11o"],
});

const PAULDRON = K.art({
  10: [[4, "o"], [6, "o"]],
  11: [3, "oCoCo"],
  12: [3, "oBbBbo"],
  13: [3, "o4554o"],
  14: [3, "o3443o"],
  15: [3, "o2cc2o"],
  16: [4, "oooo"],
});

module.exports = {
  name: "LichRegalia",
  helmItem: "LichRegaliaHood", bodyItem: "LichRegaliaRobe", legsItem: "LichRegaliaLeggings",
  main: "2A2440", accent: "60E8D0",
  robe: true,
  palette,
  glow: "cC", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["3", "2", "1"], [[0.45, ["C", "B", "b"]], [1.01, ["C", "B", "b"]]]),
  legs: (m, l) => K.robeLegs(m, l, { cloth: ["3", "2", "1"], hem: ["C", "c", "c"], feet: "1", centre: "c" }),
  cape: (f) => K.cape(f, { cloth: ["2", "1", "1"], collar: ["C", "B", "b"], hem: "c", fold: "1", bottom: 25 }),
};
