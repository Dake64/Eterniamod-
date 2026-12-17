// tools/armor-sets/revenite.js -- the Revenite set, tier 3 soul-metal (the last before Hellstone).
// Redrawn 2026-12-16 as its own set (D-067).
// "A mineral that closes over the body like a carapace, with bone fixings; green with red seams."
// A beetle-shell dome with a thick bone horn swept back from the crown, a red compound eye with a
// glint, a bone mandible hooking forward under it and a pointed neck guard (the first helm, a tall
// box with a thin horn on its front corner, read as a bucket: redrawn the same day, 2026-12-16);
// a carapace chest held by bone ribs with red seams glowing between them, two shell flaps over
// the hips; a shell pauldron with a bone spike; chitin arms, a red seam at the wrist, bone
// knuckles; segmented greaves, a red seam at the knee, bone toe caps.
"use strict";
const K = require("../armor-kit.js");

const palette = {
  o: [14, 26, 22],
  1: [24, 52, 46], 2: [34, 82, 60], 3: [46, 106, 68], 4: [92, 150, 76], 5: [170, 204, 110], // green: teal shadows -> yellow-green light
  b: [120, 108, 84], B: [168, 152, 120], C: [222, 208, 176],                                // bone
  r: [130, 28, 32], R: [196, 56, 56], Q: [255, 130, 110],                                   // the red seams
};

const HELM = K.rows({
  1: "....oo..............",
  2: "...oCBo.............",
  3: "....oCBo.ooooo......",
  4: ".....oBbo45554o.....",
  5: "......o34555443o....",
  6: ".....o234554433o....",
  7: ".....o2333444445o...",
  8: ".....o12233oQRRo....",
  9: ".....o11223oRRro....",
  10: ".....o112221bBo.....",
  11: "....o21122obBCo.....",
  12: "...o321o111obBCCo...",
  13: "....o21o2111oooo....",
  14: ".....oo.oooo........",
});

const TORSO = K.rows({
  13: "......oo.....o......",
  14: "......o1oC455Co.....",
  15: "......o12455R3o.....",
  16: "......o12344Q3o.....",
  17: "......o1233R2o......",
  18: "......o12o2r2o......",
  19: "......o12oBCbo......",
  20: "......oo1o121o......",
});
const FLAPS = K.rows({
  21: "........o23o32o.....",
  22: ".........oo.oo......",
});
const torso = (m) => K.stampTorso(m, TORSO, FLAPS);

const PAULDRON = K.rows({
  10: "...o................",
  11: "...oCo..............",
  12: "....oBooo...........",
  13: "...o4554o...........",
  14: "...o3443o...........",
  15: "...o2RR2o...........",
  16: "....o11o............",
  17: ".....oo.............",
});

const arm = (armM, handM) => K.limb(armM, handM, ["5", "4", "3"], [[0.4, ["4", "3", "2"]], [0.6, "R"], [1.01, ["C", "B", "b"]]]);

const legs = (m, copperLum) => K.greaves(m, copperLum, { shin: ["5", "3", "2"], boot: ["2", "1", "1"], toe: "B", knee: "R" });

module.exports = {
  name: "Revenite",
  helmItem: "ReveniteHelm", bodyItem: "ReveniteChest", legsItem: "ReveniteGreaves",
  main: "2E6A44", accent: "C43838",
  palette,
  glow: "RQ", // what shines in the dark (the _Glow sheets)
  helm: () => HELM,
  torso,
  shoulder: () => PAULDRON,
  arm,
  legs,
};
