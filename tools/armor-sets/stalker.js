// tools/armor-sets/stalker.js -- Stalker, the Archer's first Hardmode rung (the PREY).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The stalker: a charcoal hunter's cap cocked forward, its peak jutting over the eyes, and a long red
// feather swept back (the mark); a scarf over the mouth; a charcoal jerkin studded with brass; a
// long knife slung across the back; tall boots.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ k: A.mat("16161E", "484854", "A0A0A8"), l: A.mat("341A16", "80482C", "CC8850"), r: A.mat("4C0814", "D0202C", "FF9068"), g: A.mat("5C3414", "D8A040", "FFF0A8"), i: A.mat("343C50", "98A4B4", "F4FAFA") });

module.exports = A.set({
  name: "Stalker", main: "4A4A52", accent: "D83A3A", hair: "hat",
  helmItem: "StalkerCap", bodyItem: "StalkerJerkin", legsItem: "StalkerLeggings",
  pal,
  helm: (s) => {
    s.leaf([9, 7], [-0.4, 0.6], 1.7, "r", 4); s.stroke([[8, 6.5], [1.5, 2]], "r2"); s.leaf([8, 7.4], [0, 4.8], 1, "r", 3);
    s.plate([[5, 7.8], [5.6, 4.6], [8.6, 3], [12.4, 3.6], [14.6, 6.8], [18.6, 8.8], [14.4, 8.8]], "k", { bevel: 1, face: ({ u }) => "k" + (u < 12 ? 4 : 3) });
    s.tube([[5, 7.2], [10, 6.6], [14.6, 7.6]], 0.6, "l"); s.dot(8.5, 6.5, "g5");
    s.plate([[6.4, 12.2], [14.8, 12.2], [14, 15.2], [6.4, 15.6]], "r", { face: 3, bevel: 0.8 });
  },
  torso: (s) => { s.fill("k", 3); s.chest("k", 3); s.dots("g5", [9.5, 14.5], [13.5, 14.5], [9.5, 16.5], [13.5, 16.5]); s.stroke([[11.5, 13.5], [11.5, 18.5]], "k1"); s.belt("l"); s.dot(11.5, 19.5, "g5"); },
  hang: (s) => { s.coat("k", 24.8, { a: 3, b: 3 }); s.plate([[9.4, 20], [11, 20], [10.6, 24.4], [9.2, 23.4]], "r", { face: 4, bevel: 0.5 }); },
  shoulder: (s) => { s.oval(5, 14.4, 2.8, 2.6, "l"); s.dots("g5", [3.5, 13.5], [5.5, 13.5], [4.5, 15.5], [6.5, 15.5]); },
  far: (s) => { s.oval(15, 14.8, 1.6, 1.5, "l"); s.dot(15.5, 14.5, "g4"); },
  arm: [[0.46, "k", { t: [4, 3, 2] }], [0.76, "l", { wide: 1 }], [1, "k", { t: [5, 3, 2] }]],
  legs: [[0.4, "k", { t: [4, 3, 2] }], [0.54, "l", { wide: "front", t: [5, 4, 2] }], [0.86, "l", { t: [4, 3, 2] }], [1, "k", { t: [4, 3, 2] }]],
  behind: (s, sw) => { const k = sw(0.6) * 0.3; s.plate([[0.2 + k, 25.4], [0.4 + k, 23.4], [6.4, 15], [8, 16]], "i", { face: 4, bevel: 0.6 }); s.plate([[5, 13.4], [8, 13], [3.4 + sw(1), 19.4], [2.4 + sw(1), 17.6]], "r", { face: 4, bevel: 0.6 }); },
});
