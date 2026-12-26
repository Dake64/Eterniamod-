// tools/armor-sets/hawkeyegarb.js -- the Hawkeye Garb, the Archer's second Hardmode rung (the RHYTHM).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The hawk's eye: a green hood over a bare face, a gold monocle with a green lens on its chain; a tan
// leather vest with gold buttons; a feathered mantle on both shoulders, its feathers barred like a
// hawk's; and a short cloak made of the same long feathers.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ e: A.mat("0C3424", "2C8450", "9CDC74"), t: A.mat("4C2818", "B47C44", "F4CC88"), g: A.mat("6C3810", "ECAC30", "FFF8B8"), f: A.mat("40281C", "9C7448", "F0DCA8"), k: A.mat("0C1C14", "1C4030", "346848"), W: "E8FFD0" });

module.exports = A.set({
  name: "HawkeyeGarb", main: "3A6A4A", accent: "E8C040",
  helmItem: "HawkeyeGarbHood", bodyItem: "HawkeyeGarbChest", legsItem: "HawkeyeGarbLeggings",
  pal,
  helm: (s) => {
    s.plate([[14.6, 7], [12.6, 4], [9.6, 2.6], [7, 1], [5.8, 4.4], [4, 8], [4, 13], [6, 15.6], [14, 15.4], [15, 10]], "e", { bevel: 1.2, face: ({ u }) => "e" + (u < 7.4 ? 3 : 4) }); s.face(8, 8.2, 16, 14.2);
    s.stroke([[6.5, 5.5], [5.5, 12.5]], "e2"); s.stroke([[7.5, 8.5], [7.5, 12.5]], "g3"); s.stroke([[8.5, 7.5], [14, 6.5]], "g4");
    s.stroke([[13.5, 9.5], [13.5, 11.5]], "g5", { free: true }); s.dot(12.5, 10.5, "e5"); s.stroke([[12.5, 12.5], [10.5, 13.5]], "g4", { free: true });
  },
  torso: (s) => { s.fill("e", 3); s.plate([[7.6, 13.4], [15, 13.4], [14.6, 19], [8, 19]], "t", { face: 4, bevel: 0.9 }); s.stroke([[11.5, 13.5], [11.5, 18.5]], "t2"); s.dots("g5", [12.5, 14.5], [12.5, 16.5], [12.5, 18.5]); s.belt("k"); s.dot(11.5, 19.5, "g5"); s.dot(12.5, 19.5, "g4"); },
  hang: (s) => { s.coat("t", 24); },
  shoulder: (s) => { s.tufts([[[3.4, 13.4], [0.4, 16.4]], [[4.6, 14], [2.6, 18.4]], [[6, 14], [5, 18.8]], [[7, 13.6], [7.4, 18]]], "f", 1.3, 4); s.dots("f2", [2.5, 15.5], [3.5, 16.5], [5.5, 16.5], [7.5, 16.5]); s.oval(5, 13.2, 2.8, 1.9, "e"); s.dot(5.5, 13.5, "g5"); },
  far: (s) => { s.tufts([[[14.6, 14], [14.4, 17.6]], [[15.6, 13.6], [17, 17.4]]], "f", 1.1, 3); s.oval(15, 13.8, 1.6, 1.2, "e"); },
  arm: [[0.46, "e", { t: [5, 4, 2] }], [0.76, "t", { wide: 1 }], [1, "t", { t: [4, 3, 2] }]],
  legs: [[0.42, "e", { t: [4, 3, 2] }], [0.56, "g", { wide: "front", t: [5, 4, 2] }], [0.86, "t", { t: [5, 4, 2] }], [1, "t", { t: [4, 3, 2] }]],
  behind: (s, sw) => { [[1.4, 23.6], [3.2, 25], [5.2, 25.6], [7, 24.6]].forEach(([u, v], i) => s.leaf([5.4 + i * 0.6, 14], [u + sw(0.9), v], 1.7, "f", i % 2 ? 4 : 3)); [[0.4, 17.4], [1.4, 20], [3.6, 21.4], [6, 21]].forEach(([u, v], i) => s.leaf([5 + i * 0.6, 12.8], [u + sw(0.6), v], 1.7, "e", i % 2 ? 4 : 3)); },
});
