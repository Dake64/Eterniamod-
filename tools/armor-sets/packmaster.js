// tools/armor-sets/packmaster.js -- the Packmaster, the Summoner's pre-Hardmode set.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The pack's keeper: a hide hood under a beast's bleached upper jaw worn as a visor, its fangs hanging
// over the brow, one horn sweeping back from the crown; a hide tunic under a thick collar of fur; a
// strap of red bead tokens; a fur shoulder; legs bound in bone wraps; and on the back a rolled hide
// with a drum of the pack tied over it, its bone rattles swinging.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ h: A.mat("341C18", "8C5434", "D49C60"), f: A.mat("3C2820", "98704C", "E8CC98"), b: A.mat("5C4844", "D8C4A0", "FFFCE8"), r: A.mat("5C1010", "D83C30", "FF9870"), k: A.mat("180E10", "3C2420", "644434") });

module.exports = A.set({
  name: "Packmaster", main: "7A6A4A", accent: "C05030",
  helmItem: "PackmasterHood", bodyItem: "PackmasterChest", legsItem: "PackmasterLeggings",
  pal,
  helm: (s) => {
    s.horn([[8, 6], [4.4, 4.6], [1.8, 1.6], [2.6, -0.8]], 1.4, "b"); s.dots("b2", [5.5, 4.5], [3.5, 3.5]);
    s.plate([[14, 7], [11, 4], [7, 4], [3.8, 7.6], [3.2, 12], [5, 15.4], [9, 16], [14, 15]], "h", { bevel: 1.2, face: ({ u }) => "h" + (u < 7 ? 3 : 4) }); s.face(8, 8.6, 16, 14.2);
    s.plate([[7, 8.4], [8, 4.6], [12, 3.8], [16, 5.4], [18.4, 7.4], [18, 9], [8.6, 9.2]], "b", { face: 4, bevel: 0.9 }); s.stroke([[10.5, 6.5], [11.5, 6.5]], "k1"); s.dot(17.5, 7.5, "k2");
    for (const u of [10.5, 13.5, 16.5]) { s.dot(u, 9.5, "b5"); } s.dot(16.5, 10.5, "b4");
  },
  torso: (s) => { s.fill("h", 3); s.stroke([[7.5, 14.5], [14, 18.5]], "k3"); s.dots("r4", [9.5, 15.5], [11.5, 16.5], [13.5, 17.5]); s.tufts([[[7.4, 13], [6.6, 16]], [[9.4, 13], [9, 16.4]], [[11.4, 13], [11.6, 16.8]], [[13.4, 13], [14.2, 16]], [[15, 12.8], [16.2, 15]]], "f", 1.2, 4); s.belt("k"); s.plate([[10.4, 18.8], [13, 18.8], [13, 20.6], [10.4, 20.6]], "b", { face: 5, bevel: 0.5 }); },
  hang: (s) => { s.lay((u, v) => (u > 6.4 && u < 14.6 && v > 20.4 && v < 22.6 + [1, 2.4, 0.4, 2, 1, 2.6, 0.6, 1.6][Math.floor(u) - 6] ? "h" + (Math.floor(u) % 3 ? 4 : 3) : "")); },
  shoulder: (s) => { s.tufts([[[3.2, 13], [0.2, 15]], [[3.6, 14.4], [1, 17.4]], [[4.8, 14.8], [3.6, 18.6]], [[6.2, 14.6], [6.2, 18.4]], [[7, 13.8], [8.4, 17]]], "f", 1.4, 4); s.oval(5, 13.2, 2.9, 2, "f"); s.dots("f5", [3.5, 12.5], [5.5, 12.5]); },
  far: (s) => { s.tufts([[[14.6, 13.6], [14.4, 17]], [[15.6, 13.2], [17.4, 16.4]]], "f", 1.2, 3); s.oval(15, 13.4, 1.7, 1.3, "f"); },
  arm: [[0.48, "h", { t: [5, 4, 2] }], [0.56, "b", { t: [5, 4, 3] }], [0.64, "k", { t: [5, 4, 3] }], [0.72, "b", { t: [5, 4, 3] }], [1, "h", { t: [4, 3, 2] }]],
  legs: [[0.36, "h", { t: [4, 3, 2] }], [0.46, "b", { t: [5, 4, 2] }], [0.56, "k", { t: [5, 4, 2] }], [0.66, "b", { t: [5, 4, 2] }], [0.76, "k", { t: [5, 4, 2] }], [1, "f", { wide: "front", t: [4, 3, 2] }]],
  behind: (s, sw) => { A.cloth(s, sw, { m: "h", top: 15, long: 24.6, wide: 3, x0: 5.4, torn: 2 }); const k = sw(0.6) * 0.4; s.oval(3.2 + k, 18, 3.4, 3.4, "r"); s.oval(3.2 + k, 18, 2.4, 2.4, "b"); s.dots("r3", [2.5 + k, 17.5], [3.5 + k, 18.5]); s.stroke([[1.5 + sw(1), 21.5], [1.5 + sw(1), 23.5]], "k3"); s.dot(1.5 + sw(1), 24.5, "b5"); s.stroke([[4.5 + sw(1), 21.5], [4.5 + sw(1), 22.5]], "k3"); s.dot(4.5 + sw(1), 23.5, "b5"); },
});
