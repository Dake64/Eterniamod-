// tools/armor-sets/aegisbulwark.js -- Aegis Bulwark, the Guardian's second Hardmode rung (Hallowed).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// Ceremonial gold over deep blue steel: a gold helm with a great wing swept back from each temple, a
// cyan stone on the brow and one cyan eye in its blue face plate; a gold collar over a blue cuirass
// with a cyan heart; gold pauldrons; and on the back, the aegis itself, a rayed sun of gold.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ g: A.mat("6A3410", "E8A830", "FFF4B4"), b: A.mat("0E1C50", "2C54A8", "8CBCF4"), c: A.mat("0C6C90", "3CD8F0", "E0FFFF"), k: A.mat("0A1030", "16245A", "2C4488"), W: "FFFFFF" });

module.exports = A.set({
  name: "AegisBulwark", main: "C8A24A", accent: "6ED0F0",
  helmItem: "AegisBulwarkHelm", bodyItem: "AegisBulwarkChest", legsItem: "AegisBulwarkGreaves",
  pal,
  glow: "cW", bare: "cW",
  helm: (s) => {
    s.oval(10, 9.4, 4.7, 5, "g");
    s.plate([[8.8, 9.2], [15, 9], [14.4, 13], [12.6, 15.2], [9.6, 14]], "b", { face: 3, bevel: 0.8 }); s.stroke([[10.5, 10.5], [14, 10.5]], "k1"); s.stroke([[11.5, 10.5], [13.5, 10.5]], "c4"); s.dot(12.5, 10.5, "W");
    s.stroke([[12.5, 12.5], [12.5, 14]], "b5");
    s.plate([[8.6, 10.6], [7, 7.6], [0.4, -0.4], [1.4, 3.6], [0, 3.8], [2.2, 6.6], [1, 7.2], [3.6, 9.4], [2.8, 10.4], [7, 12.4]], "g", { face: ({ u, v }) => "g" + (Math.floor(u * 0.7 - v + 20) % 3 ? 4 : 3), bevel: 0.7 });
    s.oval(11.6, 6.6, 1.2, 1.3, "c"); s.dot(11.5, 6.5, "W");
  },
  torso: (s) => { s.fill("k", 3); s.chest("b"); s.plate([[7, 12.8], [15.6, 12.8], [13.6, 15.4], [11.6, 16.6], [9, 15.4]], "g", { face: 4, bevel: 0.8 }); s.dot(11.5, 15.5, "c5"); s.belt("g"); },
  hang: (s) => { s.tassets("g", 24.4, { a: 3, b: 4 }); s.tabard("b", 25.4, 1); },
  shoulder: (s) => { s.oval(5, 16.2, 2.6, 2, "b"); s.plate([[1, 14.4], [2.6, 11.2], [6.4, 10.8], [8.6, 13.4], [7.6, 15.6], [3, 16]], "g", { face: 4, bevel: 1 }); s.dot(5.5, 13.5, "c4"); s.dot(4.5, 13.5, "c5"); },
  far: (s) => { s.plate([[13.6, 15], [14.6, 12], [17.4, 12], [18, 14.8]], "g", { face: 3, bevel: 0.8 }); },
  arm: [[0.44, "b", { t: [5, 4, 2] }], [0.78, "g", { wide: 1, t: [5, 4, 2] }], [1, "g", { t: [5, 4, 3] }]],
  legs: [[0.32, "g", { t: [4, 3, 2] }], [0.5, "b", { t: [4, 3, 2] }], [0.64, "g", { wide: "front", t: [5, 4, 2] }], [0.86, "b", { t: [5, 4, 2] }], [1, "c", { t: [4, 3, 2] }]],
  behind: (s, sw) => { const u0 = 3.6 + sw(0.6) * 0.3, v0 = 20; for (let i = 0; i < 12; i++) { const a = (i / 12) * Math.PI * 2; s.spike([u0 + Math.cos(a) * 3.4, v0 + Math.sin(a) * 3.4], [u0 + Math.cos(a) * (i % 2 ? 5.4 : 6.6), v0 + Math.sin(a) * (i % 2 ? 5.4 : 6.6)], 1.1, "g", i % 2 ? 4 : 5); } s.oval(u0, v0, 4.2, 4.2, "g", { bulge: 0.6 }); s.oval(u0, v0, 2.8, 2.8, "b"); s.oval(u0, v0, 1.3, 1.3, "c"); },
});
