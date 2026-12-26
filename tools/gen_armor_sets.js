// tools/gen_armor_sets.js -- the armour sets drawn one by one with codixel (D-067).
//
//   node tools/gen_armor_sets.js                      every set in tools/armor-sets -> Content/Items/Armor
//   node tools/gen_armor_sets.js --set soulstone      one set (or several: --set soulstone,animite)
//   node tools/gen_armor_sets.js --gallery <x.png>    one picture of every set worn, posed and as icons,
//                                                     beside today's (writes nothing else without --out)
//   node tools/gen_armor_sets.js --out <dir>          write the PNGs somewhere else (a preview)
//   node tools/gen_armor_sets.js --preview <dir>      also draw <set>_preview.png and <set>_walk.gif
//   node tools/gen_armor_sets.js --file <x.js> --out <dir> --preview <dir>   a concept from outside the repo
//
// Each set writes <Helm>_Head.png, <Chest>_Body.png, <Greaves>_Legs.png and the three icons (and
// <Chest>_Back.png when it wears a cape). Since 2026-12-16 all 48 sets live here; gen_armor.ps1
// keeps an empty table as a record (a set lives in one script, never both). In the gallery and the
// preview a set with hair: "hat" or "full" shows the player's hair under the helm, the way the
// game draws it (DrawHatHair / DrawFullHair); the hair is never part of the PNGs.
// A set with glow: "keys" also writes <Piece>_Head/_Body/_Legs/_Back_Glow.png, its lit pixels
// alone, which EterniaArmor draws over the piece at full brightness; the gallery's NIGHT panel
// shows the set as it reads in the dark.
// Needs Node.js and the game on disk (see tools/armor-kit.js).
"use strict";
const fs = require("fs");
const path = require("path");
const K = require("./armor-kit.js");
const P = K.P;

const repo = path.resolve(__dirname, "..");
const args = process.argv.slice(2);
const opt = (name) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : null; };
const outDir = opt("--out") ? path.resolve(opt("--out")) : path.join(repo, "Content", "Items", "Armor");
const previewDir = opt("--preview") ? path.resolve(opt("--preview")) : null;
const only = opt("--set") ? opt("--set").toLowerCase().split(",") : null;
const galleryFile = opt("--gallery") ? path.resolve(opt("--gallery")) : null;

K.ensureVanilla(repo);
// --file <set.js>: a concept kept outside the repo, shown to the owner before it enters the game;
// it may only be written to an --out folder, never over the shipped sprites
const conceptFile = opt("--file") ? path.resolve(opt("--file")) : null;
if (conceptFile && !opt("--out")) throw new Error("--file needs --out: a concept never writes into Content/Items/Armor");
let setDir = path.join(__dirname, "armor-sets");
let names = fs.readdirSync(setDir).filter((f) => f.endsWith(".js")).map((f) => f.slice(0, -3)).filter((n) => !only || only.includes(n));
if (only) names.sort((a, b) => only.indexOf(a) - only.indexOf(b));
if (conceptFile) { setDir = path.dirname(conceptFile); names = [path.basename(conceptFile, ".js")]; }
if (!names.length) throw new Error(`no set ${only} in ${setDir}`);
fs.mkdirSync(outDir, { recursive: true });

