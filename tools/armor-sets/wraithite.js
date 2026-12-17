// tools/armor-sets/wraithite.js -- the Wraithite set, tier 4 soul-metal (the first of Hardmode).
// Redrawn 2026-12-16 as its own set (D-067).
//
// "The metal no longer protects, it wraps": a wraith. A wine hood whose peak droops backwards,
// the face lost in shadow with one pink eye and a bone jaw; a wrapped chest crossed by a bone strap
// with the soul glowing pink beside it, a rope belt, a ragged robe front; a bone spaulder over a
// torn drape; wine sleeves with bone bracers; bound legs, bone-wrapped feet; a long ragged cape.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("7A2030"),
  ...K.ramp("7A2030", "12345"),
  ...K.ramp("B8AC90", "bBC"),
  p: [240, 160, 172], P: [255, 226, 232],
  x: [30, 10, 18],
};

const HELM = K.art({
  2: [3, "oo"],
  3: [3, "o45ooooo"],
  4: [4, "o3455543oo"],
  5: [3, "o2345555432o"],
  6: [3, "o23455554432o"],
  7: [2, "o123444443321o"],
  8: [2, "o1234433xxxx2o"],
  9: [2, "o1233321xpPx2o"],
  10: [2, "o1223321xxxx2o"],
  11: [2, "o1222211BCCB2o"],
  12: [3, "o122211bobo1o"],
  13: [4, "o1111oooo1o"],
  14: [5, "ooooooooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o23444CBo"],
  15: [6, "o2334CB3o"],
  16: [6, "o223CBP2o"],
  17: [6, "o12CBp3o"],
  18: [6, "oBbBPBbo"],
  19: [6, "o122232o"],
  20: [6, "o112221o"],
});
const ROBE = K.art({
  21: [9, "o232o"],
  22: [9, "o1o1o"],
  23: [10, "o.o"],
});

const PAULDRON = K.art({
  12: [4, "oooo"],
  13: [3, "oCCBbo"],
  14: [3, "oBBbbo"],
  15: [3, "o4332o"],
  16: [3, "o3o21o"],
  17: [4, "o.oo"],
});

module.exports = {
  name: "Wraithite",
  helmItem: "WraithiteHelm", bodyItem: "WraithiteChest", legsItem: "WraithiteGreaves",
  main: "7A2030", accent: "F0A0AC",
  palette,
  glow: "pP", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO, ROBE),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.4, ["C", "B", "b"]], [1.01, ["3", "2", "1"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["4", "3", "2"], stripes: { every: 3, at: 2, key: "b" }, boot: ["B", "b", "b"], toe: "C" }),
  cape: (f) => K.cape(f, { cloth: ["3", "2", "1"], collar: ["C", "B", "b"], hem: "1", fold: "1", bottom: 25, cut: (x, y, t) => (t >= 1 && x % 2 === 0) || (t > 0.9 && x % 3 === 0) }),
};
