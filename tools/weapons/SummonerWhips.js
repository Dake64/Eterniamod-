// THE SUMMONER'S WHIPS, drawn a second time (D-078, 2026-12-25): every one of them its own object, with the shape of what it
// does -- a hank of rope, a lasso, a horn, two whips crossed, a snake of bone, a flail, a mechanical arm... -- where they had
// all been one coil in another colour. The icon and the lash (<Name>Projectile: vanilla's whip layout, five frames of 11x14
// running down -- the handle, three lengths from thick to thin, the tip) are drawn together, with the same materials.
// (The Thorn Lash has its own file: ThornLash.js.)
//
// On a flat sheet: u to the right, v down, light from the top left; the grip at the bottom left.
"use strict";
const W = require("../weapon-whip.js");
const { ramp, clamp, mod, cord, chain, lash, slim, LINE, roundTone, UP, LW } = W;
const TAU = Math.PI * 2, N = 26, MID = LW / 2;
const GRIP = 0.72, TIP = 0.82;                                                                          // (W.slim: how much of their width they keep)
const sprites = [];

const icon = (at, palette, o, draw) => sprites.push({ ...at, palette, dark: o.dark, glow: o.glow || "", bare: o.bare || [],
  draw: (f) => { const s = W.flat(N, N, palette); draw(s, f); return s.g; } });
const sheet = (at, palette, o, frames) => sprites.push({ ...at, palette, glow: o.glow || "", outline: false, draw: () => lash(palette, [slim(o.grip || GRIP, frames[0]), ...frames.slice(1, 4), slim(o.tip || TIP, frames[4])]) });
const free = (s, list, k) => { for (const [x, y, own] of list) s.dot(x + 0.5, y + 0.5, own || k, { free: true }); };
const ring = (cx, cy, rx, ry, a0, a1, n = 12, lean = 0) => Array.from({ length: n + 1 }, (_, i) => {
  const a = a0 + ((a1 - a0) * i) / n, x = Math.cos(a) * rx, y = Math.sin(a) * ry;
  return [cx + x * Math.cos(lean) - y * Math.sin(lean), cy + x * Math.sin(lean) + y * Math.cos(lean)];
});
const wrapped = (m, turn = 2.4, lo = 1) => ({ t, d, tone }) => m + (mod(t + d * 0.7, turn) < 0.85 ? Math.max(1, lo) : tone);
const down = (s, v0, v1, r, mat, opt = {}) => s.tube([[MID, v0], [MID, v1]], r, mat, opt);           // a bar down the lash's sheet
const run = (s, r, mat, opt = {}) => s.tube([[MID, -4], [MID, 9.4]], r, mat, { ...opt });              // a length of it, cut flat at both ends
const thin = (s, n, mat, opt = {}) => s.tube([[LINE[n].x, -4], [LINE[n].x, 9.4]], LINE[n].r, mat, { ...opt });  // the same, as thick as the lash is there (0, 1, 2)

const WOOD = ["3A1F1A", "643824", "935C30", "BE8846", "E8C484"];
const BONE = ["4E3A38", "86694F", "BCA077", "E6D6AC", "FFF8DC"];
const HIDE = ["2C1810", "56301C", "8A5228", "BC7E3E", "E8B878"];
const IRON = ["1E2030", "3A3E54", "5E667E", "929CB0", "D4DCE4"];
const GOLD = ["5C2C1A", "9A6020", "D8982E", "F8D05A", "FFF4B4"];

// ---- TRAINING WHIP -- a hank of practice rope: three long turns tied in the middle, on a turned wooden grip, and a big knot at
// its loose end, which is what must strike. The knot swings.
{ const pal = { ...ramp("r", ["3A2658", "62468C", "9070BE", "BC9CE2", "E8D8FF"]), ...ramp("w", WOOD), ...ramp("h", HIDE) };
  const twist = ({ t, d, tone }) => "r" + clamp(mod(t * 0.9 + d * 1.1, 2.6) < 0.8 ? tone - 2 : tone, 1, 5);
  icon({ path: "Content/Items/Weapons/Summoner/TrainingWhip", W: 26, H: 26, frames: 4, ticks: 9 }, pal, { dark: "1E1230" }, (s, f) => {
    const sw = [0, 1.2, 0, -1.2][f];
    cord(s, [[8.6, 17.4], [5.6, 12], [7.6, 5.4], [13.4, 1.8], [19.4, 2], [22.2, 6], [20.4, 12], [14.6, 17], [10, 17.4]], 1.1, twist, { gap: 5 });
    cord(s, [[9.6, 17], [10, 11], [13, 7], [16.6, 6.4], [17, 9.4], [14.4, 13], [10.6, 16.4]], 1.05, twist, { gap: 5 });
    cord(s, [[18.4, 13.6], [20.4, 15], [21.4 + sw * 0.4, 17.4], [20.8 + sw, 20.4]], 1, twist);
    s.ball(20.6 + sw, 21.4, 2.5, ({ u, v, tone }) => "r" + clamp(mod(u + v, 2.4) < 0.8 ? tone - 2 : tone, 1, 5));
    s.stroke([[19.6 + sw, 24], [19 + sw * 1.4, 25.4]], "r3", { free: true }); s.stroke([[21.6 + sw, 24], [22.2 + sw * 1.4, 25.4]], "r2", { free: true });
    s.tube([[5.4, 9.4], [12.6, 11.4], [19.4, 14]], [[0, 1.2], [15, 1.4]], wrapped("h", 2));             // what ties it
    s.tube([[2.4, 23.6], [9, 17]], [[0, 1.9], [2, 1.5], [7, 1.7], [9.4, 2]], ({ t, tone }) => "w" + (mod(t, 3.2) < 0.8 ? 1 : tone));
    s.ball(2.7, 23.3, 2.2, "w");
  });
  const rope = (n) => (s) => thin(s, n, ({ t, d, tone }) => "r" + clamp(mod(t + d * 1.2, 3.2) < 1 ? tone - 2 : tone, 1, 5));
  const lp = { ...pal, o: "1E1230" };
  sheet({ path: "Content/Projectiles/Summoner/TrainingWhipProjectile", W: 11, H: 70, frames: 1 }, lp, {}, [
    (s) => { down(s, 9, 14, 1.6, ({ t, d, tone }) => "r" + clamp(mod(t + d, 3) < 1 ? tone - 2 : tone, 1, 5));
      down(s, 1.4, 10, [[0, 1.9], [4, 1.7], [9, 2]], ({ t, tone }) => "w" + (mod(t, 2.9) < 0.8 ? 1 : tone)); s.oval(MID, 1.7, 2.6, 1.6, "w"); down(s, 9.6, 11, 2.1, "h"); },
    rope(0), rope(1), rope(2),
    (s) => { rope(2)(s); s.ball(MID, 7, 3, ({ u, v, tone }) => "r" + clamp(mod(u + v * 1.1, 2.6) < 0.8 ? tone - 2 : tone, 1, 5)); s.stroke([[4.4, 10], [3.6, 12.6]], "r3", { free: true }); s.stroke([[6.4, 10], [7.4, 12.6]], "r2", { free: true }); },
  ]); }

// ---- LEATHER LASH -- a lasso: a bullwhip coiled twice on its grip and, above, the noose that catches, running through its ring.
// The noose turns.
{ const pal = { ...ramp("l", ["34160E", "6A3018", "A65A2A", "D68C48", "FFC88A"]), ...ramp("h", HIDE), ...ramp("i", IRON) };
  const braid = ({ t, d, tone }) => "l" + clamp(mod(Math.floor(t / 1.3) + (d > 0 ? 1 : 0), 2) ? tone : tone - 1, 1, 5);
  icon({ path: "Content/Items/Weapons/Summoner/LeatherLash", W: 26, H: 26, frames: 4, ticks: 8 }, pal, { dark: "1E0C06" }, (s, f) => {
    const w = [5.6, 5, 3.8, 5][f], lean = [-0.3, -0.12, 0.1, 0.14][f];
    cord(s, ring(18, 7.4, w, 5, 2.2, 2.2 + TAU, 14, lean), 0.95, braid);                               // the noose
    cord(s, [[8.6, 17.6], ...ring(10.6, 13.2, 6, 5.2, 2.0, 2.0 + TAU * 1.55, 20), [15.2, 12.4]], [[0, 1.5], [40, 1.2], [60, 1]], braid, { gap: 6 });
    s.oval(14.9, 11.6, 1.7, 1.7, "i"); s.dot(14.5, 11.5, "i1");                                         // its ring
    s.tube([[2.4, 23.6], [9.2, 16.8]], [[0, 1.8], [9, 1.6]], wrapped("h", 2)); s.ball(2.6, 23.4, 2, "h"); s.tube([[8, 16.6], [9.6, 18.2]], 0.9, "i");
  });
  const plait = (n) => (s) => thin(s, n, ({ t, d, tone }) => "l" + clamp(mod(Math.floor(t / 1.6) + (d > 0 ? 1 : 0), 2) ? tone + (n ? 1 : 0) : tone - 1, 1, 5));
  sheet({ path: "Content/Projectiles/Summoner/LeatherWhipProjectile", W: 11, H: 70, frames: 1 }, { ...pal, o: "1E0C06" }, {}, [
    (s) => { down(s, 9, 14, 1.9, braid); down(s, 1.4, 10, [[0, 1.7], [9, 1.9]], wrapped("h", 2.2)); s.oval(MID, 1.6, 2.3, 1.5, "h"); down(s, 9.6, 10.4, 2.3, "i"); },
    plait(0), plait(1), plait(2),
    (s) => { plait(2)(s); s.oval(MID, 6.4, 1.9, 1.7, "h"); s.stroke([[5, 8.4], [4, 10.6], [2.5, 13]], "l4", { free: true }); s.stroke([[5.5, 8.4], [5.5, 13.5]], "l5", { free: true }); s.stroke([[6, 8.4], [7.4, 10.6], [8.5, 12.8]], "l3", { free: true }); },
  ]); }

// ---- BLOODFANG WHIP -- a spine: bone after bone strung on raw sinew in an S, and the fang it ends in, long and hooked. A drop runs
// down the fang and falls; the heart in its pommel beats.
{ const pal = { ...ramp("s", ["3E0612", "7A1024", "B81E34", "E84A50", "FFA092"]), ...ramp("b", BONE), d: "C01228", R: "FF5A68", r: "8E1626" };
  icon({ path: "Content/Items/Weapons/Summoner/BloodfangWhip", W: 26, H: 26, frames: 4, ticks: 8 }, pal, { dark: "22040C", glow: "R" }, (s, f) => {
    const path = [[8.4, 17.6], [4.8, 12.4], [6.6, 6.4], [12, 5], [14.6, 9], [14.4, 13.6], [17.6, 15.6], [21, 12.8], [21, 9.4]];
    cord(s, path, [[0, 1.5], [18, 1.2], [36, 0.9]], ({ t, tone }) => "s" + clamp(mod(t - f * 1.4, 5.6) < 1.4 ? tone + 1 : tone, 1, 5));
    chain(s, path, 3.5, (q, x, y, a, i) => { if (i < 1 || i > 9) return; const k = 1.8 - i * 0.08, nx = -Math.sin(a), ny = Math.cos(a);
      q.tube([[x - nx * k * 1.25, y - ny * k * 1.25], [x + nx * k * 1.25, y + ny * k * 1.25]], 0.95 - i * 0.03, "b", { ink: 2 }); });
    s.plate([[18.6, 9.4], [23.2, 9.4], [24, 5.6], [22.2, 2.2], [18, 0.6], [20.4, 3.6], [20, 6.4]], "b", { bevel: 1, face: 4, tones: [5, 5, 2, 2] });
    s.tube([[18.4, 9.8], [23.4, 9.8]], 1.1, "s");
    const y = [1, 3, 6, 9][f]; free(s, f === 0 ? [[17, 1, "d"], [18, 0, "s4"]] : [[16, y, "d"], [16, y + 1, "s4"]]);
    s.tube([[2.8, 23.2], [8.8, 17.2]], [[0, 1.8], [2.4, 1.4], [6, 1.4], [8.4, 2]], "b"); s.ball(2.9, 23, 2.4, "b"); s.dot(2.5, 22.5, f % 2 ? "R" : "r"); s.dot(3.5, 23.5, f % 2 ? "r" : "s1"); s.dot(2.5, 23.5, "r");
  });
  const spine = (r, bones) => (s) => { run(s, r, ({ t, tone }) => "s" + clamp(mod(t, 4) < 1 ? tone + 1 : tone, 1, 5)); for (const [v, w] of bones) { s.tube([[MID - w, v - 0.8], [MID, v], [MID + w, v - 0.8]], 0.62, "b"); s.dot(MID, v + 0.1, "b5"); } };
  sheet({ path: "Content/Projectiles/Summoner/BloodfangWhipProjectile", W: 11, H: 70, frames: 1 }, { ...pal, o: "22040C" }, { glow: "R" }, [
    (s) => { down(s, 9, 14, 1.7, "s"); down(s, 1.8, 9.4, [[0, 1.5], [4, 1.2], [8, 1.7]], "b"); s.oval(3.9, 1.7, 1.8, 1.5, "b"); s.oval(7.1, 1.7, 1.8, 1.5, "b"); s.tube([[3.4, 10], [7.6, 10]], 1.2, "b"); s.dot(5.5, 10, "R"); s.tube([[3.6, 12.8], [5.5, 13.4], [7.4, 12.8]], 0.9, "b"); },
    spine(0.7, [[2.4, 1.7], [6.2, 1.7]]), spine(0.7, [[2.4, 1], [6.2, 1]]), spine(0.6, [[2.4, 0.4], [6.2, 0.4]]),
    (s) => { run(s, 0.9, "s"); s.tube([[3, 3.6], [8, 3.6]], 1.3, "s"); s.plate([[2.6, 4.2], [8.4, 4.2], [9.4, 7.6], [8.4, 11], [5.4, 13.8], [6.4, 10.4], [5, 7.6], [3.2, 6]], "b", { bevel: 1, face: 4, tones: [5, 5, 2, 2] }); s.dot(6, 13, "d"); },
  ]); }