// ---- the preview: the set worn over the player's own body, still and walking ----------------
const SKIN = [255, 125, 90], EYES = [105, 90, 75], SHIRT = [175, 165, 140], PANTS = [255, 230, 175], HAIR = [140, 90, 50];
// the hair textures, for sets whose head lets the game draw it (decoded once, like the eyes)
for (const n of ["Player_Hair_1", "Player_HairAlt_1"]) {
  if (fs.existsSync(path.join(K.VANILLA, n + ".rgba"))) continue;
  const images = process.env.TERRARIA_IMAGES || "D:\\Steam\\steamapps\\common\\Terraria\\Content\\Images", dst = path.join(K.VANILLA, n + ".xnb");
  fs.copyFileSync(path.join(images, n + ".xnb"), dst);
  require("child_process").execFileSync("dotnet", ["run", "--project", path.join(repo, "tools", "xnbdump"), "--", dst], { stdio: "inherit" });
}
function paint(buf, cells, ox, oy) { for (let i = 0; i < cells.length; i++) if (cells[i]) buf.pset(ox + (i % K.W), oy + Math.floor(i / K.W), K.rgb(cells[i])); }
function paintSet(buf, c, pal, dy) { for (let i = 0; i < c.length; i++) if (c[i]) buf.pset(i % K.W, Math.floor(i / K.W) + dy, K.rgb(pal[c[i]])); }
// One frame as the game stacks it: back arm, legs, torso, head, front arm, front shoulder.
// `arm` is the front arm's cell [col,row]. With no `built`, the body alone. `night`: the world's
// light almost gone, so only what the set's glow keys name still shines (the _Glow sheets).
const NIGHT = 0.22;
function frame(built, pal, f, arm, night) {
  const b = new P.Buf(K.W, K.H), dy = K.bob(f), cell = (n, cx, cy, t) => K.pixels(n, cx * 40, cy * 56, t);
  const keys = (built && built.glowKeys) || "";
  if (night) pal = Object.fromEntries(Object.entries(pal).map(([k, c]) => [k, keys.includes(k[0]) && k[1] !== "0" ? c : c.map((v) => v * NIGHT)]));
  const skin = (cells, ox, oy) => paint(b, night ? cells.map((c) => c && c.map((v) => v * NIGHT)) : cells, ox, oy);
  if (built && built.frames.cape) paintSet(b, built.frames.cape[f], pal, 0);
  skin(cell("Player_0_7", 8, 0, SKIN), 0, dy); skin(cell("Player_0_9", 8, 0, SKIN), 0, dy);
  if (built && built.frames.cells["1,1"]) paintSet(b, built.frames.cells["1,1"], pal, dy);
  if (built) paintSet(b, built.frames.cells["8,0"], pal, dy);
  skin(K.pixels("Player_0_10", 0, f * 56, PANTS), 0, 0);
  if (built) paintSet(b, built.frames.legs[f], pal, 0);
  skin(cell("Player_0_3", 0, 0, SHIRT), 0, dy);
  if (built) paintSet(b, built.frames.cells["0,0"], pal, dy);
  skin(K.pixels("Player_0_0", 0, f * 56, SKIN), 0, 0); skin(K.pixels("Player_0_1", 0, f * 56), 0, 0); skin(K.pixels("Player_0_2", 0, f * 56, EYES), 0, 0);
  // a hat or a circlet lets the game draw the hair (DrawHatHair / DrawFullHair): show some
  if (built && built.hair) skin(K.pixels(built.hair === "full" ? "Player_Hair_1" : "Player_HairAlt_1", 0, f * 56, HAIR), 0, 0);
  if (built) paintSet(b, built.frames.head[f], pal, 0);
  skin(cell("Player_0_7", arm[0], arm[1], SKIN), 0, dy); skin(cell("Player_0_9", arm[0], arm[1], SKIN), 0, dy);
  if (built) { paintSet(b, built.frames.cells[`${arm[0]},${arm[1]}`], pal, dy); paintSet(b, built.frames.cells["0,1"], pal, dy); }
  return b;
}
function onSky(b) { const o = new P.Buf(b.w + 8, b.h + 4); o.clear([96, 150, 214]); o.sprite(b, 4, 2); return o; }
function onNight(b) { const o = new P.Buf(b.w + 8, b.h + 4); o.clear([14, 18, 32]); o.sprite(b, 4, 2); return o; }
// today's set, read back from the shipped PNGs, for the side by side
function shipped(name, f) {
  const p = path.join(repo, "Content", "Items", "Armor", name);
  if (!fs.existsSync(p)) return null;
  const img = P.load(p), c = K.canvas();
  return { img, at: (cx, cy) => { const o = new Array(K.W * K.H).fill(null); for (let y = 0; y < K.H; y++) for (let x = 0; x < K.W; x++) { const v = img.get(cx * 40 + x * 2, cy * 56 + y * 2 + (f || 0)); if (v >>> 24 > 8) o[y * K.W + x] = [v & 255, (v >>> 8) & 255, (v >>> 16) & 255]; } return o; } };
}
function todayFrame(set) {
  const h = shipped(set.helmItem + "_Head.png"), bd = shipped(set.bodyItem + "_Body.png"), l = shipped(set.legsItem + "_Legs.png");
  if (!h || !bd || !l) return null;
  const bk = shipped(set.bodyItem + "_Back.png");
  const b = new P.Buf(K.W, K.H);
  if (bk) paint(b, bk.at(0, 0), 0, 0);
  b.sprite(frame(null, null, 0, [2, 0]), 0, 0);
  for (const part of [bd.at(1, 1), bd.at(8, 0), l.at(0, 0), bd.at(0, 0), h.at(0, 0), bd.at(2, 0), bd.at(0, 1)]) paint(b, part, 0, 0);
  return b;
}

