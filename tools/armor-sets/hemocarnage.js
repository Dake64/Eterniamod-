// tools/armor-sets/hemocarnage.js -- Hemocarnage, the Swordsman's first Hardmode rung (Adamantite).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// Armour that bleeds: a blood-red sallet between two great bone horns, a burning slit and a jaw of
// fangs; a ribcage of bone closed over a glowing chest; bone spikes on both shoulders and a spine
// of them down the back; bone bracers; greaves with a bone knee and claws for toes.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ r: A.mat("38081C", "B41C30", "FF7A5C"), b: A.mat("5A3C40", "D8C09C", "FFFAE4"), k: A.mat("1C0410", "440C1C", "7C1C2C"), R: "FF3A3A", W: "FFE0A0" });

module.exports = A.set({
  name: "Hemocarnage", main: "8A1420", accent: "FF6070",
  helmItem: "HemocarnageHelm", bodyItem: "HemocarnageChest", legsItem: "HemocarnageGreaves",
  pal,
  glow: "RW", bare: "RW",
  helm: (s) => {
    s.horn([[12, 7], [15.6, 5.4], [16.6, 2.4], [15.2, 0.6]], 1.2, "b");
    s.oval(9.8, 9.6, 4.8, 5.2, "r");
    s.plate([[8.8, 9.4], [15, 8.8], [14.8, 11.6], [9.2, 11.6]], "k", { face: 1, bevel: 0 }); s.stroke([[10.5, 10.5], [14, 10.5]], "R"); s.dot(12.5, 10.5, "W");
    s.plate([[8, 11.6], [14.6, 11.6], [13.4, 15], [9.4, 15]], "b", { face: 4, bevel: 0.6 }); for (const u of [9.5, 11.5, 13.5]) s.stroke([[u, 12.5], [u, 13.5]], "k2");
    s.plate([[9, 4.6], [11.2, 4.4], [12.4, 9.2], [10.6, 9.4]], "r", { face: 5, bevel: 0.5 });
    s.horn([[7.6, 7.6], [3.4, 6.8], [1.2, 3.6], [2.4, 0.6]], 1.7, "b"); s.dots("b2", [4.5, 7.5], [2.5, 5.5]);
  },
  torso: (s) => { s.fill("k", 2); s.plate([[8.6, 14], [14.6, 14], [13.6, 19], [9.4, 19]], "R", { face: "", bevel: 0 }); s.stroke([[11.5, 14.5], [11.5, 18.5]], "R"); for (const v of [14.5, 16.5, 18.5]) { s.stroke([[8.5, v], [10.5, v]], "b4"); s.stroke([[12.5, v], [14.5, v]], "b5"); } s.dots("R", [9.5, 15.5], [13.5, 15.5], [9.5, 17.5], [13.5, 17.5]); },
  hang: (s) => { s.belt("b", 20); s.tassets("r", 24.2); },
  shoulder: (s) => { s.spike([3.2, 13.4], [0.6, 8.4], 1.1, "b"); s.spike([5.6, 12.6], [5.4, 8], 1, "b", 5); s.oval(5, 14.8, 2.9, 2.5, "r"); s.stroke([[3.5, 16.5], [6.5, 16.5]], "r2"); },
  far: (s) => { s.spike([15, 14], [18, 9.8], 0.9, "b", 3); s.oval(15, 15, 1.6, 1.5, "r"); },
  arm: [[0.42, "r", { t: [4, 3, 2] }], [0.74, "b", { wide: 1 }], [1, "r", { t: [5, 4, 2] }]],
  legs: [[0.32, "r", { t: [4, 3, 2] }], [0.52, "b", { wide: "front" }], [0.72, "R", { t: ["", "", ""] }], [0.82, "r", { t: [5, 3, 2] }], [1, "b", { t: [5, 4, 2] }]],
  behind: (s, sw) => { [[13.4, 0.2, 10.6], [16.4, -0.8, 14.4], [19.4, 0, 18.4], [22, 1.6, 22.4]].forEach(([v, u, tv], i) => s.spike([6, v], [u + sw((i + 1) / 5) * 0.6, tv], 1.3, "b", i % 2 ? 3 : 4)); s.tube([[6, 12.4], [5.4, 23]], 1, "r"); },
});
