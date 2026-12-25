// THE INFINITY ARSENAL, drawn a second time (D-078, 2026-12-24): the nine weapons of pure mana, each with the
// outline of what it does (D-077), and frames that COUNT instead of looping (HeldFrame in the C# of each):
// the lights kindled on the Mana Spark, the stars gone out of the Starlit Wand, how full the cup of the
// Wellspring stands, how many throats of the Siphon drink, how deep the Recursion has gone, how hot the
// Loopstaff runs, the hole that has left the Boundless Orb, the gates of the Codex, the strips the
// Infinity Tome has paid out.
//
// Staves lie on the diagonal with their head at u = N; the three books lie open and level.
"use strict";
const F = require("../weapon-forge.js");
const { ramp, wrap, clamp, mod, METAL } = F;

const SILVER = ["2E3452", "5E6A8C", "98A6C4", "D0DCEE", "F8FCFF"];
const MANA = ["1C2C86", "2E54D0", "4E8EFA", "A0D2FF", "F2FAFF"];
const VIOLET = ["36186E", "5C2EAE", "9454EA", "D6A8FF", "FBF0FF"];
const PAPER = ["6E5442", "B0926A", "DCC492", "F4E6BE", "FFFBE6"];
const sprites = [];
const off = (u, v, r, deg) => [u + r * Math.cos((deg * Math.PI) / 180), v + r * Math.sin((deg * Math.PI) / 180)];
const band = (s, a, b, mat, r = 1.5) => s.lay((u, v) => (u >= a && u <= b && Math.abs(v) <= r ? mat + (v < -r * 0.45 ? 5 : v < r * 0.1 ? 4 : v < r * 0.55 ? 3 : 2) : ""), { ink: 1 });
const add = (name, W, H, frames, ticks, o) => sprites.push({ path: "Content/Items/Weapons/Magic/" + name, W, H, frames, ticks, ...o });

// ---- MANA SPARK (White) -- a birch wand that branches into a candelabrum: four gold sconces and a star between
// them. FRAMES: how many of the four burn; with all four, so does the star.
{ const N = 24;
  const palette = { ...ramp("w", ["40383C", "7C706A", "B4AA9C", "DED6C6", "FAF6EA"]), ...ramp("g", METAL.gold), ...ramp("m", MANA), W: "FFFFFF" };
  const ARMS = [[19.4, -8.8], [25, -4.4], [25, 4.4], [19.4, 8.8]];
  sprites.push({ path: "Content/Items/Weapons/Magic/ManaSpark", W: N, H: N, frames: 5, ticks: 8, palette, dark: "16100E", glow: ["m3", "m4", "m5", "W"], draw: (f) => {
    const s = F.forge(N, palette);
    for (const e of [-1, 1]) {
      s.tube([[13.4, 0], [13.8, 5 * e], [16, 8.2 * e], [19, 8.8 * e]], 0.6, "g", { ink: 0 });
      s.tube([[17.6, 0], [20, 3.4 * e], [24.4, 4.4 * e]], 0.6, "g", { ink: 0 });
    }
    s.tube([[1.6, 0], [19.6, 0]], 1.05, ({ t, d, tone }) => (mod(t + (d > 0 ? 2 : 0), 4.2) < 0.8 ? "w1" : "w" + tone));
    s.ball(1.8, 0, 1.4, "g"); band(s, 12.4, 14.2, "g", 1.6);
    ARMS.forEach(([u, v], i) => {
      s.lay((a, b) => (Math.abs(a - u + 0.6) <= 0.6 && Math.abs(b - v) <= 1.7 ? (b < v ? "g5" : "g3") : ""), { ink: 0 });        // its dish
      if (i < f) { s.oval(u + 2, v, 2.5, 1.55, ({ du, m }) => (m < 0.4 ? "W" : du > 0.4 ? "m3" : "m4"), { ink: 0 }); }     // lit
      else s.dot(u + 0.9, v, "w1", { free: true });                                                      // the wick
    });
    const [x, y] = s.xy(20.4, 0).map(Math.round), all = f === 4;                                          // the star at its heart: four points
    s.at(x, y, "W"); for (const [i, j] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) for (let k = 1; k <= (all ? 3 : 2); k++) s.at(x + i * k, y + j * k, all ? (k === 1 ? "W" : "m4") : k === 1 ? "g5" : "g4");
    return s.g; } });
}

