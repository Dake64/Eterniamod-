// tools/armor-sets/steelbound.js -- Steelbound, the Warrior's pre-Hardmode set (the Fighter's and the
// Guardian's first rung).
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// Riveted iron, leather straps: a soldier's kit. A wide iron kettle hat with a ridge and a riveted brim
// over a leather coif, the face bare; an iron plate riveted over a leather jerkin; a round iron
// pauldron on a strap; a bedroll tied across the back; a riveted leather skirt; iron-shod boots.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ i: A.mat("2C3040", "7C8494", "E6E8E4"), l: A.mat("3A1E18", "8A5230", "D89C5C"), b: A.mat("3C2C20", "A08058", "E8CC98"), y: "FFD070", k: A.mat("1C1418", "3A2824", "6A4C3C") });

module.exports = A.set({
  name: "Steelbound", main: "8A5030", accent: "D8A030",
  helmItem: "SteelboundHelm", bodyItem: "SteelboundChest", legsItem: "SteelboundGreaves",
  pal,
  helm: (s) => {
    s.oval(9.6, 9.8, 4.7, 5.2, "l"); s.face(7.8, 8, 16, 15.4);
    s.stroke([[6.5, 10.5], [6.5, 12.5]], "l2");
    s.oval(9.4, 5.4, 4.8, 4.4, "i"); s.stroke([[9.5, 1.5], [9.5, 5.5]], "i5"); s.stroke([[10.5, 2.5], [10.5, 5.5]], "i2");
    s.tube([[5, 6], [13.6, 6]], 0.6, "l");
    s.plate([[1.2, 8.6], [4.6, 6.2], [14.4, 6.2], [17.6, 8.6], [14, 8.2], [5, 8.2]], "i", { face: 4, bevel: 0.6 });
    s.dots("i6", [4.5, 7.5], [8.5, 7.5], [12.5, 7.5]);
  },
  torso: (s) => { s.fill("l", 3); s.chest("i", 3); s.dots("y", [9.5, 14.5], [13.5, 14.5], [11.5, 17.5]); s.belt("k"); },
  hang: (s) => { for (const [u, t] of [[7, 3], [9.6, 4], [12.2, 4]]) s.plate([[u, 20.4], [u + 2.4, 20.4], [u + 2.1, 24.2], [u + 0.3, 24.2]], "l", { face: t, bevel: 0.7 }); s.dots("y", [8.5, 23.5], [10.5, 23.5], [13.5, 23.5]); s.dot(11.5, 19.5, "y"); },
  shoulder: (s) => { s.oval(4.9, 14, 3.1, 2.9, "i"); s.tube([[2.2, 16.2], [5, 17.2], [7.6, 16]], 0.6, "l"); s.dots("y", [3.5, 14.5], [6.5, 14.5]); },
  far: (s) => { s.oval(15, 14.8, 1.8, 1.7, "i"); },
  arm: [[0.44, "l", { t: [5, 4, 2] }], [0.72, "i", { wide: 1 }], [1, "i", { t: [4, 3, 2] }]],
  legs: [[0.36, "k", { t: [5, 4, 2] }], [0.52, "l", { wide: "front", t: [5, 4, 2] }], [0.8, "l", { t: [4, 3, 2] }], [1, "i", { t: [5, 3, 2] }]],
  behind: (s, sw) => { s.tube([[1.4, 15.4 + sw(0.2) * 0.4], [9, 12.6]], 2.1, "b"); s.stroke([[3.5, 13], [3.5, 17]], "k3"); s.stroke([[6.5, 12], [6.5, 16]], "k3"); s.dots("b2", [1.5, 15.5]); },
});
