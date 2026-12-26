// tools/armor-sets/ascendant.js -- the Ascendant, the Advanced Summoner's definitive rung.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The one who rose: an ivory cap under a gold band with a sun on it, crowned with rays of light that
// fan out from the band; an ivory robe under a gold collar, a gold sun at the heart; ivory shoulders
// with a ray above each; gold cuffs; and from the back, two wings that are only light, thin at the
// root and bright at the tip.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ i: A.mat("6C6078", "E0D4C4", "FFFFFA"), g: A.mat("6C3810", "ECAC34", "FFF6B4"), h: A.mat("D89C28", "FFE478", "FFFFF0"), k: A.mat("3C2C44", "8C7488", "C8B0B4") });

module.exports = A.set({
  name: "Ascendant", main: "E8E0D0", accent: "FFE890", hair: "hat",
  helmItem: "AscendantCrown", bodyItem: "AscendantRobe", legsItem: "AscendantLeggings",
  pal,
  glow: "h", bare: "h",
  helm: (s) => {
    for (const [a, b, w] of [[1.6, 4.8, 0.8], [3.6, 1.2, 0.9], [7, -0.8, 1], [10.8, -1, 1], [14.4, 0.8, 0.9], [17, 3.8, 0.7]]) s.spike([9.6 + (a - 9.6) * 0.42, 6.6], [a, b], w, "h", 4);
    s.oval(9.6, 7, 4.9, 3.2, "i"); s.tube([[4.6, 7.6], [9.6, 6.6], [14.8, 7.6]], 0.9, "g"); s.oval(12.4, 6.6, 1.5, 1.5, "g"); s.dot(12.5, 6.5, "h6"); s.plate([[4.2, 8], [6.6, 8.4], [6.4, 13], [4.8, 14.6], [3.8, 12]], "i", { face: 3, bevel: 0.7 });
  },
  torso: (s) => { s.fill("i", 4); s.plate([[6.4, 12.8], [16, 12.8], [14.4, 15], [11.6, 16], [8.6, 15]], "g", { face: 4, bevel: 0.7 }); s.oval(11.6, 17, 1.6, 1.6, "g"); s.dot(11.5, 16.5, "h6"); s.dots("h3", [9.5, 16.5], [13.5, 16.5], [11.5, 18.5]); s.belt("g"); },
  shoulder: (s) => { s.spike([3.6, 12.8], [0.6, 8], 1, "h", 4); s.spike([5.4, 12], [4.4, 7], 0.9, "h", 5); s.plate([[0.8, 15.6], [2.4, 12.4], [5.6, 11.6], [8.8, 13.8], [8.4, 16.2], [4.8, 17.4]], "i", { face: 4, bevel: 1 }); s.tube([[1.4, 15.8], [4.8, 17], [8.2, 15.8]], 0.55, "g"); s.dot(4.5, 13.5, "g5"); },
  far: (s) => { s.spike([15.4, 13.2], [18.4, 8.8], 0.9, "h", 3); s.plate([[13.6, 12.6], [17, 13], [17.6, 16], [13.8, 16.6]], "i", { face: 3, bevel: 0.8 }); s.stroke([[14, 16], [17, 15.6]], "g4"); },
  arm: [[0.54, "i", { t: [5, 4, 2] }], [0.78, "g", { wide: 1 }], [1, "i", { t: [4, 3, 2] }]],
  skirt: { cloth: "i", hem: ["g", 1], front: "g4", flare: 2, feet: "g", waist: "g" },
  behind: (s, sw) => { A.cloth(s, sw, { m: "i", hem: "g", top: 15, long: 26.6, wide: 3.4, x0: 5.4, hemRows: 1 }); [[0.4, 9.4], [-0.4, 12.6], [0, 16], [1.2, 19]].forEach(([u, v], i) => s.leaf([7, 14 + i * 0.6], [u + sw((i + 2) / 5), v - sw(0.6) * 0.6], 1.3, "h", i % 2 ? 3 : 4)); },
});
