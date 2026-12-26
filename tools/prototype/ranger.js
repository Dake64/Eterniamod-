"use strict";
// The vessel of the Hunt (Prototype-01 woken by a Ranger): lean and long-legged, made to be fast. The
// skull looks out of a deep hood with two ears of horn through it, a scarf streams behind, a quiver of
// bones stands over the shoulder and the shoulders are all feathers of bone. In phase 3 the hood is
// torn back and the scarf burns green.
const { F, canvas, cloth, flames, BASE } = require("./kit.js");

const pal = {
  ...BASE,
  ...F.ramp("t", ["0A1C18", "12342A", "1E5240", "327A56", "58A870", "9CDC98"]),   // hood and cloak: deep wood
  ...F.ramp("s", ["0E3A20", "1C7830", "36C840", "86F05C", "D0FF9C", "F8FFE4"]),   // its Soul: a hunter's fire
  ...F.ramp("l", ["1E1424", "3A2434", "5E3C40", "86604C", "B08C68", "DCC49C"]),   // leather
};

// feathers of bone, lapped, from a root
function feathers(s, list, k = "b") { for (const [b, t, w, f] of list) { s.plate([[b[0], b[1]], [b[0] + (t[0] - b[0]) * 0.5 + w * Math.sign(t[1] - b[1] || 1), b[1] + (t[1] - b[1]) * 0.5 - w], t, [b[0] + (t[0] - b[0]) * 0.5 - w * Math.sign(t[1] - b[1] || 1), b[1] + (t[1] - b[1]) * 0.5 + w]], k, { face: f, bevel: 0.9 }); } }

