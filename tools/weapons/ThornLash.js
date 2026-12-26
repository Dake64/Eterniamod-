// THORN LASH -- the Summoner's Jungle whip, drawn a second time (D-078, 2026-12-25): a bramble as it grows, climbing in a wave out of
// its broad leaves, with thorns as long as claws (magenta -- Snapthorn's are green) and the hornet's sting it was given for a
// tip, amber and black, a drop of venom forming on it (its recipe takes Stingers and Jungle Spores).
//   * the item, the lash (ThornWhipProjectile: vanilla's whip layout, five frames of 11x14 running down), a BARB of its right
//     click's volley (ThornLashBarb, flying right) and the caltrop it becomes where it falls (WhipMoves/ThornCaltrop is drawn in
//     code with these colours).
"use strict";
const W = require("../weapon-whip.js");
const { ramp, clamp, mod, cord, lash, slim, LINE, LW } = W;
const N = 26, MID = LW / 2, K = W.K;
const palette = {
  ...ramp("v", ["12300E", "2A5C1A", "4C8E2A", "86C846", "D4F488"]),
  ...ramp("p", ["4A1230", "962A58", "E0588E", "FFB0C8"]),
  ...ramp("w", ["3A1F1A", "643824", "935C30", "BE8846", "E8C484"]),
  ...ramp("s", ["4A2A08", "9A6414", "E0A428", "FFD85C", "FFF4B0"]),
  n: "140E08", V: "B8FF50", U: "F2FFC8", o: "0C1C08",
};
// a thorn: root, tip, how thick
const thorn = (s, x, y, X, Y, r = 1.3) => s.tube([[x, y], [(x + X) / 2 + (Y - y) * 0.12, (y + Y) / 2 - (X - x) * 0.12], [X, Y]], [[0, r], [Math.hypot(X - x, Y - y), 0.35]], ({ t, tone }) => "p" + clamp(t < 1 ? tone - 2 : tone - 1, 1, 4), { ink: 1 });

function icon(f) {
  const s = W.flat(N, N, palette), st = [0, 0.7, 1, 0.4][f];
  const wave = [[8, 18], [13, 18.4], [11, 13], [16.8, 13.2], [14.8, 7.6], [19.8, 8], [20.4, 5]];
  for (const [x, y, X, Y] of [[12.6, 17.8, 17, 19.4], [11.4, 13.2, 7.4, 10.4], [16.4, 12.8, 21, 14.2], [15.2, 7.8, 11.4, 4.8]]) thorn(s, x, y, X, Y);
  const c = cord(s, wave, [[0, 1.6], [16, 1.25], [26, 1]], ({ t, d, tone }) => "v" + clamp(tone + (mod(t - f * 6.4, 25.6) < 4 ? 1 : 0) - (mod(t + d * 0.8, 4.4) < 0.8 ? 1 : 0), 1, 5), { gap: 6 });
 
  // the sting
  s.oval(21.2, 4.4, 2.6, 2.6, ({ tone, du, dv }) => (Math.abs(du - dv - 0.1) < 0.22 ? "n" : "s" + tone)); s.tube([[22.6, 3], [25.2, 0.6]], [[0, 0.9], [3.6, 0.3]], () => "n", { ink: 0 });
  s.dot(24.5, 0.5, f === 3 ? "V" : "n", { free: true }); if (f) s.dot(25.5, 0.5 + (f === 3 ? 1 : 0), f === 2 ? "U" : "V", { free: true });
  // the grip and its leaves
  s.tube([[2.4, 23.6], [8.4, 17.6]], [[0, 1.8], [3, 1.4], [8, 1.8]], ({ t, tone }) => "w" + (mod(t, 3) < 0.8 ? 1 : tone)); s.ball(2.7, 23.3, 2.2, ({ tone, m }) => (m < 0.35 ? "w1" : "w" + tone));
  s.plate([[8.6, 17.8], [5.4, 16.4], [2.6, 12.4 + st], [7.2, 13.4]], "v", { bevel: 0.8, face: 3 }); s.stroke([[8, 17], [4, 14 + st * 0.6]], "v2");
  s.plate([[8.4, 18], [10, 20.8], [15, 23.4 - st], [13, 18.8]], "v", { bevel: 0.8, face: 4 }); s.stroke([[9, 19], [13.4, 21.8 - st * 0.6]], "v2");
  return s.g;
}

