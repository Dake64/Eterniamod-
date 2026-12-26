"use strict";
// tools/gen_prototype.js -- Prototype-01's body in pieces (D-079, 2026-12-25; the owner: "mejora el
// boss prototipo 1, en cuestion de patron de ataques y diseño y todo"). Until now each form was one
// still frontal drawing with one arm that moved. Now it is a skeleton: this draws its pieces and
// Content/NPCs/Bosses/PrototypeRig.cs poses them.
//
//   node tools/gen_prototype.js                 draws every form into Content/NPCs/Bosses
//   node tools/gen_prototype.js warrior mage    only those
//   node tools/gen_prototype.js --out <dir>     into <dir> instead, with preview.png (each form at rest)
//
//   Prototype01_<Form>Parts.png / _Glow   the pieces (tools/prototype/kit.js says how they lie)
//   Prototype01_<Form>.png, _Glow, _Phase3, _Phase3_Glow   the same body put together at rest, 4 frames
//                                         of 344x384: what the Codex shows and what burns when it dies
//   Content/Projectiles/Bosses/<Shot>.png, _Glow   the shots that are part of its body or its arms (a rib of
//                                         its cage, a sword of its court, the arrow it plants): `shots` in
//                                         the form's own file, named after their class
//   Prototype01_<Form>_Head_Boss.png      its head on the map and the boss bar (tools/prototype/icons.js)
const fs = require("fs");
const path = require("path");
const kit = require("./prototype/kit.js");
const { K, P, CELL, PARTS, BONES, GLOW, DARK } = kit;
const heads = require("./prototype/icons.js");

const repo = path.dirname(__dirname);
const args = process.argv.slice(2), at = args.indexOf("--out");
const outDir = at >= 0 ? path.resolve(args.splice(at, 2)[1]) : path.join(repo, "Content", "NPCs", "Bosses");
const shotDir = at >= 0 ? outDir : path.join(repo, "Content", "Projectiles", "Bosses");
const FORMS = ["warrior", "mage", "ranger", "summoner", "chained"];
const picked = args.length ? args : FORMS.filter((f) => fs.existsSync(path.join(__dirname, "prototype", f + ".js")));
const nameOf = (f) => "Prototype01" + (f === "chained" ? "" : "_" + f[0].toUpperCase() + f.slice(1));

// ---- the sheet of pieces --------------------------------------------------------------------------
function pieces(form) {
  const art = require("./prototype/" + form + ".js"), out = { body: {}, glow: {} };
  for (const p3 of [false, true]) for (const name of Object.keys(PARTS)) {
    const g = art.parts[name](p3), wide = (PARTS[name][4] || 1) * CELL;
    if (g.w !== wide || g.h !== CELL) throw new Error(`${form}.${name} is ${g.w}x${g.h}`);
    for (let i = 0; i < g.k.length; i++) if (g.k[i] && (i % g.w === 0 || i % g.w === g.w - 1 || i < g.w || i >= g.w * (g.h - 1))) throw new Error(`${form}.${name} touches its cell's edge at ${i % g.w},${Math.floor(i / g.w)}`);
    const key = name + (p3 ? 3 : 1);
    out.body[key] = { w: g.w, h: g.h, c: K.colours(g, art.pal, { dark: DARK, glow: GLOW, rim: [0.74, 0.9] }) };
    out.glow[key] = { w: g.w, h: g.h, c: g.k.map((k) => (GLOW.includes(k) ? K.hex(art.pal[k]) : null)) };
  }
  return out;
}
function sheet(set) {
  const b = new P.Buf(CELL * 8 * 2, CELL * 4 * 2);
  for (const p3 of [0, 1]) for (const [name, [col, row]] of Object.entries(PARTS)) {
    const { w, h, c } = set[name + (p3 ? 3 : 1)], x0 = (col + p3 * 4) * CELL, y0 = row * CELL;
    for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const q = c[y * w + x]; if (q) b.rect((x0 + x) * 2, (y0 + y) * 2, (x0 + x) * 2 + 2, (y0 + y) * 2 + 2, P.rgb(...q)); }
  }
  return b;
}

