"use strict";
// tools/gen_gauges.js -- the gauges of the subclasses that had a plain bar, drawn with codixel.
//
//   Content/UI/Gauges/<Name>.png     one sheet a gauge: cells side by side, rows under them
//
//   node tools/gen_gauges.js                 writes the sheets
//   node tools/gen_gauges.js --out <dir>     writes them, and gauges_preview.png (5x), into <dir>
//
// Why (the owner, 2026-12-26: "mejorar visualmente las habilidades de las subclases asi como su barra de cargar
// que tienen algunas, me gustaria que fueran unicas pero que se vean bien"): six subclasses have a thing for a
// gauge -- a drop of blood, a shield, a flask -- and the others had flat rectangles, three of them the same one.
// Now each has the thing its skill is made of:
//
//   HawkEye   Archer             an eye that opens        7 openings x 3 looks (filling, ready, the Hawk's Eye)
//   Cylinder  Gunslinger         a revolver's cylinder    4 turns of 15 degrees x 8 (0 to 6 loaded, the shot called)
//   Cell      Energy Gunner      a cell of plasma         the empty cell, the glass over it (C# pours the plasma)
//   Crown     Advanced Summoner  a crown                  dark, lit, ascended
//   Paw       Beast Tamer        a paw, claws in or out   dark, lit, in form x 2 (claws in, claws out)
//   Gear      Tech Summoner      a gear built by teeth    9 stages x 2 (scrap, plates) + a row: 3 turns, the core
//   Fist      Fighter            a wrapped fist           dark, lit in greys (C# gives it the chain's or the gate's colour)
//   Element   Elementalist       fire, water, wind, earth dark, lit, halo; one element a row
//   Shield    Guardian           a heater shield, a cross  bare iron, enamelled (Guard), gold (the Bastion)
//   Drop      Infinity Mage      a drop of mana, its mark  empty, mana, overloaded (C# pours it)
//   Flask     Cursed Mage        a corked flask, a vial    glass, load, coming back, collapse, energy, shine
//
// The last three were already things, drawn by the code from flat rows until the same day (the owner, 2026-12-26:
// "te falto mejorar la barrita del escudero").
//
// The last cell of every sheet's first row is its HALO: its outline one pixel out, white, for C# to tint and pulse.
// The sizes are read by Content/UI/GaugeArt.cs; tests/SubclassGaugeSourceSmokeTest.ps1 compares the two.
// Light from the top left; ramps shift in hue; 2x2 (D-028).
const fs = require("fs");
const path = require("path");
const P = require("./codixel/pixel.js");

const repo = path.dirname(__dirname);
const args = process.argv.slice(2);
const outAt = args.indexOf("--out");
const outDir = outAt >= 0 ? path.resolve(args[outAt + 1]) : path.join(repo, "Content", "UI", "Gauges");

const ramp = (hue, o) => P.hueRamp(7, Object.assign({ hue }, o)).map((c) => (typeof c === "number" ? P.unpack(c).slice(0, 3) : c));
const INK = [18, 12, 24];
const STEEL = ramp(225, { shift: 30, sat: 0.16, light: [0.1, 0.86] });
const IRON = ramp(235, { shift: 24, sat: 0.14, light: [0.07, 0.42] });
const GOLD = ramp(40, { shift: 34, sat: 0.82, light: [0.12, 0.84] });
const DULL = ramp(36, { shift: 24, sat: 0.34, light: [0.08, 0.5] });
const BRASS = ramp(38, { shift: 30, sat: 0.72, light: [0.14, 0.8] });
const FIRE = ramp(18, { shift: 46, sat: 0.95, light: [0.16, 0.86] });
const VIOLET = ramp(268, { shift: 40, sat: 0.72, light: [0.14, 0.9] });
const DUSK = ramp(262, { shift: 26, sat: 0.24, light: [0.08, 0.42] });
const PELT = ramp(22, { shift: 20, sat: 0.3, light: [0.08, 0.4] });
const BLOOD = ramp(352, { shift: 40, sat: 0.9, light: [0.12, 0.66] });
const BONE = ramp(44, { shift: 20, sat: 0.4, light: [0.3, 0.93] });
const CYAN = ramp(192, { shift: 36, sat: 0.72, light: [0.12, 0.88] });
const SEA = ramp(214, { shift: 34, sat: 0.8, light: [0.14, 0.92] });
const GALE = ramp(140, { shift: 34, sat: 0.55, light: [0.16, 0.92] });
const ROCK = ramp(32, { shift: 30, sat: 0.5, light: [0.12, 0.82] });
const ICE = ramp(206, { shift: 14, sat: 0.7, light: [0.3, 0.97] });
const WINE = ramp(346, { shift: 14, sat: 0.8, light: [0.12, 0.72] });
const UMBER = ramp(34, { shift: 26, sat: 0.7, light: [0.1, 0.62] });
const GREY = [58, 92, 128, 164, 198, 228, 255].map((v) => [v, v, v]);

