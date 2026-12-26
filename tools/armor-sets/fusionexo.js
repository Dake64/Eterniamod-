// tools/armor-sets/fusionexo.js -- the Fusion Exo, the Energy Gunner's definitive rung (the RED LINE).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// A closed white helm with one wide orange visor across the face and a grey vented jaw; white plates
// over a dark frame with an orange core burning at the heart; great square shoulders striped orange,
// each with its own vent; and on the back a thruster frame, two nozzles lit from inside.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ w: A.mat("5C6480", "D4DCE8", "FFFFFF"), k: A.mat("14161E", "383C48", "747C8C"), q: A.mat("A42C04", "FF8420", "FFF0A0"), o: A.mat("6C1C08", "E8581C", "FFB464"), W: "FFFFFF" });

module.exports = A.set({
  name: "FusionExo", main: "C8CCD6", accent: "FF7030",
  helmItem: "FusionExoHelm", bodyItem: "FusionExoPlate", legsItem: "FusionExoGreaves",
  pal,
  glow: "qW", bare: "qW",
  helm: (s) => {
    s.plate([[5, 6.6], [3.4, 2.4], [6, 1.6], [8.4, 4.4]], "w", { face: 3, bevel: 0.7 });
    s.plate([[6.4, 4.6], [11.6, 3.8], [14.6, 6], [15.4, 9], [14.4, 13], [12, 15.4], [7, 15], [4.8, 11.6], [4.8, 7.4]], "w", { bevel: 1.2, face: ({ u }) => "w" + (u < 8 ? 3 : 4) });
    s.plate([[8, 8.6], [15.8, 8], [15.6, 11.4], [8.6, 11.8]], "k", { face: 1, bevel: 0 }); s.plate([[9, 9.2], [15.4, 8.8], [15.2, 10.8], [9.4, 11]], "q", { face: ({ u }) => "q" + (u > 12 && u < 14 ? 5 : 3), bevel: 0 }); s.dot(12.5, 9.5, "W");
    s.plate([[9.6, 12.2], [14.2, 12], [12.4, 15], [10.4, 15]], "k", { face: 4, bevel: 0.6 }); s.dots("k1", [11.5, 13.5], [12.5, 12.5]); s.stroke([[9.5, 4.5], [10.5, 7.5]], "o4");
  },
  torso: (s) => { s.fill("k", 3); s.plate([[7, 13.2], [11, 13.2], [10.4, 17.4], [8, 16.6]], "w", { face: 4, bevel: 0.9 }); s.plate([[12.4, 13.2], [15.6, 13.2], [15, 16.6], [12.8, 17.4]], "w", { face: 4, bevel: 0.9 }); s.oval(11.6, 16, 1.7, 1.8, "q"); s.dot(11.5, 15.5, "W"); s.belt("w", 19.8); },
  hang: (s) => { s.tassets("w", 24, { a: 4, b: 4 }); s.dots("o4", [8.5, 21.5], [12.5, 21.5]); },
  shoulder: (s) => { s.plate([[0.6, 11.4], [3, 9.8], [8.2, 10.8], [8.8, 14], [7, 17.4], [1.8, 16.6]], "w", { face: 4, bevel: 1 }); s.stroke([[2.5, 11.5], [2.5, 15.5]], "o4"); s.stroke([[3.5, 11.5], [3.5, 15.5]], "o3"); s.dots("k2", [5.5, 13.5], [6.5, 13.5], [5.5, 14.5]); s.dot(6.5, 14.5, "q4"); },
  far: (s) => { s.plate([[13.6, 12.4], [17.6, 11.4], [18.6, 14.4], [16.6, 16.8], [13.6, 16.4]], "w", { face: 3, bevel: 0.9 }); s.dot(16.5, 13.5, "o4"); },
  arm: [[0.44, "k", { t: [5, 4, 2] }], [0.54, "o", { t: [5, 4, 2] }], [0.8, "w", { wide: 1 }], [1, "k", { t: [5, 4, 2] }]],
  legs: [[0.32, "k", { t: [5, 4, 2] }], [0.52, "w", { wide: "both", t: [5, 4, 2] }], [0.68, "q", { t: [5, 4, 3] }], [0.88, "w", { wide: "both", t: [5, 4, 2] }], [1, "k", { t: [5, 4, 2] }]],
  behind: (s, sw, f) => { s.plate([[8, 12], [3.4, 11], [1, 14], [2, 18], [8, 19]], "k", { face: 4, bevel: 0.9 }); s.plate([[4.6, 10.4], [0.8, 7.6], [0.6, 11.4], [3, 14.6]], "w", { face: 4, bevel: 0.8 }); const L = 3 + ((f * 7) % 3); for (const [u, v] of [[1.6, 19], [4.8, 20]]) { s.plate([[u - 0.9, v - 1], [u + 1, v - 1], [u + 0.4, v + L], [u - 0.6, v + L * 0.7]], "q", { face: 4, bevel: 0.4 }); s.dot(u, v, "W"); s.plate([[u - 1.4, v - 2.6], [u + 1.4, v - 2.6], [u + 1.2, v], [u - 1.2, v]], "w", { face: 3, bevel: 0.7 }); } },
});
