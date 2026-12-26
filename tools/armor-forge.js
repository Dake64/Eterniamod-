// tools/armor-forge.js -- the forge of the armours' second redraw (2026-12-25). armor-kit.js knows the
// game's poses and files; weapon-forge.js knows volume (tubes, balls, bevelled plates, lit from the top
// left); this joins them, and adds what the first redraw lacked beside Terraria's best armours:
//
//   * THE OUTLINE IS THE MATERIAL'S OWN DARK, not one black line round everything: gold is edged in
//     brown, blue in navy. A key "g0" is the outline of the material "g".
//   * THE BACK SHOULDER (cells (1,1) and (1,3) of the body sheet), which vanilla draws and the first
//     redraw left empty.
//   * ARMS AND LEGS WITH PLATES THAT STAND OUT: a band marked `wide` leaves the limb's own outline by a
//     pixel on each side, in every pose, so a bracer or a knee reads in the silhouette.
//   * Parts drawn as parts (a horn is a horn, not a row of letters), in the frame's own pixels:
//     u = column (0..20), v = row (0..28). The head is about u 5..14, v 4..14; the torso u 6..14, v 13..21;
//     the front shoulder u 3..8, v 11..17; the legs u 6..15, v 20..28.
//
// A set keeps the shape gen_armor_sets.js asks for (helm, torso, shoulder, backShoulder, arm, legs, cape).
"use strict";
const F = require("./weapon-forge.js");
const K = require("./armor-kit.js");
const { W, H } = K;

// ---- materials -------------------------------------------------------------------------------
const hex = (h) => [0, 2, 4].map((i) => parseInt(h.slice(i, i + 2), 16));
const mix = (a, b, t) => a.map((v, i) => Math.round(v + (b[i] - v) * t));
// mat("2A0C2E", "A82434", "FF927A") -> tones 1..6 from the shadow to the light, and 0, its outline
function mat(dark, mid, light, o = {}) {
  const d = hex(dark), m = hex(mid), l = hex(light);
  return [o.edge ? hex(o.edge) : d.map((v) => Math.round(v * 0.58)), d, mix(d, m, 0.55), m, mix(m, l, 0.5), l, mix(l, [255, 255, 255], 0.55)];
}
// palette({ s: mat(...), R: "FF2038" }): a material gives s, s0..s6; a plain colour one key
function palette(spec) {
  const p = {};
  for (const [k, v] of Object.entries(spec)) {
    if (typeof v === "string") { p[k] = hex(v); p[k + "0"] = mix(hex(v), [8, 6, 20], 0.78); continue; }
    v.forEach((c, i) => { p[k + i] = c; }); p[k] = v[3];
  }
  return p;
}
const edgeOf = (k) => k[0] + "0";