const gallery = [];
for (const n of names) {
  const set = require(path.join(setDir, n + ".js"));
  const built = K.build(set);
  built.hair = set.hair;
  built.glowKeys = set.glow || "";
  const files = {
    [set.helmItem + "_Head.png"]: built.head, [set.bodyItem + "_Body.png"]: built.body, [set.legsItem + "_Legs.png"]: built.legs,
    [set.helmItem + ".png"]: built.icons.head, [set.bodyItem + ".png"]: built.icons.body, [set.legsItem + ".png"]: built.icons.legs,
  };
  if (built.back) files[set.bodyItem + "_Back.png"] = built.back;
  // the glow sheets (see armor-kit.js, build): one per piece that has something lit
  const glowFiles = [["head", set.helmItem + "_Head_Glow.png"], ["body", set.bodyItem + "_Body_Glow.png"], ["legs", set.legsItem + "_Legs_Glow.png"], ["back", set.bodyItem + "_Back_Glow.png"]];
  for (const [part, file] of glowFiles) if (built.glow[part]) files[file] = built.glow[part];
  if (galleryFile) {
    const pal = set.palette, today = todayFrame(set), row = [];
    if (today) row.push({ buf: onSky(today), label: "TODAY", scale: 4 });
    row.push({ buf: onSky(frame(built, pal, 0, [2, 0])), label: set.name.toUpperCase(), scale: 4 });
    row.push({ buf: onSky(frame(built, pal, 5, [2, 1])), label: "JUMP", scale: 4 });
    row.push({ buf: onSky(frame(built, pal, 0, [4, 0])), label: "SWING", scale: 4 });
    row.push({ buf: onSky(frame(built, pal, 10, [5, 1])), label: "WALK", scale: 4 });
    row.push({ buf: onNight(frame(built, pal, 0, [2, 0], true)), label: "NIGHT", scale: 4 });
    for (const k of ["head", "body", "legs"]) row.push({ buf: built.icons[k], label: "", scale: 4 });
    for (const k of ["head", "body", "legs"]) row.push({ buf: built.icons[k], label: "1X", scale: 2 });
    gallery.push(P.sheet(row, { cols: row.length, gap: 10 }));
  }
  if (previewDir) {
    fs.mkdirSync(previewDir, { recursive: true });
    const pal = set.palette, S = 8;
    const walkArms = [3, 3, 4, 4, 5, 5, 6, 6, 5, 5, 4, 4, 3, 3];        // an approximation of the walking arm (row 1)
    const walk = [];
    for (let f = 6; f <= 19; f++) walk.push(onSky(frame(built, pal, f, [walkArms[f - 6], 1])));
    fs.writeFileSync(path.join(previewDir, `${n}_walk.gif`), P.gif(walk, { delay: 70, scale: 6 }));
    const today = todayFrame(set);
    const poses = [];
    if (today) poses.push({ buf: onSky(today), label: "TODAY", scale: S });
    poses.push({ buf: onSky(frame(built, pal, 0, [2, 0])), label: "NEW", scale: S });
    poses.push({ buf: onSky(frame(built, pal, 5, [2, 1])), label: "JUMP", scale: S });
    for (const [label, arm] of [["SWING 1", [3, 0]], ["SWING 2", [4, 0]], ["SWING 3", [5, 0]], ["SWING 4", [6, 0]]]) poses.push({ buf: onSky(frame(built, pal, 0, arm)), label, scale: S });
    const walks = [];
    for (let f = 6; f <= 19; f++) walks.push({ buf: onSky(frame(built, pal, f, [walkArms[f - 6], 1])), label: `${f}`, scale: 4 });
    const icons = [{ buf: built.icons.head, label: "HELM", scale: 6 }, { buf: built.icons.body, label: "CHEST", scale: 6 }, { buf: built.icons.legs, label: "GREAVES", scale: 6 },
      { buf: built.icons.head, label: "1X", scale: 2 }, { buf: built.icons.body, label: "1X", scale: 2 }, { buf: built.icons.legs, label: "1X", scale: 2 }];
    const parts = [P.sheet(poses, { cols: poses.length, gap: 12 }), P.sheet(walks, { cols: 14, gap: 8 }), P.sheet(icons, { cols: 6, gap: 12 }), P.sheet([{ buf: built.body, label: "BODY SHEET", scale: 2 }])];
    const out = new P.Buf(Math.max(...parts.map((p) => p.w)), parts.reduce((s, p) => s + p.h, 0));
    out.clear([24, 24, 30]);
    let y = 0;
    for (const p of parts) { out.sprite(p, 0, y); y += p.h; }
    fs.writeFileSync(path.join(previewDir, `${n}_preview.png`), P.png(out));
  }
  if (galleryFile && !opt("--out")) continue;                       // a gallery alone writes nothing else
  for (const [file, buf] of Object.entries(files)) P.save(buf, path.join(outDir, file));
  // a glow sheet the set no longer lights is not deleted here (the owner decides): say so
  for (const [part, file] of glowFiles) if (!built.glow[part] && fs.existsSync(path.join(outDir, file))) console.warn(`  ${file} is left over: ${set.name} lights nothing there any more`);
  // docs/armor-reference mirrors the shipped icons (as gen_armor.ps1 does for its own sets)
  if (outDir === path.join(repo, "Content", "Items", "Armor")) {
    const ref = path.join(repo, "docs", "armor-reference");
    fs.mkdirSync(ref, { recursive: true });
    P.save(built.icons.head, path.join(ref, `${set.name}_Head.png`));
    P.save(built.icons.body, path.join(ref, `${set.name}_Body.png`));
    P.save(built.icons.legs, path.join(ref, `${set.name}_Legs.png`));
  }
  console.log(`  ${set.name} -> ${outDir}`);
}
if (galleryFile) {
  const out = new P.Buf(Math.max(...gallery.map((g) => g.w)), gallery.reduce((s, g) => s + g.h, 0));
  out.clear([24, 24, 30]);
  let y = 0;
  for (const g of gallery) { out.sprite(g, 0, y); y += g.h; }
  fs.mkdirSync(path.dirname(galleryFile), { recursive: true });
  fs.writeFileSync(galleryFile, P.png(out));
  console.log(`  gallery of ${gallery.length} -> ${galleryFile}`);
}