// ---- STARLIT WAND (Blue) -- a slice of the night: a great crescent of blue enamel rimmed in silver, five gold stars
// set in it. FRAMES: how many have left it to hang in the sky.
{ const N = 24, C = [23.4, 0], R = 7.6;
  const palette = { ...ramp("s", SILVER), ...ramp("g", METAL.gold), ...ramp("e", ["0C1240", "1A2468", "2C3E9C", "4C68D0", "90B0F8"]), W: "FFFFFF" };
  const SET = [[66, 5.7, 1], [-66, 5.7, 1], [113, 5.4, 1.4], [-113, 5.4, 1.4], [180, 5.1, 1.9]];
  sprites.push({ path: "Content/Items/Weapons/Magic/StarlitWand", W: N, H: N, frames: 5, ticks: 8, palette, dark: "080A20", glow: ["W"], draw: (f) => {
    const s = F.forge(N, palette);
    s.tube([[1.6, 0], [16.6, 0]], 1.05, ({ t, d, tone }) => (t > 3 && t < 8 ? wrap("e")({ t, d, tone }) : "s" + tone));
    s.ball(1.8, 0, 1.4, "g"); band(s, 9.6, 11, "g"); band(s, 14, 15.6, "g", 1.8);
    s.lay((u, v) => {
      const a = Math.hypot(u - C[0], v), b = Math.hypot(u - C[0] - 3.8, v);
      if (a > R || b < 5.7) return "";
      const rim = Math.min(R - a, b - 5.7);
      if (rim < 0.95) return "s" + (R - a < b - 5.7 ? (v < -2 ? 5 : v < 3 ? 4 : 3) : (v > 2 ? 5 : v > -3 ? 3 : 2));
      return "e" + (rim > 2 ? 3 : v < 0 ? 3 : 2);
    }, { ink: 1 });
    SET.forEach(([deg, r, big], i) => {
      const [u, v] = off(C[0], C[1], r, deg), gone = i < f;
      const [px, py] = s.xy(u, v).map(Math.round), key = (near) => (gone ? "e1" : near ? "W" : "g4");                 // a cross of light, on whole pixels
      s.at(px, py, key(true));
      for (const [x, y] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) for (let k = 1; k <= (big > 1.6 ? 2 : big > 1.2 ? 1 : 0); k++) s.at(px + x * k, py + y * k, key(false));
    });
    // the star that hangs in its arms, and twinkles
    const [hx, hy] = s.xy(26.4, 0).map(Math.round);
    s.at(hx, hy, "W"); for (const [x, y] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) for (let k = 1; k <= (f % 2 ? 1 : 2); k++) s.at(hx + x * k, hy + y * k, k === 1 ? "g5" : "g4");
    return s.g; } });
}

