// tools/armor-sets/soulstone.js -- the Soulstone set (tier 1 soul-metal, early pre-Hardmode):
// "the metal answers to your Soul". Redrawn 2026-12-16 as its own set (D-067), not a family.
//
// The idea, piece by piece (owner-approved concept, slimmed to the vanilla body the same day):
//   helm      a closed knight's helm with a T visor lit by the Soul, the logo's four-colour
//             crystal on the brow and a blade-like crest swept back
//   chest     dark steel with a V of soul light across the chest, a gold belt holding a white
//             soul crystal and a short tabard; one gold-rimmed pauldron on the front shoulder
//   arms      steel, a bracer crossed by a band of soul light, a steel gauntlet
//   greaves   steel with a light at each knee, dark boots
// Its colours: cool dark steel (hue shifting toward blue in the shadows, warm in the light),
// cyan soul light, a deep blue tabard, gold trim.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: [18, 20, 34],                                                                   // outline: the darkest steel
  1: [34, 40, 62], 2: [55, 64, 92], 3: [84, 96, 128], 4: [128, 140, 168], 5: [196, 202, 214], // steel, cool -> warm
  g: [30, 110, 150], G: [90, 214, 244], W: [222, 252, 255],                         // soul light
  c: [24, 22, 56], C: [44, 40, 96], D: [72, 62, 140],                               // tabard and sleeve cloth
  a: [118, 76, 26], A: [200, 152, 58], Y: [246, 216, 124],                          // gold trim
  r: [226, 74, 74], b: [90, 140, 255], n: [76, 207, 106], y: [240, 192, 64], w: [255, 255, 255], // the Soul crystal
};

// ---- helm: frame 0; the kit moves it with the head bob ----
const HELM = K.rows({
  3: "...o................",
  4: "...o5o..............",
  5: "....o45oooooo.......",
  6: ".....o2345554o......",
  7: ".....o12345554o.....",
  8: ".....o2234byw5o.....",
  9: ".....o12234444o.....",
  10: ".....o1223GGGWo.....",
  11: ".....o112334G4o.....",
  12: "....o2o1122334o.....",
  13: "....o21oo1223o......",
  14: ".....oo..oooo.......",
});

// ---- chest: drawn on the copper torso of cell (0,0); cols 6-8 are the back, hidden behind the
// front arm until it swings. Rows 21-23 are the tabard hanging over the legs. ----
const TORSO = K.rows({
  13: "......oo.....o......",
  14: "......o1o23445o.....",
  15: "......o12G345Go.....",
  16: "......o121G4G4o.....",
  17: "......o1212G3o......",
  18: "......o12o123o......",
  19: "......o12oAwAo......",
  20: "......o11ocDco......",
});
const TABARD = K.rows({
  21: "..........oDo.......",
  22: "..........oCo.......",
  23: "...........o........",
});

const torso = (m) => K.stampTorso(m, TORSO, TABARD);

// ---- the front shoulder: one gold-rimmed pauldron ----
const PAULDRON = K.rows({
  12: "....ooo.............",
  13: "...o345o............",
  14: "...o234Yo...........",
  15: "...o123ao...........",
  16: "....oaao............",
});

// ---- arms, in every pose the game has: a steel arm a tone lighter than the chest (so a swing
// reads in front of it), then bracer -> soul band -> gauntlet ----
function arm(armM, handM) {
  return K.limb(armM, handM, ["5", "4", "3"], [[0.34, ["4", "3", "2"]], [0.67, "G"], [1.01, ["4", "3", "2"]]]);
}

// ---- greaves, in all 20 leg frames: steel, dark boots, a light at each knee ----
function legs(m, copperLum) {
  const { c, inner, box: b, legs: each } = K.legBase(m, copperLum);
  for (let y = 0; y < K.H; y++) for (let x = 0; x < K.W; x++) {
    const i = K.at(x, y);
    if (!inner[i]) continue;
    c[i] = y >= b.y1 - 1 ? K.light(c, inner, x, y, ["3", "2", "1"]) : K.light(c, inner, x, y, ["5", "3", "2"]);
  }
  // the knee: the front pixel of every leg, one row under the top of its greave
  for (const leg of each) {
    const top = Math.min(...leg.map((p) => p[1])), bottom = Math.max(...leg.map((p) => p[1]));
    if (bottom - top < 2) continue;
    const kneeRow = leg.filter((p) => p[1] === top + 1);
    if (!kneeRow.length) continue;
    const front = kneeRow.reduce((a, p) => (p[0] > a[0] ? p : a));
    c[K.at(front[0], front[1])] = "G";
  }
  return c;
}
module.exports = {
  name: "Soulstone",
  helmItem: "SoulstoneHelm", bodyItem: "SoulstoneChest", legsItem: "SoulstoneGreaves",
  palette,
  glow: "gGWrbnyw", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso,
  shoulder: () => PAULDRON,
  arm,
  legs,
};
