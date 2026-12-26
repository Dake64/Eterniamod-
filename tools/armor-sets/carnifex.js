// tools/armor-sets/carnifex.js -- Carnifex, the Swordsman's definitive rung (Beetle Husk + Nullsteel).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The executioner: a tall black hood drawn to a point over an iron mask with one burning slit; black
// plate crossed by a blood sash; an iron spike on each shoulder; iron gauntlets; a blood tabard and a
// blood cape torn at the hem, and slung under it, the head of the axe.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ k: A.mat("1C1424", "4A3C54", "9C8CA4"), i: A.mat("2C2A38", "78748A", "E4E0E8"), b: A.mat("3A0414", "A8182C", "FF5A4A"), R: "FF2A3C", W: "FFD0C0" });

module.exports = A.set({
  name: "Carnifex", main: "463C48", accent: "FF2038",
  helmItem: "CarnifexHood", bodyItem: "CarnifexPlate", legsItem: "CarnifexGreaves",
  pal,
  glow: "RW", bare: "RW",
  helm: (s) => {
    s.plate([[3.8, 15], [4.6, 7], [6.4, -0.4], [9.6, 3], [14.6, 8.4], [13.4, 10.2], [7.8, 10.4], [7.2, 15.4]], "k", { bevel: 1.3, face: ({ u }) => "k" + (u < 7 ? 3 : 4) });
    s.stroke([[6.5, 2.5], [7.5, 9]], "k5"); s.stroke([[5.5, 8], [5.5, 13]], "k2");
    s.plate([[7.8, 9.2], [14.8, 8.2], [14.8, 12.4], [12.6, 15.2], [8.6, 14.6]], "i", { bevel: 1, face: 3 });
    s.stroke([[8.5, 10.5], [14, 10.5]], "k1"); s.stroke([[10.5, 10.5], [13.5, 10.5]], "R"); s.dot(12.5, 10.5, "W");
    for (const u of [10.5, 12.5]) s.stroke([[u, 12.5], [u, 13.5]], "k1");
  },
  torso: (s) => { s.fill("k", 2); s.chest("i", 3); s.tube([[7, 13], [14.6, 18.8]], 1, "b"); s.belt("i"); s.stroke([[12.5, 15.5], [13.5, 14.5]], "R"); s.dot(10.5, 18.5, "R"); },
  hang: (s) => { s.tabard("b", 26.2, 2.1); s.stroke([[11.5, 21], [11.5, 24.6]], "b4"); s.dot(11.5, 19.5, "R"); },
  shoulder: (s) => { s.spike([3.6, 13], [1.4, 7.4], 1.2, "i"); s.plate([[1.4, 12.6], [5, 11.6], [8, 13], [7.8, 16], [5, 17], [2.4, 16]], "k", { face: 4, bevel: 1 }); s.tube([[2.4, 16.4], [7.6, 16.2]], 0.6, "i"); },
  far: (s) => { s.spike([15, 14], [17.6, 9.4], 0.9, "i", 3); s.oval(15, 15, 1.7, 1.5, "k"); },
  arm: [[0.42, "k", { t: [4, 3, 2] }], [0.56, "b", { t: [5, 4, 2] }], [0.8, "i", { wide: 1 }], [1, "i", { t: [4, 3, 2] }]],
  legs: [[0.3, "k", { t: [4, 3, 2] }], [0.5, "i", { wide: "front" }], [0.6, "R", { t: ["", "", ""] }], [0.8, "k", { t: [5, 3, 2] }], [1, "i", { t: [4, 3, 2] }]],
  behind: (s, sw) => { s.plate([[7, 12.2], [3.4, 8.2], [0.4, 10.4], [0.2, 14.4], [3.2, 14.6]], "i", { face: 4, bevel: 1 }); A.cloth(s, sw, { m: "b", top: 13, long: 26.6, wide: 4.4, x0: 5, torn: 2.8 }); },
});
