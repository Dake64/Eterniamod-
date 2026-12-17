// tools/armor-sets/exoframe.js -- the Exoframe, the Tech Summoner's second rung.
// Redrawn 2026-12-16 as its own set (D-067).
//
// A frame grown like an insect's shell: a closed teal chitin helm ridged in pale grey, a round optic
// set in its temple and a green visor slit across the eyes, a ridged jaw; teal chitin segments
// banded with pale ridges and a green core; a layered chitin pauldron; pale cuffs; teal greaves
// with a green knee and seam.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("2A5A54", 0.06),
  ...K.ramp("2A5A54", "12345"),
  ...K.ramp("A8B49C", "pP", { mid: 1 }),
  g: [100, 200, 60], G: [160, 255, 96],
};

const HELM = K.art({
  3: [6, "oooooo"],
  4: [4, "oo345543oo"],
  5: [3, "o2PPPPPPPPpo"],
  6: [3, "o2345555443o"],
  7: [3, "o1234ooo4433o"],
  8: [3, "o123opGpogGGGo"],
  9: [3, "o1233ooo2gGGo"],
  10: [3, "o12222222222o"],
  11: [3, "o11pPPPPPP1o"],
  12: [4, "o111111o"],
  13: [5, "oooooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "opPPPPPpo"],
  15: [6, "o234G543o"],
  16: [6, "opPPgPPpo"],
  17: [6, "o234432o"],
  18: [6, "opPPPPpo"],
  19: [6, "o234432o"],
  20: [6, "o123321o"],
});

const PAULDRON = K.art({
  11: [4, "oooo"],
  12: [3, "o4554o"],
  13: [2, "opPPPpo"],
  14: [2, "o34443o"],
  15: [2, "opPPpo"],
  16: [3, "oooo"],
});

module.exports = {
  name: "Exoframe",
  helmItem: "ExoframeHelm", bodyItem: "ExoframeChest", legsItem: "ExoframeGreaves",
  main: "2A5A54", accent: "A0FF60",
  palette,
  glow: "gG", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.4, ["P", "p", "p"]], [1.01, ["4", "3", "2"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["4", "3", "2"], boot: ["P", "p", "p"], knee: "G", shinLine: "g", toe: "G" }),
};
