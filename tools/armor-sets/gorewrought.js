// tools/armor-sets/gorewrought.js -- Gorewrought, the Swordsman's second Hardmode rung (Hallowed).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// Wine plate with bone straps: a duellist's sallet drawn out to a long tail, a dark slit and one golden
// plume that rises from its crest and falls down the back; a wine breastplate held by two bone straps with gold
// buckles; a rounded pauldron with a gold rim; gold-edged tassets and a short wine cape lined in gold.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ r: A.mat("30081E", "8A1838", "E0566A"), g: A.mat("6A3410", "E8A428", "FFF2A8"), b: A.mat("5C4440", "D4BC98", "FFF6E0"), k: A.mat("180612", "34101E", "5C2030") });

module.exports = A.set({
  name: "Gorewrought", main: "6E1A34", accent: "F0C050",
  helmItem: "GorewroughtHelm", bodyItem: "GorewroughtChest", legsItem: "GorewroughtGreaves",
  pal,
  helm: (s) => {
    s.tube([[11.4, 5], [9.4, 1.6], [5.6, 1.6], [2.6, 4.6], [1.6, 9], [2.6, 13]], [[0, 0.8], [4, 1.8], [9, 1.9], [13, 1.4], [18, 0.5]], ({ d, tone, t: q }) => "g" + Math.max(1, Math.min(5, tone + (Math.floor(q * 0.8) % 3 ? 0 : -1))));
    s.oval(10, 9.2, 4.6, 4.8, "r");
    s.plate([[9, 9.8], [5.6, 9.6], [2.2, 14.6], [6.4, 13.8], [9.4, 13.4]], "r", { face: 3, bevel: 0.9 });
    s.plate([[9, 9.6], [15.4, 9.4], [15, 11.4], [9.2, 11.4]], "k", { face: 1, bevel: 0 }); s.stroke([[11.5, 10.5], [14.5, 10.5]], "k3");
    s.plate([[8.8, 11.4], [14.8, 11.4], [13.8, 14.8], [10, 14.8]], "r", { face: 4, bevel: 0.8 });
    s.tube([[6.4, 8], [10.4, 6.8], [14.4, 8.2]], 0.7, "g"); s.stroke([[12.5, 12.5], [12.5, 14]], "g4");
  },
  torso: (s) => { s.fill("k", 3); s.chest("r"); s.stroke([[8.5, 13.5], [13.5, 18.5]], "b4"); s.stroke([[14.5, 13.5], [9.5, 18.5]], "b5"); s.dot(11.5, 16.5, "g5"); s.belt("g"); },
  hang: (s) => { s.tassets("r", 24.4); s.stroke([[7.5, 23.5], [9.5, 23.5]], "g4"); s.stroke([[12.5, 23.5], [13.5, 23.5]], "g5"); },
  shoulder: (s) => { s.oval(5.2, 16, 2.6, 2.1, "r"); s.oval(4.9, 13.8, 3.2, 2.7, "r"); s.tube([[1.8, 15], [4.9, 16.2], [8, 15]], 0.6, "g"); },
  far: (s) => { s.oval(15.2, 14.8, 1.9, 1.7, "r"); s.stroke([[14.5, 16], [17, 15.5]], "g4"); },
  arm: [[0.44, "k", { t: [5, 4, 2] }], [0.56, "g", { t: [5, 4, 3], wide: 1 }], [0.78, "r", { wide: 1, t: [5, 4, 2] }], [1, "b", { t: [5, 4, 2] }]],
  legs: [[0.32, "k", { t: [5, 4, 2] }], [0.52, "g", { wide: "front", t: [5, 4, 2] }], [0.82, "r", { t: [5, 4, 2] }], [1, "b", { t: [5, 3, 2] }]],
  behind: (s, sw) => A.cloth(s, sw, { m: "r", hem: "g", top: 13, long: 22.6, wide: 3.2, x0: 5, hemRows: 1.4 }),
});
