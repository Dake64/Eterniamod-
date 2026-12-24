// The coin the Prospector's Gauntlets toss (Projectiles/Fighter/ProspectorCoin, D-077): a miner's
// gold piece, a pick stamped on its face, seen as it turns -- face, narrower, edge, the back, and
// round again. Lit from the top-left.
"use strict";
const K = require("../weapon-kit.js");
const palette = { a: "FFF3B0", b: "FFD84A", c: "E0A028", d: "A86A18", e: "7A4410" };
const face = K.pic([
  "..abbb..",
  ".abbbbc.",
  "abdddbbc",
  "abbedbbc",
  "abdbbdbc",
  "bbbbbbcd",
  ".bbbbcd.",
  "..cccd.."]);
const turned = K.pic([
  "...ab...",
  "..abbc..",
  "..bddc..",
  "..bedc..",
  "..bbdc..",
  "..bbcd..",
  "..bbcd..",
  "...cd..."]);
const edge = K.pic([
  "...a....",
  "...ac...",
  "...bd...",
  "...ac...",
  "...bd...",
  "...bc...",
  "...bd...",
  "...cd..."]);
const back = K.pic([
  "..abbb..",
  ".abbbbc.",
  "abbccbbc",
  "abcaccbc",
  "abcccdbc",
  "bbbddbcd",
  ".bbbbcd.",
  "..cccd.."]);
const turns = [face, turned, edge, back, turned, edge];

module.exports = {
  name: "ProspectorCoin",
  sprites: [{ path: "Content/Projectiles/Fighter/ProspectorCoin", W: 10, H: 10, frames: 6, ticks: 0, palette, dark: "3A1E08", draw: (f) => { const g = K.grid(10, 10); for (let y = 0; y < 8; y++) for (let x = 0; x < 8; x++) K.put(g, x + 1, y + 1, K.get(turns[f], x, y)); return g; } }],
};
