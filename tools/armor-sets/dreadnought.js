// tools/armor-sets/dreadnought.js -- the Dreadnought, the Tech Summoner's last rung.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// A war machine's head: a gunmetal box bigger than a skull, riveted in steel, a dark slot across the
// front with one red eye burning in it, a vent grill for a jaw and a hazard-red stripe; a chassis with
// the same red eye in its chest; a great square pauldron; and on the back, the guns: two cannon barrels
// over the shoulder and exhaust stacks that smoke red.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ m: A.mat("1C222C", "4C5868", "98A8B4"), i: A.mat("38404C", "A0ACB4", "F8FFFF"), r: A.mat("5C1014", "BC2C28", "FF8464"), k: A.mat("08090E", "1A1E26", "363E4A"), R: "FF3828", Q: "FFD0A0" });

module.exports = A.set({
  name: "Dreadnought", main: "3C4458", accent: "FF4A3A",
  helmItem: "DreadnoughtHelm", bodyItem: "DreadnoughtChassis", legsItem: "DreadnoughtGreaves",
  pal,
  glow: "RQ", bare: "RQ",
  helm: (s) => {
    s.plate([[4.4, 4.6], [6, 2.8], [15, 2.8], [16.8, 4.6], [16.8, 13], [15, 15.6], [6.2, 15.6], [4.4, 13.6]], "m", { bevel: 1.2, face: ({ v }) => "m" + (v > 12 ? 3 : 4) });
    s.stroke([[5.5, 3.5], [15.5, 3.5]], "i5"); s.plate([[6.4, 2.6], [9, 2.6], [9, 6.8], [6.4, 6.8]], "r", { face: 4, bevel: 0.4 }); s.dots("i6", [10.5, 5.5], [15.5, 5.5], [5.5, 5.5], [5.5, 12.5]);
    s.plate([[7.4, 7.4], [17.2, 7.4], [17.2, 11], [7.4, 11]], "k", { face: 1, bevel: 0 }); s.stroke([[11.5, 9.5], [14.5, 9.5]], "R"); s.stroke([[12.5, 8.5], [13.5, 8.5]], "R"); s.dots("Q", [12.5, 9.5], [13.5, 9.5]); s.dot(9.5, 9.5, "r2");
    for (const u of [9.5, 11.5, 13.5]) s.stroke([[u, 12.5], [u, 14.5]], "k2"); for (const u of [10.5, 12.5, 14.5]) s.stroke([[u, 12.5], [u, 14.5]], "i4");
  },
  torso: (s) => { s.fill("k", 3); s.plate([[6.8, 13], [15.8, 13], [15.2, 19], [7.8, 19]], "m", { face: 4, bevel: 1 }); s.stroke([[7.5, 13.5], [15, 13.5]], "i5"); s.plate([[8.8, 15], [14.4, 15], [14.4, 17.4], [8.8, 17.4]], "k", { face: 1, bevel: 0 }); s.stroke([[10.5, 16.5], [12.5, 16.5]], "R"); s.dot(11.5, 16.5, "Q"); s.belt("i"); },
  hang: (s) => { s.tassets("m", 24.6, { a: 4, b: 4 }); s.stroke([[7.5, 21.5], [9.5, 21.5]], "r4"); s.stroke([[12.5, 21.5], [13.5, 21.5]], "r4"); s.dots("i6", [8.5, 23.5], [12.5, 23.5]); },
  shoulder: (s) => { s.plate([[0, 11], [1.4, 9.4], [8, 9.4], [9.2, 11], [9.2, 16], [7.8, 17.6], [1.2, 17.6], [0, 16]], "m", { face: 4, bevel: 1.2 }); s.stroke([[1.5, 10.5], [7.5, 10.5]], "i5"); s.plate([[3, 12.4], [6.4, 12.4], [6.4, 15.6], [3, 15.6]], "r", { face: 4, bevel: 0.5 }); s.dots("i6", [1.5, 15.5], [7.5, 15.5], [4.5, 13.5]); },
  far: (s) => { s.plate([[13.6, 11.4], [18, 11.4], [18.6, 12.6], [18.6, 16], [17.4, 17.2], [13.6, 17]], "m", { face: 3, bevel: 0.9 }); s.dot(16.5, 14.5, "r4"); },
  arm: [[0.44, "k", { t: [5, 4, 2] }], [0.54, "R", { t: ["", "", ""] }], [0.82, "i", { wide: 1 }], [1, "m", { t: [5, 4, 2], wide: 1 }]],
  legs: [[0.3, "k", { t: [5, 4, 2] }], [0.52, "i", { wide: "both", t: [5, 4, 2] }], [0.6, "R", { t: ["", "", ""] }], [0.88, "m", { t: [5, 4, 2], wide: "both" }], [1, "i", { wide: "both", t: [4, 3, 2] }]],
  behind: (s, sw, f) => { const k = sw(0.5) * 0.3; s.plate([[2, 13], [8, 12], [8, 24], [3, 24]], "k", { face: 4, bevel: 0.9 }); for (const [u, v] of [[0.8, 4.4], [3.8, 2.6]]) { s.tube([[u + 2.4, 16], [u + k, v]], 1.15, "m"); s.oval(u + k, v, 1.4, 1, "i"); s.dot(u + k, v, "k1"); } for (const [u, v] of [[1.4, 19.6], [3.6, 21.6]]) { s.tube([[6, v - 1.4], [u, v]], 0.9, "i"); const n = f % 3; s.dot(u - 1, v + (n === 1 ? 1 : 0), "R"); s.dot(u - 0.4, v + 1 + (n === 2 ? 1 : 0), "R"); s.dot(u - 0.4, v, "Q"); } },
});
