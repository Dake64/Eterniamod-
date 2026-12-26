// tools/armor-sets/lichregalia.js -- Lich Regalia, the top of the Mage.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// A crown of bone and cold fire: a dark indigo hood crowned with bone spikes, the middle one the
// tallest, cold fire burning between them; under it a skull's face with the same fire in its eyes; a
// collar of bone, a cyan phylactery at the heart; skeletal hands; a hem of cold fire; a torn cape.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ d: A.mat("16102C", "3C3068", "8478BC"), b: A.mat("5C4458", "CDBE9C", "FFFCEA"), c: A.mat("0A5C6C", "2CD8C4", "DCFFF4"), x: A.mat("0A0818", "181230", "2C2450") });

module.exports = A.set({
  name: "LichRegalia", main: "2A2440", accent: "60E8D0",
  helmItem: "LichRegaliaHood", bodyItem: "LichRegaliaRobe", legsItem: "LichRegaliaLeggings",
  pal,
  glow: "c", bare: "c",
  helm: (s) => {
    s.tufts([[[6.6, 6], [6.4, 1.2]], [[9.4, 6], [9.2, 0]], [[12, 6], [12, 0.8]]], "c", 1, 3);
    for (const [u, v, w] of [[5, 1.6, 1], [7.8, 0, 1.1], [10.8, -0.8, 1.2], [13.6, 1.8, 1]]) s.plate([[u - w, 7.4], [u - 0.3, v], [u + 0.5, v], [u + w, 7.4]], "b", { face: 4, bevel: 0.6 });
    s.plate([[3.6, 15.4], [3.4, 9], [6, 5.8], [12.6, 5.8], [14.8, 8.4], [14, 9.4], [8, 9.4], [7.6, 15.6]], "d", { face: ({ u }) => "d" + (u < 6.4 ? 3 : 4), bevel: 1 });
    s.plate([[7.8, 8.8], [14.6, 8.8], [15, 12], [13.6, 15.2], [9.2, 15.2]], "b", { face: 4, bevel: 0.9 });
    for (const u of [9.5, 10.5, 12.5, 13.5]) for (const v of [10.5, 11.5]) s.dot(u, v, "x1"); s.dot(10.5, 11.5, "c5"); s.dot(13.5, 11.5, "c5"); s.dot(10.5, 10.5, "c3"); s.dot(13.5, 10.5, "c3");
    s.dot(11.5, 12.5, "b2"); s.stroke([[9.5, 13.5], [13.5, 13.5]], "x1"); for (const u of [10.5, 12.5]) s.dot(u, 13.5, "b5"); s.stroke([[6, 7], [13.5, 7]], "b3");
  },
  torso: (s) => { s.fill("d", ({ u }) => "d" + (u < 9 ? 2 : 3)); s.oval(11.5, 16.8, 1.7, 1.8, "c"); s.dot(11.5, 16.5, "c6"); s.stroke([[8.5, 14.5], [10.5, 17.5]], "b4"); s.stroke([[14.5, 14.5], [12.5, 17.5]], "b3"); s.tube([[7, 13.4], [11.4, 14.6], [15.6, 13.2]], 0.8, "b"); s.tube([[5, 20], [15, 20]], 0.7, "b"); },
  shoulder: (s) => { s.spike([3, 13.6], [0.8, 8.6], 1.1, "b"); s.spike([5.6, 12.4], [5.8, 7.6], 1, "b", 5); s.oval(5, 14.4, 3, 2.6, "b"); s.dots("x1", [4.5, 14.5], [6.5, 14.5], [5.5, 16.5]); s.dots("c4", [4.5, 14.5], [6.5, 14.5]); },
  far: (s) => { s.spike([15, 14], [17.8, 9.4], 1, "b", 3); s.oval(15, 15, 1.7, 1.6, "b"); },
  arm: [[0.52, "d", { t: [4, 3, 2] }], [0.7, "b", { wide: 1 }], [1, "b", { t: [5, 4, 2] }]],
  skirt: { cloth: "d", hem: ["c", 1], front: "b4", flare: 1.8, feet: "b", waist: "x" },
  behind: (s, sw) => A.cloth(s, sw, { m: "d", hem: "c", top: 12.8, long: 27, wide: 4.6, x0: 5, torn: 2.8, hemRows: 1.6 }),
});
