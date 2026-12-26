// tools/armor-sets/nullsteel.js -- the Nullsteel set, tier 5 soul-metal (after the mechanical bosses).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// Steel of the void with aged brass: a smooth closed helm split from crown to visor by a glowing
// crack, a tall brass blade for a crest; a void cuirass cracked open across the chest; pauldrons
// of folded void plate edged in brass, a slit of light in each; and shards of broken steel that hang
// in the air behind the back, held by the same violet light.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ n: A.mat("120C28", "443470", "A48CD8"), g: A.mat("4C2C18", "B88844", "F8E4A0"), v: A.mat("5C18B0", "B454FF", "F0C8FF"), k: A.mat("0A0618", "1E1438", "3C2C60"), W: "FFFFFF" });

module.exports = A.set({
  name: "Nullsteel", main: "3A2A58", accent: "B060FF",
  helmItem: "NullsteelHelm", bodyItem: "NullsteelChest", legsItem: "NullsteelGreaves",
  pal,
  glow: "vW", bare: "vW",
  helm: (s) => {
    s.plate([[12.6, 5.4], [9.6, 2.4], [5, 0.4], [-0.4, -0.6], [2.6, 2.6], [5.4, 6.4]], "g", { face: 4, bevel: 0.7 }); s.stroke([[3.5, 1.5], [10.5, 4.5]], "g2");
    s.plate([[7.2, 4.6], [11.6, 4.2], [14.8, 7.6], [15, 11.4], [12.4, 15.4], [7.6, 14.8], [4.8, 11.6], [5, 7.4]], "n", { bevel: 1.2, face: ({ u }) => "n" + (u < 9 ? 4 : 3) });
    s.stroke([[9.5, 5], [10.5, 6.5], [9.5, 7.5], [10.5, 9]], "v4");
    s.plate([[8.4, 9.2], [15.2, 8.8], [15, 11.8], [8.8, 12]], "g", { face: 3, bevel: 0.5 }); s.plate([[9.2, 9.8], [15, 9.6], [15, 11.2], [9.4, 11.2]], "k", { face: 1, bevel: 0 }); s.stroke([[10.5, 10.5], [14, 10.5]], "v4"); s.dot(12.5, 10.5, "W");
    s.plate([[10.6, 12.6], [13.6, 12.4], [12.4, 15.2], [11, 15]], "g", { face: 4, bevel: 0.6 });
  },
  torso: (s) => { s.fill("k", 3); s.chest("n"); s.stroke([[7.5, 13.5], [14.5, 13.5]], "g4"); s.stroke([[9.5, 14.5], [10.5, 16.5], [12.5, 15.5], [13.5, 17.5]], "v4"); s.dot(11.5, 16.5, "W"); s.belt("g"); s.dot(11.5, 19.5, "v5"); },
  hang: (s) => { s.tassets("n", 24.4); s.stroke([[7.5, 23.5], [9.5, 23.5]], "g4"); s.stroke([[12.5, 23.5], [13.5, 23.5]], "g4"); },
  shoulder: (s) => { s.plate([[2, 15], [7.8, 15], [7, 17.8], [3, 17.6]], "n", { face: 3, bevel: 0.7 }); s.plate([[0.6, 11], [5, 10.4], [8.6, 13], [8, 15.8], [2, 15.8]], "n", { face: 4, bevel: 1 }); s.tube([[1.4, 15.8], [8, 15.8]], 0.55, "g"); s.stroke([[3.5, 12.5], [6, 13.5]], "v4"); },
  far: (s) => { s.plate([[13.8, 13], [18.4, 11.4], [17.4, 15.8], [13.8, 16]], "n", { face: 3, bevel: 0.9 }); s.stroke([[14, 15.5], [17, 15.5]], "g3"); },
  arm: [[0.42, "n", { t: [5, 4, 2] }], [0.54, "g", { t: [5, 4, 2], wide: 1 }], [0.8, "n", { wide: 1, t: [5, 4, 2] }], [1, "k", { t: [5, 4, 3] }]],
  legs: [[0.32, "n", { t: [4, 3, 2] }], [0.52, "g", { wide: "front" }], [0.72, "v", { t: [5, 4, 3] }], [0.84, "n", { t: [5, 4, 2] }], [1, "g", { t: [4, 3, 2] }]],
  behind: (s, sw) => { [[1.6, 7.4, 1.4, 3], [2.2, 21.4, 1.9, 3.6], [5.2, 25, 1.2, 2.4]].forEach(([u, v, a, b], i) => { const x = u + sw(i / 5) * 0.8, y = v + (i % 2 ? 1 : -1) * sw(0.9) * 0.5; s.plate([[x, y - b], [x + a, y], [x - 0.2, y + b], [x - a, y + 0.4]], "n", { face: 4, bevel: 0.5 }); s.dot(x, y, "v4"); }); },
});
