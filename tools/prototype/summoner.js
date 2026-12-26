"use strict";
// The vessel of the Pack (Prototype-01 woken by a Summoner): a bent thing under a dead stag's antlers,
// with its ribs wide open and lesser souls caged behind them, a mane of quills down its back, skulls
// hung from its belt and arms too long for it. In phase 3 the cage is torn and the souls are out.
const { F, canvas, cloth, flames, BASE } = require("./kit.js");

const pal = {
  ...BASE,
  ...F.ramp("t", ["1E0C2C", "38164A", "58226E", "7E3A94", "AC66BE", "DCA4E2"]),   // the hide: plum
  ...F.ramp("s", ["3A1054", "7A1CA0", "C832D8", "F474E8", "FFBCF2", "FFF0FC"]),   // its Soul: many small ones
  ...F.ramp("q", ["1A1420", "322636", "544254", "7E6876", "AE96A0", "DCC8CC"]),   // quills and fur
};

function skull(s, u, v, r, k = "b") {   // a beast's small skull, hung by its crown
  s.plate([[u - r, v - r * 0.4], [u - r * 0.5, v - r], [u + r * 0.5, v - r], [u + r, v - r * 0.4], [u + r * 0.6, v + r * 0.5], [u + r * 0.3, v + r * 1.3], [u - r * 0.3, v + r * 1.3], [u - r * 0.6, v + r * 0.5]], k, { face: 4, bevel: 1 });
  s.dot(u - r * 0.42, v - 0.4, "s4"); s.dot(u + r * 0.42, v - 0.4, "s4"); s.dot(u, v + r * 0.6, k + "1");
}

