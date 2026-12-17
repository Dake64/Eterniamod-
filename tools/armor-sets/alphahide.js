// tools/armor-sets/alphahide.js -- the Alphahide, the Beast Tamer's second rung.
// Redrawn 2026-12-16 as its own set (D-067).
//
// The pack leader's trophy: a great boar's skull worn over a hide hood, its eye socket lit amber,
// the snout jutting over the brow and a tusk curling up beside the jaw; hide armour layered with
// bone plates like a beast's scales, an amber stone at the heart, a hide belt with an amber buckle;
// a bone shoulder plate; bone cuffs; hide legs bound in bone wraps.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("6A4030"),
  ...K.ramp("6A4030", "12345"),
  ...K.ramp("BCAC88", "bBC"),
  a: [196, 136, 40], A: [232, 176, 64], Y: [255, 224, 140],
};

const HELM = K.art({
  2: [6, "oooooo"],
  3: [4, "ooBCCCCBoo"],
  4: [3, "obBBBCCCCBBo"],
  5: [3, "obBBBBBBBoABBo"],
  6: [3, "o2bBBBBBBBBBBBBo"],
  7: [3, "o23bbbbbbbbbbbo"],
  8: [[3, "o12334o"], [16, "o"]],
  9: [[3, "o12333o"], [15, "oCo"]],
  10: [[3, "o1222o"], [14, "oCCo"]],
  11: [[3, "o1221o"], [13, "oCCo"]],
  12: [[3, "o121o"], [13, "oo"]],
  13: [4, "oo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "obBCCCBbo"],
  15: [6, "o23bBBb3o"],
  16: [6, "o234AY43o"],
  17: [6, "o2bBBb2o"],
  18: [6, "o11A111o"],
  19: [6, "o2bBBb2o"],
  20: [6, "o123321o"],
});

const PAULDRON = K.art({
  12: [4, "oooo"],
  13: [3, "obCCBo"],
  14: [3, "obBBbo"],
  15: [3, "o2bb2o"],
  16: [4, "oooo"],
});

module.exports = {
  name: "Alphahide",
  helmItem: "AlphahideHood", bodyItem: "AlphahideChest", legsItem: "AlphahideGreaves",
  main: "6A4030", accent: "E8B040",
  palette,
  glow: "aAY", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.45, ["C", "B", "b"]], [1.01, ["3", "2", "1"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["4", "3", "2"], stripes: { every: 2, at: 1, key: "b" }, boot: ["2", "1", "1"], knee: "C", toe: "B" }),
};
