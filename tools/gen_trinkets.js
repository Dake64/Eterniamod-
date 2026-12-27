// tools/gen_trinkets.js -- the class lines' accessories, the wings, and what they throw (D-095, D-096), drawn with the weapon forge.
//
//   node tools/gen_trinkets.js                         every design in tools/trinkets -> its path in Content
//   node tools/gen_trinkets.js --only Choirstone,...   some of them (by the PNG's name)
//   node tools/gen_trinkets.js --out <dir>             write there instead (a look, not the game)
//   node tools/gen_trinkets.js --sheet <file.png>      also everything on one sheet, big and at 1x
//
// A design file exports sprites: [{ path (from the repo root, no .png), W, H, frames, ticks, palette, dark, glow, draw(f), lit }].
// lit: also write <path>_Glow.png, its light alone. Ticks must match Content/Systems/WeaponAnimationSystem.cs (the tests look).
// The older accessories are tools/gen_accessories.ps1's. Needs Node.js.
"use strict";
const fs = require("fs"), path = require("path");
const K = require("./weapon-kit.js"), P = K.P;
const args = process.argv.slice(2), opt = (n) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : null; };
const repo = path.resolve(__dirname, ".."), out = opt("--out"), only = opt("--only") ? opt("--only").split(",") : null, dir = path.join(__dirname, "trinkets");
const shown = [];
for (const file of fs.readdirSync(dir).filter((f) => f.endsWith(".js")).sort()) for (const s of require(path.join(dir, file)).sprites) {
  const name = path.basename(s.path);
  if (only && !only.includes(name)) continue;
  const b = K.build(s), to = out ? path.join(path.resolve(out), name + ".png") : path.join(repo, s.path + ".png");
  fs.mkdirSync(path.dirname(to), { recursive: true });
  P.save(b.png, to);
  if (s.lit && b.glow) P.save(b.glow, to.replace(/\.png$/, "_Glow.png"));
  console.log(`  ${s.path} ${s.W * 2}x${s.H * 2} x${s.frames}`);
  for (let f = 0; f < s.frames; f++) shown.push({ buf: P.crop(b.png, 0, f * s.H * 2, s.W * 2, s.H * 2), label: f ? "" + f : name, scale: 3 });
}
if (opt("--sheet")) P.save(P.sheet(shown, { cols: 8, gap: 8 }), opt("--sheet"));
