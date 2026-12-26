// tools/armor-sets/marshal.js -- the Marshal, the Gunslinger's definitive rung (the CALLED SHOT).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The marshal: a tall pale hat with a gold band and the gold star standing on its crown; a bone-white
// duster under a gold harness, the badge where the straps cross; pale shoulders edged in gold; gold
// spurs; a long white coat behind him, edged in gold, that opens like a flag.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ w: A.mat("6C5C58", "DCD0B4", "FFFFF4"), g: A.mat("6C3810", "ECAC30", "FFF8B8"), b: A.mat("2C1C1C", "6C4838", "B48C64"), n: A.mat("1C1C34", "3C3C60", "7C7CA4"), W: "FFFFFF" });

module.exports = A.set({
  name: "Marshal", main: "D8CDB0", accent: "FFD050", hair: "hat",
  helmItem: "MarshalHat", bodyItem: "MarshalDuster", legsItem: "MarshalSpurs",
  pal,
  helm: (s) => {
    s.plate([[5.6, 7], [6, 0.8], [8.4, -0.8], [10, 0], [12, -0.8], [13.8, 1], [14.2, 7]], "w", { bevel: 1.1, face: 4 });
    s.tube([[5.4, 6.2], [14.2, 6.2]], 0.8, "g");
    s.plate([[0.2, 7.8], [4.6, 6.6], [15, 6.6], [19.6, 7.6], [15.6, 8.8], [4.6, 9]], "w", { face: 4, bevel: 0.7 });
    for (const [a, b] of [[10, 1.6], [12.2, 3.4], [11.4, 5.8], [8.6, 5.8], [7.8, 3.4]]) s.spike([10, 4], [a, b], 0.9, "g", 5); s.dot(10.5, 3.5, "W");
  },
  torso: (s) => { s.fill("n", 3); s.plate([[6.4, 13], [9.8, 13], [9.4, 20], [6, 20]], "w", { face: 4, bevel: 0.8 }); s.plate([[13.2, 13], [15.6, 13], [15.6, 20], [13.4, 20]], "w", { face: 4, bevel: 0.8 }); s.stroke([[8.5, 13.5], [14.5, 18.5]], "g4"); s.stroke([[14.5, 13.5], [8.5, 18.5]], "g4"); s.oval(11.6, 16, 1.5, 1.5, "g"); s.dot(11.5, 15.5, "W"); s.belt("g"); },
  hang: (s) => { s.coat("w", 26.4); s.stroke([[8.5, 21], [8.5, 25.5]], "g4"); s.stroke([[13.5, 21], [13.5, 25]], "g4"); },
  shoulder: (s) => { s.plate([[1.2, 13.8], [3, 11.6], [6.8, 11.6], [8.4, 13.8], [7.6, 16.6], [2.2, 16.6]], "w", { face: 4, bevel: 0.9 }); s.tube([[1.8, 16.4], [8, 16.4]], 0.6, "g"); s.dot(4.5, 13.5, "g5"); s.dots("g4", [3.5, 13.5], [5.5, 13.5], [4.5, 12.5], [4.5, 14.5]); },
  far: (s) => { s.plate([[13.8, 12.6], [17, 13], [17.4, 16], [13.8, 16.4]], "w", { face: 3, bevel: 0.8 }); s.stroke([[14, 16], [17, 15.6]], "g4"); },
  arm: [[0.62, "w", { t: [5, 4, 2] }], [0.78, "g", { wide: 1, t: [5, 4, 2] }], [1, "b", { t: [5, 4, 2] }]],
  legs: [[0.5, "n", { t: [5, 4, 2] }], [0.6, "g", { t: [5, 4, 2], wide: "front" }], [0.86, "b", { t: [5, 4, 2] }], [1, "g", { t: [5, 4, 2] }]],
  behind: (s, sw) => A.cloth(s, sw, { m: "w", hem: "g", top: 13, long: 27, wide: 4.6, x0: 5, hemRows: 1.4 }),
});
