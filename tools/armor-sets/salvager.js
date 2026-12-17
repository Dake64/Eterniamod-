// tools/armor-sets/salvager.js -- the Salvager, the Tech Summoner's first rung.
// Redrawn 2026-12-16 as its own set (D-067).
//
// The scrapyard welder: a hazard-yellow welder's mask flipped down over the face, its dark lens lit
// by the arc's blue, strapped to a soot-black leather cap; a soot leather rig with a yellow chest
// plate in hazard stripes and a blue power cell, a yellow belt; a yellow shoulder plate in hazard
// stripes; yellow welding gauntlets; leather legs bound in straps, yellow toe caps.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("5A4636"),
  ...K.ramp("C89A28", "12345"),
  ...K.ramp("5A4636", "kKJ", { mid: 1 }),
  x: [30, 22, 14], c: [40, 140, 200], C: [88, 208, 255], W: [210, 244, 255],
};

const HELM = K.art({
  3: [5, "oooooo"],
  4: [4, "okKKKKoooooo"],
  5: [3, "okKJJKKo34555o"],
  6: [3, "okKKKKKo23455o"],
  7: [3, "okkKKKko23444o"],
  8: [3, "okkkKKko2xCWxo"],
  9: [3, "okkkkkko2xccxo"],
  10: [3, "okkkkkko23333o"],
  11: [3, "okkkkkko22222o"],
  12: [4, "okkkkko1111o"],
  13: [5, "oooooooooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "okKJJJKko"],
  15: [6, "okK4x4x3o"],
  16: [6, "okKx4x43o"],
  17: [6, "okKcCcko"],
  18: [6, "o234432o"],
  19: [6, "okKJJKko"],
  20: [6, "okkKKkko"],
});

const PAULDRON = K.art({
  12: [4, "oooo"],
  13: [3, "o5x5xo"],
  14: [3, "ox4x4o"],
  15: [3, "o3333o"],
  16: [4, "oooo"],
});

module.exports = {
  name: "Salvager",
  helmItem: "SalvagerMask", bodyItem: "SalvagerRig", legsItem: "SalvagerBoots",
  main: "C89A28", accent: "58D0FF",
  palette,
  glow: "cCW", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["J", "K", "k"], [[0.4, ["K", "k", "k"]], [1.01, ["4", "3", "2"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["K", "k", "k"], stripes: { every: 2, at: 0, key: "J" }, boot: ["5", "4", "3"], toe: "5" }),
};