// ---- the parts armours are made of, on top of the forge's own -----------------------------------
function tools(s) {
  // the cloth or plate under everything on the chest, a belt across it, a slot of dark with a light in it
  s.fill = (k, t = 2) => s.plate([[4, 12], [16, 12], [16, 21.4], [4, 21.4]], k, { face: typeof t === "function" ? t : t, bevel: 0 });
  s.belt = (k, v = 19.4, r = 0.7) => s.tube([[4, v], [16, v]], r, k);
  s.slot = (pts, k, t = 1) => s.plate(pts, k, { face: t, bevel: 0 });
  // a horn: thick at its root, thin at its tip.  a spike: a wedge.  a leaf: a feather, a flame, a petal
  s.horn = (pts, r, k, o) => { const long = F.curve(pts).long; return s.tube(pts, [[0, r], [long * 0.6, r * 0.68], [long, 0.3]], k, o); };
  s.spike = ([bu, bv], [tu, tv], w, k, face = 4) => { const l = Math.hypot(tu - bu, tv - bv) || 1, nx = (-(tv - bv) / l) * w, ny = ((tu - bu) / l) * w; return s.plate([[bu + nx, bv + ny], [tu, tv], [bu - nx, bv - ny]], k, { face, bevel: 0.6 }); };
  s.leaf = ([bu, bv], [tu, tv], w, k, face = 4) => { const l = Math.hypot(tu - bu, tv - bv) || 1, nx = (-(tv - bv) / l) * w, ny = ((tu - bu) / l) * w, mu = bu + (tu - bu) * 0.45, mv = bv + (tv - bv) * 0.45; return s.plate([[bu + nx * 0.5, bv + ny * 0.5], [mu + nx, mv + ny], [tu, tv], [mu - nx, mv - ny], [bu - nx * 0.5, bv - ny * 0.5]], k, { face, bevel: 0.7 }); };
  // clears what is drawn inside a polygon (the opening of a hood: leave it a pixel wider, the outline takes that)
  s.cut = (pts) => { for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) { let q = false; for (let i = 0, j = pts.length - 1; i < pts.length; j = i++) { const [ax, ay] = pts[j], [bx, by] = pts[i]; if (ay > y + 0.5 !== by > y + 0.5 && x + 0.5 < ((bx - ax) * (y + 0.5 - ay)) / (by - ay) + ax) q = !q; } if (q) s.g.k[y * W + x] = ""; } return s; };
  // the open face of a hood or a cap: the player's own face shows. l, t, r, b: how far it opens
  s.face = (l = 8.6, t = 8.6, r = 15.6, b = 13.4) => s.cut([[l + 0.6, t], [r, t], [r, b], [l + 1, b], [l, b - 1.4]]);
  // a breastplate; the plates that hang from a belt; a strip of cloth in front; the two skirts of a coat
  s.chest = (k, face = 4, low = 18.6) => s.plate([[7, 13.2], [15.4, 13.2], [14.8, 16.8], [11.8, low], [8, 16.8]], k, { face, bevel: 1 });
  s.tassets = (k, v = 24, o = {}) => { s.plate([[6.6, 20.4], [10.2, 20.4], [9.6, v], [7, v - 0.9]], k, { face: o.a ?? 3, bevel: 0.8 }); return s.plate([[10.8, 20.4], [14.4, 20.4], [14.2, v - 0.9], [12, v]], k, { face: o.b ?? 4, bevel: 0.8 }); };
  s.tabard = (k, v = 25.4, w = 1.8, u = 11.5) => s.plate([[u - w, 20.4], [u + w, 20.4], [u + w - 0.2, v - 1.2], [u, v], [u - w + 0.3, v - 1.4]], k, { face: 3, bevel: 0.8 });
  s.coat = (k, v = 25.4, o = {}) => { s.plate([[6, 20], [10.2, 20], [9.4, v], [4.6, v - 0.6]], k, { face: o.a ?? 3, bevel: 0.8 }); return s.plate([[12.4, 20], [14.8, 20], [16, v - 1], [13, v]], k, { face: o.b ?? 4, bevel: 0.8 }); };
  // a ring of light or metal; a tuft of fur, feathers or flames in a row, each its own height
  s.ring = (u0, v0, r, w, k, squash = 1) => s.lay((u, v) => { const q = Math.hypot(u - u0, (v - v0) / squash); return Math.abs(q - r) > w ? "" : typeof k === "function" ? k({ u, v }) : k; });
  s.tufts = (list, k, w = 1, face = 4) => { for (const [a, b, ww] of list) s.leaf(a, b, ww || w, k, face); return s; };
  // the same key on several points; a row of them
  s.dots = (k, ...pts) => { for (const [u, v] of pts) s.dot(u, v, k); return s; };
  return s;
}

// ---- a drawing ---------------------------------------------------------------------------------
// draw(pal, (s) => { s.ball(...); ... }, { bare: "RW" }) -> a canvas with its outline. Letters in `bare`
// are light: they cast no outline.
function draw(pal, fn, o = {}) {
  const s = tools(F.flat(W, H, pal)), bare = o.bare || "";
  fn(s);
  const c = s.g.k.slice();
  if (o.rim === false) return c;
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    if (s.g.k[y * W + x]) continue;
    for (const [dx, dy] of [[0, 1], [0, -1], [1, 0], [-1, 0]]) {
      const i = K.at(x + dx, y + dy), k = i >= 0 && s.g.k[i];
      if (k && !bare.includes(k[0])) { c[y * W + x] = edgeOf(k); break; }
    }
  }
  return c;
}

