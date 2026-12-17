// Chatterbox -- the Gunslinger's sawn-off scattergun from the evil biomes (gold and Illegal Gun
// Parts) (D-069 sample). It BARKS: the two short barrels end in a gold beast's head whose open
// jaw is the muzzle, red eyes over the snout, teeth round the bores. A break-action receiver with
// two hammers and the opening lever, a wooden forend and a stubby pistol grip with a gold butt cap.
// Its jaw chatters (the animation); the eyes are its only light.
"use strict";
const K = require("../weapon-kit.js");

const palette = {
  g: "B0862E", g1: "6A4A14", g2: "B0862E", g3: "E2BC52", g4: "FFF0A0",   // gold
  m: "363A44", m1: "1E2026", m2: "363A44", m3: "565C6A", m4: "8A92A2",   // gunmetal
  w: "5E3620", w1: "3A2014", w2: "5E3620", w3: "87542E",                 // wood
  t: "C8BC98", t1: "C8BC98", t2: "F2EAD0",                               // teeth
  x: "0A0806", R: "FF4A3A",
};
const MAP = { a: "g1", b: "g2", c: "g3", d: "g4", 1: "m1", 2: "m2", 3: "m3", 4: "m4", 5: "w1", 6: "w2", 7: "w3", t: "t1", T: "t2" };

const BODY = [
  "..........................",
  ".....32.c..........ac.....",
  "....cccccccdcccdccbcRcc...",
  "....baaaab444b4444bbccccd.",
  "....bacbab222b2222abbbbba.",
  "....babba4333a3333........",
  "....baaaab111b1111........",
  "....aaaaaa666666..........",
  "...7665a.3a...............",
  "..7665..aa................",
  "..7655....................",
  ".7665.....................",
  ".cbba.....................",
  "..........................",
];
// the beast's jaw, open and half shut (it chatters): a wedge of mouth opening forward, the teeth
// on the jaws' edges; columns 18-24, rows 5-8
const OPEN = ["axxT.T.", "axt.t..", "bcccb..", ".aaa..."];
const SHUT = ["axtTtT.", "bcccb..", ".aaa...", "......."];
function draw(f) {
  const g = K.pic(BODY, MAP);
  K.stamp(g, 18, 5, f % 2 ? SHUT : OPEN, MAP);
  return g;
}

module.exports = {
  name: "Chatterbox",
  sprites: [{ path: "Content/Items/Weapons/Ranger/Chatterbox", W: 26, H: 14, frames: 4, ticks: 6, palette, dark: "120C06", glow: "R", draw }],
};
