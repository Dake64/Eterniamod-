// tools/armor-sets/marshal.js -- the Marshal, the Gunslinger's definitive rung (the CALLED SHOT).
// Redrawn 2026-12-16 as its own set (D-067). The head is a HAT: the hair shows under it (DrawHatHair).
//
// The marshal: a tall pale hat with a gold band and the gold star on its crown, a wide brim; a
// bone-white duster under a gold harness crossed over the chest with the star badge where the straps
// meet, a gold belt, the duster's panels; a pale shoulder edged in gold; gold cuffs; pale trousers
// into boots with gold spurs; a pale cape.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("6A6250"),
  ...K.ramp("D8CDB0", "12345", { mid: 3 }),
  ...K.ramp("C89A30", "aAY"),
  W: [255, 250, 220],
};

const HELM = K.art({
  0: [6, "oooooo"],
  1: [5, "o455554o"],
  2: [5, "o345554o"],
  3: [5, "o3455Y3o"],
  4: [5, "o234YWYo"],
  5: [4, "oaaaaaYAo"],
  6: [0, "oo3444444444443oo"],
  7: [1, "oo22222222222oo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o34A55A4o"],
  15: [6, "o344AA43o"],
  16: [6, "o344YW43o"],
  17: [6, "o34A44Ao"],
  18: [6, "oaAYYAao"],
  19: [6, "o344443o"],
  20: [6, "o234432o"],
});
const DUSTER = K.art({
  21: [[5, "o43o"], [13, "o4o"]],
  22: [[5, "o43o"], [13, "o4o"]],
  23: [[5, "o32o"], [13, "o3o"]],
  24: [[5, "oooo"], [13, "ooo"]],
});

const PAULDRON = K.art({
  12: [4, "oooo"],
  13: [3, "o5554o"],
  14: [3, "o4443o"],
  15: [3, "oaAAao"],
  16: [4, "oooo"],
});

module.exports = {
  name: "Marshal",
  helmItem: "MarshalHat", bodyItem: "MarshalDuster", legsItem: "MarshalSpurs",
  main: "D8CDB0", accent: "FFD050",
  hair: "hat",
  palette,
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO, DUSTER),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["5", "4", "3"], [[0.4, ["Y", "A", "a"]], [1.01, ["3", "2", "1"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["4", "3", "2"], boot: ["3", "2", "1"], bootRows: 3, spur: "Y", toe: "A" }),
  cape: (f) => K.cape(f, { cloth: ["4", "3", "2"], collar: ["Y", "A", "a"], hem: "2", fold: "2" }),
};