const parts = {
  head(p3) {
    const s = canvas(pal, 64, 64, 0.7, [30, 56]);
    // the horns come through the hood, swept back
    s.horn([[42, 16], [44, 7], [38, 1]], 3, "c"); 
    if (!p3) {
      // the hood: a peak that droops behind
      s.plate([[4, 27], [12, 15], [24, 6], [36, 5], [47, 13], [52, 24], [51, 36], [44, 46], [40, 40], [44, 30], [38, 21], [30, 24], [27, 36], [31, 49], [25, 55], [15, 50], [12, 37]], "t", { face: 3, bevel: 1.8 });
      s.stroke([[8, 26], [16, 16], [27, 9]], "t5"); s.stroke([[17, 30], [18, 46]], "t1"); s.stroke([[22, 20], [22, 40], [25, 51]], "t2"); s.stroke([[38, 8], [46, 16]], "t4");
    } else {
      s.plate([[6, 34], [13, 26], [20, 28], [24, 40], [31, 49], [25, 55], [15, 50], [11, 42]], "t", { face: 3, bevel: 1.6 });
      s.plate([[22, 20], [28, 10], [38, 8], [47, 14], [50, 24], [44, 22], [34, 20], [27, 28]], "b", { face: 4, bevel: 1.4 });
      s.stroke([[6, 34], [13, 26], [20, 28]], "s4"); s.crack([[33, 9], [31, 14], [35, 19]], "v4");
    }
    // the skull inside it: brow, cheek, a long jaw
    s.plate([[30, 24], [38, 19], [47, 22], [50, 30], [48, 40], [41, 51], [35, 52], [29, 44], [27, 34]], "b", { face: 3, bevel: 1.2 });
    s.plate([[33, 28], [48, 26], [48, 33], [44, 42], [39, 48], [34, 41]], "a", { face: 1, bevel: 0.8, tones: [2, 2, 1, 1] });
    s.plate([[29, 28], [37, 22], [42, 29], [35, 31]], "b", { face: 4, bevel: 0.9 }); s.plate([[43, 29], [45, 23], [50, 26], [50, 31]], "b", { face: 4, bevel: 0.9 });
    s.stroke([[31, 40], [35, 49]], "b1"); if (p3) s.crack([[30, 34], [32, 39], [31, 44]], "v4");
    s.star(42, 34, 5, 3);
    // the near horn
    s.horn([[25, 19], [18, 10], [20, 2]], 3.6, "c");
    return s.g;
  },

  torso(p3) {
    const s = canvas(pal);
    // slim, all sinew: black over leather
    s.plate([[18, 14], [28, 9], [41, 9], [50, 14], [50, 25], [44, 38], [42, 55], [24, 55], [22, 40], [16, 26]], "a", { face: 3, bevel: 2, tones: [4, 3, 2, 1] });
    s.plate([[23, 38], [44, 37], [42, 55], [24, 55]], "l", { face: 3, bevel: 1.4 });
    for (let i = 0; i < 3; i++) s.stroke([[24, 42 + i * 5], [33, 44 + i * 5], [43, 41 + i * 5]], "l1");
    // ribs of bone, thin, curving to the hollow
    for (let i = 0; i < 4; i++) { s.tube([[18 + i, 17 + i * 5.4], [22, 15 + i * 5.6], [27, 17 + i * 5.2]], 1.7, "b"); s.tube([[51 - i, 17 + i * 5.2], [47, 15 + i * 5.4], [42, 17 + i * 5]], 1.6, "b"); }
    s.plate([[29, 14], [40, 14], [43, 25], [39, 37], [30, 37], [26, 25]], "a", { face: 1, bevel: 0 });
    s.crack([[34, 15], [35, 11]], "v3"); if (p3) { s.crack([[29, 27], [23, 31], [22, 37]], "v4"); s.crack([[40, 24], [45, 29], [43, 36]], "v4"); }
    s.star(34, 26, 7, 4);
    // the baldric, and the clasp of the cloak
    s.tube([[18, 14], [23, 31], [43, 43]], 1.9, "l", { top: 5, ink: 2 }); s.star(34, 26, 7, 4); s.ball(41, 40, 2.4, "s", { top: 6 });
    s.plate([[23, 13], [27, 6], [35, 4], [43, 6], [46, 12], [39, 13], [34, 16], [30, 13]], "t", { face: 4, bevel: 1.3 });
    return s.g;
  },

  pelvis(p3) {
    const s = canvas(pal);
    s.plate([[22, 10], [42, 10], [45, 22], [37, 30], [27, 30], [19, 22]], "a", { face: 2, bevel: 1.6 });
    // two belts, pouches, one plate of bone on the hip
    s.tube([[20, 10], [32, 13], [44, 10]], 2.2, "l"); s.tube([[20, 17], [32, 17], [45, 12]], 1.8, "l", { ink: 2 });
    s.plate([[37, 14], [46, 14], [47, 25], [42, 32], [37, 24]], "b", { face: 3, bevel: 1.3 }); s.plate([[18, 15], [25, 15], [25, 26], [20, 31], [16, 24]], "b", { face: 3, bevel: 1.3 });
    s.plate([[26, 16], [33, 16], [33, 23], [26, 23]], "l", { face: 4, bevel: 1 }); s.ball(32, 12, 2, "s", { top: 6 });
    if (p3) s.crack([[42, 16], [44, 22], [41, 27]], "v4");
    return s.g;
  },

  shoulder(p3) {
    const s = canvas(pal, 64, 64, 0.72, [32, 34]);
    const f = [[[30, 38], [16, 56], 4, 2], [[34, 38], [30, 60], 4, 3], [[38, 38], [46, 58], 4, 3], [[26, 34], [8, 46], 4, 3], [[40, 34], [56, 46], 4, 2], [[28, 30], [6, 32], 4, 4], [[30, 28], [12, 15], 4, 4]];
    feathers(s, p3 ? f.filter((_, i) => i !== 2 && i !== 5) : f);
    s.plate([[20, 34], [24, 22], [34, 18], [45, 23], [48, 34], [40, 42], [28, 42]], "l", { face: 3, bevel: 1.6 });
    s.plate([[24, 32], [28, 23], [35, 21], [42, 26], [43, 33], [36, 37], [29, 37]], "b", { face: 4, bevel: 1.2 });
    s.crack([[36, 23], [34, 28], [38, 33]], p3 ? "v4" : "v2");
    return s.g;
  },
  far(p3) { return parts.shoulder(p3); },

  upper(p3) {
    const s = canvas(pal);
    s.tube([[32, 8], [32, 31]], [[0, 5], [10, 5.6], [23, 4]], "a"); s.stroke([[34, 12], [34, 28]], "a5");
    for (const y of [16, 20, 24]) s.stroke([[27, y], [37, y + 1]], "l4");
    s.spike([29, 30], [21, 34], 2.6, "b"); s.ball(32, 31, 3.8, "b"); if (p3) s.crack([[31, 12], [34, 17], [31, 22]], "v4");
    return s.g;
  },
  fist(p3) {
    const s = canvas(pal);
    s.tube([[32, 9], [32, 28]], [[0, 4], [10, 5], [19, 3.8]], "a");
    s.plate([[27, 11], [32, 9], [37, 12], [36, 24], [32, 27], [28, 23]], "l", { face: 4, bevel: 1.2 }); s.stroke([[28, 15], [36, 16]], "s3"); s.stroke([[28, 20], [36, 21]], "s3");
    cuff(s, 32, 27);
    s.plate([[27, 30], [36, 30], [38, 34], [35, 38], [28, 38], [26, 34]], "b", { face: 4, bevel: 1.1 }); for (const u of [29.5, 32.5]) s.stroke([[u, 33], [u, 37]], "b2");
    if (p3) s.crack([[33, 10], [31, 15], [34, 21]], "v4");
    return s.g;
  },
  claw(p3) {
    const s = canvas(pal);
    s.tube([[32, 9], [32, 28]], [[0, 4], [10, 5], [19, 3.8]], "a");
    s.plate([[27, 11], [32, 9], [37, 12], [36, 24], [32, 27], [28, 23]], "l", { face: 3, bevel: 1.2 }); s.stroke([[28, 15], [36, 16]], "s3");
    cuff(s, 32, 27);
    // two fingers and the thumb that hold a string, the others folded
    s.oval(32, 32, 4.8, 3.8, "b"); s.horn([[30, 34], [29, 41], [32, 46]], 1.8, "b", { ink: 2 }); s.horn([[33, 34], [33, 41], [36, 45]], 1.8, "b", { ink: 2 }); s.horn([[36, 31], [40, 35], [38, 40]], 1.7, "b", { ink: 2 }); s.horn([[28, 33], [25, 38], [28, 41]], 1.6, "b", { ink: 2 });
    if (p3) s.crack([[33, 10], [31, 15]], "v4");
    return s.g;
  },

  thigh(p3) {
    const s = canvas(pal, 64, 64, 0.91, [32, 12]);
    s.tube([[32, 11], [32, 46]], [[0, 7.4], [14, 7], [35, 4.2]], "a"); s.stroke([[35, 16], [34, 38]], "a5");
    s.plate([[27, 14], [33, 12], [36, 24], [32, 36], [28, 26]], "b", { face: 4, bevel: 1.3 }); s.tube([[26, 26], [38, 28]], 1.5, "l"); s.tube([[27, 34], [37, 36]], 1.4, "l");
    if (p3) s.crack([[34, 14], [36, 21], [33, 27]], "v4");
    return s.g;
  },
  shin(p3) {
    const s = canvas(pal, 64, 64, 0.91, [32, 12]);
    s.tube([[32, 10], [31, 28], [33, 48]], [[0, 4.6], [10, 5.6], [38, 3]], "a");
    s.plate([[29, 14], [37, 14], [37, 28], [34, 44], [31, 30]], "b", { face: 4, bevel: 1.2 }); s.stroke([[35, 18], [34, 38]], "b6");
    for (const y of [34, 38]) s.stroke([[28, y], [37, y + 1]], "l4");
    // a fin of bone behind the heel, a long pointed foot
    s.spike([29, 42], [16, 34], 3.4, "b", 3); s.plate([[29, 45], [36, 45], [43, 52], [56, 60], [40, 60], [29, 56]], "a", { face: 3, bevel: 1.2 }); s.plate([[34, 47], [38, 48], [56, 60], [43, 59]], "b", { face: 4, bevel: 1 });
    s.spike([35, 10], [43, 4], 3, "b"); s.oval(33, 12, 5.4, 5, "b");
    if (p3) s.crack([[33, 20], [36, 26], [33, 32]], "v4");
    return s.g;
  },

  // the quiver over the rear shoulder, full of bones for arrows
  back(p3) {
    const s = canvas(pal);
    const n = p3 ? 3 : 5;
    for (let i = 0; i < n; i++) { const x = 3 + i * 4, y = 14 - (i % 2) * 5 + i * 1.2; s.tube([[x + 10, y + 24], [x, y + 4]], 0.9, "b"); s.plate([[x - 2, y + 8], [x - 1, y], [x + 3, y + 4], [x + 5, y + 11]], i % 2 ? "s" : "b", { face: i % 2 ? 3 : 4, bevel: 0.8 }); }
    s.plate([[8, 34], [22, 26], [32, 48], [30, 56], [20, 61], [15, 54]], "l", { face: 3, bevel: 1.6 });
    s.tube([[8, 35], [22, 27]], 1.8, "b"); s.tube([[14, 47], [28, 40]], 1.4, "b"); s.stroke([[14, 38], [22, 56]], "l5");
    return s.g;
  },
  flame: (p3) => flames(pal, p3),

  mantle(p3) {
    const s = canvas(pal, 128, 64);
    return cloth(s, p3
      ? { long: 60, wide: [[0, 13], [60, 17]], mat: "t", folds: 3, seed: 31, trim: "s4", tears: [[-0.6, 26, 0.26], [0.1, 18, 0.24], [0.7, 30, 0.28]] }
      : { long: 88, wide: [[0, 13], [40, 18], [88, 15]], mat: "t", folds: 3, seed: 31, tears: [[-0.7, 34, 0.26], [-0.1, 16, 0.22], [0.5, 40, 0.28], [0.9, 20, 0.2]], holes: [[56, 38, 2.6]] }).g;
  },
  tabard(p3) { const s = canvas(pal); return cloth(s, { long: p3 ? 28 : 38, wide: [[0, 6], [38, 7]], mat: "t", folds: 2, seed: 13, trim: p3 ? "s4" : "", tears: [[-0.5, 12, 0.4], [0.5, 17, 0.4]] }).g; },
  scarf(p3) { const s = canvas(pal); return cloth(s, { long: 60, wide: [[0, 5], [20, 6], [60, 4]], mat: "t", folds: 1.6, seed: 17, trim: p3 ? "s4" : "s3", tears: [[-0.5, 14, 0.5], [0.5, 7, 0.4]] }).g; },
};
function cuff(s, u, v) { s.plate([[u - 5, v - 2.4], [u + 5, v - 2.4], [u + 5, v + 2.4], [u - 5, v + 2.4]], "c", { face: 3, bevel: 0.9 }); s.stroke([[u - 4, v], [u + 4, v]], "v3"); s.dot(u - 2, v, "v5"); }

