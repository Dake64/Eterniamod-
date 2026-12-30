"use strict";
// tools/gen_beastkeeper.js -- the Beastkeeper (D-103), the town NPC who knows what every creature
// eats: a traveller who cooks for wild beasts. The owner chose it of three (2026-12-28: "Cocinero de
// bestias"). Drawn with codixel (D-067's kit).
//
//   Content/NPCs/BeastkeeperNPC.png       60x1400: 25 frames of 60x56
//   Content/NPCs/BeastkeeperNPC_Head.png  32x28: the map / minimap / housing icon
//
//   node tools/gen_beastkeeper.js                writes both into Content/NPCs
//   node tools/gen_beastkeeper.js --out <dir>    writes them (and a preview) into <dir> instead
//
// WHAT MAKES HIM HIM, at 1x: a hood that is the head of some great grey beast, its fangs over his
// brow; an auburn beard with a bone bead; and on his back a pot as big as he is, with a fish's tail
// and a wooden spoon standing in it. The frame is 60 wide (vanilla's are 40 to 52) because the pot
// needs it: the BODY is at the centre, where the game turns him round.
//
// Frame roles, measured off vanilla's own 25-frame townsfolk (the Merchant, 1.4.4.9):
//   0 standing, 1 falling, 2-15 walking (14; the body rises one pixel on 3-5 and 10-12),
//   16-17 a hand held out as he talks, 18 sitting, 19 speaking, 20 blinking, 21-24 the throw.
// Vanilla sheets face LEFT. Everything is hand-set on the art grid, then written at 2x2 (D-028).
const fs = require("fs");
const path = require("path");
const P = require("./codixel/pixel.js");

const repo = path.dirname(__dirname);
const argOut = process.argv.indexOf("--out");
const outDir = argOut > 0 ? path.resolve(process.argv[argOut + 1]) : path.join(repo, "Content", "NPCs");

const hex = (h) => [parseInt(h.slice(0, 2), 16), parseInt(h.slice(2, 4), 16), parseInt(h.slice(4, 6), 16)];
const C = {
  1: "171A26", 2: "323A50", 3: "55627C", 4: "8796AC", 5: "C3CED8",     // the beast's hide
  6: "6E5A42", 7: "B49C74", 8: "E9DCB8", 9: "FFF8E4",                  // the cream fur on his shoulders
  q: "4A241E", w: "8E4E38", e: "C47C54", r: "EBB083",                  // skin
  j: "CDBB90", k: "F6EDD2",                                            // bone: the fangs, the bead
  B: "2A1210", D: "5A2416", G: "94431F", J: "CC7434",                  // the beard
  m: "3E2A1E", n: "7A5636", o: "B58C5A", p: "E2C592", X: "9A3A2C",     // leather and wood; a stain
  t: "16221A", u: "2C4630", v: "4C7044", x: "86A65A",                  // the tunic; herbs
  a: "1E1620", b: "43323E", d: "705660",                               // trousers
  T: "1C120E", U: "4A2E1E", V: "7C5434",                               // boots
  P: "0E1018", Q: "262D3C", R: "434F62", S: "70809A", Y: "B4C4D2",     // the iron of the pot
  c: "5E2A14", C: "B25C28", K: "F2B062",                               // its copper rim; his buckle
  z: "1E5A66", Z: "58BEB6",                                            // the fish
  W: "FFFFFF", E: "20141A",                                            // his eye
};
for (const k in C) C[k] = hex(C[k]);

const W = 30, H = 28, DX = 5;   // a part's own columns run from -5 to 24; the body's middle is 10

// ---- the parts: [first row, rows, first column (0)] -----------------------------------------------------------
const POT = [6, [
  ".................zZ.zZ...",
  ".................zZZZ....",
  "..................zZ.....",
  "................xvzZv....",
  ".............cCKKKKCCCCCc",
  ".............cCCCCCCCcccc",
  "..............QRRQQQQQP..",
  ".............QRSRRQQQQQP.",
  ".............QRYSRRQQQQQP",
  ".............QRYSRRQQQQQP",
  ".............QRSSRRQQQQQP",
  ".............QRRSRRQQQQQP",
  "..............QRRRQQQQP..",
  "...............PQQQQQP...",
  "................PPPPP...."]];
const SPOON = [2, [
  "......................mm.",
  ".....................mpom",
  ".....................mpom",
  "......................mm.",
  "......................nm.",
  "......................n..",
  "......................n..",
  "......................n.."]];
const TORSO = [13, [
  ".......tuvvuut......",
  "......tpoonvut......",
  ".....tmppoonvut.....",
  ".....tmppoonvut.....",
  ".....tmpXoonvut.....",
  ".....mnoKKonmmm.....",
  ".....tmppoonuut.....",
  "......mpooonut......"]];
const MANTLE = [13, [
  "...........688776...",
  ".....66..68998776...",
  "......6..6787676....",
  "..........6..6......"]];
