// tools/armor-sets/manaweave.js -- Manaweave, the Infinity Mage's first rung (the Mage perfected).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The wizard: a tall purple hat whose tip flops backwards with a star hanging from it, a gold band with
// a lit rune, a wide brim; a white beard of a collar; a purple robe with a gold clasp and a lilac line
// of runes down the front; and an open spell book carried on the back by its straps.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ p: A.mat("241050", "6834B0", "C08CF4"), l: A.mat("5C4C94", "B8A4EC", "F8F0FF"), g: A.mat("6C3C10", "E8AC34", "FFF4B0"), b: A.mat("6C5444", "E0CCA0", "FFFCEC"), y: A.mat("B47C10", "FFE45C", "FFFFDC") });

module.exports = A.set({
  name: "Manaweave", main: "4A3A8A", accent: "FFD070", hair: "hat",
  helmItem: "ManaweaveHat", bodyItem: "ManaweaveRobe", legsItem: "ManaweaveLeggings",
  pal,
  glow: "y", bare: "y",
  helm: (s) => {
    s.plate([[5, 8], [7, 3.6], [6.4, 1.8], [3.4, 1.4], [1.8, 3.4], [2.2, 0.4], [5.4, -0.8], [9.6, 0], [12.4, 4], [14.4, 8]], "p", { bevel: 1.1, face: ({ u }) => "p" + (u < 8.6 ? 4 : 3) });
    s.stroke([[10.5, 2.5], [9.5, 5.5]], "p2"); s.tube([[5.6, 6.4], [14, 6.4]], 0.9, "g"); s.dot(11.5, 6.5, "y5"); s.dot(10.5, 6.5, "y3"); s.dot(12.5, 6.5, "y3");
    s.plate([[-0.4, 9.6], [4.4, 7.2], [15, 7.2], [20.2, 9], [15, 9], [5, 9.2]], "p", { face: 4, bevel: 0.8 });
    s.dots("y4", [1.5, 3.5], [0.5, 4.5], [2.5, 4.5], [1.5, 5.5]); s.dot(1.5, 4.5, "y6");
  },
  torso: (s) => { s.fill("p", 3); s.plate([[7.4, 13], [15.6, 13], [13.6, 15.6], [11.6, 17.6], [9.4, 15.6]], "l", { face: 4, bevel: 0.8 }); s.oval(11.6, 15.2, 1.2, 1.2, "g"); s.dot(11.5, 15.5, "y5"); s.belt("g"); },
  hang: (s) => { s.plate([[7.8, 20], [10, 20], [9.6, 23.4], [7.8, 22.8]], "b", { face: 4, bevel: 0.7 }); s.stroke([[8.5, 21.5], [9.5, 21.5]], "b2"); },
  shoulder: (s) => { s.plate([[1.2, 16.4], [2.8, 12.4], [6.4, 11.8], [8.6, 14.6], [8, 17], [4.6, 16]], "p", { face: 4, bevel: 1 }); s.stroke([[1.5, 16.5], [4.5, 15.5], [7.5, 16.5]], "l5"); s.dot(4.5, 13.5, "g5"); },
  far: (s) => { s.plate([[13.6, 13], [16.6, 13], [17.6, 16.4], [13.8, 16]], "p", { face: 3, bevel: 0.8 }); s.stroke([[14, 16], [17, 16]], "l4"); },
  arm: [[0.56, "p", { t: [5, 4, 2] }], [0.68, "g", { t: [5, 4, 2] }], [0.84, "l", { wide: 1, t: [5, 4, 3] }], [1, "l", { t: [4, 3, 2] }]],
  skirt: { cloth: "p", hem: ["l", 1], front: (i) => (i % 2 ? "y4" : "l4"), flare: 1.8, feet: "g", waist: "g" },
  behind: (s, sw) => { const k = sw(0.6) * 0.3; s.plate([[-0.4 + k, 14.6], [2.6 + k, 13.4], [4.4, 14.6], [8, 13.4], [8.4, 22.4], [4.6, 23.6], [2.4 + k, 22.6], [-0.2 + k, 23.6]], "p", { face: 3, bevel: 0.6 }); s.plate([[0.6 + k, 14.6], [2.6 + k, 14], [4.4, 15.4], [4.4, 22.4], [2.6 + k, 21.4], [0.6 + k, 22.2]], "b", { face: 5, bevel: 0.6 }); for (const v of [16.5, 18.5, 20.5]) s.stroke([[1.5 + k, v], [3.5 + k, v]], "y3"); },
});
