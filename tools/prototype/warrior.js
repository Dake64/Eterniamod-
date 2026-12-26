"use strict";
// The vessel of the Blade (Prototype-01 woken by a Warrior): the heaviest of the four. A bull's horns
// on the broken skull, a mountain of bone on the sword shoulder, chains across a barrel of a chest, a
// torn mantle of dried blood. In phase 3 a horn and half the pauldron are gone and fire runs in every
// crack.
const { F, canvas, cloth, flames, BASE } = require("./kit.js");

const pal = {
  ...BASE,
  ...F.ramp("t", ["240912", "46101E", "701A2A", "A02E34", "D05A48", "F0906A"]),   // the mantle: dried blood
  ...F.ramp("s", ["4A1016", "8E2416", "E0481A", "FF8436", "FFC46E", "FFF0CC"]),   // its Soul: an ember's fire
};

const parts = {
  head(p3) {
    const s = canvas(pal, 64, 64, 0.68, [30, 56]);
    // the far horn, behind the skull
    s.horn([[43, 24], [51, 21], [56, 13], [55, 3]], 3, "c");
    // the back of the skull and its cheek
    s.plate([[17, 26], [21, 15], [30, 10], [41, 11], [49, 18], [51, 29], [47, 40], [40, 50], [35, 53], [30, 47], [22, 40]], "b", { face: 3, bevel: 1.4 });
    // the black face, with nothing in it but the star
    s.plate([[30, 26], [48, 23], [50, 30], [46, 40], [39, 49], [33, 43], [30, 34]], "a", { face: 1, bevel: 0.8, tones: [2, 2, 1, 1] });
    // the brow: a heavy visor of bone over the eyes, split in the middle
    s.plate([[19, 24], [28, 17], [38, 21], [40, 28], [31, 27], [22, 30]], "b", { face: 4, bevel: 1 });
    s.plate([[41, 28], [42, 20], [49, 17], [52, 24], [51, 29]], "b", { face: 4, bevel: 1 });
    // the jaw guard
    s.plate([[22, 37], [31, 41], [36, 52], [32, 55], [24, 48]], "b", { face: 3, bevel: 1 });
    s.stroke([[25, 42], [31, 50]], "b1");
    // the crown, broken from inside
    s.spike([22, 17], [17, 5], 2.8, "b"); s.spike([29, 13], [28, 1], 2.8, "b"); 
    if (!p3) s.spike([37, 12], [40, 2], 2.4, "b");
    s.spike([45, 15], [48, 7], 2.2, "b", 3);
    s.crack([[33, 12], [31, 16], [34, 20], [33, 25]], p3 ? "v4" : "v3");
    if (p3) { s.crack([[24, 32], [27, 36], [25, 41]], "v4"); s.crack([[45, 18], [44, 22]], "v4"); }
    // the near horn, a bull's: out, then up and forward
    if (!p3) s.horn([[23, 25], [11, 26], [4, 18], [6, 6]], 4.6, "c");
    else { s.horn([[23, 25], [14, 27], [8, 23]], 4.6, "c"); s.plate([[5, 25], [8, 20], [11, 23], [8, 27]], "c", { face: 5 }); }
    for (const [u, v] of [[18, 23], [15, 24]]) s.stroke([[u, v], [u - 1, v + 6]], "c1");
    // the eye
    s.star(42, 32, 6, 3);
    return s.g;
  },

  torso(p3) {
    const s = canvas(pal);
    // the black body: wide at the shoulders, drawn in at the waist
    s.plate([[14, 14], [27, 8], [42, 8], [53, 14], [54, 24], [48, 38], [43, 55], [22, 55], [19, 40], [13, 26]], "a", { face: 3, bevel: 2, tones: [4, 3, 2, 1] });
    // the belly: vertebrae of bone, stacked
    for (let i = 0; i < 4; i++) { const y = 39 + i * 4.2, w0 = 8.5 - i * 0.9; s.plate([[33 - w0, y], [33 + w0, y], [33 + w0 - 2, y + 4], [33, y + 5.6], [33 - w0 + 2, y + 4]], "b", { face: i % 2 ? 2 : 3, bevel: 0.9 }); }
    s.stroke([[22, 38], [24, 53]], "a5"); s.stroke([[45, 38], [42, 53]], "a2");
    // the breastplates: two slabs of bone that do not meet over the soul
    s.plate([[13, 15], [27, 10], [31, 14], [28, 24], [31, 34], [25, 39], [17, 35], [12, 25]], "b", { face: 3, bevel: 1.6 });
    s.plate([[55, 15], [43, 9], [38, 13], [41, 24], [38, 34], [43, 38], [51, 33], [56, 24]], "b", { face: 3, bevel: 1.6 });
    s.stroke([[16, 20], [24, 17], [27, 20]], "b5"); s.stroke([[17, 30], [24, 33]], "b1"); s.stroke([[44, 32], [51, 29]], "b1"); s.stroke([[45, 16], [52, 19]], "b5");
    // rivets of worn metal
    for (const [u, v] of [[17, 25], [22, 36], [52, 23], [46, 35]]) s.ball(u, v, 1.3, "c");
    // the hollow, and the soul in it
    s.plate([[31, 15], [38, 15], [40, 25], [37, 36], [31, 36], [28, 25]], "a", { face: 1, bevel: 0 });
    s.crack([[34, 15], [35, 11], [34, 7]], "v3");
    s.crack([[29, 27], [24, 29], [21, 27]], p3 ? "v4" : "v2"); s.crack([[39, 22], [44, 21]], p3 ? "v4" : "v2");
    if (p3) { s.crack([[27, 13], [22, 20], [24, 27], [20, 33]], "v4"); s.crack([[43, 26], [47, 30], [45, 36]], "v4"); s.crack([[33, 42], [31, 48], [34, 54]], "v3"); }
    s.star(34, 26, 7, 4);
    // the gorget
    s.plate([[24, 12], [27, 5], [35, 3], [43, 5], [45, 11], [38, 12], [34, 15], [31, 12]], "c", { face: 3, bevel: 1.2 });
    // chain across the chest
    if (!p3) s.chain([[14, 20], [24, 36], [36, 43], [47, 40]]); else s.chain([[14, 20], [19, 30], [20, 40]]);
    return s.g;
  },

  pelvis(p3) {
    const s = canvas(pal);
    // hips under everything
    s.plate([[20, 10], [44, 10], [46, 24], [38, 32], [26, 32], [18, 24]], "a", { face: 2, bevel: 1.6 });
    // the tassets: plates of bone, the middle one longest
    s.plate([[16, 14], [24, 12], [25, 27], [20, 36], [14, 26]], "b", { face: 3, bevel: 1.3 });
    s.plate([[40, 12], [48, 14], [50, 26], [44, 35], [39, 26]], "b", { face: 3, bevel: 1.3 });
    s.plate([[26, 13], [38, 13], [38, 30], [32, 42], [26, 30]], "b", { face: 4, bevel: 1.5 });
    s.stroke([[32, 17], [32, 38]], "b2"); s.stroke([[19, 18], [19, 30]], "b2"); s.stroke([[45, 18], [45, 30]], "b2");
    if (p3) { s.crack([[30, 20], [34, 26], [31, 33]], "v4"); s.crack([[44, 17], [46, 25]], "v3"); }
    // two turns of chain
    s.tube([[17, 10], [32, 13.5], [47, 10]], 2.6, "c", { top: 4 });
    s.chain([[16, 9], [32, 12.6], [48, 9]]); s.chain([[17, 14], [32, 17.6], [47, 14]]);
    return s.g;
  },

  // the sword shoulder: storeys of bone, each lapped over the one below, spined (the other is `far`)
  shoulder(p3) { return pauldron(p3, 0.76, true); },
  far(p3) { return pauldron(p3, 0.66, false); },

  upper(p3) {
    const s = canvas(pal);
    s.tube([[32, 8], [32, 31]], [[0, 6.4], [12, 6.8], [23, 5]], "a");
    s.plate([[25, 14], [30, 12], [32, 24], [29, 32], [25, 25]], "b", { face: 4, bevel: 1 });
    s.stroke([[35, 14], [35, 28]], "a5");
    s.spike([27, 30], [17, 36], 3.2, "b"); s.ball(32, 31, 4.6, "c");
    if (p3) s.crack([[34, 13], [36, 19], [34, 25]], "v4");
    return s.g;
  },
  fist(p3) {
    const s = canvas(pal);
    s.tube([[32, 9], [32, 28]], [[0, 5], [10, 6.4], [19, 5.4]], "a");
    s.plate([[25, 11], [32, 8], [38, 12], [38, 22], [32, 27], [26, 22]], "b", { face: 4, bevel: 1.3 });
    s.stroke([[32, 11], [32, 24]], "b2");
    if (p3) s.crack([[29, 12], [31, 17], [28, 22]], "v4");
    shackle(s, 32, 26);
    // a gauntlet closed on the hilt: the back of the hand, four fingers, the thumb across them
    s.plate([[25, 29], [38, 29], [40, 34], [37, 39], [27, 39], [24, 34]], "b", { face: 4, bevel: 1.2 });
    for (const u of [28, 31.5, 35]) s.stroke([[u, 33], [u, 38]], "b2");
    s.tube([[25, 33], [30, 35.5], [35, 35]], 1.7, "b", { ink: 2 });
    return s.g;
  },
  claw(p3) {
    const s = canvas(pal);
    s.tube([[32, 9], [32, 28]], [[0, 5], [10, 6.4], [19, 5]], "a");
    s.plate([[25, 11], [32, 8], [38, 12], [38, 22], [32, 27], [26, 22]], "b", { face: 3, bevel: 1.3 });
    s.stroke([[32, 11], [32, 24]], "b2");
    if (p3) s.crack([[34, 12], [32, 18], [35, 22]], "v4");
    shackle(s, 32, 26);
    hand(s, 32, 32);
    return s.g;
  },

  thigh(p3) {
    const s = canvas(pal, 64, 64, 0.91, [32, 12]);
    s.tube([[32, 11], [32, 46]], [[0, 8.6], [14, 8.6], [35, 5.4]], "a");
    s.plate([[27, 11], [38, 11], [41, 26], [36, 40], [30, 40], [26, 26]], "b", { face: 3, bevel: 1.6 });
    s.stroke([[34, 15], [34, 37]], "b5"); s.stroke([[29, 28], [37, 31]], "b1");
    if (p3) s.crack([[31, 16], [35, 22], [32, 29], [34, 35]], "v4");
    return s.g;
  },
  shin(p3) {
    const s = canvas(pal, 64, 64, 0.91, [32, 12]);
    s.tube([[32, 10], [32, 48]], [[0, 5.6], [10, 7], [38, 4.4]], "a");
    // greave, then the boot, pointed
    s.plate([[27, 14], [38, 14], [39, 28], [36, 46], [31, 48], [28, 30]], "b", { face: 3, bevel: 1.5 });
    s.stroke([[35, 18], [34, 44]], "b5");
    s.plate([[26, 47], [38, 46], [45, 53], [54, 60], [28, 60], [25, 55]], "a", { face: 3, bevel: 1.4 });
    s.plate([[33, 48], [39, 48], [46, 54], [54, 60], [42, 60], [35, 55]], "b", { face: 4, bevel: 1.1 });
    // the knee: a cap with a spine
    s.spike([36, 11], [47, 4], 4, "b"); s.oval(33, 12, 7, 6, "b"); s.stroke([[29, 15], [37, 15]], "b1");
    s.chain([[27, 38], [32, 41], [38, 37]]);
    if (p3) { s.crack([[33, 20], [36, 27], [33, 34]], "v4"); s.crack([[31, 10], [34, 14]], "v3"); }
    return s.g;
  },

  // the chains and the collar that stand behind the head
  back(p3) {
    const s = canvas(pal);
    s.plate([[14, 48], [18, 36], [30, 30], [46, 32], [52, 44], [46, 52], [20, 54]], "c", { face: 2, bevel: 1.6 });
    s.spike([20, 38], [12, 26], 3, "c"); s.spike([30, 32], [27, 21], 3, "c"); if (!p3) s.spike([42, 33], [45, 23], 2.6, "c");
    return s.g;
  },
  flame: (p3) => flames(pal, p3),

  mantle(p3) {
    const s = canvas(pal, 128, 64);
    return cloth(s, p3
      ? { long: 78, wide: [[0, 15], [40, 20], [78, 22]], mat: "t", folds: 4, seed: 7, tears: [[-0.75, 30, 0.2], [-0.2, 22, 0.2], [0.35, 38, 0.22], [0.8, 16, 0.2]], holes: [[44, 26, 3], [56, 38, 2.6]], trim: "s3" }
      : { long: 112, wide: [[0, 15], [50, 22], [112, 27]], mat: "t", folds: 4, seed: 7, tears: [[-0.8, 26, 0.18], [-0.35, 16, 0.18], [0.1, 30, 0.2], [0.55, 14, 0.16], [0.88, 24, 0.16]], holes: [[74, 27, 3], [88, 41, 2.4]] }).g;
  },
  tabard(p3) {
    const s = canvas(pal);
    return cloth(s, { long: p3 ? 34 : 50, wide: [[0, 8], [30, 9], [50, 10]], mat: "t", folds: 2, seed: 3, tears: [[-0.6, 14, 0.3], [0.2, 9, 0.25], [0.75, 17, 0.3]], trim: p3 ? "s3" : "" }).g;
  },
  scarf(p3) { const s = canvas(pal); return cloth(s, { long: p3 ? 26 : 40, wide: [[0, 6], [20, 7], [40, 5]], mat: "t", folds: 2, seed: 11, tears: [[-0.4, 12, 0.4], [0.6, 8, 0.4]] }).g; },
};

