// tools/armor-sets/rampart.js -- Rampart, the Guardian's definitive rung (Beetle Husk + Nullsteel).
// Redrawn 2026-12-16 as its own set (D-067).
//
// The wall: a dark iron bucket helm crowned with battlements, a flat steel rim wider than the crown,
// the visor a cross of the Guard's blue light; a dark iron breastplate under a crenellated steel
// collar with the cross glowing on it, a steel belt and tassets; the pauldron a little tower with
// battlements and a lit arrow slit; steel gauntlets; greaves whose spur carries the Guard's light.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("3A3F4A", 0.06),
  ...K.ramp("3A3F4A", "12345", { mid: 1 }),
  ...K.ramp("8A9AB0", "sST"),
  V: [150, 200, 255], W: [232, 244, 255],
};

const HELM = K.art({
  1: [4, "ooo.ooo.ooo"],
  2: [4, "oTooo5ooo4o"],
  3: [2, "oSTTTTTTTTTSo"],
  4: [2, "ossssssssssso"],
  5: [3, "o2344444433o"],
  6: [3, "o23444444V3o"],
  7: [3, "o23333333V3o"],
  8: [3, "o2233oVVVWVo"],
  9: [3, "o12233333V2o"],
  10: [3, "o12223333V2o"],
  11: [3, "o1222222232o"],
  12: [3, "o1112222211o"],
  13: [4, "oooooooooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "oToToToTo"],
  15: [6, "o2344V43o"],
  16: [6, "o234VWV3o"],
  17: [6, "o2344V3o"],
  18: [6, "osSTTSso"],
  19: [6, "o122221o"],
  20: [6, "o112211o"],
});
const TASSETS = K.art({
  21: [8, "osSSso"],
  22: [8, "oooooo"],
});

const PAULDRON = K.art({
  10: [2, "ooo.ooo"],
  11: [2, "oTo.oTo"],
  12: [2, "oTTTTTo"],
  13: [2, "o34V43o"],
  14: [2, "o23V32o"],
  15: [2, "o12221o"],
  16: [3, "ooooo"],
});

module.exports = {
  name: "Rampart",
  helmItem: "RampartHelm", bodyItem: "RampartChest", legsItem: "RampartGreaves",
  main: "3A3F4A", accent: "96C8FF",
  palette,
  glow: "VW", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO, TASSETS),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.3, ["T", "S", "s"]], [1.01, ["4", "3", "2"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["4", "3", "2"], boot: ["2", "1", "1"], knee: "S", spur: "V", toe: "T" }),
};
