// tools/armor-sets/legionregalia.js -- the Legion Regalia, the Advanced Summoner's second rung.
// Redrawn 2026-12-16 as its own set (D-067).
//
// The legion's priest: a violet hood with a gold ritual mask over the face (an eye slit, a nose, a
// sealed mouth), a disc of light standing behind the head like a saint's halo; a violet robe under a
// gold V collar with a bright stone, a gold belt and a gold line down the front; a violet shoulder
// rimmed in gold; gold cuffs; a violet skirt with a gold hem; a violet cape.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("4A2A6A", 0.06),
  ...K.ramp("4A2A6A", "12345", { mid: 1 }),
  ...K.ramp("A88C40", "aAY"),
  x: [24, 12, 30], h: [240, 192, 64], H: [255, 236, 150],
};

const HELM = K.art({
  0: [2, "hHHh"],
  1: [[1, "H"], [6, "H"]],
  2: [[0, "H"], [7, "H"]],
  3: [[0, "H"], [6, "oooooo"]],
  4: [[0, "H"], [4, "oo3455oo"]],
  5: [[0, "h"], [3, "o23455oYYAo"]],
  6: [[1, "h"], [3, "o2345oYYYAo"]],
  7: [3, "o2344oYYYYAo"],
  8: [3, "o1233oYYYYAAo"],
  9: [3, "o1223oAYYxxAo"],
  10: [3, "o1222oaAYYAAAo"],
  11: [3, "o122oaAAYAAo"],
  12: [3, "o112oaAxxAao"],
  13: [4, "o11oaAAAao"],
  14: [8, "ooooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o2aY4Ya3o"],
  15: [6, "o23aHa43o"],
  16: [6, "o234a443o"],
  17: [6, "o2343a2o"],
  18: [6, "oaAYYAao"],
  19: [6, "o2343a2o"],
  20: [6, "o1232a1o"],
});

const PAULDRON = K.art({
  12: [4, "oooo"],
  13: [3, "oaYYAo"],
  14: [3, "o4554o"],
  15: [3, "o3443o"],
  16: [3, "oaAAao"],
  17: [4, "oooo"],
});

module.exports = {
  name: "LegionRegalia",
  helmItem: "LegionRegaliaHood", bodyItem: "LegionRegaliaChest", legsItem: "LegionRegaliaLeggings",
  main: "4A2A6A", accent: "F0C040",
  robe: true,
  palette,
  glow: "hH", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.45, ["Y", "A", "a"]], [1.01, ["3", "2", "1"]]]),
  legs: (m, l) => K.robeLegs(m, l, { cloth: ["4", "3", "2"], hem: ["Y", "A", "a"], feet: "1", centre: "a" }),
  cape: (f) => K.cape(f, { cloth: ["4", "3", "2"], collar: ["Y", "A", "a"], hem: "A", fold: "2" }),
};
