"use strict";
// Prototype-02, THE VESSEL MADE WHOLE (D-097, 2026-12-27; the owner: "que el prototipo 2 tenga todas las variantes
// del prototipo 1 ... y le metieras mas brazos y se vea prestigioso como un ser completo"): the Failed Vessel
// repaired, and the four Souls that woke Prototype-01 one at a time are all in it. One body, frontal and still like an idol, and a pair of arms
// for each: the Mage's raised with staff and tome, the Ranger's spread with bow and arrows, the Warrior's
// with a greatsword each, the Summoner's low in front, the whip between them. Porcelain bone mended with
// gold, night steel, and each Soul's own cloth and fire, in one gold.
//
// Pieces like those of Prototype-01 (tools/prototype/kit.js), but each in a cell of its own size:
//   name: { w, h, at: [joint x, joint y], draw(p3, mirror) }
// Limbs hang DOWN from their joint; what a hand holds lies along +x (the bow and the tome stand).
//
// tools/gen_prototype02.js lays them on one sheet (CELLS) and Content/NPCs/Bosses/PrototypeWholeRig.cs turns each
// round its joint (BONES). Both tables are in that file too, and tests/PrototypeWholeSourceSmokeTest.ps1 compares
// them: change them in both.
const { F, canvas, cloth } = require("./kit.js");

const pal = {
  ...F.ramp("b", ["302840", "4C4262", "726680", "9A8D92", "D0C4B2", "FFFCF0"]),   // porcelain bone
  ...F.ramp("a", ["10121F", "1B2036", "2A3152", "404C78", "6474A8", "A2B4DC"]),   // night steel
  ...F.ramp("g", ["481E18", "743C1A", "A66820", "D29630", "F6D674", "FFFBE0"]),   // the gold it was mended with
  ...F.ramp("r", ["240912", "46101E", "741C2C", "A83038", "D85C4C", "F69A78"]),   // the Warrior's cloth
  ...F.ramp("u", ["0C1030", "161E4E", "233A84", "3660B4", "5C92DC", "A4D0F8"]),   // the Mage's
  ...F.ramp("e", ["0A1C18", "12342A", "1E5240", "327A56", "58A870", "9CDC98"]),   // the Ranger's
  ...F.ramp("t", ["1E0C2C", "38164A", "58226E", "7E3A94", "AC66BE", "DCA4E2"]),   // the Summoner's
  ...F.ramp("l", ["1E1424", "3A2434", "5E3C40", "86604C", "B08C68", "DCC49C"]),   // leather
  // the four fires, and the gold one they make together
  ...F.ramp("R", ["8E2416", "E0481A", "FF8436", "FFC46E", "FFF0CC"]), ...F.ramp("U", ["1050A0", "1C8CE8", "5CC4FF", "B4ECFF", "F2FDFF"]),
  ...F.ramp("E", ["1C7830", "36C840", "86F05C", "D0FF9C", "F8FFE4"]), ...F.ramp("T", ["7A1CA0", "C832D8", "F474E8", "FFBCF2", "FFF0FC"]),
  v1: "8A5418", v2: "D8922C", v3: "FFC640", v4: "FFE27E", v5: "FFF7DC", v6: "FFFFFF", v: "D8922C",
};
const LIT = ["v2", "v3", "v4", "v5", "v6", ...["R", "U", "E", "T"].flatMap((m) => [2, 3, 4, 5].map((n) => m + n))];
const FIRES = ["R", "U", "E", "T"];              // Warrior, Mage, Ranger, Summoner

// a canvas whose drawing can be mirrored: the shapes change sides, the light does not
function C(w, h, mirror = false) {
  const s = canvas(pal, w, h);
  if (!mirror) return s;
  const q = ([u, v]) => [w - u, v], m = {};
  for (const n of ["plate", "tube", "stroke", "horn", "chain", "crack"]) m[n] = s[n];
  s.plate = (p, k, o) => m.plate(p.map(q), k, o); s.tube = (p, r, k, o) => m.tube(p.map(q), r, k, o); s.stroke = (p, k, o) => m.stroke(p.map(([u, v]) => [w - u + 0.01, v]), k, o);
  const oval = s.oval, dot = s.dot;
  s.oval = (u, v, a, b, k, o) => oval(w - u, v, a, b, k, o); s.ball = (u, v, r, k, o) => s.oval(u, v, r, r, k, o); s.dot = (u, v, k, o) => dot(w - u, v, k, o);
  s.horn = (pts, r, k, o) => { const long = F.curve(pts).long; return s.tube(pts, [[0, r], [long * 0.55, r * 0.7], [long, 0.35]], k, o); };
  s.spike = ([bu, bv], [tu, tv], w0, k, face = 4) => { const l = Math.hypot(tu - bu, tv - bv) || 1, nx = (-(tv - bv) / l) * w0, ny = ((tu - bu) / l) * w0; return s.plate([[bu + nx, bv + ny], [tu, tv], [bu - nx, bv - ny]], k, { face, bevel: 0.9 }); };
  return s;
}
// gold in a crack: the mend that shows; in phase 3 it opens again and light comes out
const seam = (s, pts, p3) => { s.stroke(pts, p3 ? "v4" : "g4"); if (p3) s.stroke(pts.map(([u, v]) => [u + 1, v]), "v2"); return s; };
const gem = (s, u, v, r, fire) => { s.ball(u, v, r + 1.2, "g"); s.ball(u, v, r, fire, { ink: 0, top: 4 }); s.dot(u - r * 0.35, v - r * 0.4, fire + "5"); return s; };
const star = (s, u, v, long, wide) => {
  for (let i = -long; i <= long; i++) s.dot(u, v + i, Math.abs(i) < long * 0.45 ? "v6" : Math.abs(i) < long * 0.8 ? "v5" : "v4", { free: true });
  for (let i = -wide; i <= wide; i++) s.dot(u + i, v, Math.abs(i) < wide * 0.5 ? "v6" : Math.abs(i) < wide ? "v5" : "v4", { free: true });
  for (const [x, y] of [[1, 1], [-1, 1], [1, -1], [-1, -1]]) s.dot(u + x, v + y, "v4", { free: true });
};