function pauldron(p3, size, big) {
  const s = canvas(pal, 64, 64, size, [32, 34]);
  // the lowest storey: a lame over the arm
  s.plate([[18, 40], [32, 43], [47, 38], [48, 47], [40, 54], [27, 55], [18, 48]], "b", { face: 2, bevel: 1.4 });
  s.plate([[13, 32], [30, 37], [50, 31], [52, 40], [42, 46], [30, 48], [18, 45]], "b", { face: 3, bevel: 1.4 });
  // the spines stand between the top storey and the next
  s.spike([19, 26], [7, 12], 4.4, "b", 3);
  if (!p3 || !big) s.spike([32, 20], [30, 2], 4.8, "b");
  else s.plate([[27, 20], [28, 11], [31, 14], [34, 9], [37, 20]], "b", { face: 4 });
  if (big && !p3) s.spike([44, 23], [56, 9], 4, "b", 3);
  // the top storey: two faces that meet in a ridge, the near one lit
  s.plate([[12, 30], [17, 21], [28, 16], [33, 18], [34, 38], [22, 37]], "b", { face: 4, bevel: 1.4 });
  s.plate(p3 && big ? [[33, 18], [39, 19], [41, 25], [46, 27], [45, 34], [34, 38]] : [[33, 18], [44, 19], [51, 28], [50, 33], [34, 38]], "b", { face: 3, bevel: 1.4 });
  s.stroke([[33, 19], [34, 37]], "b6"); s.stroke([[16, 28], [21, 22], [28, 19]], "b6");
  s.crack([[40, 21], [37, 27], [41, 33]], p3 ? "v4" : "v3");
  if (big) s.crack([[22, 41], [26, 45]], p3 ? "v4" : "v2");
  if (p3) s.crack([[26, 20], [29, 27], [24, 34]], "v4");
  for (const [u, v] of [[18, 34], [30, 40], [46, 36]]) s.ball(u, v, 1.6, "c");
  return s.g;
}

