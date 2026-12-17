// tools/armor-sets/ironknuckle.js -- Ironknuckle, the Fighter's first Hardmode rung (Adamantite).
// Redrawn 2026-12-16 as its own set (D-067).
//
// The pugilist: a steel-blue fighter's head guard with the face bare, an orange headband knotted at
// the back whose two tails fly behind; a fluted steel cuirass, an orange sash knotted in front with
// its ends hanging; a small leather shoulder pad bound with orange cord; leather sleeves and huge
// steel gauntlets with an orange wrap; loose leather trousers, an orange ankle wrap, steel shoes.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: K.ink("4E5A70"),
  ...K.ramp("4E5A70", "12345"),
  ...K.ramp("9A6A3C", "kbB"),
  ...K.ramp("FF9A30", "qOQ"),
};

const HELM = K.art({
  4: [6, "oooooo"],
  5: [4, "oo3455543oo"],
  6: [3, "o2345555432o"],
  7: [3, "oOQQQQQQQQOo"],
  8: [[3, "o1234o"], [0, "oQOOo"]],
  9: [[3, "o12334o"], [1, "oOqo"]],
  10: [[3, "o122343o"], [1, "oqo"]],
  11: [[3, "o112233o"], [2, "o"]],
  12: [4, "o1122o"],
  13: [5, "oooo"],
});

const TORSO = K.art({
  13: [[6, "oo"], [13, "o"]],
  14: [6, "o2454543o"],
  15: [6, "o2353534o"],
  16: [6, "o2353533o"],
  17: [6, "o235352o"],
  18: [6, "oqOQQOqo"],
  19: [6, "o122Oq1o"],
  20: [6, "o112Oq1o"],
});
const SASH = K.art({
  21: [10, "oOo"],
  22: [10, "oqo"],
  23: [11, "o"],
});

const PAULDRON = K.art({
  12: [4, "ooo"],
  13: [3, "oBBbo"],
  14: [3, "obbko"],
  15: [3, "oOqOo"],
  16: [4, "ooo"],
});

function legs(m, l) {
  return K.greaves(m, l, {
    shin: ["B", "b", "k"], boot: ["4", "3", "2"], bootRows: 1, toe: "5",
    extra: (c, { inner, bootFrom }) => { for (let x = 0; x < K.W; x++) if (inner[K.at(x, bootFrom - 1)]) c[K.at(x, bootFrom - 1)] = "O"; },
  });
}

module.exports = {
  name: "Ironknuckle",
  helmItem: "IronknuckleHelm", bodyItem: "IronknuckleChest", legsItem: "IronknuckleGreaves",
  main: "4E5A70", accent: "FF9A30",
  palette,
  helm: () => HELM,
  torso: (m) => K.stampTorso(m, TORSO, SASH),
  shoulder: () => PAULDRON,
  arm: (a, h) => K.limb(a, h, ["B", "b", "k"], [[0.3, "O"], [1.01, ["5", "4", "3"]]]),
  legs,
};