// ---- the body --------------------------------------------------------------------------------------
const pieces = {
  // Behind everything: the wheel its wings have become. A ring in two rims, sixteen blades of night steel
  // tipped with gold, and the four Souls set in it at the quarters.
  halo: { w: 200, h: 200, at: [100, 100], draw(p3) {
    const s = C(200, 200), c = 100;
    for (let i = 0; i < 16; i++) {
      if (p3 && [2, 7, 13].includes(i)) continue;
      const a = (i * Math.PI) / 8, big = i % 2 === 0, r0 = 58, r1 = big ? 96 : 82, half = big ? 5 : 4, co = Math.cos(a), si = Math.sin(a);
      const at = (r, w) => [c + co * r - si * w, c + si * r + co * w];
      s.plate([at(r0, -half * 0.6), at(r0 + 12, -half), at(r1, 0), at(r0 + 12, half), at(r0, half * 0.6)], "a", { face: 3, bevel: 1 });
      s.stroke([at(r0 + 2, 0), at(r1 - 2, 0)], "g3"); s.plate([at(r1 - 13, -2.3), at(r1, 0), at(r1 - 13, 2.3)], "g", { face: 4, bevel: 0.8 });
    }
    const ring = (r, wide, m) => s.lay((u, v) => {
      const d = Math.hypot(u - c, v - c), a = Math.atan2(v - c, u - c); if (Math.abs(d - r) > wide) return "";
      if (p3 && a > -2.5 && a < -2.05) return "";
      const nx = (u - c) / d, ny = (v - c) / d, side = (d - r) / wide; return m + F.roundTone(nx * side, ny * side, 5, [-0.51, -0.86]);
    });
    ring(56, 3.2, "g"); ring(47, 1.6, "g");
    for (let i = 0; i < 32; i++) { const a = (i * Math.PI) / 16; if (p3 && a > 3.75 && a < 4.3) continue; const q = [c + Math.cos(a) * 51.5, c + Math.sin(a) * 51.5]; s.dot(...q, i % 2 ? "g2" : "v3", { free: true }); }
    FIRES.forEach((f, i) => { const a = -Math.PI * 0.75 + (i * Math.PI) / 2, q = [c + Math.cos(a) * 56, c + Math.sin(a) * 56]; s.ball(...q, 8, "g"); s.ball(...q, 5.6, "a", { top: 2 }); s.ball(...q, 4.6, f, { ink: 0, top: 4 }); s.dot(q[0] - 1.6, q[1] - 1.8, f + "5"); });
    return s.g;
  } },

  head: { w: 84, h: 92, at: [42, 80], draw(p3) {
    const s = C(84, 92);
    // the horns, swept out and up, banded in gold
    for (const m of [1, -1]) {
      const x = (n) => 42 + (n - 42) * m;
      if (p3 && m < 0) { s.horn([[x(56), 42], [x(66), 42], [x(71), 36]], 4.6, "b"); continue; }
      s.horn([[x(56), 42], [x(68), 42], [x(76), 32], [x(76), 16], [x(71), 6]], 4.8, "b"); s.stroke([[x(66), 37], [x(68), 46]], "g4"); s.stroke([[x(71), 34], [x(75), 41]], "g4"); s.stroke([[x(73), 26], [x(79), 28]], "g3");
    }
    // the helm: a long mask of bone, drawn to a point
    s.plate([[42, 20], [54, 25], [60, 38], [58, 54], [50, 68], [42, 78], [34, 68], [26, 54], [24, 38], [30, 25]], "b", { face: 4, bevel: 1.6 });
    // cheeks lapped over it
    s.plate([[24, 40], [33, 50], [37, 66], [40, 77], [32, 68], [25, 55]], "b", { face: 5, bevel: 1.1 }); s.plate([[60, 40], [51, 50], [47, 66], [44, 77], [52, 68], [59, 55]], "b", { face: 3, bevel: 1.1 });
    // the face: nothing in it but the star
    s.plate([[30, 40], [42, 45], [54, 40], [53, 53], [47, 63], [42, 72], [37, 63], [31, 53]], "a", { face: 1, bevel: 0.8, tones: [2, 2, 1, 1] });
    // the brow, gold, meeting in the middle
    s.plate([[24, 35], [42, 42], [60, 35], [60, 40], [42, 48], [24, 40]], "g", { face: 4, bevel: 1 });
    // the crown: five points, a Soul in each of four and the light they make in the fifth
    const point = (u, tip, half, foot = 31) => s.plate([[u - half, foot], [u - half * 0.55, foot - (foot - tip) * 0.45], [u, tip], [u + half * 0.55, foot - (foot - tip) * 0.45], [u + half, foot]], "g", { face: 4, bevel: 1 });
    if (!p3) point(26, 13, 4.2, 33); else s.plate([[22, 33], [24, 25], [26, 28], [28, 24], [30, 33]], "g", { face: 4 });
    point(58, 13, 4.2, 33); point(33, 7, 4.2); point(51, 7, 4.2); point(42, 0.8, 5);
    s.plate([[22, 30], [42, 35], [62, 30], [62, 35.5], [42, 41], [22, 35.5]], "g", { face: 3, bevel: 1.1 });
    [[26, "R"], [33, "U"], [51, "E"], [58, "T"]].forEach(([u, f]) => { const v = Math.abs(u - 42) > 12 ? 28 : 26; s.ball(u, v, 2, f, { top: 4 }); s.dot(u - 0.6, v - 0.8, f + "5"); });
    s.oval(42, 25, 2.4, 3.6, "v", { top: 5 }); s.dot(41, 23, "v6");
    // what was mended
    seam(s, [[52, 27], [55, 31]], p3); seam(s, [[28, 47], [31, 55], [30, 60], [35, 67]], p3); seam(s, [[56, 46], [53, 56], [54, 61]], p3); if (p3) seam(s, [[34, 24], [31, 30]], p3);
    star(s, 42, 53, 9, 5);
    return s.g;
  } },

  torso: { w: 104, h: 92, at: [52, 36], draw(p3) {
    const s = C(104, 92), x = (n, m) => 52 + n * m;
    // the black body: a broad yoke for eight shoulders, drawn in hard at the waist
    s.plate([[16, 20], [34, 8], [70, 8], [88, 20], [87, 36], [78, 50], [68, 62], [64, 82], [40, 82], [36, 62], [26, 50], [17, 36]], "a", { face: 3, bevel: 2, tones: [5, 4, 2, 1] });
    for (const m of [1, -1]) { s.stroke([[x(29, m), 30], [x(24, m), 46]], "a5"); s.stroke([[x(33, m), 26], [x(29, m), 42]], "a2"); }
    // the belly: plates of bone stacked, each with its hem of gold
    for (let i = 0; i < 5; i++) { const y = 51 + i * 5.6, w0 = 13 - i * 1.1; s.plate([[52 - w0, y], [52 + w0, y], [52 + w0 - 2, y + 4.4], [52, y + 7], [52 - w0 + 2, y + 4.4]], "b", { face: i % 2 ? 3 : 4, bevel: 1 }); s.stroke([[52 - w0 + 2.4, y + 4.2], [52, y + 6.4], [52 + w0 - 2.4, y + 4.2]], "g3"); }
    // the breastplates, wings folded over the soul
    for (const m of [1, -1]) {
      const near = m < 0;
      s.plate([[x(5, m), 14], [x(24, m), 10], [x(36, m), 20], [x(34, m), 34], [x(24, m), 44], [x(9, m), 52], [x(14, m), 38]], "b", { face: near ? 5 : 4, bevel: 1.6 });
      s.plate([[x(12, m), 41], [x(25, m), 37], [x(31, m), 39], [x(22, m), 48], [x(8, m), 55]], "b", { face: near ? 4 : 3, bevel: 1.2 });
      s.stroke([[x(8, m), 15], [x(24, m), 12], [x(34, m), 20], [x(32, m), 33], [x(23, m), 42]], "g4"); s.stroke([[x(24, m), 46], [x(10, m), 53]], "g3");
      seam(s, [[x(29, m), 17], [x(25, m), 23], [x(28, m), 29], [x(23, m), 34]], p3); if (p3 || near) seam(s, [[x(19, m), 13], [x(21, m), 19], [x(17, m), 24]], p3);
    }
    if (p3) { seam(s, [[52, 56], [49, 63], [54, 70], [51, 78]], p3); }
    // the gorget
    s.plate([[38, 10], [44, 4], [60, 4], [66, 10], [59, 17], [52, 21], [45, 17]], "g", { face: 3, bevel: 1.3 }); s.plate([[44, 9], [52, 7], [60, 9], [52, 16]], "a", { face: 2, bevel: 0.8 });
    // the core, whole: a rosette with the four fires round one star
    for (let i = 0; i < 8; i++) { const a = (i * Math.PI) / 4, q = (r, w) => [52 + Math.cos(a) * r - Math.sin(a) * w, 36 + Math.sin(a) * r + Math.cos(a) * w]; if (p3 && (i === 1 || i === 4)) continue; s.plate([q(9, -3.4), q(17, 0), q(9, 3.4)], "g", { face: i % 2 ? 3 : 4, bevel: 0.9 }); }
    s.ball(52, 36, 12.4, "g"); s.ball(52, 36, 9.6, "a", { top: 2 });
    FIRES.forEach((f, i) => { const a = -Math.PI * 0.75 + (i * Math.PI) / 2; s.ball(52 + Math.cos(a) * 11, 36 + Math.sin(a) * 11, 2.8, f, { top: 4 }); s.dot(51.4 + Math.cos(a) * 11, 35.2 + Math.sin(a) * 11, f + "5"); });
    star(s, 52, 36, 8, 8);
    return s.g;
  } },

  hips: { w: 72, h: 64, at: [36, 10], draw(p3) {
    const s = C(72, 64), x = (n, m) => 36 + n * m;
    s.plate([[22, 6], [50, 6], [54, 20], [46, 32], [26, 32], [18, 20]], "a", { face: 2, bevel: 1.6 });
    for (const m of [1, -1]) {
      s.plate([[x(13, m), 9], [x(22, m), 12], [x(27, m), 28], [x(22, m), 42], [x(15, m), 30]], "b", { face: m < 0 ? 4 : 3, bevel: 1.3 }); s.stroke([[x(22, m), 14], [x(26, m), 28], [x(22, m), 40]], "g4");
      s.plate([[x(6, m), 11], [x(16, m), 11], [x(19, m), 28], [x(12, m), 38], [x(7, m), 28]], "b", { face: m < 0 ? 5 : 4, bevel: 1.3 }); s.stroke([[x(18, m), 28], [x(12, m), 36], [x(8, m), 28]], "g3");
    }
    if (p3) seam(s, [[24, 16], [22, 24], [25, 32]], p3); seam(s, [[52, 16], [49, 23], [52, 29]], p3);
    // the belt, and its buckle
    s.tube([[17, 9], [36, 13], [55, 9]], 3.4, "g"); for (const u of [21, 26, 46, 51]) s.stroke([[u, 6], [u + 0.6, 14]], "g1");
    s.plate([[36, 4], [44, 12], [36, 22], [28, 12]], "g", { face: 4, bevel: 1.4 }); s.plate([[36, 8], [40, 12], [36, 17], [32, 12]], "v", { face: 4, bevel: 0.8, tones: [5, 5, 3, 2] });
    return s.g;
  } },

  thigh: { w: 32, h: 56, at: [16, 8], draw(p3, m) {
    const s = C(32, 56, m);
    s.tube([[16, 6], [16, 44]], [[0, 8], [14, 7.6], [38, 5]], "a");
    s.plate([[9, 6], [21, 6], [24, 20], [20, 38], [13, 38], [8, 20]], "b", { face: 4, bevel: 1.6 }); s.stroke([[16, 9], [17, 34]], "b6"); s.stroke([[9, 24], [16, 28], [23, 24]], "g4");
    seam(s, [[20, 9], [18, 15], [21, 20]], p3); if (p3) seam(s, [[12, 27], [14, 33]], p3);
    return s.g;
  } },
  shin: { w: 40, h: 72, at: [20, 10], draw(p3, m) {
    const s = C(40, 72, m);
    s.tube([[20, 8], [20, 52]], [[0, 5.4], [12, 6.6], [44, 3.6]], "a");
    s.plate([[14, 14], [26, 14], [27, 28], [23, 50], [18, 50], [13, 28]], "b", { face: 4, bevel: 1.5 }); s.stroke([[20, 18], [21, 46]], "b6");
    // the foot, pointed: it does not touch the ground
    s.plate([[15, 46], [25, 46], [27, 54], [22, 69], [17, 60]], "a", { face: 3, bevel: 1.2 }); s.plate([[17, 47], [24, 47], [26, 54], [22, 69], [20, 58]], "g", { face: 4, bevel: 1 });
    s.stroke([[13, 38], [20, 41], [26, 38]], "g4");
    // the knee, gold, with a spine
    s.spike([20, 8], [30, 0.8], 4, "g"); s.oval(20, 11, 7, 6, "g"); s.oval(20, 11, 3.4, 3, "b", { ink: 3 });
    seam(s, [[23, 21], [21, 27], [24, 32]], p3);
    return s.g;
  } },
};