// ---- MOLTEN LASH -- hellstone chain: iron links thrown in a wide ring with the fire still in them, and a spiked ball. The heat goes
// round the ring and flames come off it.
{ const pal = { ...ramp("c", ["220C10", "4C201C", "7C3A28", "B4603A", "EEA06A"]), ...ramp("f", ["B02A10", "F0601A", "FFA030", "FFDC6A", "FFFCD8"]), ...ramp("i", IRON) };
  const links = (s, path, f, k = 1) => chain(s, path, 2.9 * k, (q, x, y, a, i) => {
    const hot = mod(i - f * 2, 8) < 3, m = hot ? "f" : "c", ux = Math.cos(a), uy = Math.sin(a);
    if (i % 2) q.tube([[x - ux * 1.5 * k, y - uy * 1.5 * k], [x + ux * 1.5 * k, y + uy * 1.5 * k]], 0.95 * k, m, { ink: 2 });
    else { q.lay((u, v) => { const p = (u - x) * ux + (v - y) * uy, o = -(u - x) * uy + (v - y) * ux, e = Math.hypot(p / (2.5 * k), o / (2.1 * k)); if (e > 1) return ""; const g = roundTone(((u - x) / 2.4) * 0.8, ((v - y) / 2.4) * 0.8, 5, UP); return e < 0.42 ? (hot ? "f1" : "c1") : m + g; }, { ink: 2 }); }
  });
  icon({ path: "Content/Items/Weapons/Summoner/MoltenLash", W: 26, H: 26, frames: 4, ticks: 7 }, pal, { dark: "16060A", glow: ["f2", "f3", "f4", "f5"], bare: ["f1", "f2", "f3", "f4"] }, (s, f) => {
    const R = ring(13.4, 11.4, 7.6, 7.6, 2.5, 2.5 + TAU * 0.94, 20);
    for (let i = 0; i < 7; i++) { const a = -0.3 - i * 0.62 + (f % 2) * 0.24, hot = mod(i + f, 3), r0 = 9, r1 = 9.6 + hot * 1.2, x = 13.4, y = 11.4; if (x + Math.cos(a) * r1 < 20.5 || y + Math.sin(a) * r1 > 7) s.stroke([[x + Math.cos(a) * r0, y + Math.sin(a) * r0], [x + Math.cos(a + 0.12) * r1, y + Math.sin(a + 0.12) * r1 - 0.6]], (j) => (j ? "f2" : "f3"), { free: true }); }
    links(s, R, f);
    links(s, [[7.4, 17], [10, 14.4], [15, 9.6], [18.4, 6.2]], f + 1, 0.86);
    for (const [dx, dy] of [[0, -4.6], [3.4, -3.2], [4.6, 0.2], [-3.2, -3.2], [3.2, 3.3]]) s.tube([[20.4 + dx * 0.4, 4.8 + dy * 0.4], [20.4 + dx * 0.95, 4.8 + dy * 0.95]], [[0, 1], [2.6, 0.4]], "i");
    s.ball(20.4, 4.8, 3.1, "c"); s.stroke([[18.6, 5.6], [20, 4.6], [20.6, 6], [22, 5.4]], ["f2", "f3", "f4", "f3"][f]); s.dot(20.5, 4.5, "f4");
    s.tube([[2.6, 23.4], [8, 18]], [[0, 1.9], [7.6, 1.7]], wrapped("i", 2.4)); s.ball(2.7, 23.3, 2.2, "c"); s.dot(2.5, 23.5, "f3"); s.tube([[7.2, 16.6], [9.4, 18.8]], 1.2, "c");
  });
  const face = (s, v, w, m) => s.lay((u, y) => { const e = Math.hypot((u - MID) / w, (y - v) / 2.9); if (e > 1) return ""; return e < 0.42 ? "f2" : m + roundTone(((u - MID) / w) * 0.8, ((y - v) / 2.9) * 0.8, 5, UP); }, { ink: 2 });
  const linked = (w, r) => (s) => { down(s, -3, 1.2, r, "c"); face(s, 2.8, w, "c"); down(s, 4.6, 9.2, r, ({ t, d, tone }) => (Math.abs(d) < 0.6 && t > 1.4 && t < 3.6 ? "f3" : "c" + tone)); };
  sheet({ path: "Content/Projectiles/Summoner/MoltenWhipProjectile", W: 11, H: 70, frames: 1 }, { ...pal, o: "16060A" }, { glow: ["f2", "f3", "f4", "f5"] }, [
    (s) => { down(s, 10, 14, 1.2, "c"); down(s, 1.6, 9.4, 1.8, wrapped("i", 2.4)); s.oval(MID, 1.7, 2.7, 1.6, "c"); s.dot(5.5, 1.5, "f3"); s.tube([[2.8, 10], [8.2, 10]], 1.3, "c"); s.dot(5.5, 10, "f4"); },
    linked(1.95, 1.05), linked(1.7, 0.6), linked(1.35, 0.6),
    (s) => { down(s, -3, 4, 0.9, "c"); for (const [dx, dy] of [[-4.6, 0], [4.6, 0], [-3.2, 3.6], [3.2, 3.6], [0, 5.6]]) s.tube([[MID + dx * 0.4, 7 + dy * 0.4], [MID + dx * 0.96, 7 + dy * 0.96]], [[0, 1.1], [2.8, 0.45]], "i"); s.ball(MID, 7, 3.3, "c"); s.stroke([[3.5, 7.5], [5, 6.4], [5.8, 8.6], [7.6, 7]], "f3"); s.dot(5.5, 7.5, "f4"); s.dot(5.5, 6.5, "f4"); },
  ]); }

// ---- REVENITE LASH -- a cord of green soul-metal with red stones set in it, and at its end a great hook, a crescent that holds a
// soul. The stones wake from the grip to the hook and the soul turns inside.
{ const pal = { ...ramp("g", ["0C2418", "1C4C30", "36804E", "68BC74", "C0F4AC"]), ...ramp("m", ["1A2422", "34463E", "5A7264", "92AA94", "DCEED4"]), ...ramp("r", ["5A1018", "A82430", "F05050", "FFB0A0"]), ...ramp("v", ["2E8A7C", "72E0C0", "D8FFF0"]) };
  icon({ path: "Content/Items/Weapons/Summoner/ReveniteLash", W: 26, H: 26, frames: 4, ticks: 8 }, pal, { dark: "08140E", glow: ["r3", "r4", "v1", "v2", "v3"], bare: ["v1", "v2", "v3"] }, (s, f) => {
    const c = cord(s, [[8.4, 17.6], [4.6, 12.6], [5.4, 7.6], [9.4, 6.6], [11.4, 10.4], [9.8, 14.4], [13.6, 17.6], [18.6, 16.6], [19.4, 12.8]], [[0, 1.5], [36, 1.15]], ({ t, tone }) => "g" + (mod(t, 2.6) < 0.8 ? 1 : tone), { gap: 5 });
    for (let j = 0; j < 5; j++) { const p = W.place(c, 5 + j * 7), on = mod(j - f * 1.25, 5) < 2; s.ball(p.x, p.y, 1.5, ({ tone }) => "r" + (on ? clamp(tone, 2, 4) : tone > 3 ? 2 : 1), { ink: 2 }); }
    const hx = 18.6, hy = 7.2;
    s.lay((u, v) => { const o = Math.hypot(u - hx, v - hy), q = Math.hypot(u - hx + 0.5, v - hy + 2.2); if (o > 6.3 || q < 5) return ""; return "m" + (q < 5.7 ? 5 : clamp(roundTone(((u - hx) / 6.3) * 0.8, ((v - hy) / 6.3) * 0.8, 5, UP) + 1, 1, 5)); });
    s.oval(19.2, 12.6, 1.9, 1.5, "g"); s.dot(18.5, 12.5, "r3");
    const a = (f * TAU) / 4; s.ball(18.2, 5.4, 2.4, ({ tone }) => "v" + clamp(tone - 1, 1, 3), { ink: 0 }); s.dot(17.5, 4.5, "v3");
    free(s, [[Math.round(17.7 + Math.cos(a) * 3.4), Math.round(4.6 + Math.sin(a) * 3)], [Math.round(17.7 - Math.cos(a) * 3.4), Math.round(4.6 - Math.sin(a) * 3)]], "v2");
    s.tube([[2.4, 23.6], [8.8, 17.2]], [[0, 1.6], [4, 1.5], [9, 1.9]], wrapped("m", 2.6)); s.plate([[0.6, 22.6], [3.4, 20.8], [5.2, 22.6], [3.4, 25.4], [1.4, 25]], "g", { bevel: 0.8 }); s.dot(2.5, 23.5, "r3");
  });
  const links = (n, gem) => (s) => { const r = LINE[n].r; thin(s, n, ({ t, tone }) => "g" + (mod(t, 2.9) < 0.8 ? 1 : tone)); if (gem) { s.ball(MID, 3, gem, ({ tone }) => "r" + clamp(tone, 2, 4), { ink: 3 }); s.stroke([[MID - r - 1, 6.4], [MID - r + 0.6, 7.4]], "g4", { free: true }); s.stroke([[MID + r + 0.6, 6.4], [MID + r - 0.6, 7.4]], "g3", { free: true }); } };
  sheet({ path: "Content/Projectiles/Summoner/ReveniteLashProjectile", W: 11, H: 70, frames: 1 }, { ...pal, o: "08140E" }, { glow: ["r3", "r4", "v1", "v2", "v3"], tip: 0.9 }, [
    (s) => { down(s, 1.4, 10, [[0, 1.5], [8, 1.8]], wrapped("m", 2.6)); s.plate([[2.6, 0.2], [8.4, 0.2], [7.8, 2.6], [MID, 3.8], [3.2, 2.6]], "g", { bevel: 0.8 }); s.dot(5.5, 1.5, "r3"); down(s, 10, 14, 1.8, "g"); s.plate([[2, 9.4], [9, 9.4], [7.6, 12], [3.4, 12]], "g", { bevel: 0.8 }); s.ball(MID, 10.6, 1.1, "r"); },
    links(0, 1.2), links(1, 1.1), links(2, 0.7),
    (s) => { run(s, 1.1, ({ t, tone }) => "g" + tone); s.tube([[MID, 4], [3, 6], [2, 9], [3, 11.8], [5.5, 13]], [[0, 1.3], [11, 0.6]], "m"); s.tube([[MID, 4], [8, 6], [9, 9], [8.4, 11]], [[0, 1.3], [8, 0.6]], "m"); s.ball(5.6, 8.6, 1.8, ({ tone }) => "v" + clamp(tone - 1, 1, 3), { ink: 0 }); },
  ]); }

