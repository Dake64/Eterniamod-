// tools/armor-sets/everflow.js -- Everflow, the Infinity Mage's second rung.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// A perpetual current: a silver diadem with a drop of water on the brow, and from it a ribbon of living
// water that runs round the head and down the back; a teal mantle over pale linen, closed by a drop;
// the wave turns once round each wrist and once round the hem, and never stops falling behind.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ t: A.mat("0C3C4C", "289098", "94E8D8"), n: A.mat("6C6C6C", "D8D8C4", "FFFFF8"), i: A.mat("4C5C74", "B4C8D8", "FFFFFF"), c: A.mat("1474C0", "48D4FF", "ECFFFF"), W: "FFFFFF" });

module.exports = A.set({
  name: "Everflow", main: "2E7A8A", accent: "A8F0FF", hair: "full",
  helmItem: "EverflowCrown", bodyItem: "EverflowRobe", legsItem: "EverflowLeggings",
  pal,
  glow: "cW", bare: "cW",
  helm: (s) => {
    s.tube([[4.4, 8.4], [9.6, 6.8], [15, 8.2]], 0.7, "i"); s.plate([[11.6, 8.6], [13, 4.2], [14.4, 8.6], [13, 9.8]], "c", { face: 4, bevel: 0.6 }); s.dot(12.5, 7.5, "W");
    s.tube([[5, 8], [2.6, 7], [2.2, 4], [4.6, 2.4], [7, 3.6]], [[0, 0.9], [6, 0.9], [11, 0.4]], "c"); s.dots("W", [2.5, 4.5], [4.5, 2.5]);
  },
  torso: (s) => { s.fill("n", 4); s.stroke([[7.5, 17.5], [9.5, 16.5], [11.5, 17.5], [13.5, 16.5]], "c3"); s.plate([[6.4, 12.8], [16, 12.8], [14.6, 15.4], [11.6, 16.6], [8, 15.6]], "t", { face: 4, bevel: 0.9 }); s.oval(11.6, 15.4, 1.1, 1.3, "c"); s.dot(11.5, 14.5, "W"); s.belt("i"); },
  shoulder: (s) => { s.plate([[1.2, 14], [3.6, 11.6], [7, 12], [8.6, 14.6], [7.4, 17], [5.6, 16.2], [3.8, 17.8], [1.8, 17]], "t", { face: 4, bevel: 1 }); s.stroke([[2.5, 14.5], [4.5, 13.5], [6.5, 14.5]], "c4"); },
  far: (s) => { s.plate([[13.8, 13], [16.6, 13.2], [17.4, 16.4], [13.8, 16.6]], "t", { face: 3, bevel: 0.8 }); },
  arm: [[0.5, "n", { t: [5, 4, 3] }], [0.6, "t", { t: [5, 4, 2], wide: 1 }], [0.72, "c", { t: [5, 4, 3], wide: 1 }], [1, "n", { t: [5, 4, 2] }]],
  skirt: { cloth: "n", hem: ["c", 1], front: (i) => (i % 3 === 0 ? "W" : "c3"), flare: 1.8, feet: "t", waist: "t" },
  behind: (s, sw, f) => { const path = [[7, 9.4], [3.4, 11.4], [2.4 + sw(0.4), 15.4], [4.4 + sw(0.6), 19.4], [1.8 + sw(0.9), 23.4], [3 + sw(1), 27.4]]; s.tube(path, [[0, 0.8], [6, 1.7], [16, 1.6], [22, 0.9]], ({ t: q, tone, d }) => "c" + ((Math.floor(q * 0.7 - f * 0.5 + 40) % 3) === 0 ? 5 : Math.max(2, tone - 1))); s.dots("c4", [0.5, 20.5 + (f % 3)], [5.5, 23.5 + (f % 2)]); },
});