const clamp = (v, a, b) => Math.max(a, Math.min(b, v));
const pick = (r, v) => r[clamp(Math.round(v * (r.length - 1)), 0, r.length - 1)];
const hyp = Math.hypot;

// A cell: a function that answers a colour or null for each art pixel.
const cell = (w, h, f) => { const c = { w, h, px: [] }; for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) c.px.push(f(x, y) || null); return c; };
const at = (c, x, y) => (x < 0 || y < 0 || x >= c.w || y >= c.h ? null : c.px[y * c.w + x]);
// What touches the drawing from outside, and only that.
const halo = (c) => cell(c.w, c.h, (x, y) => (!at(c, x, y) && (at(c, x - 1, y) || at(c, x + 1, y) || at(c, x, y - 1) || at(c, x, y + 1)) ? [255, 255, 255] : null));
// The outline, inside a ring left free round every drawing.
const inked = (c, ink = INK) => cell(c.w, c.h, (x, y) => at(c, x, y) || (at(c, x - 1, y) || at(c, x + 1, y) || at(c, x, y - 1) || at(c, x, y + 1) ? ink : null));

// --- an eye that opens --------------------------------------------------------------------------------------------
const EYE = { w: 27, h: 19 };
const eye = (open, look) => {
  // The socket never changes; the lids slide over it, the upper one from the brow.
  const cx = 13, cy = 10.5, k = open / 6;
  const socket = (x) => { const u = (x - cx) / 10.6; if (Math.abs(u) >= 1) return null; const e = 1 - u * u; return [cy - 6.2 * Math.pow(e, 0.7) + 1.1 * u, cy + 4.6 * Math.pow(e, 0.9) + 0.6 * u]; };
  const iris = [DULL, GOLD, FIRE][look];
  const lids = [DUSK, DULL, DULL][look];
  return inked(cell(EYE.w, EYE.h, (x, y) => {
    const l = socket(x), dx = x - cx, dy = y - (cy - 0.7), d = hyp(dx, dy);
    if (l && y >= l[0] + 0.5 && y <= l[1] - 0.2) {
      const shut = l[1] - 1.1, top = l[0] + 0.5 + (shut - l[0] - 0.5) * (1 - k), low = l[1] - 0.2 - 1.2 * (1 - k);
      // the upper lid: folds of skin, and its dark edge
      if (y < top - 0.5) return pick(lids, clamp(0.62 - (y - l[0]) * 0.035 - (Math.round(top - y) % 3 === 2 ? 0.2 : 0) - dx * 0.008, 0.16, 0.9));
      if (k < 1 && y < top + 0.5) return INK;
      if (y > low + 0.4) return pick(lids, 0.4);
      if (d <= 5.4) {
        // the pupil: round, and a slit while the Hawk's Eye is open
        if (look === 2 ? Math.abs(dx) <= 0.6 && Math.abs(dy) <= 3.6 : d <= 1.9) return INK;
        if ((x === cx - 2 && y === Math.round(cy - 0.7) - 2) || (look > 0 && x === cx - 3 && y === Math.round(cy - 0.7) - 2)) return [255, 255, 244];
        const spoke = Math.cos(Math.atan2(dy, dx) * 6) * 0.06;
        return pick(iris, clamp(0.94 - Math.abs(d - 2.9) * 0.17 - (dx + dy) * 0.02 + spoke, 0.18, 1));
      }
      return pick([PELT, DULL, FIRE][look], 0.16 + (d < 7.4 ? 0.08 : 0));
    }
    // the brow that makes it a hawk's: a ridge that comes down to the beak
    const brow = cy - 6.2 * Math.pow(Math.max(0, 1 - Math.pow(dx / 12.4, 2)), 0.62) - 1.6 + 0.16 * dx * 0.6;
    if (x >= 1 && x <= 25 && y >= brow - 1.4 && y <= brow + 0.8) return pick(lids, y < brow - 0.5 ? 0.86 : y < brow + 0.2 ? 0.6 : 0.36);
    if (l && y > brow && y < l[0] + 0.6) return pick(lids, 0.24);
    if (l && y >= l[1] - 0.2 && y < l[1] + 0.8) return pick(lids, 0.5);
    // the stripe under a falcon's eye, thinning
    const under = y - (cy + 4.6), left = 8.4 - under * 0.7;
    if (under > 0 && under < 4 && x >= left && x <= left + 3.2 - under * 0.7) return pick(lids, 0.3);
    return null;
  }));
};

