// tools/armor-sets/ritualist.js -- Ritualist, the Cursed Mage's pre-Hardmode rung (the Dark Ritual).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// A charcoal hood with a string of bone beads across the brow and one violet eye in its shadow, and a
// long veil fringed with bone that falls from it over the face; a violet sigil burning on the chest;
// a skull for a shoulder; candles lit along the back of the mantle; a skirt with a hem of bone.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ k: A.mat("121018", "3C3848", "84809C"), b: A.mat("5C4840", "D4BC98", "FFFAE8"), v: A.mat("6414B4", "B850FF", "F4D0FF"), x: A.mat("08060E", "1A1624", "322C44"), f: A.mat("F07818", "FFC848", "FFFFD8") });

module.exports = A.set({
  name: "Ritualist", main: "3A3440", accent: "B070F0",
  helmItem: "RitualistHood", bodyItem: "RitualistRobe", legsItem: "RitualistLeggings",
  pal,
  glow: "vf", bare: "vf",
  helm: (s) => {
    s.plate([[14.8, 8.4], [12.4, 4.4], [8.4, 2.6], [5, 5], [3.4, 9.4], [3.6, 14.6], [8, 16], [9, 9]], "k", { bevel: 1.2, face: ({ u }) => "k" + (u < 7 ? 3 : 4) }); s.stroke([[6.5, 5.5], [5.5, 12.5]], "k2");
    s.plate([[8.6, 8.4], [15, 8.2], [14.8, 12], [8.6, 12]], "x", { face: 1, bevel: 0 }); s.stroke([[11.5, 10.5], [13.5, 10.5]], "v3"); s.dot(12.5, 10.5, "v5");
    s.plate([[7.8, 11.8], [15.2, 11.8], [14.8, 18.4], [8.4, 18.4]], "k", { face: ({ u }) => "k" + (Math.floor(u) % 2 ? 4 : 2), bevel: 0 }); for (const u of [8.5, 10.5, 12.5, 14.5]) s.dot(u, 18.5, "b5");
    for (const u of [7.5, 9.5, 11.5, 13.5]) s.dot(u, 7.5, "b5"); for (const u of [8.5, 10.5, 12.5]) s.dot(u, 7.5, "b2");
  },
  torso: (s) => { s.fill("k", 3); s.ring(11.5, 16.4, 2.2, 0.6, "v4"); s.stroke([[11.5, 14.5], [11.5, 18.5]], "v5"); s.belt("b"); },
  hang: (s) => { s.stroke([[9.5, 20.5], [9.5, 23.5]], "b4", { free: true }); s.oval(9.6, 24, 1, 1, "b"); },
  shoulder: (s) => { s.plate([[1, 15.6], [3, 12.4], [7, 12], [8.6, 15.2], [7.6, 17.6], [2, 17.6]], "k", { face: 3, bevel: 0.9 }); s.oval(4.8, 13.6, 2.6, 2.3, "b"); s.plate([[4, 15], [6.8, 15], [6.4, 17], [4.4, 17]], "b", { face: 4, bevel: 0 }); s.dots("x1", [4.5, 13.5], [6.5, 13.5], [5.5, 15.5]); s.dot(6.5, 13.5, "v4"); s.dot(4.5, 13.5, "v4"); },
  far: (s) => { s.plate([[13.6, 13], [16.8, 13.4], [17.4, 16.6], [13.8, 17]], "k", { face: 3, bevel: 0.8 }); s.dots("b5", [14.5, 16.5], [16.5, 16.5]); },
  arm: [[0.54, "k", { t: [4, 3, 2] }], [0.78, "b", { wide: 1 }], [1, "x", { t: [5, 4, 2] }]],
  skirt: { cloth: "k", hem: ["b", 1], front: "v4", flare: 1.6, feet: "x", waist: "x" },
  behind: (s, sw, f) => { A.cloth(s, sw, { m: "k", hem: "b", top: 13, long: 25, wide: 3.4, x0: 5, hemRows: 1, torn: 1.2 }); [[1.4, 11], [3.8, 9.4]].forEach(([u, v], i) => { s.plate([[u - 0.9, v], [u + 1, v], [u + 1, 15], [u - 0.9, 15]], "b", { face: 4, bevel: 0.5 }); s.leaf([u, v], [u + (((f + i) % 3) - 1) * 0.5, v - 2.8], 0.8, "f", 4); }); },
});
