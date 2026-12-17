// tools/armor-sets/ascendant.js -- the Ascendant, the Advanced Summoner's definitive rung.
// Redrawn 2026-12-16 as its own set (D-067). The head is a CAP: the hair shows under it (DrawHatHair).
//
// The one who rose: an ivory cap under a gold band with a sun on it, crowned with rays of light
// fanning out from the band; an ivory robe under a gold collar with a gold sun at the heart, a gold
// belt and a gold line down the front; an ivory shoulder trimmed in gold with a ray above it; gold
// cuffs; an ivory skirt with a gold hem.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("D0A040"),
  ...K.ramp("E8E0D0", "12345", { mid: 3 }),
  ...K.ramp("D0A040", "aAY"),
  h: [240, 200, 110], H: [255, 232, 144],
};

const HELM = K.art({
  0: [9, "H"],
  1: [[5, "h"], [9, "H"], [13, "h"]],
  2: [[6, "h"], [9, "H"], [12, "h"]],
  3: [[2, "h"], [7, "h"], [9, "H"], [11, "h"], [16, "h"]],
  4: [[3, "hh"], [6, "oooooooo"], [15, "hh"]],
  5: [5, "o3455554o"],
  6: [4, "oaAYHYAAaAo"],
  7: [4, "ooooooooooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "oaAYYYAao"],
  15: [6, "o345aYa4o"],
  16: [6, "o345YHY4o"],
  17: [6, "o345aYao"],
  18: [6, "oaAYYAao"],
  19: [6, "o3454a3o"],
  20: [6, "o2343a2o"],
});

const PAULDRON = K.art({
  11: [5, "h"],
  12: [4, "ooo"],
  13: [3, "o455o"],
  14: [3, "o3454o"],
  15: [3, "oaYYao"],
  16: [4, "oooo"],
});

module.exports = {
  name: "Ascendant",
  helmItem: "AscendantCrown", bodyItem: "AscendantRobe", legsItem: "AscendantLeggings",
  main: "E8E0D0", accent: "FFE890",
  hair: "hat",
  robe: true,
  palette,
  glow: "hH", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["5", "4", "3"], [[0.45, ["Y", "A", "a"]], [1.01, ["4", "3", "2"]]]),
  legs: (m, l) => K.robeLegs(m, l, { cloth: ["5", "4", "3"], hem: ["Y", "A", "a"], feet: "2", centre: "A" }),
};