// ---- the eight arms ---------------------------------------------------------------------------------
// each pair dressed as its class, over the same black limb; the mended gold is what they share
const ARM = { w: 48, h: 48, at: [24, 9] };
const limb = (s, r0, r1) => s.tube([[24, 7], [24, 34]], [[0, r0], [12, r0 * 1.05], [27, r1]], "a");
const cuff = (s, v, half, fire) => { s.plate([[24 - half, v - 2.6], [24 + half, v - 2.6], [24 + half, v + 2.6], [24 - half, v + 2.6]], "g", { face: 4, bevel: 1 }); s.stroke([[24 - half + 1.4, v], [24 + half - 1.4, v]], fire + "3"); s.dot(24, v, fire + "5"); };
// a closed fist, and an open palm turned up (when the limb points up, what it holds floats past it)
const fist = (s, v, k = "b") => { s.plate([[17, v], [31, v], [32, v + 5], [29, v + 10], [19, v + 10], [16, v + 5]], k, { face: 5, bevel: 1.2 }); for (const u of [20.5, 24, 27.5]) s.stroke([[u, v + 4], [u, v + 9]], k + "2"); s.tube([[17, v + 4], [22, v + 6.4], [27, v + 6]], 1.6, k, { ink: 2 }); };
const palm = (s, v, k = "b") => { s.oval(24, v + 2, 6, 4.4, k); for (const [a, b, c, d, e, f] of [[-5, 3, -8, 7, -7, 12], [-2, 5, -3, 10, -2, 14], [2, 5, 2, 10, 3, 14], [5, 3, 7, 7, 7, 12]]) s.horn([[24 + a, v + b], [24 + c, v + d], [24 + e, v + f]], 1.8, k, { ink: 2 }); };
const arms = {
  // plate over plate
  Warrior: { hand: "fist", upper(s, p3) { limb(s, 7, 5.4); s.plate([[16, 8], [30, 6], [33, 20], [28, 31], [19, 31], [15, 20]], "b", { face: 4, bevel: 1.5 }); s.stroke([[17, 24], [24, 28], [32, 24]], "g4"); s.stroke([[24, 10], [24, 24]], "r3"); seam(s, [[20, 11], [22, 17], [19, 21]], p3); s.spike([19, 31], [8, 36], 3, "g"); s.ball(24, 32, 5, "g"); s.ball(24, 32, 2.6, "r"); },
    fore(s, p3) { limb(s, 5.4, 5); s.plate([[15, 10], [24, 6], [33, 10], [34, 20], [30, 28], [18, 28], [14, 20]], "b", { face: 4, bevel: 1.5 }); s.stroke([[24, 8], [24, 26]], "b6"); s.plate([[18, 13], [24, 10], [30, 13], [24, 24]], "r", { face: 4, bevel: 1 }); seam(s, [[31, 13], [29, 19], [31, 23]], p3); cuff(s, 28, 8, "R"); } },
  // a wide sleeve, its hem full of runes
  Mage: { hand: "palm", upper(s) { limb(s, 6, 5); s.plate([[16, 5], [32, 5], [35, 20], [33, 34], [15, 34], [13, 20]], "u", { face: 4, bevel: 1.6 }); s.stroke([[20, 8], [18, 32]], "u2"); s.stroke([[28, 8], [30, 32]], "u2"); s.stroke([[24, 8], [24, 32]], "u5"); s.stroke([[14, 22], [24, 26], [34, 22]], "g4"); },
    fore(s, p3) { limb(s, 5, 4.2); s.plate([[17, 4], [31, 4], [36, 20], [37, 28], [24, 31], [11, 28], [12, 20]], "u", { face: 4, bevel: 1.4 }); s.stroke([[20, 7], [16, 26]], "u2"); s.stroke([[28, 7], [32, 26]], "u2"); s.stroke([[12, 26], [24, 29], [36, 26]], "g4"); for (const [u, v] of [[16, 23], [20, 24.6], [24, 25], [28, 24.6], [32, 23]]) s.dot(u, v, p3 ? "U5" : "U3"); } },
  // leather and wound cloth, long and light
  Ranger: { hand: "fist", upper(s, p3) { limb(s, 5.6, 4.4); s.plate([[17, 5], [31, 5], [33, 16], [28, 27], [20, 27], [15, 16]], "e", { face: 4, bevel: 1.4 }); s.stroke([[24, 7], [24, 25]], "e5"); s.stroke([[16, 17], [24, 21], [32, 17]], "g4"); s.stroke([[20, 28], [28, 31]], "l5"); s.ball(24, 33, 4.2, "g"); seam(s, [[27, 9], [25, 14]], p3); },
    fore(s) { limb(s, 4.6, 4); s.plate([[17, 9], [31, 9], [30, 27], [18, 27]], "l", { face: 4, bevel: 1.4 }); for (const v of [12, 16, 20, 24]) s.stroke([[18, v], [30, v + 2]], "l2"); s.stroke([[24, 10], [24, 26]], "E3"); s.stroke([[17, 9], [31, 9]], "g4"); cuff(s, 28, 7, "E"); } },
  // bare bone, spined, bound in cord
  Summoner: { hand: "palm", upper(s, p3) { limb(s, 5, 4); s.tube([[24, 7], [24, 32]], [[0, 5.6], [8, 4], [20, 4], [25, 5.4]], "b"); for (const v of [13, 17, 21]) s.tube([[19.5, v], [24, v + 2], [28.5, v]], 1.2, "t", { ink: 2 }); s.spike([20, 26], [9, 24], 2.4, "b"); s.spike([20, 19], [11, 15], 2, "b"); s.ball(24, 33, 4.4, "g"); seam(s, [[24, 9], [26, 12]], p3); },
    fore(s) { limb(s, 4, 3.6); s.tube([[24, 8], [24, 28]], [[0, 5], [8, 3.6], [20, 4.6]], "b"); s.plate([[18, 8], [30, 8], [31, 20], [24, 27], [17, 20]], "t", { face: 4, bevel: 1.2 }); s.stroke([[24, 10], [24, 24]], "T3"); s.stroke([[17.6, 19], [24, 25], [30.4, 19]], "g4"); s.spike([30, 14], [40, 10], 2.2, "b"); cuff(s, 28, 6.4, "T"); } },
};
for (const [name, a] of Object.entries(arms)) {
  pieces["upper" + name] = { ...ARM, draw(p3, m) { const s = C(48, 48, m); a.upper(s, p3); return s.g; } };
  pieces["fore" + name] = { ...ARM, draw(p3, m) { const s = C(48, 48, m); a.fore(s, p3); (a.hand === "fist" ? fist : palm)(s, 31); return s.g; } };
}
pieces.foreStaff = { ...ARM, draw(p3, m) { const s = C(48, 48, m); arms.Mage.fore(s, p3); fist(s, 31); return s.g; } };
// the Warrior's pauldrons, in front of every other shoulder: three lames of bone lapped like a wing's feathers, each
// with its hem of gold, a crest over them and a strip of the Warrior's cloth between
pieces.pauldron = { w: 60, h: 60, at: [26, 30], draw(p3, m) {
  const s = C(60, 60, m);
  s.plate([[15, 33], [27, 38], [43, 41], [51, 50], [38, 52], [23, 47]], "b", { face: 3, bevel: 1.2 }); s.stroke([[24, 45.6], [38, 50], [48, 48.6]], "g4");
  s.plate([[13, 25], [27, 28], [46, 33], [56, 42], [40, 43], [21, 39]], "b", { face: 4, bevel: 1.3 }); s.stroke([[21, 37.4], [40, 41.4], [53, 40.8]], "g4");
  s.plate([[14, 22], [30, 23], [48, 28], [53, 33], [36, 34], [16, 31]], "r", { face: 3, bevel: 1.1 });
  s.plate([[11, 20], [17, 12], [27, 9], [38, 12], [50, 21], [57, 30], [40, 28], [22, 27]], "b", { face: 5, bevel: 1.5 }); s.stroke([[13, 20.6], [23, 25.4], [40, 26.4], [54, 28]], "g4"); s.stroke([[18, 14], [27, 11], [37, 14], [47, 21]], "b6");
  // the crest: a blade of gold that runs up and back
  if (!(p3 && m)) { s.horn([[22, 15], [27, 6], [38, 3], [50, 7]], 4.4, "g"); s.stroke([[28, 4], [30, 9]], "g2"); s.stroke([[34, 1], [35, 6]], "g2"); } else s.horn([[22, 15], [25, 8], [31, 6]], 4.4, "g");
  s.tube([[17, 16], [27, 14]], 2.4, "g");
  seam(s, [[44, 18], [41, 21], [43, 25]], p3); if (p3) { seam(s, [[24, 12], [27, 18], [24, 24]], p3); seam(s, [[34, 30], [31, 36], [34, 40]], p3); }
  return s.g;
} };

