// tools/armor-sets/alphahide.js -- the Alphahide, the Beast Tamer's second rung.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The pack leader's trophy: a great boar's skull worn over a hide hood, its socket lit amber, the
// snout jutting over the brow and a tusk curling up beside the jaw, bristles standing down its neck;
// hide layered with bone plates like scales, an amber stone at the heart; a jawbone for a shoulder;
// and down the back, the beast's own spined hide.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ h: A.mat("2C1414", "783C24", "C87C48"), b: A.mat("604840", "D8C09C", "FFFCE4"), a: A.mat("B04C04", "FFA824", "FFF6B0"), n: A.mat("1C1016", "443038", "8C6C68"), k: A.mat("0E080C", "281418", "482824") });

module.exports = A.set({
  name: "Alphahide", main: "6A4030", accent: "E8B040",
  helmItem: "AlphahideHood", bodyItem: "AlphahideChest", legsItem: "AlphahideGreaves",
  pal,
  glow: "a", bare: "a",
  helm: (s) => {
    s.tufts([[[10, 4.6], [9.4, -0.6]], [[8, 5], [5.4, -0.4]], [[6.4, 6], [2.4, 1.8]], [[5.4, 7.6], [0.6, 5]], [[5, 9.6], [0.2, 9]], [[5, 11.6], [1, 13.2]]], "n", 1.3, 4);
    s.plate([[4, 14.8], [3.6, 9], [6, 5.6], [9, 5], [9.4, 15.4], [6, 16]], "h", { face: 3, bevel: 1 });
    s.plate([[6, 9.6], [7, 5], [10.6, 3.6], [14, 5], [18.6, 7], [19.2, 10.4], [15, 11], [10.6, 11.6], [8.4, 14.4], [6.4, 13]], "b", { face: 4, bevel: 1.1 });
    s.plate([[9.8, 6.4], [12.8, 6.4], [12.2, 9], [10, 9]], "k", { face: 1, bevel: 0 }); s.dot(11.5, 7.5, "a5"); s.dot(10.5, 7.5, "a3"); s.dots("k1", [17.5, 8.5], [18.5, 8.5]); s.stroke([[14.5, 6.5], [16.5, 7.5]], "b5");
    s.horn([[13, 12.4], [16.6, 13.2], [18.4, 10.4]], 1, "b");
    s.plate([[9, 11.6], [14, 11.6], [13, 14.8], [9.4, 14.8]], "k", { face: 2, bevel: 0 });
  },
  torso: (s) => { s.fill("h", 3); for (const [v, w] of [[13.6, 3.6], [15.8, 3.2], [18, 2.6]]) { s.plate([[11.4 - w, v - 0.8], [11, v - 0.4], [11, v + 1.2], [11.6 - w, v + 0.6]], "b", { face: 4, bevel: 0.5 }); s.plate([[12.2, v - 0.4], [11.8 + w, v - 0.8], [11.6 + w, v + 0.6], [12.2, v + 1.2]], "b", { face: 4, bevel: 0.5 }); } s.oval(11.6, 15.4, 1.2, 1.3, "a"); s.belt("k"); s.dot(11.5, 19.5, "a4"); },
  hang: (s) => { s.tassets("h", 24.4); s.stroke([[7.5, 22.5], [9.5, 22.5]], "b4"); s.stroke([[12.5, 22.5], [13.5, 22.5]], "b4"); },
  shoulder: (s) => { s.plate([[0.6, 13.4], [3, 10.8], [7.6, 11.4], [8.8, 14], [7, 16.2], [2.4, 16.6]], "b", { face: 4, bevel: 1 }); for (const u of [2.5, 4.5, 6.5]) s.stroke([[u, 16.5], [u, 17.5]], "b5"); s.stroke([[2.5, 14.5], [7, 14.5]], "b2"); s.dot(4.5, 12.5, "a4"); },
  far: (s) => { s.plate([[13.6, 12.6], [17.4, 12.4], [17.8, 15], [13.8, 16.4]], "b", { face: 3, bevel: 0.8 }); s.dot(15.5, 16.5, "b4"); },
  arm: [[0.5, "h", { t: [5, 4, 2] }], [0.76, "b", { wide: 1 }], [1, "k", { t: [5, 4, 3] }]],
  legs: [[0.34, "h", { t: [4, 3, 2] }], [0.52, "b", { wide: "front", t: [5, 4, 2] }], [0.62, "h", { t: [4, 3, 2] }], [0.7, "b", { t: [4, 3, 2] }], [0.84, "h", { t: [4, 3, 2] }], [1, "n", { t: [5, 4, 2] }]],
  behind: (s, sw) => { const k = (t) => sw(t) * 0.8; for (const [v, r, t] of [[12, 3.2, 0.2], [15.4, 3.4, 0.4], [18.8, 3, 0.7], [22, 2.4, 1]]) s.spike([5 + k(t), v + 1], [4.6 - r - 1 + k(t), v - 1.6], 1.4, "b", 4); s.plate([[8.4, 12], [4, 11.6], [2.6 + k(0.4), 16], [2.8 + k(0.7), 21], [4.6 + k(1), 25.4], [7.4, 22]], "h", { face: 4, bevel: 1.1 }); s.stroke([[5.5 + k(0.2), 13.5], [4.5 + k(0.9), 23]], "h2"); },
});
