// tools/armor-sets/quintessence.js -- Quintessence, the Elementalist's definitive rung.
// Redrawn 2026-12-16 as its own set (D-067). The head is a CIRCLET: the whole hair shows (DrawFullHair).
//
// The four crowned: a gold circlet set with the four elements' crystals standing over the brow
// (earth, wind, water, fire -- fire in front), in the colours ElementalAttunement.ColorOf gives them;
// a sapphire robe under a gold collar with the four as a small diamond at the heart, a gold belt
// and a gold line; a sapphire mantle edged in gold; gold cuffs; a sapphire skirt with a gold hem;
// a gold cape.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("1C2A5E", 0.06),
  ...K.ramp("1C2A5E", "12345", { mid: 1 }),
  ...K.ramp("D09A30", "aAY"),
  // the four elements (ElementalAttunement.ColorOf): fire, water, wind, earth
  f: [255, 110, 50], w: [70, 150, 255], g: [150, 240, 170], e: [210, 160, 100],
  W: [244, 240, 255],
};

const HELM = K.art({
  4: [[6, "o"], [8, "o"], [10, "o"], [12, "o"]],
  5: [5, "oeogowofo"],
  6: [4, "oaeAgAwAfao"],
  7: [4, "oaAAAAAAAYo"],
  8: [5, "ooooooooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "oaAAAAAao"],
  15: [6, "o2345f43o"],
  16: [6, "o234eWw3o"],
  17: [6, "o2343g2o"],
  18: [6, "oaAAYAao"],
  19: [6, "o2334A2o"],
  20: [6, "o1233A1o"],
});

const PAULDRON = K.art({
  12: [4, "ooo"],
  13: [3, "o345o"],
  14: [3, "o2344o"],
  15: [3, "oaAAao"],
  16: [4, "oooo"],
});

module.exports = {
  name: "Quintessence",
  helmItem: "QuintessenceCrown", bodyItem: "QuintessenceRobe", legsItem: "QuintessenceLeggings",
  main: "1C2A5E", accent: "F4F0FF",
  hair: "full",
  robe: true,
  palette,
  glow: "fwgeW", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.45, ["Y", "A", "a"]], [1.01, ["4", "3", "2"]]]),
  legs: (m, l) => K.robeLegs(m, l, { cloth: ["4", "3", "2"], hem: ["Y", "A", "a"], feet: "1", centre: "A" }),
  cape: (f) => K.cape(f, { cloth: ["Y", "A", "a"], collar: ["4", "3", "2"], hem: "a", fold: "a" }),
};