// ---- what they hold -----------------------------------------------------------------------------------
pieces.sword = { w: 112, h: 40, at: [16, 20], draw(p3) {
  const s = C(112, 40);
  s.tube([[5, 20], [27, 20]], 2.5, "l"); for (const u of [9, 13, 17, 21]) s.stroke([[u, 17.6], [u + 1.6, 22.4]], "g3"); s.ball(4.6, 20, 3.8, "g"); s.ball(4.6, 20, 1.8, "R", { top: 4, ink: 0 });
  s.plate([[30, 12], [44, 9.4], [70, 11], [94, 13], [109, 20], [94, 27], [70, 29], [44, 30.6], [30, 28]], "b", { face: ({ v }) => "b" + (v < 14 ? 4 : v < 20 ? 5 : v < 26 ? 3 : 4), bevel: 1.5, tones: [6, 6, 5, 5] });
  s.plate([[30, 17.4], [70, 17.6], [98, 20], [70, 22.4], [30, 22.6]], "a", { face: 2, bevel: 0.8, tones: [1, 1, 3, 3] }); s.stroke([[32, 20], [52, 20], [74, 20], [95, 20]], (i, m) => (i > m * 0.75 ? "R2" : "R3")); s.stroke([[34, 20], [60, 20]], "R4");
  for (const u of [48, 66]) s.plate([[u, 9.8], [u + 4, 10], [u + 5, 17.4], [u + 1, 17.4]], "g", { face: 4, bevel: 0.7 }), s.plate([[u + 1, 22.6], [u + 5, 22.6], [u + 4, 29.8], [u, 30.2]], "g", { face: 3, bevel: 0.7 });
  s.plate([[24, 4], [30, 2], [32, 12], [36, 20], [32, 28], [30, 38], [24, 36], [27, 20]], "g", { face: 4, bevel: 1.3 }); s.ball(29, 20, 4, "g"); s.ball(29, 20, 2.4, "R", { top: 4, ink: 0 }); s.dot(28, 19, "R5");
  if (p3) { seam(s, [[58, 10], [61, 15], [57, 18]], p3); seam(s, [[84, 13], [81, 18]], p3); }
  return s.g;
} };
pieces.staff = { w: 128, h: 44, at: [48, 22], draw(p3) {
  const s = C(128, 44);
  s.tube([[4, 22], [98, 22]], [[0, 1.4], [12, 2.2], [94, 2.4]], "a"); for (const u of [14, 38, 58, 78]) s.tube([[u, 22], [u + 5, 22]], 3, "g"); s.spike([8, 22], [0.8, 22], 2.4, "g");
  s.horn([[94, 22], [100, 10], [112, 5], [122, 9]], 3.8, "g"); s.horn([[94, 22], [100, 34], [112, 39], [122, 35]], 3.8, "g"); s.horn([[98, 14], [96, 6], [100, 2]], 2, "b"); s.horn([[98, 30], [96, 38], [100, 42]], 2, "b");
  s.ball(95, 22, 4, "g"); s.ball(112, 22, p3 ? 8.4 : 7.2, "U", { top: 4 }); s.ball(111, 21, 3.6, "U", { top: 5, ink: 0 }); star(s, 112, 22, 5, 5);
  return s.g;
} };
pieces.tome = { w: 60, h: 44, at: [30, 38], draw(p3) {
  const s = C(60, 44);
  s.plate([[4, 14], [30, 22], [56, 14], [57, 32], [30, 41], [3, 32]], "u", { face: 3, bevel: 1.4 }); s.stroke([[4, 32], [30, 40], [56, 32]], "g4"); s.stroke([[30, 23], [30, 40]], "g3");
  s.plate([[6, 10], [18, 9], [30, 18], [30, 36], [18, 28], [6, 28]], "b", { face: 5, bevel: 1, tones: [6, 5, 4, 3] }); s.plate([[54, 10], [42, 9], [30, 18], [30, 36], [42, 28], [54, 28]], "b", { face: 4, bevel: 1, tones: [5, 5, 3, 2] });
  for (let i = 0; i < 4; i++) { s.stroke([[10, 14 + i * 4], [18, 14 + i * 4], [26, 19 + i * 4]], i % 2 ? "U2" : "U1"); s.stroke([[50, 14 + i * 4], [42, 14 + i * 4], [34, 19 + i * 4]], i % 2 ? "U1" : "U2"); }
  for (const [u, v, k] of [[20, 5, "U4"], [30, 9, "U5"], [40, 4, "U4"], [26, 2, "U3"], [35, 2, "U3"], ...(p3 ? [[14, 3, "U4"], [46, 2, "U4"]] : [])]) { s.dot(u, v, k, { free: true }); s.dot(u, v + 1, "U2", { free: true }); }
  return s.g;
} };
pieces.bow = { w: 44, h: 128, at: [22, 64], draw(p3, m) {
  const s = C(44, 128, m);
  for (const q of [1, -1]) {
    const v = (n) => 64 + n * q;
    s.horn([[22, v(6)], [30, v(24)], [26, v(44)], [10, v(60)]], 4.6, "e"); s.tube([[24, v(14)], [30, v(26)], [28, v(38)]], [[0, 2.6], [12, 3.4], [25, 1.6]], "g"); s.horn([[28, v(30)], [38, v(36)], [40, v(46)]], 2.6, "b"); s.horn([[20, v(50)], [30, v(56)], [30, v(62)]], 2, "g"); s.ball(29, v(27), 2, "E", { top: 4 });
  }
  s.tube([[22, 54], [21, 64], [22, 74]], 3.6, "l"); for (const v of [58, 62, 66, 70]) s.stroke([[19, v], [25, v + 1]], "g3");
  // (its string is drawn by whoever holds it: it bends to the hand that draws it)
  if (p3) for (const v of [30, 98]) { s.dot(5, v, "E5", { free: true }); s.dot(8, v + 3, "E5", { free: true }); }
  return s.g;
} };
pieces.arrow = { w: 72, h: 16, at: [12, 8], draw() {
  const s = C(72, 16);
  s.tube([[4, 8], [58, 8]], 1.7, "e"); s.stroke([[18, 8], [56, 8]], "E3"); s.plate([[54, 3], [70, 8], [54, 13], [58, 8]], "g", { face: 5, bevel: 0.9 }); s.dot(64, 8, "E5");
  for (const q of [1, -1]) s.plate([[3, 8], [6, 8 + 5 * q], [16, 8 + 4 * q], [19, 8]], "e", { face: 4, bevel: 0.8 });
  return s.g;
} };
pieces.handle = { w: 40, h: 20, at: [12, 10], draw() {
  const s = C(40, 20); s.tube([[4, 10], [30, 10]], [[0, 2.6], [26, 3]], "t"); for (const u of [9, 14, 19, 24]) s.stroke([[u, 7], [u + 1.4, 13]], "g3"); s.ball(4.6, 10, 3.4, "g"); s.plate([[28, 4], [34, 6], [37, 10], [34, 14], [28, 16]], "g", { face: 4, bevel: 1 }); s.ball(31, 10, 1.8, "T", { top: 4, ink: 0 }); return s.g;
} };
// a vertebra of its whip, and the claw at the end
pieces.link = { w: 20, h: 18, at: [9, 10], draw() { const s = C(20, 18); s.spike([8, 7], [4, 0.8], 2.2, "b"); s.plate([[2, 7], [13, 6], [18, 10], [13, 14], [2, 13], [5, 10]], "b", { face: 4, bevel: 1.1 }); s.stroke([[6, 10], [13, 10]], "T3"); s.dot(10, 10, "T5"); return s.g; } };
pieces.claw = { w: 36, h: 32, at: [6, 16], draw() { const s = C(36, 32); s.ball(8, 16, 4.4, "g"); s.ball(8, 16, 2.2, "T", { top: 4, ink: 0 }); s.horn([[11, 14], [22, 5], [33, 9]], 3.4, "b"); s.horn([[11, 18], [22, 27], [33, 23]], 3.4, "b"); s.horn([[12, 16], [22, 16], [30, 16]], 2.4, "g"); return s.g; } };

