"use strict";
// tools/gen_prototype02.js -- Prototype-02, the Vessel Made Whole (D-097, 2026-12-27; the owner: "que el
// prototipo 2 tenga todas las variantes del prototipo 1 ... y le metieras mas brazos y se vea prestigioso como
// un ser completo"). One body with a pair of arms for each Soul. tools/prototype/whole.js draws its pieces;
// this lays them down, and Content/NPCs/Bosses/PrototypeWholeRig.cs poses them.
//
//   node tools/gen_prototype02.js               draws it into Content/NPCs/Bosses
//   node tools/gen_prototype02.js --out <dir>   into <dir> instead
//
//   Prototype02Parts.png, _Glow, _Phase3, _Phase3_Glow   its pieces, where CELLS says (whole.js)
//   Prototype02.png, _Glow, _Phase3, _Phase3_Glow        the body put together at rest, 4 frames of 560x648:
//                                       what the Codex shows, and what the light fills when it dies
//   Prototype02_Head_Boss.png           its head on the map and the boss bar (tools/prototype/icons.js)
//
// (tools/gen_bosses.ps1 drew the body it had before, one still picture of the Vessel Repaired, D-057.)
const fs = require("fs");
const path = require("path");
const { F: F1, K, P, DARK } = require("./prototype/kit.js");
const W = require("./prototype/whole.js");
const heads = require("./prototype/icons.js");

const args = process.argv.slice(2), at = args.indexOf("--out");
const outDir = at >= 0 ? path.resolve(args[at + 1]) : path.join(path.dirname(__dirname), "Content", "NPCs", "Bosses");
const D = Math.PI / 180;

// ---- the pieces ------------------------------------------------------------------------------------------
// every pixel as { c: [r, g, b], lit }, so that the body and its lights are always cut from the same picture
// (cracked open in phase 3, its bone and its gold have tarnished)
const tarnish = Object.fromEntries(Object.entries(W.pal).map(([k, v]) => [k, /^[bg]\d?$/.test(k) ? v.replace(/../g, (h) => Math.round(parseInt(h, 16) * 0.9).toString(16).padStart(2, "0")) : v]));
const cache = {};
function piece(name, p3) {
  return (cache[name + p3] ??= (() => {
    const [, , w, h, jx, jy] = W.CELLS[name], side = /[RL]$/.test(name) ? name.slice(-1) : "", q = W.pieces[side ? name.slice(0, -1) : name], g = q.draw(p3, side === "L");
    if (g.w !== w || g.h !== h || (side === "L" ? w - q.at[0] : q.at[0]) !== jx || q.at[1] !== jy) throw new Error(`${name}: CELLS says ${[w, h, jx, jy]}, it is drawn ${[g.w, g.h, ...q.at]}`);
    const c = K.colours(g, p3 ? tarnish : W.pal, { dark: DARK, glow: W.LIT, rim: [0.74, 0.9] });
    return { w, h, at: [jx, jy], px: c.map((v, i) => (v ? { c: v, lit: W.LIT.includes(g.k[i]) } : null)) };
  })());
}
const SCALE = 2;
function save(w, h, px, name, lights) {
  const b = new P.Buf(w * SCALE, h * SCALE);
  for (let i = 0; i < px.length; i++) { const q = px[i]; if (!q || (lights && !q.lit)) continue; const x = (i % w) * SCALE, y = Math.floor(i / w) * SCALE; b.rect(x, y, x + SCALE, y + SCALE, P.rgb(...q.c)); }
  P.save(b, path.join(outDir, name + ".png"));
}
function sheet(p3) {
  const [w, h] = W.SHEET, px = new Array(w * h).fill(null), taken = new Uint8Array(w * h);
  for (const [name, [x0, y0, cw, ch]] of Object.entries(W.CELLS)) {
    const q = piece(name, p3);
    for (let y = 0; y < ch; y++) for (let x = 0; x < cw; x++) {
      const i = (y0 + y) * w + x0 + x;
      if (x0 + x >= w || y0 + y >= h || taken[i]) throw new Error(`${name} does not fit where CELLS puts it`);
      taken[i] = 1; px[i] = q.px[y * cw + x];
    }
  }
  return px;
}

