"use strict";
// tools/beasts/kit.js -- how the great beasts are drawn (the Beast Tamer's, 2026-12-26). A beast is painted on a
// canvas of ART pixels (each one becomes a 2x2 block in the game, D-028), facing LEFT as vanilla's sheets do, part by
// part from the back to the front. Every part is lit from the top left, throws a small shadow on what is behind it, has a dark line where it
// lies on another, and ink() puts the black outline round the whole. It is one of:
//
//   tube(spine, o)    a neck, a tail, a leg, a body: points [x, y, radius] joined by a smooth curve. It can wear
//                     scales, a belly of another colour with its plates, stripes and rings
//   shape(points, o)  anything flat: a plate, a horn, a claw, a jaw. o.smooth rounds it
//   wing(o)           arm, fingers and the skin between them, torn or whole
//   crest(...)        a row of spikes, plates or quills along a spine
//   scutes(...)       big plates that overlap, each of its own size, lit along the ridge, with another colour at the tip
//   coat(...)         fur or feathers in rows, tuft over tuft
//   teeth(...)        a row of teeth along a lip
//
// Colours are ramps, dark to light, turning cool in the shade and warm in the light (ramp()).
//
// A beast MOVES by being painted again: c.move({ at, r, sx, sy, dx, dy }, () => ...) turns, stretches and shifts what is
// painted inside it, about a joint, and every pixel is worked out in its new place (nothing drawn is ever rotated, so a wing
// at any angle has clean edges and one black line). view(s, pad, draw) paints the whole thing s times its size, with room round it.
const P = require("C:/Users/USUARIO/.claude/skills/codixel/core/pixel.js");

const hex = (h) => [parseInt(h.slice(1, 3), 16), parseInt(h.slice(3, 5), 16), parseInt(h.slice(5, 7), 16)];
const mix = (a, b, t) => a.map((v, i) => Math.round(v + (b[i] - v) * t));
// n tones through the given stops
function ramp(stops, n = 7) {
  const s = stops.map((q) => (typeof q === "string" ? hex(q) : q)), out = [];
  for (let i = 0; i < n; i++) { const t = (i / (n - 1)) * (s.length - 1), k = Math.min(s.length - 2, Math.floor(t)); out.push(mix(s[k], s[k + 1], t - k)); }
  return out;
}
const LIGHT = (() => { const l = [-0.5, -0.74, 0.5], n = Math.hypot(...l); return l.map((v) => v / n); })();
const hash = (x, y, s = 1) => { let h = (x * 374761393 + y * 668265263 + s * 982451653) | 0; h = Math.imul(h ^ (h >>> 13), 1274126177); return ((h ^ (h >>> 16)) >>> 0) / 4294967296; };

// a smooth curve through the points (any number of values each)
function curve(pts, step = 0.5, closed = false) {
  const out = [], n = pts.length, at = (i) => (closed ? pts[(i + n * 2) % n] : pts[Math.max(0, Math.min(n - 1, i))]);
  for (let i = 0; i < (closed ? n : n - 1); i++) {
    const a = at(i - 1), b = at(i), c = at(i + 1), d = at(i + 2), len = Math.max(1, Math.ceil(Math.hypot(c[0] - b[0], c[1] - b[1]) / step));
    for (let j = 0; j < len; j++) {
      const t = j / len, t2 = t * t, t3 = t2 * t;
      out.push(b.map((v, k) => 0.5 * (2 * v + (c[k] - a[k]) * t + (2 * a[k] - 5 * v + 4 * c[k] - d[k]) * t2 + (3 * v - a[k] - 3 * c[k] + d[k]) * t3)));
    }
  }
  if (!closed) out.push(pts[n - 1].slice());
  return out;
}

// more light in the lights, more dark in the darks
const punch = (l) => { const k = l < 0.5 ? 2 * l * l : 1 - 2 * (1 - l) * (1 - l); return l * 0.45 + k * 0.55; };
// stripes that come down from the back and end in a point: how deep inside one we are (0 = outside)
const tiger = (u, v, every, wide, reach = 0.4, seed = 1) => { const k = Math.floor(u / every), c = (k + 0.5 + (hash(k, seed) - 0.5) * 0.5) * every + (v + 1) * 2.5, w = wide * (0.7 + 0.6 * hash(k, seed + 7)) * (1 - (v + 1) / (1 + reach + (hash(k, seed + 3) - 0.5) * 0.5)); return Math.max(0, w - Math.abs(u - c)); };

let VIEW = null;
function view(s, pad, draw) { VIEW = { s, pad }; try { return draw(); } finally { VIEW = null; } }

class Canvas {
  constructor(w, h) {
    if (VIEW) { const { s, pad } = VIEW; w = Math.ceil((w + pad * 2) * s); h = Math.ceil((h + pad * 2) * s); this.M = [s, 0, 0, s, pad * s, pad * s]; this.s = s; } else { this.M = null; this.s = 1; }
    this.w = w; this.h = h; this.c = new Array(w * h).fill(null); this.glow = new Array(w * h).fill(null); this.dim = 1;
  }

