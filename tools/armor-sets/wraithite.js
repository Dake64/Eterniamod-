// tools/armor-sets/wraithite.js -- the Wraithite set, tier 4 soul-metal (the first of Hardmode).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The metal no longer protects, it wraps: a wraith. A wine hood whose long peak droops backwards, the
// face lost in shadow with one pink eye over a jaw of bone; wrappings crossed over a chest where the
// soul glows pink; one bone spaulder; a robe front in tatters; a long ragged cape that never hangs still.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ w: A.mat("28081C", "842044", "E05C74"), b: A.mat("5C4048", "D4B8A0", "FFF6E4"), k: A.mat("12040E", "2C0C20", "501C38"), p: A.mat("A41C6C", "FF5CB4", "FFE0F4") });

module.exports = A.set({
  name: "Wraithite", main: "7A2030", accent: "F0A0AC",
  helmItem: "WraithiteHelm", bodyItem: "WraithiteChest", legsItem: "WraithiteGreaves",
  pal,
  glow: "p", bare: "p",
  helm: (s) => {
    s.plate([[14.6, 7.4], [11.6, 3.6], [7.4, 3.4], [3.4, 5.4], [0.6, 10.4], [3.4, 9.6], [4.2, 14.8], [8.4, 15.4], [9.2, 10.4]], "w", { bevel: 1.2, face: ({ u }) => "w" + (u < 7 ? 3 : 4) });
    s.stroke([[5.5, 6.5], [5.5, 12.5]], "w2"); s.stroke([[8.5, 5.5], [11.5, 5.5]], "w5");
    s.plate([[8.8, 8], [14.8, 7.8], [14.4, 12.4], [8.8, 12.4]], "k", { face: 1, bevel: 0 }); s.stroke([[11.5, 10.5], [13.5, 10.5]], "p4"); s.dot(12.5, 10.5, "p6"); s.dot(12.5, 9.5, "p2");
    s.plate([[9, 12.2], [14.4, 12.2], [13, 15], [10, 15]], "b", { face: 4, bevel: 0.6 }); s.dots("k2", [10.5, 13.5], [12.5, 13.5]);
  },
  torso: (s) => { s.fill("k", 3); s.oval(12.4, 16.4, 2.2, 2.2, "p"); s.tube([[6.6, 13.4], [15, 18.4]], 0.8, "w"); s.tube([[15.6, 13.4], [7, 18.6]], 0.8, "b"); s.belt("b", 19.8); },
  hang: (s) => { s.lay((u, v) => (u > 6.6 && u < 14.6 && v > 20 && v < 22.6 + [2.6, 0.6, 3.4, 1.4, 3, 0.2, 2, 1][Math.floor(u) - 6] ? "w" + (Math.floor(u) % 3 ? 4 : 2) : "")); s.stroke([[11.5, 20.5], [11.5, 23]], "p3"); },
  shoulder: (s) => { s.plate([[2, 14.6], [7.6, 14.4], [7, 17.4], [5.6, 16.6], [4.6, 18.4], [3.4, 16.8], [2, 17.6]], "w", { face: 3, bevel: 0.7 }); s.spike([3.4, 13], [1.2, 9.6], 1, "b"); s.oval(4.9, 13.6, 3, 2.2, "b"); s.dots("k2", [4.5, 13.5], [6.5, 13.5]); },
  far: (s) => { s.plate([[13.6, 13], [16.8, 13.4], [17.4, 17], [15.8, 15.8], [14.8, 17.4], [13.6, 16]], "w", { face: 3, bevel: 0.7 }); },
  arm: [[0.46, "w", { t: [5, 4, 2] }], [0.76, "b", { wide: 1 }], [1, "k", { t: [5, 4, 3] }]],
  legs: [[0.3, "w", { t: [4, 3, 2] }], [0.4, "b", { t: [4, 3, 2] }], [0.58, "w", { t: [4, 3, 2] }], [0.68, "b", { t: [5, 4, 2], wide: "front" }], [0.84, "w", { t: [4, 3, 2] }], [1, "b", { t: [5, 4, 2] }]],
  behind: (s, sw) => A.cloth(s, sw, { m: "w", top: 12.6, long: 27.6, wide: 4.8, x0: 5, torn: 5 }),
});
