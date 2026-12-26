// tools/armor-sets/salvager.js -- the Salvager, the Tech Summoner's first rung.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The scrapyard welder: a hazard-yellow welder's mask flipped down over the face, its dark lens lit by
// the arc's blue, strapped to a soot-black leather cap; a yellow chest plate in hazard stripes with a
// blue power cell; a shoulder plate bolted on; great welding gauntlets; and on the back, the scrap he
// swears he needs: a cog, a gas bottle and a claw arm folded over his shoulder.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ y: A.mat("6C3C08", "E8AC1C", "FFF48C"), k: A.mat("14141A", "34343E", "6C6C78"), l: A.mat("30201C", "6C4838", "B07C58"), i: A.mat("30384C", "8494A4", "ECF4F4"), c: A.mat("1474C4", "54D8FF", "F4FFFF"), r: A.mat("5C1410", "C83C24", "FF9864") });

module.exports = A.set({
  name: "Salvager", main: "C89A28", accent: "58D0FF",
  helmItem: "SalvagerMask", bodyItem: "SalvagerRig", legsItem: "SalvagerBoots",
  pal,
  glow: "c", bare: "c",
  helm: (s) => {
    s.oval(8.8, 8.6, 5, 5, "k"); s.stroke([[7.5, 4.5], [6.5, 8.5]], "k5"); s.tube([[4.2, 9.4], [9, 8.4]], 0.7, "l"); s.oval(8.2, 9, 1.4, 1.4, "i"); s.dot(7.5, 8.5, "i6");
    s.plate([[8.6, 5], [14.4, 4.2], [16.6, 6.6], [16.8, 12], [14.4, 16], [10.4, 15.6], [8.8, 12]], "y", { bevel: 1.1, face: 4 });
    s.plate([[10, 8.2], [16, 7.8], [16, 11.4], [10.2, 11.6]], "k", { face: 2, bevel: 0.5 }); s.plate([[11, 9], [15.4, 8.8], [15.4, 10.6], [11, 10.8]], "c", { face: 3, bevel: 0 }); s.dots("c6", [12.5, 9.5], [13.5, 9.5]);
    s.stroke([[10.5, 13.5], [11.5, 14.5]], "k2"); s.stroke([[12.5, 13.5], [13.5, 14.5]], "k2"); s.stroke([[10.5, 5.5], [13.5, 5.5]], "y6");
  },
  torso: (s) => { s.fill("k", 3); s.plate([[7.6, 13.4], [15.2, 13.4], [14.8, 18.8], [8, 18.8]], "y", { face: ({ u, v }) => (Math.floor(u + v) % 4 < 2 && v > 16.6 ? "k3" : "y4"), bevel: 0.7 }); s.oval(11.6, 15.4, 1.5, 1.4, "k"); s.dot(11.5, 15.5, "c6"); s.dots("c4", [10.5, 15.5], [12.5, 15.5]); s.belt("l"); s.dot(11.5, 19.5, "i5"); },
  hang: (s) => { s.plate([[8.2, 20.4], [14.2, 20.4], [13.8, 24.2], [8.6, 24.2]], "l", { face: 4, bevel: 0.8 }); s.dots("y4", [9.5, 22.5], [12.5, 22.5]); },
  shoulder: (s) => { s.plate([[1, 12.4], [3.4, 11], [8, 11.6], [8.6, 15.6], [6.6, 17], [1.6, 16.6]], "y", { face: ({ u, v }) => (Math.floor(u - v + 40) % 4 < 2 && v > 14.4 ? "k3" : "y4"), bevel: 0.9 }); s.dots("i6", [3.5, 12.5], [6.5, 12.5]); },
  far: (s) => { s.plate([[13.6, 12.6], [17.2, 12.8], [17.2, 16], [13.8, 16.4]], "y", { face: 3, bevel: 0.8 }); s.dot(15.5, 14.5, "k3"); },
  arm: [[0.42, "k", { t: [5, 4, 2] }], [0.5, "l", { t: [5, 4, 2] }], [0.82, "y", { wide: 1 }], [1, "y", { t: [4, 3, 2], wide: 1 }]],
  legs: [[0.34, "k", { t: [5, 4, 2] }], [0.44, "l", { t: [5, 4, 2] }], [0.56, "k", { t: [5, 4, 2] }], [0.66, "l", { t: [5, 4, 2] }], [0.84, "k", { t: [5, 4, 2] }], [1, "y", { wide: "front", t: [5, 4, 2] }]],
  behind: (s, sw) => { const k = sw(0.6) * 0.4; s.plate([[5, 15], [8, 14.4], [8, 24], [5, 24]], "k", { face: 4, bevel: 0.8 }); s.tube([[6.4, 16], [2.2 + k, 11.4], [3 + k, 6.6]], 0.8, "i"); s.oval(2.2 + k, 11.4, 1.3, 1.3, "y"); s.plate([[1.4 + k, 7.4], [0.2 + k, 4], [1.8 + k, 2.4], [2.2 + k, 5]], "i", { face: 5, bevel: 0.5 }); s.plate([[3.4 + k, 7.2], [5.6 + k, 4.6], [4.8 + k, 2.4], [3.4 + k, 4.8]], "i", { face: 4, bevel: 0.5 }); s.plate([[0.2, 17.4], [1.6, 16], [3.2, 16], [4.6, 17.4], [4.6, 25], [0.2, 25]], "r", { face: 4, bevel: 0.9 }); s.dot(2.5, 15.5, "i5"); s.stroke([[1.5, 20.5], [3.5, 20.5]], "y5"); },
});