const down = (s, a, b, r, mat) => s.tube([[MID, a], [MID, b]], r, mat);
const vine = (n, thorns) => (s) => { const { x, r } = LINE[n]; for (const [v, side, l] of thorns) thorn(s, MID + side * r * 0.6, v, MID + side * (r + l), v - 2.2, 0.8);
  s.tube([[x, -4], [x, 9.4]], r, ({ t, d, tone }) => "v" + clamp(mod(t + d * 1.1, 4.4) < 1 ? tone + 1 : tone, 1, 5), { ink: 0 }); };
const frames = [
  slim(0.72, (s) => { down(s, 9, 14, 1.7, "v"); down(s, 1.4, 10, [[0, 1.7], [4, 1.4], [9, 2]], ({ t, tone }) => "w" + (mod(t, 3) < 0.8 ? 1 : tone)); s.oval(MID, 1.8, 2.5, 1.8, "w"); s.dot(5.5, 1.5, "w1");
    s.plate([[MID, 9], [3, 8.2], [0.4, 9.6], [2.6, 11.4], [MID, 12]], "v", { bevel: 0.7 }); s.plate([[MID, 9], [8, 8.2], [10.6, 9.6], [8.4, 11.4], [MID, 12]], "v", { bevel: 0.7, face: 2 }); }),
  vine(0, [[4, -1, 2], [7.6, 1, 2]]), vine(1, [[3.4, 1, 2], [7.4, -1, 2]]), vine(2, [[5, -1, 1.8]]),
  slim(0.86, (s) => { down(s, -3, 4, 1.2, "v"); s.plate([[MID, 3], [2.6, 1.6], [1.6, 3.6], [4, 5]], "v", { bevel: 0.6 }); s.plate([[MID, 3], [8.4, 1.6], [9.4, 3.6], [7, 5]], "v", { bevel: 0.6 });
    s.oval(MID, 7, 2.9, 3.2, ({ tone, dv }) => (Math.abs(dv - 0.15) < 0.16 ? "n" : "s" + tone)); s.tube([[MID, 9.6], [MID, 13.4]], [[0, 0.9], [4, 0.5]], () => "n"); s.dot(5.5, 13.5, "V", { free: true }); s.dot(5.5, 12.5, "U"); }),
];

// the barb: a stub of green vine, two hooks at its base, the thorn, its black needle and the venom on it
const BARB = [
  "..Pp.......",
  ".VvPq......",
  "vWwqqrrnnU.",
  ".vvPq......",
  "..Pp.......",
];
const MAP = { P: "p1", p: "p2", q: "p3", r: "p4", V: "v4", W: "v3", w: "v2", v: "v2", n: "n", U: "V" };

module.exports = {
  name: "ThornLash",
  sprites: [
    { path: "Content/Items/Weapons/Summoner/ThornLash", W: 26, H: 26, frames: 4, ticks: 8, palette, dark: "0A1806", glow: "VU", bare: ["n"], draw: icon },
    { path: "Content/Projectiles/Summoner/ThornWhipProjectile", W: 11, H: 70, frames: 1, palette, glow: "VU", outline: false, draw: () => lash(palette, frames) },
    { path: "Content/Projectiles/Summoner/ThornLashBarb", W: 11, H: 5, frames: 1, palette, dark: "0A1806", glow: "VU", draw: () => K.pic(BARB, MAP) },
  ],
};
