"use strict";
// tools/gen_passive_tree.js -- the settings of the Passive Tree (D-073), drawn with codixel.
//
//   Content/UI/PassiveTree.png   5 x 5 cells of 56 art pixels, written at 2x (560x560)
//
//   node tools/gen_passive_tree.js                 writes it into Content/UI
//   node tools/gen_passive_tree.js --out <dir>     writes it into <dir> instead
//
// A node of the tree is a SETTING, not a card (the owner, 2026-12-21, on the old tree: "lo siento
// muy basico"): its shape says how strong it is.
//   column 0 SMALL     circle       costs 1-2, and the path nodes
//   column 1 STRONG    octagon      costs 3-5
//   column 2 MASTER    gold octagon costs 6-7, four studs
//   column 3 KEYSTONE  diamond      the summit
//   column 4 CORE      diamond      the Soul in the middle
// Rows, each drawn over the one before it:
//   0 the halo's outer step   1 its inner step   2 the face   3 the rim (hollow)
//   4 loose pieces: mist (three discs) and the cost badge
//
// EVERY PIXEL IS OPAQUE AND GREY: the game tints a layer (the branch's colour, gold, stone) and
// fades it itself, so nothing here depends on how the PNG's alpha is loaded. The rim is lit from
// the top left. The same order in Content/UI/PassiveTreeArt.cs (PassiveTreeArtSourceSmokeTest).
const path = require("path");
const P = require("./codixel/pixel.js");

const repo = path.dirname(__dirname);
const outAt = process.argv.indexOf("--out");
const outDir = outAt >= 0 ? path.resolve(process.argv[outAt + 1]) : path.join(repo, "Content", "UI");

const CELL = 56, COLUMNS = 5, ROWS = 5;
const OUTLINE = [14, 11, 22];
const grey = (v) => [v, v, v];

// inside(x, y, r): the shape of radius r round (0, 0), at pixel centres.
const circle = (x, y, r) => Math.hypot(x, y) <= r;
const octagon = (x, y, r) => Math.max(Math.abs(x), Math.abs(y)) <= r && Math.abs(x) + Math.abs(y) <= r * 1.46;
const diamond = (x, y, r) => Math.abs(x) + Math.abs(y) <= r + 0.5;

// radius in art pixels: half of PassiveTreeLayout.RadiusOf (which counts screen pixels at zoom 1).
const SHAPES = [
  { name: "Small", inside: circle, r: 9, rim: 1 },
  { name: "Strong", inside: octagon, r: 10, rim: 1 },
  { name: "Master", inside: octagon, r: 12, rim: 2, studs: true },
  { name: "Keystone", inside: diamond, r: 21, rim: 3, line: true, tips: true },
  { name: "Core", inside: diamond, r: 22, rim: 3, line: true, tips: true },
];

const sheet = new P.Buf(COLUMNS * CELL, ROWS * CELL);

// Runs f(x, y) for every pixel of a cell, with x and y measured from the cell's centre.
function cell(column, row, f) {
  for (let j = 0; j < CELL; j++) {
    for (let i = 0; i < CELL; i++) {
      const c = f(i - CELL / 2 + 0.5, j - CELL / 2 + 0.5);
      if (c) sheet.pset(column * CELL + i, row * CELL + j, c);
    }
  }
}

// A lit rim: bright toward the top left, dark toward the bottom right, in five steps.
function lit(x, y) {
  const n = Math.hypot(x, y) || 1;
  const d = (-x - y) / n / Math.SQRT2;
  return [138, 168, 200, 232, 255][Math.min(4, Math.max(0, Math.round((d + 1) * 2)))];
}

SHAPES.forEach((s, c) => {
  cell(c, 0, (x, y) => (s.inside(x, y, s.r + 5) ? grey(255) : null));
  cell(c, 1, (x, y) => (s.inside(x, y, s.r + 3) ? grey(255) : null));

  cell(c, 3, (x, y) => {
    if (!s.inside(x, y, s.r + 1) || s.inside(x, y, s.r - s.rim)) return null;
    // The outline, then the rim; the face shows through the middle.
    if (!s.inside(x, y, s.r)) return OUTLINE;
    // A dark line sunk in a wide rim, so the big settings read as two hoops.
    if (s.line && s.inside(x, y, s.r - 1) && !s.inside(x, y, s.r - 2)) return grey(88);
    return grey(lit(x, y));
  });

  cell(c, 2, (x, y) => {
    const f = s.r - s.rim;
    if (!s.inside(x, y, f)) return null;
    // The hollow: shaded at the top, where the rim throws its shadow, and lighter at its foot.
    if (!s.inside(x, y + 1, f) || !s.inside(x + 1, y, f)) return grey(116);
    if (!s.inside(x, y - 1, f)) return grey(255);
    return grey(y < -f * 0.35 ? 176 : y < f * 0.3 ? 200 : 224);
  });

  // Studs on a master's four sides, gem tips on a keystone's corners: part of the rim, over the face.
  if (s.studs || s.tips) {
    const at = s.tips ? s.r + 1 : s.r, size = s.tips ? 4 : 3;
    for (const [dx, dy] of [[0, -1], [0, 1], [-1, 0], [1, 0]]) {
      cell(c, 3, (x, y) => {
        const u = x - dx * at, v = y - dy * at, d = Math.abs(u) + Math.abs(v);
        if (d > size) return null;
        if (d > size - 1) return OUTLINE;
        return grey(u + v < 0 ? 255 : 178);
      });
    }
  }
});

// Row 4: mist in three steps, the badge of a cost.
[27, 19, 11].forEach((r, i) => cell(i, 4, (x, y) => (circle(x, y, r) ? grey(255) : null)));
cell(3, 4, (x, y) => (diamond(x, y, 5) ? (diamond(x, y, 4) ? grey(y < 0 ? 255 : 206) : OUTLINE) : null));

require("fs").mkdirSync(outDir, { recursive: true });
P.save(sheet.scaled(2), path.join(outDir, "PassiveTree.png"));
console.log(`Passive tree settings -> ${outDir} (${COLUMNS * CELL * 2}x${ROWS * CELL * 2})`);
module.exports = { SHAPES, CELL, COLUMNS, ROWS };
