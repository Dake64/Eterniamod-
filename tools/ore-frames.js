"use strict";
// tools/ore-frames.js -- which neighbours each cell of a block sheet is drawn for.
//
// A solid block that merges with dirt picks one of these 16x15 cells by what surrounds it. This table
// was not guessed nor copied from anyone's sheet: it was read out of the game (2026-12-25). The real
// WorldGen.TileFrame of the installed tModLoader (Terraria 1.4.4.9) was run on 400,000 random
// surroundings of an ore, and for each cell it chose, what every neighbour had been was written down.
//
//   "URDL"        up, right, down, left:  o = the same ore   d = dirt   . = anything else
//                 (air, stone, another block: the ore shows its edge)
//   "URDL:abcd"   and the corners that matter: up-left, up-right, down-left, down-right
//   "----"        a cell the game never asks for
//
// Cells with the same letters are the three variants it picks among.
module.exports = [
  ["ooo.", ".ooo", ".ooo", ".ooo", "o.oo", "o.o.", "..o.", "..o.", "..o.", ".o..", "oooo:.-.-", "oooo:-.-.", "...o", ".odo", ".odo", ".odo"],
  ["ooo.", "oooo", "oooo", "oooo", "o.oo", "o.o.", "oooo:..--", "oooo:..--", "oooo:..--", ".o..", "oooo:.-.-", "oooo:-.-.", "...o", "do.o", "do.o", "do.o"],
  ["ooo.", "oo.o", "oo.o", "oo.o", "o.oo", "o.o.", "oooo:--..", "oooo:--..", "oooo:--..", ".o..", "oooo:.-.-", "oooo:-.-.", "...o", "odo.", "odo.", "odo."],
  [".oo.", "..oo", ".oo.", "..oo", ".oo.", "..oo", "o...", "o...", "o...", "....", "....", "....", "----", "o.od", "o.od", "o.od"],
  ["oo..", "o..o", "oo..", "o..o", "oo..", "o..o", ".o.o", ".o.o", ".o.o", "----", "----", "----", "----", "----", "----", "----"],
  ["oooo:---d", "oooo:--d-", "dood", "ddoo", "ood.", "o.do", "..d.", "o.d.", "oodo", "oodo", "oodo", "ddod", "dodd", "----", "----", "----"],
  ["oooo:-d--", "oooo:d---", "oodd", "oddo", "ood.", "o.do", "..d.", "o.d.", "dooo", "dooo", "dooo", "ddod", "dodd", "----", "----", "----"],
  ["oooo:---d", "oooo:--d-", "dood", "ddoo", "ood.", "o.do", "..d.", "o.d.", "odoo", "oood", "odod", "ddod", "dodd", "----", "----", "----"],
  ["oooo:-d--", "oooo:d---", "oodd", "oddo", "doo.", "d.oo", "d...", "d.o.", "odoo", "oood", "odod", "oddd", "dddo", "----", "----", "----"],
  ["oooo:---d", "oooo:--d-", "dood", "ddoo", "doo.", "d.oo", "d...", "d.o.", "odoo", "oood", "odod", "oddd", "dddo", "----", "----", "----"],
  ["oooo:-d--", "oooo:d---", "oodd", "oddo", "doo.", "d.oo", "d...", "d.o.", "dodo", "dodo", "dodo", "oddd", "dddo", "----", "----", "----"],
  [".ood", ".ood", ".ood", ".doo", ".doo", ".doo", "dddd", "dddd", "dddd", ".d.d", ".d.d", ".d.d", "----", "----", "----", "----"],
  ["oo.d", "oo.d", "oo.d", "od.o", "od.o", "od.o", "d.d.", "----", "----", "----", "----", "----", "----", "----", "----", "----"],
  ["...d", "...d", "...d", ".d..", ".d..", ".d..", "d.d.", "----", "----", "----", "----", "----", "----", "----", "----", "----"],
  [".o.d", ".o.d", ".o.d", ".d.o", ".d.o", ".d.o", "d.d.", "----", "----", "----", "----", "----", "----", "----", "----", "----"],
];
