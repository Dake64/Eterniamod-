// tools/armor-sets/legionregalia.js -- the Legion Regalia, the Advanced Summoner's second rung.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The legion's priest: a violet hood with a gold ritual mask over the face, a slit of light for its
// eyes and a sealed mouth, and a disc of light standing behind the head like a saint's halo, rayed in
// gold; a violet robe under a gold collar with a bright stone; gold-rimmed shoulders; two paper seals
// written in light hanging from the belt; a violet cape with a gold hem.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ v: A.mat("240C48", "6830A8", "B880F0"), g: A.mat("6C3810", "ECAC34", "FFF6B4"), h: A.mat("C89020", "FFE884", "FFFFF0"), k: A.mat("10081C", "2C1840", "583878"), p: A.mat("7C6448", "E8D8B0", "FFFFF0") });

module.exports = A.set({
  name: "LegionRegalia", main: "4A2A6A", accent: "F0C040",
  helmItem: "LegionRegaliaHood", bodyItem: "LegionRegaliaChest", legsItem: "LegionRegaliaLeggings",
  pal,
  glow: "h", bare: "h",
  helm: (s) => {
    for (let i = 0; i < 10; i++) { const a = (i / 10) * Math.PI * 2 - 1.4; if (Math.cos(a) < 0.75 && Math.sin(a) < 0.7) s.spike([7 + Math.cos(a) * 5, 7.4 + Math.sin(a) * 5], [7 + Math.cos(a) * 8, 7.4 + Math.sin(a) * 8], 1, "g", 5); }
    s.oval(7, 7.4, 6, 6, "h", { bulge: 0.3 }); s.ring(7, 7.4, 5.6, 0.7, "g4");
    s.plate([[14.6, 7.4], [12.4, 4.2], [8.6, 3.2], [5.4, 5.4], [4.2, 9.6], [4.4, 14.6], [8.6, 16.2], [14, 15.4]], "v", { bevel: 1.2, face: ({ u }) => "v" + (u < 7.4 ? 3 : 4) });
    s.plate([[8.4, 7.6], [14.8, 7.4], [15.4, 11], [13.6, 15], [10.4, 15.2], [8.4, 12]], "g", { face: 4, bevel: 0.9 }); s.stroke([[10.5, 10.5], [14, 10.5]], "h5"); s.dot(9.5, 10.5, "g1"); s.stroke([[12.5, 8.5], [12.5, 9.5]], "g6"); s.stroke([[11.5, 13.5], [13.5, 13.5]], "g1"); s.dot(12.5, 12.5, "g6");
  },
  torso: (s) => { s.fill("v", 3); s.plate([[6.4, 12.8], [16, 12.8], [11.6, 18]], "g", { face: 4, bevel: 0.8 }); s.oval(11.6, 14.8, 1.1, 1.1, "h"); s.belt("g"); },
  hang: (s) => { for (const u of [8.4, 12.4]) { s.plate([[u - 0.9, 20], [u + 1.1, 20], [u + 1.1, 24.4], [u - 0.9, 24.4]], "p", { face: 4, bevel: 0.4 }); s.stroke([[u, 21.5], [u, 23]], "h3"); } },
  shoulder: (s) => { s.plate([[0.8, 15.6], [2.4, 12], [5.6, 11], [8.8, 13.6], [8.4, 16.2], [4.8, 17.4]], "v", { face: 4, bevel: 1 }); s.tube([[1.4, 15.8], [4.8, 17], [8.2, 15.8]], 0.6, "g"); s.dot(4.5, 13.5, "h5"); s.dots("g5", [3.5, 13.5], [5.5, 13.5], [4.5, 12.5], [4.5, 14.5]); },
  far: (s) => { s.plate([[13.6, 12.6], [17, 12.8], [17.8, 16], [13.8, 16.6]], "v", { face: 3, bevel: 0.8 }); s.stroke([[14, 16], [17, 15.6]], "g4"); },
  arm: [[0.54, "v", { t: [5, 4, 2] }], [0.78, "g", { wide: 1 }], [1, "k", { t: [5, 4, 2] }]],
  skirt: { cloth: "v", hem: ["g", 1], front: "g4", flare: 1.8, feet: "g", waist: "g" },
  behind: (s, sw) => A.cloth(s, sw, { m: "v", hem: "g", top: 13, long: 27, wide: 4.6, x0: 5, hemRows: 1 }),
});