// --- a cylinder, six chambers -------------------------------------------------------------------------------------
const CYL = { w: 25, h: 25 };
const cylinder = (turn, loaded, called) => inked(cell(CYL.w, CYL.h, (x, y) => {
  const dx = x - 12, dy = y - 12, d = hyp(dx, dy), a0 = (turn * 15 * Math.PI) / 180;
  if (d > 10.6) return null;
  // the flutes, between one chamber and the next
  for (let i = 0; i < 6; i++) { const a = a0 + ((i + 0.5) * Math.PI) / 3 - Math.PI / 2; if (hyp(dx - Math.cos(a) * 11.4, dy - Math.sin(a) * 11.4) < 2.1) return null; }
  for (let i = 0; i < 6; i++) {
    const a = a0 + (i * Math.PI) / 3 - Math.PI / 2, cx = Math.cos(a) * 6.5, cy = Math.sin(a) * 6.5, e = hyp(dx - cx, dy - cy);
    if (e > 2.75) continue;
    const lit = -((dx - cx) + (dy - cy)) / 5.5;
    if (i >= loaded) return e > 2.1 ? pick(STEEL, lit < -0.2 ? 0.62 : 0.12) : pick(IRON, 0.02);
    const hot = called && i === 0;
    if (e < 0.75) return hot ? [255, 255, 255] : pick(BRASS, 0.22);
    if (hot) return pick(FIRE, 0.88 + lit * 0.16);
    return pick(BRASS, (e > 2.1 ? 0.5 : 0.72) + lit * 0.34);
  }
  if (d < 1.8) return pick(STEEL, 0.24 - (dx + dy) * 0.1);
  if (d < 2.7) return pick(STEEL, 0.14);
  const rim = d > 9.6 ? 0.12 : 0;
  return pick(called ? STEEL : STEEL, clamp(0.5 - (dx + dy) / 34 + rim - (d < 4 ? 0.08 : 0), 0.2, 0.9));
}));

// --- a cell of plasma ---------------------------------------------------------------------------------------------
// Between its caps, the glass: 7 wide and 18 tall, from (4, 6); GaugeArt.cs pours the plasma there.
const CELL = { w: 15, h: 31 };
const GLASS = { x: 4, y: 6, w: 7, h: 18 };
const battery = () => inked(cell(CELL.w, CELL.h, (x, y) => {
  if (x >= GLASS.x && x < GLASS.x + GLASS.w && y >= GLASS.y && y < GLASS.y + GLASS.h) return pick(IRON, x === GLASS.x ? 0.02 : x === GLASS.x + GLASS.w - 1 ? 0.24 : 0.1);
  const cap = (y >= 2 && y <= 5) || (y >= 24 && y <= 27);
  if (cap && x >= 2 && x <= 12) return pick(STEEL, clamp(0.78 - (x - 2) * 0.055 - (y === 5 || y === 27 ? 0.3 : 0) + (y === 2 || y === 24 ? 0.14 : 0), 0.14, 0.95));
  if ((y === 1 || y === 28) && x >= 5 && x <= 9) return pick(BRASS, 0.8 - (x - 5) * 0.12);
  if (y === 29 && x >= 6 && x <= 8) return pick(BRASS, 0.4);
  // the rails that hold the glass, with a rivet
  if ((x === 3 || x === 11) && y > 5 && y < 24) return pick(STEEL, x === 3 ? (y % 6 === 2 ? 0.9 : 0.6) : (y % 6 === 2 ? 0.55 : 0.3));
  return null;
}));
const glass = () => cell(CELL.w, CELL.h, (x, y) => (x === GLASS.x + 1 && y >= GLASS.y + 1 && y < GLASS.y + 13 && y !== GLASS.y + 9 ? [255, 255, 255] : x === GLASS.x + 2 && (y === GLASS.y + 1 || y === GLASS.y + 2) ? [214, 236, 255] : null));

