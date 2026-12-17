// tools/armor-sets/aetherium.js -- the Aetherium set, tier 6 soul-metal, the top of the ore.
// Redrawn 2026-12-16 as its own set (D-067).
//
// "A celestial crown and carapace over white gold": a sky-blue closed helm crowned with three
// white-gold points, a small white wing at the temple, a visor of white light, white-gold cheeks;
// a sky cuirass with a four-pointed white-gold star, a bright belt, gold-edged tassets; a winged
// pauldron; gold cuffs; greaves with a gold line and a bright knee.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("4A8AC8"),
  ...K.ramp("4A8AC8", "12345"),
  ...K.ramp("C8B268", "aAY"),
  w: [196, 214, 250], W: [250, 252, 255],
};

const HELM = K.art({
  1: [8, "o.o.o"],
  2: [[7, "oAoYoAo"], [1, "oo"]],
  3: [[6, "oAAAYAAAo"], [0, "oWWo"]],
  4: [[5, "oaaaaaaaao"], [0, "owWWo"]],
  5: [[4, "o3455555543o"], [1, "owwWo"]],
  6: [[3, "o23455555433o"], [2, "oww"]],
  7: [3, "o12344444433o"],
  8: [3, "o12333oWWWWWo"],
  9: [3, "o1233aaaaaaao"],
  10: [3, "o1223333333o"],
  11: [3, "o12223333AAo"],
  12: [4, "o1122aAAao"],
  13: [5, "o11aAAao"],
  14: [6, "oooooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o3aAAAa4o"],
  15: [6, "o2345A54o"],
  16: [6, "o234AwA3o"],
  17: [6, "o2343A3o"],
  18: [6, "oaAYYAao"],
  19: [6, "o122332o"],
  20: [6, "o112221o"],
});
const TASSETS = K.art({
  21: [8, "o3AA3o"],
  22: [9, "oooo"],
});

const PAULDRON = K.art({
  9: [1, "oo"],
  10: [0, "oWWo"],
  11: [[0, "owWWo"], [5, "oooo"]],
  12: [[1, "owwo"], [4, "o4554o"]],
  13: [3, "o345543o"],
  14: [3, "o234432o"],
  15: [3, "oaAYYAao"],
  16: [4, "oooooo"],
});

module.exports = {
  name: "Aetherium",
  helmItem: "AetheriumHelm", bodyItem: "AetheriumChest", legsItem: "AetheriumGreaves",
  main: "4A8AC8", accent: "F0F4FF",
  palette,
  glow: "wW", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO, TASSETS),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["5", "4", "3"], [[0.3, ["Y", "A", "a"]], [1.01, ["4", "3", "2"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["4", "3", "2"], boot: ["3", "2", "1"], knee: "Y", shinLine: "A", toe: "A" }),
};
