// tools/armor-sets/reactorsuit.js -- the Reactor Suit, the Energy Gunner's second rung (the DISCHARGE).
// Redrawn 2026-12-16 as its own set (D-067).
//
// "A pressurised suit in grey steel, green energy": a round helmet with one great round optic lit
// green and an antenna at the back with a light on its tip; a dark teal suit with a grey yoke and a
// grey reactor box on the chest, its green core glowing, a green line down to the belt; a grey
// shoulder with a green light; grey gloves banded green; teal legs with grey boots, a green seam.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("2A4A5A", 0.06),
  ...K.ramp("2A4A5A", "12345", { mid: 1 }),
  ...K.ramp("7A8A94", "gGH"),
  e: [80, 255, 200], E: [204, 255, 238],
};

const HELM = K.art({
  0: [4, "oEo"],
  1: [5, "G"],
  2: [5, "G"],
  3: [[6, "oooooo"], [5, "g"]],
  4: [4, "oo345543oo"],
  5: [3, "o2345555432o"],
  6: [3, "o234555ooooo"],
  7: [3, "o12344oGeeGo"],
  8: [3, "o12333oeEEeo"],
  9: [3, "o12223oeEeeo"],
  10: [3, "o12222oGeeGo"],
  11: [3, "o1122ooooo"],
  12: [4, "o112go"],
  13: [5, "oggo"],
  14: [6, "oo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "oGHHHHHGo"],
  15: [6, "o2gGGg43o"],
  16: [6, "o2geEg43o"],
  17: [6, "o2gGGg2o"],
  18: [6, "oGHeHHGo"],
  19: [6, "o23e332o"],
  20: [6, "o12e221o"],
});

const PAULDRON = K.art({
  12: [4, "ooo"],
  13: [3, "oHHGo"],
  14: [2, "oHGGgo"],
  15: [2, "oGeego"],
  16: [3, "oooo"],
});

module.exports = {
  name: "ReactorSuit",
  helmItem: "ReactorSuitHelm", bodyItem: "ReactorSuitChest", legsItem: "ReactorSuitGreaves",
  main: "2A4A5A", accent: "50FFC8",
  palette,
  glow: "eE", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.4, ["H", "G", "g"]], [0.5, "e"], [1.01, ["H", "G", "g"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["4", "3", "2"], boot: ["H", "G", "g"], knee: "G", shinLine: "e", toe: "E" }),
};