// ---- WELLSPRING TOME (Orange) -- the book lies open and a cup of silver and glass stands on it. FRAMES: how full the
// cup is; full, it stands over its rim and runs down on the pages.
{ const W = 24, H = 22, C = 11.6;
  const palette = { ...ramp("c", ["101A3E", "1C3064", "2C4E90", "4A7AC0", "94BCEC"]), ...ramp("p", PAPER), ...ramp("s", SILVER), ...ramp("m", MANA), W: "FFFFFF", k: "141A3A", h: "39466E" };
  sprites.push({ path: "Content/Items/Weapons/Magic/WellspringTome", W, H, frames: 5, ticks: 9, palette, dark: "060A1C", glow: ["m3", "m4", "m5", "W"], draw: (f) => {
    const s = F.flat(W, H, palette);
    s.plate([[0.4, 10.6], [C, 13], [C, 21.2], [0.4, 18.8]], "c", { bevel: 1.1, face: 3 }); s.plate([[C, 13], [22.8, 10.6], [22.8, 18.8], [C, 21.2]], "c", { bevel: 1.1, face: 2 });
    for (const e of [-1, 1]) s.lay((u, v) => {
      const q = (u - C) * e, top = 10.6 - Math.sin(clamp(q / 9.6, 0, 1) * Math.PI) * 1.6 + (9.6 - q) * 0.12, d = v - top;
      if (q < 0 || q > 9.6 || d < 0 || d > 8) return "";
      return d > 7 ? "p" + (mod(u, 2) < 1 ? 1 : 2) : q < 1.4 ? "p2" : d < 1 ? "p5" : mod(d, 2) < 1 && q > 3 && q < 8.6 && d < 6 ? "p3" : "p4";
    }, { ink: 1 });
    for (const [u, v] of [[1.2, 11.4], [1.2, 18.2], [22, 11.4], [22, 18.2]]) s.ball(u, v, 1.2, "s", { ink: 1 });
    // the cup: foot, stem, and a bowl you can see into
    s.tube([[C, 12.6], [C, 21]], 1, () => "c2", { ink: 0 });                                                 // the spine
    s.lay((u, v) => { const m = Math.hypot((u - C) / 5, (v - 16.2) / 2); return m > 1 ? "" : "s" + (v > 17 ? 2 : u > C + 1.6 ? 3 : v < 15.4 ? 5 : 4); }, { ink: 1 });
    s.tube([[C, 10.4], [C, 15.8]], [[0, 1.7], [2.4, 0.9], [5.4, 1.4]], "s", { ink: 1 });
    const LIP = 3.2, DEEP = 8, half = (y) => 6 * Math.sqrt(Math.max(0, 1 - ((y - LIP) / DEEP) ** 2)), level = LIP + 1 + (1 - f / 4) * 6;
    s.lay((u, v) => {
      const x = Math.abs(u - C), w = half(v);
      if (v < LIP || v > LIP + DEEP || x > w + 0.2) return "";
      if (v < LIP + 1) return "s" + (u < C - 2 ? 5 : u < C + 3 ? 4 : 3);                                   // the lip
      if (x > w - 1) return "s" + (u < C ? 4 : 2);                                                    // its silver
      if (u < C - 2.4 && u > C - 3.6 && v < 8) return v < level ? "h" : "m5";                               // the glass takes the light
      return v < level ? "k" : v < level + 1 ? "m5" : mod(u + v * 0.6 + f, 5) < 1.2 ? "m4" : v > 8.6 ? "m2" : "m3";
    }, { ink: 1 });
    if (f === 4) {                                                                                 // brimming
      s.oval(C, LIP + 0.2, 4.6, 1.9, ({ dv, m }) => (dv > 0.45 ? "" : m > 0.75 ? "m4" : "W"), { ink: 0 });
      s.tube([[C - 5.8, 3.8], [C - 6.6, 8], [C - 6, 13.4]], 0.85, ({ t }) => (mod(t, 4) < 1.6 ? "W" : "m4"), { ink: 1 });
      s.tube([[C + 5.8, 3.8], [C + 6.4, 7], [C + 7, 16]], 0.85, ({ t }) => (mod(t + 2, 4) < 1.6 ? "W" : "m4"), { ink: 1 });
      for (const [u, v] of [[C - 3, 0.8], [C + 2.6, 0.6], [C - 7.8, 5.4], [C + 8, 5]]) s.dot(u, v, "m4", { free: true });
    } else if (f) s.dot(C + [0, 2, -2, 1][f], level + 2.4, "W");
    return s.g; } });
}

// ---- ARCANE SIPHON (Light Red) -- a pale staff that ends in three horns of silver, ribbed like throats. FRAMES: how many
// of them drink: a throat at work burns violet, and motes run into it.
{ const N = 28;
  const palette = { ...ramp("s", ["34304E", "68648A", "A29EC2", "DAD8EE", "FCFAFF"]), ...ramp("b", MANA), ...ramp("v", VIOLET), k: "160C2A", W: "FFFFFF" };
  const HORNS = [{ path: [[17, 0], [22, 0], [28.6, 0]], r: [[0, 1], [5, 1.2], [11.6, 3.1]], a: 0 }, { path: [[15.4, -0.6], [18.4, -4.6], [23.6, -9.4]], r: [[0, 0.9], [5, 1.2], [12, 2.7]], a: -44 }, { path: [[15.4, 0.6], [18.4, 4.6], [23.6, 9.4]], r: [[0, 0.9], [5, 1.2], [12, 2.7]], a: 44 }];
  sprites.push({ path: "Content/Items/Weapons/Magic/ArcaneSiphon", W: N, H: N, frames: 4, ticks: 9, palette, dark: "0E0A1C", glow: ["v3", "v4", "v5", "W"], draw: (f) => {
    const s = F.forge(N, palette);
    s.tube([[1.8, 0], [18, 0]], 1.2, ({ t, d, tone }) => (t > 4 && t < 9.6 ? wrap("b")({ t, d, tone }) : "s" + tone));
    s.ball(2, 0, 1.6, "b"); band(s, 11.6, 13, "b", 1.7); band(s, 14.6, 16.4, "b", 2);
    [1, 2, 0].forEach((i) => {
      const { path, r, a } = HORNS[i], on = f > [0, 1, 2][i];
      s.tube(path, r, ({ t, tone, long }) => (t > long - 1.1 ? "s5" : mod(t, 2.6) < 0.8 && t > 2 ? "s" + Math.max(1, tone - 2) : (on && mod(t - f, 5.2) < 1.2 ? "v4" : "s" + tone)), { ink: 9 });
      const end = path[2], big = r[2][1];
      s.lay((u, v) => {                                                                            // the mouth, seen a little from the front
        const c = Math.cos((a * Math.PI) / 180), n = Math.sin((a * Math.PI) / 180), x = (u - end[0]) * c + (v - end[1]) * n, y = (v - end[1]) * c - (u - end[0]) * n;
        const m = Math.hypot((x - 0.1) / 1.6, y / (big + 0.2));
        return m > 1 ? "" : m > 0.72 ? "s" + (y < 0 ? 5 : 3) : on ? (m < 0.36 ? "W" : "v4") : "k";
      }, { ink: 0 });
      if (on) for (const [r1, d1] of [[3.4, 12], [5.4, -10]]) { const p = off(end[0], end[1], r1 - (f % 2) * 0.4, a + d1); s.dot(p[0], p[1], "v4", { free: true }); }
    });
    return s.g; } });
}