// a shackle on a wrist: a cylinder of worn metal with a band of its fire
function shackle(s, u, v) {
  s.plate([[u - 7, v - 3], [u + 7, v - 3], [u + 7, v + 3], [u - 7, v + 3]], "c", { face: 3, bevel: 1 });
  s.stroke([[u - 6, v], [u + 6, v]], "v3"); s.dot(u - 3, v, "v5"); s.dot(u + 3, v, "v4");
}
// an open hand: a palm and four long fingers that curl
function hand(s, u, v, k = "b") {
  s.oval(u, v + 1, 6, 4.4, k);
  for (const [a, b, c, d, e, f] of [[-5, 3, -9, 9, -7, 15], [-2, 5, -4, 12, -2, 18], [2, 5, 2, 13, 3, 18], [5, 3, 8, 10, 7, 15]])
    s.horn([[u + a, v + b], [u + c, v + d], [u + e, v + f]], 1.9, k, { ink: 2 });
  s.horn([[u + 6, v - 1], [u + 11, v + 3], [u + 11, v + 8]], 1.8, k, { ink: 2 });
}

// Its greatsword, lying along +x: the fist closes on [16, 22]; the point is 90 art pixels from it
// (PrototypeWarriorForm.GripToTip). A slab of fused bone, its back all broken teeth, the edge ground
// bright, and an ember's fire down the middle that bursts out in phase 3.
const gear = {
  WarriorBlade: {
    w: 110, h: 44, draw(p3) {
      const s = canvas(pal, 110, 44);
      // the grip, wound in chain, and its pommel
      s.tube([[4, 22], [26, 22]], 2.6, "a"); s.chain([[7, 22], [25, 22]]);
      s.plate([[2, 22], [5, 17], [10, 22], [5, 27]], "b", { face: 4, bevel: 1.2 });
      // the slab: back (up) with its teeth, belly toward the point
      const teeth = p3 ? [[34, 9], [38, 12], [43, 6], [47, 12], [55, 8], [58, 13], [66, 11], [68, 15], [77, 9], [81, 15], [92, 14], [108, 22]]
        : [[34, 10], [40, 12], [44, 7], [48, 12], [57, 9], [61, 13], [70, 9], [74, 13], [83, 11], [86, 15], [95, 15], [108, 22]];
      const edge = p3 ? [[96, 30], [84, 34], [80, 31], [74, 35], [56, 36], [52, 32], [48, 36], [36, 33], [30, 30]] : [[97, 30], [84, 34], [66, 36], [48, 36], [36, 33], [30, 30]];
      s.plate([[30, 14], ...teeth, ...edge], "b", { face: ({ v, u }) => "b" + (v < 18 ? 3 : v < 24 ? 2 : v < 30 ? 3 : 4), bevel: 1.5, tones: [4, 4, 6, 6] });
      // where the bones were joined
      for (const u of [44, 58, 72, 86]) { s.stroke([[u, 12], [u - 2, 19]], "b1"); s.stroke([[u + 1, 27], [u - 1, 34]], "b2"); }
      // the fire in it
      s.plate([[32, 20], [60, 19.5], [94, 21.5], [60, 24.5], [32, 24]], "a", { face: 1, bevel: 0 });
      s.stroke([[33, 22], [48, 21], [62, 23], [78, 21.4], [93, 22]], (i, m) => (i > m * 0.8 ? "s3" : "s4")); s.stroke([[35, 23], [47, 22.4], [60, 23]], "s5"); s.stroke([[36, 21], [58, 21]], "s3");
      if (p3) for (const q of [[[44, 21], [41, 14], [44, 8]], [[60, 23], [64, 30], [60, 35]], [[76, 21], [79, 14], [77, 10]], [[84, 22], [88, 28], [84, 33]], [[50, 22], [47, 30]]]) s.crack(q, "s4", "b1");
      // the guard: a jaw of vertebrae with spines
      s.spike([28, 14], [21, 2], 3.6, "b", 3); s.spike([28, 30], [21, 42], 3.6, "b", 3);
      s.plate([[25, 12], [31, 10], [33, 22], [31, 34], [25, 32], [27, 22]], "b", { face: 4, bevel: 1.3 });
      s.oval(29, 22, 4.2, 5, "c"); s.ball(29, 22, 2, "s", { top: 6 });
      return s.g;
    },
  },
};

