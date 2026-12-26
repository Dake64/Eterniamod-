"use strict";
// The failed vessel itself (Prototype-01 with no Soul to copy): the owner's own design (D-056), the
// prisoner of the photograph: a tall helm of bone round a black face, two horns, violet rags, and both
// wrists in shackles. Its four great chains are ropes with weight, drawn by PrototypeRig. What is never
// taken from it: the chains, the broken skull and the violet core. In phase 3 the chains are snapped.
const { F, canvas, cloth, flames, BASE } = require("./kit.js");

const pal = {
  ...BASE,
  ...F.ramp("t", ["1C0A26", "35133F", "4A2270", "6B3A9C", "9462C4", "C8A0EC"]),   // its rags: the photograph's violet
  ...F.ramp("s", ["2A0F3E", "5A1F92", "9B43EF", "C878FF", "ECC0FF", "FFF6FF"]),   // no Soul of its own: only the core
};
const { shackle, hand } = require("./warrior.js");

const parts = {
  head(p3) {
    const s = canvas(pal, 64, 64, 0.76, [30, 56]);
    s.horn([[46, 24], [53, 17], [54, 5]], 3, "b");
    // a tall helm, drawn in to a long chin
    s.plate([[18, 24], [22, 14], [32, 9], [43, 11], [50, 20], [50, 33], [44, 45], [36, 56], [30, 50], [22, 38]], "b", { face: 3, bevel: 1.5 });
    s.plate([[29, 25], [47, 23], [48, 32], [43, 43], [36, 51], [31, 43], [28, 33]], "a", { face: 1, bevel: 0.9, tones: [2, 2, 1, 1] });
    s.plate([[19, 25], [27, 16], [37, 19], [39, 25], [29, 26], [23, 31]], "b", { face: 4, bevel: 1.1 }); s.plate([[40, 25], [42, 17], [48, 18], [51, 25], [48, 27]], "b", { face: 4, bevel: 1 });
    // the crown, broken from inside
    s.spike([21, 17], [14, 4], 3, "b"); s.spike([27, 13], [25, 1], 2.8, "b"); s.spike([45, 14], [49, 3], 2.6, "b", 3); if (!p3) s.spike([39, 11], [40, 2], 2.2, "b");
    s.crack([[31, 10], [30, 15], [33, 19], [32, 25]], p3 ? "v4" : "v3"); s.crack([[24, 34], [27, 40], [26, 45]], p3 ? "v4" : "v2"); if (p3) s.crack([[45, 18], [44, 22]], "v4");
    s.horn([[22, 24], [12, 18], [9, 5]], 3.6, "b");
    s.star(40, 32, 7, 4);
    return s.g;
  },

  torso(p3) {
    const s = canvas(pal);
    s.plate([[16, 14], [27, 8], [42, 8], [52, 14], [51, 25], [44, 38], [41, 55], [25, 55], [22, 40], [15, 26]], "a", { face: 3, bevel: 2, tones: [4, 3, 2, 1] });
    // shards of bone, no two alike
    s.plate([[16, 14], [27, 10], [31, 15], [28, 22], [21, 24], [15, 21]], "b", { face: 4, bevel: 1.3 }); s.plate([[17, 25], [26, 24], [30, 31], [26, 37], [20, 34]], "b", { face: 3, bevel: 1.3 });
    s.plate([[53, 14], [42, 9], [38, 14], [41, 23], [47, 25], [54, 21]], "b", { face: 3, bevel: 1.3 }); s.plate([[52, 26], [43, 25], [39, 32], [43, 38], [48, 34]], "b", { face: 3, bevel: 1.3 });
    for (let i = 0; i < 4; i++) { const y = 39 + i * 4.2, w0 = 7 - i * 0.8; s.plate([[33 - w0, y], [33 + w0, y], [33 + w0 - 2, y + 3.6], [33, y + 5.8], [33 - w0 + 2, y + 3.6]], "b", { face: i % 2 ? 2 : 3, bevel: 0.9 }); }
    s.plate([[30, 14], [39, 14], [42, 25], [38, 37], [31, 37], [28, 25]], "a", { face: 1, bevel: 0 });
    s.crack([[34, 14], [35, 9], [34, 5]], "v4"); s.crack([[28, 27], [23, 29], [19, 27]], p3 ? "v4" : "v3"); s.crack([[42, 24], [47, 25]], p3 ? "v4" : "v3");
    if (p3) { s.crack([[27, 11], [23, 17], [26, 23]], "v4"); s.crack([[34, 38], [32, 45], [35, 53]], "v4"); }
    s.star(34, 26, 8, 5);
    s.plate([[28, 9], [30, 4], [40, 4], [42, 9], [38, 12], [34, 14], [31, 12]], "a", { face: 3, bevel: 1 }); s.stroke([[34, 5], [35, 12]], "v4");
    return s.g;
  },

  pelvis(p3) {
    const s = canvas(pal);
    s.plate([[21, 10], [43, 10], [46, 22], [38, 30], [26, 30], [18, 22]], "a", { face: 2, bevel: 1.6 });
    s.plate([[14, 16], [24, 13], [25, 25], [20, 32], [17, 24]], "b", { face: 3, bevel: 1.3 }); s.plate([[50, 16], [40, 13], [39, 25], [44, 32], [47, 24]], "b", { face: 3, bevel: 1.3 });
    s.spike([18, 18], [7, 15], 2.8, "b"); s.spike([46, 18], [57, 15], 2.8, "b", 3);
    s.chain([[17, 9], [32, 12.6], [47, 9]]); s.chain([[18, 14], [32, 17.6], [46, 14]]); if (p3) s.crack([[30, 20], [33, 27]], "v4");
    return s.g;
  },

  shoulder(p3) {
    const s = canvas(pal, 64, 64, 0.72, [32, 34]);
    s.spike([22, 26], [10, 10], 4.6, "b"); s.spike([31, 22], [28, 4], 4.6, "b"); if (!p3) s.spike([42, 26], [54, 14], 4, "b", 3); s.spike([20, 38], [8, 46], 4, "b", 3); s.spike([43, 40], [52, 52], 3.8, "b", 3);
    s.plate([[14, 34], [22, 21], [33, 18], [34, 42], [24, 46]], "b", { face: 4, bevel: 1.5 }); s.plate([[33, 18], [44, 22], [50, 34], [42, 45], [34, 42]], "b", { face: 3, bevel: 1.5 });
    s.stroke([[33, 19], [34, 41]], "b6"); s.crack([[40, 22], [37, 30], [42, 38]], p3 ? "v4" : "v3"); if (p3) s.crack([[26, 22], [28, 31], [24, 39]], "v4");
    return s.g;
  },
  far(p3) { return parts.shoulder(p3); },

  upper(p3) {
    const s = canvas(pal);
    s.tube([[32, 8], [32, 31]], [[0, 5.2], [12, 5.6], [23, 4]], "a"); s.plate([[27, 13], [32, 11], [34, 22], [30, 30], [27, 22]], "b", { face: 4, bevel: 1 }); s.stroke([[36, 14], [35, 28]], "a5");
    s.spike([28, 30], [18, 34], 3, "b"); s.ball(32, 31, 3.8, "b"); if (p3) s.crack([[33, 12], [31, 18], [33, 25]], "v4");
    return s.g;
  },
  fist(p3) { return parts.claw(p3); },
  claw(p3) {
    const s = canvas(pal);
    s.tube([[32, 9], [32, 28]], [[0, 4.2], [10, 5.2], [19, 4]], "a"); s.plate([[27, 11], [33, 9], [37, 13], [35, 22], [31, 25], [27, 20]], "b", { face: 4, bevel: 1.1 });
    if (p3) s.crack([[33, 11], [31, 16], [33, 21]], "v4");
    shackle(s, 32, 26); hand(s, 32, 32);
    return s.g;
  },

  thigh(p3) {
    const s = canvas(pal, 64, 64, 0.91, [32, 12]);
    s.tube([[32, 11], [32, 46]], [[0, 7.6], [14, 7.4], [35, 4.6]], "a"); s.stroke([[36, 15], [35, 38]], "a5");
    s.plate([[27, 13], [35, 12], [38, 25], [33, 38], [28, 28]], "b", { face: 3, bevel: 1.4 }); s.stroke([[29, 24], [36, 27]], "b1"); if (p3) s.crack([[33, 14], [35, 21], [32, 29]], "v4");
    return s.g;
  },
  shin(p3) {
    const s = canvas(pal, 64, 64, 0.91, [32, 12]);
    s.tube([[32, 10], [32, 48]], [[0, 5], [10, 6], [38, 3.4]], "a");
    s.plate([[28, 14], [37, 14], [38, 26], [34, 31], [29, 27]], "b", { face: 4, bevel: 1.3 }); s.plate([[29, 33], [36, 32], [35, 45], [32, 47]], "b", { face: 3, bevel: 1.2 });
    s.plate([[28, 46], [36, 46], [41, 54], [47, 61], [33, 60], [28, 54]], "a", { face: 3, bevel: 1.2 }); s.plate([[33, 47], [37, 48], [47, 61], [39, 58]], "b", { face: 4, bevel: 1 });
    s.spike([36, 11], [48, 5], 3.8, "b"); s.oval(33, 12, 6.2, 5.6, "b"); s.chain([[27, 36], [32, 39], [38, 35]]); if (p3) s.crack([[33, 17], [35, 23], [32, 29]], "v4");
    return s.g;
  },
  back() { return canvas(pal).g; },
  flame: (p3) => flames(pal, p3),

  mantle(p3) { const s = canvas(pal, 128, 64); return cloth(s, { long: p3 ? 46 : 66, wide: [[0, 12], [66, 16]], mat: "t", folds: 4, seed: 51, trim: p3 ? "s4" : "", tears: [[-0.7, 30, 0.2], [-0.2, 40, 0.2], [0.3, 26, 0.2], [0.8, 36, 0.2]] }).g; },
  tabard(p3) { const s = canvas(pal); return cloth(s, { long: p3 ? 36 : 50, wide: [[0, 9], [50, 10]], mat: "t", folds: 2.4, seed: 53, trim: p3 ? "s4" : "", tears: [[-0.7, 14, 0.24], [-0.1, 8, 0.24], [0.5, 18, 0.26]] }).g; },
  scarf() { return canvas(pal).g; },
};

// One link of its great chains, face-on and edge-on, for the ropes.
const gear = {
  Link: {
    w: 12, h: 10, frames: 2, draw(i) {
      const s = canvas(pal, 12, 10);
      if (i) s.tube([[2.6, 5], [9.4, 5]], 1.5, "c"); else { s.oval(6, 5, 4.6, 3.6, "c"); s.lay((u, v) => (Math.hypot((u - 6) / 2.4, (v - 5) / 1.5) <= 1 ? "HOLE" : ""), { ink: 0 }); s.g.k = s.g.k.map((k) => (k === "HOLE" ? "" : k)); }
      return s.g;
    },
  },
};

module.exports = { pal, parts, gear, rest: { lean: 0, pose: { thighF: -16, shinF: 6, thighR: 10, shinR: 22, upR: 46, foR: 10, upF: -40, foF: -14 } } };
