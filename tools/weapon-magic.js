// tools/weapon-magic.js -- the plumbing the magic arsenal's designs share (D-069, 2026-12-17): a
// staff's shaft on the lattice, a lit ball, a ring, a window round a staff's head in its own axes,
// and a tome's body as vanilla draws its books. What makes each weapon ITS weapon -- the head, the
// cover, what moves -- is drawn by its own design (tools/weapons/*Arsenal.js, MageScepters.js);
// these only save writing the same loops forty times. Not a design itself: gen_weapons.js runs only
// tools/weapons/*.js.
//
// THE FRACTIONS. Every staff puts its head (where its spell leaves it) at headOf(N) and is held at a
// fifth of its length; every tome is held at its spine and casts from its fore-edge. The C# reads
// the same fractions of the item's frame (Content/Items/HeldStaff.cs), so Item.width and
// Item.height are the frame's: change one, change both.
"use strict";
const K = require("./weapon-kit.js");

// Four tones of one material: k1 the shadow (cool) .. k4 the light (warm); k is k2.
const P4 = (k, c1, c2, c3, c4) => ({ [k]: c2, [k + "1"]: c1, [k + "2"]: c2, [k + "3"]: c3, [k + "4"]: c4 });

// A staff's head on an N x N canvas: on the axis, 71% of the way up (HeldStaff.HeadX/HeadY).
const headOf = (N) => { const cx = Math.round(N * 0.71); return [cx, N - 1 - cx]; };

// A shaft on the lattice from a0 to a1 (a: 0 at the bottom-left corner, 2N-2 at the top-right),
// |b| <= w across (w 1: two pixels thick), lit on the spine side (b < 0). bands: [[a0, a1, mat]]
// override the material over a stretch (wraps, rings, a ferrule); at(a, b) may return a key of its own.
function shaft(g, N, a0, a1, mat, o = {}) {
  const w = o.w ?? 1, bands = o.bands || [];
  for (let y = 0; y < N; y++) for (let x = 0; x < N; x++) {
    const a = x - y + (N - 1), b = x + y - (N - 1);
    if (a < a0 || a > a1 || Math.abs(b) > w) continue;
    const own = o.at ? o.at(a, b) : "";
    if (own) { K.put(g, x, y, own); continue; }
    let m = mat;
    for (const [s0, s1, sm] of bands) if (a >= s0 && a <= s1) m = sm;
    K.put(g, x, y, m + (b <= -2 ? "4" : b === -1 ? "3" : b === 0 ? "2" : "1"));
  }
}

// Every pixel within R of (cx, cy), in the staff's own axes: u along it (+ toward the head's
// point, top-right), v across it (+ toward the shaded edge, bottom-right). fn returns a key or "".
function around(g, cx, cy, R, fn) {
  for (let y = Math.floor(cy - R); y <= Math.ceil(cy + R); y++) for (let x = Math.floor(cx - R); x <= Math.ceil(cx + R); x++) {
    const dx = x + 0.5 - cx, dy = y + 0.5 - cy;
    const k = fn((dx - dy) / Math.SQRT2, (dx + dy) / Math.SQRT2, dx, dy, Math.hypot(dx, dy), x, y);
    if (k) K.put(g, x, y, k);
  }
}

// A ball of material m, lit from the top-left: tones 4 (the lit cap) .. 1 (the shade); fn(dx, dy, d, t)
// may paint a pixel its own key (an eye, a vein, a continent), t being +1 at the lit pole.
function ball(g, cx, cy, r, m, fn) {
  around(g, cx, cy, r + 1, (u, v, dx, dy, d) => {
    if (d > r) return "";
    const t = -(dx + dy) / Math.SQRT2 / r;
    const own = fn ? fn(dx, dy, d, t) : "";
    if (own) return own;
    return m + (t > 0.5 ? "4" : t > 0.02 ? "3" : t > -0.55 ? "2" : "1");
  });
}

// A ring from r0 to r1 round (cx, cy); fn(angle, d) gives each pixel's key (angle 0 = right, growing
// clockwise on screen).
function ring(g, cx, cy, r0, r1, fn) {
  around(g, cx, cy, r1 + 1, (u, v, dx, dy, d) => (d >= r0 && d <= r1 ? fn(Math.atan2(dy, dx), d) : ""));
}

// A straight run of pixels from (x0, y0) to (x1, y1); fn(x, y, i, n) gives each its key ("" skips it).
function seg(g, x0, y0, x1, y1, fn) {
  const n = Math.max(1, Math.round(Math.max(Math.abs(x1 - x0), Math.abs(y1 - y0))));
  for (let i = 0; i <= n; i++) { const x = Math.round(x0 + (x1 - x0) * i / n), y = Math.round(y0 + (y1 - y0) * i / n), k = fn(x, y, i, n); if (k) K.put(g, x, y, k); }
}

// A TOME as vanilla draws its books (the Water Bolt, the Demon Scythe): a cover turned 45 degrees --
// |a| <= A along the spine, |b| <= B across, round its centre (cx, cy) -- the PAGES showing along its
// lower-right edge and the BACK cover one pixel further, its spine along the lower-left. Materials:
// c the cover (c1..c4), p the pages (p2..p4). o.corner: a material for metal corner caps. Returns the
// grid and cover(x, y) -> the pixel's {a, b, e} on the cover (e: how deep inside, 0 at the edge) or null,
// for the design to paint its cover on.
function tome(W, H, cx, cy, A, B, o = {}) {
  const g = K.grid(W, H);
  const at = (x, y, sx = 0, sy = 0) => { const X = x - sx - cx, Y = y - sy - cy, a = X - Y, b = X + Y; return Math.abs(a) <= A && Math.abs(b) <= B ? { a, b, e: Math.min(A - Math.abs(a), B - Math.abs(b)) } : null; };
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    if (at(x, y)) continue;
    if (at(x, y, 1, 1)) { const b = x - 1 - cx + y - 1 - cy; K.put(g, x, y, b > B - 1 ? "p2" : K.mod(x + y, 2) ? "p4" : "p3"); continue; }   // the page edges
    if (at(x, y, 1, 2)) K.put(g, x, y, "c1");                                                                                         // the back cover, the spine
  }
  for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
    const c = at(x, y);
    if (!c) continue;
    const corner = o.corner && A - Math.abs(c.a) <= 2 && B - Math.abs(c.b) <= 2;
    let k;
    if (B - Math.abs(c.b) <= 1) k = c.b < 0 ? "4" : "1";             // top-left edge lit, bottom-right shaded
    else if (A - Math.abs(c.a) <= 1) k = c.a > 0 ? "3" : "1";        // top-right edge, the spine's
    else k = c.e <= 3 ? "3" : "2";                                    // the raised frame, the face
    if (corner) k = o.corner + (c.b < 0 && c.a > 0 ? "4" : c.b < 0 || c.a > 0 ? "3" : "1");
    K.put(g, x, y, (corner ? "" : "c") + k);
  }
  return { g, cover: at, cx, cy };
}

module.exports = { P4, headOf, shaft, around, ball, ring, seg, tome };
