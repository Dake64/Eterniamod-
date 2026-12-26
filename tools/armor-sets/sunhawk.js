// tools/armor-sets/sunhawk.js -- Sunhawk, the Archer's definitive rung (the HAWK'S EYE).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The hawk itself: a hawk's head worn whole, cream feathers over a bronze skull-plate, one fierce eye of
// light under a bronze brow and a great hooked beak of gold that comes down in front of the face; a
// crest of feathers thrown back; a bronze cuirass with a sun; feathers fanned out from both shoulders;
// gold talons on hands and feet; and the wings, folded, down to the knee.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ z: A.mat("4A1C1C", "B0602C", "F4B468"), g: A.mat("7A3410", "EE9C28", "FFF0A0"), f: A.mat("8C6454", "E4CCA0", "FFFFF0"), k: A.mat("2A0C14", "4A1C1C", "8A4028"), E: "FFFBC0" });

module.exports = A.set({
  name: "Sunhawk", main: "A86A2E", accent: "FFB040",
  helmItem: "SunhawkHelm", bodyItem: "SunhawkCuirass", legsItem: "SunhawkGreaves",
  pal,
  glow: "E", bare: "E",
  helm: (s) => {
    s.tufts([[[10, 5], [7.4, -0.6]], [[8, 5.4], [3.4, 0]], [[6.6, 6.6], [0.6, 2.8]], [[6, 8.6], [0, 7]], [[5.6, 11], [0.8, 11.6]], [[6, 13], [2.6, 15.6]]], "f", 1.8, 4); s.dots("z3", [7.5, 1.5], [4.5, 2.5], [2.5, 4.5], [2.5, 7.5], [2.5, 11.5]);
    s.plate([[8.6, 10], [14.6, 10], [14, 15.4], [9, 15.4]], "k", { face: 2, bevel: 0.6 });
    s.plate([[5, 15.6], [4.4, 9], [6.6, 4.8], [10, 3], [13.4, 4], [14.8, 7], [13.6, 9.8], [9.4, 10.6], [8.8, 15.6]], "f", { bevel: 1.2, face: ({ u }) => "f" + (u < 7 ? 3 : 4) }); s.dots("z4", [6.5, 9.5], [7.5, 12.5], [6.5, 13.5], [8.5, 9.5]);
    s.plate([[7.6, 5.6], [10, 4.4], [14.4, 5.4], [15, 6.8], [10.6, 6.6]], "z", { face: 4, bevel: 0.6 });
    s.plate([[10.4, 6.8], [13.2, 6.8], [12.8, 8.8], [10.8, 8.8]], "k", { face: 1, bevel: 0 }); s.dot(12.5, 7.5, "E"); s.dot(11.5, 7.5, "g4");
    s.plate([[13.6, 6], [16.6, 6.4], [19, 8.8], [19.4, 12], [18, 15], [16.8, 12], [14.8, 10.6], [13.2, 10]], "g", { bevel: 0.9, face: ({ v }) => "g" + (v < 9 ? 5 : 4) }); s.stroke([[14.5, 9.5], [16.5, 10.5]], "g2"); s.dot(15.5, 7.5, "k1");
  },
  torso: (s) => { s.fill("k", 3); s.chest("z"); s.oval(11.5, 15.8, 1.6, 1.6, "g"); s.dot(11.5, 15.5, "E"); s.dots("g4", [8.5, 14.5], [9.5, 16.5], [14, 14.5], [13.5, 17.5]); s.belt("g"); },
  hang: (s) => { s.tassets("z", 24.2); s.dots("g5", [8.5, 23.5], [12.5, 23.5]); },
  shoulder: (s) => { s.tufts([[[4, 13], [0.6, 9]], [[3.6, 14], [-0.2, 12.4]], [[3.8, 15.2], [0.2, 16]], [[4.8, 15.6], [2.4, 18.6]]], "f", 1.3, 4); s.oval(5.6, 14.2, 2.6, 2.6, "g"); s.dot(5.5, 13.5, "g6"); },
  far: (s) => { s.tufts([[[15, 13.6], [18.6, 10.6]], [[15.2, 14.6], [19, 14]], [[15, 15.6], [17.8, 17.4]]], "f", 1.1, 3); s.oval(14.8, 14.8, 1.4, 1.5, "g"); },
  arm: [[0.44, "z", { t: [4, 3, 2] }], [0.54, "f", { t: [5, 4, 3], wide: 1 }], [0.78, "g", { wide: 1 }], [1, "g", { t: [5, 4, 2] }]],
  legs: [[0.32, "z", { t: [4, 3, 2] }], [0.54, "f", { wide: "both", t: [5, 4, 2] }], [0.8, "z", { t: [5, 3, 2] }], [1, "g", { t: [5, 4, 2] }]],
  behind: (s, sw) => { [[4.4, 26.4], [2.4, 25.6], [0.8, 23.4], [0, 20.4]].forEach(([u, v], i) => s.leaf([7, 13.4], [u + sw((4 - i) / 4), v], 2, i % 2 ? "f" : "z", i % 2 ? 4 : 3)); [[3.6, 22], [1.6, 20.4], [0.4, 17.4]].forEach(([u, v]) => s.leaf([7, 12.8], [u + sw(0.5), v], 1.8, "f", 4)); s.dots("g5", [4.5 + sw(1), 25.5]); },
});
