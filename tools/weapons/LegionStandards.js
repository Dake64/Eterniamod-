// THE LEGION'S STANDARDS redrawn (D-069, 2026-12-17): the Advanced Summoner's seven staves, from the
// Wisp Lantern to the Singularity Core -- each its own pole and its own head, with the life
// WeaponAnimationSystem names. Until now they stood upright; vanilla draws a summoning staff on the
// DIAGONAL (the Slime Staff, the Imp Staff), and HeldWeapon holds a staff on the diagonal, so they lie
// that way now: the butt at the bottom left, the head at the top right. 22x22 art.
"use strict";
const K = require("../weapon-kit.js");
const { P4 } = require("../weapon-ranged.js");

const N = 22;
const sprites = [];
const art = (g, x, y, rows, map = {}) => rows.forEach((r, j) => [...r].forEach((c, i) => { if (c !== ".") K.put(g, x + i, y + j, map[c] || c); }));
const free = (g, x, y) => x >= 0 && y >= 0 && x < N && y < N && !K.get(g, x, y);
const disc = (g, cx, cy, r, fn) => { for (let y = Math.floor(cy - r); y <= Math.ceil(cy + r); y++) for (let x = Math.floor(cx - r); x <= Math.ceil(cx + r); x++) { const dx = x + 0.5 - cx, dy = y + 0.5 - cy, d = Math.hypot(dx, dy); if (d <= r) { const k = fn(dx, dy, d); if (k) K.put(g, x, y, k); } } };
// A pole on the diagonal, two pixels thick, from the butt (x0, y0) up to (x1, y1): its left pixel lit,
// its right in shade; at(i, n) may give a key of its own (a band, a crack) for step i of n.
function pole(g, x0, y0, x1, m, at) {
  const n = x1 - x0;
  for (let i = 0; i <= n; i++) {
    const x = x0 + i, y = y0 - i, own = at ? at(i, n) : "";
    K.put(g, x, y, own || m + "3"); K.put(g, x + 1, y, own ? own.replace(/\d$/, (d) => String(Math.max(1, d - 1))) : m + "2");
  }
}
const staff = (o, palette, dark, glow, draw) => sprites.push({ path: o.path, W: N, H: N, frames: o.frames, ticks: o.ticks, palette, dark, glow, draw });
const WOOD = P4("w", "3A2414", "5E3C22", "87582E", "B07A48");
const BRASS = P4("b", "5A3C14", "9A7028", "D0A040", "F8D888");

// WISP LANTERN -- the seed of the legion: a wooden crook with a lantern hanging from it, its glass lit by
// the wisp inside; the lantern sways.
staff({ path: "Content/Items/Weapons/Summoner/WispLantern", frames: 4, ticks: 9 }, { ...WOOD, ...BRASS, g: "3A5A60", W: "C0FFF0", V: "60E0C0" }, "140C06", ["W", "V"], (f) => {
  const g = K.grid(N, N);
  pole(g, 1, 20, 13, "w", (i) => (i % 4 === 3 ? "w1" : ""));
  art(g, 14, 6, [".ww.", "w..w", "...w"], { w: "w3" }); K.put(g, 15, 6, "w4");               // the crook
  const sw = [0, 1, 0, -1][f], lx = 16 + sw;
  K.put(g, 17, 9, "b2"); K.put(g, 17 + (sw > 0 ? 1 : sw < 0 ? -1 : 0), 10, "b2");            // the chain
  art(g, lx, 11, [".b.", "bbb", "gWg", "gVg", "bbb"], { b: "b3" }); K.put(g, lx, 12, "b4");  // the lantern, the wisp inside
  if (f === 2) K.put(g, lx + 1, 13, "W");
  return g; });

