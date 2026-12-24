// Corruptor's Ripper -- grown, not forged (D-069). A wavy blade of Corruption flesh with spines
// raked along its back; a vein of cursed fire down its heart pulses toward the point; an eye in the
// fleshy guard that blinks; a grip of sinew wound on a rib; cursed flame licks off the tip. The vein,
// the eye and the flame glow.
// Light from the top-left: the spine side (low b).
"use strict";
const K = require("../weapon-kit.js");
const N = 32, TIP = 58;

const palette = {
  f: "6A3C8C", f1: "2E1640", f2: "4E2868", f3: "6A3C8C", f4: "9C6CC0",   // flesh
  k: "3A1E4C", k1: "1E0E28", k2: "3A1E4C", k3: "5E3A72",                  // the spines
  n: "8A6A5A", n1: "4A3428", n2: "8A6A5A", n3: "B09080",                  // sinew and rib
  V: "74C828", H: "E8FF8A", L: "A8F83A",                                  // cursed fire (glow)
  E: "F2FFC4", P: "1E0E28",                                               // the eye (E glows)
};
const wave = (a) => Math.round(Math.sin(a / 3.2) * 1.2);
const sp = (a) => -4 + wave(a);
const ed = (a) => (a > TIP - 6 ? Math.round(3 - (a - (TIP - 6)) * 1.1) : 3) + wave(a);

function draw(f) {
  const pulse = 26 + f * 8;
  const g = K.lat(N, (a, b) => {
    const d = (a0, b0) => K.pxd(a - a0, b - b0);
    if (d(4, 0) <= 1.8) return b < 0 ? "n3" : "n1";                                     // the rib's end
    if (a >= 6 && a <= 17 && Math.abs(b) <= 1) return K.mod(a, 3) === 0 ? "n1" : b < 0 ? "n3" : "n2";
    if (d(20, 0) <= 4.4) {                                                              // the fleshy guard
      if (d(21, 0) <= 1.5) return f === 2 ? "f4" : b === 0 && a === 21 ? "P" : "E";        // the eye (shut on frame 2)
      return d(20, 0) >= 3.6 ? (b < 0 ? "f4" : "f2") : b < 0 ? "f3" : "f2";
    }
    if (a >= 24 && a <= TIP) {
      const s = sp(a), e = ed(a);
      // spines grown out of the back, raked toward the hilt: each rises slowly toward the point, then drops
      const t = K.mod(a - 27, 6), h = a <= TIP - 8 && t < 5 ? Math.floor(t / 1.6) + (t === 4 ? 1 : 0) : 0;
      if (b < s && b >= s - h) return b === s - h ? "k3" : "k2";
      if (b < s || b > e) return "";
      const c = wave(a) - 0;
      if (b === c || b === c + 1) return a >= pulse && a < pulse + 6 ? (a === pulse + 2 ? "H" : "L") : "V";   // the vein
      if (b === s) return "f4";
      if (b === e) return "f2";
      return b < c ? "f3" : "f2";
    }
    return "";
  });

  // cursed flame licking off the tip
  const [tx, ty] = K.xyOf(N, TIP, ed(TIP) > 0 ? 0 : -1);
  const lick = [[1, -1], [1, -2], [2, -2], [1, -3]][f];
  K.put(g, tx + 1, ty, "L"); K.put(g, tx + lick[0], ty + lick[1], "H"); K.put(g, tx + lick[0] + 1, ty + lick[1] + 1, "V");
  return g;
}

module.exports = {
  name: "CorruptorsRipper",
  sprites: [{ path: "Content/Items/Weapons/Warrior/CorruptorsRipper", W: N, H: N, frames: 4, ticks: 8, palette, dark: "100818", glow: "VHLE", draw }],
};