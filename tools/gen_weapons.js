// tools/gen_weapons.js -- the weapons redrawn one by one with codixel (D-069).
//
//   node tools/gen_weapons.js                        every design in tools/weapons -> its paths in Content
//   node tools/gen_weapons.js --only MoltenGutripper one design (or several: --only A,B)
//   node tools/gen_weapons.js --out <dir>            write the PNGs to <dir> instead (a concept)
//   node tools/gen_weapons.js --preview <dir>        also draw <design>_preview.png beside today's art
//   node tools/gen_weapons.js --file <x.js> --out <dir> --preview <dir>   a concept from outside the repo
//
// A design (tools/weapons/<Name>.js) exports { name, sprites: [...] }. The first sprite is the
// item; the rest are what the weapon throws or draws in use (its lash, its rune circle, its
// fissure). Each sprite: { path (from the repo root, no .png), W, H, frames, ticks, palette, dark,
// glow, draw(f) }. A sprite with glow keys also writes <path>_Glow.png.
//
// A weapon here is drawn by THIS script only: its old generator (gen_swords, gen_guns, gen_magic,
// gen_summon_items, gen_whips) skips any name that has a design in tools/weapons. A weapon's
// animation ticks must match Content/Systems/WeaponAnimationSystem.cs (printed at the end).
// Needs Node.js.
"use strict";
const fs = require("fs");
const path = require("path");
const K = require("./weapon-kit.js");
const P = K.P;

const repo = path.resolve(__dirname, "..");
const args = process.argv.slice(2);
const opt = (name) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : null; };
const outDir = opt("--out") ? path.resolve(opt("--out")) : null;
const previewDir = opt("--preview") ? path.resolve(opt("--preview")) : null;
const only = opt("--only") ? opt("--only").split(",") : null;
const conceptFile = opt("--file") ? path.resolve(opt("--file")) : null;
if (conceptFile && !outDir) throw new Error("--file needs --out: a concept never writes into Content");

let designDir = path.join(__dirname, "weapons");
let names = fs.readdirSync(designDir).filter((f) => f.endsWith(".js")).map((f) => f.slice(0, -3)).filter((n) => !only || only.includes(n));
if (conceptFile) { designDir = path.dirname(conceptFile); names = [path.basename(conceptFile, ".js")]; }
if (!names.length) throw new Error(`no design ${only} in ${designDir}`);

// ---- the preview: the new art big, on dark and on sky, beside today's -------------------------
const DARK = [24, 24, 30], SKY = [96, 150, 214], NIGHT = [14, 18, 32];
function onGround(buf, c) { const o = new P.Buf(buf.w + 8, buf.h + 8); o.clear(c); o.sprite(buf, 4, 4); return o; }
function frameOf(buf, h, f) { return P.crop(buf, 0, f * h, buf.w, h); }
// the night: the art darkened to a fifth, its glow on top at full strength (as the game draws it)
function night(png, glow) {
  const o = new P.Buf(png.w, png.h);
  for (let i = 0; i < png.px.length; i++) {
    const c = png.px[i];
    if (!(c >>> 24)) continue;
    const g = glow ? glow.px[i] : 0;
    o.px[i] = g >>> 24 ? g : P.rgb(...P.unpack(c).map((v) => Math.round(v * 0.22)));
  }
  return o;
}
function preview(design, built) {
  const parts = [];
  for (const [s, b] of built) {
    const fh = s.H * 2, row = [], file = path.join(repo, s.path + ".png");
    if (fs.existsSync(file)) {
      const old = P.load(file), oh = s.frames > 1 && old.h % (s.frames) === 0 && old.h / s.frames <= old.w * 2 ? old.h / s.frames : old.h;
      row.push({ buf: onGround(frameOf(old, oh, 0), SKY), label: "TODAY", scale: 4 });
    }
    for (let f = 0; f < (s.frames || 1); f++) row.push({ buf: onGround(frameOf(b.png, fh, f), SKY), label: `F${f}`, scale: 4 });
    row.push({ buf: onGround(frameOf(b.png, fh, 0), DARK), label: "DARK", scale: 4 });
    row.push({ buf: onGround(night(frameOf(b.png, fh, 0), b.glow && frameOf(b.glow, fh, 0)), NIGHT), label: "NIGHT", scale: 4 });
    row.push({ buf: onGround(frameOf(b.png, fh, 0), SKY), label: "1X", scale: 1 });
    row.push({ buf: onGround(frameOf(b.png, fh, 0), SKY), label: "2X", scale: 2 });
    parts.push(P.sheet(row, { cols: row.length, gap: 10 }));
  }
  const out = new P.Buf(Math.max(...parts.map((p) => p.w)), parts.reduce((t, p) => t + p.h, 0));
  out.clear(DARK);
  let y = 0;
  for (const p of parts) { out.sprite(p, 0, y); y += p.h; }
  return out;
}

const ticks = [];
for (const n of names) {
  const design = require(path.join(designDir, n + ".js"));
  const built = design.sprites.map((s) => [s, K.build(s)]);
  for (const [s, b] of built) {
    const file = outDir ? path.join(outDir, path.basename(s.path) + ".png") : path.join(repo, s.path + ".png");
    fs.mkdirSync(path.dirname(file), { recursive: true });
    P.save(b.png, file);
    const glowFile = file.replace(/\.png$/, "_Glow.png");
    if (b.glow) P.save(b.glow, glowFile);
    else if (fs.existsSync(glowFile)) console.warn(`  ${path.basename(glowFile)} is left over: ${s.path} lights nothing any more`);
    if (s.ticks) ticks.push(`("${path.basename(s.path)}", ${s.frames}, ${s.ticks})`);
    console.log(`  ${s.path} ${s.W * 2}x${s.H * 2 * (s.frames || 1)}${b.glow ? " +glow" : ""} -> ${path.relative(repo, file)}`);
  }
  if (previewDir) {
    fs.mkdirSync(previewDir, { recursive: true });
    P.save(preview(design, built), path.join(previewDir, `${design.name}_preview.png`));
  }
}
if (ticks.length) console.log(`  animation entries (WeaponAnimationSystem): ${ticks.join(" ")}`);
