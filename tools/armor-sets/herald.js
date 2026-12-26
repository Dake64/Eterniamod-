// tools/armor-sets/herald.js -- the Herald, the Advanced Summoner's first rung.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The one who calls the legion: a royal-blue cap puffed like a chaperon over a gold band, a gold
// feather pinned to it; a parchment tabard with the gold seal of the summons over blue; gold-trimmed
// shoulders; legs wound in parchment; and on his back the legion's own banner, crimson and gold on
// a tall pole, that waves when he walks.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ b: A.mat("101C54", "3058C0", "88B8FC"), p: A.mat("6C5040", "DCC494", "FFF8DC"), g: A.mat("6C3810", "E8A830", "FFF4AC"), k: A.mat("181420", "3C2C34", "6C5048"), r: A.mat("5C0C1C", "C42C38", "FF8C74") });

module.exports = A.set({
  name: "Herald", main: "2E4A86", accent: "F0D060", hair: "hat",
  helmItem: "HeraldCap", bodyItem: "HeraldMantle", legsItem: "HeraldBoots",
  pal,
  helm: (s) => {
    s.plate([[13.4, 5.4], [12.8, 2.2], [9.6, 0.8], [6.4, 1.8], [5, 5], [5, 9], [6.2, 11], [7, 8]], "b", { bevel: 1.3, face: ({ u }) => "b" + (u < 7 ? 3 : 4) }); s.stroke([[10.5, 1.5], [7.5, 5.5]], "b2"); s.stroke([[7.5, 2.5], [6.5, 5.5]], "b5");
    s.tube([[4.6, 7.6], [9.6, 6.4], [14.6, 7.4]], 1, "g"); s.leaf([12.6, 6], [16.6, -0.4], 1.2, "g", 5); s.oval(12.6, 6.4, 1.1, 1.1, "r");
  },
  torso: (s) => { s.fill("b", 3); s.plate([[8, 13], [15, 13], [14.8, 20], [8.2, 20]], "p", { face: 4, bevel: 0.7 }); s.stroke([[8.5, 13.5], [14.5, 13.5]], "g4"); s.oval(11.6, 16.6, 1.7, 1.7, "g"); s.dot(11.5, 16.5, "r4"); s.belt("k"); s.dot(11.5, 19.5, "g5"); },
  hang: (s) => { s.tabard("p", 24.6, 3); s.stroke([[9.5, 23.5], [13.5, 23.5]], "g4"); },
  shoulder: (s) => { s.plate([[1.2, 15.6], [2.8, 12.2], [6.4, 11.6], [8.6, 14.2], [8, 16.6], [4.8, 17.4]], "b", { face: 4, bevel: 1 }); s.stroke([[1.5, 15.5], [4.5, 16.5], [7.5, 15.5]], "g5"); s.plate([[3.6, 13], [6, 13], [6, 15.4], [4.8, 14.8], [3.6, 15.4]], "p", { face: 5, bevel: 0 }); },
  far: (s) => { s.plate([[13.6, 12.8], [16.8, 13], [17.6, 16], [13.8, 16.6]], "b", { face: 3, bevel: 0.8 }); s.stroke([[14, 16], [17, 15.6]], "g4"); },
  arm: [[0.52, "b", { t: [5, 4, 2] }], [0.62, "g", { t: [5, 4, 2] }], [0.82, "p", { wide: 1, t: [5, 4, 2] }], [1, "k", { t: [5, 4, 2] }]],
  legs: [[0.34, "b", { t: [4, 3, 2] }], [0.44, "p", { t: [5, 4, 2] }], [0.56, "b", { t: [4, 3, 2] }], [0.66, "p", { t: [5, 4, 2] }], [0.82, "b", { t: [4, 3, 2] }], [1, "k", { t: [5, 4, 2] }]],
  behind: (s, sw, f) => { s.tube([[4.6, 1.4], [6, 26]], 0.6, "k"); s.spike([4.5, 1.6], [4.5, -1], 1, "g", 5); const w = (t) => sw(t) * 0.9; s.plate([[-0.4, 2.4], [4.4, 1.8], [4.8 + w(0.3), 8], [4.8 + w(0.6), 15], [2.4 + w(0.8), 12.8], [-0.4 + w(0.7), 15.6]], "r", { face: ({ u, v }) => "r" + ((Math.floor(v + u * 0.5 + f * 0.6) % 6) < 2 ? 3 : 4), bevel: 0.8 }); s.oval(2.4 + w(0.4), 7, 1.4, 1.6, "g"); s.stroke([[1.5, 3.5], [3.5, 3.5]], "g4"); },
});
