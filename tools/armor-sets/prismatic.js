// tools/armor-sets/prismatic.js -- Prismatic, the Elementalist's second rung.
// Redrawn 2026-12-16 as its own set (D-067).
//
// "A crown and refracted light over violet silk": a wide pale hood that flares behind the head,
// a prism on its brim breaking the light into red, gold, green and blue around a white core; a
// violet silk robe under a pale stole, a prism at the heart, a pale sash; a pale stole on the
// shoulder edged in magenta; pale cuffs; a violet skirt with a pale hem and a magenta line.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("6A4A9A"),
  ...K.ramp("C8C0E8", "12345", { mid: 3 }),
  ...K.ramp("6A4A9A", "vV", { mid: 1 }),
  m: [224, 96, 192],
  r: [255, 110, 110], y: [255, 220, 110], g: [130, 240, 160], b: [110, 170, 255], W: [255, 255, 255],
};

const HELM = K.art({
  3: [6, "oooooo"],
  4: [4, "oo455554oo"],
  5: [3, "o3455555543o"],
  6: [2, "o234555554yo"],
  7: [1, "o123444443rWbo"],
  8: [[1, "o12333332o"], [11, "ogo"]],
  9: [1, "o1233322o"],
  10: [1, "o122221o"],
  11: [1, "o12221o"],
  12: [2, "o1221o"],
  13: [3, "o11o"],
  14: [4, "oo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o3455554o"],
  15: [6, "oVV45y4Vo"],
  16: [6, "oVV4rWbVo"],
  17: [6, "ovVV4gvo"],
  18: [6, "o344443o"],
  19: [6, "ovVVVVvo"],
  20: [6, "ovvVVvvo"],
});

const PAULDRON = K.art({
  12: [4, "ooo"],
  13: [3, "o455o"],
  14: [3, "o3445o"],
  15: [3, "o2mm3o"],
  16: [4, "oooo"],
});

module.exports = {
  name: "Prismatic",
  helmItem: "PrismaticHood", bodyItem: "PrismaticRobe", legsItem: "PrismaticLeggings",
  main: "C8C0E8", accent: "E060C0",
  robe: true,
  palette,
  glow: "mrygbW", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["V", "V", "v"], [[0.45, ["5", "4", "3"]], [0.55, "m"], [1.01, ["4", "3", "2"]]]),
  legs: (m, l) => K.robeLegs(m, l, { cloth: ["V", "V", "v"], hem: ["5", "4", "3"], feet: "v", centre: "m" }),
};