const STRAP = [13, [
  "............mn......",
  "...........nm.......",
  "..........nm........",
  ".........nm.........",
  "........nm..........",
  ".......nm..........."]];
const BEARD = [14, [
  ".....GJJGDB.........",
  "......GJGD..........",
  ".......kj...........",
  ".......GD...........",
  ".......D............"]];
const HEAD = [2, [
  ".........1...11.....",
  "........141.1431....",
  "........143144321...",
  ".....11145444321....",
  "...1155444443321....",
  "..15544E144433321...",
  "..155544444433221...",
  "..1k1k1k1144433221..",
  "...1k1krrw1443321...",
  "....rrEWrew143221...",
  "...qrrreeew133211...",
  "....JJGGGDD1221.....",
  "....GJJJGDDB11......"]];

const ARM_NEAR = {
  hang: [15, ["...........tvvut....", "...........tvxvt....", "...........tuvvt....", "...........noopn....", "...........qrreq....", "...........qreewq...", "............qqq....."]],
  // On the road it holds the strap of the pot.
  strap: [15, ["...........tvvvut...", "..........novxvut...", "........qreovvut....", "........qreqttt.....", ".........qq........."]],
};
const ARM_FAR = {
  hang: [15, ["....tuu", "....tuu", "....tuu", "....noo", "...qeew", "...qeww", "....qq."]],
  walk: [15, ["....tuu", "...tuu.", "..qrenu", "..qeewq", "...qqq."]],
  ask: [14, ["....tuu", "...tuuu", ".qretuu", ".qeenq.", "..qqq.."]],
  offer: [14, [" qq.tuu", "qrrenuu", "qeeenuu", ".qqq..."]],
  // The throw, with the bone he throws.
  up: [5, ["kj..jk....", "jkkkkj....", ".qree.....", ".qeewq....", "..qwnuq...", "...nouu...", "....tuuu..", ".....tuuu.", "......tuuu", ".......tuu"], -4],
  over: [10, ["qre....", "qreenq.", ".qqnouu", "...tuuu", "....tuu", "....tuu"]],
  through: [14, [".qrrenuu", ".qeeenuu", "..qqq.tu"]],
  down: [15, ["....tuu", "...tuu.", "..noo..", ".qre...", ".qeq...", "..q...."]],
};
const LEGS = {
  stand: ["......abadbba.......", "......abadbba.......", ".....233a45543......", ".....TUTUVVUT.......", "....TUUTUVVVUT......", "....TTTTTTTTTT......"],
  fall: [".....abdbadbba......", "....abdbaaadbba.....", "..T4554.2..45543....", "..TUVVT....TVVUT....", "...TUUT....TUVVUT...", "....TTT.....TTTTT..."],
  2: [".......abdba........", ".......abdba........", "......2455432.......", ".......TUVVUT.......", "......TUVVVUT.......", "......TTTTTTT......."],
  3: ["......abadbba.......", "......abadbba.......", ".....233a45543......", ".....TUUTTVVUT......", ".....TTTTTUVVUT.....", ".........TTTTTT....."],
  4: ["......abadbba.......", "......abadbba.......", ".....233a.45543.....", "....TUUUT.TVVUT.....", "....TUUUTTUVVVT.....", ".....TTT.TTTTTT....."],
  5: ["......abadbba.......", ".....abbaadbba......", ".....233a.45543.....", "....TUUUT.TVVUT.....", "....TUUUUTUVVVT.....", "....TTTTTTTTTT......"],
  6: [".......abdba........", ".......abdbba.......", "......23445543......", "......TUUTVVUT......", ".....TUUTUVVVUT.....", ".....TTTTTTTTTT....."],
  7: ["......abadba........", "......abadbba.......", ".....233a45543......", "......TUTUVVUT......", ".....TUUTUVVVT......", ".....TTTTTTTTT......"],
  9: ["......adbaba........", "......adbaba........", ".....45543a32.......", ".....TVVUTTUT.......", "....TUVVVUTUT.......", "....TTTTTTTTT......."],
  10: ["......adbbaa........", ".....adbbaaba.......", "....45543a233.......", "....TUVVVUTUUT......", ".....TTTTTTUUUT.....", "..........TTTTT....."],
  11: ["......adbbaa........", "......adbbaba.......", ".....45543.233......", "....TUVVUT.TUUT.....", "....TUVVVUTUUUT.....", ".....TTTTTTTTT......"],
  12: ["......adbbaa........", "......adbaaba.......", ".....45543a233......", ".....TVVUTTUUT......", "....TUVVVUTUUT......", "....TTTTTTTTT......."],
  13: ["......adbbaa........", "......adbaba........", ".....45543a32.......", ".....TVVUTTUUT......", "....TUVVVUTUUT......", "....TTTTTTTTTT......"],
};
LEGS[8] = LEGS[2]; LEGS[14] = LEGS[13]; LEGS[15] = LEGS[9];
// Seated he hangs his legs over the edge, a little forward.
const SEAT = [20, [".....abaddbbat......", "....abaaddbba.......", "....abaadbba........", "...233a45543........", "...TUUTVVUT.........", "..TUUTUVVVT.........", "..TTTTTTTTT........."]];