// ---- NULLSTEEL LASH -- plates of void steel that go into a rift and come out of its other side as a blade: the ring in the air has
// no back. Stars drift in it.
{ const pal = { ...ramp("n", ["120C22", "2C2048", "4E3C78", "8268B4", "C8B4F0"]), ...ramp("v", ["4C1C94", "8A3CE8", "C084FF", "F0DCFF"]), k: "07040E", Z: "FFFFFF" };
  const plated = (gap) => ({ t, d, tone }) => (mod(t, gap) < 0.75 ? "n1" : mod(t, gap) < 1.6 ? "n" + clamp(tone + 1, 1, 5) : "n" + clamp(tone - (d > 0 ? 1 : 0), 1, 5));
  icon({ path: "Content/Items/Weapons/Summoner/NullsteelLash", W: 26, H: 26, frames: 4, ticks: 7 }, pal, { dark: "0A0614", glow: ["v2", "v3", "v4", "Z"], bare: ["v1", "v2", "v3", "Z"] }, (s, f) => {
    const cx = 14.2, cy = 9.4, lean = -0.75, on = (u, v) => { const x = u - cx, y = v - cy; return [x * Math.cos(lean) + y * Math.sin(lean), -x * Math.sin(lean) + y * Math.cos(lean)]; };
    s.plate([[14, 9.6], [17.4, 4.6], [25.4, 0.4], [22, 7.4], [16.8, 12]], "n", { bevel: 1.1, face: 4, tones: [5, 4, 2, 1], ink: 0 }); s.stroke([[16, 9.5], [23, 2.5]], "v3");       // what comes out
    s.lay((u, v) => { const [p, q] = on(u, v), e = Math.hypot(p / 5.4, q / 8.4), w = Math.atan2(q / 8.4, p / 5.4); return e > 1.06 ? "" : e > 0.86 ? (mod(w * 2.4 + f * 1.6, TAU) < 1.6 ? "v4" : "v3") : e > 0.7 ? "v2" : e > 0.6 ? "v1" : ""; }, { ink: 0 });
    s.lay((u, v) => { const [p, q] = on(u, v), e = Math.hypot(p / 5.4, q / 8.4); return e <= 0.6 && p < 1.2 ? "k" : ""; }, { ink: 0 });
    for (const [x, y, k] of [[12, 12, 0], [14, 7, 1], [11, 9, 2], [15, 10, 3], [12, 6, 2]]) s.dot(x + 0.5, y + 0.5, k === f ? "Z" : "v1");
    cord(s, [[8.4, 17.6], [4.4, 14.6], [3.4, 10], [6.4, 7.2], [11.6, 9.4]], [[0, 2.1], [12, 1.9], [20, 1.4]], plated(3));                                                       // what goes in
    s.tube([[2.6, 23.4], [8.6, 17.4]], [[0, 1.5], [8, 1.9]], wrapped("n", 2.2)); s.plate([[0.4, 23], [2.8, 20.6], [5.2, 23.2], [2.8, 25.6]], "n", { bevel: 0.9 }); s.dot(2.5, 23.5, "v3"); s.tube([[6.6, 16.2], [10, 19.4]], 1.1, "n"); s.dot(8.5, 17.5, "v3");
  });
  const plates = (w, n) => (s) => { run(s, 0.6, "n"); for (let i = 0; i < n; i++) { const v = 0.2 + (i * 9) / n, h = 9 / n; s.plate([[MID - w, v], [MID + w, v], [MID + w * 0.8, v + h * 0.7], [MID, v + h + 0.6], [MID - w * 0.8, v + h * 0.7]], "n", { bevel: 0.9, tones: [5, 4, 2, 1] }); s.dot(MID, v + h * 0.5, "v3"); } };
  sheet({ path: "Content/Projectiles/Summoner/NullsteelLashProjectile", W: 11, H: 70, frames: 1 }, { ...pal, o: "0A0614" }, { glow: ["v2", "v3", "v4"], tip: 0.92 }, [
    (s) => { down(s, 9.6, 14, 1.6, "n"); down(s, 1.4, 9.6, [[0, 1.5], [8, 1.8]], wrapped("n", 2.2)); s.plate([[MID, -0.4], [8, 1.6], [MID, 3.8], [3, 1.6]], "n", { bevel: 0.8 }); s.dot(5.5, 1.5, "v3"); s.plate([[1, 9.2], [10, 9.2], [8, 11.6], [3, 11.6]], "n", { bevel: 0.8 }); s.dot(5.5, 10.5, "v4"); s.dot(4.5, 10.5, "v2"); s.dot(6.5, 10.5, "v2"); },
    plates(2.1, 2), plates(1.6, 2), plates(1.1, 3),
    (s) => { run(s, 0.9, "n"); s.plate([[2.6, 2.4], [8.4, 2.4], [8.8, 6], [7.2, 10], [MID, 14], [3.8, 10], [2.2, 6]], "n", { bevel: 1.2, face: 4, tones: [5, 4, 2, 1] }); s.stroke([[5.5, 3.5], [5.5, 12.5]], "v3"); s.dot(5.5, 4.5, "v4"); },
  ]); }

// ---- BEASTCALLER WHIP -- a hunting horn with a lash: the horn, banded in bronze, is what the hand holds, and the braided hide hangs
// from its ring and ends in three claws. It calls: rings of green breath leave its mouth.
{ const pal = { ...ramp("b", BONE), ...ramp("l", HIDE), ...ramp("z", ["40221C", "7A4822", "B87A30", "E8B858", "FFEEA8"]), ...ramp("c", ["2E7A30", "7CD060", "D4FFA8"]), k: "1A1010" };
  icon({ path: "Content/Items/Weapons/Summoner/BeastcallerWhip", W: 26, H: 26, frames: 4, ticks: 9 }, pal, { dark: "1C120A", glow: ["c1", "c2", "c3"], bare: ["c1", "c2", "c3"] }, (s, f) => {
    const sw = [0, 0.8, 0, -0.8][f];
    cord(s, [[7.6, 13.4], [5, 17.6], [7.4, 22], [12.4, 21.6], [14.6, 18], [18.6 + sw * 0.4, 17], [20.4 + sw, 20]], [[0, 1.5], [26, 1.1]], ({ t, d, tone }) => "l" + clamp(mod(Math.floor(t / 1.4) + (d > 0 ? 1 : 0), 2) ? tone : tone - 1, 1, 5), { gap: 5 });
    for (const [dx, dy] of [[-3, 3.4], [0.2, 4.8], [3, 3]]) s.tube([[20.4 + sw, 20.6], [20.4 + sw + dx * 0.9, 20.6 + dy * 0.5], [20.4 + sw + dx * 0.9, 20.6 + dy]], [[0, 1.2], [5, 0.5]], "b", { ink: 2 }); s.ball(20.4 + sw, 20.2, 1.6, "l");
    if (f) { const r = 2.4 + f * 1.5; s.stroke(ring(20.6, 5, r, r, -1.5, 0.1, 8), f === 1 ? "c3" : f === 2 ? "c2" : "c1", { free: true }); if (f > 1) s.stroke(ring(20.6, 5, r - 2, r - 2, -1.4, 0, 6), "c3", { free: true }); }
    s.tube([[1.6, 4.4], [2.6, 9.4], [7, 13.4], [12.6, 13], [17, 8.8]], [[0, 0.9], [6, 1.5], [14, 2.6], [23, 4]], ({ t, d, tone, long }) => (t > long - 2.4 || t < 1.6 || Math.abs(t - 8.4) < 0.9 || Math.abs(t - 14.4) < 0.9 ? "z" : "b") + clamp(tone + (mod(t * 0.55, 2.4) < 0.4 ? -1 : 0), 1, 5));
    s.lay((u, v) => { const x = u - 18.4, y = v - 7, p = (x + y * 0.9) * 0.74, q = (x * 0.9 - y) * 0.74, e = Math.hypot(p / 5, q / 2.4); return e > 1 ? "" : e > 0.66 ? (p < 0 ? "z5" : "z3") : q < -0.4 ? "k" : "b1"; });
    s.ball(7.4, 14.4, 1.3, "z"); s.dot(7.5, 14.5, f % 2 ? "c3" : "c1");
  });
  const hide = (n, tufts) => (s) => { const r = LINE[n].r; thin(s, n, ({ t, d, tone }) => "l" + clamp(mod(Math.floor(t / 1.6) + (d > 0 ? 1 : 0), 2) ? tone : tone - 1, 1, 5)); if (tufts) { s.tube([[MID - r, 2.6], [MID + r, 3.6]], 0.6, "z", { ink: 2 }); s.dot(5.5, 3.5, "c2"); } };
  sheet({ path: "Content/Projectiles/Summoner/BeastcallerWhipProjectile", W: 11, H: 70, frames: 1 }, { ...pal, o: "1C120A" }, { glow: ["c1", "c2", "c3"] }, [
    (s) => { down(s, 1, 10.4, [[0, 1.1], [5, 1.9], [9.4, 2.9]], ({ t, tone }) => (mod(t, 4.4) < 1.2 ? "z" : "b") + tone); s.oval(MID, 10.8, 3.4, 1.4, ({ m, tone }) => (m > 0.6 ? "z4" : "k")); down(s, 11, 14, 1.7, "l"); },
    hide(0, true), hide(1, true), hide(2),
    (s) => { hide(2)(s); for (const dx of [-3.4, 0, 3.4]) s.tube([[MID + dx * 0.3, 5], [MID + dx, 8], [MID + dx * 1.05, 12.6 + (dx ? -1 : 0.6)]], [[0, 1.4], [8, 0.5]], "b", { ink: 2 }); s.oval(MID, 4.6, 2.6, 1.8, "l"); s.dot(5.5, 4.5, "c2"); },
  ]); }

// ---- FERAL LASH -- two whips, one for each hand, crossed and tied: hides striped like a great cat's, each curling back into a tooth.
// The tails sway against each other.
{ const pal = { ...ramp("h", ["4E1C0C", "96420E", "DC7C22", "FFB44C", "FFE8A0"]), ...ramp("k", ["120A0C", "261418", "40242A", "5E3A3C", "8A5E54"]), ...ramp("l", HIDE), ...ramp("b", BONE), Z: "FFFFFF" };
  const stripes = ({ t, d, tone, r }) => (mod(t + Math.abs(d) * 0.9, 3.6) < 1.15 && d > -r * 0.75 ? "k" + clamp(tone - 1, 1, 4) : "h" + tone);
  icon({ path: "Content/Items/Weapons/Summoner/FeralLash", W: 26, H: 26, frames: 4, ticks: 8 }, pal, { dark: "200C08", glow: "Z" }, (s, f) => {
    const sw = [0, 0.8, 0, -0.8][f];
    const one = (m) => { const X = (x) => (m ? 26 - x : x), w = m ? -sw : sw;
      cord(s, [[7, 18.6], [12, 13.6], [18, 8.4], [21.8 + w * 0.5, 4.8], [20 + w, 1.8], [16.6 + w, 2.4], [16.8 + w, 5]].map(([x, y]) => [X(x), y]), [[0, 1.8], [18, 1.5], [30, 0.9]], stripes);
      s.plate([[15.8 + w, 4.6], [18.2 + w, 4.6], [17.6 + w, 8.8]].map(([x, y]) => [X(x), y]), "b", { bevel: 0.6, face: 5 });
      s.tube([[X(2.4), 23.4], [X(7.6), 18.2]], [[0, 1.8], [7, 1.6]], wrapped("l", 2.2)); s.ball(X(2.6), 23.2, 2.1, "b"); s.tube([[X(6.2), 17], [X(8.8), 19.6]], 0.9, "b"); };
    one(true); one(false);
    s.dot(f === 1 ? 17.5 : 9.5, 5.5, f % 2 ? "Z" : "b5"); s.dot(f === 3 ? 8.5 : 16.5, 5.5, f % 2 ? "Z" : "b5");
  });
  const fur = (n) => (s) => thin(s, n, ({ t, d, r, tone }) => (mod(t + Math.abs(d) * 0.8, 4.6) < 1.5 && d > -r * 0.8 ? "k" + clamp(tone - 1, 1, 4) : "h" + tone));
  sheet({ path: "Content/Projectiles/Summoner/FeralWhipProjectile", W: 11, H: 70, frames: 1 }, { ...pal, o: "200C08" }, {}, [
    (s) => { down(s, 9, 14, 1.7, stripes); down(s, 1.4, 10, [[0, 1.6], [9, 1.8]], wrapped("l", 2.2)); s.ball(MID, 1.8, 2.2, "b"); s.tube([[2.8, 10], [8.2, 10]], 1, "b"); },
    fur(0), fur(1), fur(2),
    (s) => { fur(2)(s); s.oval(MID, 4.8, 2.4, 2.2, "h"); s.plate([[3.4, 5.4], [8, 5.4], [8.2, 9], [6.6, 13.8], [5.4, 10.4], [3.4, 8]], "b", { bevel: 0.9, face: 4, tones: [5, 5, 3, 2] }); },
  ]); }

