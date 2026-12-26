// tools/armor-sets/attuner.js -- Attuner, the Elementalist's first rung.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The wanderer: an ivory headcloth wound in bands with a sky stone at the brow, two feathers standing
// in it and its long tail blowing behind; an ivory mantle over an ochre robe with a sky-blue sash;
// the four elements as beads on a cord; a rolled map and a staff of driftwood across the back.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ i: A.mat("6C5448", "DCCCA8", "FFFFF0"), o: A.mat("4C240C", "C07C30", "F8C878"), s: A.mat("1C5C9C", "4CC0F4", "E8FFFF"), w: A.mat("3C201C", "84583C", "C89C6C"), f: "FF6E32", b: "4696FF", g: "96F0AA", e: "D2A064" });

module.exports = A.set({
  name: "Attuner", main: "B8864A", accent: "3AC0E8", hair: "hat",
  helmItem: "AttunerWrap", bodyItem: "AttunerMantle", legsItem: "AttunerLeggings",
  pal,
  glow: "s", bare: "s",
  helm: (s) => {
    s.leaf([7, 5.4], [3.4, -1], 1.4, "s", 4); s.leaf([8.4, 5], [7, -1.2], 1.3, "i", 4); s.dot(4.5, 1.5, "s2"); s.dot(7.5, 1.5, "o3");
    s.oval(9.6, 6.6, 5.4, 3.6, "i"); for (const [a, b] of [[[5.5, 7.5], [12.5, 3.5]], [[8.5, 8.5], [14.5, 5.5]]]) s.stroke([a, b], "i2"); s.stroke([[6.5, 5.5], [10.5, 3.5]], "i5");
    s.oval(12.6, 6.8, 1.5, 1.6, "o"); s.oval(12.6, 6.8, 1, 1.1, "s"); s.dot(12.5, 6.5, "s6");
    s.plate([[4.2, 7.4], [6.8, 8.6], [6, 13], [4.4, 16], [3, 13]], "i", { face: 3, bevel: 0.8 });
  },
  torso: (s) => { s.fill("o", 3); s.plate([[6.4, 12.8], [16, 12.8], [15, 15.6], [11.6, 17.2], [8, 15.8]], "i", { face: 4, bevel: 0.9 }); s.dot(9.5, 16.5, "f"); s.dot(10.5, 17.5, "g"); s.dot(12.5, 17.5, "b"); s.dot(13.5, 16.5, "e"); s.dot(11.5, 14.5, "s5"); s.belt("s", 19.6, 0.9); },
  hang: (s) => { s.plate([[8, 20], [10, 20], [9.8, 25], [8, 24]], "s", { face: 3, bevel: 0.7 }); },
  shoulder: (s) => { s.plate([[1.2, 16], [2.8, 12.4], [6.6, 11.8], [8.6, 14.4], [8, 17], [4.6, 17.8]], "i", { face: 4, bevel: 1 }); s.stroke([[2.5, 16.5], [4.5, 17], [7.5, 16.5]], "o4"); s.dot(4.5, 14.5, "s5"); },
  far: (s) => { s.plate([[13.6, 13], [16.8, 13.2], [17.4, 16.4], [13.8, 16.8]], "i", { face: 3, bevel: 0.8 }); },
  arm: [[0.54, "i", { t: [5, 4, 3] }], [0.64, "s", { t: [4, 3, 2] }], [0.8, "o", { wide: 1, t: [5, 4, 2] }], [1, "o", { t: [4, 3, 2] }]],
  skirt: { cloth: "o", hem: ["i", 1], front: "i4", flare: 1.6, feet: "w", waist: "s" },
  behind: (s, sw) => { s.tube([[0.6, 2.4], [2.6, 12], [6.4, 26]], 0.8, "w"); s.oval(0.8, 2.4, 1.2, 1.4, "w"); s.dot(0.5, 1.5, "s4"); s.plate([[4.6, 9], [6, 11], [2 + sw(1), 17.6], [0.4 + sw(1), 20.4], [0.6 + sw(0.7), 15]], "i", { face: 4, bevel: 0.9 }); s.tube([[1.6, 21], [7, 18.4]], 1.2, "o"); s.dot(1.5, 20.5, "o5"); },
});
