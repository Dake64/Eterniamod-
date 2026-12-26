"use strict";
// The whole bestiary in one picture, every beast at the same scale beside a hunter of the player's size (his own drawing, 14x23 art pixels).
// node tools/beasts/show.js <out.png> [names...]   (only a picture to look at: nothing the game uses)
const { P, hex, mix } = require("./kit.js");
const LIST = [["raptor", "FOREST", "#7a8a5c", "#c8c890"], ["geodeback", "CAVERNS", "#5c5470", "#9c90a8"], ["wreckback", "OCEAN", "#5c8c9c", "#d8d0a4"], ["lanternbeak", "GLOWING MUSHROOMS", "#4c5c9c", "#90a8d0"],
  ["ashfang", "UNDERWORLD", "#6c3434", "#c87c50"], ["rimeback", "SNOW", "#7c98b8", "#dce8f0"], ["stormhorn", "JUNGLE", "#5c7c68", "#b8c088"], ["griffin", "HALLOW", "#8c7cac", "#e8c0c8"],
  ["manticore", "DESERT", "#a88058", "#ecd098"], ["phoenix", "UNDERWORLD", "#5c4450", "#b88c80"], ["hydra", "JUNGLE", "#6c7c60", "#b8b88c"], ["stardragon", "SPACE", "#484c80", "#9c98c8"]];
const HUNTER = ["......kkk.....", ".....krrrk....", "....krrrrrk...", "....krsssrk...", "....kskskrk...", "....kssssrk...", ".....kssskrk..", "....kcccckrrk.", "...kcwcccckrk.", "...kcccccckrrk", "..kskccccckrrk", "..kskgggckrrrk", "..ksskgckkrrrk", "gggkkbbbbkrrk.", ".kwkkbbbbkkk..", ".kwkkbbkbbk...", ".kwk.kbkbbk...", ".kwk.kbkkbk...", ".kwk.kbk.kbk..", ".kwk.kbk.kbk..", ".kwkkddk.kddk.", ".kwkkdddkkdddk", "..k.kkkkkkkkkk"];
const INK = { k: "#0a0812", r: "#b02c34", s: "#e8b890", c: "#5c6478", w: "#dce4ec", g: "#d8a838", b: "#3c3448", d: "#5c3c28" };
const [out, ...only] = process.argv.slice(2), W = 236, H = 166, cols = 3, list = LIST.filter((q) => !only.length || only.includes(q[0])), rows = Math.ceil(list.length / cols), G = 4;
const all = new P.Buf(cols * W + (cols + 1) * G, rows * H + (rows + 1) * G); all.rect(0, 0, all.w, all.h, hex("#0c0a14"));
list.forEach(([name, land, top, low], i) => {
  const beast = require("./" + name + ".js"), c = beast.draw(), X = G + (i % cols) * (W + G), Y = G + Math.floor(i / cols) * (H + G), [x0, y0, x1, y1] = c.bounds(), ground = H - 9, flies = name === "phoenix" ? 0 : 1;
  const a = hex(top), b = hex(low);
  for (let y = 0; y < H; y++) { const t = y / ground, n = 9, f = t * n, s = Math.floor(f); for (let x = 0; x < W; x++) { const k = y >= ground ? null : Math.min(n, s + (f - s > 0.86 && (x + y) % 2 ? 1 : 0)); all.pset(X + x, Y + y, y >= ground ? (y === ground ? mix(a, [255, 255, 255], 0.35) : y < ground + 3 ? mix(a, [8, 6, 16], 0.35) : mix(a, [8, 6, 16], 0.62)) : mix(mix(a, [8, 6, 16], 0.28), b, k / n)); } }
  const bx = X + 4 - x0 + Math.max(0, Math.round((W - 26 - (x1 - x0)) / 2)), by = Y + ground - y1 + (flies ? 1 : -1);
  for (let k = -((x1 - x0) >> 1) + 12; k < ((x1 - x0) >> 1) - 12; k++) for (let j = 0; j < 3; j++) if (Math.abs(k) < ((x1 - x0) >> 1) - 12 - j * 6) all.pset(bx + ((x0 + x1) >> 1) + k, Y + ground + 1 + j, mix(a, [8, 6, 16], 0.8));
  c.c.forEach((q, n) => { if (q) all.pset(bx + (n % c.w), by + Math.floor(n / c.w), q); });
  HUNTER.forEach((r, y) => [...r].forEach((q, x) => { if (INK[q]) all.pset(X + W - 18 + (13 - x), Y + ground - 22 + y, hex(INK[q])); }));
  P.text(all, X + 5, Y + 5, beast.name, hex("#0a0812"), 1); P.text(all, X + 4, Y + 4, beast.name, hex("#ffffff"), 1); P.text(all, X + 5, Y + 13, land, hex("#0a0812"), 1); P.text(all, X + 4, Y + 12, land, hex("#ffe9a8"), 1);
});
P.save(all.scaled(3), out); console.log(out, all.w * 3 + "x" + all.h * 3);
