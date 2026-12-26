// tools/armor-sets/soulstone.js -- the Soulstone set (tier 1 soul-metal, early pre-Hardmode):
// "the metal answers to your Soul".
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The metal answers to your Soul: a closed knight's helm in moon-blue steel, a T of soul light for its
// visor, a shard of soul stone swept back as its crest and the four-colour crystal of the logo on the
// brow; a steel breastplate with a V of soul light over deep blue; soul stone growing out of both
// shoulders; a gold belt with a white crystal; a deep blue tabard; steel gauntlets, a bracer of light.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ s: A.mat("26304C", "6A7CA0", "E4ECF2"), k: A.mat("10142A", "20283F", "46546E"), g: A.mat("6A3A14", "D09A34", "FFEC9C"), c: A.mat("0C5478", "2CB8E0", "D8FCFF"), t: A.mat("1C1850", "443C9C", "8C84E4"), r: "FF5A5A", b: "5A8CFF", n: "4CDC74", y: "FFD23C", w: "FFFFFF" });

module.exports = A.set({
  name: "Soulstone",
  helmItem: "SoulstoneHelm", bodyItem: "SoulstoneChest", legsItem: "SoulstoneGreaves",
  pal,
  glow: "crbnyw", bare: "crbnyw",
  helm: (s) => {
    s.plate([[8, 5.4], [1.6, 0.6], [3.2, 4.4], [0.8, 4.6], [5.2, 9]], "c", { face: 3, bevel: 0.7 });
    s.oval(9.8, 9.4, 4.7, 5.2, "s");
    s.plate([[5.4, 10.4], [8.8, 10.4], [8.4, 14.8], [6, 14]], "s", { face: 2, bevel: 0.8 });
    s.plate([[9, 9], [14.8, 8.8], [14.6, 11], [13.2, 11.2], [13.2, 14.6], [11, 14.6], [11, 11.2], [9.2, 11.2]], "k", { face: 2, bevel: 0 });
    s.stroke([[10.5, 10.5], [13.5, 10.5]], "c4"); s.dot(12.5, 10.5, "w"); s.stroke([[12.5, 11.5], [12.5, 13.5]], "c3");
    s.plate([[8.4, 11.6], [11, 11.6], [11, 14.8], [9, 14.2]], "s", { face: 4, bevel: 0.8 });
    s.stroke([[7.5, 5.5], [7.5, 8.5]], "s5"); s.dot(11.5, 5.5, "r"); s.dot(12.5, 6.5, "y"); s.dot(11.5, 7.5, "n"); s.dot(10.5, 6.5, "b"); s.dot(11.5, 6.5, "w");
  },
  torso: (s) => { s.fill("k", 3); s.chest("s"); s.stroke([[9.5, 14.5], [11.5, 16.5], [13.5, 14.5]], "c4"); s.dot(11.5, 16.5, "w"); s.dot(11.5, 17.5, "c3"); s.belt("g"); },
  hang: (s) => { s.tabard("t", 25.6, 1.9); s.stroke([[11.5, 21.5], [11.5, 24]], "t5"); s.dot(11.5, 19.5, "w"); },
  shoulder: (s) => { s.plate([[3.4, 13.4], [1, 8.8], [3, 11], [3.6, 9.2], [5.8, 12.6]], "c", { face: 4, bevel: 0.6 }); s.oval(5, 14.6, 2.8, 2.5, "s"); s.tube([[2.4, 16.2], [5, 17], [7.6, 16.2]], 0.6, "g"); },
  far: (s) => { s.plate([[14.6, 14], [17.6, 10.6], [17.2, 14.4]], "c", { face: 3, bevel: 0.5 }); s.oval(15, 15, 1.6, 1.5, "s"); },
  arm: [[0.4, "k", { t: [5, 4, 3] }], [0.52, "c", { t: [5, 4, 3], wide: 1 }], [0.76, "s", { wide: 1 }], [1, "s", { t: [5, 4, 2] }]],
  legs: [[0.28, "t", { t: [4, 3, 2] }], [0.5, "g", { wide: "front", t: [5, 4, 2] }], [0.6, "c", { t: [5, 4, 3] }], [0.8, "s", { t: [5, 4, 2] }], [1, "s", { t: [4, 2, 1] }]],
});