// what a form holds: { name: { w, h, draw(p3), frames } } -> Prototype01_<name>.png, its frames stacked
// (the last one is phase 3's), and its _Glow. A shot may bring its own palette and its own dark.
function gearSheets(art, form, list = art.gear) {
  const out = [];
  for (const [name, g] of Object.entries(list || {})) {
    const grids = [], pal = g.pal || art.pal;
    for (let i = 0; i < (g.frames || 2); i++) { const q = g.draw(g.frames ? i : i === 1); if (q.w !== g.w || q.h !== g.h) throw new Error(`${form}.${name} is ${q.w}x${q.h}`); grids.push(q); }
    for (const q of grids) q.k.forEach((k, i) => { if (k && (i % q.w === 0 || i % q.w === q.w - 1 || i < q.w || i >= q.w * (q.h - 1))) throw new Error(`${form}.${name} touches its frame's edge at ${i % q.w},${Math.floor(i / q.w)}`); });
    out.push([name, K.sheet(grids.map((q) => K.colours(q, pal, { dark: g.dark || DARK, glow: GLOW, rim: [0.74, 0.9] })), g.w, g.h), g.pal ? null : K.sheet(grids.map((q) => q.k.map((k) => (GLOW.includes(k) ? K.hex(pal[k]) : null))), g.w, g.h)]);
  }
  return out;
}

// ---- the body put together at rest ------------------------------------------------------------------
const FW = 172, FH = 192, SOUL = [86, 61];            // the frame, in art pixels, and the soul in it (35 over its middle: CoreLift + 6)
const rot = ([x, y], a) => [x * Math.cos(a) - y * Math.sin(a), x * Math.sin(a) + y * Math.cos(a)];
const add = (a, b) => [a[0] + b[0], a[1] + b[1]];
function lay(frame, piece, joint, pos, angle, dim = 1, flip = 1) {
  const co = Math.cos(-angle), si = Math.sin(-angle), { w, h, c } = piece;
  for (let y = 0; y < FH; y++) for (let x = 0; x < FW; x++) {
    const dx = (x + 0.5 - pos[0]) * flip, dy = y + 0.5 - pos[1];
    const u = Math.floor(dx * co - dy * si + joint[0]), v = Math.floor(dx * si + dy * co + joint[1]);
    if (u < 0 || v < 0 || u >= w || v >= h) continue;
    const q = c[v * w + u]; if (q) frame[y * FW + x] = dim === 1 ? q : q.map((n) => Math.round(n * dim));
  }
}
// cloth hanging from pos: strips of `piece` along a bent line (a list of angles, 90 deg = straight down)
function hang(frame, piece, pos, angleAt, dim = 1, seg = 4) {
  let p = pos.slice();
  for (let u = 2; u < piece.w; u += seg) {
    const a = angleAt((u - 2) / (piece.w - 2));
    const strip = { w: seg + 1, h: piece.h, c: [] };
    for (let y = 0; y < piece.h; y++) for (let x = 0; x <= seg; x++) strip.c.push(u + x < piece.w ? piece.c[y * piece.w + u + x] : null);
    lay(frame, strip, [0, 32], p, a, dim);
    p = add(p, rot([seg, 0], a));
  }
}
const D = Math.PI / 180;
// the resting pose, the same as PrototypeRig.Rest: angles from straight down (+ swings the limb's end back)
function compose(set, p3, f, o = {}) {
  const frame = new Array(FW * FH).fill(null), n = p3 ? 3 : 1, S = [SOUL[0], SOUL[1] + [0, 1, 0, -1][f]];
  const pc = (name) => set[name + n], j = (name) => [PARTS[name][2], PARTS[name][3]];
  const lean = (o.lean ?? 4) * D, sway = Math.sin(f * Math.PI / 2), wave = (k, a) => (t) => (90 + a + 5 * Math.sin(f * Math.PI / 2 - t * 4 + k) * t * 1.6) * D;
  const on = (q) => add(S, rot(q, lean)), waist = on(BONES.waist), hip = (q) => add(waist, q);
  const limb = (a, b, from, up, lo, A, B, dim) => { const k = add(from, rot([0, up], A)); if (o.lowerFirst) lay(frame, pc(b), j(b), k, B, dim); lay(frame, pc(a), j(a), from, A, dim); if (!o.lowerFirst) lay(frame, pc(b), j(b), k, B, dim); return add(k, rot([0, lo], B)); };
  const pose = { thighF: -26, shinF: 14, thighR: -4, shinR: 34, upR: 24, foR: -6, upF: 6, foF: -34, head: 0, ...(o.pose || {}) };
  if (o.mantle !== false) hang(frame, pc("mantle"), on([-4, -9]), wave(0, 9), 1);
  lay(frame, pc("back"), j("back"), on(BONES.neck), lean);
  if (o.scarf) hang(frame, pc("scarf"), on([-6, -14]), wave(1, 40));
  limb("upper", "claw", on(BONES.rear), BONES.upper, BONES.fore, (pose.upR + sway) * D, (pose.foR - sway) * D, 0.72);
  lay(frame, pc("far"), j("far"), on(BONES.rear), lean, 0.86);
  if (!o.noLegs) {
    limb("thigh", "shin", hip(BONES.hipRear), BONES.thigh, BONES.shin, (pose.thighR + sway) * D, (pose.shinR + sway * 2) * D, 0.66);
    limb("thigh", "shin", hip(BONES.hipFront), BONES.thigh, BONES.shin, (pose.thighF - sway) * D, (pose.shinF - sway * 2) * D, 1);
  }
  if (!o.over) hang(frame, pc("tabard"), hip([1, 6]), wave(2, 4));
  lay(frame, pc("pelvis"), j("pelvis"), waist, 0);
  if (o.over) hang(frame, pc("tabard"), hip([1, 4]), wave(2, 2));
  lay(frame, pc("torso"), j("torso"), S, lean);
  // the crown burns behind the skull; in phase 3 so does what has burst
  const headA = (pose.head + sway * 1.5) * D, neck = on(BONES.neck), fire = (at, i, small) => {
    const c = pc("flame"), g = (f + i) % 4, piece = { w: 16, h: 32, c: [] };
    for (let y = 0; y < 32; y++) for (let x = 0; x < 16; x++) piece.c.push(c.c[(y + (small ? 32 : 0)) * 64 + g * 16 + x]);
    lay(frame, piece, [8, 30], at, 0);
  };
  fire(add(neck, rot([-3, -26], headA)), 0); fire(add(neck, rot([6, -28], headA)), 1);
  lay(frame, pc("head"), j("head"), neck, headA);
  if (p3) { fire(add(neck, rot([1, -25], headA)), 2, true); fire(on([-11, -10]), 3, true); fire(add(waist, [7, 2]), 4, true); }
  if (!o.noArm) limb("upper", "fist", on(BONES.front), BONES.upper, BONES.fore, (pose.upF - sway) * D, (pose.foF + sway) * D, 1);
  lay(frame, pc("shoulder"), j("shoulder"), on(BONES.front), lean);
  return frame;
}

