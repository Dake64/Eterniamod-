"use strict";
// The vessel of the Word (Prototype-01 woken by a Mage): a hollow prelate. No legs: a midnight robe
// that hangs on nothing and burns away blue at the hem; a mitre of bone split down the middle; a fan
// of long bones standing behind it like the rays of a halo; sleeves wide as bells. In phase 3 the fan
// is broken, the mitre open and the robe half burnt.
const { F, canvas, cloth, flames, BASE } = require("./kit.js");

const pal = {
  ...BASE,
  ...F.ramp("t", ["0C1030", "161E4E", "233274", "3650A0", "5C7CC8", "98B8EC"]),   // the robe: midnight
  ...F.ramp("s", ["0C2A58", "1050A0", "1C8CE8", "5CC4FF", "B4ECFF", "F2FDFF"]),   // its Soul: a cold star
  ...F.ramp("g", ["3A2432", "6A4438", "A07840", "D0AC5C", "F0DC98", "FFF8DC"]),   // old gold: hems, plaques
};

function bell(s, u, v, p3) {   // the sleeve: a bell of cloth hanging from the forearm
  s.plate([[u - 6, v], [u + 6, v], [u + 10, v + 17], [u + 5, v + 22], [u + 1, v + 19], [u - 4, v + 25], [u - 9, v + 20], [u - 12, v + 26], [u - 13, v + 16]], "t", { face: 3, bevel: 1.6 });
  s.stroke([[u - 3, v + 3], [u - 8, v + 20]], "t1"); s.stroke([[u + 2, v + 3], [u + 3, v + 18]], "t2"); s.stroke([[u - 5, v + 3], [u - 11, v + 17]], "t5");
  s.stroke([[u + 10, v + 16], [u + 5, v + 21], [u + 1, v + 18], [u - 4, v + 24], [u - 9, v + 19], [u - 12, v + 24]], p3 ? "s4" : "g4");
}

