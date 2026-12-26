// tools/armor-sets/ruinsworn.js -- Ruinsworn, the Cursed Mage's definitive rung.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// A black-crimson cowl the horns have grown through: two bone horns breaking out of it, the face lost
// in shadow with one violet eye; a robe held shut by a hand of bone, a violet rune down the front; more
// horn growing out of the shoulders; and from the back, the wings of what is coming, still only bone.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ r: A.mat("200612", "6C1430", "C44864"), b: A.mat("503C40", "CCB494", "FFF6DC"), v: A.mat("6414B4", "B850FF", "F4D0FF"), k: A.mat("08040A", "200C1A", "48203A") });

module.exports = A.set({
  name: "Ruinsworn", main: "3A1020", accent: "B060FF",
  helmItem: "RuinswornHood", bodyItem: "RuinswornRobe", legsItem: "RuinswornLeggings",
  pal,
  glow: "v", bare: "v",
  helm: (s) => {
    s.horn([[12.4, 6], [15.6, 4.4], [17.4, 1.8], [16.6, -0.8]], 1.2, "b", {});
    s.plate([[15, 8.4], [12.6, 4.6], [8.4, 3], [5, 5], [3.6, 9.4], [3.4, 14.6], [6, 16.4], [9, 16.6], [13.4, 15.8], [15, 12]], "r", { bevel: 1.2, face: ({ u }) => "r" + (u < 7 ? 3 : 4) }); s.stroke([[6.5, 5.5], [5.5, 13.5]], "r2");
    s.plate([[8.6, 8.4], [15.4, 8.2], [15, 13.8], [9.4, 14.2]], "k", { face: 1, bevel: 0 }); s.stroke([[11.5, 10.5], [13.5, 10.5]], "v4"); s.dot(12.5, 10.5, "v6"); s.dot(10.5, 10.5, "v2");
    s.horn([[8.4, 5.8], [5, 4.8], [2.2, 2.2], [2.6, -0.8]], 1.5, "b"); s.dots("b2", [5.5, 4.5], [3.5, 3.5]);
  },
  torso: (s) => { s.fill("r", 3); s.stroke([[11.5, 13.5], [11.5, 19]], "v3"); s.dots("v5", [11.5, 15.5], [11.5, 18.5]); for (const [u, v] of [[8.5, 14.5], [8.5, 16.5]]) s.stroke([[u, v], [u + 2, v]], "b4"); for (const [u, v] of [[12.5, 14.5], [12.5, 16.5]]) s.stroke([[u, v], [u + 2, v]], "b5"); s.belt("b", 19.8); },
  shoulder: (s) => { s.spike([3, 13.6], [-0.2, 9.4], 1.2, "b"); s.spike([5.6, 12.6], [4.8, 7.4], 1.1, "b", 5); s.plate([[1, 16.6], [2.4, 13], [6.8, 12.2], [8.6, 15], [7.6, 17.6], [5.4, 16.6], [3.6, 18.2]], "r", { face: 4, bevel: 1 }); s.stroke([[4.5, 14.5], [4.5, 15.5]], "v4"); },
  far: (s) => { s.spike([15.2, 13.8], [18.8, 9.4], 1, "b", 3); s.plate([[13.6, 13], [16.8, 13.4], [17.2, 17], [13.8, 16.8]], "r", { face: 3, bevel: 0.8 }); },
  arm: [[0.54, "r", { t: [5, 4, 2] }], [0.78, "b", { wide: 1 }], [1, "k", { t: [5, 4, 3] }]],
  skirt: { cloth: "r", front: "v3", flare: 1.8, feet: "b", waist: "b", hem: ["k", 1], cut: (x, f) => ((x + (f > 5 ? 1 : 0)) >> 1) % 4 === 1 },
  behind: (s, sw) => { A.cloth(s, sw, { m: "r", top: 14, long: 26.6, wide: 3.6, x0: 5.4, torn: 4 }); const k = sw(0.6) * 0.5; s.tube([[7, 14], [3, 11.6], [0.6 + k, 14.6]], 0.8, "b"); s.tube([[2.4, 12], [2 + k, 18.4]], [[0, 0.7], [6, 0.35]], "b"); s.tube([[0.6 + k, 14.4], [0.4 + k, 21]], [[0, 0.7], [6, 0.35]], "b"); s.tube([[4.6, 12.6], [4.6 + k, 20.6]], [[0, 0.7], [7, 0.35]], "b"); },
});
