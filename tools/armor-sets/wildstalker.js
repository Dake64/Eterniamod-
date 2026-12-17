// tools/armor-sets/wildstalker.js -- the Wildstalker, the Beast Tamer's first rung.
// Redrawn 2026-12-16 as its own set (D-067).
//
// A wolf pelt worn as a hood: the wolf's grey head on top with both ears still up and its red eye
// open, the snout over the brow with the fangs showing, the pelt hanging down the back; a moss-green
// coat under a fur collar, a red claw on a cord, a leather belt, the coat torn at the hem; a fur
// shoulder; fur cuffs; boots wrapped in fur with a claw for a spur.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("4E5A3A"),
  ...K.ramp("4E5A3A", "12345"),
  ...K.ramp("8A8A84", "wWX"),
  r: [208, 74, 42], R: [255, 130, 96],
};

const HELM = K.art({
  1: [[5, "o"], [9, "o"]],
  2: [[4, "oXo"], [8, "oXo"]],
  3: [4, "oWXooWXoo"],
  4: [3, "owWWWWWWWWoo"],
  5: [3, "owWWWWWWWWXXo"],
  6: [3, "owwWWWWrWWXXXo"],
  7: [3, "ow1wwwwwwwwwwo"],
  8: [[2, "ow1223o"], [10, "X"], [14, "X"]],
  9: [2, "ow12232o"],
  10: [2, "ow12221o"],
  11: [2, "ow12211o"],
  12: [2, "ow121o"],
  13: [2, "ow1o"],
  14: [2, "owo"],
  15: [3, "o"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "owWXXXWwo"],
  15: [6, "o2wWWw43o"],
  16: [6, "o234wR43o"],
  17: [6, "o234432o"],
  18: [6, "o11X111o"],
  19: [6, "o234432o"],
  20: [6, "o12o2o1o"],
});

const PAULDRON = K.art({
  12: [4, "ooo"],
  13: [3, "owXWo"],
  14: [3, "owWWwo"],
  15: [3, "ow1w1o"],
  16: [4, "o.o"],
});

module.exports = {
  name: "Wildstalker",
  helmItem: "WildstalkerHood", bodyItem: "WildstalkerCoat", legsItem: "WildstalkerBoots",
  main: "4E5A3A", accent: "D04A2A",
  palette,
  glow: "R", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.45, ["X", "W", "w"]], [1.01, ["3", "2", "1"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["3", "2", "1"], boot: ["X", "W", "w"], bootRows: 3, spur: "X", toe: "X" }),
};
