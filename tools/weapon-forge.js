// tools/weapon-forge.js -- the forge behind the swords' second redraw (D-078). weapon-kit.js gives a
// design a grid of palette keys; the forge draws PARTS on it, in measures a smith would use:
//
//   * (u, v) are art pixels ALONG the weapon (0 at the bottom-left corner) and ACROSS it (0 on the
//     axis, + toward the edge, - toward the spine), whatever the curve of the blade.
//   * Every part is lit from the top-left, which on this diagonal is the spine side (v < 0): a tube
//     and a ball by their roundness, a plate by its bevels, a blade by its faces.
//   * A part laid over another leaves a dark line on the one below (`ink`), so a guard never melts
//     into its blade. That line and the outline are what make a sprite read at 1x.
//   * A material is a RAMP of tones, 1 the darkest: dark tones lean to blue, light ones to yellow.
//
//   const s = F.forge(N);
//   s.blade({ path, wide, skin }); s.tube(points, radius, "g"); s.ball(u, v, r, "g"); s.plate(points, "s");
//   s.stroke(points, "R"); s.dot(u, v, "R"); return s.g;
//
// F.flat(w, h, pal, { up }) is the same forge on a sheet laid straight, for what is not a blade (the
// fists): u runs to the right, v down; with up, u runs up and v to the right. The light stays top-left.
"use strict";
const K = require("./weapon-kit.js");
const R2 = Math.SQRT2;
const clamp = (v, a, b) => Math.max(a, Math.min(b, v));

// ---- materials -------------------------------------------------------------------------------
// ramp("s", tones) -> { s, s1, s2, ... }: the plain key (what the outline sinks) is a low tone.
function ramp(letter, tones) {
  const o = { [letter]: tones[Math.min(1, tones.length - 1)] };
  tones.forEach((t, i) => { o[letter + (i + 1)] = t; });
  return o;
}
const METAL = {
  steel: ["343A52", "5C6680", "8C98AE", "BFCAD6", "EAF2F4", "FFFFFF"],
  iron: ["2E2C3A", "504E5E", "7A7884", "A6A4A8", "D6D2CA", "F6F2E6"],
  black: ["17131F", "2A2434", "453C50", "6C6074", "9C909C", "D2C8C8"],
  gold: ["5C2C1A", "985620", "D28E2C", "F4C650", "FFEFA0", "FFFBE0"],
  bronze: ["40221C", "6E3E22", "A2662E", "D09848", "F2CC7C", "FFF0C0"],
  bone: ["4E3A38", "86694F", "BCA077", "E2D0A2", "FAF0D2", "FFFFF4"],
  wood: ["3A1F1A", "643824", "935C30", "BE8846", "E2BA74", "F6DDA6"],
  leather: ["26161C", "452628", "6C4034", "986448", "C49068", "E4BC92"],
  crimson: ["3A0C20", "6C1428", "A82434", "DC4A44", "FF927A", "FFD2BC"],
};
// the tone n steps up (or down) from a key, staying inside its ramp
function step(key, n, pal) {
  const m = /^(.*?)([0-9])$/.exec(key);
  if (!m) return key;
  let t = Number(m[2]) + n;
  while (t > 1 && pal && !pal[m[1] + t]) t--;
  return m[1] + Math.max(1, t);
}

