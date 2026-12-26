// tools/armor-sets/coilwright.js -- the Coilwright, the Energy Gunner's first rung (the CYCLE).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The tinkerer: a leather cap with great copper goggles pushed up on the brow, their glass lit cyan,
// the face bare; a leather apron with a copper-framed cell at the chest; a copper coil wound on the
// shoulder; and on the back the machine he built himself: a tall coil with a ball of blue sparks on top.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ l: A.mat("301C1C", "845438", "D09C68"), c: A.mat("582010", "D07838", "FFD490"), e: A.mat("0C5C80", "3CD4F0", "ECFFFF"), k: A.mat("181620", "3C3844", "74707C"), W: "FFFFFF" });

module.exports = A.set({
  name: "Coilwright", main: "6A4A30", accent: "48D8F0", hair: "hat",
  helmItem: "CoilwrightGoggles", bodyItem: "CoilwrightHarness", legsItem: "CoilwrightBoots",
  pal,
  glow: "eW", bare: "eW",
  helm: (s) => {
    s.oval(9.6, 8, 4.8, 4.6, "l"); s.cut([[7.6, 9.4], [16, 9.4], [16, 13], [7.6, 13]]); s.stroke([[9.5, 3.5], [9.5, 5.5]], "l2");
    s.plate([[4.2, 8], [7.4, 8], [7.2, 13.4], [5.4, 15.4], [4, 13]], "l", { face: 4, bevel: 0.9 });
    s.tube([[4.8, 7.4], [15, 7.4]], 0.7, "k"); s.oval(9, 6.8, 2.3, 2.3, "c"); s.oval(9, 6.8, 1.2, 1.2, "e"); s.oval(13.4, 6.8, 2.1, 2.3, "c"); s.oval(13.4, 6.8, 1.1, 1.2, "e"); s.dots("W", [8.5, 6.5], [13.5, 6.5]);
  },
  torso: (s) => { s.fill("l", 3); s.plate([[7.8, 13.4], [15, 13.4], [14.6, 20], [8, 20]], "l", { face: 4, bevel: 0.9 }); s.plate([[9.4, 14], [13.8, 14], [13.8, 18], [9.4, 18]], "c", { face: 3, bevel: 0.8 }); s.oval(11.5, 16, 1.3, 1.3, "e"); s.dot(11.5, 15.5, "W"); s.belt("c", 19.8); },
  hang: (s) => { s.plate([[8.2, 20.4], [14.4, 20.4], [14, 24.6], [8.6, 24.6]], "l", { face: 4, bevel: 0.8 }); s.dots("k3", [9.5, 22.5], [12.5, 22.5]); s.dots("c5", [9.5, 23.5], [13, 23.5]); },
  shoulder: (s) => { for (const [v, r] of [[16.8, 2.3], [15, 2.8], [13.2, 2.4]]) s.tube([[5.4 - r, v], [5.4 + r, v - 0.6]], 0.8, "c"); },
  far: (s) => { for (const v of [16, 14.4, 12.8]) s.tube([[13.8, v], [17, v - 0.6]], 0.7, "c"); },
  arm: [[0.46, "k", { t: [5, 4, 2] }], [0.74, "c", { wide: 1 }], [1, "l", { t: [5, 4, 2] }]],
  legs: [[0.4, "k", { t: [5, 4, 2] }], [0.54, "c", { wide: "front", t: [5, 4, 2] }], [0.86, "l", { t: [5, 4, 2] }], [1, "c", { t: [4, 3, 2] }]],
  behind: (s, sw, f) => { s.plate([[2, 14], [8, 14], [8, 23], [2, 23]], "k", { face: 4, bevel: 0.8 }); s.dots("c5", [3.5, 21.5], [3.5, 15.5]); for (const v of [14, 12.2, 10.4, 8.6]) s.tube([[0.8, v], [3.6, v - 0.5]], 0.8, "c"); s.tube([[2.2, 8], [2.2, 5.6]], 0.6, "k"); s.oval(2.2, 4.6, 1.7, 1.7, "e"); s.dot(1.5, 3.5, "W"); const z = f % 3; s.stroke([[1.5, 2.5], [z === 1 ? 2.5 : 0.5, 1.5], [z === 2 ? 0.5 : 1.5, 0.5]], "e5", { free: true }); s.stroke([[3.5, 3.5], [4.5, z ? 2.5 : 1.5]], "e4", { free: true }); s.stroke([[2.5, 18.5], [2.5, 19.5]], "e4"); },
});