// --- a crown ------------------------------------------------------------------------------------------------------
const CROWN = { w: 27, h: 21 };
const crown = (look) => {
  const metal = [DUSK, GOLD, VIOLET][look], gem = [DUSK, VIOLET, GOLD][look], lift = [0, 0, 0.18][look];
  const tips = [[3, 5.5], [8, 6.5], [13, 3], [18, 6.5], [23, 5.5]];
  return inked(cell(CROWN.w, CROWN.h, (x, y) => {
    for (const [tx, ty] of tips) { const d = hyp(x - tx, y - ty + 0.5); if (d <= (tx === 13 ? 1.9 : 1.45)) return pick(gem, clamp(0.72 - (x - tx + y - ty) * 0.16 + lift, 0.1, 1)); }
    // the points: from each tip down to a valley between them
    if (x >= 3 && x <= 23 && y >= 5 && y <= 13) {
      const i = Math.min(3, Math.floor((x - 3) / 5)), u = (x - 3) / 5 - i, a = tips[i][1] + 1.5, b = tips[i + 1][1] + 1.5;
      const edge = u < 0.5 ? a + (11.5 - a) * Math.pow(u * 2, 0.8) : b + (11.5 - b) * Math.pow((1 - u) * 2, 0.8);
      if (y >= edge) return pick(metal, clamp(0.74 - (x - 3) * 0.012 - (y - edge) * 0.05 + (u < 0.2 || u > 0.9 ? 0.08 : -0.06) + lift, 0.12, 1));
    }
    // the band, with its three stones
    if (x >= 3 && x <= 23 && y >= 14 && y <= 18) {
      for (const [gx, r] of [[7, 1.2], [13, 1.9], [19, 1.2]]) { const d = Math.abs(x - gx) + Math.abs(y - 16) * 0.9; if (d <= r) return pick(gem, clamp(0.72 - (x - gx + y - 16) * 0.2 + lift, 0.1, 1)); if (d <= r + 1) return pick(metal, 0.2); }
      return pick(metal, clamp((y === 14 ? 0.92 : y === 18 ? 0.34 : y === 15 ? 0.66 : 0.54) - (x - 3) * 0.01 + lift, 0.1, 1));
    }
    return null;
  }));
};

// --- a paw --------------------------------------------------------------------------------------------------------
const PAW = { w: 27, h: 29 };
const paw = (look, out) => {
  const hide = [PELT, FIRE, BLOOD][look], base = [0.62, 0.68, 0.74][look];
  const toes = [[5, 14.5, -0.45], [10, 9.8, -0.14], [16, 9.8, 0.14], [21, 14.5, 0.45]];
  return inked(cell(PAW.w, PAW.h, (x, y) => {
    for (const [tx, ty, tilt] of toes) {
      const c = Math.cos(tilt), s = Math.sin(tilt), dx = x - tx, dy = y - ty, u = (dx * c + dy * s) / 2.35, v = (-dx * s + dy * c) / 3.35;
      if (u * u + v * v <= 1) return pick(hide, clamp(base - (u + v) * 0.17, 0.14, 0.98));
      // the claw, out of the top of the toe: a hook that thins
      const long = out ? 4.6 : 1.2, up = -v * 3.35 - 3.4, off = u * 2.35 + (out ? up * up * 0.05 * Math.sign(tilt) : 0);
      if (up >= -0.6 && up <= long && Math.abs(off) <= (out ? 1.75 : 0.9) * (1 - up / (long + 1.6)) + 0.12) return up < 0.35 ? INK : pick(look === 2 ? GOLD : BONE, clamp((look ? 0.95 : 0.5) - up * 0.03 - off * 0.2, 0.1, 1));
    }
    // the pad: three lobes under a rounded top
    const lobes = [[13, 20.2, 5.4, 4], [9.2, 23.2, 3.3, 2.9], [16.8, 23.2, 3.3, 2.9], [13, 23.4, 3.4, 2.6]];
    let best = 9;
    for (const [lx, ly, rx, ry] of lobes) best = Math.min(best, hyp((x - lx) / rx, (y - ly) / ry));
    if (best <= 1) return pick(hide, clamp(base - (x - 13 + (y - 20) * 1.1) * 0.042 - (best > 0.84 ? 0.1 : 0), 0.14, 0.98));
    return null;
  }));
};

// --- a gear, tooth by tooth ----------------------------------------------------------------------------------------
const GEAR = { w: 27, h: 27 };
const gear = (stage, plates, turn = 0) => inked(cell(GEAR.w, GEAR.h, (x, y) => {
  const dx = x - 13, dy = y - 13, d = hyp(dx, dy), spin = (turn * 15 * Math.PI) / 180;
  const a = ((Math.atan2(dy, dx) + Math.PI / 2 - spin + Math.PI / 8) % (Math.PI * 2) + Math.PI * 2) % (Math.PI * 2);
  const sector = Math.floor(a / (Math.PI / 4)), off = Math.abs(a / (Math.PI / 4) - sector - 0.5) * 2, lit = sector < stage;
  if (plates) {
    // the suit's plates: eight shells round the core, and a hole where one broke
    if (d <= 11.4 && d >= 6.6) {
      if (off * d > d - 0.9) return null;
      if (!lit) return d > 8.2 && d < 9.4 ? pick(IRON, 0.3) : null;
      return pick(STEEL, clamp(0.74 - (dx + dy) / 40 - (d > 10.2 ? -0.12 : d < 7.6 ? 0.26 : 0) - (off > 0.72 ? 0.12 : 0), 0.2, 1));
    }
    if (d < 6.6 && d >= 5) return pick(IRON, 0.5 - (dx + dy) / 40);
    return null;
  }
  const tooth = off < 0.56;
  if (d > (tooth ? 11.5 : 8.9) || d < 4.6) return null;
  const light = clamp(0.62 - (dx + dy) / 40 + (d > 10.4 ? 0.12 : 0) - (d >= 6.2 && d < 7.3 ? 0.3 : 0) - (d < 5.4 ? 0.12 : 0), 0.08, 1);
  return pick(lit ? CYAN : IRON, light);
}));
// What turns in its middle: a hexagon with a light, in greys for C# to tint.
const core = () => cell(GEAR.w, GEAR.h, (x, y) => {
  const dx = x - 13, dy = y - 13, d = Math.max(Math.abs(dy), Math.abs(dx) * 0.866 + Math.abs(dy) * 0.5);
  if (d > 3.4) return null;
  const v = d > 2.6 ? 120 : dx + dy < -1 ? 255 : 214 - (dx + dy) * 16;
  return [v, v, v].map((c) => clamp(Math.round(c), 60, 255));
});

