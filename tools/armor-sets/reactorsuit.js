// tools/armor-sets/reactorsuit.js -- the Reactor Suit, the Energy Gunner's second rung (the DISCHARGE).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// A pressurised suit in grey steel: a round helmet that is almost all one great green optic, an antenna
// with a light on its tip; a grey yoke with a reactor box glowing on the chest; round shoulder valves;
// heavy boots; and the twin tanks on his back, green light behind their glass, hoses to the helmet.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ s: A.mat("34424C", "A0B0B4", "F8FFFA"), t: A.mat("0C2C34", "24646C", "6CB4AC"), e: A.mat("0C7048", "3CF09C", "E8FFE8"), k: A.mat("0C141C", "24343C", "4C646C"), W: "FFFFFF" });

module.exports = A.set({
  name: "ReactorSuit", main: "2A4A5A", accent: "50FFC8",
  helmItem: "ReactorSuitHelm", bodyItem: "ReactorSuitChest", legsItem: "ReactorSuitGreaves",
  pal,
  glow: "eW", bare: "eW",
  helm: (s) => {
    s.tube([[4.6, 8], [3.4, 1.6]], 0.6, "s"); s.dot(3.5, 0.5, "W"); s.dots("e4", [2.5, 0.5], [4.5, 0.5], [3.5, 1.5]);
    s.oval(9.6, 9.4, 5.4, 5.4, "s"); s.oval(11.6, 9.8, 3.7, 3.7, "k"); s.oval(11.7, 9.8, 3.1, 3.1, "e"); s.dots("W", [10.5, 8.5], [11.5, 7.5]); s.stroke([[10.5, 11.5], [13, 11.5]], "e2");
    s.plate([[5.6, 13.4], [14.6, 13.4], [14, 15.6], [6.2, 15.6]], "k", { face: 3, bevel: 0.7 }); s.dots("s4", [7.5, 14.5], [9.5, 14.5], [11.5, 14.5]); s.oval(5.6, 9.8, 1.3, 1.5, "k");
  },
  torso: (s) => { s.fill("t", 3); s.plate([[6.8, 13], [15.6, 13], [15, 16], [8, 16]], "s", { face: 4, bevel: 0.8 }); s.plate([[9, 14.6], [14, 14.6], [14, 19], [9, 19]], "s", { face: 3, bevel: 0.7 }); s.oval(11.5, 16.8, 1.5, 1.5, "e"); s.dot(11.5, 16.5, "W"); s.belt("k", 19.8); },
  hang: (s) => { s.tassets("t", 23.6); s.dots("e4", [8.5, 22.5], [12.5, 22.5]); },
  shoulder: (s) => { s.oval(5, 14.2, 3.2, 3.2, "s"); s.ring(5, 14.2, 1.7, 0.6, "k3"); s.oval(5, 14.2, 1.1, 1.1, "e"); s.dot(4.5, 13.5, "W"); },
  far: (s) => { s.oval(15.4, 14.6, 2.1, 2.1, "s"); s.dot(15.5, 14.5, "e4"); },
  arm: [[0.46, "t", { t: [5, 4, 2] }], [0.56, "e", { t: [4, 3, 2] }], [0.78, "s", { wide: 1 }], [1, "s", { t: [4, 3, 2] }]],
  legs: [[0.44, "t", { t: [4, 3, 2] }], [0.54, "e", { t: [4, 3, 2] }], [0.68, "s", { wide: "both", t: [5, 4, 2] }], [1, "s", { wide: "both", t: [5, 3, 2] }]],
  behind: (s, sw, f) => { for (const u of [5.4, 2]) { s.plate([[u - 1.8, 12.4], [u - 1, 10.6], [u + 1, 10.6], [u + 1.8, 12.4], [u + 1.8, 22.6], [u + 1, 24.2], [u - 1, 24.2], [u - 1.8, 22.6]], "s", { face: 4, bevel: 0.9 }); s.plate([[u - 0.9, 14], [u + 1, 14], [u + 1, 21], [u - 0.9, 21]], "e", { bevel: 0, face: ({ v }) => "e" + (v < 15.5 ? 2 : v < 17 ? 5 : 3 + (Math.floor(v) % 2)) }); } s.tube([[2, 10.6], [2.4, 8.4], [5.4, 8.6]], 0.6, "k"); const b = (f * 2) % 6; s.dot(5.5, 20.5 - b, "W"); s.dot(1.5, 20.5 - ((b + 3) % 6), "W"); s.stroke([[1.5 + sw(1), 25.5], [2.5 + sw(1), 25.5]], "e3", { free: true }); },
});