// SPIRIT BANNER -- two wisps made a soldier: a bone pole with a skull at its top, and a ghostly banner
// rippling from it, a ghost's face on it.
staff({ path: "Content/Items/Weapons/Summoner/SpiritBanner", frames: 4, ticks: 8 }, { ...P4("b", "6A6250", "A89E84", "D4CCB2", "F4F0E0"), ...P4("s", "3A5A6A", "5A8AA0", "8AC0D4", "C8F0FF"), x: "141018", E: "A0FFFF" }, "0E1418", ["E"], (f) => {
  const g = K.grid(N, N);
  pole(g, 1, 20, 12, "b", (i) => (i % 3 === 2 ? "b4" : ""));
  art(g, 13, 3, [".bbb.", "bbbbb", "bxbxb", ".bbb.", ".b.b."], { b: "b3" }); K.put(g, 14, 3, "b4"); K.put(g, 14, 5, "E");   // the skull, an eye lit
  for (let r = 0; r < 8; r++) { const wave = Math.round(Math.sin((r + f * 2) * 0.8)); const x0 = 15 + wave; for (let c = 0; c < 5; c++) if (!(r === 7 && c % 2)) K.put(g, x0 + c, 8 + r, c === 0 ? "s4" : c < 3 ? "s3" : "s2"); }   // the banner, rippling
  const fx = 16 + Math.round(Math.sin((3 + f * 2) * 0.8));
  K.put(g, fx + 1, 11, "x"); K.put(g, fx + 3, 11, "x"); K.put(g, fx + 2, 13, "x");            // the ghost's face
  return g; });

// CONSTRUCT CORE -- soldier and wisp forged into matter: a cube of stone floats over the fork of a
// hellstone pole, the rune down its edge pulsing.
staff({ path: "Content/Items/Weapons/Summoner/ConstructCore", frames: 4, ticks: 9 }, { ...P4("h", "2A0E0E", "4A1A16", "6E2A20", "94402C"), ...P4("c", "3A3A40", "5E5E68", "8A8A96", "B8B8C4"), L: "FFB040", M: "D06018", R: "60E0FF", r: "2A6A8A" }, "0C0606", ["L", "M", "R", "r"], (f) => {
  const g = K.grid(N, N);
  pole(g, 1, 20, 12, "h", (i) => (i % 3 === 1 ? "M" : ""));
  art(g, 13, 8, ["h..", ".h.", "..h"], { h: "h3" }); art(g, 13, 6, ["h", "h"], { h: "h3" }); art(g, 15, 8, ["hh"], { h: "h2" });   // the fork
  const by = [0, -1, 0, 1][f];
  art(g, 14, 1 + by, ["..ccc..", ".ccccc.", "ccccccc", "ccccccc", ".ccccc."], { c: "c3" });     // the cube
  art(g, 14, 1 + by, ["..ccc..", ".cc...."], { c: "c4" }); art(g, 18, 4 + by, ["cc", "c."], { c: "c2" });
  for (let y = 0; y < 4; y++) K.put(g, 17, 2 + by + y, y === f ? "R" : "r");                  // the rune down its edge
  return g; });

// FUSION MATRIX -- construct and soldier collapse into a golem: a stone diamond at the top, two cores
// inside it circling each other as they fuse.
staff({ path: "Content/Items/Weapons/Summoner/FusionMatrix", frames: 4, ticks: 6 }, { ...P4("c", "3A3A40", "5E5E68", "8A8A96", "B8B8C4"), ...P4("h", "2A0E0E", "4A1A16", "6E2A20", "94402C"), x: "100C14", A: "FF9040", B: "60D0FF", Z: "FFFFFF" }, "0C0606", ["A", "B", "Z"], (f) => {
  const g = K.grid(N, N);
  pole(g, 1, 20, 11, "h");
  for (let y = 0; y <= 10; y++) for (let x = 11; x <= 21; x++) { const d = Math.abs(x - 16) + Math.abs(y - 5); if (d <= 5) K.put(g, x, y, d >= 4 ? (x + y < 21 ? "c4" : x < 16 ? "c3" : "c2") : "x"); }   // the diamond, hollow
  const a = (f / 4) * Math.PI * 2, r = f === 2 ? 0.6 : 1.6;
  K.put(g, Math.round(16 + Math.cos(a) * r), Math.round(5 + Math.sin(a) * r), f === 2 ? "Z" : "A");
  K.put(g, Math.round(16 - Math.cos(a) * r), Math.round(5 - Math.sin(a) * r), f === 2 ? "Z" : "B");   // the two cores
  return g; });

