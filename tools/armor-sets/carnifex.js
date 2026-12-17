// tools/armor-sets/carnifex.js -- Carnifex, the Swordsman's definitive rung (Beetle Husk + Nullsteel).
// Redrawn 2026-12-16 as its own set (D-067).
//
// The executioner: a tall pointed black hood over an iron mask with one burning slit; black plate
// crossed by a blood sash, an iron belt with a red stone, a blood tabard; a black pauldron edged in
// iron; iron gauntlets; black greaves with a red knee; a blood cape.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("463C48", 0.06),
  ...K.ramp("463C48", "12345", { mid: 1 }),
  ...K.ramp("7A7480", "gGH"),
  ...K.ramp("7A0C18", "rsS"),
  R: [255, 32, 56], W: [255, 190, 180],
};

const HELM = K.art({
  0: [5, "oo"],
  1: [5, "o4o"],
  2: [5, "o34o"],
  3: [5, "o344o"],
  4: [4, "o23443o"],
  5: [4, "o2345543o"],
  6: [3, "o123455432o"],
  7: [3, "o1234oGHHHGo"],
  8: [3, "o1233oGGGGGo"],
  9: [3, "o1223ogRRWRo"],
  10: [3, "o1222oggGGGo"],
  11: [3, "o1122ogggGo"],
  12: [4, "o1112ooooo"],
  13: [5, "o111o"],
  14: [6, "ooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o234553So"],
  15: [6, "o2344Ss3o"],
  16: [6, "o233Ss32o"],
  17: [6, "o22Ss32o"],
  18: [6, "oggGRGgo"],
  19: [6, "o12rs21o"],
  20: [6, "o11rs11o"],
});
const TABARD = K.art({
  21: [9, "orSso"],
  22: [9, "orsso"],
  23: [9, "oo.oo"],
});

const PAULDRON = K.art({
  11: [4, "ooo"],
  12: [3, "o455o"],
  13: [2, "o34554o"],
  14: [2, "o23443o"],
  15: [2, "ogGGGgo"],
  16: [3, "ooooo"],
});

module.exports = {
  name: "Carnifex",
  helmItem: "CarnifexHood", bodyItem: "CarnifexPlate", legsItem: "CarnifexGreaves",
  main: "463C48", accent: "FF2038",
  palette,
  glow: "RW", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO, TABARD),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["3", "2", "1"], [[0.35, ["H", "G", "g"]], [1.01, ["3", "2", "1"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["4", "2", "1"], boot: ["H", "G", "g"], knee: "R", toe: "H" }),
  cape: (f) => K.cape(f, { cloth: ["S", "s", "r"], collar: ["3", "2", "1"], hem: "r", fold: "r", bottom: 25 }),
};