const parts = {
  head(p3) {
    const s = canvas(pal, 64, 64, 0.7, [30, 56]);
    // the skull, long and narrow
    s.plate([[20, 28], [24, 18], [32, 14], [42, 15], [48, 22], [50, 32], [46, 42], [38, 53], [34, 54], [27, 46], [21, 37]], "b", { face: 3, bevel: 1.4 });
    s.plate([[30, 29], [47, 26], [48, 33], [44, 42], [38, 50], [33, 44], [30, 36]], "a", { face: 1, bevel: 0.8, tones: [2, 2, 1, 1] });
    // the mitre: one tall leaf of bone, cracked from the tip to the brow (in phase 3 its far half is gone)
    s.plate([[18, 30], [19, 19], [25, 9], [34, 0.6], [35, 28]], "b", { face: 4, bevel: 1.5 });
    if (!p3) s.plate([[34.5, 0.6], [43, 8], [50, 17], [51, 27], [35, 29]], "b", { face: 3, bevel: 1.5 });
    else s.plate([[34.5, 13], [38, 18], [42, 14], [46, 20], [51, 27], [35, 29]], "b", { face: 3, bevel: 1.5 });
    s.stroke([[34, 4], [33, 10], [35, 16], [34, 28]], p3 ? "v5" : "v4"); s.stroke([[35, 12], [36, 17], [35, 28]], "v3");
    s.stroke([[22, 27], [23, 19], [29, 10]], "g4"); if (!p3) s.stroke([[47, 25], [46, 18], [40, 10]], "g4");
    s.tube([[18, 30], [32, 28.4], [50, 26]], 1.8, "g");
    s.ball(33.5, 28, 2.6, "s", { top: 6 });
    // cheek plates and a long jaw
    s.plate([[21, 33], [29, 34], [33, 47], [32, 54], [25, 46]], "b", { face: 3, bevel: 1 }); s.stroke([[26, 37], [30, 49]], "b1");
    if (p3) { s.crack([[24, 34], [27, 40], [26, 46]], "v4"); s.crack([[24, 13], [27, 18], [24, 22]], "v4"); }
    s.star(41, 35, 6, 3);
    return s.g;
  },

  torso(p3) {
    const s = canvas(pal);
    // the robe over a narrow chest
    s.plate([[17, 14], [28, 8], [41, 8], [51, 14], [51, 26], [45, 40], [44, 55], [21, 55], [20, 40], [15, 26]], "t", { face: 3, bevel: 2 });
    s.stroke([[20, 18], [22, 34], [23, 52]], "t5"); s.stroke([[25, 38], [26, 53]], "t1"); s.stroke([[43, 34], [41, 53]], "t1"); s.stroke([[48, 18], [47, 28], [42, 40]], "t2");
    // the stole of bone plaques, one each side
    for (const [x, side] of [[25, 0], [43, 1]]) for (let i = 0; i < 4; i++) { const y = 13 + i * 10, dx = side ? -i * 0.9 : i * 0.7; if (p3 && side && i === 1) continue; s.plate([[x - 3 + dx, y], [x + 3 + dx, y], [x + 3 + dx, y + 8], [x - 3 + dx, y + 8]], "b", { face: side ? 3 : 4, bevel: 1 }); s.dot(x + dx, y + 3, "s4"); s.dot(x + dx, y + 4, "s3"); s.dot(x + dx, y + 5, "s4"); }
    // the hollow and the soul
    s.plate([[30, 14], [38, 14], [40, 25], [37, 37], [31, 37], [28, 25]], "a", { face: 1, bevel: 0 });
    s.stroke([[30, 13], [28, 25], [31, 38], [37, 38], [40, 25], [38, 13]], "g3");
    s.crack([[34, 14], [35, 10]], "v3"); if (p3) { s.crack([[31, 38], [29, 45], [32, 52]], "v4"); s.crack([[38, 38], [40, 46]], "v3"); }
    s.star(34, 26, 7, 4);
    s.plate([[25, 12], [28, 5], [35, 3], [42, 5], [44, 11], [38, 11], [34, 14], [31, 11]], "g", { face: 3, bevel: 1.2 });
    return s.g;
  },

  // the robe's skirt spreads from here; the cloths hang under it
  pelvis(p3) {
    const s = canvas(pal);
    s.plate([[21, 10], [43, 10], [49, 28], [51, 44], [45, 41], [40, 47], [33, 42], [26, 48], [21, 42], [13, 45], [16, 26]], "t", { face: 3, bevel: 1.8 });
    s.stroke([[22, 16], [17, 40]], "t5"); s.stroke([[25, 14], [22, 40]], "t2"); s.stroke([[41, 14], [45, 40]], "t1"); s.stroke([[37, 14], [38, 42]], "t4");
    s.tube([[20, 11], [32, 14.5], [44, 11]], 2.2, "g");
    s.plate([[27, 11], [37, 11], [36, 20], [32, 25], [28, 20]], "b", { face: 4, bevel: 1.2 }); s.ball(32, 16, 2.4, "s", { top: 6 });
    if (p3) s.stroke([[13, 44], [21, 41], [26, 47], [33, 41], [40, 46], [45, 40], [51, 43]], "s4");
    return s.g;
  },

  shoulder(p3) {
    const s = canvas(pal, 64, 64, 0.72, [32, 34]);
    // a mantle of cloth over the shoulder with a plate of bone on top, like an open book
    s.plate([[14, 34], [22, 24], [42, 24], [50, 34], [53, 50], [44, 46], [38, 54], [30, 47], [22, 55], [18, 46], [10, 50]], "t", { face: 3, bevel: 1.6 });
    s.stroke([[22, 30], [18, 46]], "t5"); s.stroke([[42, 30], [45, 44]], "t1");
    s.plate([[16, 32], [24, 17], [33, 22], [33, 37], [24, 34]], "b", { face: 4, bevel: 1.4 });
    if (!p3) s.plate([[33, 22], [43, 17], [50, 31], [42, 34], [33, 37]], "b", { face: 3, bevel: 1.4 });
    else s.plate([[33, 22], [38, 20], [40, 27], [46, 28], [48, 32], [42, 34], [33, 37]], "b", { face: 3, bevel: 1.4 });
    s.stroke([[21, 29], [30, 26]], "g3"); s.stroke([[20, 32], [30, 30]], "g3"); s.crack([[41, 21], [38, 27], [42, 32]], p3 ? "v4" : "v2");
    s.ball(33, 37, 2.8, "s", { top: 6 });
    return s.g;
  },
  far(p3) { return parts.shoulder(p3); },

  upper() {
    const s = canvas(pal);
    s.tube([[32, 8], [32, 31]], [[0, 6], [12, 6.4], [23, 6.6]], "t");
    s.stroke([[29, 12], [28, 28]], "t5"); s.stroke([[34, 12], [35, 30]], "t1");
    return s.g;
  },
  fist(p3) {
    const s = canvas(pal);
    bell(s, 32, 11, p3);
    s.tube([[32, 9], [32, 28]], [[0, 5], [10, 3.6], [19, 2.6]], "b");
    ring(s, 32, 26);
    s.plate([[27, 29], [36, 29], [38, 33], [35, 38], [28, 38], [26, 33]], "b", { face: 4, bevel: 1.1 });
    for (const u of [29.5, 32.5]) s.stroke([[u, 32], [u, 37]], "b2");
    return s.g;
  },
  claw(p3) {
    const s = canvas(pal);
    bell(s, 32, 11, p3);
    s.tube([[32, 9], [32, 28]], [[0, 5], [10, 3.6], [19, 2.6]], "b");
    ring(s, 32, 26);
    s.oval(32, 31, 4.6, 3.6, "b");
    for (const q of [[[29, 33], [27, 40], [28, 47]], [[31, 34], [31, 42], [32, 49]], [[33, 34], [35, 41], [36, 47]], [[35, 33], [39, 38], [41, 43]], [[36, 30], [41, 32], [43, 36]]]) s.horn(q, 1.5, "b", { ink: 2 });
    return s.g;
  },
  thigh() { return canvas(pal).g; },
  shin() { return canvas(pal).g; },

  // the fan of long bones behind the head
  back(p3) {
    const s = canvas(pal);
    const rays = [[-66, 31], [-46, 40], [-25, 45], [-3, 46], [19, 45], [40, 40], [60, 31]];
    rays.forEach(([deg, len], i) => {
      if (p3 && (i === 1 || i === 5)) len *= 0.5;
      const a = (deg - 90) * Math.PI / 180, c = Math.cos(a), n = Math.sin(a), o = [32, 48], at = (r, w) => [o[0] + c * r - n * w, o[1] + n * r + c * w];
      s.plate([at(6, -1.8), at(len * 0.72, -3.2), at(len, 0), at(len * 0.72, 3.2), at(6, 1.8)], "b", { face: i < 3 ? 4 : 3, bevel: 0.9 });
      s.stroke([at(9, 0), at(len * 0.8, 0)], i % 2 ? "s3" : "b2");
    });
    s.oval(32, 49, 11, 6, "g", { bulge: 0.8 });
    return s.g;
  },
  flame: (p3) => flames(pal, p3),

  // the robe itself: the back of it, wide, and the front panel with its runes
  mantle(p3) {
    const s = canvas(pal, 128, 64);
    return cloth(s, { long: p3 ? 92 : 108, wide: [[0, 13], [30, 20], [70, 26], [108, 30]], mat: "t", folds: 5, seed: 21, trim: p3 ? "s4" : "s3",
      tears: p3 ? [[-0.8, 34, 0.2], [-0.3, 20, 0.2], [0.2, 40, 0.24], [0.7, 26, 0.2]] : [[-0.85, 18, 0.16], [-0.45, 10, 0.16], [0, 20, 0.18], [0.45, 9, 0.16], [0.86, 17, 0.16]], holes: p3 ? [[60, 24, 3], [70, 42, 3.4]] : [] }).g;
  },
  tabard(p3) {
    const s = canvas(pal);
    cloth(s, { long: p3 ? 46 : 60, wide: [[0, 7], [40, 9], [60, 10]], mat: "t", folds: 1, seed: 5, trim: "s4", tears: [[-0.5, 9, 0.35], [0.4, 12, 0.35]] });
    for (let i = 0; i < (p3 ? 2 : 4); i++) { const u = 9 + i * 11; s.plate([[u, 28], [u + 7, 28], [u + 7, 36], [u, 36]], "b", { face: 3, bevel: 1 }); s.stroke([[u + 2, 32], [u + 5, 32]], "s4"); s.dot(u + 3, 30, "s3"); s.dot(u + 4, 34, "s3"); }
    return s.g;
  },
  scarf() { return canvas(pal).g; },
};
function ring(s, u, v) { s.plate([[u - 5, v - 2], [u + 5, v - 2], [u + 5, v + 2], [u - 5, v + 2]], "g", { face: 3, bevel: 0.9 }); s.stroke([[u - 3, v], [u + 3, v]], "s4"); }

