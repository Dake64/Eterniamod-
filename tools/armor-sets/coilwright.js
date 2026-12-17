// tools/armor-sets/coilwright.js -- the Coilwright, the Energy Gunner's first rung (the CYCLE).
// Redrawn 2026-12-16 as its own set (D-067). The head is a CAP: the hair shows under it (DrawHatHair).
//
// The tinkerer: a leather cap with copper goggles pushed up on the brow, their glass lit cyan, an ear
// flap hanging at the back; a leather apron with a copper-framed cyan cell at the chest, a copper
// belt; a copper coil wound on the shoulder with a spark on top; copper bracers, leather gloves;
// leather trousers bound in bands, boots with copper toes.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("6A4A30"),
  ...K.ramp("6A4A30", "12345"),
  ...K.ramp("C87038", "cCD", { mid: 1 }),
  l: [72, 216, 240], L: [204, 248, 255],
};

const HELM = K.art({
  3: [6, "oooooo"],
  4: [4, "oo345543oo"],
  5: [[3, "o2345555o"], [11, "oCCo"]],
  6: [3, "occcccccCLLCo"],
  7: [3, "o2cccccCllCo"],
  8: [4, "oooooooooo"],
  9: [4, "o21o"],
  10: [4, "o21o"],
  11: [5, "oo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o2344443o"],
  15: [6, "o23cCc43o"],
  16: [6, "o23clc43o"],
  17: [6, "o23cCc2o"],
  18: [6, "oCcDDcCo"],
  19: [6, "o234432o"],
  20: [6, "o123321o"],
});

const PAULDRON = K.art({
  11: [5, "L"],
  12: [4, "oooo"],
  13: [3, "oDDDDo"],
  14: [3, "occcco"],
  15: [3, "oCCCCo"],
  16: [3, "occcco"],
  17: [4, "oooo"],
});

module.exports = {
  name: "Coilwright",
  helmItem: "CoilwrightGoggles", bodyItem: "CoilwrightHarness", legsItem: "CoilwrightBoots",
  main: "6A4A30", accent: "48D8F0",
  hair: "hat",
  palette,
  glow: "lL", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.4, ["D", "C", "c"]], [1.01, ["3", "2", "1"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["4", "3", "2"], stripes: { every: 2, at: 0, key: "2" }, boot: ["3", "2", "1"], toe: "C" }),
};
