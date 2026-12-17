// tools/armor-sets/huntersgarb.js -- the Hunter's Garb, the Ranger's pre-Hardmode set.
// Redrawn 2026-12-16 as its own set (D-067).
//
// "A hunting coat and olive canvas, no metal": an olive canvas hood trimmed in leather with a green
// feather tucked in its side; a canvas tunic crossed by a quiver strap, a leather belt with a pouch;
// a stitched leather shoulder pad; leather bracers and gloves; canvas trousers into tall leather
// boots.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("6A5432"),
  ...K.ramp("6A6A3A", "12345"),
  ...K.ramp("6A5432", "kKL", { mid: 1 }),
  f: [138, 154, 72], F: [196, 210, 124], g: [206, 194, 150],
};

const HELM = K.art({
  1: [1, "oo"],
  2: [1, "oFo"],
  3: [[6, "oooooo"], [1, "oFfo"]],
  4: [[4, "oo345543oo"], [2, "ofo"]],
  5: [3, "o2345555432o"],
  6: [3, "o234555443o"],
  7: [2, "o12344444Ko"],
  8: [2, "o1233332Ko"],
  9: [2, "o123332Ko"],
  10: [2, "o12222Ko"],
  11: [2, "o1222Ko"],
  12: [2, "o122Ko"],
  13: [3, "o11o"],
  14: [4, "oo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o23444Kko"],
  15: [6, "o2344KK3o"],
  16: [6, "o233KK43o"],
  17: [6, "o23KK32o"],
  18: [6, "okKLLKko"],
  19: [6, "o234KL2o"],
  20: [6, "o1232K1o"],
});

const PAULDRON = K.art({
  12: [4, "ooo"],
  13: [3, "oLKko"],
  14: [3, "oKKkko"],
  15: [3, "okgkko"],
  16: [4, "oooo"],
});

module.exports = {
  name: "HuntersGarb",
  helmItem: "HuntersGarbHood", bodyItem: "HuntersGarbChest", legsItem: "HuntersGarbLeggings",
  main: "6A5432", accent: "8A9A48",
  palette,
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.4, ["L", "K", "k"]], [1.01, ["K", "k", "k"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["4", "3", "2"], boot: ["L", "K", "k"], bootRows: 3, toe: "L" }),
};
