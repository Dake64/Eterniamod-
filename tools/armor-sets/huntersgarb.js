// tools/armor-sets/huntersgarb.js -- the Hunter's Garb, the Ranger's pre-Hardmode set.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// A hunting coat and olive canvas, no metal: a canvas hood with a green feather, the face bare; a
// tunic crossed by a quiver strap; a stitched leather shoulder; and the quiver itself, slung on the
// back with three arrows standing out of it; tall leather boots.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ o: A.mat("2C3018", "78803C", "C8CC74"), l: A.mat("3C1C14", "965C30", "E0A460"), f: A.mat("0C4C30", "3CB464", "C4F89C"), a: A.mat("5C4438", "D0B48C", "FFF8E0"), k: A.mat("1C1810", "3C3C20", "646438") });

module.exports = A.set({
  name: "HuntersGarb", main: "6A5432", accent: "8A9A48",
  helmItem: "HuntersGarbHood", bodyItem: "HuntersGarbChest", legsItem: "HuntersGarbLeggings",
  pal,
  helm: (s) => {
    s.plate([[13.8, 6], [10.4, 3.4], [6.8, 3.6], [3.4, 7.6], [2.8, 11], [4.4, 14.8], [9, 15.6], [14, 14.8], [14.8, 9]], "o", { bevel: 1.2, face: ({ u }) => "o" + (u < 7 ? 3 : 4) }); s.face(8, 8, 16, 14);
    s.stroke([[5.5, 7.5], [5.5, 12.5]], "o2"); s.stroke([[8.5, 7.5], [13.5, 6.5]], "l4"); s.stroke([[7.5, 8.5], [7.5, 11.5]], "l3");
    s.leaf([8.4, 7], [2.4, 0.4], 1.5, "f", 4); s.stroke([[7.5, 6], [3.5, 1.5]], "f2");
  },
  torso: (s) => { s.fill("o", 3); s.stroke([[11.5, 14.5], [11.5, 18.5]], "o2"); s.dots("o5", [13.5, 15.5], [13.5, 16.5]); s.tube([[7, 13], [14.6, 18.8]], 0.8, "l"); s.belt("l"); s.dot(12.5, 19.5, "a5"); },
  hang: (s) => { s.coat("o", 24.4); s.plate([[7.4, 20], [10, 20], [9.8, 22.6], [7.6, 22.4]], "l", { face: 4, bevel: 0.7 }); },
  shoulder: (s) => { s.plate([[2, 12.4], [6.6, 11.8], [8, 14.4], [6.8, 16.8], [2.6, 16.4]], "l", { face: 4, bevel: 1 }); s.dots("a5", [3.5, 15.5], [5.5, 15.5], [3.5, 13.5]); },
  far: (s) => { s.oval(15, 14.8, 1.6, 1.6, "l"); },
  arm: [[0.46, "o", { t: [5, 4, 2] }], [0.74, "l", { wide: 1 }], [1, "l", { t: [4, 3, 2] }]],
  legs: [[0.44, "k", { t: [5, 4, 3] }], [0.56, "l", { wide: "front", t: [5, 4, 2] }], [1, "l", { t: [4, 3, 2] }]],
  behind: (s, sw) => { const k = sw(0.5) * 0.4; for (const [u, v] of [[0.8, 7.2], [3, 6], [5, 7]]) { s.stroke([[u + 0.6 + k, v + 2], [u + 1.6 + k, 14]], "a3", { free: true }); s.leaf([u + 0.8 + k, v + 3.4], [u + k, v], 1, "f", 4); } s.plate([[0.6 + k, 11.6], [6 + k, 10.6], [8, 22], [4.4, 23]], "l", { face: 4, bevel: 1 }); s.stroke([[1.5 + k, 13.5], [6 + k, 12.5]], "a4"); s.stroke([[3.5, 21], [7, 20]], "a3"); },
});