// ---- SAVAGE LASH -- it coils: plates of bone bound in green sinew, wound turn on turn like a python on its grip, and the jaws at
// the top that open. Poison drips from them.
{ const pal = { ...ramp("b", BONE), ...ramp("g", ["10280E", "2C5C1C", "4E9A2C", "8CD848", "DCFF9C"]), ...ramp("o", ["4A1C0C", "94400E", "D87820", "FFB850", "FFE8A8"]), P: "B4FF50", p: "5AC028", x: "2A0A0A", E: "FFE040" };
  const plate = ({ t, d, r, tone }) => { const q = mod(t, 3.2); return q < 0.9 ? "g" + clamp(tone, 1, 4) : d > r * 0.55 ? "b" + clamp(tone - 1, 1, 5) : "b" + clamp(tone + (q < 1.7 ? 1 : 0), 1, 5); };
  icon({ path: "Content/Items/Weapons/Summoner/SavageLash", W: 26, H: 26, frames: 4, ticks: 7 }, pal, { dark: "1E1008", glow: ["P", "E"] }, (s, f) => {
    const sq = [0, 0.4, 0.8, 0.4][f], turns = [];
    for (let i = 0; i <= 34; i++) { const a = 2.6 - (i / 34) * TAU * 3.05, k = i / 34; turns.push([13.6 + Math.cos(a) * (8.6 - k * 4.2 - sq * 0.6), 18.6 - k * 9.4 + Math.sin(a) * (3 - k * 0.9)]); }
    s.tube([[2.4, 24], [9, 18.6]], [[0, 1.8], [8, 1.7]], wrapped("o", 2.2)); s.ball(2.6, 23.8, 2, "b");
    // the far halves first, then the near ones, turn by turn
    cord(s, turns, [[0, 2], [80, 1.6]], plate, { gap: 6, over: (t) => t });
    cord(s, [turns[34], [17, 8], [16.4, 5.4], [17.4, 3.6]], 1.6, plate);
    const o = [0, 1.6, 2.8, 1.6][f];
    s.plate([[15, 4.8], [17, 4], [23.6, 5.8 + o * 0.4], [21.4, 7.6 + o * 0.5], [16.4, 7]], "b", { bevel: 0.8, face: 3 });                    // the lower jaw
    if (o) s.plate([[17, 4.6], [22.6, 3.6 - o * 0.3], [22.6, 5.8 + o * 0.3], [17.4, 5.8]], "x", { ink: 0, tones: ["", "", "", ""], bevel: 0, face: "" });
    s.plate([[14.4, 5], [14.8, 1.4 - o * 0.1], [18.4, 0.4 - o * 0.1], [25, 2.8 - o * 0.5], [24.4, 5 - o * 0.6], [17, 4.8 - o * 0.2]], "b", { bevel: 1, face: 4 }); s.dot(18.5, 2.5, "E"); s.dot(17.5, 2.5, "x");
    free(s, [[23, Math.round(5 - o * 0.5)], [21, Math.round(5 - o * 0.4)]], "b5");
    if (f) free(s, [[22, 7 + f, "P"], [22, 8 + f * 2, "p"]]);
  });
  const bones = (w, n) => (s) => { run(s, 0.6, "g"); for (let i = 0; i < n; i++) { const v = 0.4 + (i * 9) / n; s.plate([[MID - w * 0.7, v], [MID + w * 0.7, v], [MID + w, v + 1.8], [MID + w * 0.6, v + 9 / n - 0.9], [MID - w * 0.6, v + 9 / n - 0.9], [MID - w, v + 1.8]], "b", { bevel: 0.9, face: 4, ink: 2 }); s.dot(MID - w + 0.2, v + 1.5, "b5"); } };
  sheet({ path: "Content/Projectiles/Summoner/SavageWhipProjectile", W: 11, H: 70, frames: 1 }, { ...pal, o: "1E1008" }, { glow: ["P", "E"] }, [
    (s) => { down(s, 9, 14, 1.7, "g"); down(s, 1.6, 10, [[0, 1.5], [9, 1.7]], wrapped("o", 2.2)); s.ball(MID, 1.8, 2.1, "b"); s.plate([[2, 9.4], [9, 9.4], [7.8, 13], [3.2, 13]], "b", { bevel: 0.9 }); s.dot(5.5, 11, "g4"); },
    bones(2.1, 2), bones(1.6, 2), bones(1.05, 3),
    (s) => { run(s, 1, "g"); s.plate([[3.2, 2.4], [7.8, 2.4], [9.2, 6], [10.4, 12.6], [7.6, 9.6], [MID, 8], [3.4, 9.6], [0.6, 12.6], [1.8, 6]], "b", { bevel: 1, face: 4 }); s.dot(3.5, 5.5, "E"); s.dot(7.5, 5.5, "E"); s.stroke([[5.5, 8.5], [5.5, 11.5]], "P", { free: true }); s.dot(5.5, 12.5, "p", { free: true }); },
  ]); }

// ---- ALPHA'S LASH -- plates of sunstone on a skull, and the head of a wolf at the end: fire for a mane, embers for eyes. It snarls.
{ const pal = { ...ramp("a", ["5A1E10", "A8481A", "E88A2A", "FFC24E", "FFF0AA"]), ...ramp("b", BONE), ...ramp("f", ["B83416", "F47A1E", "FFBE48", "FFF2A8"]), ...ramp("d", ["1C1218", "3A2830", "66464A", "9C7468", "D8B498"]), x: "2A0A08", E: "FFE668" };
  icon({ path: "Content/Items/Weapons/Summoner/AlphasLash", W: 26, H: 26, frames: 4, ticks: 6 }, pal, { dark: "200E0A", glow: ["f1", "f2", "f3", "f4", "E"], bare: ["f1", "f2", "f3"] }, (s, f) => {
    cord(s, [[8.4, 17.6], [3.8, 13], [3.6, 7.6], [7, 4.6], [11.4, 6.4]], [[0, 2.1], [18, 1.6]], ({ t, d, tone }) => "a" + (mod(t, 3) < 0.8 ? 1 : clamp(tone + (mod(t, 3) < 1.6 ? 1 : 0), 1, 5)));
    // the mane, licking back
    for (let i = 0; i < 7; i++) { const a = 1.9 + i * 0.52, k = mod(i + f, 3), l = 7.4 + k * 1.3; s.tube([[16 + Math.cos(a) * 3, 8.4 + Math.sin(a) * 2.8], [16 + Math.cos(a + 0.12) * l * 0.62, 8.4 + Math.sin(a + 0.12) * l * 0.56], [16 + Math.cos(a - 0.1) * l, 8.4 + Math.sin(a - 0.1) * l * 0.86 - 0.8]], [[0, 2], [3, 1.4], [8, 0.4]], ({ t }) => "f" + (t < 2 ? 3 : t < 4.4 ? 2 : 1), { ink: 0 }); }
    const o = [0.4, 1.4, 2.4, 1.4][f];
    s.plate([[15, 10], [23, 9.6 + o * 0.6], [23.4, 11 + o * 0.7], [18, 13 + o * 0.5], [14, 12.4]], "d", { bevel: 0.9 });                       // the lower jaw
    if (o > 1) { s.plate([[17, 9.4], [24, 9], [22.8, 9.8 + o * 0.6], [17, 10.4]], "x", { ink: 0, bevel: 0, face: "" }); }
    s.plate([[11.6, 9.6], [11.8, 4.8], [12.8, 0.8], [15.4, 3.8], [16.6, 1], [18.2, 4.6], [21, 6.4], [25.2, 7.2], [25, 9.4], [20, 10], [15, 11.6]], "d", { bevel: 1, face: ({ u, v }) => (v < 6.4 && u > 13 ? "d4" : "d3") });
    s.dot(17.5, 6.5, "E"); s.dot(16.5, 6.5, "E"); s.dot(18.5, 7.5, "x"); s.dot(24.5, 7.5, "x"); s.dot(23.5, 7.5, "d2"); s.stroke([[13.5, 3.5], [13.5, 5.5]], "d2");
    free(s, [[23, Math.round(9.6)], [20, Math.round(9.6)], [21, Math.round(9.2 + o * 0.6)]], "b5");
    s.tube([[4, 22], [8.8, 17.2]], [[0, 1.6], [7, 1.9]], wrapped("a", 2.4, 1)); s.plate([[0.4, 21.4], [2.6, 19.4], [5.4, 20], [6.4, 22.8], [4.6, 25.4], [2, 25.4]], "b", { bevel: 0.9, face: 4 }); s.dot(2.5, 22.5, "x"); s.dot(4.5, 22.5, "x"); s.dot(2.5, 24.5, "b2"); s.dot(3.5, 24.5, "b1");
  });
  const plates = (w, n) => (s) => { run(s, 0.6, "d"); for (let i = 0; i < n; i++) { const v = (i * 9) / n, h = 9 / n; s.plate([[MID - w, v + 0.4], [MID, v - 0.4], [MID + w, v + 0.4], [MID + w * 0.7, v + h * 0.78], [MID, v + h * 1.1], [MID - w * 0.7, v + h * 0.78]], "a", { bevel: 0.9, face: 3, tones: [5, 4, 2, 1] }); s.dot(MID, v + h * 0.45, "f4"); } };
  sheet({ path: "Content/Projectiles/Summoner/AlphaWhipProjectile", W: 11, H: 70, frames: 1 }, { ...pal, o: "200E0A" }, { glow: ["f1", "f2", "f3", "f4", "E"], tip: 1 }, [
    (s) => { down(s, 9, 14, 1.9, "a"); down(s, 3.4, 10, 1.6, wrapped("a", 2.4)); s.plate([[2.6, 1], [4, -0.2], [7, -0.2], [8.4, 1], [8, 3.4], [6.8, 4.6], [4.2, 4.6], [3, 3.4]], "b", { bevel: 0.9, face: 4 }); s.dot(4.5, 2.5, "x"); s.dot(6.5, 2.5, "x"); s.dot(5.5, 4.5, "b1"); s.plate([[1.6, 9.4], [9.4, 9.4], [8, 12], [3, 12]], "a", { bevel: 0.8 }); s.dot(5.5, 10.5, "f4"); },
    plates(2.15, 2), plates(1.6, 2), plates(1.1, 3),
    (s) => { run(s, 1, "a"); for (const [x, l] of [[2.4, 9], [4, 12], [5.5, 13.6], [7, 12], [8.6, 9]]) s.tube([[MID + (x - MID) * 0.4, 4], [x, 7], [x + (x - MID) * 0.2, l]], [[0, 1.5], [9, 0.4]], ({ t }) => "f" + (t < 3 ? 4 : t < 6 ? 3 : 2), { ink: 0 }); s.oval(MID, 4.4, 2.8, 2, "a"); },
  ]); }