// ---- curves ----------------------------------------------------------------------------------
// a smooth line through the points (Catmull-Rom), with its length measured
function curve(pts, dense = 14) {
  const out = [];
  if (pts.length === 2) { const n = 40; for (let i = 0; i <= n; i++) out.push([0, 1].map((k) => pts[0][k] + ((pts[1][k] - pts[0][k]) * i) / n)); }
  else for (let i = 0; i < pts.length - 1; i++) {
    const p0 = pts[i - 1] || pts[i].map((v, k) => 2 * v - pts[i + 1][k]), p1 = pts[i], p2 = pts[i + 1], p3 = pts[i + 2] || p2.map((v, k) => 2 * v - p1[k]);
    for (let j = i ? 1 : 0; j <= dense; j++) {
      const t = j / dense;
      out.push([0, 1].map((k) => 0.5 * (2 * p1[k] + (p2[k] - p0[k]) * t + (2 * p0[k] - 5 * p1[k] + 4 * p2[k] - p3[k]) * t * t + (3 * p1[k] - p0[k] - 3 * p2[k] + p3[k]) * t * t * t)));
    }
  }
  const at = [0];
  for (let i = 1; i < out.length; i++) at.push(at[i - 1] + Math.hypot(out[i][0] - out[i - 1][0], out[i][1] - out[i - 1][1]));
  return { p: out, at, long: at[at.length - 1] };
}
// where (u, v) falls on it: t along, d across (+ the edge side), past = beyond an end, n = its normal
function near(c, u, v) {
  let best = 1e9, r = null;
  for (let i = 1; i < c.p.length; i++) {
    const [ax, ay] = c.p[i - 1], [bx, by] = c.p[i], dx = bx - ax, dy = by - ay, l2 = dx * dx + dy * dy || 1e-9;
    const k = ((u - ax) * dx + (v - ay) * dy) / l2, q = clamp(k, 0, 1), ex = u - ax - dx * q, ey = v - ay - dy * q, m = ex * ex + ey * ey;
    if (m < best - 1e-9) {
      const l = Math.sqrt(l2), past = (i === 1 && k < 0) ? -k * l : (i === c.p.length - 1 && k > 1) ? (k - 1) * l : 0;
      best = m; r = { t: c.at[i - 1] + l * q, d: (-(u - ax) * dy + (v - ay) * dx) / l, past, n: [-dy / l, dx / l] };
    }
  }
  return r;
}
// a value along a length: a number, a table [[t, value], ...] (straight between its rows) or a function
function along(w, t) {
  if (typeof w === "number") return w;
  if (typeof w === "function") return w(t);
  if (t <= w[0][0]) return w[0][1];
  for (let i = 1; i < w.length; i++) if (t <= w[i][0]) return w[i - 1][1] + ((w[i][1] - w[i - 1][1]) * (t - w[i - 1][0])) / (w[i][0] - w[i - 1][0]);
  return w[w.length - 1][1];
}

// ---- light -----------------------------------------------------------------------------------
const L = [0.4, -0.916];                       // toward the light, in (u, v): the spine side, a little ahead
// a round surface: nu, nv the way its side faces (0..1 long), z how much of it faces us
function roundTone(nu, nv, top = 5, light = L) {
  const z = Math.sqrt(Math.max(0, 1 - nu * nu - nv * nv));
  const q = (nu * light[0] + nv * light[1]) * 0.78 + z * 0.5;
  const s = q > 0.82 ? 5 : q > 0.52 ? 4 : q > 0.18 ? 3 : q > -0.22 ? 2 : 1;
  return Math.max(1, Math.round(1 + ((s - 1) * (top - 1)) / 4));
}

const flat = (w, h, pal = null, o = {}) => forge(w, pal, { h, flat: true, up: !!o.up });