// ---- cloth: a banner for each Soul, and the tabard with the star of them all ------------------------------
const banner = (mat, seed, long = 118) => ({ w: 128, h: 64, at: [2, 32], draw(p3) {
  const s = canvas(pal, 128, 64);
  return cloth(s, { long: p3 ? long * 0.8 : long, wide: [[0, 7], [36, 13], [long, 19]], mat, folds: 3, seed, trim: "g4", tears: p3 ? [[-0.6, 34, 0.24], [0.1, 20, 0.22], [0.7, 40, 0.24]] : [[0, -9, 0.9]] }).g;
} });
pieces.bannerWarrior = banner("r", 3); pieces.bannerMage = banner("u", 5); pieces.bannerRanger = banner("e", 8); pieces.bannerSummoner = banner("t", 13);
pieces.tabard = { w: 72, h: 40, at: [2, 20], draw(p3) {
  const s = canvas(pal, 72, 40), end = p3 ? 46 : 56;
  s.plate([[2, 12], [36, 10], [end - 10, 9], [end, 20], [end - 10, 31], [36, 30], [2, 28]], "a", { face: ({ v }) => "a" + (v < 15 ? 4 : v < 25 ? 3 : 2), bevel: 1.2 }); s.stroke([[3, 13.4], [36, 11.4], [end - 11, 10.4], [end - 2, 20], [end - 11, 29.6], [36, 28.6], [3, 26.6]], "g4");
  // the star, and a fire at each of its points
  const c = 31; s.plate([[c - 9, 20], [c - 2, 18], [c, 13], [c + 2, 18], [c + 12, 20], [c + 2, 22], [c, 27], [c - 2, 22]], "g", { face: 5, bevel: 0.8 });
  for (const [f, u, v] of [["U", c - 6, 15], ["R", c - 6, 25], ["E", c + 7, 15], ["T", c + 7, 25]]) s.ball(u, v, 1.6, f, { top: 4 });
  return s.g;
} };

