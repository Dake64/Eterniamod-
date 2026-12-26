// tools/armor-sets/ironknuckle.js -- Ironknuckle, the Fighter's first Hardmode rung (Adamantite).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The pugilist: a steel fighter's head guard with the face bare and an orange headband whose two long
// tails fly behind; a fluted steel cuirass over bare leather, an orange sash knotted in front; one
// small bound shoulder; and what matters, a pair of steel gauntlets as big as his head.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ i: A.mat("28344C", "7890AC", "EAF4F8"), o: A.mat("5C1C10", "E8701C", "FFC860"), l: A.mat("341C1C", "7C4A34", "C48C5C"), k: A.mat("181620", "342E3C", "5C5464") });

module.exports = A.set({
  name: "Ironknuckle", main: "4E5A70", accent: "FF9A30",
  helmItem: "IronknuckleHelm", bodyItem: "IronknuckleChest", legsItem: "IronknuckleGreaves",
  pal,
  helm: (s) => {
    s.oval(9.6, 9.2, 4.6, 5, "i"); s.face(8.8, 9, 15.6, 13.6);
    s.plate([[6, 9.8], [9, 9.8], [9.4, 13], [8, 14.2], [6.4, 13]], "i", { face: 4, bevel: 0.8 });
    s.stroke([[9.5, 4.5], [9.5, 6]], "i5"); s.stroke([[7.5, 5.5], [7.5, 6.5]], "i2"); s.stroke([[11.5, 5.5], [11.5, 6.5]], "i2");
    s.tube([[5, 8.2], [9.6, 7.6], [14.6, 8.4]], 0.9, "o"); s.oval(4.4, 8.4, 1.4, 1.2, "o");
  },
  torso: (s) => { s.fill("l", 3); s.chest("i"); s.stroke([[11.5, 14.5], [11.5, 17.5]], "i2"); s.stroke([[9.5, 15.5], [9.5, 16.5]], "i2"); s.stroke([[13.5, 15.5], [13.5, 16.5]], "i2"); s.tube([[5, 19.6], [16, 19.6]], 0.9, "o"); },
  hang: (s) => { s.plate([[10.4, 20], [12, 20], [11.6, 25], [9.8, 24]], "o", { face: 3, bevel: 0.7 }); s.plate([[12, 20], [13.6, 20], [14.6, 23.6], [13, 24.4]], "o", { face: 4, bevel: 0.7 }); s.oval(12, 19.8, 1.3, 1.1, "o"); },
  shoulder: (s) => { s.oval(5.2, 14.2, 2.4, 2.2, "l"); s.stroke([[3.5, 14.5], [6.5, 13.5]], "o4"); s.stroke([[3.5, 15.5], [6.5, 15]], "o3"); },
  arm: [[0.4, "l", { t: [5, 4, 2] }], [0.52, "o", { t: [5, 4, 2], wide: 1 }], [1, "i", { wide: 1, t: [5, 4, 2] }]],
  legs: [[0.6, "l", { t: [4, 3, 2], wide: "both" }], [0.76, "o", { t: [5, 4, 2] }], [1, "i", { t: [5, 4, 2] }]],
  behind: (s, sw) => { s.tube([[5.4, 8.6], [2.6, 10.4 + sw(0.4)], [2.4 + sw(0.7), 14.4], [0.6 + sw(1), 17.6]], [[0, 0.7], [6, 1.1], [12, 0.6]], "o"); s.tube([[5.4, 9], [4, 12 + sw(0.5)], [4.2 + sw(0.8), 16], [2.8 + sw(1), 20]], [[0, 0.7], [6, 1], [12, 0.6]], "o"); },
});
