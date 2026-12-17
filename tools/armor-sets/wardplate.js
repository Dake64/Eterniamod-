// tools/armor-sets/wardplate.js -- Wardplate, the Guardian's first Hardmode rung.
// Redrawn 2026-12-16 as its own set (D-067).
//
// "A shield made armour, with oak and brass": a tall flat-topped great helm in blue steel, a brass
// cross of bands over a dark eye slit, its face narrowing to a kite point over the chest; a blue
// breastplate carrying an oak kite shield with a brass boss, a brass belt; a round oak buckler with
// a brass rim on the shoulder; brass cuffs; blue greaves with brass knees.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("4A6E9A"),
  ...K.ramp("4A6E9A", "12345"),
  ...K.ramp("C8A050", "aAY"),
  k: [106, 74, 40], K: [152, 112, 62],
};

const HELM = K.art({
  2: [5, "oooooooo"],
  3: [4, "o34555543o"],
  4: [4, "o2345554A4o"],
  5: [4, "o2344443A3o"],
  6: [4, "o2344443A3o"],
  7: [4, "oaaaaaaaYao"],
  8: [4, "o12333ooooo"],
  9: [4, "oaaaaaaaYao"],
  10: [4, "o1233333A2o"],
  11: [4, "o1223o3oA2o"],
  12: [4, "o1222222A1o"],
  13: [5, "o11122A1o"],
  14: [9, "oAYo"],
  15: [10, "oo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o23aAAa3o"],
  15: [6, "o23AKKA3o"],
  16: [6, "o23AKYA3o"],
  17: [6, "o23aKa2o"],
  18: [6, "o123a21o"],
  19: [6, "oaAAYAao"],
  20: [6, "o112211o"],
});
const TASSETS = K.art({
  21: [8, "o3aa3o"],
  22: [8, "oooooo"],
});

const PAULDRON = K.art({
  11: [4, "oooo"],
  12: [3, "oaAAao"],
  13: [2, "oAkKKkAo"],
  14: [2, "oAKYYKAo"],
  15: [2, "oakKkkao"],
  16: [3, "oaaaao"],
  17: [4, "oooo"],
});

module.exports = {
  name: "Wardplate",
  helmItem: "WardplateHelm", bodyItem: "WardplateChest", legsItem: "WardplateGreaves",
  main: "4A6E9A", accent: "E8D070",
  palette,
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO, TASSETS),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["4", "3", "2"], [[0.3, ["Y", "A", "a"]], [1.01, ["4", "3", "2"]]]),
  legs: (m, l) => K.greaves(m, l, { shin: ["4", "3", "2"], boot: ["2", "1", "1"], knee: "A", toe: "a" }),
};