// ---- the torso: a drawing fitted to each torso cell; `over` hangs on top of it, with its own outline ----
function torso(pal, fn, over, o = {}) {
  const c0 = draw(pal, fn, { rim: false }), top = over ? draw(pal, over, o) : null;
  const near = (x, y) => {
    for (let d = 0; d < W; d++) for (const xx of [x - d, x + d]) { const i = K.at(xx, y); if (i >= 0 && c0[i]) return c0[i]; }
    return "";
  };
  return (m) => {
    const c = K.canvas();
    for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
      if (!K.has(m, x, y)) continue;
      const k = near(x, y) || near(x, y - 1) || near(x, y + 1) || Object.keys(pal)[0];
      c[K.at(x, y)] = K.edge(m, x, y) ? edgeOf(k) : k;
    }
    return top ? K.over(c, top) : c;
  };
}

// ---- limbs -------------------------------------------------------------------------------------
// Bands along a limb: [end (0..1), material, { t: [lit, body, shade], wide, seam }]. wide: the band stands
// a pixel out of the limb. seam: a dark line where it begins.
const bandAt = (bands, t) => bands.find((b) => t < b[0]) || bands[bands.length - 1];
function paintLimb(m, tOf, bands, side) {
  const c = K.canvas(), grown = [];
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    if (!K.has(m, x, y)) continue;
    const t = tOf(x, y), b = bandAt(bands, t), o = b[2] || {}, [hi, mid, lo] = o.t || [5, 3, 2], i = K.at(x, y);
    const up = !K.has(m, x, y - 1) || K.edge(m, x, y - 1), left = !K.has(m, x - 1, y) || K.edge(m, x - 1, y);
    const down = !K.has(m, x, y + 1) || K.edge(m, x, y + 1), right = !K.has(m, x + 1, y) || K.edge(m, x + 1, y);
    if (K.edge(m, x, y)) {
      const out = o.wide && (!side || side(x, y, o.wide));
      c[i] = out ? b[1] + (!K.has(m, x - 1, y) || !K.has(m, x, y - 1) ? mid + 1 : lo) : b[1] + "0";
      if (out) grown.push([x, y, b[1] + "0"]);
    } else c[i] = b[1] + (left ? hi : right ? lo : up ? hi : down ? lo : mid);
  }
  for (const [x, y, k] of grown) for (const [dx, dy] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) { const i = K.at(x + dx, y + dy); if (i >= 0 && !c[i]) c[i] = k; }
  return c;
}
// An arm in every pose: t runs from the shoulder to the fingertips.
function arm(bands, extra) {
  return (armM, handM, cell) => {
    const u = K.union(armM, handM), pts = [], hand = [];
    for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) { if (K.has(u, x, y)) pts.push([x, y]); if (K.has(handM, x, y)) hand.push([x, y]); }
    const far = (px, from) => px.reduce((a, p) => ((p[0] - from[0]) ** 2 + (p[1] - from[1]) ** 2 > (a[0] - from[0]) ** 2 + (a[1] - from[1]) ** 2 ? p : a), px[0]);
    const mid = hand.length ? [hand.reduce((s, p) => s + p[0], 0) / hand.length, hand.reduce((s, p) => s + p[1], 0) / hand.length] : pts[pts.length - 1];
    const S = far(pts, mid), T = far(pts, S), l2 = (T[0] - S[0]) ** 2 + (T[1] - S[1]) ** 2 || 1;
    const tOf = (x, y) => F.clamp(((x - S[0]) * (T[0] - S[0]) + (y - S[1]) * (T[1] - S[1])) / l2, 0, 0.999);
    // only a hand peeping out from behind the body: paint it as the limb's end
    const c = paintLimb(u, pts.length < 12 ? () => 0.99 : tOf, pts.length < 12 ? [[1, bands[bands.length - 1][1], { ...(bands[bands.length - 1][2] || {}), wide: 0 }]] : bands);
    if (extra) extra(c, { S, T, cell });
    return c;
  };
}
// The legs in every frame of the walk: t runs down each leg from its own top. wide: "front", "back" or "both".
function legs(bands, extra) {
  return (m, lum, f) => {
    const { c: lines, legs: each, box: b } = K.legBase(m, lum);
    // the dark line between the two legs belongs to neither: each leg gets its own top and bottom
    const own = new Int8Array(W * H).fill(-1);
    each.forEach((leg, n) => leg.forEach(([x, y]) => { own[K.at(x, y)] = n; }));
    const span = each.map((leg) => [Math.min(...leg.map((p) => p[1])), Math.max(...leg.map((p) => p[1]))]);
    const legOf = (x, y) => { let best = 99, n = -1; for (let yy = y - 2; yy <= y + 2; yy++) for (let xx = x - 2; xx <= x + 2; xx++) { const i = K.at(xx, yy); if (i >= 0 && own[i] >= 0) { const d = Math.abs(xx - x) + Math.abs(yy - y); if (d < best) { best = d; n = own[i]; } } } return n; };
    const tOf = (x, y) => { const n = legOf(x, y), [y0, y1] = n >= 0 && span[n][1] - span[n][0] >= 2 ? span[n] : [b.y0 + 1, b.y1 - 1]; return F.clamp((y - y0 + 0.5) / (y1 - y0 + 1), 0, 0.999); };
    const side = (x, y, w) => { if (!w) return false; const l = !K.has(m, x - 1, y), r = !K.has(m, x + 1, y); return (w !== "back" && r) || (w !== "front" && l); };
    const c = paintLimb(m, tOf, bands, side);
    for (let i = 0; i < c.length; i++) if (lines[i] === "o" && c[i] && !/0$/.test(c[i])) { const x = i % W, y = Math.floor(i / W); if (!K.edge(m, x, y)) c[i] = c[i][0] + "0"; }
    if (extra) extra(c, { legs: each, box: b, f, span });
    return c;
  };
}
// A robe's skirt over both legs. o: cloth, fold (tone steps by column), hem [material, rows], front (a key down
// the opening), feet (material), flare (pixels the hem stands out on each side), waist (material)
function skirt(o, extra) {
  return (m, lum, f) => {
    const b = K.box(m), sk = new Uint8Array(W * H), hemRows = o.hem ? o.hem[1] : 0, last = b.y1 - 1;
    const wide = [];
    for (let y = b.y0; y <= last; y++) {
      let lo = W, hi = -1;
      for (let x = 0; x < W; x++) if (K.has(m, x, y)) { lo = Math.min(lo, x); hi = Math.max(hi, x); }
      if (hi < 0) continue;
      const t = (y - b.y0) / Math.max(1, last - b.y0), fl = Math.round((o.flare || 0) * t);
      lo = Math.max(0, lo - fl); hi = Math.min(W - 1, hi + fl); wide[y] = [lo, hi];
      for (let x = lo; x <= hi; x++) if (!(o.cut && y === last && x > lo + 1 && x < hi - 1 && o.cut(x, f))) sk[K.at(x, y)] = 1;
    }
    const c = K.canvas(), feet = o.feet || o.cloth;
    for (let x = 0; x < W; x++) if (K.has(m, x, b.y1)) c[K.at(x, b.y1)] = K.has(m, x - 1, b.y1) && K.has(m, x + 1, b.y1) ? feet + "2" : feet + "0";
    for (let y = b.y0; y <= last; y++) for (let x = 0; x < W; x++) {
      if (!K.has(sk, x, y)) continue;
      const hem = o.hem && y > last - 1 - hemRows, mt = hem ? o.hem[0] : o.waist && y === b.y0 + 1 ? o.waist : o.cloth;
      if (K.edge(sk, x, y)) { c[K.at(x, y)] = mt + "0"; continue; }
      const [lo, hi] = wide[y], q = (x - lo) / Math.max(1, hi - lo), fold = (x + (f > 5 ? Math.floor(f / 2) : 0)) % 3;
      let t = q < 0.22 ? 5 : q < 0.5 ? 4 : q < 0.8 ? 3 : 2;
      if (!hem && fold === 0) t--;
      c[K.at(x, y)] = mt + Math.max(1, hem ? Math.min(5, t + 1) : t);
    }
    if (o.front) { const x = f < 0 ? 8 : o.frontX ?? 11; for (let y = b.y0 + 2; y < last - hemRows; y++) if (K.has(sk, x, y) && !K.edge(sk, x, y)) c[K.at(x, y)] = typeof o.front === "function" ? o.front(y - b.y0) : o.front; }
    if (extra) extra(c, { box: b, last, wide, f });
    return c;
  };
}

