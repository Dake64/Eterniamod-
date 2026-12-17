// tools/armor-sets/boundless.js -- Boundless, the Infinity Mage's definitive rung.
// Redrawn 2026-12-16 as its own set (D-067). The head is a DIADEM: the whole hair shows (DrawFullHair).
//
// The overload: a floating ring of light over the head and a white circlet with a four-pointed star
// on the brow; a white collar over a blue robe scattered with stars, a white belt; a white mantle
// edged in blue; white sleeves with a blue cuff and a lit ring; a blue skirt with a white hem; a
// blue cape full of stars.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("3E50B0"),
  ...K.ramp("6A80E0", "12345"),
  w: [200, 204, 236], W: [240, 236, 255],
  h: [200, 212, 255], H: [255, 255, 255],
};

const HELM = K.art({
  0: [6, "hHHHHh"],
  1: [[5, "H"], [12, "H"]],
  2: [6, "hHHHHh"],
  6: [[4, "oooooooo"], [12, "oHo"]],
  7: [3, "owWWWWWWWHHHo"],
  8: [[4, "oooooooo"], [12, "oHo"]],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "owWWWWWwo"],
  15: [6, "o2345H43o"],
  16: [6, "o2H44443o"],
  17: [6, "o234H32o"],
  18: [6, "owWWWWwo"],
  19: [6, "o2344H2o"],
  20: [6, "o1H2321o"],
});

const PAULDRON = K.art({
  12: [4, "ooo"],
  13: [3, "oWWwo"],
  14: [3, "owWwwo"],
  15: [3, "o4554o"],
  16: [4, "oooo"],
});

const STARS = (c, { inner }) => { for (let i = 0; i < c.length; i++) if (inner[i] && ((i % K.W) * 7 + Math.floor(i / K.W) * 3) % 11 === 0) c[i] = "H"; };

module.exports = {
  name: "Boundless",
  helmItem: "BoundlessCrown", bodyItem: "BoundlessRobe", legsItem: "BoundlessLeggings",
  main: "6A80E0", accent: "C8D4FF",
  hair: "full",
  robe: true,
  palette,
  glow: "hH", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["W", "W", "w"], [[0.45, ["4", "3", "2"]], [0.55, "H"], [1.01, ["W", "w", "w"]]]),
  legs: (m, l) => K.robeLegs(m, l, { cloth: ["4", "3", "2"], hem: ["W", "w", "w"], feet: "2", centre: "H" }),
  cape: (f) => K.cape(f, { cloth: ["3", "2", "1"], collar: ["W", "w", "w"], hem: "w", extra: STARS }),
};
