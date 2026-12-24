// THE TAMER'S WHISTLE redrawn (D-069, 2026-12-17): the Beast Tamer's call -- a bone whistle carved from
// a fang: the mouthpiece, the round chamber, the window, a cord through its loop with a bead on it --
// and, blown, a note rising from the window. 14x14 art.
"use strict";
const K = require("../weapon-kit.js");
const { P4 } = require("../weapon-ranged.js");

const art = (g, x, y, rows, map = {}) => rows.forEach((r, j) => [...r].forEach((c, i) => { if (c !== ".") K.put(g, x + i, y + j, map[c] || c); }));
const palette = { ...P4("b", "6A6250", "A89E84", "D4CCB2", "F4F0E0"), ...P4("c", "3A2414", "6A4428", "9A6A3E", "C89A64"), x: "1A120A", G: "90FF70", N: "FFF4B0", n: "C8B060" };
const sprites = [{
  path: "Content/Items/Weapons/Summoner/TamerWhistle", W: 14, H: 14, frames: 4, ticks: 8, palette, dark: "1A120A", glow: ["G", "N", "n"],
  draw: (f) => {
    const g = K.grid(14, 14);
    art(g, 1, 7, ["bb.......", "bbbbbbb..", "bbbbbbbbb", ".bbbbbbbb", "......bb."], { b: "b3" });   // the fang's body, the chamber at its root
    art(g, 1, 7, ["bb", "bb"], { b: "b2" }); art(g, 2, 8, ["bbbbb"], { b: "b4" });               // the mouthpiece, its lit edge
    art(g, 8, 8, [".bb.", "b..b", "b..b"], { b: "b2" }); K.put(g, 9, 9, "b4");                  // the round chamber
    art(g, 5, 9, ["x"]);                                                                        // the window
    art(g, 9, 11, [".c", "c.", "c."], { c: "c3" }); K.put(g, 8, 13, "G");                       // the cord and its bead
    const NOTE = [null, [[5, 7, "n"]], [[5, 6, "N"], [6, 5, "n"]], [[6, 4, "N"], [7, 3, "N"], [7, 2, "n"]]][f];
    if (NOTE) for (const [x, y, k] of NOTE) K.put(g, x, y, k);                                  // the note rising
    return g;
  },
}];

module.exports = { name: "TamerWhistle", sprites };
