// tools/armor-sets/ironchain.js -- Ironchain, the Fighter's second Hardmode rung (Hallowed).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// Mail and coif in dark warm iron: a conical cap with a nasal bar over a mail coif that wraps the face;
// a mail shirt under a rust gorget, a crimson tabard; rust plates over mail shoulders; rust bracers;
// and the chain he takes his name from, wound over the back and hanging in heavy links.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ m: A.mat("241E28", "5C5058", "A89C98"), i: A.mat("2E2830", "867870", "E8DCC8"), u: A.mat("40180C", "A8502C", "F09C5C"), r: A.mat("34081C", "A01C34", "E85C5C") });
const mail = ({ u, v }) => "m" + ((Math.floor(u) + Math.floor(v)) % 2 ? 4 : 2);

module.exports = A.set({
  name: "Ironchain", main: "5A4E48", accent: "E03848",
  helmItem: "IronchainHelm", bodyItem: "IronchainChest", legsItem: "IronchainGreaves",
  pal,
  helm: (s) => {
    s.lay((u, v) => (Math.hypot((u - 9.6) / 4.9, (v - 10.6) / 5.2) < 1 ? mail({ u, v }) : "")); s.plate([[5.4, 12], [14, 12.6], [14.6, 15.6], [4, 15.6]], "m", { face: mail, bevel: 0 });
    s.face(8, 8, 16, 14.2);
    s.plate([[9.6, 0], [14.6, 8.4], [4.8, 8.4]], "i", { bevel: 1, face: ({ u }) => "i" + (u < 9 ? 5 : u < 11 ? 4 : 2) });
    s.tube([[4.6, 8.6], [15, 8.6]], 0.7, "u"); s.stroke([[13.5, 9.5], [13.5, 10.5]], "i5", { free: true }); s.dot(9.5, 0.5, "u5");
  },
  torso: (s) => { s.fill("m", (q) => mail(q)); s.plate([[7, 13], [15.4, 13], [14.4, 15.6], [8.4, 15.6]], "u", { face: 3, bevel: 0.8 }); s.belt("u"); },
  hang: (s) => { s.plate([[9.6, 15.8], [13.2, 15.8], [13.4, 24.4], [11.4, 26], [9.6, 24.6]], "r", { face: 3, bevel: 0.8 }); s.stroke([[11.5, 17], [11.5, 24]], "r4"); s.stroke([[9.5, 19.5], [13.5, 19.5]], "u4"); },
  shoulder: (s) => { s.lay((u, v) => (Math.hypot((u - 5) / 2.9, (v - 15.4) / 2.6) < 1 ? mail({ u, v }) : "")); s.plate([[1.6, 14.4], [3, 11.8], [6.6, 11.6], [8.4, 14.2]], "u", { face: 4, bevel: 0.8 }); s.dots("i5", [3.5, 13.5], [6.5, 13.5]); },
  far: (s) => { s.plate([[13.6, 14.6], [14.4, 12.6], [16.8, 12.8], [17.6, 15.4]], "u", { face: 3, bevel: 0.7 }); },
  arm: [[0.44, "m", { t: [4, 3, 2] }], [0.74, "u", { wide: 1, t: [5, 4, 2] }], [1, "i", { t: [5, 4, 2] }]],
  legs: [[0.52, "m", { t: [4, 3, 2] }], [0.68, "u", { wide: "front", t: [5, 4, 2] }], [1, "i", { t: [4, 3, 2] }]],
  behind: (s, sw) => { const link = (u, v, side) => (side ? s.tube([[u, v - 1.1], [u, v + 1.1]], 0.7, "i") : s.ring(u, v, 1.5, 0.62, "i4", 1)); [[6, 12.6], [3.6, 13.8], [2.4, 16], [2.2, 18.4], [2.6, 20.8], [2.2, 23.2]].forEach(([u, v], i) => link(u + sw(i / 6) * 0.8, v, i % 2)); },
});
