// tools/armor-sets/stalker.js -- Stalker, the Archer's first Hardmode rung (the PREY).
// Redrawn 2026-12-16 as its own set (D-067). The head is a CAP: the hair shows under it (DrawHatHair).
//
// The stalker: a charcoal hunter's cap cocked forward, its peak jutting over the eyes, a leather band
// and a long red feather sweeping back (the mark); a charcoal leather jerkin studded with brass, a
// leather belt, a red tie; a studded shoulder pad; leather bracers; charcoal breeches into tall boots.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("4A4A52"),
  ...K.ramp("4A4A52", "12345"),
  ...K.ramp("6A4A30", "kKL", { mid: 1 }),
  r: [216, 58, 58], R: [255, 140, 120], s: [200, 170, 100],
};

const HELM = K.art({
  2: [0, "oo"],
  3: [0, "oRoo"],
  4: [[6, "oooooo"], [1, "orRoo"]],
  5: [[4, "oo345543oo"], [2, "orRo"]],
  6: [[3, "o2345555443o"], [3, "or"]],
  7: [3, "okKKKKKKKK455o"],
  8: [4, "oooooooooooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o2344443o"],
  15: [6, "o2s44s43o"],
  16: [6, "o2344443o"],
  17: [6, "o2s43s2o"],
  18: [6, "okKLLKko"],
  19: [6, "o2344r2o"],
  20: [6, "o1233r1o"],
});

const PAULDRON = K.art({
  12: [4, "ooo"],
  13: [3, "o345o"],
  14: [3, "o2s43o"],
  15: [3, "o2332o"],
  16: [4, "oooo"],
});

module.exports = {
  name: "Stalker",
  helmItem: "StalkerCap", bodyItem: "StalkerJerkin", legsItem: "StalkerLeggings",
  main: "4A4A52", accent: "D83A3A",
  hair: "hat",
  palette,
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.4, ["L", "K", "k"]], [1.01, ["3", "2", "1"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["4", "3", "2"], boot: ["L", "K", "k"], bootRows: 4, toe: "L" }),
};
