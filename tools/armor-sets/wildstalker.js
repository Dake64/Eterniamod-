// tools/armor-sets/wildstalker.js -- the Wildstalker, the Beast Tamer's first rung.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// A wolf pelt worn as a hood: the wolf's grey head on top of the hunter's, both ears still up, its red
// eye open, the snout jutting over the brow with the fangs showing; the pelt hanging down the back
// with its tail; a moss-green coat under a fur collar with a red claw on a cord; fur at the shoulder,
// the cuffs and the boots.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ w: A.mat("28303C", "7C8898", "E0E8EC"), m: A.mat("1C3018", "587C38", "A8C868"), l: A.mat("301814", "744428", "BC8450"), b: A.mat("6C5C54", "E4D8BC", "FFFFF0"), k: A.mat("0C1014", "20262C", "404850"), R: "FF4838" });

module.exports = A.set({
  name: "Wildstalker", main: "4E5A3A", accent: "D04A2A",
  helmItem: "WildstalkerHood", bodyItem: "WildstalkerCoat", legsItem: "WildstalkerBoots",
  pal,
  glow: "R", bare: "R",
  helm: (s) => {
    s.plate([[4.4, 5.8], [4, -0.4], [8, 3.6]], "w", { face: 3, bevel: 0.8 }); s.dot(5.5, 3.5, "l4");
    s.plate([[8.4, 4.6], [9, -0.6], [12, 4.2]], "w", { face: 4, bevel: 0.8 }); s.dots("l4", [9.5, 2.5], [9.5, 3.5]);
    s.plate([[3.6, 15.6], [2.4, 10], [4, 5.6], [8, 3.6], [12.4, 4], [15.4, 6], [19, 7.4], [19, 9.2], [14.6, 9.8], [8.2, 9.4], [7.4, 14.6], [5.6, 16.4]], "w", { bevel: 1.1, face: ({ u }) => "w" + (u < 6.4 ? 3 : 4) });
    s.dot(18.5, 7.5, "k1"); s.dot(11.5, 6.5, "R"); s.dot(12.5, 6.5, "R"); s.stroke([[11.5, 5.5], [13.5, 5.5]], "k3"); s.dots("b6", [12.5, 9.5], [14.5, 9.5], [16.5, 9.5]); s.dot(16.5, 10.5, "b4"); s.dot(12.5, 10.5, "b4"); s.stroke([[5.5, 8.5], [4.5, 12.5]], "w2");
  },
  torso: (s) => { s.fill("m", 3); s.stroke([[11.5, 16.5], [11.5, 18.5]], "m1"); s.tufts([[[7.4, 13], [6.8, 15.8]], [[9.4, 13], [9.4, 16]], [[11.4, 13], [11.4, 16.4]], [[13.4, 13], [13.8, 15.8]], [[15, 12.8], [16, 15]]], "w", 1.2, 4); s.dot(12.5, 17.5, "R"); s.dot(12.5, 16.5, "b5"); s.belt("l"); s.dot(11.5, 19.5, "b5"); },
  hang: (s) => { s.coat("m", 24.6, { a: 3, b: 4 }); },
  shoulder: (s) => { s.tufts([[[3.2, 13], [0.2, 15]], [[3.6, 14.4], [1, 17.6]], [[4.8, 14.8], [3.8, 18.8]], [[6.2, 14.6], [6.4, 18.4]], [[7, 13.8], [8.6, 16.6]]], "w", 1.4, 4); s.oval(5, 13.2, 2.9, 2, "w"); },
  far: (s) => { s.tufts([[[14.6, 13.6], [14.4, 17]], [[15.6, 13.2], [17.4, 16.4]]], "w", 1.2, 3); s.oval(15, 13.4, 1.7, 1.3, "w"); },
  arm: [[0.54, "m", { t: [5, 4, 2] }], [0.78, "w", { wide: 1, t: [5, 4, 2] }], [1, "l", { t: [5, 4, 2] }]],
  legs: [[0.46, "l", { t: [4, 3, 2] }], [0.66, "w", { wide: "both", t: [5, 4, 2] }], [0.88, "l", { t: [4, 3, 2] }], [1, "w", { t: [4, 3, 2] }]],
  behind: (s, sw) => { A.cloth(s, sw, { m: "w", top: 13, long: 21.6, wide: 3.6, x0: 5, torn: 2.4 }); s.tube([[4.6, 20], [2.4 + sw(0.8) * 0.8, 23], [0.8 + sw(1) * 1.2, 26.6]], [[0, 1.1], [4, 1.6], [8, 0.4]], "w"); },
});