function part(b, [y0, rows, x0 = 0], dy = 0, dx = 0) {
  rows.forEach((row, y) => {
    for (let x = 0; x < row.length; x++) {
      const key = row[x];
      if (key === "." || key === " ") continue;
      if (!C[key]) throw new Error("no colour for " + key);
      b.pset(x + DX + x0 + dx, y + y0 + dy, C[key]);
    }
  });
}

// One frame. `rise`: how far the body is off its standing height; `pot`: the pot's own (it comes a
// frame late, as a load does), `stir`: the spoon leaning.
function frame(o) {
  const b = new P.Buf(W, H);
  const up = -(o.rise || 0), load = -(o.pot === undefined ? o.rise || 0 : o.pot);
  part(b, SPOON, load, o.stir || 0);
  part(b, POT, load);
  part(b, ARM_FAR[o.far || "hang"], up);
  if (!o.seat) part(b, [21, LEGS[o.legs || "stand"]]);
  // A body that rises leaves no gap over the legs.
  if (up < 0 && !o.seat) part(b, [20, [LEGS[o.legs][0]]]);
  part(b, o.seat ? [TORSO[0], TORSO[1].slice(0, 7)] : TORSO, up);
  if (o.seat) part(b, SEAT);
  part(b, ARM_NEAR[o.near || "hang"], up);
  part(b, MANTLE, up);
  if (o.near !== "strap") part(b, STRAP, up); else part(b, [STRAP[0], STRAP[1].slice(0, 3)], up);
  part(b, BEARD, up);
  part(b, HEAD, up);
  if (o.blink) { b.pset(DX + 6, 11 + up, C.w); b.pset(DX + 7, 11 + up, C.w); }
  if (o.speak) { b.pset(DX + 5, 14 + up, C.E); b.pset(DX + 6, 14 + up, C.E); b.pset(DX + 7, 14 + up, C.B); }
  return b;
}

const frames = [];
frames.push(frame({}));
frames.push(frame({ legs: "fall", far: "walk", near: "strap", pot: 1 }));
for (let i = 2; i <= 15; i++) {
  const high = (i >= 3 && i <= 5) || (i >= 10 && i <= 12);
  const late = (i >= 4 && i <= 6) || (i >= 11 && i <= 13);
  frames.push(frame({ legs: i, far: "walk", near: "strap", rise: high ? 1 : 0, pot: late ? 1 : 0, stir: i >= 9 ? -1 : 0 }));
}
frames.push(frame({ far: "ask" }));
frames.push(frame({ far: "offer", speak: true }));
frames.push(frame({ seat: true, far: "walk", near: "strap" }));
frames.push(frame({ speak: true }));
frames.push(frame({ blink: true }));
frames.push(frame({ far: "up" }));
frames.push(frame({ far: "over", speak: true }));
frames.push(frame({ far: "through" }));
frames.push(frame({ far: "down" }));

if (frames.length !== 25) throw new Error("a 25-frame town NPC has 25 frames");

// The icon: his hooded head, chin and all.
const icon = new P.Buf(16, 14);
{
  const b = new P.Buf(W, H);
  part(b, HEAD); part(b, [15, ["....BGJJGDB........."]]);
  for (let y = 0; y < 14; y++) for (let x = 0; x < 16; x++) { const c = b.get(x + DX + 2, y + 2); if (c) icon.pset(x, y, c); }
}

fs.mkdirSync(outDir, { recursive: true });
const sheet = new P.Buf(W, H * frames.length);
frames.forEach((f, i) => { for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) { const c = f.get(x, y); if (c) sheet.pset(x, y + i * H, c); } });
P.save(sheet.scaled(2), path.join(outDir, "BeastkeeperNPC.png"));
P.save(icon.scaled(2), path.join(outDir, "BeastkeeperNPC_Head.png"));

if (argOut > 0) {
  P.save(P.sheet([...frames.map((buf, i) => ({ buf, label: String(i) })), { buf: icon, label: "icon" }], { cols: 9, scale: 5 }), path.join(outDir, "preview.png"));
  const sky = (f) => { const g = new P.Buf(W, H); g.rect(0, 0, W, H, hex("6E8FC0")); g.rect(0, 27, W, 28, hex("4E8A46")); for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) { const c = f.get(x, y); if (c) g.pset(x, y, c); } return g; };
  fs.writeFileSync(path.join(outDir, "walk.gif"), P.gif(frames.slice(2, 16).map(sky), { delay: 70, scale: 6 }));
}
console.log(`Beastkeeper: ${frames.length} frames of ${W * 2}x${H * 2} -> ${outDir}`);
