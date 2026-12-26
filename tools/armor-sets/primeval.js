// tools/armor-sets/primeval.js -- the Primeval, the Beast Tamer's last rung.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The first beast's skull worn as the whole head: long bone, its socket lit green, a dark nose hole and
// a row of teeth, crowned with two branching antlers hung with moss; jade plates with a green vein
// glowing through them; a great jade pauldron rimmed in bone; and on the back, the forest it carried:
// a mantle of leaves with small green lights living in it.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ j: A.mat("0C342C", "2C8468", "90E0B0"), b: A.mat("5C4C44", "D8C8A4", "FFFFEC"), g: A.mat("1C9C38", "6CFF6C", "F0FFD8"), k: A.mat("060E0E", "142420", "28443C"), v: A.mat("1C3C14", "4C8C2C", "B0DC5C") });

module.exports = A.set({
  name: "Primeval", main: "2E6A5A", accent: "60F0B0",
  helmItem: "PrimevalSkull", bodyItem: "PrimevalPlate", legsItem: "PrimevalGreaves",
  pal,
  glow: "g", bare: "g",
  helm: (s) => {
    s.tube([[12, 5.4], [14.4, 3.2], [16.4, 0], [16.2, -1]], [[0, 0.8], [7, 0.55]], "b"); s.tube([[14.8, 2.8], [18.6, 2], [19.4, -0.2]], 0.55, "b");
    s.tube([[8, 5.4], [5, 3.4], [3.2, 0.4], [3.6, -1]], [[0, 0.95], [7, 0.6]], "b"); s.tube([[4.6, 3], [1.4, 3.4], [-0.2, 0.8]], 0.6, "b"); s.tube([[6.6, 4.2], [7, 1.4], [8.2, -0.6]], 0.55, "b"); s.dots("v4", [2.5, 4.5], [1.5, 5.5], [5.5, 5.5]);
    s.plate([[4, 14.6], [3.6, 9], [6, 6], [9, 6], [9, 15.4], [6, 16]], "j", { face: 3, bevel: 1 });
    s.plate([[6.2, 9.4], [7.4, 5.4], [11, 4.4], [14, 6], [17, 11], [17, 13.4], [14.4, 14.6], [10, 14.2], [7.4, 12.6]], "b", { face: 4, bevel: 1.1 });
    s.plate([[9.6, 7.6], [13, 7.8], [12.8, 11], [10, 10.8]], "k", { face: 1, bevel: 0 }); s.dot(11.5, 9.5, "g6"); s.dots("g3", [10.5, 9.5], [11.5, 8.5]); s.dot(15.5, 11.5, "k1"); s.stroke([[11.5, 13.5], [16, 13.5]], "k2"); s.dots("b6", [12.5, 13.5], [14.5, 13.5]);
  },
  torso: (s) => { s.fill("k", 3); s.chest("j"); s.stroke([[11.5, 13.5], [10.5, 15.5], [12.5, 16.5], [11.5, 18.5]], "g4"); s.dot(11.5, 15.5, "g6"); s.tube([[7, 13.2], [11.4, 14.2], [15.6, 13]], 0.7, "b"); s.belt("b"); },
  hang: (s) => { s.tassets("j", 24.8); s.dots("g4", [8.5, 22.5], [12.5, 22.5]); },
  shoulder: (s) => { s.spike([3, 12.6], [0.4, 8], 1.1, "b"); s.oval(5, 14, 3.7, 3.4, "j"); s.tube([[1.4, 15.4], [4.8, 17.4], [8.6, 15.4]], 0.7, "b"); s.stroke([[3.5, 12.5], [4.5, 13.5], [6.5, 13.5]], "g4"); s.dots("v4", [2.5, 11.5], [5.5, 10.5]); },
  far: (s) => { s.spike([15.4, 13], [18.4, 9], 0.9, "b", 3); s.oval(15.2, 14.6, 2, 1.9, "j"); s.stroke([[14, 16], [17, 15.8]], "b4"); },
  arm: [[0.46, "j", { t: [4, 3, 2] }], [0.74, "b", { wide: 1 }], [1, "k", { t: [5, 4, 3] }]],
  legs: [[0.3, "j", { t: [4, 3, 2] }], [0.5, "b", { wide: "front" }], [0.6, "g", { t: [4, 3, 2] }], [0.86, "j", { t: [5, 4, 2], wide: "both" }], [1, "b", { t: [5, 4, 2] }]],
  behind: (s, sw, f) => { const rows = [[25.4, [1.6, 4, 6.4]], [21.6, [0.4, 2.8, 5.4]], [17.8, [0.2, 2.6, 5]]]; rows.forEach(([v, us], r) => us.forEach((u, i) => s.leaf([u + 1.6 + sw(0.6) * 0.5, v - 5.4], [u + sw(1 - r * 0.25), v + (i % 2)], 1.7, (i + r) % 3 ? "v" : "j", (i + r) % 2 ? 4 : 3))); const q = f % 4; s.dots("g5", [1.5, 15.5 + (q & 1)], [3.5, 20.5 - (q > 1 ? 1 : 0)]); s.dot(1.5, 23.5, "g4"); },
});
