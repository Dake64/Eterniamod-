// tools/armor-sets/nullsteel.js -- the Nullsteel set, tier 5 soul-metal (after the mechanical bosses).
// Redrawn 2026-12-16 as its own set (D-067).
//
// "Steel of the void with aged brass; the violet crack is the only living thing": a smooth closed
// helm split from crown to visor by a glowing crack, a brass blade swept back, a violet visor slit
// in a brass rim, a brass chin; a void cuirass under a brass collar, cracked open across the chest,
// a brass belt with a violet stone, brass-edged faulds; a rounded pauldron with a slit of light;
// brass cuffs; greaves with brass knees and a violet seam down the shin.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("3A2A58", 0.06),
  ...K.ramp("3A2A58", "12345", { mid: 1 }),
  ...K.ramp("9A7A3A", "aAY"),
  v: [120, 50, 190], V: [176, 96, 255], W: [228, 200, 255],
};

const HELM = K.art({
  1: [1, "oo"],
  2: [1, "oAoo"],
  3: [2, "oYAAoooooo"],
  4: [4, "oaA455v43o"],
  5: [4, "o34555v5543o"],
  6: [3, "o23455v44432o"],
  7: [3, "o123444v4443o"],
  8: [3, "o123344vaAAAo"],
  9: [3, "o1223333VWWVo"],
  10: [3, "o1222333aaaao"],
  11: [3, "o1122233332o"],
  12: [4, "o11222332o"],
  13: [5, "o111aa1o"],
  14: [6, "oooooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "oaAAAa43o"],
  15: [6, "o23445V3o"],
  16: [6, "o234VW43o"],
  17: [6, "o23V332o"],
  18: [6, "oaAAVAao"],
  19: [6, "o122332o"],
  20: [6, "o112221o"],
});
const FAULDS = K.art({
  21: [8, "o2aa2o"],
  22: [9, "oooo"],
});

const PAULDRON = K.art({
  11: [4, "oooo"],
  12: [3, "o4554o"],
  13: [2, "o345543o"],
  14: [2, "o234V32o"],
  15: [2, "oaaAAaao"],
  16: [3, "oooooo"],
});

module.exports = {
  name: "Nullsteel",
  helmItem: "NullsteelHelm", bodyItem: "NullsteelChest", legsItem: "NullsteelGreaves",
  main: "3A2A58", accent: "B060FF",
  palette,
  glow: "vVW", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO, FAULDS),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.3, ["Y", "A", "a"]], [1.01, ["4", "3", "2"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["4", "3", "2"], boot: ["2", "1", "1"], knee: "A", shinLine: "V", toe: "a" }),
};