// ---- RECURSION SCEPTER (Pink) -- rose gold, and its crown is a square with a square on each corner, and a square on
// each corner of those. FRAMES: how deep the light has gone in: the heart, the corners, their corners, everything.
{ const N = 28, X = 17, Y = 10;
  const palette = { ...ramp("r", ["4C1C34", "8E3C58", "CC6E86", "F6AEB8", "FFE4E2"]), ...ramp("g", METAL.gold), ...ramp("e", ["2A0A32", "501A5C", "7E2E88"]), ...ramp("m", ["9C2A8C", "E04CC0", "FF90E0", "FFD0F4"]), W: "FFFFFF" };
  const SQUARES = [[0, X, Y, 4]];
  for (const [dx, dy] of [[1, -1], [-1, -1], [1, 1]]) {
    const x = X + dx * 4, y = Y + dy * 4;
    SQUARES.push([1, x, y, 2]);
    for (const [ex, ey] of [[1, -1], [-1, -1], [1, 1], [-1, 1]]) if (ex !== -dx || ey !== -dy) { const far = [x + ex * 2, y + ey * 2]; if (Math.max(Math.abs(far[0] - X), Math.abs(far[1] - Y)) > 5) SQUARES.push([2, far[0] + ex, far[1] + ey, 1]); }
  }
  sprites.push({ path: "Content/Items/Weapons/Magic/RecursionScepter", W: N, H: N, frames: 4, ticks: 8, palette, dark: "180818", glow: ["m3", "m4", "W"], draw: (f) => {
    const s = F.forge(N, palette);
    s.tube([[1.8, 0], [18.4, 0]], 1.15, ({ t, d, tone }) => (t > 4 && t < 9 ? wrap("e", 3, 3, 2)({ t, d, tone: Math.min(tone, 3) }) : "r" + tone));
    s.lay((u, v) => (Math.abs(u - 2) + Math.abs(v) < 2.1 ? "g" + (v < 0 ? 5 : 3) : ""), { ink: 1 });
    band(s, 10.6, 12, "g", 1.7); band(s, 14, 16, "g", 2);
    for (const level of [2, 1, 0]) for (const [l, x, y, r] of SQUARES) {
      if (l !== level) continue;
      const lit = f === 3 || f === l;
      for (let dy = -r; dy <= r; dy++) for (let dx = -r; dx <= r; dx++) {
        const d = Math.max(Math.abs(dx), Math.abs(dy)), edge = dx + dy;
        let k = d === r ? "r" + (edge < -r + 1 ? 5 : edge < 1 ? 4 : edge < r ? 3 : 2) : "";
        if (l === 0 && d < r) k = d === 3 ? "e1" : d === 2 ? "g" + (edge < 0 ? 5 : 3) : d === 1 ? (lit ? "m3" : "e2") : lit ? "W" : "e3";
        if (l === 1 && d < r) k = d === 1 ? (lit ? "m3" : "e1") : lit ? "W" : "g4";
        if (l === 2 && d < r) k = lit ? "W" : "e2";
        if (l === 2 && lit && d === r) k = "m3";
        s.at(x + dx, y + dy, k);
      }
    }
    return s.g; } });
}