// SENTINEL BEACON -- refined into arc energy: a hallowed lamp on a pole, a prism burning inside its cage,
// sparks jumping off its sides.
staff({ path: "Content/Items/Weapons/Summoner/SentinelBeacon", frames: 4, ticks: 5 }, { ...P4("a", "6A6A7A", "A0A0B4", "D0D0E0", "FFFFFF"), ...BRASS, P: "FFFFFF", Q: "A0E0FF", R: "FFB0F0", Y: "F0FAFF" }, "14141C", ["P", "Q", "R", "Y"], (f) => {
  const g = K.grid(N, N);
  pole(g, 1, 20, 12, "a", (i) => (i % 4 === 0 ? "b3" : ""));
  art(g, 13, 1, [".bbbbb.", "b.a.a.b", "b.a.a.b", "b.a.a.b", "b.a.a.b", ".bbbbb."], { b: "b3", a: "a3" });   // the cage
  K.put(g, 14, 1, "b4");
  const C = ["P", "Q", "R", "Q"][f]; art(g, 15, 2, ["C", "CPC".slice(0, 1), "C"].map(() => "C"), { C }); K.put(g, 16, 3, C); K.put(g, 16, 2, "P"); K.put(g, 16, 4, C);   // the prism burning
  const SP = [[[12, 3], [20, 2]], [[12, 2]], [[20, 4], [21, 3]], [[12, 4], [20, 3]]][f]; for (const [x, y] of SP) if (free(g, x, y)) K.put(g, x, y, "Y");   // sparks
  return g; });

// PHANTOM RELIQUARY -- bound to a spectre: a small shrine at the top of a spectre pole, a ghost light in
// its arched window, and a phantom lance hovering over it, flickering.
staff({ path: "Content/Items/Weapons/Summoner/PhantomReliquary", frames: 4, ticks: 7 }, { ...P4("s", "3A4A6A", "6A80A8", "9AB4D8", "D4E4FF"), ...P4("r", "2A3050", "4A5280", "6E78A8", "98A2D0"), G: "B0FFFF", g: "50C0D0", L: "E0F8FF", l: "70A0C0" }, "0A1020", ["G", "g", "L", "l"], (f) => {
  const g = K.grid(N, N);
  pole(g, 1, 20, 12, "s");
  art(g, 13, 4, ["...r...", "..rrr..", ".rrrrr.", "rrrrrrr", ".s.G.s.", ".s.G.s.", ".sssss."], { r: "r3", s: "s3" });   // the shrine, its window
  K.put(g, 15, 5, "r4"); K.put(g, 16, 4, "r4");
  if (f === 1) { K.put(g, 16, 8, "g"); }
  const L = f === 2 ? "l" : "L";
  for (let i = 0; i < 6; i++) K.put(g, 14 + i, 3 - Math.floor(i / 2), i === 5 ? L : f === 2 && i % 2 ? null : "l");   // the phantom lance, flickering
  K.put(g, 20, 0, L);
  return g; });

// SINGULARITY CORE -- the final fusion: a hole in the world on a luminite pole -- a black sun, its rim
// burning, its rays flickering, a bright point running round it.
staff({ path: "Content/Items/Weapons/Summoner/SingularityCore", frames: 4, ticks: 6 }, { ...P4("l", "1E4A4A", "3A7A78", "60B0A8", "A0E8DC"), x: "020104", O: "FF9030", o: "C040FF", Z: "FFFFFF", Y: "FFD080" }, "040808", ["O", "o", "Z", "Y"], (f) => {
  const g = K.grid(N, N);
  pole(g, 1, 20, 11, "l", (i) => (i % 3 === 0 ? "l4" : ""));
  disc(g, 16, 6, 4.2, (dx, dy, d) => (d > 3.2 ? (Math.atan2(dy, dx) + Math.PI < Math.PI ? "O" : "o") : "x"));   // the black sun, its rim
  for (let i = 0; i < 8; i++) { if ((i + f) % 2) continue; const a = (i / 8) * Math.PI * 2; const x = Math.round(16 + Math.cos(a) * 5.4 - 0.5), y = Math.round(6 + Math.sin(a) * 5.4 - 0.5); if (free(g, x, y)) K.put(g, x, y, "Y"); }   // its rays
  const a = (f / 4) * Math.PI * 2; K.put(g, Math.round(16 + Math.cos(a) * 3.7 - 0.5), Math.round(6 + Math.sin(a) * 3.7 - 0.5), "Z");   // the bright point
  return g; });

module.exports = { name: "LegionStandards", sprites };
