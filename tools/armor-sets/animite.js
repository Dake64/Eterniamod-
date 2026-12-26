// tools/armor-sets/animite.js -- the Animite set, tier 2 soul-metal (mid pre-Hardmode). Redrawn
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// Brass, the first metal with shine: a legionary of the Soul. An open brass galea under a great fan of
// ivory horsehair that runs from brow to nape, a lit rune on the brow; a brass muscle cuirass with an
// ivory rune; leather straps with brass tips over the thighs; ivory laurel at the shoulder; a red
// soldier's cloak pinned on one side.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ g: A.mat("54280E", "C88828", "FFE68C"), v: A.mat("6C5648", "E0D0AC", "FFFFF0"), l: A.mat("341818", "84482C", "D08C54"), r: A.mat("3C0C18", "A02C30", "EC7450"), W: "BFFFF4", k: A.mat("1C1014", "3A2420", "6A4834") });

module.exports = A.set({
  name: "Animite",
  helmItem: "AnimiteHelm", bodyItem: "AnimiteChest", legsItem: "AnimiteGreaves",
  pal,
  glow: "W", bare: "W",
  helm: (s) => {
    s.lay((u, v) => { const du = u - 8.6, dv = v - 8, q = Math.hypot(du / 1.15, dv), a = Math.atan2(dv, du); return q > 4.6 && q < 7.8 && a > -Math.PI - 0.1 && (a < -0.75 || a > 2.5) ? "v" + (q > 6.8 ? 5 : Math.floor((a + 6) * 5) % 2 ? 4 : 2) : ""; });
    s.oval(9.6, 9.2, 4.6, 4.8, "g"); s.face(8.6, 9, 15.8, 14);
    s.plate([[6, 9.4], [9.4, 9.4], [9.8, 13.6], [7.6, 14.6], [6, 13]], "g", { face: 4, bevel: 0.8 });
    s.tube([[5.4, 8.6], [10, 7.8], [15, 8.8]], 0.8, "v"); s.dot(12.5, 8.5, "W");
  },
  torso: (s) => { s.fill("l", 3); s.chest("g"); s.stroke([[11.5, 14.5], [11.5, 17.5]], "g2"); s.stroke([[9.5, 15.5], [10.5, 15.5]], "v5"); s.stroke([[12.5, 15.5], [13.5, 15.5]], "v5"); s.dot(11.5, 15.5, "W"); s.belt("k"); s.dot(11.5, 19.5, "g5"); },
  hang: (s) => { for (const [u, t] of [[6.8, 3], [9, 4], [11.2, 3], [13.4, 4]]) { s.plate([[u, 20.4], [u + 1.9, 20.4], [u + 1.9, 24.4], [u, 24.4]], "l", { face: t, bevel: 0.6 }); s.dot(Math.floor(u) + 1.5, 23.5, "g5"); } },
  shoulder: (s) => { for (const [v, r] of [[16.4, 2.3], [14.8, 2.8], [13, 2.9]]) s.oval(5, v, r, 1.9, "g"); s.dots("v5", [3.5, 12.5], [4.5, 11.5]); },
  far: (s) => { s.oval(15.2, 15.6, 1.7, 1.3, "g"); s.oval(15.2, 14.2, 1.9, 1.4, "g"); },
  arm: [[0.44, "l", { t: [5, 4, 2] }], [0.56, "v", { t: [5, 4, 3], wide: 1 }], [0.78, "g", { wide: 1 }], [1, "g", { t: [4, 3, 2] }]],
  legs: [[0.36, "l", { t: [4, 3, 2] }], [0.54, "g", { wide: "front" }], [0.82, "g", { t: [5, 4, 2] }], [1, "l", { t: [4, 3, 2] }]],
  behind: (s, sw) => A.cloth(s, sw, { m: "r", top: 13, long: 24.6, wide: 3.4, x0: 5, torn: 0 }),
});