// ---- WILDMEND LASH -- a fern still uncurling: a living vine rolled up on itself, its leaves, and three flowers of three colours that
// open and close in turn. Light rises from the open one.
{ const pal = { ...ramp("v", ["12381E", "266A32", "46A048", "8CD85E", "D8FFA0"]), ...ramp("w", WOOD), ...ramp("p", ["A03A6C", "EE8AB4", "FFD2E2"]), ...ramp("y", ["B07A20", "F6C850", "FFF2B0"]), ...ramp("u", ["6A4CB0", "AE90F0", "E6DAFF"]), H: "FFF8C8" };
  const flower = (s, x, y, m, open) => { if (open < 0.4) { s.ball(x, y, 1.5, ({ tone }) => m + clamp(tone - 1, 1, 3)); s.dot(x, y + 1, "v4"); return; }
    for (let i = 0; i < 5; i++) { const a = -Math.PI / 2 + (i * TAU) / 5; s.ball(x + Math.cos(a) * 1.9 * open, y + Math.sin(a) * 1.9 * open, 1.35, ({ tone }) => m + clamp(tone - 1, 1, 3), { ink: 1 }); } s.dot(x, y, m === "y" ? "p1" : "H", { free: true }); };
  icon({ path: "Content/Items/Weapons/Summoner/WildmendLash", W: 26, H: 26, frames: 4, ticks: 9 }, pal, { dark: "0C2212", glow: "H" }, (s, f) => {
    const roll = [[8.4, 17.6], [6, 12], [8, 5.6], [14.4, 2.8], [20.6, 5.6], [22, 11.6], [18.4, 16.4], [13.4, 15.4], [11.8, 11.2], [14.4, 8.2], [17.6, 9.6], [16.8, 12]];
    const c = cord(s, roll, [[0, 1.7], [30, 1.3], [54, 0.8]], ({ t, d, tone }) => "v" + clamp(mod(t, 4.2) < 0.8 ? tone + 1 : tone, 1, 5), { gap: 5 });
    [4, 9.6, 15.4, 21, 26.6].forEach((t, i) => { const p = W.place(c, t), side = -1, nx = -Math.sin(p.a) * side, ny = Math.cos(p.a) * side, st = mod(i + f, 2) * 0.5, tx = Math.cos(p.a), ty = Math.sin(p.a);
      s.plate([[p.x + nx, p.y + ny], [p.x + nx * 2.2 + tx * 2, p.y + ny * 2.2 + ty * 2], [p.x + nx * (3.6 + st) + tx * 1, p.y + ny * (3.6 + st) + ty * 1], [p.x + nx * 2.4 - tx * 0.6, p.y + ny * 2.4 - ty * 0.6]].map(([x, y]) => [Math.max(0.6, x), Math.max(0.6, y)]), "v", { bevel: 0.6, face: 4, ink: 1 }); });
    const O = [[1, 0.2, 0.7], [0.7, 0.7, 1], [0.2, 1, 0.7], [0.7, 0.7, 0.2]][f];
    flower(s, 7.4, 8.4, "p", O[0]); flower(s, 20.8, 7.4, "y", O[1]); flower(s, 17, 11.4, "u", O[2]);
    const m = [[6, 3], [18, 7], [22, 2], [9, 2]][f]; free(s, [m], "H");
    s.tube([[2.4, 23.6], [8.6, 17.4]], [[0, 1.6], [4, 1.4], [8, 1.9]], ({ t, tone }) => "w" + (mod(t, 3.4) < 0.8 ? 1 : tone)); s.ball(2.8, 23.2, 2, "w"); s.plate([[6.4, 17.6], [6, 14.6], [9, 16.4], [11.6, 19.4], [8.6, 19.4]], "v", { bevel: 0.7 });
  });
  const vine = (n, leaves) => (s) => { const r = LINE[n].r; thin(s, n, ({ t, d, tone }) => "v" + clamp(mod(t + d, 4) < 0.9 ? tone + 1 : tone, 1, 5)); for (const [v, side] of leaves) s.plate([[MID + side * r, v], [MID + side * (r + 1.9), v - 1.8], [MID + side * (r + 2.1), v + 0.1], [MID + side * (r + 0.7), v + 1.3]], "v", { bevel: 0.5, face: 4, ink: 1 }); };
  sheet({ path: "Content/Projectiles/Summoner/WildmendWhipProjectile", W: 11, H: 70, frames: 1 }, { ...pal, o: "0C2212" }, { glow: "H" }, [
    (s) => { down(s, 9, 14, 1.7, "v"); down(s, 1.4, 10, [[0, 1.6], [4, 1.4], [9, 2]], ({ t, tone }) => "w" + (mod(t, 3) < 0.8 ? 1 : tone)); s.oval(MID, 1.7, 2.3, 1.6, "w"); s.plate([[1.4, 8.6], [4.4, 9.4], [MID, 8.4], [6.6, 9.4], [9.6, 8.6], [7.6, 12.4], [3.4, 12.4]], "v", { bevel: 0.7 }); },
    vine(0, [[3, 1], [6.8, -1]]), vine(1, [[3, -1], [7, 1]]), vine(2, [[4.6, 1]]),
    (s) => { run(s, 0.9, "v"); s.plate([[MID, 4.4], [2.2, 2.4], [1.6, 4.6], [4, 6]], "v", { bevel: 0.6 }); s.plate([[MID, 4.4], [8.8, 2.4], [9.4, 4.6], [7, 6]], "v", { bevel: 0.6 }); for (let i = 0; i < 5; i++) { const a = -Math.PI / 2 + (i * TAU) / 5; s.ball(5.5 + Math.cos(a) * 2.8, 8.8 + Math.sin(a) * 2.8, 1.9, ({ tone }) => "p" + clamp(tone - 1, 1, 3), { ink: 1 }); } s.ball(5.5, 8.8, 1.4, ({ tone }) => "y" + clamp(tone - 1, 1, 3), { ink: 0 }); s.dot(5.5, 8.5, "H"); },
  ]); }

// ---- FUSION LASH -- a flail of souls: beads of light on a thread, from a rune-cut grip, and the ball they end up in, its little
// flames going round it.
{ const pal = { ...ramp("e", ["0E3A48", "1E7080", "4EBCB8", "A0F0E0", "F0FFFA"]), ...ramp("h", ["141C30", "263A54", "44607E", "7898AE", "C0DCE0"]), T: "2C8C94" };
  icon({ path: "Content/Items/Weapons/Summoner/FusionLash", W: 26, H: 26, frames: 4, ticks: 6 }, pal, { dark: "08161E", glow: ["e3", "e4", "e5", "T"], bare: ["e2", "e3", "e4", "e5", "T"] }, (s, f) => {
    const path = [[8.6, 17.4], [6, 11.6], [7.6, 5.6], [12, 4.4], [15, 7.4]];
    const c = cord(s, path, 0.5, () => "T");
    chain(s, path, 2.7, (q, x, y, a, i) => { if (i < 1 || i > 7) return; const on = mod(i - f, 4) < 1; q.ball(x, y, on ? 1.6 : 1.25, ({ tone }) => "e" + clamp(tone + (on ? 1 : 0), 2, 5), { ink: 0 }); });
    const cx = 17.8, cy = 11.6;
    for (let i = 0; i < 5; i++) { const a = (i * TAU) / 5 + f * 0.314 * 1, r = 6.4; const x = cx + Math.cos(a) * r, y = cy + Math.sin(a) * r * 0.94; s.tube([[x, y], [x - Math.sin(a) * -2.2, y - Math.cos(a) * 2.2], [cx + Math.cos(a - 0.7) * (r + 1.4), cy + Math.sin(a - 0.7) * (r + 1.2)]], [[0, 1.3], [5, 0.3]], ({ t }) => "e" + (t < 1.4 ? 5 : t < 3 ? 4 : 3), { ink: 0 }); }
    s.ball(cx, cy, 5.2, ({ du, dv, tone, m }) => { const w = Math.sin(du * 5 + dv * 3 + f * 1.57) * 0.6; return "e" + clamp(Math.round(tone + w), 1, 5); });
    s.dot(cx - 1.4, cy + 0.2, "e1"); s.dot(cx + 1.6, cy + 0.2, "e1"); s.dot(cx + 0.2, cy + 2, "e1"); s.dot(cx + 0.2, cy + 2.8, "e1");              // the face the souls make
    s.tube([[2.6, 23.4], [8.6, 17.4]], [[0, 1.6], [4, 1.4], [8, 2]], ({ t, tone }) => (mod(t + f, 4) < 0.9 ? "e3" : "h" + tone)); s.ball(2.7, 23.3, 2, "h"); s.dot(2.5, 23.5, "e4"); s.tube([[6.8, 16.4], [9.8, 19.4]], 1, "h");
  });
  const beads = (r, at) => (s) => { run(s, 0.5, () => "T"); for (const v of at) s.ball(MID, v, r, ({ tone }) => "e" + clamp(tone, 2, 5), { ink: 0 }); };
  sheet({ path: "Content/Projectiles/Summoner/FusionLashProjectile", W: 11, H: 70, frames: 1 }, { ...pal, o: "0E3A48" }, { glow: ["e3", "e4", "e5", "T"] }, [
    (s) => { down(s, 9, 14, 0.5, () => "T"); s.ball(MID, 12.8, 1.7, "e", { ink: 0 }); down(s, 1.4, 10, [[0, 1.5], [5, 1.4], [9, 2.1]], ({ t, tone }) => (Math.abs(t - 3) < 0.6 || Math.abs(t - 6) < 0.6 ? "e3" : "h" + tone)); s.ball(MID, 1.8, 2, "h"); s.dot(5.5, 1.5, "e4"); s.tube([[2.6, 9.8], [8.4, 9.8]], 1, "h"); },
    beads(1.7, [2, 6.4]), beads(1.3, [2, 6.2]), beads(1.05, [1.5, 5.5]),
    (s) => { down(s, -2, 5, 0.5, () => "T"); s.plate([[MID, 2.6], [8.8, 7], [MID, 13.8], [2.2, 7]], "e", { bevel: 1.2, face: 4, tones: [5, 4, 3, 2], ink: 0 }); s.stroke([[5.5, 4.5], [5.5, 12.5]], "e5"); },
  ]); }

