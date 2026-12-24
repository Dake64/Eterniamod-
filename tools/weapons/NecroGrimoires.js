// THE NECROMANCER'S GRIMOIRES redrawn (D-069, 2026-12-17): the twelve Grimoires and the Beginner's
// Necromancy Book. A Mage's tome is drawn shut (tools/weapons/*Arsenal.js); a Necromancer's book is
// drawn OPEN -- what it calls rises off its pages. Each its own covers, its own pages and its own
// thing rising, with the life WeaponAnimationSystem names.
//   The frame: 17x18 art. The spread across the bottom (rows 10-17): two pages dipping to the gutter
// (column 8), the left page lit and the right in shade, the cover's edge under them; above it, rows
// 0-9, whatever the book raises.
"use strict";
const K = require("../weapon-kit.js");
const { P4 } = require("../weapon-ranged.js");

const W = 17, H = 18, GX = 8;
const sprites = [];
const art = (g, x, y, rows, map = {}) => rows.forEach((r, j) => [...r].forEach((c, i) => { if (c !== ".") K.put(g, x + i, y + j, map[c] || c); }));
const free = (g, x, y) => x >= 0 && y >= 0 && x < W && y < H && !K.get(g, x, y);
const dip = (x) => (Math.abs(x - GX) <= 1 ? 1 : 0) - (Math.abs(x - GX) >= 6 ? 1 : 0);
const pageTop = (x) => 11 + dip(x), pageBot = (x) => 15 + dip(x);
// The open book: covers c (c1..c4), pages p (p1..p4); o.trim a key for the cover's corner caps;
// o.lines false to leave the pages bare.
function book(o = {}) {
  const g = K.grid(W, H);
  for (let x = 0; x < W; x++) {
    const t = pageTop(x), b = pageBot(x), edge = x === 0 || x === W - 1;
    for (let y = b + 1; y <= b + 2; y++) K.put(g, x, y, y === b + 2 ? "c1" : x < GX ? "c3" : "c2");   // the cover under the pages
    for (let y = t; y <= b; y++) {
      if (edge) { K.put(g, x, y, x === 0 ? "c3" : "c2"); continue; }                                // the cover's edge
      K.put(g, x, y, x === GX ? "p1" : y === t ? "p4" : x < GX ? "p3" : "p2");
      if (o.lines !== false && x !== GX && Math.abs(x - GX) >= 2 && Math.abs(x - GX) <= 6 && (y === t + 2 || y === t + 3) && K.mod(x + y, 3)) K.put(g, x, y, "p1");   // the text
    }
  }
  if (o.trim) for (const [x, y] of [[0, pageTop(0)], [W - 1, pageTop(W - 1)], [0, pageBot(0) + 2], [W - 1, pageBot(W - 1) + 2]]) K.put(g, x, y, o.trim);
  K.put(g, GX, pageBot(GX) + 2, "c4");                                                             // the spine's cap
  return g;
}
const tome = (o, palette, dark, glow, draw) => sprites.push({ path: o.path, W, H, frames: o.frames, ticks: o.ticks, palette, dark, glow, draw });

// GRIMOIRE OF DEATH -- the basic grimoire: black leather, bone pages, a skull across them with green
// eyes -- and a soul rising off it.
tome({ path: "Content/Items/Weapons/Summoner/GrimoireOfDeath", frames: 4, ticks: 8 }, { ...P4("c", "141018", "2A2430", "463C4C", "6A5E72"), ...P4("p", "3A3428", "5A5040", "766A54", "94886C"), ...P4("b", "6A6250", "A89E84", "D4CCB2", "F4F0E0"), E: "70FF90", S: "C0FFE0", s: "60C8A0" }, "0A080C", ["E", "S", "s"], (f) => {
  const g = book();
  art(g, 6, 10, [".bbbbb.", "bbbbbbb", "bEb.bEb", ".bbbbb.", ".b.b.b."], { b: "b3" }); K.put(g, 7, 10, "b4"); K.put(g, 8, 10, "b4");   // the skull
  const y = [8, 6, 4, 2][f]; art(g, 7 + (f % 2), y, [".S", "Ss", ".s"]);                       // the soul rising
  return g; });