// ---- what hangs behind: a drawing per frame. fn(s, sw, f): sw(t) = how far the cloth has swung at t (0 the
// shoulders .. 1 the hem), so a cape and a banner move with the walk -------------------------------------------
const SWAY = [0, -1, -1, 0, 0, 1, 1, 0, 0, -1, -1, 0, 0, 1];
const back = (pal, fn, o) => (f) => {
  const k = f === 5 ? -2 : f >= 6 ? SWAY[(f - 6) % 14] : 0;
  return K.shift(draw(pal, (s) => fn(s, (t) => k * t, f), o), 0, K.bob(f));
};
// A cape's cloth: down from the shoulders to `long`, `wide` pixels past the back at the hem; mat its material, hem
// another for its last rows; torn: how far up its hem is torn
function cloth(s, sw, { top = 13, long = 25.4, x0 = 4, x1 = 9, wide = 3, m, hem, hemRows = 1.2, lining, torn = 0 }) {
  s.lay((u, v) => {
    const t = (v - top) / (long - top);
    if (t < 0 || t > 1) return "";
    const l = x0 - wide * t ** 1.3 + sw(t), r = x1 + sw(t) * 0.6;
    if (u < l || u > r) return "";
    if (torn && v > long - torn * [0, 0.9, 0.35, 0.65, 0.1, 1][Math.floor(u + 12) % 6]) return "";          // each column ends at its own height
    const q = (u - l) / (r - l), wave = Math.sin(q * 7.5 + t * 1.2);
    if (lining && q > 0.72) return lining + (q > 0.86 ? 1 : 2);
    const tone = F.clamp(Math.round(3.4 + wave * 1.1 - q * 1.2 + (q < 0.18 ? 0.8 : 0)), 1, 5);
    return (hem && v > long - hemRows ? hem : m) + tone;
  });
}

// ---- a whole set, as gen_armor_sets.js wants it ----------------------------------------------------
// o: names and flags; pal; bare; helm(s), torso(s), hang(s) (over the legs), shoulder(s), far(s) (the back
// shoulder), arm and legs (bands) or skirt; behind(s, sw, f) (the _Back sheet)
function set(o) {
  const b = { bare: o.bare || "" }, once = (fn) => { let c; return () => c || (c = draw(o.pal, fn, b)); };
  return {
    ...o, palette: o.pal, robe: !!o.skirt,
    helm: once(o.helm), torso: torso(o.pal, o.torso, o.hang, b), shoulder: once(o.shoulder),
    backShoulder: o.far ? once(o.far) : null, arm: arm(o.arm), legs: o.skirt ? skirt(o.skirt) : legs(o.legs),
    cape: o.behind ? back(o.pal, o.behind, b) : null,
  };
}

module.exports = { set, F, K, mat, palette, draw, torso, arm, legs, skirt, back, cloth, paintLimb, edgeOf, mix, hex };