  // Paints what fn paints turned r degrees (clockwise), stretched sx, sy and shifted dx, dy about the joint `at`. Joints inside joints add up.
  move(o, fn) {
    const old = this.M, m = old || [1, 0, 0, 1, 0, 0], [px, py] = o.at || [0, 0], a = ((o.r || 0) * Math.PI) / 180, C = Math.cos(a), D = Math.sin(a), sx = o.sx ?? 1, sy = o.sy ?? 1;
    const q = [C * sx, D * sx, -D * sy, C * sy], tx = px + (o.dx || 0) - q[0] * px - q[2] * py, ty = py + (o.dy || 0) - q[1] * px - q[3] * py;
    this.M = [m[0] * q[0] + m[2] * q[1], m[1] * q[0] + m[3] * q[1], m[0] * q[2] + m[2] * q[3], m[1] * q[2] + m[3] * q[3], m[0] * tx + m[2] * ty + m[4], m[1] * tx + m[3] * ty + m[5]];
    try { fn(); } finally { this.M = old; }
  }
  // where a point painted here ends up, in pixels of the canvas
  to(x, y) { const m = this.M; return m ? [m[0] * x + m[2] * y + m[4], m[1] * x + m[3] * y + m[5]] : [x, y]; }
  // remembers where a point of the beast ends up (the mouth, the sting): its shots are born there
  mark(name, x, y) { (this.marks = this.marks || {})[name] = this.to(x, y); }
  index(x, y) { const [X, Y] = this.to(Math.round(x) + 0.5, Math.round(y) + 0.5), i = Math.floor(X), j = Math.floor(Y); return i < 0 || j < 0 || i >= this.w || j >= this.h ? -1 : j * this.w + i; }

