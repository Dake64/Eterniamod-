// tools/armor-sets/emberweave.js -- Emberweave, the Mage's pre-Hardmode set.
// Redrawn 2026-12-16 as its own set (D-067).
//
// "A robe that burns inside, charred cloth": an ember-red hood whose peak curls up into a flame,
// its brim glowing like coals around the bare face, charred at the neck; a robe split by glowing
// cracks, a charcoal sash with a burning knot; a charred shoulder cloth with a glowing edge;
// charcoal cuffs over coal-black gloves; a skirt charred at the hem with embers along it.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("A03412"),
  ...K.ramp("A03412", "12345"),
  ...K.ramp("3A3038", "zcC"),
  y: [255, 130, 40], Y: [255, 208, 96], W: [255, 244, 200],
};

const HELM = K.art({
  0: [6, "oo"],
  1: [5, "oYo"],
  2: [5, "oyYo"],
  3: [5, "o4yoooo"],
  4: [4, "o345544oo"],
  5: [3, "o2345554432o"],
  6: [3, "o234555443yo"],
  7: [2, "o12344443yYo"],
  8: [2, "o1233332yo"],
  9: [2, "o123321yo"],
  10: [2, "o12221yo"],
  11: [2, "o1c21yo"],
  12: [2, "oc22yo"],
  13: [3, "oczo"],
  14: [4, "oo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o2344y43o"],
  15: [6, "o234y43co"],
  16: [6, "o23cy32co"],
  17: [6, "o2cy3c2o"],
  18: [6, "oczYYczo"],
  19: [6, "o23y321o"],
  20: [6, "o12y211o"],
});

const PAULDRON = K.art({
  12: [4, "oooo"],
  13: [3, "oCccco"],
  14: [3, "occzzo"],
  15: [3, "oyYyyo"],
  16: [4, "oooo"],
});

function legs(m, l) {
  return K.robeLegs(m, l, {
    cloth: ["4", "3", "2"], hem: ["C", "c", "z"], hemRows: 2, feet: "z", centre: "y",
    extra: (c, { inner, box }) => { for (let x = 0; x < K.W; x++) if (inner[K.at(x, box.y1 - 1)] && x % 2) c[K.at(x, box.y1 - 1)] = "y"; },
  });
}

module.exports = {
  name: "Emberweave",
  helmItem: "EmberweaveHood", bodyItem: "EmberweaveRobe", legsItem: "EmberweaveLeggings",
  main: "A03412", accent: "FFD060",
  robe: true,
  palette,
  glow: "yYW", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.45, ["C", "c", "z"]], [0.6, "y"], [1.01, ["c", "z", "z"]]]),
  legs,
};
