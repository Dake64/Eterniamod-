// tools/armor-sets/ironchain.js -- Ironchain, the Fighter's second Hardmode rung (Hallowed).
// Redrawn 2026-12-16 as its own set (D-067).
//
// "Mail and coif in dark warm iron, rust bands and joints, crimson cloth": a conical iron cap with
// a rust rim and a nasal bar over a mail coif that wraps the face and covers the neck; a mail shirt
// under a rust gorget, a crimson tabard down the front, a rust belt; a rust plate over a mail
// shoulder; mail sleeves, rust bracers, iron gauntlets; mail chausses, iron boots (no spur: a lone red pixel at the heel read as a stray dot, 2026-12-16).
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("5A4E48"),
  ...K.ramp("5A4E48", "12345"),
  ...K.ramp("8A3A2A", "qrR"),
  ...K.ramp("E03848", "cC", { mid: 1 }),
};

// mail: 'm' (lit) and 'n' (shaded) become a checker of iron tones
const chain = (c) => c.map((k, i) => {
  const odd = ((i % K.W) + Math.floor(i / K.W)) % 2;
  return k === "m" ? (odd ? "3" : "5") : k === "n" ? (odd ? "2" : "3") : k;
});

const HELM = chain(K.art({
  2: [8, "oo"],
  3: [7, "o45o"],
  4: [6, "o4553o"],
  5: [5, "o345532o"],
  6: [4, "oqrrrrrrqo"],
  7: [3, "ommmmmmmmmro"],
  8: [3, "onmmmmmmmmro"],
  9: [[3, "onnmmmo"], [12, "or"]],
  10: [[3, "onnmmo"], [12, "or"]],
  11: [3, "onnnmo"],
  12: [3, "onnnnmo"],
  13: [4, "onnnnnnnno"],
  14: [5, "oooooooo"],
}));

const TORSO = chain(K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "oqrrrrrqo"],
  15: [6, "onmmcCCmo"],
  16: [6, "onnmcCCmo"],
  17: [6, "onnmcCCo"],
  18: [6, "oqrRrrqo"],
  19: [6, "onnmcCmo"],
  20: [6, "onnncCno"],
}));
const TABARD = K.art({
  21: [9, "ocCCo"],
  22: [9, "occCo"],
  23: [10, "ooo"],
});

const PAULDRON = chain(K.art({
  12: [4, "ooo"],
  13: [3, "oRrqo"],
  14: [2, "oRrrqo"],
  15: [2, "ommmnno"],
  16: [3, "onnno"],
  17: [4, "ooo"],
}));

module.exports = {
  name: "Ironchain",
  helmItem: "IronchainHelm", bodyItem: "IronchainChest", legsItem: "IronchainGreaves",
  main: "5A4E48", accent: "E03848",
  palette,
  helm: () => HELM,
  torso: (m) => chain(K.stampTorso(m, TORSO, TABARD)),
  shoulder: () => PAULDRON,
  arm: (a, h) => chain(K.limb(a, h, ["m", "m", "n"], [[0.35, ["R", "r", "q"]], [1.01, ["4", "3", "2"]]])),
  legs: (m, l) => chain(K.greaves(m, l, { shin: ["m", "m", "n"], boot: ["4", "3", "2"], knee: "R", toe: "5" })),
};