// Its bow, standing: held at its middle, the archer to the left (PrototypeRangerForm.BowPivot, TipBack,
// TipOut: the string's ends are 12 art pixels behind the grip and 50 above and below it).
const gear = {
  RangerBow: {
    w: 44, h: 116, draw(p3) {
      const s = canvas(pal, 44, 116), M = 58;
      for (const d of [-1, 1]) {
        if (p3 && d > 0) s.horn([[27, M + 6], [36, M + 22], [33, M + 38], [24, M + 48], [16, M + 50]], 4, "b"); else s.horn([[27, M + 6 * d], [37, M + 20 * d], [34, M + 38 * d], [24, M + 48 * d], [16, M + 50 * d]], 4.4, "b");
        s.horn([[33, M + 16 * d], [40, M + 22 * d], [41, M + 32 * d]], 2.2, "b"); s.horn([[33, M + 33 * d], [39, M + 40 * d], [37, M + 50 * d]], 1.9, "b", { ink: 2 });
        s.stroke([[29, M + 11 * d], [34, M + 22 * d], [32, M + 36 * d], [25, M + 45 * d]], "s4"); s.stroke([[30, M + 14 * d], [33, M + 24 * d]], "s5");
        for (const v of [16, 27, 37]) s.stroke([[29, M + v * d], [37, M + v * d + 1]], "l3");
        if (p3) s.crack([[34, M + 18 * d], [31, M + 26 * d], [35, M + 33 * d]], "v4");
      }
      s.tube([[27, M - 10], [29, M], [27, M + 10]], 3.4, "l"); for (const v of [-7, -3, 1, 5]) s.stroke([[24, M + v], [32, M + v + 2]], "l5");
      s.oval(30, M - 11, 4.4, 3.4, "b"); s.oval(30, M + 11, 4.4, 3.4, "b"); s.ball(32, M, 2.2, "s", { top: 6 });
      return s.g;
    },
  },
};