// ---- LOOPSTAFF (Lime) -- a staff that ends in a great ring, plaited of two strands with no end. FRAMES: how hot it runs:
// a third of the ring turns to gold for every ring caught.
{ const N = 28, C = 25.6, R = 6.7;
  const palette = { ...ramp("s", SILVER), ...ramp("t", ["0E4A48", "1E8478", "4CCCAA", "A2F4D6", "F0FFFA"]), ...ramp("h", ["8A3A10", "D87A1C", "FFC240", "FFEC9A", "FFFFF0"]), W: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/Loopstaff", W: N, H: N, frames: 4, ticks: 7, palette, dark: "081C22", glow: ["h3", "h4", "h5", "W"], draw: (f) => {
    const s = F.forge(N, palette);
    s.tube([[1.8, 0], [18, 0]], 1.15, ({ t, d, tone }) => (t > 4 && t < 9.4 ? wrap("t")({ t, d, tone }) : "s" + tone));
    s.ball(2, 0, 1.7, "t"); band(s, 11, 12.4, "t", 1.7);
    const strand = (which) => s.lay((u, v) => {
      const a = Math.atan2(v, u - C), r = Math.hypot(u - C, v), way = Math.sin(a * 5) * 1.25, d = r - R - (which ? way : -way);
      if (Math.abs(d) > 1.05) return "";
      const hot = mod((Math.PI - a) / (Math.PI * 2), 1) < f / 3 + 0.001, out = (Math.cos(a) * 0.4 - Math.sin(a) * 0.916) * (d > 0 ? 1 : -1) * Math.min(1, Math.abs(d));
      const tone = clamp((out > 0.3 ? 5 : out > -0.2 ? 4 : 3) - (which ? 1 : 0), 1, 5);
      return (hot ? "h" : which ? "s" : "t") + tone;
    }, { ink: 2 });
    strand(1); strand(0);
    s.lay((u, v) => (u > 15.4 && u < 20 && Math.abs(v) < 1 + (u - 15.4) * 0.42 ? "s" + (v < -0.8 ? 5 : v < 0.8 ? 4 : 2) : ""), { ink: 1 });   // the fork that holds it
    band(s, 14.4, 16, "t", 1.9);
    if (f) for (let i = 0; i < f; i++) { const p = off(C, 0, R + 3, [200, 80, -40][i]); s.dot(p[0], p[1], "h4", { free: true }); }
    if (f === 3) s.lay((u, v) => (Math.hypot(u - C, v) < 1.2 ? "W" : ""), { ink: 0 });
    return s.g; } });
}

// ---- BOUNDLESS ORB (Yellow) -- a gold claw closed on a hole, its disc of light turning about it. FRAMES: four of the disc
// as it turns; in the fifth the hole has gone out into the world and the claw holds nothing.
{ const N = 28, C = 26.4;
  const palette = { ...ramp("g", METAL.gold), ...ramp("l", ["1C1030", "342050", "543880", "8464B8", "BEA0E8"]), ...ramp("m", MANA), ...ramp("v", VIOLET), k: "05030F", W: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/BoundlessOrb", W: N, H: N, frames: 5, ticks: 8, palette, dark: "0C0818", glow: ["m3", "m4", "m5", "v3", "v4", "W"], draw: (f) => {
    const s = F.forge(N, palette), out = f === 4;
    s.tube([[1.8, 0], [18, 0]], 1.2, ({ t, d, tone }) => (t > 4 && t < 10 ? wrap("l")({ t, d, tone }) : "g" + tone));
    s.ball(2, 0, 1.7, "l"); band(s, 11.4, 13, "l", 1.7);
    for (const e of [-1, 1]) s.tube([[15.6, 0], [18, 4.6 * e], [23.4, 8 * e], [29.6, 6.8 * e], [32.4, 3.2 * e]], [[0, 1.7], [9, 1.4], [15, 1], [21, 0.3]], "g");      // the claw
    s.tube([[14.6, 0], [19, 0]], [[0, 1.9], [4.4, 0.8]], "g"); band(s, 14, 15.4, "l", 2.1);
    const [cx, cy] = s.xy(C, 0).map((q) => q + 0.5);
    if (out) { for (const [a, r] of [[20, 2.6], [140, 3.2], [260, 2.4]]) { const p = off(C, 0, r, a); s.dot(p[0], p[1], "v3", { free: true }); } s.dot(C, 0, "W", { free: true }); return s.g; }
    // (level with the ground, as the hole itself is drawn, however the staff lies)
    for (let y = 0; y < N; y++) for (let x = 0; x < N; x++) {
      const dx = x + 0.5 - cx, dy = y + 0.5 - cy, r = Math.hypot(dx, dy), e = Math.hypot(dx / 7.4, (dy - 0.6) / 2.2), a = Math.atan2((dy - 0.6) / 2.2, dx / 7.4), bright = mod(a - f * Math.PI / 2, Math.PI * 2) < 1.5;
      let k = "";
      if (r < 5.4 && r >= 4.4 && dy < 1) k = bright || dx < -1 ? "m4" : dx > 2 ? "v3" : "m3";              // its far side, bent over the top
      if (r < 4.4) k = r > 3.5 ? (dy > 1 ? "m3" : "W") : "k";
      if (e < 1 && e > 0.5 && (dy > 0.2 || r > 4.4)) k = bright ? "W" : e > 0.82 ? (dx > 0 ? "v3" : "m3") : dx > 1 ? "v4" : "m4";
      if (k) s.at(x, y, k);
    }
    return s.g; } });
}

