// tools/armor-sets/rampart.js -- Rampart, the Guardian's definitive rung (Beetle Husk + Nullsteel).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The wall: a dark iron bucket helm crowned with battlements, a flat steel rim wider than the crown and
// the Guard's blue light burning in a cross for its visor; a dark breastplate with the same cross; a
// little tower with a lit arrow slit on each shoulder; and a piece of the wall itself on the back.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ i: A.mat("141A34", "44527C", "94A8D4"), s: A.mat("3C4458", "A4B0BC", "FFFFFF"), g: A.mat("6C3C14", "D89C3C", "FFE8A0"), c: A.mat("1C3CA0", "4C98FF", "D4F4FF"), k: A.mat("0C0E18", "1C2234", "343E54"), W: "FFFFFF" });

module.exports = A.set({
  name: "Rampart", main: "3A3F4A", accent: "96C8FF",
  helmItem: "RampartHelm", bodyItem: "RampartChest", legsItem: "RampartGreaves",
  pal,
  glow: "cW", bare: "cW",
  helm: (s) => {
    for (const u of [4, 9, 14]) s.plate([[u, 0.4], [u + 2, 0.4], [u + 2, 5], [u, 5]], "s", { face: 5, bevel: 0.4 });
    s.plate([[4.2, 4], [15.8, 4], [14.8, 14.8], [5.2, 14.8]], "i", { bevel: 1.1, face: ({ u }) => "i" + (u < 8 ? 4 : 3) });
    s.plate([[3.2, 6.6], [16.6, 6.6], [16.2, 8.6], [3.6, 8.6]], "s", { face: 4, bevel: 0.7 }); s.dots("g4", [5.5, 7.5], [8.5, 7.5], [11.5, 7.5], [14.5, 7.5]);
    s.plate([[8.6, 9], [15, 9], [15, 14.4], [8.6, 14.4]], "k", { face: 1, bevel: 0 }); s.stroke([[9.5, 10.5], [14, 10.5]], "c4"); s.stroke([[12.5, 9.5], [12.5, 13.5]], "c4"); s.dot(12.5, 10.5, "W"); s.dot(9.5, 10.5, "c3"); s.dot(12.5, 13.5, "c3");
  },
  torso: (s) => { s.fill("k", 3); s.chest("i"); for (const u of [7.6, 10.2, 12.8]) s.plate([[u, 12.6], [u + 1.8, 12.6], [u + 1.8, 14.6], [u, 14.6]], "s", { face: 4, bevel: 0.5 }); s.stroke([[11.5, 15.5], [11.5, 18.5]], "c4"); s.stroke([[10, 16.5], [13, 16.5]], "c4"); s.dot(11.5, 16.5, "W"); s.belt("g", 19.8); },
  hang: (s) => { s.tassets("s", 24.4, { a: 3, b: 4 }); },
  shoulder: (s) => { for (const u of [0.4, 6.4]) s.plate([[u, 9.4], [u + 2, 9.4], [u + 2, 12], [u, 12]], "s", { face: 4, bevel: 0.5 }); s.plate([[1, 11.4], [8.4, 11.4], [7.8, 17], [1.8, 17]], "i", { face: 4, bevel: 1 }); s.stroke([[4.5, 13.5], [4.5, 15.5]], "c4"); s.dot(4.5, 14.5, "W"); },
  far: (s) => { s.plate([[13.8, 12.6], [18.2, 12.6], [17.6, 16.4], [13.8, 16.4]], "i", { face: 3, bevel: 0.8 }); for (const u of [14.2, 16.8]) s.plate([[u, 11], [u + 1.4, 11], [u + 1.4, 13], [u, 13]], "s", { face: 3, bevel: 0.4 }); },
  arm: [[0.44, "i", { t: [5, 4, 2] }], [0.8, "s", { wide: 1 }], [1, "s", { t: [4, 3, 2] }]],
  legs: [[0.32, "k", { t: [5, 4, 2] }], [0.52, "s", { wide: "front" }], [0.72, "c", { t: [5, 4, 3] }], [0.84, "i", { t: [5, 4, 2], wide: "both" }], [1, "s", { t: [4, 3, 2] }]],
  behind: (s, sw) => { const k = sw(0.6) * 0.3; for (const u of [0.2, 3.4, 6.6]) s.plate([[u + k, 10.4], [u + 2.2 + k, 10.4], [u + 2.2 + k, 14], [u + k, 14]], "s", { face: 3, bevel: 0.6 }); s.plate([[0.2 + k, 12.6], [9.4 + k, 12.6], [9 + k, 24.6], [0.6 + k, 24.6]], "i", { bevel: 1, face: ({ u, v }) => "i" + (Math.floor(v) % 3 === 0 || (Math.floor(u + (Math.floor(v / 3) % 2) * 2) % 4 === 0) ? 2 : 4) }); s.stroke([[3.5 + k, 15.5], [3.5 + k, 21.5]], "c4"); s.stroke([[1.5 + k, 17.5], [5.5 + k, 17.5]], "c4"); s.dot(3.5 + k, 17.5, "W"); },
});
