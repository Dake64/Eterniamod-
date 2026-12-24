// Thornrender -- a briar grown into a blade (D-069, reforged in D-078). Two living stems wound round
// each other to a point, a long thorn at every turn, raked forward; a wild rose open at the guard with
// two leaves for quillons; a green vine for a grip. A bead of amber sap gathers on a thorn and falls.
// Light from the top-left: the spine side (low v).
"use strict";
const F = require("../weapon-forge.js");
const N = 34;

const palette = {
  ...F.ramp("b", ["2A1A1E", "523426", "84583A", "B4885A", "DEBE8C"]),              // the bark
  ...F.ramp("t", ["6E4632", "B08A5E", "E8D4A4", "FFF8DC"]),                        // thorns
  ...F.ramp("g", ["12302A", "245A30", "46902E", "86C440", "CCEC7C"]),              // green
  ...F.ramp("r", ["4C0C26", "8E1636", "CE2C48", "F4646A", "FFB0A0"]),              // the rose
  Y: "FFE070", A: "FFB030",                                                       // its heart, the sap (glow)
};
const FROM = 16, LONG = 29.4, TURN = 11.4;
const amp = (t) => 2.1 * Math.min(1, (LONG - t) / 11);
const strand = (k) => { const p = []; for (let i = 0; i <= 26; i++) { const t = (LONG * i) / 26; p.push([FROM + t, k * amp(t) * Math.sin((t / TURN) * Math.PI)]); } return p; };

function draw(f) {
  const s = F.forge(N, palette);
  // the grip: a vine, its root the pommel
  s.tube([[2.6, 0], [15, 0]], 1.3, ({ t, d, tone }) => (F.mod(t + d * 1.2, 3.4) < 0.9 ? "g1" : "g" + tone));
  s.ball(4, 0, 1.9, "b");
  // the thorns, one at each turn and one between, on alternate sides
  for (let i = 0; i < 6; i++) {
    const t = 4.6 + i * 4, k = i % 2 ? -1 : 1, base = k * (0.9 + amp(t) * 0.7), l = 4.4 - i * 0.35;
    s.tube([[FROM + t - 1, base * 0.6], [FROM + t + 0.6, base + k * l * 0.5], [FROM + t + 3, base + k * l * 0.85]], [[0, 1.6], [l * 0.6, 0.9], [l * 1.25, 0.25]], "t", { ink: 0 });
  }
  // the stems: over and under
  const A = strand(1), B = strand(-1), r = [[0, 1.75], [18, 1.5], [26, 1.1], [31, 0.4]];
  s.tube(B, r, "b", { ink: 9 });
  s.tube(A, r, "b", { ink: 9 });
  const back = F.curve(B);                                                               // where B crosses over A
  s.lay((u, v) => { const q = F.near(back, u, v), t = u - FROM, w = F.mod(t / TURN, 2); if (w < 0.62 || w > 1.38 || q.past > 0.3 || Math.abs(q.d) > F.along(r, q.t)) return ""; const e = F.clamp(q.d / F.along(r, q.t), -1, 1); return "b" + F.roundTone(q.n[0] * e, q.n[1] * e); });
  // the leaves
  for (const k of [-1, 1]) s.blade({ path: [[15, 2.6 * k], [15.6, 6 * k], [18.6, 8.4 * k]], wide: [[[0, 0.6], [2.6, 1.5], [7, 0.1]], [[0, 0.6], [2.6, 1.5], [7, 0.1]]], skin: ({ d }) => (Math.abs(d) < 0.4 ? "g2" : d * -k * -1 < 0 === (k < 0) ? "g4" : "g3") });
  // the rose: five petals round a folded heart
  for (let i = 0; i < 5; i++) { const q = 0.5 + (i * Math.PI * 2) / 5; s.ball(15.4 + Math.cos(q) * 2.5, Math.sin(q) * 2.5, 2.05, "r", { ink: 2 }); }
  s.ball(15.4, 0, 2.1, ({ tone }) => "r" + Math.max(1, tone - 1), { ink: 1 });
  s.ball(15.4, 0, 1.05, ({ dv }) => (dv < 0.1 ? "Y" : "A"), { ink: 1 });
  // the sap
  const [x, y] = s.xy(27.6, 5).map(Math.round);
  if (f === 0) s.at(x, y, "A"); if (f === 1) { s.at(x, y, "Y"); s.at(x, y + 1, "A"); } if (f === 2) s.at(x, y + 3, "A"); if (f === 3) s.at(x, y + 6, "A");
  return s.g;
}

module.exports = {
  name: "Thornrender",
  sprites: [{ path: "Content/Items/Weapons/Warrior/Thornrender", W: N, H: N, frames: 4, ticks: 8, palette, dark: "120A12", rim: [0.6, 0.78], glow: "YA", draw }],
};
