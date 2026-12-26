// tools/armor-sets/wardplate.js -- Wardplate, the Guardian's first Hardmode rung.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// A shield made armour, with oak and brass: a tall flat-topped great helm in blue steel, a brass cross
// over a dark eye slit; a blue breastplate edged in brass; a round oak buckler for a shoulder; and
// slung on the back, an oak kite shield as tall as his own torso.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ s: A.mat("1E2C54", "4C74B4", "BCDCF4"), g: A.mat("5C3414", "D0963C", "FFECA8"), w: A.mat("40201A", "94582C", "DCA05C"), k: A.mat("101428", "20284A", "3C4C78") });

module.exports = A.set({
  name: "Wardplate", main: "4A6E9A", accent: "E8D070",
  helmItem: "WardplateHelm", bodyItem: "WardplateChest", legsItem: "WardplateGreaves",
  pal,
  helm: (s) => {
    s.plate([[5, 3.4], [14.6, 3.4], [15.4, 9], [14, 14.4], [11.6, 15.8], [6.4, 14.4], [4.8, 9]], "s", { bevel: 1.2, face: ({ u }) => "s" + (u < 8 ? 5 : u < 12 ? 4 : 3) });
    s.plate([[4.6, 2.4], [15, 2.4], [14.8, 4.4], [4.8, 4.4]], "g", { face: 4, bevel: 0.6 });
    s.plate([[7.8, 9.4], [15.6, 9.4], [15.6, 11.2], [7.8, 11.2]], "k", { face: 1, bevel: 0 });
    s.stroke([[12.5, 4.5], [12.5, 14.5]], "g5"); s.stroke([[11.5, 4.5], [11.5, 14.5]], "g3"); s.stroke([[7.5, 8.5], [14.5, 8.5]], "g4");
    s.dots("k2", [9.5, 12.5], [9.5, 13.5], [14, 12.5]);
  },
  torso: (s) => { s.fill("k", 3); s.chest("s"); s.stroke([[7.5, 13.5], [14.5, 13.5]], "g5"); s.stroke([[11.5, 14.5], [11.5, 17.5]], "g4"); s.belt("g"); },
  hang: (s) => { s.tassets("s", 24.2); s.dots("g4", [8.5, 23.5], [12.5, 23.5]); },
  shoulder: (s) => { s.oval(4.6, 14.2, 3.6, 3.5, "g"); s.oval(4.6, 14.2, 2.7, 2.6, "w"); s.stroke([[3.5, 12.5], [3.5, 15.5]], "w2"); s.oval(4.8, 14.2, 1.1, 1.1, "g"); },
  far: (s) => { s.oval(15.2, 14.6, 1.9, 1.8, "g"); },
  arm: [[0.42, "s", { t: [4, 3, 2] }], [0.54, "g", { t: [5, 4, 2], wide: 1 }], [0.78, "s", { wide: 1, t: [5, 4, 2] }], [1, "g", { t: [5, 4, 2] }]],
  legs: [[0.3, "k", { t: [5, 4, 2] }], [0.5, "g", { wide: "front", t: [5, 4, 2] }], [0.82, "s", { t: [5, 4, 2] }], [1, "g", { t: [4, 3, 2] }]],
  behind: (s, sw) => { const k = sw(0.6) * 0.3; const at = (l) => l.map(([u, v]) => [u + k, v]); s.plate(at([[0.4, 13], [4, 11.4], [9.6, 13], [9.4, 19], [4.4, 26.6], [0.6, 19.6]]), "g", { face: 4, bevel: 0.6 }); s.plate(at([[1.6, 13.8], [4.2, 12.8], [8.6, 13.8], [8.4, 18.8], [4.4, 24.6], [1.6, 19]]), "w", { face: ({ u }) => "w" + (Math.floor(u) % 3 ? 4 : 2), bevel: 0.6 }); s.stroke(at([[4.5, 13.5], [4.5, 24]]), "g4"); s.oval(4.5 + k, 17, 1.3, 1.3, "g"); },
});