const parts = {
  head(p3) {
    const s = canvas(pal, 64, 64, 0.76, [30, 56]);
    // the far antler
    s.horn([[42, 26], [50, 18], [51, 9], [47, 3]], 2.6, "q"); s.horn([[50, 17], [57, 13], [58, 6]], 1.8, "q");
    // the skull: long in the face, a stag's
    s.plate([[21, 33], [25, 24], [35, 21], [45, 25], [51, 34], [54, 45], [51, 52], [44, 53], [36, 47], [27, 46]], "b", { face: 3, bevel: 1.4 });
    s.plate([[31, 34], [44, 31], [49, 38], [48, 46], [41, 48], [34, 43]], "a", { face: 1, bevel: 0.8, tones: [2, 2, 1, 1] });
    s.plate([[24, 31], [34, 25], [42, 31], [33, 35]], "b", { face: 4, bevel: 1 });
    // teeth
    for (const [u, v] of [[38, 48], [42, 50], [46, 51]]) s.spike([u, v - 1], [u + 0.5, v + 5], 1.4, "b", 4);
    s.plate([[24, 42], [34, 46], [43, 54], [38, 57], [28, 52]], "b", { face: 3, bevel: 1 }); s.stroke([[29, 46], [37, 53]], "b1");
    s.crack([[34, 22], [33, 26], [36, 30]], p3 ? "v4" : "v3"); if (p3) s.crack([[27, 36], [29, 41], [27, 45]], "v4");
    s.star(42, 38, 5, 3);
    // the near antler: a beam with its tines
    s.horn([[29, 26], [18, 20], [10, 11], [11, 2]], 3.6, "q"); s.horn([[19, 20], [14, 26], [5, 26]], 2, "q"); s.horn([[13, 14], [5, 12], [3, 5]], 2, "q"); if (!p3) s.horn([[22, 22], [25, 12], [22, 4]], 2.4, "q");
    s.stroke([[27, 23], [18, 18], [12, 11]], "q5");
    // small souls caught on the tines
    s.dot(11, 3, "s5", { free: true }); s.dot(4, 6, "s5", { free: true }); if (!p3) s.dot(22, 5, "s5", { free: true });
    return s.g;
  },

  torso(p3) {
    const s = canvas(pal);
    // a hunched back of fur
    s.plate([[12, 22], [15, 12], [26, 7], [42, 8], [50, 15], [52, 26], [46, 40], [42, 55], [24, 55], [20, 42], [12, 32]], "q", { face: 2, bevel: 2 });
    for (const [a, b] of [[[14, 16], [10, 26]], [[17, 22], [13, 33]], [[20, 30], [16, 41]], [[22, 12], [16, 20]]]) s.spike(a, b, 2.4, "q", 4);
    // the cage: deep dark, souls in it, ribs over them
    s.plate([[22, 14], [46, 13], [49, 26], [44, 41], [27, 42], [21, 28]], "a", { face: 1, bevel: 0 });
    for (const [u, v, r] of p3 ? [[41, 35, 1.6]] : [[27, 21, 2.2], [42, 20, 2], [28, 34, 2], [41, 34, 2.4]]) { s.ball(u, v, r, "s", { top: 6 }); s.stroke([[u, v - r - 1], [u - 1, v - r - 3]], "s3", { free: true }); }
    s.star(34, 26, 7, 4);
    for (let i = 0; i < 5; i++) {
      const y = 14 + i * 6;
      s.horn([[i === 1 || i === 2 ? 28 : 33, y - 1], [24, y - 2], [19 + i * 0.6, y + 4], [23 + i, y + 9]], 1.9, "b", { ink: 2 });
      if (!(p3 && (i === 1 || i === 2))) s.horn([[i === 1 || i === 2 ? 40 : 35, y - 1], [44, y - 2], [50 - i, y + 3], [47 - i, y + 8]], 1.9, "b", { ink: 2 });
      else s.horn([[35, y - 1], [42, y - 3], [46, y - 6]], 1.9, "b", { ink: 2 });
    }
    s.star(34, 26, 7, 4);
    // the spine below it
    for (let i = 0; i < 3; i++) { const y = 43 + i * 4.2; s.plate([[28, y], [40, y], [38, y + 4], [34, y + 5.4], [30, y + 4]], "b", { face: 3, bevel: 0.9 }); }
    if (p3) s.crack([[34, 42], [32, 47], [35, 53]], "v4");
    // a collar of quills
    for (const [a, b] of [[[22, 14], [13, 5]], [[27, 11], [22, 1.6]], [[33, 10], [32, 1.6]], [[40, 11], [44, 2]], [[45, 14], [53, 7]]]) s.spike(a, b, 2.4, "q", 4);
    return s.g;
  },

  pelvis(p3) {
    const s = canvas(pal);
    s.plate([[21, 10], [43, 10], [47, 24], [38, 31], [26, 31], [17, 24]], "q", { face: 2, bevel: 1.6 });
    for (const [a, b] of [[[20, 20], [15, 34]], [[25, 24], [22, 39]], [[31, 25], [31, 42]], [[37, 24], [41, 38]], [[43, 20], [49, 33]]]) s.spike(a, b, 3.4, "q", 3);
    s.tube([[19, 11], [32, 14.5], [45, 11]], 2, "c"); s.chain([[18, 11], [32, 14.6], [46, 11]]);
    skull(s, 22, 21, 4.4); skull(s, 33, 25, 5.4); if (!p3) skull(s, 44, 20, 4.2);
    return s.g;
  },

  shoulder(p3) {
    const s = canvas(pal, 64, 64, 0.74, [32, 34]);
    // a mane of quills over a beast's skull for a pauldron
    for (const [a, b] of [[[20, 34], [5, 30]], [[22, 28], [7, 17]], [[27, 24], [18, 6]], [[34, 23], [33, 3]], [[41, 26], [49, 9]], [[22, 40], [10, 46]], [[28, 44], [22, 58]], [[37, 44], [38, 60]], [[44, 40], [53, 52]]]) s.spike(a, b, 3.6, "q", 4);
    s.plate([[18, 32], [24, 22], [36, 20], [46, 26], [49, 36], [42, 41], [37, 49], [30, 47], [26, 41], [19, 39]], "b", { face: 4, bevel: 1.5 });
    s.plate([[25, 31], [31, 29], [33, 35], [27, 37]], "a", { face: 1, bevel: 0 }); s.plate([[38, 30], [44, 31], [43, 36], [38, 36]], "a", { face: 1, bevel: 0 });
    s.ball(29.5, 33, 1.4, "s", { top: 6 }); s.ball(41, 33.4, 1.4, "s", { top: 6 });
    s.stroke([[34, 41], [35, 47]], "b1"); s.crack([[33, 21], [35, 25]], p3 ? "v4" : "v2"); if (p3) s.crack([[24, 24], [22, 30]], "v4");
    return s.g;
  },
  far(p3) { return parts.shoulder(p3); },

  upper(p3) {
    const s = canvas(pal);
    s.tube([[32, 8], [32, 31]], [[0, 5], [12, 4], [23, 3.6]], "b"); s.stroke([[34, 12], [34, 28]], "b2");
    for (const [a, b] of [[[29, 12], [23, 22]], [[29, 18], [24, 28]], [[35, 12], [40, 22]]]) s.spike(a, b, 2.4, "q", 4);
    s.spike([30, 31], [23, 37], 2.4, "b"); s.ball(32, 31, 3.8, "b"); if (p3) s.crack([[32, 10], [33, 16], [31, 22]], "v4");
    return s.g;
  },
  fist(p3) {
    const s = canvas(pal);
    s.tube([[32, 9], [32, 28]], [[0, 3.6], [10, 4], [19, 3.2]], "b"); s.stroke([[33, 11], [33, 25]], "b2");
    for (const y of [14, 18, 22]) s.stroke([[28, y], [36, y + 1]], "t4");
    s.plate([[26, 24], [38, 24], [38, 29.5], [26, 29.5]], "c", { face: 3, bevel: 1 }); s.stroke([[27, 27], [37, 27]], "s4");
    s.plate([[27, 30], [36, 30], [38, 34], [35, 39], [28, 39], [26, 34]], "b", { face: 4, bevel: 1.1 }); for (const u of [29.5, 32.5]) s.stroke([[u, 33], [u, 38]], "b2");
    if (p3) s.crack([[31, 10], [33, 14]], "v4");
    return s.g;
  },
  claw(p3) {
    const s = canvas(pal);
    s.tube([[32, 9], [32, 28]], [[0, 3.6], [10, 4], [19, 3.2]], "b"); s.stroke([[33, 11], [33, 25]], "b2");
    s.plate([[26, 23], [38, 23], [38, 28.5], [26, 28.5]], "c", { face: 3, bevel: 1 }); s.stroke([[27, 26], [37, 26]], "s4");
    // a hand far too long
    s.oval(32, 32, 5.4, 4.2, "b");
    for (const q of [[[28, 34], [23, 42], [24, 53]], [[31, 35], [29, 46], [31, 58]], [[34, 35], [36, 46], [36, 57]], [[36, 34], [42, 41], [43, 51]], [[37, 31], [44, 33], [46, 40]]]) s.horn(q, 1.7, "b", { ink: 2 });
    return s.g;
  },

  thigh(p3) {
    const s = canvas(pal, 64, 64, 0.91, [32, 12]);
    s.tube([[32, 11], [31, 28], [32, 46]], [[0, 8], [12, 7], [35, 3.6]], "q");
    for (const [a, b] of [[[27, 14], [22, 26]], [[29, 22], [25, 34]], [[35, 14], [40, 26]], [[34, 24], [37, 36]]]) s.spike(a, b, 3, "q", 4);
    s.tube([[32, 30], [32, 46]], 2.6, "b"); if (p3) s.crack([[32, 14], [34, 20], [31, 26]], "v4");
    return s.g;
  },
  // a beast's leg: thin bone, a tuft at the hock, a cloven foot
  shin(p3) {
    const s = canvas(pal, 64, 64, 0.91, [32, 12]);
    s.tube([[32, 10], [28, 26], [33, 46]], [[0, 4], [10, 3], [38, 2.6]], "b"); s.stroke([[33, 14], [30, 26], [34, 42]], "b6");
    for (const [a, b] of [[[28, 20], [19, 30]], [[28, 26], [20, 37]]]) s.spike(a, b, 2.6, "q", 4);
    s.oval(33, 12, 4.6, 4.4, "b"); s.spike([36, 11], [43, 6], 2.4, "b");
    s.plate([[29, 46], [37, 46], [40, 53], [38, 60], [33, 60], [32, 54], [30, 60], [25, 60], [26, 53]], "q", { face: 4, bevel: 1.2 }); s.plate([[36, 48], [40, 53], [47, 60], [39, 60]], "q", { face: 5, bevel: 1 });
    if (p3) s.crack([[30, 18], [30, 26], [33, 34]], "v4");
    return s.g;
  },

  // quills standing from its back
  back(p3) {
    const s = canvas(pal);
    const list = [[-96, 28, 4], [-78, 36, 4.4], [-60, 41, 4.6], [-43, 43, 4.6], [-26, 40, 4.4], [-10, 33, 4]];
    list.forEach(([deg, len, w], i) => { if (p3 && i % 2) len *= 0.7; const a = (deg - 90) * Math.PI / 180, o = [36, 48]; s.spike([o[0] + Math.cos(a) * 6, o[1] + Math.sin(a) * 6], [o[0] + Math.cos(a) * len, o[1] + Math.sin(a) * len], w, "q", i % 2 ? 3 : 4); s.stroke([[o[0] + Math.cos(a) * len * 0.6, o[1] + Math.sin(a) * len * 0.6], [o[0] + Math.cos(a) * len * 0.94, o[1] + Math.sin(a) * len * 0.94]], "b5"); });
    s.oval(38, 49, 13, 8, "q");
    return s.g;
  },
  flame: (p3) => flames(pal, p3),

  mantle(p3) {
    const s = canvas(pal, 128, 64);
    return cloth(s, p3
      ? { long: 62, wide: [[0, 14], [62, 20]], mat: "t", folds: 4, seed: 41, trim: "s4", tears: [[-0.7, 26, 0.2], [-0.2, 34, 0.2], [0.3, 20, 0.2], [0.8, 30, 0.2]] }
      : { long: 90, wide: [[0, 14], [40, 22], [90, 26]], mat: "t", folds: 5, seed: 41, tears: [[-0.84, 30, 0.14], [-0.5, 18, 0.14], [-0.16, 34, 0.16], [0.2, 14, 0.14], [0.54, 32, 0.16], [0.86, 20, 0.14]], holes: [[52, 22, 3], [64, 40, 3]] }).g;
  },
  tabard(p3) { const s = canvas(pal); return cloth(s, { long: p3 ? 30 : 44, wide: [[0, 7], [44, 9]], mat: "t", folds: 2, seed: 43, trim: p3 ? "s4" : "", tears: [[-0.6, 16, 0.34], [0.1, 10, 0.3], [0.7, 19, 0.34]] }).g; },
  scarf() { return canvas(pal).g; },
};