// ---- LEGION LASH -- a laurel: a lash of violet light whose leaves are blades, bent into the crown of a triumph, with a lance for a
// tip and a pennant on it that flies.
{ const pal = { ...ramp("v", ["36187A", "6A3CC8", "A878F8", "D8BCFF", "FAF2FF"]), ...ramp("h", ["1A1236", "322460", "56429A", "8E78CC", "D0C2F0"]), ...ramp("z", GOLD) };
  const leaf = (s, x, y, a, l, w, m = "v") => { const ux = Math.cos(a), uy = Math.sin(a); s.plate([[x, y], [x + ux * l * 0.45 - uy * w, y + uy * l * 0.45 + ux * w], [x + ux * l, y + uy * l], [x + ux * l * 0.45 + uy * w, y + uy * l * 0.45 - ux * w]], m, { bevel: 0.8, face: 4, ink: 1, tones: [5, 4, 3, 2] }); };
  icon({ path: "Content/Items/Weapons/Summoner/LegionLash", W: 26, H: 26, frames: 4, ticks: 7 }, pal, { dark: "140A34", glow: ["v3", "v4", "v5"], bare: ["v2", "v3", "v4", "v5"] }, (s, f) => {
    const R = ring(12, 11.6, 7, 7, 2.35, 2.35 + TAU * 0.86, 20), c = cord(s, [[8, 18], ...R], [[0, 1.2], [40, 0.9]], "v");
    for (let i = 0; i < 8; i++) { const p = W.place(c, 5.4 + i * 4.3), on = mod(i - f * 2, 8) < 2; leaf(s, p.x, p.y, p.a - 0.85, on ? 4.6 : 3.8, 1.35); leaf(s, p.x, p.y, p.a + 0.95, 2.9, 1.1); }
    // the lance
    s.tube([[8, 18], [20, 6]], 0.7, "z"); leaf(s, 19, 7, -Math.PI / 4, 8.4, 1.9); s.dot(21.5, 4.5, "v5"); s.tube([[17.8, 5.8], [20.2, 8.2]], 0.9, "z");
    const w = [0, 0.8, 0, -0.8][f]; s.plate([[17.6, 9], [19.4, 7.4], [22.4, 9.8 + w], [25.4, 9.4 - w], [23.6, 12 - w], [25, 14.4 - w], [21, 13 + w]], "v", { bevel: 0.7, face: 3, tones: [4, 4, 2, 2] });
    s.tube([[2.6, 23.4], [8.4, 17.6]], [[0, 1.6], [8, 1.7]], wrapped("h", 2.2)); s.ball(2.7, 23.3, 2.1, "z"); s.dot(2.5, 23.5, "v4"); s.plate([[5, 15.6], [7.2, 16.4], [9.6, 18.8], [10.4, 21], [7.6, 19.4], [6.4, 18.2]], "z", { bevel: 0.8 });
  });
  const laurel = (r, l, at) => (s) => { run(s, r, "v"); for (const v of at) { leaf(s, MID, v, Math.PI / 2 + 0.7, l, 0.9); leaf(s, MID, v, Math.PI / 2 - 0.7, l, 0.9); s.dot(MID, v + 0.4, "v5"); } };
  sheet({ path: "Content/Projectiles/Summoner/LegionWhipProjectile", W: 11, H: 70, frames: 1 }, { ...pal, o: "36187A" }, { glow: ["v3", "v4", "v5"] }, [
    (s) => { down(s, 9, 14, 1.2, "v"); down(s, 1.4, 10, 1.6, wrapped("h", 2.2)); s.ball(MID, 1.8, 2, "z"); s.dot(5.5, 1.5, "v4"); s.plate([[0.6, 7.6], [3.6, 9.2], [7.4, 9.2], [10.4, 7.6], [8.4, 11], [MID, 12.2], [2.6, 11]], "z", { bevel: 0.8 }); s.dot(5.5, 10.5, "v5"); },
    laurel(0.6, 3.7, [0.6, 4.8]), laurel(0.6, 2.9, [0.8, 5]), laurel(0.6, 2.2, [0.6, 3.6, 6.6]),
    (s) => { run(s, 0.7, "v"); s.tube([[2.6, 3.6], [8.4, 3.6]], 0.9, "z"); s.plate([[MID, 2.4], [8.6, 6.4], [MID, 14], [2.4, 6.4]], "v", { bevel: 1.2, face: 4, tones: [5, 4, 3, 2] }); s.stroke([[5.5, 4.5], [5.5, 12.5]], "v5"); },
  ]); }

// ---- CIRCUIT LASH -- a power cable wound on a reel, and the plug at its end, two pins bare and live. Light runs round the turns to
// the plug and it sparks.
{ const pal = { ...ramp("c", ["0E2A1C", "1E5034", "38845A", "6CC48C", "C0F8D0"]), ...ramp("k", ["10181A", "24323A", "40545C", "6A8088", "A8BEC0"]), ...ramp("z", GOLD), ...ramp("l", ["2CB060", "6CFFA0", "E4FFEC"]) };
  icon({ path: "Content/Items/Weapons/Summoner/CircuitLash", W: 26, H: 26, frames: 4, ticks: 6 }, pal, { dark: "081410", glow: ["l1", "l2", "l3"], bare: ["l1", "l2", "l3"] }, (s, f) => {
    const sq = (cx, cy, r, q) => [[cx - r, cy + q], [cx - r, cy - q], [cx - q, cy - r], [cx + q, cy - r], [cx + r, cy - q], [cx + r, cy + q], [cx + q, cy + r], [cx - q, cy + r]];
    const path = [[8.4, 17.6], ...sq(11.6, 11, 7, 3.6), ...sq(11.6, 11, 4.2, 2)];
    const c = cord(s, path, 1.25, ({ t, tone }) => (mod(t - f * 7.2, 28.8) < 3 ? "l" + clamp(tone - 1, 1, 3) : mod(t, 5.6) < 1 ? "k" + clamp(tone - 1, 1, 5) : "c" + tone), { gap: 5 });
    s.plate([[9.6, 9], [13.6, 9], [13.6, 13], [9.6, 13]], "k", { bevel: 0.9, face: 2 }); s.dot(11.5, 10.5, "z4"); s.dot(11.5, 11.5, "z3"); s.stroke([[4.6, 11], [18.6, 11]], (j, m) => (j > 4 && j < 10 ? "k3" : ""), {});
    cord(s, [[16.6, 5.4], [19.4, 7.4], [20.4, 11], [20.6, 14]], 1.15, "c");
    s.plate([[17.6, 13.6], [23.6, 13.6], [24.4, 17.4], [22.6, 19.6], [18.6, 19.6], [16.8, 17.4]], "k", { bevel: 1, face: 3 }); s.stroke([[19, 15.5], [22.5, 15.5]], f === 3 ? "l3" : "l1");
    s.stroke([[18.5, 19.5], [18.5, 23.5]], "z4", { free: true }); s.stroke([[19.5, 19.5], [19.5, 23.5]], "z3", { free: true }); s.stroke([[21.5, 19.5], [21.5, 23.5]], "z5", { free: true }); s.stroke([[22.5, 19.5], [22.5, 23.5]], "z2", { free: true });
    const Z = [[[20, 21, "l2"]], [[20, 22, "l3"], [21, 24, "l2"]], [[20, 21, "l2"], [20, 24, "l2"], [24, 22, "l1"]], [[20, 23, "l3"], [17, 22, "l2"], [24, 24, "l2"], [16, 23, "l1"]]][f]; free(s, Z);
    s.tube([[2.6, 23.4], [8.4, 17.6]], [[0, 1.7], [8, 1.9]], wrapped("k", 2.2)); s.ball(2.7, 23.3, 1.9, "z"); s.tube([[6.8, 16.6], [9.4, 19.2]], 1, "z"); s.dot(5.5, 20.5, f % 2 ? "l3" : "l1");
  });
  const cable = (n) => (s) => { thin(s, n, ({ t, d, tone }) => (mod(t, 6.7) < 1.4 ? "k" + tone : "c" + tone)); s.dot(MID, 4.5, "l2"); s.dot(MID, 5.5, "l3"); s.dot(MID, 6.5, "l1"); };
  sheet({ path: "Content/Projectiles/Summoner/CircuitLashProjectile", W: 11, H: 70, frames: 1 }, { ...pal, o: "081410" }, { glow: ["l1", "l2", "l3"] }, [
    (s) => { down(s, 9, 14, 1.8, "c"); down(s, 1.4, 10, [[0, 1.6], [9, 1.9]], wrapped("k", 2.2)); s.oval(MID, 1.6, 2.4, 1.5, "z"); s.tube([[2.8, 9.8], [8.2, 9.8]], 1.1, "z"); s.dot(4.5, 6.5, "l2"); s.dot(6.5, 12.5, "l2"); },
    cable(0), cable(1), cable(2),
    (s) => { down(s, -3, 3, 1.1, "c"); s.plate([[2.4, 2.6], [8.6, 2.6], [9.4, 6.4], [7.6, 8.6], [3.4, 8.6], [1.6, 6.4]], "k", { bevel: 1, face: 3 }); s.stroke([[4, 4.5], [7, 4.5]], "l2"); for (const x of [3.5, 7.5]) { s.stroke([[x, 8.5], [x, 12.5]], "z4", { free: true }); s.stroke([[x + 1, 8.5], [x + 1, 12.5]], "z2", { free: true }); } s.dot(6, 10.5, "l3", { free: true }); s.dot(6, 12.5, "l2", { free: true }); },
  ]); }

// ---- OMEGA LASH -- a route: black cable that runs straight and turns at joints of gold, the way it will send them, and the little
// drone it ends in, its rotors never still. Cyan light races from joint to joint.
{ const pal = { ...ramp("k", ["0A0A12", "1E1E2A", "38384A", "5E6074", "A0A4B8"]), ...ramp("z", GOLD), ...ramp("l", ["2A9CD8", "78E6FF", "F0FEFF"]) };
  icon({ path: "Content/Items/Weapons/Summoner/OmegaLash", W: 26, H: 26, frames: 4, ticks: 5 }, pal, { dark: "06060C", glow: ["l1", "l2", "l3"], bare: ["l1", "l2", "l3"] }, (s, f) => {
    const J = [[8.4, 17.6], [2.8, 12], [9.4, 5.4], [14.4, 10.4], [11.4, 13.4], [17.2, 19.2], [22, 14.4], [19.4, 8.4]];
    let run0 = 0; const long = 52;
    for (let i = 1; i < J.length; i++) { const at = run0; s.tube([J[i - 1], J[i]], 1.15, ({ t, d, tone }) => (mod(at + t - (f * long) / 4, long / 2) < 3.4 && Math.abs(d) < 0.7 ? "l" + (mod(at + t - (f * long) / 4, long / 2) > 2 ? 3 : 2) : "k" + tone), { ink: 1 }); run0 += Math.hypot(J[i][0] - J[i - 1][0], J[i][1] - J[i - 1][1]); }
    for (const [x, y] of J.slice(1, 7)) { s.ball(x, y, 1.75, "z", { ink: 2 }); s.dot(x, y, "k1"); }
    // the drone
    s.tube([[15, 5], [23.8, 5]], 0.8, "k"); s.plate([[16.4, 4.4], [22.4, 4.4], [23, 7], [21, 9.4], [17.8, 9.4], [15.8, 7]], "z", { bevel: 0.9, face: 3 }); s.ball(19.4, 6.9, 1.5, ({ tone }) => "l" + clamp(tone - 1, 1, 3), { ink: 0 });
    const w = [3.4, 1.6, 0.6, 1.6][f]; for (const x of [15, 23.6]) { s.stroke([[x, 4.5], [x, 2.6]], "k4", { free: true }); s.stroke([[Math.max(0.5, x - w), 1.6], [Math.min(25.5, x + w), 1.6]], f % 2 ? "l2" : "l3", { free: true }); }
    s.tube([[2.6, 23.4], [8.4, 17.6]], [[0, 1.7], [8, 1.9]], ({ t, tone }) => (mod(t, 2.8) < 0.9 ? "z" : "k") + tone); s.ball(2.7, 23.3, 2, "z"); s.dot(2.5, 23.5, "l2"); s.tube([[6.6, 16.4], [9.8, 19.6]], 1.1, "z");
  });
  const cable = (n) => (s) => { const r = LINE[n].r; thin(s, n, ({ t, tone }) => "k" + tone); s.tube([[MID - r, 1.6], [MID + r, 1.6]], 0.75, "z", { ink: 2 }); s.stroke([[MID, 4], [MID, 8.4]], (j) => "l" + (j < 2 ? 1 : j < 4 ? 2 : 3)); };
  sheet({ path: "Content/Projectiles/Summoner/OmegaWhipProjectile", W: 11, H: 70, frames: 1 }, { ...pal, o: "06060C" }, { glow: ["l1", "l2", "l3"], tip: 0.96 }, [
    (s) => { down(s, 9, 14, 1.8, "k"); down(s, 1.4, 10, [[0, 1.6], [9, 1.9]], ({ t, tone }) => (mod(t, 2.8) < 0.9 ? "z" : "k") + tone); s.oval(MID, 1.6, 2.3, 1.6, "z"); s.dot(5.5, 1.5, "l2"); s.plate([[1.6, 9], [9.4, 9], [8.2, 11.6], [2.8, 11.6]], "z", { bevel: 0.8 }); s.dot(5.5, 10.5, "l3"); },
    cable(0), cable(1), cable(2),
    (s) => { run(s, 1.1, "k"); s.plate([[3, 2.4], [8, 2.4], [9.6, 5.6], [8.4, 8], [2.6, 8], [1.4, 5.6]], "z", { bevel: 0.9, face: 3 }); s.ball(MID, 5.4, 1.6, ({ tone }) => "l" + clamp(tone - 1, 1, 3), { ink: 0 }); s.tube([[2.6, 7.6], [2, 10], [3.4, 12.6]], [[0, 1], [5, 0.5]], "z"); s.tube([[8.4, 7.6], [9, 10], [7.6, 12.6]], [[0, 1], [5, 0.5]], "z"); s.stroke([[3.5, 11.5], [4.5, 10.5], [5.5, 12.5], [6.5, 10.5], [7.5, 11.5]], "l3", { free: true }); },
  ]); }

