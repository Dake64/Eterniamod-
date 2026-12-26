// tools/armor-sets/emberweave.js -- Emberweave, the Mage's pre-Hardmode set.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// A robe that burns inside: an ember-red hood whose peak curls up into a living flame, its brim glowing
// like coals round the bare face; a robe of charred cloth split by glowing cracks; a coal on each
// shoulder still burning; a skirt eaten by fire at the hem, and a cape that ends in flames.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ r: A.mat("400C10", "B4341C", "FF9448"), y: A.mat("E05410", "FFB428", "FFF8B4"), k: A.mat("140C12", "342028", "645048"), W: "FFFFDC" });

module.exports = A.set({
  name: "Emberweave", main: "A03412", accent: "FFD060",
  helmItem: "EmberweaveHood", bodyItem: "EmberweaveRobe", legsItem: "EmberweaveLeggings",
  pal,
  glow: "yW", bare: "yW",
  helm: (s) => {
    s.plate([[14.4, 7.6], [11.6, 4.4], [8.8, 3.6], [6.6, 1.6], [6.4, -0.8], [3.4, 2.4], [3.8, 5.6], [3.6, 10], [4.4, 14.8], [9, 16], [14, 15.2], [14.8, 10]], "r", { bevel: 1.2, face: ({ u }) => "r" + (u < 7 ? 3 : 4) });
    s.leaf([5.4, 4], [6.6, -1], 1.2, "y", 4); s.leaf([4.4, 5], [2.4, 0.4], 1, "y", 3); s.dot(5.5, 2.5, "W");
    s.plate([[7.4, 7.4], [15.4, 7.4], [15.4, 14.6], [8.2, 14.6]], "y", { face: 3, bevel: 0 }); s.cut([[8.6, 8.4], [16, 8.4], [16, 13.8], [9.2, 13.8]]); s.dots("y5", [9.5, 7.5], [12.5, 7.5], [8.5, 11.5]);
    s.stroke([[5.5, 9.5], [6.5, 12.5]], "k3");
  },
  torso: (s) => { s.fill("k", 3); s.chest("r", 3); s.stroke([[9.5, 14.5], [10.5, 15.5], [10.5, 17.5]], "y4"); s.stroke([[13.5, 13.5], [12.5, 15.5], [13.5, 17.5]], "y3"); s.dot(10.5, 15.5, "W"); s.tube([[5, 19.4], [16, 19.4]], 0.9, "k"); s.dot(11.5, 19.5, "y5"); },
  shoulder: (s) => { s.plate([[1.6, 13.6], [3.4, 11.4], [7, 11.8], [8.2, 14.4], [6.8, 17], [2.6, 16.8]], "k", { face: 4, bevel: 1 }); s.stroke([[3.5, 13.5], [4.5, 14.5], [6.5, 13.5]], "y4"); s.stroke([[4.5, 14.5], [4.5, 16]], "y3"); s.leaf([4, 12.4], [2.2, 8.6], 0.9, "y", 4); },
  far: (s) => { s.oval(15, 14.8, 1.7, 1.7, "k"); s.dot(15.5, 14.5, "y4"); },
  arm: [[0.54, "r", { t: [4, 3, 2] }], [0.64, "y", { t: [4, 3, 2] }], [0.8, "k", { wide: 1, t: [5, 4, 2] }], [1, "k", { t: [4, 3, 2] }]],
  skirt: { cloth: "r", hem: ["y", 1], front: (i) => (i % 2 ? "y4" : "y3"), flare: 1.6, feet: "k", waist: "k" },
  behind: (s, sw) => { A.cloth(s, sw, { m: "r", hem: "k", top: 13, long: 23.4, wide: 3.6, x0: 5, torn: 1.4, hemRows: 2.4 }); [[1.8, 26.4], [3.8, 27.2], [6, 26]].forEach(([u, v], i) => s.leaf([u + 0.6 + sw(1), 22.4], [u + sw(1), v], 1, "y", i % 2 ? 4 : 3)); },
});
