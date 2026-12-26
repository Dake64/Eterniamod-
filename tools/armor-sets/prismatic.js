// tools/armor-sets/prismatic.js -- Prismatic, the Elementalist's second rung.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// A crown of refracted light over violet silk: a wide pale hood that flares behind the head, a prism on
// its brow; from the prism the light goes in white and comes out as four coloured rays that fan over
// the back; a violet robe under a pale stole; every edge of the cloth catches a different colour.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ w: A.mat("6C649C", "DCD4F0", "FFFFFF"), v: A.mat("2C1060", "7C40C0", "CC98F8"), m: A.mat("B0186C", "FF5CA8", "FFDCEC"), r: "FF5454", y: "FFE05C", g: "6CF08C", b: "64B4FF", W: "FFFFFF", k: A.mat("140828", "301858", "5C3C94") });

module.exports = A.set({
  name: "Prismatic", main: "C8C0E8", accent: "E060C0",
  helmItem: "PrismaticHood", bodyItem: "PrismaticRobe", legsItem: "PrismaticLeggings",
  pal,
  glow: "mrygbW", bare: "mrygbW",
  helm: (s) => {
    s.plate([[14.8, 7.6], [12.4, 4], [8, 2], [3.6, 2.4], [0.6, 5.4], [0.4, 10.4], [2.6, 14.2], [6.4, 16], [14.2, 15.4], [15.2, 10]], "w", { bevel: 1.3, face: ({ u }) => "w" + (u < 5.6 ? 3 : 4) });
    s.stroke([[5.5, 4.5], [3.5, 11.5]], "w2"); s.stroke([[8.5, 3.5], [6.5, 9.5]], "w5"); s.stroke([[1.5, 6.5], [1.5, 9.5]], "b"); s.stroke([[2.5, 4.5], [4.5, 3.5]], "g"); s.stroke([[2.5, 12.5], [4.5, 14.5]], "m4");
    s.face(8.6, 8.6, 16.4, 14.2);
    s.plate([[12.6, 3], [15, 7.6], [10.4, 7.6]], "W", { face: "", bevel: 0 }); s.dots("r", [11.5, 6.5]); s.dots("y", [12.5, 6.5]); s.dots("g", [13.5, 6.5]); s.dots("b", [12.5, 5.5]); s.dot(12.5, 4.5, "W");
  },
  torso: (s) => { s.fill("v", 3); s.plate([[7.6, 12.8], [10, 12.8], [12, 16.4], [11, 20], [8.8, 17]], "w", { face: 4, bevel: 0.7 }); s.plate([[13.4, 12.8], [15.6, 12.8], [14.4, 17], [12, 19]], "w", { face: 4, bevel: 0.7 }); s.dots("W", [11.5, 15.5]); s.dots("m4", [11.5, 16.5], [10.5, 15.5], [12.5, 15.5]); s.belt("w"); },
  shoulder: (s) => { s.plate([[0.8, 16], [2.6, 12], [6.4, 11.4], [8.8, 14], [8, 17], [4.4, 17.8]], "w", { face: 4, bevel: 1 }); s.dot(2.5, 16.5, "r"); s.dot(3.5, 16.5, "y"); s.dot(4.5, 17, "g"); s.dot(5.5, 16.5, "b"); s.dot(6.5, 16.5, "m4"); },
  far: (s) => { s.plate([[13.6, 12.6], [17, 13], [17.8, 16.4], [13.8, 16.8]], "w", { face: 3, bevel: 0.8 }); s.stroke([[14.5, 16], [17, 15.8]], "m4"); },
  arm: [[0.54, "v", { t: [5, 4, 2] }], [0.62, "m", { t: [5, 4, 3] }], [0.8, "w", { wide: 1, t: [5, 4, 3] }], [1, "k", { t: [5, 4, 2] }]],
  skirt: { cloth: "v", hem: ["w", 1], front: "m4", flare: 2, feet: "k", waist: "w" },
  behind: (s, sw) => { A.cloth(s, sw, { m: "v", top: 14, long: 26, wide: 3.4, x0: 5.4 }); [["r", 1, 15.4], ["y", -0.4, 18.6], ["g", -0.2, 22.2], ["b", 1.6, 25.6]].forEach(([k, u, v]) => { s.stroke([[7.5, 14.5], [u + 0.5 + sw(0.8), v]], k, { free: true }); s.stroke([[7.5, 15.5], [u + 0.5 + sw(0.8), v + 1]], k, { free: true }); }); },
});
