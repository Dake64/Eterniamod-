// tools/armor-sets/quintessence.js -- Quintessence, the Elementalist's definitive rung.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The four crowned: a gold circlet set with the four elements' crystals standing over the brow (earth,
// wind, water, fire -- fire in front), in the colours ElementalAttunement.ColorOf gives them; a
// sapphire robe under a gold collar with the four at the heart; a gold cape; and behind the
// shoulders, the four crystals again, loose in the air, turning round each other.
"use strict";
const A = require("../armor-forge.js");

const pal = {
  ...A.palette({ n: A.mat("0C1244", "2C44A0", "84A8F0"), a: A.mat("6C3810", "E4A830", "FFF4B4"), k: A.mat("080A24", "181C50", "343C80"), W: "F4F0FF" }),
  // the four elements (ElementalAttunement.ColorOf): fire, water, wind, earth
  f: [255, 110, 50], w: [70, 150, 255], g: [150, 240, 170], e: [210, 160, 100],
  f0: [90, 24, 12], w0: [16, 36, 96], g0: [28, 84, 60], e0: [84, 52, 28],
};
// the crown, a letter a pixel: the crystals stand over a band of gold
const K = A.K;
const HELM = K.art({
  0: [[13, "f"]],
  1: [[10, "w"], [12, "fW"]],
  2: [[7, "g"], [9, "wW"], [12, "ff"]],
  3: [[4, "e"], [6, "gW"], [9, "ww"], [12, "ff"]],
  4: [[3, "eW"], [6, "gg"], [9, "ww"], [12, "ff"]],
  5: [[3, "ee"], [6, "gg"], [9, "ww"], [12, "ff"]],
});

module.exports = A.set({
  name: "Quintessence", main: "1C2A5E", accent: "F4F0FF", hair: "full",
  helmItem: "QuintessenceCrown", bodyItem: "QuintessenceRobe", legsItem: "QuintessenceLeggings",
  pal,
  glow: "fwgeW", bare: "",
  helm: (s) => { s.tube([[4.4, 7.4], [9.6, 6.4], [15, 7.4]], 1.1, "a"); s.dots("a6", [6.5, 6.5], [10.5, 5.5], [13.5, 6.5]); s.lay((u, v, x, y) => HELM[y * K.W + x], { ink: 0 }); },
  torso: (s) => { s.fill("n", 3); s.plate([[6.4, 12.8], [16, 12.8], [14.4, 15.2], [11.6, 16.4], [8.6, 15.2]], "a", { face: 4, bevel: 0.8 }); s.dot(11.5, 15.5, "f"); s.dot(10.5, 16.5, "e"); s.dot(12.5, 16.5, "w"); s.dot(11.5, 17.5, "g"); s.dot(11.5, 16.5, "W"); s.belt("a"); },
  shoulder: (s) => { s.plate([[0.8, 15.6], [2.4, 12], [5.6, 11], [8.6, 13.4], [8.4, 16], [4.8, 17.4]], "n", { face: 4, bevel: 1 }); s.stroke([[1.5, 15.5], [4.5, 16.5], [8, 15.5]], "a4"); s.oval(4.6, 13.6, 1.4, 1.4, "a"); s.dot(4.5, 13.5, "f"); },
  far: (s) => { s.plate([[13.6, 12.6], [17, 12.8], [17.8, 16], [13.8, 16.6]], "n", { face: 3, bevel: 0.8 }); s.stroke([[14, 16], [17, 15.6]], "a4"); },
  arm: [[0.52, "n", { t: [5, 4, 2] }], [0.78, "a", { wide: 1 }], [1, "k", { t: [5, 4, 2] }]],
  skirt: { cloth: "n", hem: ["a", 1], front: "a4", flare: 2, feet: "a", waist: "a" },
  behind: (s, sw, f) => { A.cloth(s, sw, { m: "a", top: 14.4, long: 26.8, wide: 4.2, x0: 5.2 }); const t = f >= 6 ? ((f - 6) / 14) * Math.PI * 0.5 : 0; ["f", "w", "g", "e"].forEach((k, i) => { const q = t + (i * Math.PI) / 2 + 0.8, u = 3 + Math.cos(q) * 2, v = 12.6 + Math.sin(q) * 6.4; s.plate([[u, v - 1.7], [u + 1.5, v], [u, v + 1.7], [u - 1.5, v]], k, { face: "", tones: ["", "", "", ""], bevel: 0 }); }); },
});
