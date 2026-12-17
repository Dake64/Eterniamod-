// tools/armor-sets/hawkeyegarb.js -- the Hawkeye Garb, the Archer's second Hardmode rung (the RHYTHM).
// Redrawn 2026-12-16 as its own set (D-067).
//
// A green hood whose long tail hangs down the back, a gold monocle over the eye on a little chain;
// a tan leather vest over a green shirt, gold buttons, a gold-buckled belt; the short cloak's
// shoulder with a gold clasp; tan gloves; green trousers into tan boots with gold toes; a short
// green cloak.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("3A6A4A"),
  ...K.ramp("3A6A4A", "12345"),
  ...K.ramp("8A6A44", "kKL", { mid: 1 }),
  ...K.ramp("E8C040", "aAY", { mid: 1 }),
  l: [190, 236, 255],
};

const HELM = K.art({
  3: [6, "oooooo"],
  4: [4, "oo345543oo"],
  5: [3, "o2345555432o"],
  6: [3, "o234555443o"],
  7: [2, "o123444443o"],
  8: [[1, "oo123332o"], [12, "A"]],
  9: [[0, "o2o12221o"], [11, "AlA"]],
  10: [[0, "o2o1221o"], [8, "aaaaa"]],
  11: [0, "o1o121o"],
  12: [1, "o1o1o"],
  13: [2, "o"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "oKL343LKo"],
  15: [6, "oKL3a3LKo"],
  16: [6, "oKK343KKo"],
  17: [6, "oKK3aKko"],
  18: [6, "okaAAako"],
  19: [6, "o234432o"],
  20: [6, "o123321o"],
});

const PAULDRON = K.art({
  12: [4, "ooo"],
  13: [3, "o455o"],
  14: [3, "o3443o"],
  15: [3, "o2aA2o"],
  16: [4, "oooo"],
});

module.exports = {
  name: "HawkeyeGarb",
  helmItem: "HawkeyeGarbHood", bodyItem: "HawkeyeGarbChest", legsItem: "HawkeyeGarbLeggings",
  main: "3A6A4A", accent: "E8C040",
  palette,
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.4, ["L", "K", "k"]], [1.01, ["L", "K", "k"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["3", "2", "1"], boot: ["L", "K", "k"], bootRows: 3, toe: "a" }),
  cape: (f) => K.cape(f, { cloth: ["4", "3", "2"], collar: ["A", "a", "a"], hem: "1", bottom: 20 }),
};