// ---- CODEX OF THE INFINITE (Red) -- the last page: a great book of violet boards and gold. FRAMES: how far it stands
// open, with every three gates; the light in it is an infinity, drawn a little longer each time.
{ const W = 26, H = 21, C = 12.6;
  const palette = { ...ramp("c", ["1C1040", "342068", "543A9C", "8464D0", "C4A8F8"]), ...ramp("g", METAL.gold), ...ramp("p", PAPER), W: "FFFFFF", M: "FFE27A", O: "FFF6C8", v: "7A2EE0", V: "C46CFF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/CodexOfTheInfinite", W, H, frames: 4, ticks: 9, palette, dark: "0C061E", glow: ["M", "O", "W", "v", "V"], draw: (f) => {
    const s = F.flat(W, H, palette), w = [5.2, 7.8, 10, 12][f], tilt = [3.4, 2.8, 2, 1.2][f], top = 4.4, tall = 11.6;
    s.plate([[C - w, top + 1.4 - tilt * 0.4], [C, top + 1.4 + tilt * 0.6], [C, top + 1.4 + tilt * 0.6 + tall], [C - w, top + 1.4 - tilt * 0.4 + tall]], "c", { bevel: 1.1, face: 3 });
    s.plate([[C, top + 1.4 + tilt * 0.6], [C + w, top + 1.4 - tilt * 0.4], [C + w, top + 1.4 - tilt * 0.4 + tall], [C, top + 1.4 + tilt * 0.6 + tall]], "c", { bevel: 1.1, face: 2 });
    const wide = w - 1.4, edge = (q) => top + 1 + tilt * (0.6 - q / wide) - Math.sin(clamp(q / wide, 0, 1) * Math.PI) * (0.6 + f * 0.5);
    for (const e of [-1, 1]) s.lay((u, v) => {
      const q = (u - C) * e, d = v - edge(q);
      if (q < 0 || q > wide || d < 0 || d > tall - 1) return "";
      return d > tall - 2 ? "p" + (mod(u, 2) < 1 ? 1 : 2) : q < 1 + (3 - f) * 0.3 ? "O" : d < 1 ? "p5" : mod(d, 2) < 1 && q > 2 && q < wide - 1.2 && d < tall - 3 && f > 0 ? "p3" : e < 0 ? "p4" : f ? "p4" : "p3";
    }, { ink: 1 });
    for (const e of [-1, 1]) for (const v of [top + 2.2 - tilt * 0.4, top + 0.8 - tilt * 0.4 + tall]) s.ball(C + e * (w - 0.8), v, 1.3, "g", { ink: 1 });
    s.tube([[C, top + tall + tilt * 0.6 - 0.6], [C, top + tall + tilt * 0.6 + 1.4]], 1, "g");
    // the infinity over the pages, in light: as much of it as there are gates
    const long = [0.3, 0.56, 0.8, 1][f], half = Math.min(9, w - 2.2), mid = top + tall * 0.5 - 0.4;
    for (let i = 0; i <= 150; i++) {
      const t = (i / 150) * long * Math.PI * 2 + Math.PI / 2, n = Math.sin(t), c = Math.cos(t), q = 1 + n * n, x = C + (half * c) / q, y = mid + (half * 1.05 * n * c) / q;
      s.dot(x, y, i > 150 - 10 && f < 3 ? "V" : "v");
    }
    for (const [u, v] of [[], [[C, 2.6]], [[C - 3, 2], [C + 4, 1.2]], [[C - 6, 0.8], [C + 0.4, 1.4], [C + 6.6, 0.6], [C + 11.6, 2]]][f]) s.dot(u, v, "M", { free: true });
    return s.g; } });
}

