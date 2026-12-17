// tools/armor-sets/manaweave.js -- Manaweave, the Infinity Mage's first rung (the Mage perfected).
// Redrawn 2026-12-16 as its own set (D-067). The head is a HAT: the hair shows under it (DrawHatHair).
//
// The wizard: a tall purple hat whose tip flops backwards, a gold band with a rune, a wide brim;
// a purple robe with a lilac V collar and a gold clasp, a gold rune belt, a lilac line down the
// front; a shoulder mantle trimmed in lilac; lilac cuffs with a gold ring; a skirt with a lilac hem.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("4A3A8A"),
  ...K.ramp("4A3A8A", "12345"),
  ...K.ramp("C8C0E0", "lL", { mid: 1 }),
  ...K.ramp("FFD070", "aA", { mid: 1 }),
  Y: [255, 244, 190],
};

const HELM = K.art({
  0: [2, "ooo"],
  1: [1, "o45o"],
  2: [2, "o455oo"],
  3: [4, "o3455o"],
  4: [5, "o34554o"],
  5: [5, "o2345543o"],
  6: [4, "oaAYAaAAaAo"],
  7: [1, "oo12334444332oo"],
  8: [2, "oo1122222211o"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o234lLLlo"],
  15: [6, "o2344lL3o"],
  16: [6, "o2343AY3o"],
  17: [6, "o2343l2o"],
  18: [6, "oaAAYAao"],
  19: [6, "o2343l2o"],
  20: [6, "o1232l1o"],
});

const PAULDRON = K.art({
  12: [4, "ooo"],
  13: [3, "o455o"],
  14: [3, "o3443o"],
  15: [3, "olLLlo"],
  16: [4, "oooo"],
});

module.exports = {
  name: "Manaweave",
  helmItem: "ManaweaveHat", bodyItem: "ManaweaveRobe", legsItem: "ManaweaveLeggings",
  main: "4A3A8A", accent: "FFD070",
  hair: "hat",
  robe: true,
  palette,
  glow: "Y", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.45, ["L", "l", "l"]], [0.55, "A"], [1.01, ["3", "2", "1"]]]),
  legs: (m, l) => K.robeLegs(m, l, { cloth: ["4", "3", "2"], hem: ["L", "l", "l"], feet: "1", centre: "l" }),
};
