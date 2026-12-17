// tools/armor-sets/hexbinder.js -- Hexbinder, the Cursed Mage's first Hardmode rung.
// Redrawn 2026-12-16 as its own set (D-067). The head is a HAT: the hair shows under it (DrawHatHair).
//
// The witch: a tall deep violet hat whose crooked tip leans forward over the face, a brass band with
// a buckle lit magenta, a wide drooping brim; a violet robe bound by two brass straps with a
// magenta hex glowing between them; a violet shoulder with a brass buckle; brass cuffs; a violet
// skirt with a brass hem.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("3E2458", 0.06),
  ...K.ramp("3E2458", "12345", { mid: 1 }),
  ...K.ramp("8A7040", "aAY"),
  m: [208, 96, 240], M: [244, 196, 255],
};

const HELM = K.art({
  0: [11, "ooo"],
  1: [9, "oo45o"],
  2: [8, "o45oo"],
  3: [7, "o455o"],
  4: [6, "o3455o"],
  5: [5, "o234553o"],
  6: [4, "oaaaaAmMAo"],
  7: [1, "oo234444444432oo"],
  8: [2, "ooo1222222211ooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o2345543o"],
  15: [6, "o2aAAAa3o"],
  16: [6, "o2344m43o"],
  17: [6, "o2aAAa2o"],
  18: [6, "o2343M2o"],
  19: [6, "o123321o"],
  20: [6, "o112211o"],
});

const PAULDRON = K.art({
  12: [4, "ooo"],
  13: [3, "o345o"],
  14: [3, "o2Aa4o"],
  15: [3, "o2332o"],
  16: [4, "oooo"],
});

module.exports = {
  name: "Hexbinder",
  helmItem: "HexbinderHat", bodyItem: "HexbinderRobe", legsItem: "HexbinderLeggings",
  main: "3E2458", accent: "D060F0",
  hair: "hat",
  robe: true,
  palette,
  glow: "mM", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.45, ["Y", "A", "a"]], [1.01, ["3", "2", "1"]]]),
  legs: (m, l) => K.robeLegs(m, l, { cloth: ["4", "3", "2"], hem: ["A", "a", "a"], feet: "1", centre: "m" }),
};
