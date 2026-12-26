"use strict";
// tools/gen_beasts.js -- the great beasts of the Beast Tamer, painted into the game (D-090, 2026-12-26; the owner: "quiero
// q los sprites de los monstruos si te hagan sentir que es una bestia increible y que te de miedo").
//
//   Content/NPCs/Mythic/<Beast>.png         the WILD one, and the PRIMAL FORM of the tamed one: huge;
//   Content/NPCs/Mythic/<Beast>_Tamed.png   the one that follows you: the same beast painted smaller, not a shrunk picture;
//   Content/NPCs/Mythic/BeastSheets.cs      what the code must know of each sheet: how tall a frame is, where its feet stand,
//                                           how big its body is, and where its mouths and its sting are.
//
// Every sheet: ten frames one under another, facing LEFT -- 0-5 it moves, 6 it gathers itself (the signal), 7-8 it strikes,
// 9 it lies subdued. A frame is as wide to the left of the body's middle as to its right, so it can be flipped. 2x2 (D-028).
// The beasts themselves: tools/beasts/*.js (draw + frames).
//
//   node tools/gen_beasts.js            all of them (4 seconds)
//   node tools/gen_beasts.js Griffin    one
const fs = require("fs"), path = require("path");
const { P, view } = require("./beasts/kit.js");

// file, the wild one's size, the tamed one's (1 = as it was drawn: a beast 390 pixels long)
const BEASTS = {
  Griffin: ["griffin", 0.62, 0.34], Manticore: ["manticore", 0.62, 0.34], Phoenix: ["phoenix", 0.62, 0.34],
  Hydra: ["hydra", 0.78, 0.38], StarDragon: ["stardragon", 0.84, 0.38],
};
const FALLEN = 9, STRIKE = 7, PAD = 60;
const repo = path.join(__dirname, ".."), out = path.join(repo, "Content", "NPCs", "Mythic"), only = process.argv.slice(2);

function write(file, data) { for (let i = 0; ; i++) { try { return fs.writeFileSync(file, data); } catch (e) { if (i > 40) throw e; Atomics.wait(new Int32Array(new SharedArrayBuffer(4)), 0, 0, 250); } } }

function sheet(beast, s) {
  const at = (v) => (v + PAD) * s, [x0, y0, x1, y1] = beast.body.map(at), mid = Math.round((x0 + x1) / 2), ground = Math.round(y1);
  const shots = beast.frames.map((f, i) => {
    const c = view(s, PAD, () => beast.draw(f)), px = [];
    c.c.forEach((q, k) => { if (q) px.push([k % c.w, Math.floor(k / c.w), q, c.loose && c.loose.has(k)]); });
    // subdued, it lies on its belly: what hangs lower than most of it (whiskers, a claw) goes into the ground
    if (i === FALLEN) {
      const low = new Map(); for (const [x, y, , loose] of px) if (!loose && x >= x0 && x <= x1) low.set(x, Math.max(low.get(x) || 0, y));
      const rows = [...low.values()].sort((a, b) => a - b), down = ground - rows[Math.floor(rows.length * 0.7)]; px.forEach((q) => { q[1] += down; });
    }
    return { px, marks: c.marks };
  });
  const all = shots.flatMap((q) => q.px), half = Math.max(...all.map(([x]) => Math.max(mid - x, x - mid + 1))) + 1, top = Math.min(...all.map((q) => q[1])) - 1, bottom = Math.max(ground, ...all.map((q) => q[1] + 1)) + 1, h = bottom - top;
  const b = new P.Buf(half * 2, h * shots.length);
  shots.forEach(({ px }, i) => { for (const [x, y, q] of px) b.pset(x - mid + half, y - top + i * h, q); });
  const w = Math.round(x1 - x0) * 2, tall = Math.round(y1 - y0) * 2;
  const points = beast.marks.map((m) => { const [x, y] = shots[STRIKE].marks[m]; return [Math.round((x - mid) * 2), Math.round((y - (ground - tall / 4)) * 2)]; });
  return { b: b.scaled(2), frame: h * 2, ground: (ground - top) * 2, w, h: tall, points };
}

const rows = [];
for (const [name, [file, wild, tamed]] of Object.entries(BEASTS)) {
  const beast = require("./beasts/" + file + ".js");
  for (const [suffix, s] of [["", wild], ["Tamed", tamed]]) {
    const q = sheet(beast, s), png = name + (suffix ? "_" + suffix : "");
    if (q.b.h > 4000) throw new Error(`${png} is ${q.b.h} tall: over 4096 some graphics cards refuse it`);
    if (!only.length || only.includes(name)) { const f = path.join(out, png + ".png"), t = path.join(require("os").tmpdir(), "eternia_" + png + ".png"); P.save(q.b, t); write(f, fs.readFileSync(t)); fs.unlinkSync(t); console.log(`${png}: ${q.b.w}x${q.b.h}, a frame ${q.b.w}x${q.frame}, body ${q.w}x${q.h}`); }
    rows.push(`        public static readonly BeastSheet ${name}${suffix} = new BeastSheet("${png}", ${q.frame}, ${q.ground}, ${q.w}, ${q.h},\n            ${q.points.map(([x, y]) => `new Vector2(${x}f, ${y}f)`).join(", ")});`);
  }
}
write(path.join(out, "BeastSheets.cs"), `using Microsoft.Xna.Framework;

namespace Eternia.Content.NPCs.Mythic
{
    // WRITTEN BY tools/gen_beasts.js: do not edit it by hand, paint the beasts again.
    // Each sheet: its file, how tall a frame is, the row its feet stand on, its body (the hitbox), and the points its shots
    // are born at, from the middle of the body, facing left (the Manticore: the sting, the mouth; the Hydra: its three heads).
    public static class BeastSheets
    {
${rows.join("\n\n")}
    }
}
`);
