// tools/armor-sets/aetherium.js -- the Aetherium set, tier 6 soul-metal, the top of the ore.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// A celestial crown and carapace over white gold: a sky-blue closed helm under a crown of three
// white-gold points, a white wing at each temple, a visor of white light; a sky cuirass with a
// four-pointed star; and what the metal was always going to grow: a pair of folded wings.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ s: A.mat("1C3C7C", "4C9CE0", "D4F4FF"), g: A.mat("7C5830", "E8C878", "FFFCDC"), w: A.mat("6C84C0", "D4E4FA", "FFFFFF"), W: "FFFFFF", n: A.mat("141C48", "2C4490", "6C94DC") });

module.exports = A.set({
  name: "Aetherium", main: "4A8AC8", accent: "F0F4FF",
  helmItem: "AetheriumHelm", bodyItem: "AetheriumChest", legsItem: "AetheriumGreaves",
  pal,
  glow: "wW", bare: "W",
  helm: (s) => {
    for (const [u, v, w] of [[6.6, 1.6, 1], [9.8, -0.4, 1.2], [13, 1.8, 1]]) s.plate([[u - w, 6.4], [u, v], [u + w, 6.4]], "g", { face: 5, bevel: 0.5 });
    s.oval(9.8, 9.6, 4.6, 5.2, "s");
    s.tube([[5, 6.8], [9.8, 5.6], [14.6, 6.8]], 0.8, "g"); s.dot(10.5, 5.5, "W");
    s.plate([[8.8, 9], [15, 8.8], [14.8, 11.4], [9.2, 11.6]], "n", { face: 1, bevel: 0 }); s.stroke([[10.5, 10.5], [14, 10.5]], "W"); s.dot(9.5, 10.5, "w3");
    s.plate([[9.4, 11.8], [14.4, 11.6], [12.8, 15.2], [10.6, 15]], "g", { face: 4, bevel: 0.7 }); s.stroke([[11.5, 12.5], [11.5, 14]], "g2");
    s.plate([[8.4, 10.4], [1.2, 3], [2.6, 6.6], [1, 7], [3.2, 9.4], [2, 10.2], [7.6, 13]], "w", { face: 4, bevel: 0.7 });
  },
  torso: (s) => { s.fill("n", 3); s.chest("s"); s.stroke([[11.5, 13.5], [11.5, 18]], "g5"); s.stroke([[9.5, 15.5], [13.5, 15.5]], "g5"); s.dot(11.5, 15.5, "W"); s.belt("g"); },
  hang: (s) => { s.tassets("s", 24.6); s.stroke([[7.5, 23.5], [9.5, 23.5]], "g4"); s.stroke([[12.5, 23.5], [13.5, 23.5]], "g4"); },
  shoulder: (s) => { s.oval(5, 14.2, 3, 2.8, "s"); s.tube([[2, 15.8], [5, 17], [8, 15.6]], 0.6, "g"); s.dots("g5", [4.5, 12.5], [5.5, 13.5], [4.5, 14.5], [3.5, 13.5]); s.dot(4.5, 13.5, "W"); },
  far: (s) => { s.oval(15.2, 14.8, 1.9, 1.7, "s"); s.stroke([[14, 16], [17, 15.6]], "g4"); },
  arm: [[0.42, "n", { t: [5, 4, 2] }], [0.52, "g", { t: [5, 4, 3], wide: 1 }], [0.78, "s", { wide: 1 }], [1, "g", { t: [5, 4, 2] }]],
  legs: [[0.3, "n", { t: [5, 4, 2] }], [0.52, "g", { wide: "front", t: [5, 4, 2] }], [0.82, "s", { t: [5, 4, 2] }], [1, "g", { t: [4, 3, 2] }]],
  behind: (s, sw) => { [[27, 3.4], [25.4, 1.6], [22.6, 0.4], [19.4, -0.2]].forEach(([v, u], i) => s.leaf([7, 13 + i * 0.4], [u + sw((4 - i) / 4) * 0.8, v], 1.9, "w", i % 2 ? 3 : 4)); s.leaf([7.4, 14.4], [0.2, 9.4], 2.2, "w", 5); },
});
