// Revenite Cleaver -- an executioner's blade of revenite steel (D-069). It flares toward a squared
// end; a long two-hand grip; a crossguard whose ends hook up toward the blade to catch a parry;
// three nuggets of the ore set down the flat glow in turn -- the revenant's heartbeat -- and on the
// last beat all at once.
// Light from the top-left: the spine side (low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 34, TIP = 62;

const palette = {
  s: "5E7A72", s1: "26342F", s2: "445A54", s3: "6E8C84", s4: "A6C4BA",   // revenite steel
  e: "C8E0D8",                                                            // the honed edge
  k: "3A3036", k1: "1E181C", k2: "3A3036", k3: "5A4E54",                  // the grip
  b: "8A7A5A", b1: "4E442E", b2: "8A7A5A", b3: "BCA87C",                  // bronze fittings
  O: "40D890", P: "B0FFD8",                                               // the ore's heartbeat (glow)
};
const sp = (a) => -2 - Math.floor(Math.max(0, a - 26) / 12);
const ed = (a) => 2 + Math.floor(Math.max(0, a - 26) / 9);
const NUGGETS = [32, 41, 50];

function draw(f) {
  return K.lat(N, (a, b) => {
    const d = (a0, b0) => K.pxd(a - a0, b - b0);
    if (d(3, 0) <= 1.8) return b < 0 ? "b3" : "b1";                                     // pommel
    if (a >= 5 && a <= 20 && Math.abs(b) <= 1) {                                        // two-hand grip
      if (a === 12 || a === 13) return b < 0 ? "b3" : "b2";                             // a bronze band between the hands
      return K.mod(a, 2) ? (b > 0 ? "k1" : "k3") : "k2";
    }
    if (a >= 21 && a <= 23 && Math.abs(b) <= 6) {                                       // the crossguard
      if (Math.abs(b) >= 5) return b < 0 ? "b3" : "b1";
      return a === 21 ? "b1" : b < 0 ? "b3" : "b2";
    }
    if (a >= 24 && a <= 26 && Math.abs(b) >= 5 && Math.abs(b) <= 6) return b < 0 ? "b3" : "b1";   // the parrying hooks
    if (a >= 24 && a <= TIP) {
      const s = sp(a), e = ed(a);
      if (b < s || b > e) return "";
      if (a >= TIP - 1 && b < e - 1) return a === TIP ? "s1" : "s2";                     // the squared end
      for (let i = 0; i < NUGGETS.length; i++) {
        if (d(NUGGETS[i], 0) <= 1.1) return f === 3 || f === i ? (d(NUGGETS[i], 0) < 0.5 ? "P" : "O") : "s1";
      }
      if (b === e) return "e";
      if (b === s) return "s4";
      if (b === s + 1) return "s3";
      return b <= 0 ? "s2" : "s1";
    }
    return "";
  });
}

module.exports = {
  name: "ReveniteCleaver",
  sprites: [{ path: "Content/Items/Weapons/Warrior/ReveniteCleaver", W: N, H: N, frames: 4, ticks: 10, palette, dark: "0C1410", glow: "OP", draw }],
};