// ---- the three promotion whips -----------------------------------------------------------------------------------------------
// BEAST WHIP (the Beast Tamer's promotion) -- a tail: a great bushy one, pale at its tip, that curls and swishes, with one claw
// hidden in the fur at its end; a paw for a pommel.
{ const pal = { ...ramp("h", ["4A2814", "86522A", "C08848", "E8BC78", "FFEABC"]), ...ramp("w", ["8E7A70", "C8B49C", "F0E4CC", "FFFAEC"]), ...ramp("l", HIDE), ...ramp("b", BONE), p: "D07A6A", Z: "FFFFFF" };
  icon({ path: "Content/Items/Weapons/Promotion/BeastWhip", W: 26, H: 26, frames: 4, ticks: 9 }, pal, { dark: "24120A", glow: "Z" }, (s, f) => {
    const sw = [0, 1, 0, -1][f];
    const tail = [[8.4, 17.6], [8, 12.4], [11, 7.6], [16.4, 6.6], [20.6, 10], [20 + sw * 0.4, 15], [16.4 + sw, 16.6]];
    const wide = [[0, 1.4], [6, 2.4], [14, 3.5], [22, 3.9], [29, 3], [36, 1.2]];
    const c = W.curve(tail, 18);
    // tufts that break its edge, combed toward the tip
    for (let i = 0; i < 13; i++) for (const side of [-1, 1]) { const t = 3 + i * 2.5 + (side > 0 ? 1.2 : 0) + (f % 2) * 0.6, p = W.place(c, t), r = W.along(wide, t), nx = -Math.sin(p.a) * side, ny = Math.cos(p.a) * side, tx = Math.cos(p.a), ty = Math.sin(p.a); if (t > c.long) continue;
      s.tube([[p.x + nx * r * 0.5, p.y + ny * r * 0.5], [p.x + nx * (r + 1) + tx * 1.8, p.y + ny * (r + 1) + ty * 1.8]], [[0, 1.3], [4, 0.4]], ({ tone }) => (t > 24 ? "w" + clamp(tone - 1, 1, 4) : "h" + clamp(tone, 1, 5)), { ink: 0 }); }
    cord(s, tail, wide, ({ t, d, r, tone }) => { const comb = mod(t * 0.7 + d * 0.9 + (f % 2) * 0.5, 2.8) < 0.8 ? -1 : 0, edge = 24 + Math.sin(d * 2.2) * 1.2; return t > edge ? "w" + clamp(tone + comb, 1, 4) : "h" + clamp(tone + comb, 1, 5); }, { ink: 0, gap: 9 });
    s.plate([[17.4 + sw, 14.8], [16.8 + sw, 18], [12 + sw, 20.6], [13.6 + sw, 17.6], [14.4 + sw, 15]], "b", { bevel: 0.8, face: 4 }); if (f === 1) { s.dot(14.5 + sw, 17.5, "Z"); s.dot(15.5 + sw, 16.5, "Z"); }
    s.tube([[3.6, 22.4], [8.6, 17.4]], [[0, 1.5], [7, 1.7]], wrapped("l", 2.2)); s.ball(3.4, 22.6, 2.7, "h"); s.dot(3.5, 23.5, "p"); s.dot(2.5, 23.5, "p"); s.dot(1.5, 21.5, "p"); s.dot(3.5, 21.5, "p"); s.dot(5.5, 22.5, "p"); s.tube([[7, 16.6], [9.8, 19]], 1, "b");
  });
  const fur = (r) => (s) => { for (let i = 0; i < 4; i++) for (const side of [-1, 1]) { const v = 0.6 + i * 2.3 + (side > 0 ? 1 : 0); s.tube([[MID + side * r * 0.5, v], [MID + side * (r + 0.7), v + 2]], [[0, 0.7], [3, 0.4]], "h", { ink: 0 }); } run(s, r, ({ t, d, tone }) => "h" + clamp(tone + (mod(t * 0.8 + d, 3) < 0.9 ? -1 : 0), 1, 5), { ink: 0 }); };
  sheet({ path: "Content/Projectiles/Summoner/BeastWhipProjectile", W: 11, H: 70, frames: 1 }, { ...pal, o: "24120A" }, {}, [
    (s) => { down(s, 9, 14, 1.7, "h"); down(s, 2, 10, 1.6, wrapped("l", 2.2)); s.oval(MID, 1.9, 2.9, 2, "h"); s.dot(5.5, 2.5, "p"); s.dot(3.5, 1.5, "p"); s.dot(5.5, 0.5, "p"); s.dot(7.5, 1.5, "p"); s.tube([[2.8, 9.8], [8.2, 9.8]], 1.1, "b"); },
    fur(1.2), fur(0.8), fur(0.4),
    (s) => { for (let i = 0; i < 4; i++) for (const side of [-1, 1]) s.tube([[MID + side * 1.2, 1 + i * 1.6], [MID + side * (3.6 - i * 0.4), 4 + i * 1.7]], [[0, 1.3], [5, 0.4]], ({ tone }) => "w" + clamp(tone - 1, 1, 4), { ink: 0 }); s.tube([[MID, -3], [MID, 8]], [[0, 1.4], [5, 2.5], [11, 1.4]], ({ t, tone }) => (t < 4 ? "h" + tone : "w" + clamp(tone, 1, 4)), { ink: 0 }); s.plate([[4, 7], [7.4, 7], [8, 10], [6.4, 13.8], [5.6, 11], [4, 9.6]], "b", { bevel: 0.8, face: 4 }); },
  ]); }

// FUSION WHIP (the Advanced Summoner's promotion) -- two lashes that are one: a blue strand and a rose one wound about each other
// from the grip to a crystal, half of each. The light goes up one and down the other.
{ const pal = { ...ramp("u", ["1E3A80", "3E72C8", "82B4F8", "CCE6FF", "FFFFFF"]), ...ramp("r", ["7A2460", "C44E98", "F694C8", "FFD0E8", "FFFFFF"]), ...ramp("h", ["1C2038", "363E64", "5E6A98", "98A6CC", "DCE4F6"]) };
  icon({ path: "Content/Items/Weapons/Promotion/FusionWhip", W: 26, H: 26, frames: 4, ticks: 7 }, pal, { dark: "10142C", glow: ["u3", "u4", "u5", "r3", "r4", "r5"], bare: ["u3", "u4", "r3", "r4", "u2", "r2"] }, (s, f) => {
    const strand = (ph) => Array.from({ length: 25 }, (_, i) => { const t = i / 24, a = ph + t * TAU * 1.25, x = 8 + t * 11, y = 18 - t * 11, k = Math.sin(a) * 4.6; return [x + k * 0.707, y + k * 0.707]; });
    const lit = (m, way) => ({ t, tone }) => m + clamp(tone + (mod(way * t - f * 6, 24) < 5 ? 2 : 0), 1, 5);
    const A = strand(0), B = strand(Math.PI), half = (P, i, j) => P.slice(i, j + 1);
    // woven: each passes over the other in turn
    cord(s, A, 1.05, lit("u", 1), { ink: 0 }); cord(s, B, 1.05, lit("r", -1));
    for (const [i, j] of [[8, 12]]) cord(s, half(A, i, j), 1.05, ({ t, tone }) => lit("u", 1)({ t: t + i * 1.2, tone }));
    s.plate([[17.4, 8.8], [16.6, 4.4], [25.4, 0.6]], "u", { bevel: 1, face: 4, ink: 1 }); s.plate([[17.4, 8.8], [21.6, 9.4], [25.4, 0.6]], "r", { bevel: 1, face: 3, ink: 1 });
    if (f === 2) free(s, [[23, 2, "u5"], [22, 3, "u5"], [23, 3, "r5"]]);
    const o = [[16, 3], [18, 1], [24, 7], [22, 10]][f]; free(s, [o], f % 2 ? "r3" : "u3");
    s.tube([[2.6, 23.4], [8.4, 17.6]], [[0, 1.6], [8, 1.8]], wrapped("h", 2.2)); s.ball(2.7, 23.3, 2, ({ du, dv, tone }) => (du + dv < 0 ? "u" : "r") + clamp(tone, 1, 4)); s.tube([[6.4, 16.2], [8.2, 17.8]], 1, "u"); s.tube([[8.2, 17.8], [9.8, 19.6]], 1, "r");
  });
  const helix = (amp, r) => (s) => { const st = (ph) => Array.from({ length: 15 }, (_, i) => [MID + Math.sin(ph + (i / 14) * 13.4 * (TAU / 7.5)) * amp, -4 + (i / 14) * 13.4]); const cut = (fn) => (q) => (q.v <= 9.2 ? fn(q) : "");
    cord(s, st(0), r, cut(({ tone }) => "u" + clamp(tone, 2, 4)), { ink: 0 }); cord(s, st(Math.PI), r, cut(({ tone }) => "r" + clamp(tone, 2, 4)), { ink: 1 }); };
  sheet({ path: "Content/Projectiles/Summoner/FusionWhipProjectile", W: 11, H: 70, frames: 1 }, { ...pal, o: "1E2A5C" }, { glow: ["u3", "u4", "u5", "r3", "r4", "r5"] }, [
    (s) => { s.tube([[4.4, 10], [6.8, 14]], 1, "u"); s.tube([[6.6, 10], [4.2, 14]], 1, "r"); down(s, 1.4, 10, [[0, 1.5], [9, 1.8]], wrapped("h", 2.2)); s.ball(MID, 1.8, 2.1, ({ du, tone }) => (du < 0 ? "u" : "r") + clamp(tone, 1, 4)); s.tube([[2.4, 9.8], [5.4, 9.8]], 1.1, "u"); s.tube([[5.8, 9.8], [8.6, 9.8]], 1.1, "r"); },
    helix(1.35, 0.75), helix(1.05, 0.7), helix(0.75, 0.62),
    (s) => { s.tube([[4.4, -3], [6.6, 1], [4.6, 4]], 0.9, "u"); s.tube([[6.6, -3], [4.4, 1], [6.4, 4]], 0.9, "r"); s.plate([[MID, 2.8], [MID, 14], [2, 7]], "u", { bevel: 1, face: 4, ink: 1 }); s.plate([[MID, 2.8], [9, 7], [MID, 14]], "r", { bevel: 1, face: 3, ink: 1 }); },
  ]); }

