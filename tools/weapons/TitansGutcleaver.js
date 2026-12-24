// Titan's Gutcleaver -- a slab made to fall (D-069, reforged in D-078). It swells toward its end, where
// all the weight is: a face of dark stone in a riveted bronze frame, a steel edge welded along it, a
// blunt squared end. Three runes are cut deep in the stone and wake in turn; on the last beat all of
// them burn: the quake. A block of a guard, a cube for a pommel, a grip for two hands.
// Light from the top-left: the spine side (low v).
"use strict";
const F = require("../weapon-forge.js");
const N = 40;

const palette = {
  ...F.ramp("z", F.METAL.bronze),
  ...F.ramp("k", ["1C1824", "342E3C", "524A56", "766C72", "A29890"]),              // the stone
  ...F.ramp("s", F.METAL.steel),
  ...F.ramp("l", ["1C1016", "3A2024", "643A2E", "92603E"]),                        // the grip
  o: "14101A",                                                                    // a sleeping rune
  O: "FF8420", Q: "FFD870",                                                       // a woken one (glow)
};
// the runes, cut square to the screen so they read at the angle the slab is carried: eye, bond, fall
const RUNES = [
  [".###.", "#...#", "#.#.#", "#...#", ".###."],
  ["#...#", ".#.#.", "..#..", ".#.#.", "#...#"],
  ["..###", "...##", "..#.#", ".#...", "#...."],
];
const AT = [27.2, 35, 43];

function draw(f) {
  const s = F.forge(N, palette);
  s.tube([[6, 0], [19, 0]], 1.5, F.wrap("l", 3.54, 4, 2));
  s.plate([[3.4, -2.2], [7.4, -2.2], [7.4, 2.2], [3.4, 2.2]], "z", { bevel: 1.1, face: 3 });
  // the slab: the bronze frame, the stone sunk in it
  s.plate([[19, -3.8], [38, -5.4], [47.6, -6.8], [50.6, -3.8], [49, 5.4], [38, 5.2], [19, 4]], "z", { bevel: 1, tones: [5, 5, 3, 2], face: ({ deep }) => (deep < 1.9 ? "z3" : "z2") });
  s.plate([[21, -2], [38, -3.4], [46.6, -4.6], [48.2, -3], [47.2, 3], [38, 2.8], [21, 2]], "k", {
    bevel: 0.9, tones: [1, 1, 3, 4],                                                        // sunk: shaded at the top, lit below
    face: ({ u, v }) => { return "k" + (v < 0.2 + (u - 30) * -0.01 ? 3 : 2); }, ink: 0,
  });
  // the welded edge
  s.plate([[22, 3.7], [38, 4.9], [49.4, 5.1], [48.4, 6.4], [38, 6.6], [22, 5.6]], "s", { bevel: 0.75, tones: [5, 5, 6, 6], face: 4, ink: 2 });
  // rivets
  for (const [u, v] of [[24, -3.5], [31.4, -4.1], [39, -4.9]]) s.dot(u, v, "z6");
  // the runes
  RUNES.forEach((r, i) => {
    const on = f === i || f === 3, [x, y] = s.xy(AT[i], -0.2 - i * 0.2).map(Math.round);
    r.forEach((l, j) => { for (let c = 0; c < 5; c++) if (l[c] === "#") s.at(x - 2 + c, y - 2 + j, on ? (c === 2 && j === 2 ? "Q" : f === 3 ? "Q" : "O") : "o"); });
  });
  // the guard
  s.plate([[16.6, -5.6], [21, -5.6], [21, 5.8], [16.6, 5.8]], "z", { bevel: 1.1, face: 3 });
  s.dot(18.8, -3.6, "z6"); s.dot(18.8, 3.6, "z5"); s.stroke([[18.8, -1.4], [18.8, 1.4]], f === 3 ? "Q" : "z1");
  return s.g;
}

module.exports = {
  name: "TitansGutcleaver",
  sprites: [{ path: "Content/Items/Weapons/Warrior/TitansGutcleaver", W: N, H: N, frames: 4, ticks: 10, palette, dark: "120A0E", rim: [0.6, 0.78], glow: "OQ", draw }],
};
