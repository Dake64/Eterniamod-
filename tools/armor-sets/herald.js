// tools/armor-sets/herald.js -- the Herald, the Advanced Summoner's first rung.
// Redrawn 2026-12-16 as its own set (D-067). The head is a CAP: the hair shows under it (DrawHatHair).
//
// The one who calls the legion: a royal-blue cap puffed like a chaperon, a gold band, a parchment
// roll tucked behind it and the cap's cloth tail hanging down the back; a blue mantle over a parchment
// tabard edged in gold with a gold seal, a dark belt; a blue shoulder trimmed in gold with a
// parchment tag; parchment cuffs; blue legs wound in parchment strips.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("2E4A86"),
  ...K.ramp("2E4A86", "12345"),
  ...K.ramp("D8C8A0", "pP", { mid: 1 }),
  ...K.ramp("F0D060", "aAY", { mid: 1 }),
};

const HELM = K.art({
  1: [2, "oo"],
  2: [1, "opPo"],
  3: [[1, "opPo"], [5, "ooooooo"]],
  4: [3, "oo3455554o"],
  5: [2, "o23455555543o"],
  6: [2, "o2aaaaAYaaao"],
  7: [1, "o21o"],
  8: [1, "o21o"],
  9: [1, "o1o"],
  10: [1, "o1o"],
  11: [2, "o"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o2345543o"],
  15: [6, "o234aPa3o"],
  16: [6, "o234aPa3o"],
  17: [6, "o234aYao"],
  18: [6, "o11aPa1o"],
  19: [6, "o234aPao"],
  20: [6, "o123aPao"],
});

const PAULDRON = K.art({
  12: [4, "ooo"],
  13: [3, "o455o"],
  14: [3, "o3443o"],
  15: [3, "oaYAao"],
  16: [4, "oooo"],
  17: [5, "oPo"],
});

module.exports = {
  name: "Herald",
  helmItem: "HeraldCap", bodyItem: "HeraldMantle", legsItem: "HeraldBoots",
  main: "2E4A86", accent: "F0D060",
  hair: "hat",
  palette,
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.45, ["P", "p", "p"]], [0.55, "a"], [1.01, ["3", "2", "1"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["4", "3", "2"], stripes: { every: 2, at: 0, key: "p" }, boot: ["2", "1", "1"], toe: "A" }),
};
