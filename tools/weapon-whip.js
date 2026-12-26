// tools/weapon-whip.js -- cords and lashes for the whips' second redraw (D-078, 2026-12-25), on weapon-forge.js's flat sheet
// (u to the right, v down, light from the top left).
//
//   cord(s, path, r, mat, opt)   a cord along a path that may cross itself: where it does, the later stretch lies on top
//                                (opt.over(t): how high it lies there instead) and the one below sinks into its shadow.
//                                mat: a ramp's letter, or ({ t, d, r, tone, long }) -> key; r a number or [[t, r], ...].
//   chain(s, path, step, link)   links along a path: link(s, x, y, angle, i, t) draws the i-th.
//   lash(pal, frames)            a lash's sheet: five frames of 11x14, running down. frames: five functions (s) -> void on
//                                a flat 11x14 forge: the handle (the hand at v = 4), three lengths from thick to thin, the
//                                tip. They get their outline here ("o"), but none across the joins.
"use strict";
const F = require("./weapon-forge.js");
const { K, curve, along, roundTone, clamp, step } = F;
const UP = [-0.51, -0.86];

function cord(s, path, r, mat, opt = {}) {
  const c = curve(path, opt.dense || 18), { n, h } = s, over = opt.over || ((t) => t);
  const keys = Array(n * h).fill(""), ts = Array(n * h).fill(-1), zs = Array(n * h).fill(-1e9);
  for (let y = 0; y < h; y++) for (let x = 0; x < n; x++) {
    const u = x + 0.5, v = y + 0.5;
    let run = null, best = null;
    const end = () => { if (run && (!best || over(run.t) > over(best.t))) best = run; run = null; };
    for (let i = 1; i < c.p.length; i++) {
      const [ax, ay] = c.p[i - 1], [bx, by] = c.p[i], dx = bx - ax, dy = by - ay, l2 = dx * dx + dy * dy || 1e-9;
      const q = clamp(((u - ax) * dx + (v - ay) * dy) / l2, 0, 1), m = Math.hypot(u - ax - dx * q, v - ay - dy * q), l = Math.sqrt(l2), t = c.at[i - 1] + l * q;
      if (m > along(r, t) + 0.02) { end(); continue; }
      if (!run || m < run.m) run = { m, t, d: (-(u - ax) * dy + (v - ay) * dx) / l, n: [-dy / l, dx / l] };
    }
    end();
    if (!best) continue;
    const rr = along(r, best.t), f = clamp(best.d / Math.max(rr, 0.7), -1, 1), tone = roundTone(best.n[0] * f, best.n[1] * f, opt.top || 5, UP);
    const i = y * n + x;
    keys[i] = typeof mat === "function" ? mat({ t: best.t, d: best.d, r: rr, tone, long: c.long, u, v }) : mat + tone;
    ts[i] = best.t; zs[i] = over(best.t);
  }
  // the stretch below, next to the one on top
  const gap = opt.gap || 4, sunk = keys.slice();
  for (let y = 0; y < h; y++) for (let x = 0; x < n; x++) {
    const i = y * n + x;
    if (!keys[i]) continue;
    for (const [dx, dy] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) {
      const X = x + dx, Y = y + dy, j = Y * n + X;
      if (X >= 0 && Y >= 0 && X < n && Y < h && keys[j] && Math.abs(ts[j] - ts[i]) > gap && zs[j] > zs[i]) { sunk[i] = step(keys[i], -(opt.sink || 3)); break; }
    }
  }
  s.lay((u, v, x, y) => sunk[y * n + x], opt);
  return c;
}

const place = (c, t) => {
  const q = clamp(t, 0, c.long);
  let i = 1;
  while (i < c.at.length - 1 && c.at[i] < q) i++;
  const k = (q - c.at[i - 1]) / Math.max(1e-6, c.at[i] - c.at[i - 1]), [ax, ay] = c.p[i - 1], [bx, by] = c.p[i];
  return { x: ax + (bx - ax) * k, y: ay + (by - ay) * k, a: Math.atan2(by - ay, bx - ax) };
};

function chain(s, path, gap, link) {
  const c = curve(path, 18), count = Math.floor(c.long / gap);
  for (let i = 0; i <= count; i++) { const p = place(c, i * gap); link(s, p.x, p.y, p.a, i, i * gap); }
  return c;
}

const LW = 11, LH = 14;

// HOW THICK A LASH IS (D-088, 2026-12-26: the owner found them too thick). Vanilla's whips are 3 to 5 art px across with their
// outline and ours were 7: the cord of the three lengths is 3, 2 and 1 px now, and the outline makes them 5, 4 and 3. The one of
// 2 px runs half a pixel to the left, or it would be 1 or 3.
const LINE = [{ x: LW / 2, r: 1.2 }, { x: LW / 2 - 0.5, r: 0.7 }, { x: LW / 2, r: 0.6 }];
// The same drawing with its sides drawn in towards the middle: a grip and a tip to the measure of the lash between them.
const slim = (k, draw) => (s) => {
  const X = (u) => LW / 2 + (u - LW / 2) * k, P = (list) => list.map(([u, v]) => [X(u), v]), R = (r) => (typeof r === "number" ? r * k : r.map(([t, w]) => [t, w * k]));
  const q = Object.create(s);
  q.tube = (p, r, ...rest) => s.tube(P(p), R(r), ...rest);
  q.oval = (u, v, a, b, ...rest) => s.oval(X(u), v, a * k, b * (1 + k) / 2, ...rest);
  q.ball = (u, v, r, ...rest) => q.oval(u, v, r, r, ...rest);
  q.plate = (p, ...rest) => s.plate(P(p), ...rest);
  q.stroke = (p, ...rest) => s.stroke(P(p), ...rest);
  q.dot = (u, v, ...rest) => s.dot(X(u), v, ...rest);
  draw(q);
};
function lash(pal, frames) {
  const whole = K.grid(LW, LH * 5);
  frames.forEach((draw, f) => {
    const s = F.flat(LW, LH, pal);
    draw(s);
    const g = s.g.k, has = (x, y) => x >= 0 && y >= 0 && x < LW && y < LH && g[y * LW + x] && g[y * LW + x] !== "o";
    let top = LH, low = -1;
    for (let y = 0; y < LH; y++) for (let x = 0; x < LW; x++) if (has(x, y)) { top = Math.min(top, y); low = Math.max(low, y); }
    const first = f === 0 ? -1 : top, last = f === 4 ? LH : low;
    for (let y = 0; y < LH; y++) for (let x = 0; x < LW; x++) {
      let k = g[y * LW + x];
      if (!k && y >= first && y <= last && (has(x - 1, y) || has(x + 1, y) || has(x, y - 1) || has(x, y + 1))) k = "o";
      if (k) K.put(whole, x, f * LH + y, k);
    }
  });
  return whole;
}

module.exports = { ...F, cord, chain, place, lash, slim, LINE, LW, LH, UP };