function forge(n, pal = null, o = {}) {
  const h = o.h || n;
  const s = { n, h, g: K.grid(n, h) };
  const uv = o.up ? (x, y) => [h - y - 0.5, x + 0.5] : o.flat ? (x, y) => [x + 0.5, y + 0.5]
    : (x, y) => [(x + 0.5 - (y + 0.5 - n)) / R2, (x + 0.5 + (y + 0.5 - n)) / R2];
  const xy = o.up ? (u, v) => [v - 0.5, h - u - 0.5] : o.flat ? (u, v) => [u - 0.5, v - 0.5]
    : (u, v) => [(u + v) / R2 - 0.5, n + (v - u) / R2 - 0.5];
  const light = o.up ? [0.86, -0.51] : o.flat ? [-0.51, -0.86] : L;
  s.uv = uv; s.xy = xy; s.light = light;
  const inside = (x, y) => x >= 0 && y >= 0 && x < n && y < h;

  // lays a part (fn(u, v, x, y) -> key or "") over what is there. ink: the pixels of the old parts
  // touching the new one sink to their darkest tone (a number: that many tones).
  s.lay = (fn, opt = {}) => {
    const o = K.grid(n, h);
    for (let y = 0; y < h; y++) for (let x = 0; x < n; x++) { const [u, v] = uv(x, y), k = fn(u, v, x, y); if (k) o.k[y * n + x] = k; }
    if (opt.only) for (let i = 0; i < o.k.length; i++) if (!opt.only(s.g.k[i])) o.k[i] = "";
    const ink = opt.ink === undefined ? 9 : opt.ink;
    if (ink) for (let y = 0; y < h; y++) for (let x = 0; x < n; x++) {
      const i = y * n + x;
      if (o.k[i] || !s.g.k[i]) continue;
      if ([[1, 0], [-1, 0], [0, 1], [0, -1]].some(([dx, dy]) => inside(x + dx, y + dy) && o.k[(y + dy) * n + x + dx])) s.g.k[i] = typeof ink === "string" ? ink : step(s.g.k[i], -ink, pal);
    }
    if (opt.under) { for (let i = 0; i < o.k.length; i++) if (o.k[i] && !s.g.k[i]) s.g.k[i] = o.k[i]; }
    else s.g = K.over(s.g, o);
    return s;
  };

  // a blade: path (points it runs through), wide = [spine side, edge side], each along its length;
  // skin({ t, d, a, b, long, u, v, x, y }) -> key, a and b the two widths there, d from -a to +b
  s.blade = ({ path, wide, skin, ...opt }) => {
    const c = curve(path);
    return s.lay((u, v, x, y) => {
      const q = near(c, u, v);
      if (q.past > 0.36) return "";
      const a = along(wide[0], q.t), b = along(wide[1], q.t);
      if (a + b <= 0 || q.d < -a - 0.02 || q.d > b + 0.02) return "";
      return skin({ t: q.t, d: q.d, a, b, long: c.long, u, v, x, y });
    }, opt);
  };

  // a round bar (a guard's arm, a horn, a grip): r a number or [[t, r], ...]; mat a material letter or
  // a function ({ t, d, r, tone, long }) -> key
  s.tube = (path, r, mat, opt = {}) => {
    const c = curve(path);
    return s.lay((u, v) => {
      const q = near(c, u, v), rr = along(r, q.t);
      const far = Math.hypot(q.d, q.past);
      if (far > rr + 0.02 || rr <= 0) return "";
      const f = clamp(q.d / Math.max(rr, 0.7), -1, 1), tone = roundTone(q.n[0] * f, q.n[1] * f, opt.top || 5, light);
      return typeof mat === "function" ? mat({ t: q.t, d: q.d, r: rr, tone, long: c.long }) : mat + tone;
    }, opt);
  };

  // (a ball, or an egg: s.oval has its two half measures; bulge: how round it stands, 1 a ball, 0 a coin)
  s.ball = (u0, v0, r, mat, opt = {}) => s.oval(u0, v0, r, r, mat, opt);
  s.oval = (u0, v0, ru, rv, mat, opt = {}) => s.lay((u, v) => {
    const du = (u - u0) / ru, dv = (v - v0) / rv, m = Math.hypot(du, dv), k = opt.bulge === undefined ? 1 : opt.bulge;
    if (m > 1.001) return "";
    const tone = roundTone(du * k, dv * k, opt.top || 5, light);
    return typeof mat === "function" ? mat({ du, dv, m, tone, u, v }) : mat + tone;
  }, opt);

  // a flat plate cut to a polygon, its rim bevelled: the side a rim faces gives its tone.
  // face: the flat's tone, or a function ({ u, v, x, y, deep }) -> key (deep = how far in from the rim)
  s.plate = (pts, mat, opt = {}) => {
    const wide = opt.bevel === undefined ? 1 : opt.bevel, face = opt.face === undefined ? 3 : opt.face, tones = opt.tones || [5, 4, 2, 1];
    return s.lay((u, v, x, y) => {
      let inP = false, best = 1e9, nm = null;
      let area = 0;
      for (let i = 0, j = pts.length - 1; i < pts.length; j = i++) area += pts[j][0] * pts[i][1] - pts[i][0] * pts[j][1];
      for (let i = 0, j = pts.length - 1; i < pts.length; j = i++) {
        const [ax, ay] = pts[j], [bx, by] = pts[i], dx = bx - ax, dy = by - ay, l = Math.hypot(dx, dy) || 1e-9;
        if (ay > v !== by > v && u < ((bx - ax) * (v - ay)) / (by - ay) + ax) inP = !inP;
        const q = clamp(((u - ax) * dx + (v - ay) * dy) / (l * l), 0, 1), m = Math.hypot(u - ax - dx * q, v - ay - dy * q);
        if (m < best - 1e-6) { best = m; nm = area > 0 ? [dy / l, -dx / l] : [-dy / l, dx / l]; }
      }
      if (!inP) return "";
      if (best < wide) { const q = nm[0] * light[0] + nm[1] * light[1]; return mat + (q > 0.55 ? tones[0] : q > 0 ? tones[1] : q > -0.55 ? tones[2] : tones[3]); }
      return typeof face === "function" ? face({ u, v, x, y, deep: best }) : mat + face;
    }, opt);
  };

  // a line one pixel wide through points, corner to corner; only over what is already drawn unless free
  s.stroke = (pts, key, opt = {}) => {
    for (let i = 1; i < pts.length; i++) {
      const [x0, y0] = xy(...pts[i - 1]).map(Math.round), [x1, y1] = xy(...pts[i]).map(Math.round);
      const m = Math.max(Math.abs(x1 - x0), Math.abs(y1 - y0));
      for (let j = 0; j <= m; j++) {
        const x = Math.round(x0 + ((x1 - x0) * j) / Math.max(1, m)), y = Math.round(y0 + ((y1 - y0) * j) / Math.max(1, m));
        if (inside(x, y) && (opt.free || s.g.k[y * n + x])) s.g.k[y * n + x] = typeof key === "function" ? key(j, m) : key;
      }
    }
    return s;
  };
  s.dot = (u, v, key, opt = {}) => { const [x, y] = xy(u, v).map(Math.round); if (inside(x, y) && (opt.free || s.g.k[y * n + x])) s.g.k[y * n + x] = key; return s; };
  s.at = (x, y, key) => { K.put(s.g, x, y, key); return s; };
  return s;
}

