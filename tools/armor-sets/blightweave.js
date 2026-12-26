// tools/armor-sets/blightweave.js -- Blightweave, the Cursed Mage's second Hardmode rung.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// Sick cloth and rotten linen: a ragged moss hood with a great red mushroom grown out of its top
// like a hat, spores glowing in the weave; a robe patched in linen; mushrooms on the shoulder too; a skirt
// that has rotted at the hem; and on the back a great toadstool that breathes spores.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ e: A.mat("14281C", "4C7C34", "A8CC5C"), n: A.mat("4C4430", "ACA074", "ECE4B4"), r: A.mat("5C0C1C", "D03830", "FF9C70"), w: A.mat("6C5C50", "E4D8B8", "FFFFF0"), s: A.mat("5CA810", "C8FF48", "FCFFD0"), k: A.mat("0C140E", "243820", "446034") });
const cap = (s, u, v, r) => { s.tube([[u, v + r * 0.3], [u, v + r * 1.5]], r * 0.4, "w"); s.lay((x, y) => { const du = (x - u) / r, dv = (y - v) / (r * 0.85); if (dv > 0.34 || du * du + dv * dv > 1) return ""; return "r" + (du + dv < -0.7 ? 5 : du + dv < 0.1 ? 4 : 3); }); s.dot(u - r * 0.3, v - r * 0.3, "w5"); if (r > 1.8) { s.dot(u + r * 0.45, v - r * 0.1, "w4"); s.dot(u - r * 0.7, v + 0.1, "w4"); } };

module.exports = A.set({
  name: "Blightweave", main: "4A6A28", accent: "C8FF60",
  helmItem: "BlightweaveHood", bodyItem: "BlightweaveRobe", legsItem: "BlightweaveLeggings",
  pal,
  glow: "s", bare: "s",
  helm: (s) => {
    s.plate([[14.8, 8.4], [12.6, 4.8], [8.4, 3.4], [5, 5.4], [3.6, 9.6], [3.2, 14], [4.8, 13.4], [5.6, 16.2], [7.4, 14.6], [9, 16.4], [11, 15], [14.2, 15.6], [15, 11]], "e", { bevel: 1.2, face: ({ u }) => "e" + (u < 7 ? 3 : 4) });
    s.plate([[8.6, 8.6], [15.2, 8.4], [15, 13.4], [9, 13.4]], "k", { face: 1, bevel: 0 }); s.stroke([[11.5, 10.5], [13.5, 10.5]], "s3"); s.dot(12.5, 10.5, "s6");
    s.plate([[5, 9.4], [7.4, 9], [7.6, 12.4], [5.4, 12.6]], "n", { face: 4, bevel: 0.6 }); s.dots("s4", [10.5, 6.5], [6.5, 7.5]);
    s.plate([[-0.2, 6.6], [1.6, 3], [5, 0.6], [9.6, -0.6], [14, 0.6], [17.2, 3.4], [18.4, 6.8], [9, 7.6]], "r", { bevel: 1.2, face: ({ u, v }) => "r" + (v > 5 ? 3 : 4) }); s.tube([[1.6, 7.4], [9, 8.2], [16.6, 7.4]], 0.6, "w");
    s.oval(5.4, 3.6, 1.5, 1.2, "w"); s.oval(10.6, 2.2, 1.7, 1.2, "w"); s.oval(14.4, 4.6, 1.2, 1, "w"); s.dot(8.5, 5.5, "w4"); s.dot(2.5, 5.5, "w4");
  },
  torso: (s) => { s.fill("e", 3); s.plate([[8, 14], [11.6, 13.6], [11.4, 17.4], [8.4, 17.8]], "n", { face: 4, bevel: 0.6 }); s.stroke([[8.5, 14.5], [10.5, 16.5]], "n2"); s.dots("s4", [13.5, 15.5], [12.5, 18.5], [14.5, 17.5]); s.belt("n"); },
  hang: (s) => { s.lay((u, v) => (u > 7.4 && u < 14.4 && v > 20 && v < 22 + [1, 2.6, 0.4, 3, 1.4, 2.2, 0.6][Math.floor(u) - 7] ? "n" + (Math.floor(u) % 2 ? 4 : 3) : "")); },
  shoulder: (s) => { s.plate([[1, 16.4], [2.6, 12.8], [7, 12.4], [8.6, 15], [7.6, 17.4], [6, 16.2], [4.4, 18], [3, 16.4]], "n", { face: 4, bevel: 0.9 }); cap(s, 3.2, 11.6, 1.7); cap(s, 6, 12.2, 1.3); s.dot(5.5, 15.5, "s4"); },
  far: (s) => { s.plate([[13.6, 13], [16.8, 13.4], [17.2, 17], [15.4, 16], [13.8, 17.4]], "n", { face: 3, bevel: 0.8 }); cap(s, 16, 12.2, 1.2); },
  arm: [[0.52, "e", { t: [5, 4, 2] }], [0.8, "n", { wide: 1, t: [5, 4, 2] }], [1, "k", { t: [5, 4, 2] }]],
  skirt: { cloth: "e", front: (i) => (i % 2 ? "n4" : "s4"), flare: 1.8, feet: "k", waist: "n", cut: (x, f) => ((x + (f > 5 ? 1 : 0)) >> 1) % 3 === 1 },
  behind: (s, sw, f) => { A.cloth(s, sw, { m: "e", top: 14, long: 25.4, wide: 3.4, x0: 5, torn: 3 }); cap(s, 2.6, 19.4, 2.8); s.dots("s4", [0.5 + (f % 2), 14.5 - (f % 4)], [3.5, 11.5 - (f % 3)]); },
});