// TECH WHIP (the Tech Summoner's promotion) -- a mechanical arm: rings of steel on a cable, bent like a question mark, and a claw of
// three fingers with a red eye that opens and shuts on a bolt.
{ const pal = { ...ramp("s", IRON), ...ramp("k", ["0C1018", "1C2430", "343F50", "566678", "8EA2B4"]), ...ramp("l", ["1A7A94", "40E0FF", "D8FAFF"]), ...ramp("z", GOLD), R: "FF5A48" };
  icon({ path: "Content/Items/Weapons/Promotion/TechWhip", W: 26, H: 26, frames: 4, ticks: 6 }, pal, { dark: "080C14", glow: ["l1", "l2", "l3", "R"] }, (s, f) => {
    const arm = [[8.4, 17.6], [4.4, 13.6], [4, 7.8], [8.6, 3.6], [14, 4], [17, 7.4], [17.6, 10]];
    cord(s, arm, 1.1, "k");
    chain(s, arm, 2.1, (q, x, y, a, i) => { if (i < 1 || i > 15) return; const r = 2.4 - i * 0.05, nx = -Math.sin(a) * r, ny = Math.cos(a) * r; q.tube([[x - nx, y - ny], [x + nx, y + ny]], 0.8, mod(i - f * 3, 12) < 1 ? ({ tone }) => "l" + clamp(tone - 1, 1, 3) : "s", { ink: 2 }); });
    const o = [0.1, 0.28, 0.46, 0.28][f], cx = 17.8, cy = 10.6;
    const finger = (a, l) => { const e = [cx + Math.cos(a) * l * 0.6, cy + Math.sin(a) * l * 0.6], t = a + (a > 1 ? -0.75 : 0.75); s.tube([[cx, cy], e], 1.3, "s"); s.plate([[e[0] - 1.1, e[1] - 0.6], [e[0] + 1.2, e[1] - 0.4], [e[0] + Math.cos(t) * l * 0.72, e[1] + Math.sin(t) * l * 0.72]], "s", { bevel: 0.8, face: 4 }); s.ball(e[0], e[1], 1.2, "z"); };
    s.ball(20.4, 15.4, 2.1, ({ m, tone }) => (m < 0.45 ? "k1" : "z" + tone));                              // the nut it holds
    finger(0.98 - o - 0.85, 8.4); finger(0.98 + o + 0.95, 8.4);
    s.ball(cx, cy, 3, "s"); s.ball(cx + 0.3, cy + 0.3, 1.3, ({ tone }) => (tone > 3 ? "l3" : "R"), { ink: 2 });
    s.tube([[2.6, 23.4], [8.4, 17.6]], [[0, 1.8], [8, 2]], wrapped("k", 2.2)); s.ball(2.7, 23.3, 1.9, "s"); s.tube([[6.6, 16.2], [9.8, 19.4]], 1.1, "s"); s.dot(5.5, 20.5, f % 2 ? "l3" : "l1"); s.dot(4.5, 21.5, "l1");
  });
  const rings = (r, at) => (s) => { run(s, 0.6, "k"); for (const v of at) { s.tube([[MID - r, v], [MID + r, v]], 0.72, "s", { ink: 2 }); } s.dot(MID, at[0] + (at[1] - at[0]) / 2 + 0.2, "l2"); };
  sheet({ path: "Content/Projectiles/Summoner/TechWhipProjectile", W: 11, H: 70, frames: 1 }, { ...pal, o: "080C14" }, { glow: ["l1", "l2", "l3", "R"], tip: 0.9 }, [
    (s) => { down(s, 9, 14, 1.4, "k"); down(s, 1.4, 10, [[0, 1.7], [9, 1.9]], wrapped("k", 2.2)); s.oval(MID, 1.6, 2.4, 1.5, "s"); s.tube([[2.4, 9.8], [8.6, 9.8]], 1.2, "s"); s.dot(5.5, 5.5, "l2"); s.dot(5.5, 6.5, "l1"); s.tube([[3.4, 13], [7.6, 13]], 0.9, "s"); },
    rings(1.6, [1, 4, 7]), rings(1, [1, 4, 7]), rings(0.4, [1, 4, 7]),
    (s) => { run(s, 1, "k"); for (const side of [-1, 1]) { s.tube([[MID, 4.4], [MID + side * 3.6, 6.6]], 1.2, "s"); s.plate([[MID + side * 2.6, 6.4], [MID + side * 4.8, 6.6], [MID + side * 4.6, 10], [MID + side * 1.6, 13.4], [MID + side * 2.8, 9.8]], "s", { bevel: 0.7, face: 4 }); s.ball(MID + side * 3.7, 6.8, 1.1, "z"); } s.ball(MID, 4.4, 2.5, "s"); s.dot(5.5, 4.5, "R"); s.dot(5.5, 5.5, "l2"); },
  ]); }

// ---- what two of them send -----------------------------------------------------------------------------------------------------
// The head at the end of the Alpha's Lash (AlphaWhipProjectile): a ghost wolf, its nape at (5, 11). Three frames of the common
// size -- jaws shut, ajar, wide -- and the same three of the one that howls.
{ const pal = { ...ramp("a", ["8C2E12", "D8601C", "FFA23C", "FFD88A", "FFF8DC"]), x: "5A140C", E: "FFFFFF" };
  sprites.push({ path: "Content/Projectiles/Summoner/WhipMoves/AlphaWolfHead", W: 30, H: 24, frames: 6, palette: pal, dark: "4A140C", draw: (f) => {
    const s = W.flat(30, 24, pal), big = f > 2, k = big ? 1.62 : 1, open = [0, 1.6, 3.4][f % 3], P = (pts) => pts.map(([x, y]) => [5 + x * k, 12 + y * k]);
    for (const [y, l, w] of [[-2.6, 4.2, 1.6], [0, 5, 2], [2.6, 3.8, 1.5]]) s.tube(P([[2, y], [-l * 0.5 + 1, y - 0.4], [-l + 1.2, y - (f % 2 ? 1 : 0.2)]]), [[0, w * k], [l * k, 0.4]], ({ t }) => "a" + (t < 2 * k ? 3 : t < 4 * k ? 2 : 1), { ink: 0 });   // the ghost it trails
    s.plate(P([[3, 1.4], [10, 1 + open * 0.7], [10.8, 2 + open * 0.9], [6.4, 3.4 + open * 0.6], [2.4, 4]]), "a", { bevel: 0.8 * k, face: 2, tones: [4, 3, 1, 1] });
    if (open) s.plate(P([[4.4, 0.6], [11, 0.6 - open * 0.35], [10, 1.4 + open * 0.8], [4.6, 2]]), "x", { bevel: 0, face: "", ink: 0 });
    s.plate(P([[0.6, 1.8], [0.8, -2.6], [1.4, -6], [3.4, -3.8], [4.4, -5.8], [5.6, -2.8], [8, -1.6], [12, -1 - open * 0.35], [12, 0.8 - open * 0.35], [7.6, 1.4 - open * 0.1], [3.4, 2.8]]), "a", { bevel: 0.9 * k, face: ({ v }) => (v < 12 - 1.2 * k ? "a4" : "a3") });
    const D = (x, y, key) => { const [[u, v]] = P([[x, y]]); s.dot(u, v, key); if (big) { s.dot(u + 1, v, key); } };
    D(5.2, -1.2, "E"); D(11.4, -0.6 - open * 0.35, "x"); if (big) s.dot(5 + 5.2 * k + 1, 12 - 1.2 * k - 1, "E");
    for (const [x, y] of [[10.8, 1 - open * 0.3], [8.8, 1.3 - open * 0.2], [10, 0.9 + open * 0.72]]) { const [[u, v]] = P([[x, y]]); s.dot(u, v, "a5", { free: true }); if (big) s.dot(u, v + 1, "a5", { free: true }); }
    return s.g; } }); }

// A rider of the Legion Lash (WhipMoves/LegionRider): a horse of violet light at the gallop and its knight, crest and cape flying, the
// golden lance down, facing right. Four frames: stretched, the forelegs down, gathered, the hind legs pushing.
{ const pal = { ...ramp("v", ["2C1470", "4E2CA8", "7E54DC", "AE8CFA", "DCCAFF"]), ...ramp("m", ["4A3490", "8A72CC", "C6B4F2", "F0E8FF", "FFFFFF"]), ...ramp("c", ["6A1C66", "A83A92", "E070C0", "FFB4E0"]), ...ramp("z", ["8A5A20", "D89A34", "FFD460", "FFF2B0", "FFFFFF"]) };
  const LEGS = [                                                                                              // [knee, hoof] of the two fore legs and the two hind ones
    [[[23.6, 18], [28.6, 19]], [[22.6, 19.6], [26.6, 22]], [[6.6, 18.6], [1.8, 20.6]], [[7.8, 19.4], [4, 23]]],
    [[[21.4, 20.4], [22, 25]], [[21, 20], [24.8, 23]], [[10.4, 19.4], [6.4, 21.6]], [[11, 20], [9, 23.6]]],
    [[[21, 19], [16.8, 21]], [[22, 18.8], [18.8, 22.4]], [[11.8, 19.4], [13.6, 23.2]], [[12.4, 19], [15.6, 21.6]]],
    [[[23, 17], [21.4, 20.6]], [[23.6, 17.6], [24.6, 21.6]], [[8.6, 20], [7, 25]], [[10.2, 20.2], [10.4, 24.8]]]];
  sprites.push({ path: "Content/Projectiles/Summoner/WhipMoves/LegionRider", W: 34, H: 26, frames: 4, palette: pal, dark: "1E0C50", draw: (f) => {
    const s = W.flat(34, 26, pal), dy = [0, 0.6, 0, -0.8][f], q = (pts) => pts.map(([x, y]) => [x, y + dy]), L = LEGS[f], sway = [0, 1, 0.4, -0.8][f];
    const leg = ([kn, ho], x, y, far) => s.tube([[x, y + dy], kn, ho], [[0, 1.9], [4.4, 1.05], [10, 0.85]], ({ t, tone }) => "v" + (t > 8.6 ? 1 : clamp(tone - (far ? 2 : 0), 1, 5)), { ink: 2 });
    leg(L[1], 20, 15.6, true); leg(L[3], 9.6, 15.8, true);
    s.tube(q([[7.4, 13], [3.8, 12.4 + sway * 0.4], [1, 15.4 + sway]]), [[0, 1.5], [4, 1.6], [8, 0.4]], "v", { ink: 1 });                                       // the tail
    s.tube(q([[9, 14.8], [14, 15.4], [19.4, 14.4]]), [[0, 3.1], [5, 2.7], [10.6, 3.1]], "v", { ink: 1 });                                                       // the body
    s.tube(q([[20, 13.6], [22.4, 9.4], [23.6, 7]]), [[0, 2.7], [4, 2.2], [8, 1.8]], "v", { ink: 0 });
    s.plate(q([[22, 6.4], [22.4, 3], [24, 5], [28, 7.8], [29.2, 9.6], [28, 11.4], [25.6, 10.6], [23, 9.6]]), "v", { bevel: 0.9, face: 4, ink: 1 }); s.dot(25.5, 6.5 + dy, "z4"); s.dot(28.5, 9.5 + dy, "v1");
    for (let i = 0; i < 4; i++) s.tube(q([[22.6 - i * 1, 5 + i * 2], [19.4 - i * 0.6 - (f % 2) * 0.7, 5 + i * 2]]), [[0, 1.1], [3.4, 0.4]], ({ t }) => "c" + (t < 1.4 ? 3 : 2), { ink: 1 });      // the mane
    leg(L[0], 20.4, 15.8, false); leg(L[2], 9.4, 15.6, false);
    // the knight: cape, leg, body, helm and crest, arm and lance
    s.plate(q([[13.4, 6.6], [15, 8], [12, 13.4], [5, 12 + sway * 0.6], [3.4, 9 + sway], [8, 8.4]]), "c", { bevel: 0.8, face: 2, tones: [4, 3, 1, 1], ink: 1 });
    s.tube(q([[14, 13.4], [16.4, 16], [15.8, 19]]), [[0, 1.6], [6, 1.1]], "m", { ink: 3 }); s.tube(q([[13.8, 12.8], [14.8, 8]]), [[0, 1.8], [5, 2.3]], "m", { ink: 3 });
    s.ball(15.6, 4.8 + dy, 2.4, "m", { ink: 3 }); s.stroke(q([[15.5, 5], [17.6, 5]]), "v1"); s.tube(q([[16, 2.2], [13, 1.4], [10, 3.2 + sway * 0.5]]), [[0, 1.2], [6, 0.5]], ({ t }) => "c" + (t < 3 ? 4 : 3), { ink: 1 });
    s.tube(q([[8.4, 12.6], [33.4, 11.8 - sway * 0.2]]), [[0, 0.6], [8, 0.7], [12, 1.7], [13, 0.9], [22, 0.9], [25, 0.3]], ({ t, tone }) => "z" + (t > 21 ? 5 : tone), { ink: 3 }); s.tube(q([[15, 9.4], [17.6, 11.8]]), 1.1, "m", { ink: 3 });
    return s.g; } }); }

module.exports = { name: "SummonerWhips", sprites };
