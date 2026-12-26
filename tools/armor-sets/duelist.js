// tools/armor-sets/duelist.js -- the Duelist, the Gunslinger's first rung (the SIGHT).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The duellist: a black tricorne edged in silver with a crimson plume, the face bare; a crimson coat
// with a white cravat and two rows of silver buttons; silver epaulettes with a fringe; white lace at
// the cuffs; the long tails of the coat behind, lined in white, and the hilt of a rapier at the hip.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ r: A.mat("400818", "B01C34", "FF7468"), k: A.mat("0E0C16", "302C3C", "706C84"), i: A.mat("3C445C", "A8B4C8", "FFFFFF"), w: A.mat("6C6C8C", "DCDCE8", "FFFFFF") });

module.exports = A.set({
  name: "Duelist", main: "7A1A2A", accent: "F0F0F8", hair: "hat",
  helmItem: "DuelistTricorne", bodyItem: "DuelistCoat", legsItem: "DuelistBoots",
  pal,
  helm: (s) => {
    s.tube([[8, 5.4], [4.6, 2.8], [1.6, 3.6], [0.8, 6.6]], [[0, 1.2], [5, 1.5], [9, 0.6]], "r");
    s.oval(9.8, 6.8, 4.2, 3.4, "k");
    s.plate([[1, 6], [5.4, 7], [10, 7.6], [14.8, 6.8], [18.8, 5.4], [16.6, 9], [10, 9.8], [3.6, 9]], "k", { bevel: 0.8, face: 3 });
    s.stroke([[1.5, 6.5], [5.5, 7.5], [10.5, 8.5], [14.5, 7.5], [18.5, 6]], "i5"); s.dot(8.5, 6.5, "i6"); s.dot(7.5, 6.5, "i4");
  },
  torso: (s) => { s.fill("r", 3); s.chest("r"); s.plate([[10, 13], [13.6, 13], [12.8, 16.6], [11.4, 17.4], [10.4, 15.6]], "w", { face: 5, bevel: 0.6 }); s.dots("i6", [9.5, 16.5], [9.5, 18.5], [13.5, 17.5]); s.belt("k"); s.dot(11.5, 19.5, "i5"); },
  hang: (s) => { s.plate([[6, 20], [9.6, 20], [8.4, 26], [4.6, 25.4]], "r", { face: 3, bevel: 0.8 }); s.stroke([[8.5, 21.5], [7.5, 25.5]], "w4"); s.plate([[13.4, 20], [15, 20], [16, 23.6], [14.2, 23.8]], "r", { face: 4, bevel: 0.7 }); },
  shoulder: (s) => { s.oval(5, 13.8, 2.9, 2, "i"); for (const u of [2.5, 3.5, 4.5, 5.5, 6.5]) s.stroke([[u, 15.5], [u, 16.5]], u % 2 > 1 ? "i5" : "i3", { free: true }); },
  far: (s) => { s.oval(15, 14.2, 1.7, 1.2, "i"); s.stroke([[14.5, 15.5], [14.5, 16.5]], "i4", { free: true }); s.stroke([[16.5, 15.5], [16.5, 16.5]], "i3", { free: true }); },
  arm: [[0.62, "r", { t: [5, 4, 2] }], [0.8, "w", { wide: 1, t: [5, 4, 2] }], [1, "k", { t: [5, 4, 2] }]],
  legs: [[0.44, "w", { t: [5, 4, 2] }], [0.56, "k", { wide: "both", t: [5, 4, 3] }], [0.86, "k", { t: [5, 4, 2] }], [1, "i", { t: [4, 3, 2] }]],
  behind: (s, sw) => { A.cloth(s, sw, { m: "r", hem: "i", lining: "w", top: 17.6, long: 26.4, wide: 3.8, x0: 5.6, x1: 9, torn: 0, hemRows: 1 }); s.tube([[0.4, 17.4], [3.4, 19.4]], 0.6, "i"); s.ring(3.6, 19.6, 1.5, 0.6, "i5"); },
});