// One sword of its Court (PrototypeCourtSword): the greatsword as its Soul remembers it -- whole, thin
// and made of light, a slot of fire down its middle -- its middle (the sheet's) halfway up the blade.
// Two frames: hanging, and about to go.
const shots = {
  PrototypeCourtSword: {
    w: 80, h: 32, draw(hot) {
      const s = canvas(pal, 80, 32);
      // the chain it never lost, trailing off the pommel
      s.chain([[3, 16], [10, 16]]); s.tube([[9, 16], [19, 16]], 1.7, "a"); for (const u of [11, 14, 17]) s.stroke([[u, 14], [u + 1, 18]], "b2");
      // the blade: narrow at the guard, a shoulder of teeth, a long point
      s.plate([[20, 12.4], [27, 9.6], [30, 12], [36, 8.6], [39, 11.4], [46, 9.2], [49, 12], [60, 11.6], [76.6, 16], [62, 20.6], [44, 22], [26, 21], [20, 19.4]], "b", { face: ({ v }) => "b" + (v < 13 ? 3 : v < 16 ? 4 : 5), bevel: 1.2, tones: [4, 5, 6, 6] });
      s.plate([[23, 15], [48, 14.6], [68, 16], [48, 17.6], [23, 17.2]], "a", { face: 1, bevel: 0 });
      s.stroke([[24, 16], [40, 15.4], [54, 16.4], [67, 16]], hot ? "s5" : "s4"); s.stroke([[24, 17], [38, 16.6], [50, 17]], "s3"); if (hot) { s.stroke([[26, 15], [44, 14.8], [58, 15.6]], "s4"); s.dot(74, 16, "s5"); s.dot(73, 16, "s4"); }
      // the guard: two spines of bone and the eye
      s.spike([20.6, 12], [14, 3], 2.4, "b", 4); s.spike([20.6, 20], [14, 29], 2.4, "b", 3);
      s.plate([[18, 9.6], [22.6, 9], [24, 16], [22.6, 23], [18, 22.4], [19.6, 16]], "b", { face: 4, bevel: 1 }); s.ball(21.4, 16, 1.6, "s", { top: hot ? 6 : 5 });
      return s.g;
    },
  },
};

module.exports = { pal, parts, gear, shots, shackle, hand };