if (require.main === module) {
  fs.mkdirSync(outDir, { recursive: true });
  const shown = [];
  for (const form of picked) {
    const art = require("./prototype/" + form + ".js"), set = pieces(form), name = nameOf(form);
    P.save(sheet(set.body), path.join(outDir, name + "Parts.png"));
    P.save(sheet(set.glow), path.join(outDir, name + "Parts_Glow.png"));
    for (const p3 of [false, true]) {
      const bodies = [0, 1, 2, 3].map((f) => compose(set.body, p3, f, art.rest)), lights = [0, 1, 2, 3].map((f) => compose(set.glow, p3, f, art.rest).map((q, i) => (q && bodies[f][i] && q.every((v, k) => v === bodies[f][i][k]) ? q : null)));
      const left = (q) => q.map((_, i) => q[Math.floor(i / FW) * FW + FW - 1 - (i % FW)]);     // (an NPC's sheet faces left)
      const body = K.sheet(bodies.map(left), FW, FH), glow = K.sheet(lights.map(left), FW, FH), tag = name + (p3 ? "_Phase3" : "");
      if (at >= 0) shown.push({ buf: P.crop(body, 0, 0, FW * 2, FH * 2), label: (form + (p3 ? " 3" : "")).toUpperCase(), scale: 2 });
      P.save(body, path.join(outDir, tag + ".png")); P.save(glow, path.join(outDir, tag + "_Glow.png"));
    }
    for (const [g, body, glow] of gearSheets(art, form)) { P.save(body, path.join(outDir, "Prototype01_" + g + ".png")); P.save(glow, path.join(outDir, "Prototype01_" + g + "_Glow.png")); if (at >= 0) shown.push({ buf: body, label: g.toUpperCase(), scale: 2 }); }
    for (const [g, body, glow] of gearSheets(art, form, art.shots || {})) { P.save(body, path.join(shotDir, g + ".png")); if (glow) P.save(glow, path.join(shotDir, g + "_Glow.png")); if (at >= 0) shown.push({ buf: body, label: g.replace("Prototype", "").toUpperCase(), scale: 2 }); }
    const head = heads.icons[form](art.pal).g, icon = K.sheet([K.colours(head, art.pal, { dark: DARK, glow: GLOW, rim: [0.74, 0.9] })], heads.W, heads.H);
    P.save(icon, path.join(outDir, name + "_Head_Boss.png")); if (at >= 0) shown.push({ buf: icon, label: "HEAD", scale: 4 });
    console.log("  " + name);
  }
  if (at >= 0) P.save(P.sheet(shown, { cols: 4, gap: 8 }), path.join(outDir, "preview.png"));
}
module.exports = { pieces, compose, sheet };
