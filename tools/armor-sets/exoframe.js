// tools/armor-sets/exoframe.js -- the Exoframe, the Tech Summoner's second rung.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// A frame grown like an insect's shell: a closed teal chitin helm ridged in pale grey, a pair of
// feelers, a great green compound eye set in it and pincers for a jaw; chitin segments with a green core; a
// layered pauldron; pale cuffs and knees; and on the back, two folded wing cases with a jet of green
// light between them.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ t: A.mat("08303C", "1C7C84", "78E0D0"), i: A.mat("405060", "A8B8C0", "FFFFFF"), g: A.mat("1C9C20", "7CFF40", "F8FFD0"), k: A.mat("060E18", "142834", "2C4C5C") });

module.exports = A.set({
  name: "Exoframe", main: "2A5A54", accent: "A0FF60",
  helmItem: "ExoframeHelm", bodyItem: "ExoframeChest", legsItem: "ExoframeGreaves",
  pal,
  glow: "g", bare: "g",
  helm: (s) => {
    s.tube([[11.4, 5.4], [13, 1.6], [16.8, 0.2]], [[0, 0.6], [7, 0.45]], "i"); s.dot(17.5, 0.5, "g5"); s.tube([[8.4, 5.4], [6.6, 1.4], [2.4, 0.4]], [[0, 0.6], [7, 0.45]], "i"); s.dot(1.5, 0.5, "g4");
    s.plate([[7, 4.8], [11.6, 4], [15, 6.6], [15.6, 10], [13.6, 14], [8.4, 15.4], [4.8, 13], [3.4, 9.4], [4.6, 6.4]], "t", { bevel: 1.2, face: ({ u }) => "t" + (u < 7.6 ? 3 : 4) });
    s.stroke([[7.5, 4.5], [5.5, 8.5], [6.5, 13.5]], "i4"); s.stroke([[9.5, 4.5], [8.5, 6.5]], "t2");
    s.oval(12, 9.4, 3.4, 2.9, "k"); s.oval(12.2, 9.4, 2.6, 2.1, "g"); s.dots("g6", [11.5, 8.5], [12.5, 8.5]); s.dots("g2", [11.5, 10.5], [13.5, 10.5]);
    s.spike([12.6, 12.8], [16.4, 14.6], 1, "i", 5); s.spike([11, 13.4], [13.6, 16.4], 1, "i", 4);
  },
  torso: (s) => { s.fill("k", 3); for (const [v, w] of [[13.8, 3.6], [15.8, 3.3], [17.8, 2.8]]) { s.plate([[11.5 - w, v - 0.8], [11.5 + w, v - 0.8], [11.2 + w, v + 0.8], [11.8 - w, v + 0.8]], "t", { face: 4, bevel: 0.6 }); s.dots("i4", [Math.floor(11.8 - w) + 0.5, v], [Math.floor(10.8 + w) + 0.5, v]); } s.oval(11.6, 15.6, 1.3, 1.5, "g"); s.dot(11.5, 15.5, "g6"); s.belt("i"); },
  hang: (s) => { s.tassets("t", 24.6); s.stroke([[7.5, 23.5], [9.5, 23.5]], "i4"); s.stroke([[12.5, 23.5], [13.5, 23.5]], "i4"); },
  shoulder: (s) => { for (const [v, r] of [[16.4, 2.4], [14.6, 3], [12.6, 3.2]]) { s.oval(5, v, r, 2, "t"); s.stroke([[5 - r + 0.8, v + 1], [5 + r - 0.8, v + 1]], "i4"); } s.dot(4.5, 11.5, "g5"); s.spike([3, 12], [0.6, 8.6], 0.9, "i"); },
  far: (s) => { for (const v of [15.8, 13.8]) { s.oval(15.4, v, 1.9, 1.5, "t"); s.stroke([[14.5, v + 0.8], [16.5, v + 0.8]], "i3"); } },
  arm: [[0.4, "k", { t: [5, 4, 2] }], [0.5, "g", { t: [4, 3, 2] }], [0.6, "t", { t: [5, 4, 2] }], [0.78, "i", { wide: 1 }], [1, "t", { t: [5, 4, 2] }]],
  legs: [[0.32, "t", { t: [4, 3, 2] }], [0.5, "i", { wide: "front", t: [5, 4, 2] }], [0.58, "g", { t: [4, 3, 2] }], [0.86, "t", { t: [5, 4, 2], wide: "both" }], [1, "i", { t: [5, 4, 2] }]],
  behind: (s, sw, f) => { const k = sw(0.8) * 0.7, L = (f * 5) % 3; s.plate([[4.6, 18], [6.6, 18], [6 + k * 0.4, 25 + L], [4.8 + k * 0.4, 23 + L]], "g", { face: 4, bevel: 0.4 }); s.plate([[7.4, 11.4], [3.4, 10.6], [-0.2 + k, 14.4], [-0.4 + k, 19.6], [2 + k, 23.6], [4.4, 18.6]], "t", { face: 4, bevel: 1.1 }); s.stroke([[5.5, 12.5], [2.5 + k, 15.5], [1.5 + k, 21.5]], "i4"); s.stroke([[3.5, 12.5], [0.5 + k, 17.5]], "t5"); s.plate([[8.4, 13], [6, 14], [5, 19], [7, 23], [8.4, 20]], "t", { face: 3, bevel: 0.8 }); },
});
