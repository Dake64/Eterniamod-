// tools/armor-sets/blightweave.js -- Blightweave, the Cursed Mage's second Hardmode rung.
// Redrawn 2026-12-16 as its own set (D-067).
//
// "Sick cloth and rotten linen, spores": a ragged moss-green hood with two red mushrooms growing out
// of its top and lime spores glowing in the weave, its edge torn at the neck; a green robe patched
// with rotten linen, spotted with spores, a linen rope belt; a torn linen shoulder cloth; linen cuffs;
// a green skirt torn at the hem.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("4A6A28"),
  ...K.ramp("4A6A28", "12345"),
  ...K.ramp("8A8460", "lL", { mid: 1 }),
  s: [200, 255, 96], S: [236, 255, 190],
  r: [176, 64, 48], R: [222, 112, 80], w: [232, 222, 190],
};

const HELM = K.art({
  1: [[6, "oo"], [10, "ooo"]],
  2: [[5, "oRro"], [9, "oRRro"]],
  3: [[6, "owo"], [10, "owo"]],
  4: [4, "oo345543oo"],
  5: [3, "o23455s5432o"],
  6: [3, "o2345555443o"],
  7: [2, "o12344s44332o"],
  8: [2, "o1233332o"],
  9: [2, "o123s32o"],
  10: [2, "o12221o"],
  11: [1, "oo1s21o"],
  12: [1, "o.o121o"],
  13: [3, "o.o.o"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o2344s43o"],
  15: [6, "o23lL4s3o"],
  16: [6, "o2s3lL32o"],
  17: [6, "o23443so"],
  18: [6, "olLLlLlo"],
  19: [6, "o2s3321o"],
  20: [6, "o12212so"],
});

const PAULDRON = K.art({
  12: [4, "ooo"],
  13: [3, "oLLlo"],
  14: [3, "olsllo"],
  15: [3, "ol2l2o"],
  16: [4, "o.o"],
});

function legs(m, l) {
  return K.robeLegs(m, l, {
    cloth: ["4", "3", "2"], hem: ["2", "1", "1"], feet: "1",
    extra: (c, { inner, box }) => {
      for (let x = 0; x < K.W; x++) {
        if (inner[K.at(x, box.y1 - 1)] && x % 3 === 0) c[K.at(x, box.y1 - 1)] = "o";
        if (inner[K.at(x, box.y0 + 2)] && x % 4 === 1) c[K.at(x, box.y0 + 2)] = "s";
      }
    },
  });
}

module.exports = {
  name: "Blightweave",
  helmItem: "BlightweaveHood", bodyItem: "BlightweaveRobe", legsItem: "BlightweaveLeggings",
  main: "4A6A28", accent: "C8FF60",
  robe: true,
  palette,
  glow: "sS", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.45, ["L", "l", "l"]], [1.01, ["3", "2", "1"]]]),
  legs,
};