// ---- skins -----------------------------------------------------------------------------------
// Forged metal: a lit face and a shaded one either side of a ridge, a whetted edge, and light that
// breaks across the blade in slanted bands (`flash`: [[where, wide], ...]), as polished steel does.
//   ridge: where the two faces meet, as d.  edges: 0 none, 1 the edge side, 2 both (double-edged)
function metal(m, o = {}) {
  const { ridge = 0, edges = 1, lit = 4, shade = 3, flash = [], dark = 2.2, edge = 6, back = 5, slant = 0.9 } = o;
  return ({ t, d, a, b, long }) => {
    const p = t - d * slant;
    let k = d < ridge ? lit : shade;
    if (flash.some(([w, h]) => Math.abs(p - w) <= h)) k++;
    if (t < dark) k--;
    if (d > b - 0.75 && edges >= 1 && t > 1) k = edge;
    else if (d < -a + 0.75) k = edges === 2 ? edge - (t < dark ? 1 : 0) : back;
    else if (long - t < 2.2) k = Math.max(k, lit);
    return m + clamp(k, 1, 6);
  };
}
// A bound grip: turns of cord or leather lying slantwise, lit on top.
const wrap = (m, turn = 3, hi = 4, lo = 2) => ({ t, d, tone }) => {
  const k = K.mod(t + d * 0.9, turn);
  return m + clamp(k < turn * 0.36 ? lo - 1 : tone >= 4 ? hi : tone <= 2 ? lo : 3, 1, 6);
};
// How light a point of a bulging face is, for a plate's face: (u, v) from its middle, over its half measures.
const bulge = (u0, v0, ru, rv, k = 0.8, top = 5) => (u, v) => roundTone(((u - u0) / ru) * k, ((v - v0) / rv) * k, top, [-0.51, -0.86]);
module.exports = { K, bulge, forge, flat, ramp, step, curve, near, along, roundTone, metal, wrap, METAL, clamp, mod: K.mod };