// The hook at the end of its chain (PrototypeSummonerForm.HookPivot) and the whip's handle, a leg bone
// bound in hide (HandlePivot: the fist), pointing along +x; and a rib of its cage (PrototypeCageRib),
// lying across with its hollow side down (a shot, so it goes beside its class).
const gear = {
  SummonerHandle: {
    w: 32, h: 16, draw(p3) {
      const s = canvas(pal, 32, 16);
      s.oval(4, 5.6, 2.2, 2.2, "b"); s.oval(4, 10.4, 2.2, 2.2, "b"); s.tube([[5, 8], [26, 8]], [[0, 2.4], [8, 2], [21, 2.8]], "b");
      s.tube([[8, 8], [17, 8]], 2.6, "t"); for (const u of [10, 13, 16]) s.stroke([[u, 6], [u + 1, 10]], "t5");
      s.plate([[24, 4.4], [28, 5.4], [29, 8], [28, 10.6], [24, 11.6]], "c", { face: 4, bevel: 1 }); s.stroke([[26, 6], [26, 10]], p3 ? "s5" : "s4");
      return s.g;
    },
  },
  SummonerHook: {
    w: 26, h: 26, draw(p3) {
      const s = canvas(pal, 26, 26);
      s.horn([[4, 13], [12, 6], [21, 9], [23, 17], [16, 21]], 3.2, "b"); s.horn([[8, 11], [9, 4], [15, 2]], 1.8, "b"); s.oval(4.6, 13, 2.6, 3.2, "c");
      s.stroke([[9, 10], [14, 8], [19, 10]], p3 ? "s5" : "s4"); if (p3) s.crack([[20, 9], [21, 14]], "s4");
      return s.g;
    },
  },
};
const shots = {
  PrototypeCageRib: {
    w: 60, h: 26, draw(p3) {
      const s = canvas(pal, 60, 26);
      for (const [a, b] of [[[15, 9], [11, 2]], [[45, 9], [49, 2]]]) s.spike(a, b, 2.4, "q", 4);
      s.tube([[3, 22], [9, 13], [19, 7.4], [30, 6], [41, 7.4], [51, 13], [57, 22]], [[0, 0.9], [14, 3], [33, 4], [52, 3], [66, 0.9]], "b");
      s.stroke([[12, 12], [20, 8], [30, 6.4], [40, 8], [48, 12]], "b6");
      s.plate([[26, 2], [34, 2], [35.4, 7], [34, 11], [26, 11], [24.6, 7]], "c", { face: 4, bevel: 1 }); s.ball(30, 6.6, 2.4, "s", { top: 6 });
      if (p3) { s.crack([[14, 12], [18, 9], [20, 11]], "s4"); s.crack([[40, 7], [43, 10], [47, 10]], "s4"); }
      return s.g;
    },
  },
};

module.exports = { pal, parts, gear, shots, rest: { lean: 14, pose: { thighF: -58, shinF: 40, thighR: -18, shinR: 52, upR: 40, foR: -22, upF: -2, foF: -40, head: -4 } } };
