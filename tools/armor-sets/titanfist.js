// tools/armor-sets/titanfist.js -- Titanfist, the Fighter's definitive rung (Beetle Husk + Nullsteel).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The titan: a violet steel helm with a brow like a cliff, and out of its crown a mane of golden fire,
// the Gates burning in whoever opened them all; the jaw behind a gold guard, the same fire looking out of the eyes; a chest
// of violet slabs over a champion's belt; shoulders like boulders; golden fists; a violet war sash.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ v: A.mat("20163C", "5C4890", "B4A0E4"), g: A.mat("6A3410", "F0AC2C", "FFF4B0"), f: A.mat("C4480C", "FF9C20", "FFF0A0"), k: A.mat("120E20", "2A2240", "4A3E68"), r: A.mat("3C0C30", "94245C", "E8648C"), W: "FFF8D8" });

module.exports = A.set({
  name: "Titanfist", main: "4A4060", accent: "FFD060",
  helmItem: "TitanfistHelm", bodyItem: "TitanfistChest", legsItem: "TitanfistGreaves",
  pal,
  glow: "fW", bare: "fW",
  helm: (s) => {
    s.tufts([[[13, 6], [16, 1.6]], [[11.4, 6], [12.8, -0.6]], [[9.6, 6], [9, -1]], [[8, 6.6], [4.8, -0.4]], [[6.8, 7.6], [1.6, 2]], [[6.4, 9], [0.8, 6.2]]], "f", 1.6, 4);
    s.tufts([[[10.4, 6], [10.6, 2.4]], [[8.4, 6.6], [6.4, 2.8]]], "f", 0.8, 5);
    s.oval(9.8, 9.8, 4.8, 4.8, "v"); s.plate([[8.6, 9], [15.4, 9], [15.2, 12.4], [8.6, 12.4]], "k", { face: 1, bevel: 0 }); s.stroke([[10.5, 10.5], [13.5, 10.5]], "f4"); s.dot(12.5, 10.5, "W"); s.dot(9.5, 10.5, "f2");
    s.plate([[5.6, 6], [15.4, 5.8], [16.2, 8.8], [5.4, 9.2]], "v", { face: 4, bevel: 1 });
    s.plate([[8.6, 11.8], [14.8, 11.8], [14.2, 14.8], [9.6, 15]], "g", { face: 4, bevel: 0.8 }); s.stroke([[11.5, 12.5], [11.5, 14]], "g2"); s.stroke([[13.5, 12.5], [13.5, 13.5]], "g2");
    s.dot(12.5, 7.5, "W"); s.dots("g5", [11.5, 7.5], [13.5, 7.5]);
  },
  torso: (s) => { s.fill("k", 3); s.plate([[7, 13], [11.6, 13], [11.4, 17], [8, 17]], "v", { face: 3, bevel: 1 }); s.plate([[11.8, 13], [15.6, 13], [15, 17], [12, 17]], "v", { face: 4, bevel: 1 }); s.plate([[5, 17.6], [16, 17.6], [16, 20.8], [5, 20.8]], "g", { face: 4, bevel: 0.8 }); s.oval(11.6, 19.2, 1.4, 1.4, "g"); s.dot(11.5, 19.5, "W"); },
  hang: (s) => { s.tassets("v", 24.2); s.dots("g4", [8.5, 23.5], [12.5, 23.5]); },
  shoulder: (s) => { s.oval(4.6, 13.8, 4, 3.6, "v"); s.stroke([[3.5, 11.5], [2.5, 13.5]], "v5"); s.tube([[0.8, 15.6], [4.6, 17.4], [8.4, 15.6]], 0.8, "g"); s.dots("g5", [4.5, 12.5]); },
  far: (s) => { s.oval(15.6, 14.4, 2.4, 2.2, "v"); s.stroke([[14.5, 16], [17.5, 15.8]], "g4"); },
  arm: [[0.4, "v", { t: [4, 3, 2] }], [1, "g", { wide: 1, t: [5, 4, 2] }]],
  legs: [[0.3, "k", { t: [5, 4, 2] }], [0.54, "g", { wide: "front", t: [5, 4, 2] }], [0.84, "v", { t: [5, 4, 2], wide: "both" }], [1, "g", { t: [4, 3, 2] }]],
  behind: (s, sw) => A.cloth(s, sw, { m: "r", hem: "g", top: 17.4, long: 27, wide: 4.4, x0: 6, x1: 9, torn: 1.6 }),
});