// BEGINNER'S NECROMANCY BOOK -- the Necromancer's first book: worn brown, yellowed pages -- and a little
// bone skull, its first raising, bobbing up out of the gutter.
tome({ path: "Content/Items/Weapons/Summoner/BeginnerNecromancyBook", frames: 4, ticks: 10 }, { ...P4("c", "3A2414", "5E3C22", "7E5432", "A07040"), ...P4("p", "8A7A50", "BCA870", "D8C890", "ECE0B0"), ...P4("b", "6A6250", "A89E84", "D4CCB2", "F4F0E0"), x: "1A120A", E: "A0FF80" }, "1A0E06", ["E"], (f) => {
  const g = book();
  art(g, 2, 12, ["cc", "c."], { c: "c1" }); art(g, 13, 13, [".c", "cc"], { c: "c1" });    // its worn corners
  const y = 7 - [0, 1, 2, 1][f];
  art(g, 6, y, [".bbb.", "bbbbb", "bxbxb", ".bbb.", ".b.b."], { b: "b3" }); K.put(g, 7, y, "b4");
  if (f === 2) { K.put(g, 7, y + 2, "E"); K.put(g, 9, y + 2, "E"); }                       // its eyes, waking
  return g; });

// ARCANE GRIMOIRE -- blue covers, and a circle of runes floating over the pages, a mote of mana running
// round it.
tome({ path: "Content/Items/Weapons/Summoner/ArcaneGrimoire", frames: 4, ticks: 8 }, { ...P4("c", "141E4A", "22347A", "3452A8", "5A80D8"), ...P4("p", "7A8AA8", "AABAD0", "CCD8E8", "ECF2FF"), r: "5AA0FF", R: "B0E0FF", Z: "FFFFFF" }, "080C20", ["r", "R", "Z"], (f) => {
  const g = book({ trim: "c4" });
  for (let i = 0; i < 20; i++) { const a = (i / 20) * Math.PI * 2, x = Math.round(8 + Math.cos(a) * 6.4), y = Math.round(6 + Math.sin(a) * 2.2); if (free(g, x, y)) K.put(g, x, y, i % 4 === 0 ? "R" : "r"); }   // the circle
  art(g, 6, 5, ["R.R.R"]);                                                                       // its runes
  const a = (f / 4) * Math.PI * 2 + 0.4; K.put(g, Math.round(8 + Math.cos(a) * 6.4), Math.round(6 + Math.sin(a) * 2.2), "Z");   // the mote
  return g; });

// COMMANDER'S GRIMOIRE -- red leather trimmed in gold, a banner on its pages, a white quill for a
// bookmark swaying above them.
tome({ path: "Content/Items/Weapons/Summoner/CommanderGrimoire", frames: 4, ticks: 9 }, { ...P4("c", "4A0E10", "7A1A1C", "A82A28", "D04A40"), ...P4("p", "9A8A70", "C8B898", "E0D4B8", "F4ECD8"), ...P4("y", "6A4A10", "A07818", "D8A830", "FFE080"), ...P4("q", "8A8A90", "C0C0C8", "E8E8F0", "FFFFFF"), Y: "FFE080" }, "200606", ["Y"], (f) => {
  const g = book({ trim: "y3" });
  art(g, 3, 11, ["yyyy", "cccc", "cccc", "c..c"], { y: "y3", c: "c3" }); K.put(g, 4, 12, "Y");   // the banner on the left page
  const sw = [0, 1, 0, -1][f];                                                                   // the quill, swaying
  for (let y = 1; y <= 10; y++) { const x = 9 + Math.round(((10 - y) / 9) * (2 + sw)); K.put(g, x, y, y < 6 ? (y % 2 ? "q4" : "q3") : "q2"); if (y < 6) K.put(g, x - 1, y, "q3"); }
  return g; });

// THE DEAD KING'S GRIMOIRE -- black and gold, a dead king's skull on its pages -- and his crown floating
// over the book, its jewel catching the light.
tome({ path: "Content/Items/Weapons/Summoner/DeadKingGrimoire", frames: 4, ticks: 9 }, { ...P4("c", "141016", "28222C", "3E3644", "5A5062"), ...P4("p", "7A7060", "A89C84", "C8BCA2", "E0D6BE"), ...P4("y", "6A4A10", "A07818", "D8A830", "FFE080"), x: "1A1410", R: "FF4050", Z: "FFFFFF" }, "0A080A", ["R", "Z"], (f) => {
  const g = book({ trim: "y3" });
  art(g, 6, 11, [".yyy.", "yxyxy", ".yyy."], { y: "y2" });                                    // the skull on the pages, gilt
  const y = 3 + [0, 1, 1, 0][f];
  art(g, 4, y, ["y.y.y.y.y", "yyyyyyyyy", "yYyyRyyYy"], { y: "y3", Y: "y4" });                // the crown
  if (f === 2) K.put(g, 8, y - 1, "Z");                                                         // its jewel catching the light
  return g; });

