// tools/armor-sets/revenite.js -- the Revenite set, tier 3 soul-metal (the last before Hellstone).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// A mineral that closes over the body like a carapace, with bone fixings: a beetle-shell dome with a
// great bone horn swept back, a red compound eye and a bone mandible hooked forward; a chest of green
// shell held by ribs of bone, red seams glowing between them; folded wing cases down the back, split
// by a line of red light; claws of bone.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ e: A.mat("08301C", "2C9448", "A8F078"), b: A.mat("5A4434", "D4BC90", "FFFBE0"), k: A.mat("04180E", "124028", "2C6C40"), R: "FF4034", Q: "FFC8A0" });

module.exports = A.set({
  name: "Revenite", main: "2E6A44", accent: "C43838",
  helmItem: "ReveniteHelm", bodyItem: "ReveniteChest", legsItem: "ReveniteGreaves",
  pal,
  glow: "RQ", bare: "RQ",
  helm: (s) => {
    s.oval(9.4, 9, 5, 5.2, "e"); s.stroke([[7.5, 4.5], [6.5, 8.5]], "e2"); s.stroke([[10.5, 4.5], [11.5, 6.5]], "e2");
    s.plate([[5.6, 9], [9, 11], [7.4, 15], [4.4, 14.8], [3.6, 12]], "e", { face: 3, bevel: 0.9 });
    s.plate([[8.4, 11.6], [14.4, 11.6], [13, 14.8], [9.4, 14.8]], "k", { face: 3, bevel: 0.7 });
    s.oval(12.2, 9.8, 2.2, 2, () => "R"); s.dots("Q", [11.5, 8.5], [12.5, 9.5]); s.stroke([[10.5, 11], [13.5, 11]], "k1");
    s.horn([[12.4, 13.4], [16, 13.4], [17.2, 10.8]], 0.9, "b");
    s.horn([[10.4, 5.4], [6, 4.6], [2.4, 2.4], [1.2, -0.8]], 1.35, "b"); s.dots("b2", [7.5, 5.5], [5.5, 4.5]);
  },
  torso: (s) => { s.fill("e", 3); s.chest("e"); s.stroke([[11.5, 13.5], [11.5, 18.5]], "R"); for (const v of [14.5, 16.5, 18.5]) { s.stroke([[8.5, v], [10.5, v]], "b5"); s.stroke([[12.5, v], [14.5, v]], "b5"); } s.dots("Q", [11.5, 15.5]); },
  hang: (s) => { s.belt("b", 20); s.tassets("e", 24.6); s.dots("e5", [8.5, 21.5], [12.5, 21.5]); },
  shoulder: (s) => { s.spike([3.6, 13], [0.8, 8.8], 1.2, "b"); s.oval(4.9, 14.4, 3.2, 2.9, "e"); s.stroke([[2.5, 15.5], [7, 15.5]], "e2"); s.stroke([[4.5, 12.5], [4.5, 14.5]], "R"); },
  far: (s) => { s.spike([15.2, 13.8], [18.2, 10.2], 0.9, "b", 3); s.oval(15.2, 14.9, 1.8, 1.6, "e"); },
  arm: [[0.48, "k", { t: [5, 4, 3] }], [0.56, "R", { t: ["", "", ""] }], [0.8, "e", { wide: 1 }], [1, "b", { t: [5, 4, 2] }]],
  legs: [[0.34, "e", { t: [4, 3, 2] }], [0.5, "b", { wide: "front" }], [0.6, "R", { t: ["", "", ""] }], [0.84, "e", { t: [5, 4, 2], wide: "both" }], [1, "b", { t: [5, 4, 2] }]],
  behind: (s, sw) => { const k = sw(0.7) * 0.6; s.plate([[8.6, 12.6], [4.4, 13], [1.4 + k * 0.4, 17], [1.2 + k, 22], [4 + k, 26], [7, 22]], "e", { face: ({ u, v }) => "e" + (Math.floor(v) % 3 ? 4 : 3), bevel: 1.1 }); s.stroke([[5.5, 14], [4.5 + k, 24]], "R"); s.stroke([[4.5, 14], [3.5 + k, 23]], "e2"); },
});
