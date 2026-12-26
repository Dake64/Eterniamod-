// tools/armor-sets/boundless.js -- Boundless, the Infinity Mage's definitive rung.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The overload: a ring of light turning over the head and a white circlet with a four-pointed star; a
// white high collar over a robe of night sky; a white mantle edged in blue; rings of light round both
// wrists; and a cape cut out of the night itself, full of stars, that ends in light.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ u: A.mat("101858", "3450C8", "8CB8FF"), w: A.mat("7078B4", "D8E0FF", "FFFFFF"), n: A.mat("080C2C", "181C5C", "343C94"), h: A.mat("5CA8FF", "C8F0FF", "FFFFFF") });
const star = (u, v) => { const n = (Math.floor(u) * 7 + Math.floor(v) * 13) % 19; return n === 3 ? "h4" : n === 11 ? "h2" : ""; };

module.exports = A.set({
  name: "Boundless", main: "6A80E0", accent: "C8D4FF", hair: "full",
  helmItem: "BoundlessCrown", bodyItem: "BoundlessRobe", legsItem: "BoundlessLeggings",
  pal,
  glow: "h", bare: "h",
  helm: (s) => {
    s.stroke([[4.5, 1.5], [5.5, 0.5], [8.5, 0.5], [13.5, 0.5], [14.5, 1.5]], "h3", { free: true }); s.stroke([[3.5, 1.5], [3.5, 2.5], [5.5, 3.5], [13.5, 3.5], [15.5, 2.5], [15.5, 1.5]], "h5", { free: true });
    s.tube([[4.6, 8.2], [9.8, 7], [15, 8.2]], 0.8, "w"); s.stroke([[12.5, 5.5], [12.5, 9.5]], "h4", { free: true }); s.stroke([[10.5, 7.5], [14.5, 7.5]], "h4", { free: true }); s.dot(12.5, 7.5, "h6");
  },
  torso: (s) => { s.fill("n", (q) => star(q.u, q.v) || "n3"); s.plate([[6.8, 11.6], [9, 13], [11.6, 15.6], [14, 13], [16, 11.8], [15.6, 15], [11.6, 18], [7.4, 15.4]], "w", { face: 4, bevel: 0.7 }); s.oval(11.6, 17.4, 1, 1, "h"); s.belt("w"); },
  shoulder: (s) => { s.plate([[0.8, 15.4], [2, 12], [5, 10.8], [8.4, 12.6], [8.8, 15.6], [5, 17.4]], "w", { face: 4, bevel: 1 }); s.stroke([[1.5, 15.5], [4.5, 16.5], [8, 15.5]], "u4"); s.stroke([[4.5, 12.5], [4.5, 14.5]], "h4"); s.stroke([[3.5, 13.5], [5.5, 13.5]], "h4"); },
  far: (s) => { s.plate([[13.6, 12.6], [17, 12.4], [18, 15.6], [13.8, 16.4]], "w", { face: 3, bevel: 0.8 }); s.stroke([[14, 16], [17, 15.6]], "u4"); },
  arm: [[0.5, "w", { t: [5, 4, 3] }], [0.6, "u", { t: [5, 4, 2] }], [0.7, "h", { t: [5, 4, 3], wide: 1 }], [0.82, "u", { t: [5, 4, 2] }], [1, "w", { t: [5, 4, 2] }]],
  skirt: { cloth: "u", hem: ["w", 1], front: (i) => (i % 2 ? "h4" : "w4"), flare: 2, feet: "w", waist: "w" },
  behind: (s, sw) => { A.cloth(s, sw, { m: "n", hem: "h", top: 12.6, long: 27, wide: 5, x0: 5, hemRows: 1.2 }); for (let y = 0; y < A.K.H; y++) for (let x = 0; x < A.K.W; x++) { const i = y * A.K.W + x, k = s.g.k[i]; if (k && k[0] === "n") { const t = star(x - Math.round(sw(y / 27)), y); if (t) s.g.k[i] = t; } } },
});
