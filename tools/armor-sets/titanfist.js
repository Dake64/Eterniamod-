// tools/armor-sets/titanfist.js -- Titanfist, the Fighter's definitive rung (Beetle Husk + Nullsteel).
// Redrawn 2026-12-16 as its own set (D-067).
//
// The titan: a violet steel helm crowned with three gold flames (the Gates burning in whoever opened
// them all), the eyes bare under a heavy brow, a gold guard over the jaw; a violet cuirass with
// pectoral plates over a champion's belt of gold, gold-trimmed tassets; a huge pauldron with a gold
// rim; violet arms and golden gauntlets; greaves with a gold line and a bright knee.
"use strict";
const K = require("../armor-kit.js");

const gold = K.ramp("D0A848", "aAY");
const palette = {
  o: K.ink("4A4060"),
  ...K.ramp("4A4060", "12345"),
  ...gold,
  W: [255, 240, 170],
  // the three flames wear the gold's own colours on keys of their own, so only they shine (glow)
  f: gold.A, F: gold.Y,
  w: [255, 240, 170],                                    // the belt's bright stud: the same colour, but metal
};

const HELM = K.art({
  0: [8, "oo"],
  1: [[5, "oo"], [7, "oFo"], [12, "o"]],
  2: [[4, "oFo"], [7, "oWfo"], [11, "oFo"]],
  3: [4, "oFfoWffoFfo"],
  4: [5, "oaAaAAaAao"],
  5: [4, "o34555554o"],
  6: [3, "o2345555443o"],
  7: [3, "o1234444432o"],
  8: [3, "o1233333333o"],
  9: [3, "o12233o"],
  10: [3, "o122aAo"],
  11: [3, "o112aAAYAAo"],
  12: [4, "o12aAAAAo"],
  13: [5, "oaaaaao"],
  14: [6, "ooooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o2345543o"],
  15: [6, "o2344343o"],
  16: [6, "o2332332o"],
  17: [6, "oaaAAaao"],
  18: [6, "oaAYwAao"],
  19: [6, "oaaAAaao"],
  20: [6, "o122221o"],
});
const TASSETS = K.art({
  21: [8, "o3443o"],
  22: [8, "oaAAao"],
  23: [9, "oooo"],
});

const PAULDRON = K.art({
  10: [3, "oooo"],
  11: [2, "o4554o"],
  12: [1, "o345543o"],
  13: [1, "o234432o"],
  14: [1, "oaAYYAao"],
  15: [2, "o2332o"],
  16: [3, "oooo"],
});

module.exports = {
  name: "Titanfist",
  helmItem: "TitanfistHelm", bodyItem: "TitanfistChest", legsItem: "TitanfistGreaves",
  main: "4A4060", accent: "FFD060",
  palette,
  glow: "fFW", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO, TASSETS),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.3, ["A", "a", "a"]], [1.01, ["Y", "A", "a"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["4", "3", "2"], boot: ["3", "2", "1"], shinLine: "A", knee: "Y", toe: "A" }),
};
