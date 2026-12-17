// tools/armor-sets/duelist.js -- the Duelist, the Gunslinger's first rung (the SIGHT).
// Redrawn 2026-12-16 as its own set (D-067). The head is a HAT: the hair shows under it (DrawHatHair).
//
// The duellist: a black tricorne edged in silver, its brim turned up front and back; a crimson coat
// with a white cravat and a double row of silver buttons, a black belt, long tails behind; a crimson
// shoulder with a silver epaulette; white lace cuffs, black gloves; white breeches into tall black
// boots with silver toes.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("7A1A2A"),
  ...K.ramp("7A1A2A", "12345"),
  ...K.ramp("C8C8D0", "sS", { mid: 1 }),
  W: [244, 244, 250],
  k: [30, 20, 26], K: [58, 42, 50], L: [88, 66, 76],
};

const HELM = K.art({
  3: [6, "oooooo"],
  4: [5, "o4WLLLKo"],
  5: [1, "oSSoK34LLLKKoSSo"],
  6: [1, "oSKKKKKKKKKKKKSo"],
  7: [2, "ooSSSSSSSSSSoo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o2344WW3o"],
  15: [6, "o2344W43o"],
  16: [6, "o2343S43o"],
  17: [6, "o2343S3o"],
  18: [6, "okKLLKko"],
  19: [6, "o2343S2o"],
  20: [6, "o1232S1o"],
});
const TAILS = K.art({
  21: [[5, "o321o"], [12, "o2o"]],
  22: [[5, "o321o"], [12, "o1o"]],
  23: [[5, "o21o"], [12, "oo"]],
  24: [5, "oo1o"],
  25: [6, "o"],
});

const PAULDRON = K.art({
  12: [4, "ooo"],
  13: [3, "oSSso"],
  14: [3, "o3443o"],
  15: [3, "oSoSoo"],
  16: [4, "oooo"],
});

module.exports = {
  name: "Duelist",
  helmItem: "DuelistTricorne", bodyItem: "DuelistCoat", legsItem: "DuelistBoots",
  main: "7A1A2A", accent: "F0F0F8",
  hair: "hat",
  palette,
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO, TAILS),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.4, ["W", "W", "S"]], [0.5, "S"], [1.01, ["K", "k", "k"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["W", "S", "s"], boot: ["L", "K", "k"], bootRows: 4, toe: "S" }),
};