// THE LICH'S GRIMOIRE -- a phylactery set where the pages meet, and drops of life drawn up into it.
tome({ path: "Content/Items/Weapons/Summoner/LichGrimoire", frames: 4, ticks: 8 }, { ...P4("c", "1A2430", "2A3A4A", "40566A", "5E7A90"), ...P4("p", "7A8478", "A8B4A4", "C8D4C4", "E4ECE0"), ...P4("m", "3A3A48", "5A5A6C", "868698", "B8B8CC"), V: "60FFD0", v: "20A088", D: "FF6070" }, "0A1016", ["V", "v", "D"], (f) => {
  const g = book();
  art(g, 7, 4, [".m.", "mVm", "mVm", "mvm", ".m."]); K.put(g, 8, 4, "m4"); K.put(g, 8, 9, "m2");   // the phylactery, on a stem from the gutter
  K.put(g, 8, 10, "m2");
  if (f % 2) { K.put(g, 8, 5, "v"); K.put(g, 8, 6, "V"); }
  const DROPS = [[[4, 10], [12, 11]], [[5, 8], [11, 9]], [[6, 6], [10, 7]], [[3, 11], [13, 10]]][f];
  for (const [x, y] of DROPS) if (free(g, x, y)) K.put(g, x, y, "D");                         // drops of life drawn up into it
  return g; });

// THE PLAGUE GRIMOIRE -- stained, sickly covers, blotched pages, and flies circling over it.
tome({ path: "Content/Items/Weapons/Summoner/PlagueGrimoire", frames: 4, ticks: 6 }, { ...P4("c", "2A2A10", "4A4A1A", "6E6A28", "948C3A"), ...P4("p", "7A7A50", "A8A470", "C4C08A", "DCD8A8"), g: "6A8A20", F: "1A1A10", G: "C0FF40" }, "141408", ["G"], (f) => {
  const g = book({ lines: false });
  for (const [x, y] of [[3, 12], [4, 13], [11, 12], [12, 14], [13, 13], [6, 14]]) K.put(g, x, y, "g");   // the blotches
  for (let i = 0; i < 3; i++) { const a = (i / 3) * Math.PI * 2 + f * (Math.PI / 6) * 2; const x = Math.round(8 + Math.cos(a) * 5), y = Math.round(6 + Math.sin(a) * 3); K.put(g, x, y, "F"); K.put(g, x, y - 1, i === f % 3 ? "G" : "p4"); }   // the flies, their wings
  return g; });

// THE SACRIFICE GRIMOIRE -- crimson, a heart on its page with a dagger driven into it, the blood running
// off the book.
tome({ path: "Content/Items/Weapons/Summoner/SacrificeGrimoire", frames: 4, ticks: 8 }, { ...P4("c", "3A0A10", "6A1420", "982030", "C83A48"), ...P4("p", "8A7468", "B89C90", "D4BCB0", "ECD8CC"), ...P4("h", "6A0A14", "A01828", "D02A3A", "FF6070"), ...P4("s", "5A5A64", "8A8A96", "C0C0CC", "F0F0FF"), B: "D01830" }, "1E0408", ["B"], (f) => {
  const g = book();
  art(g, 4, 2, ["..s", ".s.", "ss.", "b.."], { s: "s4", b: "s1" }); K.put(g, 5, 3, "s3");     // the dagger's blade and hilt, standing up out of the heart
  art(g, 3, 6, [".hh.hh", "hhhhhh", "hhhhhh", ".hhhh.", "..hh.."], { h: "h3" }); K.put(g, 4, 7, "h4"); K.put(g, 5, 6, "h4");   // the heart
  const d = [0, 1, 2, 3][f]; K.put(g, 3, 16 + Math.min(d, 1), "B"); if (d >= 2) K.put(g, 2, 17, "B"); if (d === 3) K.put(g, 6, 11, "B");   // the blood running off
  return g; });

// THE SWARM GRIMOIRE -- pale covers, and a flock of tiny bats wheeling over the pages, wings beating.
tome({ path: "Content/Items/Weapons/Summoner/SwarmGrimoire", frames: 4, ticks: 6 }, { ...P4("c", "5A5260", "8A8292", "B4ACBC", "DCD4E4"), ...P4("p", "8A8478", "B8B2A4", "D8D2C4", "F0ECE0"), k: "2A1E30", R: "FF4060" }, "1E1A22", ["R"], (f) => {
  const g = book();
  for (let i = 0; i < 4; i++) {
    const a = (i / 4) * Math.PI * 2 + (f * Math.PI) / 8, x = Math.round(8 + Math.cos(a) * 5.5), y = Math.round(5 + Math.sin(a) * 2.6), up = (i + f) % 2;
    art(g, x - 1, y - 1, up ? ["k.k", ".k."] : ["...", "kkk"]); K.put(g, x, y, "k"); if (i === 0) K.put(g, x, y, "R");   // a bat, wings up or down
  }
  return g; });