// ---- where each piece lies on the sheet, and where its joint is -----------------------------------------------
// name: [x, y, w, h, joint x, joint y] in art pixels. A limb is drawn twice, for the right side of the screen (R)
// and for the left (L): the shape changes sides, the light does not.
const CELLS = {
  halo: [0, 0, 200, 200, 100, 100], head: [200, 0, 84, 92, 42, 80], torso: [284, 0, 104, 92, 52, 36], hips: [388, 0, 72, 64, 36, 10],
  thighR: [460, 0, 32, 56, 16, 8], thighL: [480, 200, 32, 56, 16, 8], shinR: [248, 296, 40, 72, 20, 10], shinL: [288, 296, 40, 72, 20, 10],
  pauldronR: [128, 296, 60, 60, 26, 30], pauldronL: [188, 296, 60, 60, 34, 30],
  upperMageR: [0, 200, 48, 48, 24, 9], upperMageL: [48, 200, 48, 48, 24, 9], upperRangerR: [96, 200, 48, 48, 24, 9], upperRangerL: [144, 200, 48, 48, 24, 9],
  upperWarriorR: [192, 200, 48, 48, 24, 9], upperWarriorL: [240, 200, 48, 48, 24, 9], upperSummonerR: [288, 200, 48, 48, 24, 9], upperSummonerL: [336, 200, 48, 48, 24, 9],
  foreMageR: [384, 200, 48, 48, 24, 9], foreMageL: [432, 200, 48, 48, 24, 9], foreRangerR: [0, 248, 48, 48, 24, 9], foreRangerL: [48, 248, 48, 48, 24, 9],
  foreWarriorR: [96, 248, 48, 48, 24, 9], foreWarriorL: [144, 248, 48, 48, 24, 9], foreSummonerR: [192, 248, 48, 48, 24, 9], foreSummonerL: [240, 248, 48, 48, 24, 9],
  foreStaffR: [288, 248, 48, 48, 24, 9], foreStaffL: [336, 248, 48, 48, 24, 9],
  sword: [328, 156, 112, 40, 16, 20], staff: [200, 156, 128, 44, 48, 22], tome: [328, 320, 60, 44, 30, 38], bow: [460, 64, 44, 128, 22, 64],
  arrow: [328, 364, 72, 16, 12, 8], handle: [424, 360, 40, 20, 12, 10], link: [492, 0, 20, 18, 9, 10], claw: [388, 320, 36, 32, 6, 16],
  bannerMage: [328, 92, 128, 64, 2, 32], bannerRanger: [384, 256, 128, 64, 2, 32], bannerWarrior: [200, 92, 128, 64, 2, 32], bannerSummoner: [0, 296, 128, 64, 2, 32],
  tabard: [424, 320, 72, 40, 2, 20],
};
const SHEET = [512, 384];
// The skeleton, in art pixels from the soul (the star in its chest), the right side of the screen.
const BONES = {
  halo: [0, -50], neck: [0, -16], hips: [0, 38], thigh: [12, 46], tabard: [0, 46], pauldron: [27, -10],
  shoulderMage: [18, -20], shoulderRanger: [26, -11], shoulderWarrior: [28, -3], shoulderSummoner: [20, 10],
  hangMage: [-20, -4], hangRanger: [20, -4], hangWarrior: [-14, 8], hangSummoner: [14, 8],   // its banners
  upperLong: 25, foreLong: 29, thighLong: 34, shinLong: 59,                                   // (the shin to the point of the foot)
};

module.exports = { pal, pieces, LIT, FIRES, CELLS, SHEET, BONES };
