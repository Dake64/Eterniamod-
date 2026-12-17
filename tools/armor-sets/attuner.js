// tools/armor-sets/attuner.js -- Attuner, the Elementalist's first rung.
// Redrawn 2026-12-16 as its own set (D-067). The head is a HEADCLOTH: the hair shows under it (DrawHatHair).
//
// The wanderer: an ivory headcloth wound in bands, a sky stone set at the brow, a feather standing
// at the back and the cloth's tail hanging behind; an ivory mantle closed by a sky stone over an
// ochre robe, a sky-blue sash; an ivory shoulder cloth with a sky bead; ivory sleeves, ochre gloves;
// an ochre skirt with an ivory hem.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("7A5428"),
  ...K.ramp("B8864A", "12345"),
  ...K.ramp("E8DCC0", "iI", { mid: 1 }),
  s: [40, 150, 200], S: [58, 192, 232], W: [200, 240, 255],
};

const HELM = K.art({
  0: [2, "oo"],
  1: [1, "oSo"],
  2: [2, "oIo"],
  3: [[6, "oooooo"], [3, "oIo"]],
  4: [4, "oiIIiIIio"],
  5: [3, "oiIiIIiIIio"],
  6: [3, "oIiIIiIIiSWo"],
  7: [3, "oiIiiIiiIsSo"],
  8: [3, "ooiIiiIiioo"],
  9: [2, "oio"],
  10: [2, "oIo"],
  11: [2, "oio"],
  12: [3, "o"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "oiIIIIIio"],
  15: [6, "oiIIISIio"],
  16: [6, "o3iIIIi3o"],
  17: [6, "o234432o"],
  18: [6, "osSSSSso"],
  19: [6, "o234432o"],
  20: [6, "o123321o"],
});

const PAULDRON = K.art({
  12: [4, "ooo"],
  13: [3, "oIIio"],
  14: [3, "oiIiio"],
  15: [3, "oiSiio"],
  16: [4, "oooo"],
});

module.exports = {
  name: "Attuner",
  helmItem: "AttunerWrap", bodyItem: "AttunerMantle", legsItem: "AttunerLeggings",
  main: "B8864A", accent: "3AC0E8",
  hair: "hat",
  robe: true,
  palette,
  glow: "sSW", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["I", "i", "i"], [[0.45, ["4", "3", "2"]], [0.55, "S"], [1.01, ["4", "3", "2"]]]),
  legs: (m, l) => K.robeLegs(m, l, { cloth: ["4", "3", "2"], hem: ["I", "i", "i"], feet: "1", centre: "s" }),
};