// The arrow it plants in the ground as it vaults (PrototypePlantedArrow): heavier than the ones of its
// volley -- a barbed head, a knot of its scarf tied under it that flutters -- pointing UP, four beats.
// It is drawn near-white: the game gives it the Prototype's colour.
const shots = {
  PrototypePlantedArrow: {
    w: 16, h: 36, frames: 4, dark: "7C7C8A",
    pal: { ...F.ramp("n", ["7C7C8A", "9A9AA8", "B4B4C2", "CECEDA", "E6E6EE", "FFFFFF"]) },
    draw(f) {
      const s = canvas(this.pal, 16, 36), sway = [0, 1, 0, -1][f], free = { free: true };
      // the shaft, two pixels, and three ragged vanes low on it
      for (let v = 11; v < 34; v++) { s.dot(7.5, v, v % 6 === 0 ? "n2" : "n4", free); s.dot(8.5, v, "n2", free); }
      for (const [d, k, dark] of [[-1, "n5", "n3"], [1, "n4", "n2"]]) for (let i = 0; i < 4; i++) for (let j = 1; j <= (i === 3 ? 2 : 3); j++) s.dot(8 + d * (j + 0.5), 24.5 + i * 2.6 + j * 0.9, j === 3 ? dark : k, free);
      // the rag of its scarf, tied under the head
      for (const u of [6.5, 7.5, 8.5, 9.5]) { s.dot(u, 13.5, "n5", free); s.dot(u, 14.5, "n3", free); }
      [[10, 14.5, "n5"], [11, 15.5, "n5"], [11, 16.5, "n4"], [12 + sway * 0.5, 17.5, "n4"], [12 + sway, 18.5, "n4"], [12.5 + sway, 19.5, "n3"], [12.5 + sway * 2, 20.5, "n2"], [10, 15.5, "n3"], [10, 16.5, "n3"], [11 + sway * 0.5, 17.5, "n3"], [11 + sway, 18.5, "n2"]].forEach(([u, v, k]) => s.dot(u, v, k, free));
      // the head: a narrow leaf of light, two barbs turned back
      s.plate([[8, 0.8], [10.6, 5.4], [11, 8.4], [14, 13.4], [10, 11.2], [9, 12.6], [7, 12.6], [6, 11.2], [2, 13.4], [5, 8.4], [5.4, 5.4]], "n", { face: 4, bevel: 1 });
      s.stroke([[8, 3 + (f % 2)], [8, 9 + (f % 2)]], "n5"); s.stroke([[7, 6], [7, 10]], "n5");
      return s.g;
    },
  },
};

module.exports = { pal, parts, gear, shots, rest: { lean: 9, scarf: true, pose: { thighF: -44, shinF: 30, thighR: 6, shinR: 40, upR: 34, foR: -30, upF: -4, foF: -46 } } };