// --- a fist, wrapped ----------------------------------------------------------------------------------------------
const FIST = { w: 23, h: 23 };
const fist = (r) => inked(cell(FIST.w, FIST.h, (cx, cy) => {
  const x = cx - 1, y = cy - 1;
  // four fingers folded over, the thumb across them
  const thumb = y >= 11 && y <= 14 && x >= 2 && x <= 13 && !(x === 13 && (y === 11 || y === 14)) && !(x === 2 && y === 14);
  if (thumb) return y === 11 && x > 3 ? pick(r, x > 11 ? 0.75 : 0.95) : pick(r, clamp(0.82 - (y - 11) * 0.16 - (x > 10 ? -0.1 : 0), 0.1, 1));
  if (y === 10 && x >= 2 && x <= 14) return pick(r, 0.06);
  const f = Math.floor((x - 1) / 5), u = (x - 1) % 5, top = [3, 2, 2, 3][f];
  if (x >= 1 && x <= 19 && f >= 0 && f < 4 && y >= top && y <= 10) {
    if (u === 4) return pick(r, 0.05);
    if (y === top && (u === 0 || u === 3)) return null;
    if (y === 6) return pick(r, 0.22);
    const v = y < 6 ? 0.94 - (y - top) * 0.11 : 0.66 - (y - 7) * 0.12;
    return pick(r, clamp(v - u * 0.06 - f * 0.04, 0.12, 1));
  }
  // the palm, and the wraps of the wrist
  if (y >= 11 && y <= 15 && x >= 2 && x <= 19 - (y > 14 ? 1 : 0)) return pick(r, clamp(0.46 - (y - 11) * 0.06 - (x - 13) * 0.02, 0.1, 0.6));
  if (y >= 16 && y <= 19 && x >= 4 && x <= 16) return pick(r, (x + y * 2) % 5 === 0 ? 0.2 : 0.7 - (x - 4) * 0.03);
  return null;
}));

