// tools/armor-sets/gunslingerrig.js -- the Gunslinger Rig, the Gunslinger's second rung (the RHYTHM).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// A powder rig with brass fittings: a dark wide-brimmed hat, its brim curling up at both ends, over a
// bandana pulled up to the nose; a long duster with a bandolier of orange shells across the chest; a
// gun belt; the duster's panels hanging past the knee; a rifle slung across the back; brass spurs.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ b: A.mat("201410", "5C3C28", "A87C50"), d: A.mat("382418", "8C6440", "DCB47C"), g: A.mat("643410", "E09C34", "FFF0A4"), o: A.mat("6C1C08", "F0641C", "FFC058"), r: A.mat("3C0C14", "9C2828", "E86C54"), i: A.mat("20242C", "606874", "C0CCD0") });

module.exports = A.set({
  name: "GunslingerRig", main: "4A4038", accent: "FF9030", hair: "hat",
  helmItem: "GunslingerRigHelm", bodyItem: "GunslingerRigChest", legsItem: "GunslingerRigGreaves",
  pal,
  helm: (s) => {
    s.plate([[5.4, 7], [6, 2.2], [7.6, 1], [9.8, 2], [12, 1.2], [13.6, 2.6], [14.2, 7]], "b", { bevel: 1, face: 4 });
    s.tube([[5.4, 5.6], [14.2, 5.6]], 0.7, "o"); s.dot(12.5, 5.5, "g5");
    s.tube([[0.8, 3.8], [3.4, 7], [10, 7.6], [16.4, 7], [19.2, 3.6]], [[0, 0.6], [4, 0.9], [14, 0.9], [20, 0.6]], "b");
    s.plate([[7.2, 12.4], [14.8, 12.4], [14.2, 14.6], [11.6, 16.6], [7, 15]], "r", { face: 4, bevel: 0.8 }); s.dots("r2", [9.5, 13.5], [12.5, 13.5]);
  },
  torso: (s) => { s.fill("b", 3); s.plate([[6.4, 13], [9.6, 13], [9, 20], [6, 20]], "d", { face: 4, bevel: 0.8 }); s.tube([[8, 13], [15, 18.6]], 1.1, "b"); s.dots("o4", [9.5, 14.5], [11.5, 15.5], [13.5, 17.5]); s.dots("g5", [10.5, 14.5], [12.5, 16.5]); s.belt("g", 19.6, 0.8); s.dot(11.5, 19.5, "g6"); },
  hang: (s) => { s.coat("d", 26.2); s.plate([[8.8, 20.6], [10.8, 20.6], [10.8, 24], [9.4, 24.4]], "b", { face: 4, bevel: 0.6 }); s.dot(9.5, 20.5, "g5"); },
  shoulder: (s) => { s.plate([[1.6, 13.6], [5, 12.6], [8.2, 14], [8, 17.6], [2, 17.6]], "d", { face: 3, bevel: 0.8 }); s.plate([[2, 12], [5, 11.4], [7.8, 12.8], [7.6, 15.2], [2.2, 15]], "d", { face: 4, bevel: 0.8 }); s.dot(5.5, 12.5, "g5"); },
  far: (s) => { s.plate([[13.8, 13], [16.6, 13.4], [17, 16.8], [13.8, 16.8]], "d", { face: 3, bevel: 0.8 }); },
  arm: [[0.7, "d", { t: [5, 4, 2] }], [0.8, "g", { t: [5, 4, 2], wide: 1 }], [1, "b", { t: [5, 4, 2] }]],
  legs: [[0.52, "b", { t: [4, 3, 2] }], [0.62, "g", { t: [5, 4, 2], wide: "front" }], [0.86, "b", { t: [5, 4, 2] }], [1, "g", { t: [4, 3, 2] }]],
  behind: (s, sw) => { A.cloth(s, sw, { m: "d", top: 16, long: 26.6, wide: 3.2, x0: 5.4, x1: 9, torn: 1.4 }); s.tube([[0.8, 9], [8, 18.4]], 0.7, "i"); s.tube([[0.2, 7.8], [2.2, 10.6]], 0.8, "i"); s.plate([[5.6, 14.4], [7.4, 13.4], [9.8, 21], [7.4, 22]], "b", { face: 4, bevel: 0.7 }); },
});
