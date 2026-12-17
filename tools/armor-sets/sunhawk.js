// tools/armor-sets/sunhawk.js -- Sunhawk, the Archer's definitive rung (the HAWK'S EYE).
// Redrawn 2026-12-16 as its own set (D-067).
//
// The hawk: a bronze helm with a hooked golden beak over the face, one lit eye, and three rows of
// cream feathers swept back from the crown; a bronze cuirass marked with gold wings under a cream
// collar, a gold belt, bronze tassets; a bronze pauldron with cream feathers at its back; gold
// gauntlets; greaves with a gold line and a bright knee; a cream cloak.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("A86A2E"),
  ...K.ramp("A86A2E", "12345"),
  ...K.ramp("E8DCC0", "cC", { mid: 1 }),
  ...K.ramp("FFB040", "aAY", { mid: 1 }),
  E: [255, 244, 180],
};

const HELM = K.art({
  2: [2, "ooo"],
  3: [[6, "oooooo"], [0, "oocCoo"]],
  4: [[4, "oo345543oo"], [0, "ocCCo"]],
  5: [[3, "o2345555543o"], [0, "oocCCo"]],
  6: [[3, "o23455554YYAo"], [0, "ocCo"]],
  7: [[3, "o12344E3AAAAo"], [1, "oCco"]],
  8: [[3, "o12333332aAAo"], [1, "oco"]],
  9: [[3, "o122222o"], [13, "oAo"]],
  10: [3, "o12222o"],
  11: [3, "o1122o"],
  12: [4, "o11o"],
  13: [5, "oo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "occCCCcco"],
  15: [6, "o23a454ao"],
  16: [6, "o234A4A3o"],
  17: [6, "o2344Y2o"],
  18: [6, "oaAYYAao"],
  19: [6, "o234432o"],
  20: [6, "o123321o"],
});
const TASSETS = K.art({
  21: [8, "o3443o"],
  22: [8, "oaaaao"],
  23: [9, "oooo"],
});

const PAULDRON = K.art({
  11: [4, "oooo"],
  12: [3, "o4554o"],
  13: [2, "ocC443o"],
  14: [2, "ocCC32o"],
  15: [2, "ocCaao"],
  16: [3, "oooo"],
});

module.exports = {
  name: "Sunhawk",
  helmItem: "SunhawkHelm", bodyItem: "SunhawkCuirass", legsItem: "SunhawkGreaves",
  main: "A86A2E", accent: "FFB040",
  palette,
  glow: "E", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO, TASSETS),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.3, ["Y", "A", "a"]], [1.01, ["4", "3", "2"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["4", "3", "2"], boot: ["3", "2", "1"], knee: "Y", toe: "A", shinLine: "a" }),
  cape: (f) => K.cape(f, { cloth: ["C", "C", "c"], collar: ["4", "3", "2"], hem: "c", fold: "c" }),
};
