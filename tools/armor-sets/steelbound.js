// tools/armor-sets/steelbound.js -- Steelbound, the Warrior's pre-Hardmode set (the Fighter's and the
// Guardian's first rung). Redrawn 2026-12-16 as its own set (D-067).
//
// "Riveted iron, leather straps": a riveted iron kettle hat with a wide brim and a leather band
// over a leather coif that hides the hair; a leather jerkin with an iron breastplate held by gold rivets, a buckled
// belt and a riveted leather skirt; a round riveted pauldron over a strap; leather sleeves with an
// iron bracer and riveted iron gauntlets; leather trousers into iron-shod boots.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("4A3524"),
  ...K.ramp("6E6A66", "12345"),
  ...K.ramp("8A5030", "kbB"),
  ...K.ramp("D8A030", "aAr"),
};

const HELM = K.art({
  2: [7, "oooo"],
  3: [5, "oo4554oo"],
  4: [4, "o3455555o"],
  5: [4, "o2r34443r2o"],
  6: [3, "okbbBBBBBbbko"],
  7: [1, "oo45555555554oo"],
  8: [2, "oo1222222221oo"],
  9: [3, "okbbbbbo"],
  10: [3, "okbbBbo"],
  11: [3, "okkbbo"],
  12: [4, "okkbo"],
  13: [5, "ooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "obB4554bo"],
  15: [6, "obb4r54Bo"],
  16: [6, "obb3443bo"],
  17: [6, "obb3r3bo"],
  18: [6, "oBbArAbo"],
  19: [6, "obBbbBbo"],
  20: [6, "obbbbbko"],
});
const SKIRT = K.art({
  21: [8, "obrbbo"],
  22: [8, "obbbko"],
  23: [8, "oooooo"],
});

const PAULDRON = K.art({
  12: [4, "oooo"],
  13: [3, "o4554o"],
  14: [2, "o34r543o"],
  15: [2, "o233332o"],
  16: [3, "obbbbo"],
  17: [4, "oooo"],
});

module.exports = {
  name: "Steelbound",
  helmItem: "SteelboundHelm", bodyItem: "SteelboundChest", legsItem: "SteelboundGreaves",
  main: "8A5030", accent: "D8A030",
  palette,
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO, SKIRT),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["B", "b", "k"], [[0.4, ["5", "4", "3"]], [0.55, "r"], [1.01, ["4", "3", "2"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["B", "b", "k"], boot: ["4", "3", "2"], knee: "5", toe: "r" }),
};