// ---- INFINITY TOME (the Infinity Mage's promotion) -- not a bound book: a strip of paper folded back and forth between
// two boards, a charm on every fold, to be torn off and stuck on things. FRAMES: how much of it is paid out.
{ const W = 24, H = 19, C = 11.6;
  const palette = { ...ramp("c", ["101A3E", "1C3064", "2C4E90", "4A7AC0", "94BCEC"]), ...ramp("s", SILVER), ...ramp("p", PAPER), i: "2C3A9C", M: "4E8EFA", N: "C8E6FF", R: "C03A3A" };
  sprites.push({ path: "Content/Items/Weapons/Promotion/InfinityTome", W, H, frames: 4, ticks: 9, palette, dark: "060A1C", glow: ["M", "N"], draw: (f) => {
    const s = F.flat(W, H, palette), folds = 6, p = [1.3, 1.9, 2.5, 3][f], x0 = C - (folds * p) / 2, deep = [2.6, 2.2, 1.8, 1.4][f];
    const arch = (u) => -1.6 * Math.cos(clamp((u - C) / 11, -1, 1) * Math.PI / 2) * (0.4 + f * 0.25);
    const board = (e) => { const x = C + e * (folds * p / 2), a = e < 0 ? x - 2.8 : x - 0.2, b = e < 0 ? x + 0.2 : x + 2.8, y = 3.6 + arch(x); s.plate([[a, y + (e < 0 ? 0.6 : 0)], [b, y + (e < 0 ? 0 : 0.6)], [b, y + 12.4 + (e < 0 ? 0 : 0.6)], [a, y + 12.4 + (e < 0 ? 0.6 : 0)]], "c", { bevel: 0.9, face: e < 0 ? 4 : 2 }); return [(a + b) / 2, y]; };
    const ends = [board(-1), board(1)];
    for (let i = 0; i < folds; i++) {
      const a = x0 + i * p, up = i % 2 === 0;
      s.lay((u, v) => {
        const q = (u - a) / p;
        if (q < 0 || q >= 1.02) return "";
        const y = 4 + arch(u) + (up ? q : 1 - q) * deep, d = v - y;
        if (d < 0 || d > 11) return "";
        return d < 1 ? "p5" : d > 10 ? "p2" : q > 1 - 0.9 / p && !up ? "p5" : up ? "p4" : "p3";
      }, { ink: 0 });
      if (p > 1.6 && up) {                                                                          // the charm on each leaf that faces us
        const u = a + p / 2, y = 6 + arch(u) + deep / 2, ink = f === 3 ? "M" : "i";
        for (let d = 0; d < 6; d++) s.dot(u, y + d, ink);
        if (p > 2.4) { s.dot(u - 1, y + 1, ink); s.dot(u + 1, y + 1, ink); s.dot(u - 1, y + 4, ink); s.dot(u + 1, y + 3, ink); if (f === 3) s.dot(u, y + 1, "N"); }
        s.dot(u, y + 7, "R");                                                                         // and its seal
      }
    }
    ends.forEach(([u, y]) => { for (const v of [y + 1.6, y + 11.4]) s.ball(u, v, 1, "s", { ink: 1 }); s.dot(u, y + 6.6, "s5"); });
    s.stroke([[ends[1][0], ends[1][1] + 12], [ends[1][0] + 0.6, 17.6]], "R", { free: true });                                     // its cord
    if (f > 0) for (const [u, v] of [[], [[C, 1]], [[C - 4, 1.2], [C + 5, 0.8]], [[C - 6, 1.4], [C + 0.6, 0.4], [C + 7.4, 1.4]]][f]) s.dot(u, v, "M", { free: true });
    return s.g; } });
}
void add;

module.exports = { name: "InfinityArsenal", sprites };