// THE TITAN'S GRIMOIRE -- a book bound in stone banded with iron, a huge skull across both pages whose
// jaw drops open and shuts.
tome({ path: "Content/Items/Weapons/Summoner/TitanGrimoire", frames: 4, ticks: 9 }, { ...P4("c", "2A2A2E", "4A4A50", "6E6E76", "9A9AA2"), ...P4("p", "6A6A60", "96968A", "B8B8AA", "D4D4C6"), ...P4("b", "6A6250", "A89E84", "D4CCB2", "F4F0E0"), x: "141210", E: "FFA030" }, "0E0E10", ["E"], (f) => {
  const g = book({ trim: "c4", lines: false });
  for (const x of [4, 12]) K.put(g, x, pageBot(x) + 1, "c4");                                  // the iron bands
  art(g, 3, 3, ["..bbbbbbb..", ".bbbbbbbbb.", "bbbbbbbbbbb", "bbxxbbbxxbb", "bbxEbbbExbb", "bbbbbxbbbbb", ".bbbxxxbbb.", "..b.b.b.b.."], { b: "b3" });   // the skull
  art(g, 4, 3, ["bbb"], { b: "b4" });
  const open = [0, 1, 2, 1][f];
  art(g, 4, 11 + open, ["bbbbbbbbb", ".b.b.b.b."], { b: "b2" });                                // the jaw, dropping
  return g; });

// THE VOID GRIMOIRE -- black covers trimmed in violet, its pages a hole in the world with a slit-eyed eye
// in it looking about, shadowflame licking up off them.
tome({ path: "Content/Items/Weapons/Summoner/VoidGrimoire", frames: 4, ticks: 7 }, { ...P4("c", "0E0A14", "1E1828", "302840", "463A5E"), ...P4("p", "100A18", "1C1428", "2A1E3C", "3A2A52"), t: "8A50D0", e: "C080FF", Y: "FFE060", x: "000000", F: "B060FF", f: "6020A0" }, "050308", ["e", "Y", "F", "f", "t"], (f) => {
  const g = book({ trim: "t", lines: false });
  const px = [-1, 0, 1, 0][f];
  art(g, 5, 12, [".eeeeee.", "eeYYYYee", ".eeeeee."]); K.put(g, 8 + px, 13, "x"); K.put(g, 9 + px, 13, "x");   // the eye looking about
  const FL = [[[4, 9], [12, 8], [11, 9]], [[5, 8], [12, 9], [4, 9]], [[4, 7], [11, 8], [13, 9]], [[5, 9], [12, 7], [6, 8]]][f];
  FL.forEach(([x, y], i) => { K.put(g, x, y, i === 0 ? "F" : "f"); if (free(g, x, y - 1) && i === 0) K.put(g, x, y - 1, "f"); });   // shadowflame
  return g; });

// THE WAR GRIMOIRE -- rust-red leather studded with iron, and two swords crossed, standing up out of its
// pages, a glint running up one blade.
tome({ path: "Content/Items/Weapons/Summoner/WarGrimoire", frames: 4, ticks: 8 }, { ...P4("c", "3A1408", "6A2410", "94381C", "BC5430"), ...P4("p", "8A7A64", "B8A88C", "D4C6AA", "ECE0C8"), ...P4("s", "4A5060", "7A8496", "AEB8C8", "E0E8F4"), ...P4("y", "5A3C14", "9A7028", "D0A040", "F8D888"), Z: "FFFFFF" }, "1A0804", ["Z"], (f) => {
  const g = book({ trim: "s4" });
  for (const x of [3, 13]) K.put(g, x, pageBot(x) + 1, "s3");                                  // the studs
  for (let i = 0; i <= 8; i++) { K.put(g, 4 + i, 9 - i, i < 2 ? "y3" : "s3"); K.put(g, 12 - i, 9 - i, i < 2 ? "y3" : "s2"); if (i >= 2) { K.put(g, 5 + i, 9 - i, "s4"); } }   // two blades crossed
  art(g, 2, 8, ["yyy"], { y: "y4" }); art(g, 12, 8, ["yyy"], { y: "y2" });                    // their guards
  const gy = [8, 6, 4, 2][f]; K.put(g, 4 + (9 - gy), gy, "Z");                                 // the glint running up
  return g; });

module.exports = { name: "NecroGrimoires", sprites };