// ---- the body put together at rest ---------------------------------------------------------------------------
// The soul stands 15 art pixels over the middle of the frame: Prototype02.CoreLift (24) + 6, in halves.
const FW = 280, FH = 324, SOUL = [140, 147], B = W.BONES;
const rot = ([x, y], a) => [x * Math.cos(a) - y * Math.sin(a), x * Math.sin(a) + y * Math.cos(a)], add = (a, b) => [a[0] + b[0], a[1] + b[1]];
const dimmed = (px, dim) => (dim === 1 ? px : px.map((q) => q && { c: q.c.map((n) => Math.round(n * dim)), lit: q.lit }));
const turned = (q) => ({ w: q.w, h: q.h, at: [q.w - q.at[0], q.at[1]], px: q.px.map((_, i) => q.px[Math.floor(i / q.w) * q.w + q.w - 1 - (i % q.w)]) });
function lay(fr, q, pos, ang, dim = 1, flipY = 1) {
  const co = Math.cos(-ang), si = Math.sin(-ang), px = dimmed(q.px, dim), far = Math.hypot(Math.max(q.at[0], q.w - q.at[0]), Math.max(q.at[1], q.h - q.at[1])) + 1;
  for (let y = Math.max(0, Math.floor(pos[1] - far)); y < Math.min(FH, pos[1] + far); y++) for (let x = Math.max(0, Math.floor(pos[0] - far)); x < Math.min(FW, pos[0] + far); x++) {
    const dx = x + 0.5 - pos[0], dy = y + 0.5 - pos[1], u = Math.floor(dx * co - dy * si + q.at[0]), v = Math.floor((dx * si + dy * co) * flipY + q.at[1]);
    if (u < 0 || v < 0 || u >= q.w || v >= q.h) continue;
    const c = px[v * q.w + u]; if (c) fr[y * FW + x] = c;
  }
}
// cloth: slices of the piece down a bent line (angleAt: 90 degrees = straight down)
function hang(fr, q, pos, angleAt, dim = 1, seg = 4) {
  let p = pos.slice();
  for (let u = 2; u < q.w; u += seg) {
    const a = angleAt((u - 2) / (q.w - 2)), s = { w: seg + 1, h: q.h, at: [0, q.at[1]], px: [] };
    for (let y = 0; y < q.h; y++) for (let x = 0; x <= seg; x++) s.px.push(u + x < q.w ? q.px[y * q.w + u + x] : null);
    lay(fr, s, p, a, dim); p = add(p, rot([seg, 0], a));
  }
}
// the resting pose, PrototypeWholeRig.Rest: degrees from straight down, outward: the upper arm, the forearm
const REST = { Mage: [138, 158], Ranger: [94, 88], Warrior: [62, 40], Summoner: [40, -14] };
// F: the way it faces (-1 left, as every NPC's sheet does): the bow and the tome in the hand on that side, the
// arrows, the staff and the whip in the other
function compose(p3, f, F = -1) {
  const fr = new Array(FW * FH).fill(null), sw = Math.sin((f * Math.PI) / 2), S = [SOUL[0], SOUL[1] + [0, 1, 0, -1][f]], on = (q) => add(S, q), pc = (n) => piece(n, p3);
  const wave = (k, a) => (t) => (90 + a * (1 - 0.35 * t) + 5 * Math.sin((f * Math.PI) / 2 - t * 4 + k) * t * 1.4) * D;
  const line = (a, b, key) => { const n = Math.ceil(Math.hypot(b[0] - a[0], b[1] - a[1])); for (let i = 0; i <= n; i++) { const x = Math.floor(a[0] + ((b[0] - a[0]) * i) / n), y = Math.floor(a[1] + ((b[1] - a[1]) * i) / n); if (x > 0 && y > 0 && x < FW - 1 && y < FH - 1) fr[y * FW + x] = { c: K.hex(W.pal[key]), lit: true }; } };
  lay(fr, pc("halo"), on(B.halo), sw * 0.04, 0.85);
  hang(fr, pc("bannerMage"), on(B.hangMage), wave(0, 30), 0.92); hang(fr, pc("bannerRanger"), on(B.hangRanger), wave(1, -30), 0.92);
  hang(fr, pc("bannerWarrior"), on(B.hangWarrior), wave(2, 15)); hang(fr, pc("bannerSummoner"), on(B.hangSummoner), wave(3, -15));
  const arm = (n, side, dim, fore = "fore" + n) => {
    const j = B["shoulder" + n], [a, b] = REST[n], s = side < 0 ? "L" : "R", A = -a * side * D + sw * 0.02 * side, C = -b * side * D - sw * 0.02 * side;
    const from = on([j[0] * side, j[1]]), elbow = add(from, rot([0, B.upperLong], A)), hand = add(elbow, rot([0, B.foreLong], C));
    return { hand, draw() { lay(fr, pc("upper" + n + s), from, A, dim); lay(fr, pc(fore + s), elbow, C, dim); } };
  };
  const point = (deg) => (F > 0 ? deg : 180 - deg) * D, held = (n, at, deg) => lay(fr, pc(n), at, point(deg), 1, F);   // degrees as if it faced right
  // the Mage's and the Ranger's behind the body
  const staff = arm("Mage", -F, 0.92, "foreStaff"); held("staff", add(staff.hand, [0, 6]), -95); staff.draw();
  const tome = arm("Mage", F, 0.92); tome.draw(); lay(fr, pc("tome"), add(tome.hand, [5 * F, -13 + sw]), 7 * F * D);
  const quiver = arm("Ranger", -F, 0.95); for (const k of [-1, 0, 1]) held("arrow", add(quiver.hand, [-2 * F, 0]), -118 + k * 17); quiver.draw();
  const bow = arm("Ranger", F, 0.95), grip = add(bow.hand, [4 * F, 5]), tip = (u, v) => add(grip, rot([u * F, v], 7 * F * D)); line(tip(-13, -59), tip(-16, 0), "E3"); line(tip(-16, 0), tip(-13, 59), "E3");
  lay(fr, F > 0 ? pc("bow") : turned(pc("bow")), grip, 7 * F * D); bow.draw();
  for (const side of [-1, 1]) { const s = side < 0 ? "L" : "R", hip = on([B.thigh[0] * side, B.thigh[1]]), A = -9 * side * D; lay(fr, pc("thigh" + s), hip, A); lay(fr, pc("shin" + s), add(hip, rot([0, B.thighLong], A)), 4 * side * D); }
  hang(fr, pc("tabard"), on(B.tabard), wave(2, 0));
  lay(fr, pc("hips"), on(B.hips), 0); lay(fr, pc("torso"), S, 0); lay(fr, pc("head"), on(B.neck), sw * 1.2 * D);
  for (const side of [-1, 1]) { const w = arm("Warrior", side, 1); lay(fr, pc("sword"), w.hand, (side > 0 ? 62 : 118) * D, 1, side); w.draw(); lay(fr, pc("pauldron" + (side < 0 ? "L" : "R")), on([B.pauldron[0] * side, B.pauldron[1]]), sw * 1.5 * side * D); }
  // the Summoner's in front of everything, the whip hanging from hand to hand and its claw from the second (the
  // points of PrototypeWholeRig: Hanging and Hung, halved)
  const whip = arm("Summoner", -F, 1), free = arm("Summoner", F, 1);
  held("handle", whip.hand, 150);
  const c = F1.curve([add(whip.hand, rot([22, 0], point(150))), ...[[-42, 94 + sw], [-9, 113 - sw], [23, 99 + sw]].map(([u, v]) => on([u * F, v])), ...[[0, 2], [13, -2], [19, 20]].map(([u, v]) => add(free.hand, [u * F, v]))]);
  for (let t = 4; t < c.long - 6; t += 8.4) { let j = 1; while (c.at[j] < t) j++; const [x0, y0] = c.p[j - 1], [x, y] = c.p[j]; lay(fr, pc("link"), [x, y], Math.atan2(y - y0, x - x0), 1, F); }
  const e = c.p[c.p.length - 1], e0 = c.p[c.p.length - 4]; lay(fr, pc("claw"), e, Math.atan2(e[1] - e0[1], e[0] - e0[0]), 1, F);
  whip.draw(); free.draw();
  return fr;
}

if (require.main === module) {
  fs.mkdirSync(outDir, { recursive: true });
  for (const p3 of [false, true]) {
    const tag = p3 ? "_Phase3" : "", parts = sheet(p3);
    save(...W.SHEET, parts, "Prototype02Parts" + tag, false); save(...W.SHEET, parts, "Prototype02Parts" + tag + "_Glow", true);
    const frames = [0, 1, 2, 3].flatMap((f) => compose(p3, f));
    save(FW, FH * 4, frames, "Prototype02" + tag, false); save(FW, FH * 4, frames, "Prototype02" + tag + "_Glow", true);
  }
  const head = heads.icons.whole(W.pal).g;
  P.save(K.sheet([K.colours(head, W.pal, { dark: DARK, glow: W.LIT, rim: [0.74, 0.9] })], heads.W, heads.H), path.join(outDir, "Prototype02_Head_Boss.png"));
  console.log("  Prototype02");
}
module.exports = { compose, piece, sheet, FW, FH, SOUL };