// Its staff, lying along +x: the fist closes at 32 (PrototypeMageForm.StaffPivot); the star it carries is
// 80 art pixels ahead of it (OrbAt), held in two crescents of bone. And its tome, standing open.
const gear = {
  MageStaff: {
    w: 128, h: 44, draw(p3) {
      const s = canvas(pal, 128, 44);
      s.tube([[4, 22], [40, 21.4], [70, 22.6], [96, 22]], [[0, 1.4], [20, 2.2], [92, 2.6]], "b");
      s.plate([[2, 22], [8, 18.4], [14, 22], [8, 25.6]], "g", { face: 4, bevel: 1 });
      for (const u of [24, 27, 37, 40]) s.stroke([[u, 19], [u + 1, 25]], "g3");
      for (const u of [54, 70, 84]) { s.oval(u, 22, 2.6, 4, "b"); s.dot(u, 22, "s4"); }
      // the crescents
      s.horn([[93, 22], [100, 12], [111, 7], [121, 11]], 3.4, "b"); if (!p3) s.horn([[93, 22], [100, 32], [111, 37], [121, 33]], 3.4, "b"); else s.horn([[93, 22], [100, 32], [108, 35]], 3.4, "b");
      s.horn([[96, 17], [93, 10], [97, 4]], 2.2, "b"); s.horn([[96, 27], [93, 34], [97, 40]], 2.2, "b");
      s.oval(94, 22, 4, 5, "g");
      // the star between them
      s.oval(112, 22, 6.4, 6.4, "s", { top: 6 }); s.star(112, 22, p3 ? 9 : 8, p3 ? 9 : 8);
      return s.g;
    },
  },
  MageTome: {
    // three beats: open, a page lifting, a page turning; and the same for phase 3
    w: 44, h: 36, frames: 6, draw(i) {
      const p3 = i >= 3, f = i % 3, s = canvas(pal, 44, 36);
      s.plate([[3, 10], [21, 7], [21, 29], [3, 31]], "a", { face: 3, bevel: 1.4 }); s.plate([[23, 7], [41, 10], [41, 31], [23, 29]], "a", { face: 2, bevel: 1.4 });
      for (const [u, v] of [[4, 11], [40, 11], [4, 30], [40, 30]]) s.ball(u, v, 1.8, "g");
      s.plate([[6, 9], [21, 6], [21, 26], [6, 28]], "b", { face: 5, bevel: 0.9 }); s.plate([[23, 6], [38, 9], [38, 28], [23, 26]], "b", { face: 4, bevel: 0.9 });
      for (let k = 0; k < 4; k++) { s.stroke([[8, 12 + k * 4], [18 - (k % 2) * 3, 10.4 + k * 4]], k === 1 ? "s4" : "b2"); s.stroke([[26, 10.4 + k * 4], [36 - (k % 2) * 4, 12 + k * 4]], k === 2 ? "s4" : "b2"); }
      s.star(30, 17, p3 ? 5 : 4, p3 ? 5 : 3);
      if (f === 1) s.plate([[22, 6], [30, 2], [31, 21], [22, 26]], "b", { face: 5, bevel: 0.9 });
      if (f === 2) s.plate([[22, 6], [15, 1], [14, 20], [22, 26]], "b", { face: 5, bevel: 0.9 });
      s.tube([[22, 6], [22, 30]], 1.4, "g");
      if (p3) s.stroke([[6, 28], [21, 26], [23, 26], [38, 28]], "s4");
      return s.g;
    },
  },
};

module.exports = { pal, parts, gear, rest: { noLegs: true, over: true, lean: 2, pose: { upR: 30, foR: -28, upF: 4, foF: -30 } } };
