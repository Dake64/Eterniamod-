// Shared drawing helpers for the Ranger's weapons redrawn with codixel (D-069, 2026-12-17): the bows
// (the crossbows of tools/weapons/RangerBows.js; the bows moved to the forge, ArcherBows.js) and the guns (GunslingerGuns.js, EnergyGuns.js, LabGuns.js). Not a
// design itself: gen_weapons.js reads only tools/weapons. Helpers, not moulds -- every weapon picks its
// own shape with them and adds what makes it itself (D-060).
//
// A BOW stands upright like vanilla's, string on the left (the archer's side), its belly bulging right
// toward the target. bow() draws the two limbs as one curve: x = string + depth * (1 - t^2), t from -1
// (top tip) to +1 (bottom tip), a recurve's tips curling forward again; thick at the grip, thin at the
// tips; each row's left face lit (the light is top-left), its right face in shadow. It returns the
// geometry so a design can hang its own parts on the limbs. The string is a bare line (no outline).
//
// A GUN lies level, barrel right. slab() is a block shaded top-lit; wedge() a block whose top and
// bottom slope (a stock, a flared muzzle); grip() a pistol grip slanting down and back.
"use strict";
const K = require("./weapon-kit.js");

// four tones of one material (1 shadow .. 4 light), the base key the second tone
const P4 = (k, c1, c2, c3, c4) => ({ [k]: c2, [k + "1"]: c1, [k + "2"]: c2, [k + "3"]: c3, [k + "4"]: c4 });

// ---- the bow --------------------------------------------------------------------------------------
//   o = { top, bot, xs, depth, w0, w1, curl, mat, grip: { mat, half, stripe }, tone(x, y, i, n, t) }
function bow(g, o) {
  // p: the limb's profile -- 2 a D, under 2 an angular V, over 2 a flat-fronted box; curl from ca out
  const cy = (o.top + o.bot) / 2, hh = (o.bot - o.top) / 2, curl = o.curl || 0, p = o.p || 2, ca = o.ca || 0.74;
  const xc = (t) => o.xs + o.depth * (1 - Math.pow(Math.abs(t), p)) + curl * Math.pow(Math.max(0, (Math.abs(t) - ca) / (1 - ca)), 2);
  const wd = (t) => o.w0 + (o.w1 - o.w0) * Math.pow(Math.abs(t), 0.8);
  const span = {};
  for (let i = 0; i <= 600; i++) {
    const t = -1 + i / 300, y = Math.round(cy + t * hh), l = xc(t), r = l + wd(t) - 1;
    const s = span[y] || (span[y] = [Infinity, -Infinity, t]);
    s[0] = Math.min(s[0], Math.round(l)); s[1] = Math.max(s[1], Math.round(r));
  }
  const rows = Object.keys(span).map(Number).sort((a, b) => a - b);
  for (const y of rows) {
    const [L, R, t] = span[y], n = R - L + 1, gp = o.grip && Math.abs(y - cy) <= o.grip.half;
    for (let x = L; x <= R + (gp ? 1 : 0); x++) {
      const i = x - L, nn = n + (gp ? 1 : 0);
      let k = o.tone && o.tone(x, y, i, nn, t);
      if (!k) {
        const m = gp ? o.grip.mat : o.mat;
        const tone = i === 0 ? (t < 0.1 ? "4" : "3") : i === nn - 1 ? "1" : i <= (nn - 1) / 2 ? "3" : "2";
        k = m + (gp && o.grip.stripe && K.mod(y, 2) === 0 && i > 0 ? (tone === "1" ? "1" : "2") : tone);
      }
      K.put(g, x, y, k);
    }
  }
  const sx = Math.round(xc(1)), tipY = [rows[0], rows[rows.length - 1]];
  const at = (t) => [xc(t) + wd(t) / 2, cy + t * hh];
  const Y = (t) => Math.round(cy + t * hh);
  return { cy, hh, xc, wd, span, rows, sx, tipY, at,
    back: (t) => { const y = Y(t), s = span[y]; return [s ? s[1] + 1 : Math.round(xc(t) + wd(t)), y]; },   // just off the limb's back (right)
    mid: (t) => { const y = Y(t), s = span[y]; return [s ? Math.round((s[0] + s[1]) / 2) : Math.round(xc(t)), y]; },   // on the limb, its middle
    string(key = "t", pull = 0, from = tipY[0] + 1, to = tipY[1] - 1) {   // pull: how far its middle bows back (a hum)
      for (let y = from; y <= to; y++) { const u = (y - cy) / hh; K.put(g, sx - Math.round(pull * (1 - u * u)), y, key); }
    },
    grip: [Math.round(xc(0) + o.w0 / 2), Math.round(cy)],
    rest: [Math.round(xc(0) + o.w0 + 1), Math.round(cy)],
  };
}

// ---- gun parts ------------------------------------------------------------------------------------
// a block from (x0,y0) to (x1,y1), lit along its top row, shadowed along its bottom
function slab(g, x0, y0, x1, y1, m, o = {}) {
  for (let y = y0; y <= y1; y++) for (let x = x0; x <= x1; x++) {
    const k = o.at && o.at(x, y);
    if (k === null) continue;
    K.put(g, x, y, k || m + (y === y0 && !o.flat ? "4" : y === y1 && y1 > y0 ? "1" : y - y0 <= (y1 - y0) / 2 - 0.5 ? "3" : "2"));
  }
}
// a block whose top and bottom run straight from (x0: top0..bot0) to (x1: top1..bot1)
function wedge(g, x0, top0, bot0, x1, top1, bot1, m, o = {}) {
  for (let x = x0; x <= x1; x++) {
    const u = x1 === x0 ? 0 : (x - x0) / (x1 - x0), t = Math.round(top0 + (top1 - top0) * u), b = Math.round(bot0 + (bot1 - bot0) * u);
    for (let y = t; y <= b; y++) {
      const k = o.at && o.at(x, y);
      if (k === null) continue;
      K.put(g, x, y, k || m + (y === t ? "4" : y === b && b > t ? "1" : y - t <= (b - t) / 2 - 0.5 ? "3" : "2"));
    }
  }
}
// a pistol grip hanging from (x, y), len rows, slanting back `slant` pixels a row, `w` wide
function grip(g, x, y, len, m, o = {}) {
  const slant = o.slant == null ? 0.4 : o.slant, w = o.w || 3;
  for (let i = 0; i < len; i++) {
    const x0 = Math.round(x - i * slant);
    for (let j = 0; j < w; j++) K.put(g, x0 + j, y + i, (o.at && o.at(j, i)) || m + (j === 0 ? "3" : j === w - 1 ? "1" : (o.stripe && i % 2 ? "1" : "2")));
  }
}
// a trigger guard: a loop under the receiver, its trigger inside
function guard(g, x, y, m) {
  for (const [dx, dy] of [[0, 0], [0, 1], [1, 2], [2, 2], [3, 1]]) K.put(g, x + dx, y + dy, m + "2");
  K.put(g, x + 2, y, m + "3");
}

module.exports = { P4, bow, slab, wedge, grip, guard };