// --- the four elements --------------------------------------------------------------------------------------------
const ELEMENT = { w: 25, h: 25 };
// The wind: three gusts that run and curl, put down along their path.
const GUSTS = (() => {
  const put = new Map();
  for (const [gy, from, end, rad, up] of [[8.5, 5, 13.5, 3, -1], [13.5, 2, 16.5, 3.4, -1], [17.5, 6, 11, 2.4, 1]]) {
    const path = [];
    for (let x = from; x <= end; x += 0.25) path.push([x, gy]);
    for (let a = 0; a <= 4.3; a += 0.06) path.push([end + rad * Math.sin(a), gy + up * rad * (1 - Math.cos(a))]);
    path.forEach(([px, py], i) => {
      const s = i / path.length, thick = s < 0.1 || s > 0.94 ? 0.5 : 0.95;
      for (let y = Math.floor(py - 1); y <= py + 1.5; y++) for (let x = Math.floor(px - 1); x <= px + 1.5; x++)
        if (hyp(x - px, y - py) <= thick) put.set(x + "," + y, 0.42 + 0.5 * s + (y < py ? 0.1 : 0));
    });
  }
  return put;
})();
const element = (which, lit) => {
  const r = lit ? [FIRE, SEA, GALE, ROCK][which] : DUSK, low = lit ? 0 : -0.12;
  const tone = (v) => pick(r, clamp(v + low, 0.1, 1));
  return inked(cell(ELEMENT.w, ELEMENT.h, (column, y) => {
    const x = column - 1;
    if (which === 0) {
      // three tongues out of one bed: yellow at the heart, red at the tips
      const tongue = (cx, top, wide, lean) => { const k = (y - top) / (23 - top); if (k < 0 || k > 1) return 9; const c = cx + lean * Math.sin((1 - k) * 2.6); return Math.abs(x - c) / (wide * (k < 0.68 ? Math.pow(k / 0.68, 0.85) : Math.sqrt(Math.max(0, 1 - Math.pow((k - 0.68) / 0.36, 2)))) + 0.35); };
      const d = Math.min(tongue(11.2, 1, 6.6, 1.7), tongue(6, 9.5, 4.2, -1.3), tongue(16.8, 7.5, 4.4, 1.2));
      if (d > 1) return null;
      const heart = Math.max(0, 1 - hyp((x - 11.4) / 5.4, (y - 18.4) / 6.4));
      return tone(0.36 + (1 - d) * 0.26 + heart * 0.62);
    }
    if (which === 1) {
      // a wave that curls over, foam on its lip
      const out = hyp(x - 11.5, y - 12.5) / 10.2, hole = hyp((x - 14.6) / 6.2, (y - 11.4) / 5.4);
      const bed = y >= 18 && y <= 22 && x >= 2 && x <= 20 && !(y === 22 && (x < 4 || x > 18));
      const lip = hyp(x - 17.6, y - 7.6) < 2.1 || hyp(x - 20, y - 10.6) < 1.5 || hyp(x - 14.4, y - 4.6) < 1.7;
      if (lip) return tone(1);
      if (bed && !(out <= 1 && hole > 1 && y < 20)) return tone(y === 18 ? 0.9 : 0.62 - (y - 19) * 0.1 + ((x + y) % 6 === 0 ? 0.16 : 0));
      if (out > 1 || hole < 1 || y > 20 || (x > 15 && y > 12)) return null;
      const across = hyp(x - 14.6, y - 11.4);
      return tone(0.5 + (Math.round(across) % 3 === 0 ? 0.24 : 0) - (y - 6) * 0.012 + (out > 0.88 ? 0.18 : 0));
    }
    if (which === 2) {
      const v = GUSTS.get(x + "," + y);
      if (v !== undefined) return tone(v);
      return null;
    }
    // three crystals of rock, the middle one tall
    for (const [cx, top, bottom, wide, lean] of [[11.5, 1.5, 22, 4.4, 0], [5, 9.5, 22.4, 3.4, -0.18], [18, 7.5, 22.4, 3.4, 0.16]]) {
      const c = cx + (bottom - y) * lean, u = x - c, cap = top + Math.abs(u) * 1.25;
      if (y < cap || y > bottom - Math.abs(u) * 0.35 || Math.abs(u) > wide) continue;
      if (Math.abs(u) > wide - 0.5 && cx !== 11.5) return tone(0.2);
      const face = u < -wide * 0.3 ? 0.88 : u < wide * 0.35 ? 0.6 : 0.34;
      return tone(face - (y - top) * 0.012 + (y - cap < 1.2 ? 0.16 : 0));
    }
    return null;
  }));
};

// How deep inside a shape a pixel is: 1 at its edge, 0 outside.
const depthOf = (inside, x, y, most = 4) => {
  if (!inside(x, y)) return 0;
  for (let d = 1; d < most; d++) for (let j = -d; j <= d; j++) for (let i = -d; i <= d; i++) if (Math.abs(i) + Math.abs(j) <= d && !inside(x + i, y + j)) return d;
  return most;
};

// --- a shield -----------------------------------------------------------------------------------------------------
const SHIELD = { w: 25, h: 29 };
const shield = (look) => {
  const rim = [IRON, STEEL, GOLD][look], field = [DUSK, SEA, UMBER][look], band = [IRON, STEEL, BONE][look], base = [0.42, 0.5, 0.7][look];
  const inside = (x, y) => {
    const u = Math.abs(x - 12);
    // the chief: a shallow dip on each side of a middle point
    if (y < 2.6 + 1.5 * Math.sin((Math.min(u, 10) / 10) * Math.PI) - (u < 1.5 ? 0.9 : 0) || y > 26) return false;
    return u <= (y < 13 ? 10 : 10.4 * Math.pow(Math.max(0, 1 - Math.pow((y - 12) / 14.6, 1.8)), 0.68));
  };
  return inked(cell(SHIELD.w, SHIELD.h, (x, y) => {
    const d = depthOf(inside, x, y), dx = x - 12, dy = y - 11;
    if (!d) return null;
    const side = -(dx * 0.03 + (y - 13) * 0.016);
    if (d === 1) return pick(rim, clamp(0.76 + side * 1.4, 0.24, 1));
    if (d === 2) return pick(rim, clamp(0.46 + side, 0.14, 0.8));
    // the boss where the bands cross, domed
    const boss = hyp(dx, dy);
    if (boss <= 3.3) return boss > 2.6 ? pick(rim, 0.16) : pick(look === 1 ? CYAN : rim, clamp(0.78 - (dx + dy) * 0.13 + (look ? 0.06 : 0), 0.12, 1));
    // the cross: a raised band, lit on its upper left, its shadow on the lower right
    if (Math.abs(dx) <= 1) return pick(band, clamp([0.86, 0.68, 0.48][dx + 1] + side, 0.12, 1));
    if (Math.abs(dy) <= 1) return pick(band, clamp([0.86, 0.68, 0.48][dy + 1] + side, 0.12, 1));
    if (dx === 2 || dy === 2) return pick(field, 0.14);
    // the field: two of its quarters a step darker, a gleam across the first
    const quarter = (dx < 0) === (dy < 0) ? 0 : -0.17, gleam = look && dx < 0 && dy < 0 && (x + y === 13 || x + y === 14) ? 0.24 : 0;
    return pick(field, clamp(base + quarter + gleam - (dx + dy) * 0.012, 0.1, 0.96));
  }));
};

