// CHATTERBOX -- the Gunslinger's sawn-off from the evil biomes (gold and Illegal Gun Parts), drawn a second time
// (D-078, 2026-12-24). Its two barrels end in a gold beast's head, and the mouth is the muzzle. Its frames are the
// beast (HeldFrame in its C#): the jaw shut; hungry, a mouth wide open and wet, for what comes near; firing, all
// throat; and fed, its cheeks full, its eye half shut, somebody's blood on its lip.
"use strict";
const F = require("../weapon-forge.js");
const { ramp, clamp, mod, roundTone } = F;
const UP = [-0.51, -0.86];

const palette = {
  ...ramp("g", ["5A2A18", "98601E", "D8982C", "F8D05C", "FFF6BE"]), ...ramp("m", ["1A1824", "343440", "585A6A", "8E909E", "D4D4D4"]), ...ramp("w", ["34191A", "5C2F22", "8A4C2C", "BA7840", "E8B26E"]),
  ...ramp("r", ["3E0A18", "7A1624", "BC2C34", "EC5C50", "FFA898"]), t: "D8C8A0", T: "FFF8E0", x: "120608", R: "FF4030", Y: "FFE060", O: "FF9430", W: "FFFFE8", d: "B8E8F0",
};
const W = 30, H = 19;
function draw(f) {
  const s = F.flat(W, H, palette);
  const cyl = (x0, x1, y, r, mat) => s.lay((u, v) => (u < x0 || u > x1 || Math.abs(v - y) > r ? "" : mat({ t: u - x0, tone: roundTone(0, clamp((v - y) / r, -1, 1), 5, UP) })));
  const open = [0.05, 0.62, 0.86, 0.16][f], fed = f === 3;
  s.tube([[8, 8], [5.8, 11.4], [3.4, 15.4]], [[0, 2.2], [5, 2.2], [9, 2.7]], ({ t, d, tone }) => "w" + clamp(mod(t * 1.1 + d, 2.2) < 0.7 && t > 2 ? tone - 1 : tone, 1, 5));
  s.plate([[1, 14.4], [5.4, 17.6], [4.4, 18.6], [0.6, 16]], "g", { bevel: 0.8, face: 4 });                    // the butt cap
  cyl(10, 21, 8.6, 1.9, ({ t, tone }) => "w" + clamp(mod(t, 2.4) < 0.7 ? tone - 1 : tone, 1, 5));             // the forend
  cyl(10, 21, 6.6, 1.5, ({ tone }) => "m" + tone); cyl(10, 21, 3.8, 1.5, ({ tone }) => "m" + tone);
  for (const x of [13, 17.4]) s.plate([[x, 2], [x + 1.5, 2], [x + 1.5, 8.6], [x, 8.6]], "g", { bevel: 0.6, face: 3 });
  s.plate([[5, 3.4], [7.6, 2], [11.6, 2], [11.6, 9.6], [7, 10], [5, 7]], "g", { bevel: 1.1, face: 3 });       // the breech
  s.stroke([[7.5, 5], [9, 4], [10, 6], [8.5, 7], [9.5, 8]], "g5");
  for (const x of [5.5, 8.5]) { s.dot(x, 1.5, "m4", { free: true }); s.dot(x - 1, 0.5, "m5", { free: true }); }  // two hammers
  s.stroke([[8.4, 11], [8.8, 13], [11, 13.2], [12.4, 10.6]], "g3", { free: true }); s.dot(9.5, 11.4, "g5", { free: true });
  // the head: a skull of gold on a hinge, the jaw under it
  const turn = (list, a, x0, y0) => list.map(([x, y]) => [x0 + (x - x0) * Math.cos(a) - (y - y0) * Math.sin(a), y0 + (x - x0) * Math.sin(a) + (y - y0) * Math.cos(a)]);
  const hx = 20, hy = 7, up = -open * 0.42, dn = open * 0.6;
  // the throat
  if (open > 0.1) s.lay((u, v) => { const a = Math.atan2(v - hy, u - hx - 0), r = Math.hypot(u - hx, v - hy); return r < 7.4 && u > 19 && a > up - 0.02 && a < dn + 0.02 ? (f === 2 ? (r < 2.6 ? "W" : r < 5 ? "Y" : "O") : r < 4.4 ? "x" : "r2") : ""; }, { ink: 0 });
  if (f === 1) s.tube(turn([[20.4, 7.8], [24, 8], [27.6, 7.4]], dn * 0.72, hx, hy), [[0, 1.2], [8, 0.8]], "r", { ink: 1 });   // the tongue, out
  const jaw = turn([[18.6, 7.4], [28, 7.8], [28.6, 9.4], [25, 11.4], [20, 11.4], [18, 9.6]], dn, hx, hy); s.plate(jaw, "g", { bevel: 1, face: 3 });
  for (let i = 0; i < 4; i++) { const [a, b] = turn([[21.8 + i * 1.8, 7.8]], dn, hx, hy)[0]; s.dot(a, b, "T", { free: true }); if (i % 2) s.dot(a, b - 1, "t", { free: true }); }
  const skull = turn([[17.4, 4], [19, 1.4], [23, 0.6], [25, 2.4], [29, 3.4], [29.6, 5.4], [28.4, 7.2], [18.4, 7.4]], up, hx, hy); s.plate(skull, "g", { bevel: 1.1, face: ({ u, v }) => "g" + (mod(u * 0.7 - v, 4) < 0.8 ? 2 : 3) });
  for (let i = 0; i < 4; i++) { const [a, b] = turn([[21.4 + i * 2, 7.2]], up, hx, hy)[0]; s.dot(a, b, "T", { free: true }); if (i === 3 || i === 0) s.dot(a, b + 1, "t", { free: true }); }
  const ear = turn([[17.6, 3.4], [15.4, -0.4], [20, 1.4]], up * 0.6, hx, hy); s.plate(ear, "g", { bevel: 0.8, face: 4 });
  const [ex, ey] = turn([[22.4, 3.2]], up, hx, hy)[0];
  s.oval(ex, ey, 1.6, 1.3, () => (fed ? "g2" : "x"), { ink: 0 }); s.dot(ex, ey, fed ? "x" : f === 2 ? "Y" : "R"); if (!fed) s.dot(ex + 1, ey, f === 2 ? "W" : "R"); else { s.dot(ex + 1, ey, "x"); s.dot(ex - 1, ey, "x"); }
  const [nx, ny] = turn([[28.4, 4.2]], up, hx, hy)[0]; s.dot(nx, ny, "x");
  if (f === 1) { for (const [x, y] of [[26.5, 13], [26.5, 14.4], [23.5, 13.6]]) s.dot(x, y + 0.6, "d", { free: true }); }                         // it is wet
  if (fed) { s.ball(23.6, 7.8, 2.3, "g", { ink: 1 }); s.dot(28.5, 8.5, "r4", { free: true }); s.dot(28.5, 9.5, "r3", { free: true }); s.dot(26.5, 9.5, "r4"); s.dot(27.5, 11.5, "r3", { free: true }); }
  return s.g;
}

module.exports = {
  name: "Chatterbox",
  sprites: [{ path: "Content/Items/Weapons/Ranger/Chatterbox", W: 30, H: 19, frames: 4, ticks: 6, palette, dark: "140A0A", glow: ["R", "Y", "O", "W"], bare: ["d", "Y", "O", "W"], held: { grip: [5, 11], muzzle: [28, 7] }, draw }],
};