  // Puts down one part: v(x, y) gives { v: 0..1, ramp } or null. Its edge is its darkest tone (its second on the lit side).
  part(box, fn, o = {}) {
    if (this.M) {
      const m = this.M, det = m[0] * m[3] - m[1] * m[2], raw = fn, c = [[box[0], box[1]], [box[2], box[1]], [box[0], box[3]], [box[2], box[3]]].map(([x, y]) => this.to(x, y));
      if (Math.abs(det) < 1e-4) return;
      box = [Math.max(-2, Math.min(...c.map((q) => q[0]))), Math.max(-2, Math.min(...c.map((q) => q[1]))), Math.min(this.w + 2, Math.max(...c.map((q) => q[0]))), Math.min(this.h + 2, Math.max(...c.map((q) => q[1])))];
      if (box[2] < box[0] || box[3] < box[1]) return;
      fn = (X, Y) => { const x = X - m[4], y = Y - m[5]; return raw((m[3] * x - m[2] * y) / det, (m[0] * y - m[1] * x) / det); };
    }
    const under = this.c.slice();
    const [x0, y0, x1, y1] = box.map(Math.floor), W = x1 - x0 + 3, H = y1 - y0 + 3, m = new Array(W * H).fill(null);
    for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) m[y * W + x] = fn(x + x0 - 1 + 0.5, y + y0 - 1 + 0.5);
    const at = (x, y) => (x < 0 || y < 0 || x >= W || y >= H ? null : m[y * W + x]);
    if (o.cast !== false) for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
      const X = x + x0 - 1, Y = y + y0 - 1, k = Y * this.w + X;
      if (m[y * W + x] || X < 0 || Y < 0 || X >= this.w || Y >= this.h || !this.c[k] || this.glow[k]) continue;
      const near = at(x - 1, y - 1) || at(x, y - 1), far = at(x - 1, y - 2) || at(x - 1, y - 3) || at(x, y - 2);
      if (near || far) this.c[k] = mix(this.c[k], [10, 6, 20], near ? 0.5 : 0.28);
    }
    const old = (X, Y) => (X < 0 || Y < 0 || X >= this.w || Y >= this.h ? null : under[Y * this.w + X]);
    for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
      const q = m[y * W + x], X = x + x0 - 1, Y = y + y0 - 1;
      if (!q || X < 0 || Y < 0 || X >= this.w || Y >= this.h) continue;
      const n = q.ramp.length;
      let i = Math.max(1, Math.min(n - 1, Math.floor(q.v * n)));
      const frac = q.v * n - Math.floor(q.v * n);
      if (o.dither && frac > 0.82 && i < n - 1 && ((X + Y) & 1)) i++;
      const inner = (!at(x - 1, y) && old(X - 1, Y)) || (!at(x + 1, y) && old(X + 1, Y)) || (!at(x, y - 1) && old(X, Y - 1)) || (!at(x, y + 1) && old(X, Y + 1));
      if (o.line !== false && !inner && (!at(x, y - 1) || !at(x - 1, y)) && i > 1 && i < n - 1) i++;       // (the light catches the edge that faces it)
      if (o.line !== false && inner) {
        const lit = (!at(x, y - 1) || !at(x - 1, y)) && at(x, y + 1) && at(x + 1, y), thin = (!at(x - 1, y) && !at(x + 1, y)) || (!at(x, y - 1) && !at(x, y + 1));
        // (something one pixel wide would be all outline: it keeps its own colour, a little darker)
        i = thin ? Math.max(1, i - 1) : lit && o.softRim !== false ? 1 : 0;
      }
      let col = q.col || q.ramp[i];
      if (this.dim !== 1) col = mix(this.haze || [14, 10, 26], col, this.dim);
      const k = Y * this.w + X;
      this.c[k] = col;
      this.glow[k] = q.glow || o.glow ? col : null;
    }
  }

  // A tube along a spine. o: ramp, belly (ramp), bellyAt (-1..1: where it starts, on the side `side`), scales (size), rings (every n),
  // stripes: [every, width, ramp], flat (how flat it is lit), gain
  tube(pts, o) {
    const s = curve(pts, 0.4), box = [1e9, 1e9, -1e9, -1e9], least = Math.max(0.3, this.s < 1 ? 0.52 / this.s : 0);     // (small, a claw's point is still a pixel)
    let u = 0;
    s.forEach((q, i) => {
      q[2] = Math.max(least, q[2]);
      const a = s[Math.max(0, i - 1)], b = s[Math.min(s.length - 1, i + 1)], l = Math.hypot(b[0] - a[0], b[1] - a[1]) || 1;
      if (i) u += Math.hypot(q[0] - s[i - 1][0], q[1] - s[i - 1][1]);
      q.t = [(b[0] - a[0]) / l, (b[1] - a[1]) / l]; q.u = u;
      box[0] = Math.min(box[0], q[0] - q[2]); box[1] = Math.min(box[1], q[1] - q[2]); box[2] = Math.max(box[2], q[0] + q[2]); box[3] = Math.max(box[3], q[1] + q[2]);
    });
    const side = o.side ?? 1, sc = o.scales || 0;
    this.part(box, (x, y) => {
      let best = null, bd = 1;
      for (const q of s) { const d = Math.hypot(x - q[0], y - q[1]) / q[2]; if (d < bd) { bd = d; best = q; } }
      if (!best) return null;
      const dx = (x - best[0]) / best[2], dy = (y - best[1]) / best[2], z = Math.sqrt(Math.max(0, 1 - dx * dx - dy * dy));
      const v = (dx * -best.t[1] + dy * best.t[0]) * side;                   // -1 the back, +1 the belly
      let lum = punch(0.14 + 0.86 * Math.max(0, dx * LIGHT[0] + dy * LIGHT[1] + z * LIGHT[2]) * (o.gain ?? 1)), r = o.ramp;
      if (dx * 0.5 + dy * 0.8 > 0.8) lum += 0.13;                             // the light the ground throws back
      const mid = lum > 0.22 && lum < 0.82;
      if (o.belly && v > (o.bellyAt ?? 0.35)) { r = o.belly; lum = 0.16 + 0.78 * z; if (Math.floor(best.u) % (o.plates || 4) === 0) lum -= 0.24; }
      else {
        if (sc && mid) { const row = Math.floor(best.u / sc), col = v * best[2] + (row & 1 ? sc / 2 : 0), fu = best.u / sc - row, fv = ((col / sc) % 1 + 1) % 1; if (fu > 0.62 || fv < 0.3) lum -= o.scaleDeep ?? 0.12; else if (fu < 0.34) lum += 0.05; }
        if (o.stripes && (best.u + (o.stripes[3] || 0) + v * (o.stripeLean ?? 2)) % o.stripes[0] < o.stripes[1] && v < 0.3) r = o.stripes[2];
        if (o.rings && Math.floor(best.u) % o.rings === 0) lum -= 0.2;
      }
      if (o.paint) { const q = o.paint(best.u / u, v, lum, best); if (q) { if (q.ramp) r = q.ramp; if (q.v !== undefined) lum = q.v; if (q.glow) return { v: lum, ramp: r, glow: true }; } }
      return { v: Math.max(0, Math.min(0.999, lum)), ramp: r };
    }, o);
    return s;
  }

  // A flat part. shade(x, y, u) -> 0..1; without one it goes from light at the top left to dark at the bottom right.
  shape(points, o) {
    const p = o.smooth ? curve(points, 0.7, true) : points, xs = p.map((q) => q[0]), ys = p.map((q) => q[1]);
    const box = [Math.min(...xs), Math.min(...ys), Math.max(...xs), Math.max(...ys)], sx = box[2] - box[0] || 1, sy = box[3] - box[1] || 1;
    const inside = (x, y) => { let c = false; for (let i = 0, j = p.length - 1; i < p.length; j = i++) if (p[i][1] > y !== p[j][1] > y && x < ((p[j][0] - p[i][0]) * (y - p[i][1])) / (p[j][1] - p[i][1]) + p[i][0]) c = !c; return c; };
    this.part(box, (x, y) => {
      if (!inside(x, y)) return null;
      const q = o.shade ? o.shade(x, y) : 0.95 - 0.35 * ((x - box[0]) / sx) - 0.5 * ((y - box[1]) / sy);
      const r = typeof q === "object" ? q : { v: q };
      return { v: Math.max(0, Math.min(0.999, r.v)), ramp: r.ramp || o.ramp, glow: r.glow || o.glow };
    }, o);
  }

  // A pointed thing from a to b, w wide at its root, bent by `bend` pixels to a side; lit along its upper edge.
  horn(a, b, w, o) {
    const mx = (a[0] + b[0]) / 2, my = (a[1] + b[1]) / 2, l = Math.hypot(b[0] - a[0], b[1] - a[1]) || 1, nx = -(b[1] - a[1]) / l, ny = (b[0] - a[0]) / l, k = o.bend || 0;
    return this.tube([[a[0], a[1], w / 2], [mx + nx * k, my + ny * k, w / 3], [b[0], b[1], 0.45]], { gain: 1.1, ...o });
  }

  // Spikes along a spine that tube() returned. o: from, to (0..1), n, len(t), w, lean (-1..1: toward its end), side (-1 = the back)
  crest(s, o) {
    const total = s[s.length - 1].u, side = o.side ?? -1;
    for (let i = 0; i < o.n; i++) {
      const t = o.n === 1 ? 0 : i / (o.n - 1), u = (o.from + (o.to - o.from) * t) * total, q = s.find((k) => k.u >= u) || s[s.length - 1];
      const nx = -q.t[1] * side, ny = q.t[0] * side, L = o.len(t), w = o.w * (o.taper ? 1 - o.taper * t : 1), bx = q[0] + nx * q[2] * (o.sink ?? 0.7), by = q[1] + ny * q[2] * (o.sink ?? 0.7);
      const tip = [bx + nx * L + q.t[0] * L * o.lean, by + ny * L + q.t[1] * L * o.lean];
      this.shape([[bx - q.t[0] * w, by - q.t[1] * w], [(bx - q.t[0] * w + tip[0]) / 2 + nx * L * 0.12, (by - q.t[1] * w + tip[1]) / 2 + ny * L * 0.12], tip, [bx + q.t[0] * w, by + q.t[1] * w]],
        { ramp: o.ramp, glow: o.glow, shade: (x, y) => { const h = ((x - bx) * nx + (y - by) * ny) / L, a = (x - bx) * q.t[0] + (y - by) * q.t[1]; return (o.base ?? 0.35) + h * (o.rise ?? 0.5) - (a > h * L * o.lean ? 0.22 : 0); } });
    }
  }

  // Plates that overlap along a spine, as crest() but big and uneven. o: from, to, n, len(t), w(t), lean, ramp, tip (ramp), tipAt, tipGlow, side, sink, seed
  scutes(s, o) {
    const total = s[s.length - 1].u, side = o.side ?? -1, list = [...Array(o.n).keys()]; if (o.back) list.reverse();
    for (const i of list) {
      const t = o.n === 1 ? 0 : i / (o.n - 1), jit = hash(i, o.seed || 1), u = (o.from + (o.to - o.from) * t) * total, q = s.find((k) => k.u >= u) || s[s.length - 1];
      const nx = -q.t[1] * side, ny = q.t[0] * side, L = o.len(t) * (o.even ? 1 : 0.74 + 0.5 * jit), w = o.w(t), sink = o.sink ?? 0.6, bx = q[0] + nx * q[2] * sink, by = q[1] + ny * q[2] * sink, T = q.t, le = o.lean;
      const on = (a, h) => [bx + T[0] * (a * w + h * L * le) + nx * h * L, by + T[1] * (a * w + h * L * le) + ny * h * L], sg = Math.sign(le) || 1;
      const pts = [on(-1 * sg, 0), on(-0.92 * sg, 0.34), on(-0.5 * sg, 0.7), on(0, 1), on(0.42 * sg, 0.62), on(0.78 * sg, 0.3), on(1 * sg, 0)];
      this.shape(pts, { ramp: o.ramp, glow: false, shade: (x, y) => {
        const h = ((x - bx) * nx + (y - by) * ny) / L, a = ((x - bx) * T[0] + (y - by) * T[1] - h * L * le) / w * sg, ridge = Math.abs(a + 0.12) < 0.16;
        let v = 0.34 + h * 0.34 + (a < -0.12 ? 0.2 : -0.16) + (ridge ? 0.16 : 0) - (o.grain ? (hash(x | 0, y | 0, 3) > 0.8 ? 0.12 : 0) : 0);
        if (o.tip && h + (hash(x | 0, i, 5) - 0.5) * 0.14 > (o.tipAt ?? 0.6)) return { v: 0.3 + (h - 0.45) * 1.2 + (a < 0 ? 0.12 : -0.12), ramp: o.tip, glow: o.tipGlow };
        return v;
      } });
    }
  }

  // Fur or feathers over a spine: rows of tufts from the belly side up. o: from, to, rows [v...], step, L, w, lean (toward the spine's end), ramp or ramp(t, v), lum(t, v)
  coat(s, o) {
    const total = s[s.length - 1].u, side = o.side ?? 1;
    o.rows.forEach((v0, r) => {
      for (let u = o.from * total + (r & 1 ? o.step / 2 : 0); u <= o.to * total; u += o.step) {
        const j = hash(Math.round(u * 3), r, o.seed || 1), q = s.find((k) => k.u >= u) || s[s.length - 1], v = v0 + (j - 0.5) * 0.12, nx = -q.t[1] * side, ny = q.t[0] * side, x = q[0] + nx * q[2] * v, y = q[1] + ny * q[2] * v;
        const L = (typeof o.L === "function" ? o.L(u / total, v0) : o.L) * (0.75 + 0.5 * j), dx0 = q.t[0] * o.lean + (o.hang ? 0 : nx * 0.5) , dy0 = q.t[1] * o.lean + (o.hang || 0) + (o.hang ? 0 : ny * 0.5), dl = Math.hypot(dx0, dy0) || 1, dx = dx0 / dl, dy = dy0 / dl, w = o.w * (0.8 + 0.4 * j), base = o.lum ? o.lum(u / total, v0) : 0.72 - (v0 + 1) * 0.24;
        const rp = typeof o.ramp === "function" ? o.ramp(u / total, v0, j) : o.ramp;
        this.shape([[x - dy * w, y + dx * w], [x + dx * L * 0.55 - dy * w * 0.8, y + dy * L * 0.55 + dx * w * 0.8], [x + dx * L, y + dy * L], [x + dx * L * 0.5 + dy * w * 0.9, y + dy * L * 0.5 - dx * w * 0.9], [x + dy * w, y - dx * w]],
          { ramp: rp, cast: false, line: o.hard || j > (o.soft ?? 0.8), shade: (px, py) => { const h = ((px - x) * dx + (py - y) * dy) / L, a = (px - x) * -dy + (py - y) * dx, v = base - 0.26 + h * (o.rise ?? 0.42) + (a * (dx < 0 ? 1 : -1) > 0 ? 0.09 : -0.09); return o.tip && h > (o.tipAt ?? 0.68) + (j - 0.5) * 0.2 ? { v: 0.3 + (h - 0.5) + (a * (dx < 0 ? 1 : -1) > 0 ? 0.12 : -0.12), ramp: o.tip, glow: o.tipGlow } : v; } });
      }
    });
  }

  // Teeth along a lip, from a to b, pointing d (1 down, -1 up). big: which ones are fangs
  teeth(a, b, n, len, d, o = {}) {
    const r = o.ramp || TOOTH;
    for (let i = 0; i < n; i++) { const t = (i + 0.5) / n, x = a[0] + (b[0] - a[0]) * t, y = a[1] + (b[1] - a[1]) * t, big = (o.big || []).includes(i) ? 1.9 : 1, L = len * big * (0.8 + 0.4 * hash(i, o.seed || 2)), w = (o.w || 1.2) * (big > 1 ? 1.4 : 1);
      this.shape([[x - w, y - d * 0.6], [x + w, y - d * 0.6], [x + (o.lean ?? 0.5), y + d * L]], { ramp: r, cast: false, shade: (px) => (px < x ? 0.95 : 0.6) }); }
  }

  // A leg that walks on its toes: hip, knee, ankle, foot. r: [thigh, knee, ankle]. o: ramp, belly, paint, claw, toe (how long), over(spine) to lay fur or plates on the thigh
  // o.step [dx, dy]: where the foot goes in a stride; the knee and the ankle follow it.
  leg(hip, knee, ankle, foot, r, o) {
    if (o.step) { const [dx, dy] = o.step; knee = [knee[0] + dx * 0.42, knee[1] + dy * 0.45]; ankle = [ankle[0] + dx * 0.86 + (dy < 0 ? -dy * 0.25 : 0), ankle[1] + dy * 0.95]; foot = [foot[0] + dx, foot[1] + dy]; }
    const pt = { ramp: o.ramp, scales: o.scales ?? 3, paint: o.paint, belly: o.belly, bellyAt: 0.55, side: o.side ?? 1, plates: 4, gain: o.gain ?? 0.84 };
    this.tube([[ankle[0], ankle[1], r[2] * 1.15], [(ankle[0] + foot[0]) / 2 + 0.5, (ankle[1] + foot[1]) / 2, r[2] * 0.9], [foot[0], foot[1] - 2, r[2] * 1.05]], pt);
    const F = o.toe ?? 9, claw = o.claw;
    for (const [dx, k] of [[0.55, 0.8], [-0.5, 1.12], [0, 1]]) { this.tube([[foot[0] + 1 + dx * 3, foot[1] - 2.6, r[2] * 0.85], [foot[0] - F * 0.5 * k + dx * 3, foot[1] - 2.6, r[2] * 0.7], [foot[0] - F * k + dx * 3, foot[1] - 1.2, r[2] * 0.5]], { ramp: o.ramp }); this.tube([[foot[0] - F * k + 0.6 + dx * 3, foot[1] - 2, 1.7], [foot[0] - F * k - 2.6 + dx * 3, foot[1] - 1.6, 1.2], [foot[0] - F * k - 5 + dx * 3, foot[1] + 1.6, 0.4]], { ramp: claw, gain: 1.2 }); }
    this.tube([[knee[0], knee[1], r[1]], [(knee[0] * 0.55 + ankle[0] * 0.45), knee[1] * 0.55 + ankle[1] * 0.45, r[1] * 0.92], [ankle[0], ankle[1], r[2]]], pt);
    this.tube([[ankle[0] + 1, ankle[1] - 1, 2], [ankle[0] + 5, ankle[1] - 3, 1.2], [ankle[0] + 8, ankle[1] - 7, 0.4]], { ramp: claw });
    const thigh = this.tube([[hip[0], hip[1], r[0]], [(hip[0] + knee[0]) / 2 + (o.bulge ?? 1), (hip[1] + knee[1]) / 2, r[0] * 0.86], [knee[0], knee[1], r[1] * 1.08]], pt);
    if (o.over) o.over(thigh);
  }

  // A reptile's open jaws, the hinge at (x, y), facing left; s: its size. o: ramp, belly, maw, brow (ramps), fire (a glowing ramp in the throat), eye [bright, mid, dark],
  // gape (how open: 1), snout (how long: 1), fangs (which teeth), tooth (length)
  jaws(x, y, s, o) {
    const g = o.gape ?? 1, k = o.snout ?? 1, X = (a) => x + (a < -12 ? -12 + (a + 12) * k : a) * s, U = (a, b) => [X(a), y + b * s], D = (a, b) => { const t = Math.max(0, Math.min(1, (6 - a) / 40)); return [X(a), y + (b * (1 - t) + (b * g) * t) * s - (1 - g) * 2 * t * s]; };
    this.shape([U(-34, 3), U(-20, 1), U(2, 0), D(4, 9), D(-8, 17), D(-28, 21)], { ramp: o.maw, line: false, shade: (px) => 0.2 + (x - px) * 0.008 / s });
    if (o.fire) this.shape([U(-28, 6), U(-16, 3), U(0, 2), D(2, 9), D(-10, 14), D(-24, 17)], { ramp: o.fire, glow: true, line: false, smooth: true, shade: (px, py) => 0.98 - Math.hypot(px - x + 9 * s, (py - y - 7 * s) * 1.6) * 0.03 / s });
    else this.shape([U(-24, 13), D(-14, 13), D(-2, 7), D(-4, 12), D(-14, 17), D(-26, 19)], { ramp: o.tongue || o.maw, line: false, shade: () => 0.85 });
    this.shape([D(6, 0), D(6, 10), D(-2, 18), D(-14, 23), D(-28, 27), D(-35, 23), D(-33, 20), D(-20, 17), D(-8, 11), D(-1, 3)], { ramp: o.ramp, shade: (px, py) => 0.72 - (py - y - 8 * s) * 0.022 / s });
    this.shape([D(-34, 24), D(-22, 22), D(-8, 18), D(2, 12), D(-3, 19), D(-14, 24), D(-28, 28)], { ramp: o.belly, shade: (px, py) => 0.75 - (py - y - 12 * s) * 0.025 / s, line: false });
    this.teeth(D(-31, 21), D(-8, 12), 7, (o.tooth ?? 4) * s, -1, { big: [0, 3], w: 1.35 * s });
    this.shape([U(-42, 7), U(-43, 0), U(-41, -5), U(-36, -9), U(-30, -9), U(-24, -8), U(-17, -13), U(-9, -18), U(1, -17), U(9, -9), U(9, 2), U(3, 6), U(-4, 2), U(-12, 0), U(-22, 3), U(-30, 1), U(-37, 3), U(-40, 8)], { ramp: o.ramp, shade: (px, py) => { const a = (px - x) / s, b = (py - y) / s, top = a < -24 ? -9 : a < -9 ? -8 - (a + 24) * 0.66 : -18; const q = o.skin && o.skin(a, b, px, py), v = 0.9 - (b - top) * 0.052 - (hash(px | 0, py | 0, 2) > 0.8 ? 0.1 : 0); return q ? { v, ramp: q } : v; } });
    this.shape([U(-24, -8), U(-14, -15), U(-3, -19), U(3, -15), U(-6, -11), U(-15, -7)], { ramp: o.brow, shade: (px, py) => 0.95 - (py - y + 18 * s) * 0.07 / s });
    this.teeth(U(-41, 5), U(-7, 1), 9, (o.tooth ?? 4) * 1.1 * s, 1, { big: o.fangs || [0, 2, 5], w: 1.45 * s });
    const [e1, e2, e3] = o.eye, ex = Math.round(X(-13)), ey = Math.round(y - 7 * s);
    for (const [a, b, q] of [[0, 0, e1], [1, 0, e1], [-1, 0, e2], [2, -1, e2], [3, -1, e2], [4, -2, e3], [5, -2, e3], [0, 1, e3], [1, 1, e3]]) this.dot(ex + a, ey + b, q, true);
    this.dot(X(-39), y - 3 * s, o.nostril || "#05030a"); this.dot(X(-39) + 1, y - 3 * s, o.nostril || "#05030a");
    return { U, D };
  }

  // The black line round everything, one pixel outside it (nothing round what glows on its own, like a spark)
  ink(col = "#06040c") {
    const src = this.c.slice(), g = this.glow.slice(), k = hex(col);
    for (let y = 0; y < this.h; y++) for (let x = 0; x < this.w; x++) {
      if (src[y * this.w + x]) continue;
      for (const [dx, dy] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) { const X = x + dx, Y = y + dy; if (X < 0 || Y < 0 || X >= this.w || Y >= this.h) continue; const i = Y * this.w + X; if (src[i] && !(g[i] && this.loose && this.loose.has(i))) { this.c[y * this.w + x] = k; break; } }
    }
  }
  // a light in the air: no outline
  spark(x, y, col) { const i = this.index(x, y); if (this.c[i] === null) { this.dot(x, y, col, true); (this.loose = this.loose || new Set()).add(i); } }

  // A wing of skin. shoulder, elbow, wrist; tips: the ends of its fingers, from the leading edge to the body; root: where the skin
  // meets the body. o: ramp (the skin), bone (ramp), sag (how deep the skin hangs between two fingers), veins, holes
  wing(o) {
    const { shoulder, elbow, wrist, tips, root } = o, edge = [];
    const all = [...tips, root];
    for (let i = 0; i < all.length - 1; i++) {
      const a = all[i], b = all[i + 1], m = [(a[0] + b[0]) / 2 + (wrist[0] - (a[0] + b[0]) / 2) * o.sag, (a[1] + b[1]) / 2 + (wrist[1] - (a[1] + b[1]) / 2) * o.sag];
      edge.push(a, [(a[0] * 0.55 + m[0] * 0.45), (a[1] * 0.55 + m[1] * 0.45) ], m, [(b[0] * 0.55 + m[0] * 0.45), (b[1] * 0.55 + m[1] * 0.45)]);
    }
    const poly = [shoulder, elbow, wrist, ...edge, root], reach = Math.max(...tips.map((t) => Math.hypot(t[0] - wrist[0], t[1] - wrist[1])));
    const seg = (x, y, a, b) => { const dx = b[0] - a[0], dy = b[1] - a[1], t = Math.max(0, Math.min(1, ((x - a[0]) * dx + (y - a[1]) * dy) / (dx * dx + dy * dy || 1))); return [Math.hypot(x - a[0] - dx * t, y - a[1] - dy * t), t]; };
    this.shape(poly, { ramp: o.ramp, shade: (x, y) => {
      const d = Math.min(1, Math.hypot(x - wrist[0], y - wrist[1]) / reach);
      let near = 9; for (const t of tips) near = Math.min(near, seg(x, y, wrist, t)[0]);
      let v = (o.from ?? 0.34) + (o.to ?? 0.42) * d + Math.min(near, 4) * 0.045 - (near < 1.4 ? 0.12 : 0);
      if (o.paint) { const q = o.paint(x, y, d, near, v); if (q !== undefined) return q; }
      return v;
    } });
    for (const t of [...tips].reverse()) this.tube([[wrist[0], wrist[1], o.finger ?? 1.3], [(wrist[0] + t[0]) / 2 + (o.curl ?? 1.5), (wrist[1] + t[1]) / 2 - (o.curl ?? 1.5), 1], [t[0], t[1], 0.6]], { ramp: o.bone });
    this.tube([[...shoulder, o.arm ?? 3.4], [...elbow, (o.arm ?? 3.4) * 0.78], [...wrist, (o.arm ?? 3.4) * 0.6]], { ramp: o.bone, scales: o.boneScales });
    if (o.claw) this.horn(wrist, [wrist[0] - 4, wrist[1] - 4], 2.6, { ramp: o.claw, bend: 1 });
  }

  // A wing of feathers. shoulder, elbow, wrist; n flight feathers fanned from angle a0 (the leading one, degrees, 0 = right, 90 = up) to a1,
  // their lengths through `len` (a list); ramp, tip (the colour of their last part, from tipAt), cover (the small ones near the arm)
  plumes(o) {
    const { shoulder, elbow, wrist, n } = o, D = Math.PI / 180, L = (t) => { const k = t * (o.len.length - 1), i = Math.min(o.len.length - 2, Math.floor(k)); return o.len[i] + (o.len[i + 1] - o.len[i]) * (k - i); };
    const on = (t) => { const k = t * 2; return k < 1 ? [wrist[0] + (elbow[0] - wrist[0]) * k, wrist[1] + (elbow[1] - wrist[1]) * k] : [elbow[0] + (shoulder[0] - elbow[0]) * (k - 1), elbow[1] + (shoulder[1] - elbow[1]) * (k - 1)]; };
    const row = (count, scale, w, r, tip, lift) => { for (let i = count - 1; i >= 0; i--) {
      const t = i / (count - 1), a = (o.a0 + (o.a1 - o.a0) * t) * D, b = on(t * 0.96), l = L(t) * scale, dx = Math.cos(a), dy = -Math.sin(a), nx = -dy, ny = dx, end = [b[0] + dx * l, b[1] + dy * l];
      this.shape([[b[0] - nx * w * 0.5, b[1] - ny * w * 0.5], [b[0] + dx * l * 0.55 - nx * w, b[1] + dy * l * 0.55 - ny * w], [b[0] + dx * l * 0.88 - nx * w * 0.7, b[1] + dy * l * 0.88 - ny * w * 0.7], end, [b[0] + dx * l * 0.8 + nx * w * 0.8, b[1] + dy * l * 0.8 + ny * w * 0.8], [b[0] + nx * w * 0.6, b[1] + ny * w * 0.6]],
        { ramp: r, shade: (x, y) => { const h = ((x - b[0]) * dx + (y - b[1]) * dy) / l, s = (x - b[0]) * nx + (y - b[1]) * ny, v = 0.42 + 0.34 * h - (s > 0.4 ? 0.2 : 0) + lift; return tip && h > (o.tipAt ?? 0.72) ? { v: 0.45 + (h - 0.6) * 1.1 - (s > 0.4 ? 0.18 : 0), ramp: tip, glow: o.tipGlow } : v; } });
    } };
    row(n, 1, o.w ?? 2.6, o.ramp, o.tip, 0);
    if (o.cover) { row(n - 1, 0.55, (o.w ?? 2.6) * 0.95, o.cover, null, 0.06); row(n - 2, 0.28, (o.w ?? 2.6) * 0.9, o.cover, null, 0.16); }
    this.tube([[...shoulder, o.arm ?? 3], [...elbow, (o.arm ?? 3) * 0.85], [...wrist, (o.arm ?? 3) * 0.7]], { ramp: o.cover || o.ramp, scales: 3 });
  }

  // One pixel of light, or a few in a row
  dot(x, y, col, glow) {
    const k = this.index(x, y), q = typeof col === "string" ? hex(col) : col;
    if (this.c[k] === undefined) return;
    // painted small, several dots fall on one pixel: the brightest light stays
    if (this.s < 0.8 && this.glow[k] && (!glow || q[0] + q[1] + q[2] < this.glow[k][0] + this.glow[k][1] + this.glow[k][2])) return;
    this.c[k] = q; this.glow[k] = glow ? q : null;
  }
  line(x0, y0, x1, y1, col, glow) { const n = Math.max(Math.abs(x1 - x0), Math.abs(y1 - y0), 1); for (let i = 0; i <= n; i++) this.dot(x0 + ((x1 - x0) * i) / n, y0 + ((y1 - y0) * i) / n, col, glow); }

  buf(only) { const b = new P.Buf(this.w * 2, this.h * 2), src = only === "glow" ? this.glow : this.c; for (let y = 0; y < this.h; y++) for (let x = 0; x < this.w; x++) { const q = src[y * this.w + x]; if (q) b.rect(x * 2, y * 2, x * 2 + 2, y * 2 + 2, P.rgb(...q)); } return b; }
  bounds() { let a = [1e9, 1e9, -1, -1]; this.c.forEach((q, i) => { if (!q) return; const x = i % this.w, y = Math.floor(i / this.w); a = [Math.min(a[0], x), Math.min(a[1], y), Math.max(a[2], x), Math.max(a[3], y)]; }); return a; }
}

const TOOTH = ramp(["#8a7a68", "#e8dcc0", "#fffdf0"], 5);

module.exports = { P, Canvas, view, ramp, hex, mix, hash, curve, punch, tiger, TOOTH };