// --- a drop of mana -----------------------------------------------------------------------------------------------
const DROP = { w: 21, h: 31 };
const dropInside = (x, y) => {
  const cy = 20, r = 8.6, tip = 1.6;
  if (y >= cy - 2.4) return hyp(x - 10, y - cy) <= r;
  // the sides, hollowed, run up to a tip that leans
  const k = (y - tip) / (cy - 2.4 - tip);
  if (k < 0) return false;
  const lean = 1.6 * Math.pow(1 - k, 1.6);
  return Math.abs(x - 10 - lean) <= 0.4 + 7.8 * Math.pow(k, 1.3);
};
// The Infinity Mage's own mark, asleep in the belly.
const INFINITY = new Set([" ###   ### ", "#   # #   #", "#    #    #", "#   # #   #", " ###   ### "].flatMap((row, j) => [...row].flatMap((c, i) => (c === "#" ? [5 + i + "," + (18 + j)] : []))));
const drop = (look) => inked(cell(DROP.w, DROP.h, (x, y) => {
  const d = depthOf(dropInside, x, y), dx = x - 10, dy = y - 20;
  if (!d) return null;
  const r = [DUSK, SEA, ICE][look];
  if (INFINITY.has(x + "," + y)) return look === 2 ? pick(SEA, 0.36) : pick(r, look ? 1 : 0.72);
  if (d >= 2 && ((x === 5 && y >= 15 && y <= 17) || (x === 6 && (y === 13 || y === 14)))) return look ? [255, 255, 255] : pick(r, 0.8);
  // light goes in at the upper left and comes out at the lower right
  const through = hyp(dx, dy) > 5.4 ? Math.max(0, (dx + dy) / 13) * 0.42 : 0, lit = Math.max(0, -(dx + dy) / 15) * 0.4;
  return pick(r, clamp([0.18, 0.44, 0.74][look] + through + lit - (d === 1 ? 0.2 : 0), 0.04, look === 2 ? 0.98 : 0.86));
}));

// --- a cursed flask, and the vial of its energy ---------------------------------------------------------------------
const FLASK = { w: 29, h: 31 };
const flaskInside = (x, y) => {
  const u = Math.abs(x - 18);
  if (y < 5 || y > 28) return false;
  if (y === 5) return u <= 4;
  if (y <= 11) return u <= 2;
  if (y === 12) return u <= 3;
  return hyp(u, y - 20.2) <= 8.7;
};
const vialInside = (x, y) => x >= 2 && x <= 6 && y >= 12 && y <= 28 && !((x === 2 || x === 6) && y === 28);
const GLASSY = ramp(272, { shift: 26, sat: 0.26, light: [0.12, 0.9] });
const flask = () => inked(cell(FLASK.w, FLASK.h, (x, y) => {
  // the corks, and the cord that ties the big one down
  if (y >= 2 && y <= 4 && Math.abs(x - 18) <= 2) return pick(BRASS, 0.56 - (x - 18) * 0.07 - (y === 4 ? 0.2 : 0));
  if (y >= 10 && y <= 11 && x >= 3 && x <= 5) return pick(BRASS, 0.56 - (x - 4) * 0.1);
  if (y === 8 && Math.abs(x - 18) <= 3) return pick(BLOOD, 0.62 - (x - 18) * 0.05);
  if ((y === 9 && x === 21) || (y === 10 && x === 22)) return pick(BLOOD, 0.5);
  for (const inside of [flaskInside, vialInside]) {
    const d = depthOf(inside, x, y, 3);
    if (!d) continue;
    if (d === 1) return pick(GLASSY, clamp(0.72 - (x - (inside === vialInside ? 4 : 18)) * 0.03 - (y - 18) * 0.012, 0.3, 0.95));
    return pick(IRON, 0.12);
  }
  return null;
}));
// What it holds, everywhere it could be; the code cuts it at its height. Bubbles in it, and a paler edge on the right.
const liquid = (r, low) => cell(FLASK.w, FLASK.h, (x, y) => {
  if (y < 6 || depthOf(flaskInside, x, y, 3) < 2) return null;
  const dx = x - 18, dy = y - 20.2, bubble = [[14, 23], [21, 18], [17, 15], [22, 24], [15, 19]].some(([bx, by]) => bx === x && by === y);
  const far = hyp(dx, dy), under = far > 5.2 && dx + dy > 4 ? 0.18 : 0, dark = far > 6.6 && dx + dy < -3 ? 0.16 : 0;
  return pick(r, clamp(low + under - dark + (bubble ? 0.32 : 0), 0.06, 0.96));
});
const dimmed = (c) => cell(c.w, c.h, (x, y) => { const p = at(c, x, y); return p && p.map((v, i) => Math.round(v * 0.42 + [18, 14, 26][i] * 0.58)); });
const energy = () => cell(FLASK.w, FLASK.h, (x, y) => (y >= 13 && depthOf(vialInside, x, y, 3) >= 2 ? pick(VIOLET, x === 3 ? 0.98 : x === 4 ? 0.8 : 0.62) : null));
const shine = () => cell(FLASK.w, FLASK.h, (x, y) => ((x === 12 && y >= 17 && y <= 21) || (x === 13 && (y === 15 || y === 16)) || (x === 17 && (y === 6 || y === 7)) || (x === 3 && y >= 14 && y <= 20) ? [255, 255, 255] : null));

const range = (n) => Array.from({ length: n }, (_, i) => i);
const SHEETS = {
  HawkEye: [EYE, [[...range(7).map((o) => eye(o, 0)), halo(eye(6, 1))], range(7).map((o) => eye(o, 1)), range(7).map((o) => eye(o, 2))]],
  Cylinder: [CYL, [[...range(4).map((t) => cylinder(t, 0)), halo(cylinder(0, 6))], ...range(6).map((n) => range(4).map((t) => cylinder(t, n + 1))), range(4).map((t) => cylinder(t, 6, true))]],
  Cell: [CELL, [[battery(), glass(), halo(battery())]]],
  Crown: [CROWN, [[crown(0), crown(1), crown(2), halo(crown(1))]]],
  Paw: [PAW, [[paw(0, false), paw(1, false), paw(2, false), halo(paw(1, false))], [paw(0, true), paw(1, true), paw(2, true), halo(paw(1, true))]]],
  Fist: [FIST, [[fist(IRON), fist(GREY), halo(fist(GREY))]]],
  Element: [ELEMENT, range(4).map((e) => [element(e, false), element(e, true), halo(element(e, true))])],
  Shield: [SHIELD, [[shield(0), shield(1), shield(2), halo(shield(1))]]],
  Drop: [DROP, [[drop(0), drop(1), drop(2), halo(drop(1))]]],
  Flask: [FLASK, [[flask(), liquid(VIOLET, 0.52), dimmed(liquid(VIOLET, 0.44)), liquid(WINE, 0.62), energy(), shine(), halo(flask())]]],
  Gear: [GEAR, [[...range(9).map((s) => gear(s, false)), halo(gear(8, false))], range(9).map((s) => gear(s, true)), [gear(8, false, 0), gear(8, false, 1), gear(8, false, 2), core()]]],
};

const compose = (size, rows) => {
  const cols = Math.max(...rows.map((r) => r.length)), b = new P.Buf(size.w * cols * 2, size.h * rows.length * 2);
  rows.forEach((row, j) => row.forEach((c, i) => c.px.forEach((p, n) => {
    if (!p) return;
    const x = (i * size.w + (n % size.w)) * 2, y = (j * size.h + Math.floor(n / size.w)) * 2, v = P.col(p);
    b.px[y * b.w + x] = b.px[y * b.w + x + 1] = b.px[(y + 1) * b.w + x] = b.px[(y + 1) * b.w + x + 1] = v;
  })));
  return b;
};

if (require.main === module) {
  fs.mkdirSync(outDir, { recursive: true });
  const shown = [];
  for (const [name, [size, rows]] of Object.entries(SHEETS)) {
    const b = compose(size, rows);
    P.save(b, path.join(outDir, name + ".png"));
    shown.push({ buf: b, label: name });
    console.log(name, size.w + "x" + size.h, "cells", rows.map((r) => r.length).join("+"));
  }
  if (outAt >= 0) P.save(P.sheet(shown, { cols: 1, scale: 2, gap: 8 }), path.join(outDir, "gauges_preview.png"));
}
module.exports = { SHEETS, compose, GLASS };
