// THE ELEMENTAL ARSENAL, drawn a second time (D-078, 2026-12-24): each staff looks the way it fights
// (D-077). The first redraw (D-069) gave them fifteen different knobs on the same stick; here the outline
// alone says which is which -- a hand about to snap, a string of crackers, a pair of wings, a war fan, a
// fist of stone, a tree. Where a staff has something to count, its frames are that count and not a loop
// (HeldFrame in its C#): the stones still in the Granite Core, the charge of the Storm Orb, the fist of the
// Seismic Scepter closing, the page of the Grimoire, the season of the Heart.
//
// Every staff lies on the diagonal, its head at HeldStaff's fractions: at N along the axis, whatever N is.
// The two books lie open and level, and cast from their right-hand edge. (The Sage Scepter, the wand
// and the two ore scepters have their own files.)
"use strict";
const F = require("../weapon-forge.js");
const { ramp, wrap, clamp, mod, METAL } = F;

const FIRE = ["7A1C10", "D0421A", "FF7A26", "FFB848", "FFF2B4"], WATER = ["1A3680", "2C66C4", "4A9AF0", "98D6FF", "ECFAFF"];
const WIND = ["1C6450", "389E7C", "70D89E", "B8F4CA", "F2FFF6"], EARTH = ["4A2A16", "885224", "C08646", "E6BE78", "FFEABC"];
const ICE = ["22507E", "3A86BA", "6CC0E8", "AEE8FC", "E8FCFF", "FFFFFF"];
const sprites = [];
// a point at a distance and an angle (degrees, + toward the edge side) from another
// A ring of metal round a shaft: straight, not a bead.
const band = (s, a, b, mat, r = 1.5) => s.lay((u, v) => (u >= a && u <= b && Math.abs(v) <= r ? mat + (v < -r * 0.45 ? 5 : v < r * 0.1 ? 4 : v < r * 0.55 ? 3 : 2) : ""), { ink: 1 });
const off = (u, v, r, deg) => [u + r * Math.cos((deg * Math.PI) / 180), v + r * Math.sin((deg * Math.PI) / 180)];

// ---- EMBER SPARK (fire) -- a hand of charred wood, thumb and middle finger pressed together over an ember:
// about to snap. The cracks in the char breathe with it.
{ const N = 22;
  const palette = { ...ramp("w", ["1C1216", "36242A", "5A3C38", "86604E", "B48C6C"]), ...ramp("r", METAL.bronze), D: "A82C10", L: "FF7A22", M: "FFC44C", W: "FFF8D0" };
  sprites.push({ path: "Content/Items/Weapons/Magic/EmberSpark", W: N, H: N, frames: 4, ticks: 7, palette, dark: "120A0C", glow: ["D", "L", "M", "W"], draw: (f) => {
    const s = F.forge(N, palette), hot = [0, 1, 2, 1][f];
    s.tube([[2, 0], [8, 0.3], [14.6, 0]], [[0, 1.15], [9, 1], [12.6, 1.5]], ({ t, tone }) => (t > 2.6 && t < 7 && mod(t, 2) < 0.9 ? "r" + clamp(tone + 1, 2, 5) : "w" + tone));
    s.ball(1.8, 0, 1.5, "w");
    s.tube([[17, -2.2], [20.4, -5.4], [23.4, -6.8]], [[0, 1.2], [7, 0.8]], "w");                             // the forefinger, pointing on
    s.oval(16.6, 0, 3, 2.9, "w", { bulge: 0.9 });                                                   // the palm
    s.tube([[17.6, 1.9], [20, 3.7], [22.2, 1.7]], [[0, 1.2], [6, 0.85]], "w");                           // the thumb
    s.tube([[18.6, -1.2], [21.6, -2.6], [22.7, -0.4]], [[0, 1.15], [6, 0.8]], "w");                      // the middle finger, down on it
    s.stroke([[14, -0.6], [16.2, 0.6], [17.4, -0.8]], ["D", "L", "M"][hot]); s.dot(18.4, 1.4, ["D", "D", "L"][hot]);
    s.ball(23.2, 1, [0.9, 1.3, 1.7][hot], ({ m }) => (m < 0.5 ? "W" : "M"), { ink: 0 });                  // the ember between them
    for (const [u, v] of [[[25.6, -1.6]], [[26.2, 0.6], [24.4, 3.4]], [[27, -1.2], [25.8, 3.2], [25.4, -2.8]], [[27.4, 1.6], [26, -3.4]]][f]) s.dot(u, v, "L", { free: true });
    return s.g; } });
}

// ---- SPARK ROD (fire) -- an iron pole crooked at the top, and from the crook hangs a string of red crackers;
// the fuse at the end of the string is lit.
{ const N = 24;
  const palette = { ...ramp("i", METAL.iron), ...ramp("l", METAL.leather), ...ramp("c", ["5A0E16", "A01C22", "DC3A2C", "FF7A54", "FFC0A0"]), ...ramp("g", METAL.gold), k: "6A5646", M: "FFB83C", W: "FFFCE0" };
  const HANG = [[25.2, 2.6], [23.4, 4.6], [21.2, 6.6], [18.8, 8.6]];                               // straight down, as the staff lies
  sprites.push({ path: "Content/Items/Weapons/Magic/SparkRod", W: N, H: N, frames: 4, ticks: 6, palette, dark: "100C12", glow: ["M", "W"], draw: (f) => {
    const s = F.forge(N, palette);
    s.stroke([[24.6, -0.4], ...HANG, [17.4, 10]], "k", { free: true });
    HANG.forEach(([u, v], i) => {                                                               // two to a knot, one to each side
      for (const e of [-1, 1]) {
        if (i === 3 && e === 1) continue;
        const d = [e * 0.72 - 0.25, e * 0.72 + 0.25], a = [u + d[0] * 0.8, v + d[1] * 0.8], b = [u + d[0] * 3.3, v + d[1] * 3.3];
        s.tube([a, b], 1, ({ t, tone, long }) => (t > long - 0.7 ? "g" + clamp(tone + 1, 2, 5) : "c" + tone), { ink: 1 });
      }
    });
    s.tube([[1.6, 0], [15, 0], [19.6, -1.4], [23.2, -3.4], [26, -2.4], [25.4, 0.4]], [[0, 1.15], [20, 0.95], [29, 0.8]], ({ t, d, tone }) => (t > 3.6 && t < 10 ? wrap("l")({ t, d, tone }) : "i" + tone));
    band(s, 1, 2.8, "g"); band(s, 10.4, 11.8, "g"); s.tube([[17, -0.5], [17.6, -0.8]], 1.3, "g");
    const [u, v] = [17 - (f % 2) * 0.4, 10.4 + (f % 2) * 0.4];                                      // the fuse
    s.ball(u, v, f % 2 ? 0.8 : 1.2, () => "W", { ink: 0 });
    for (const [a, r] of [[[100, 2.6], [200, 2.4]], [[150, 3], [60, 2.6]], [[120, 3.2], [215, 2.8]], [[80, 2.4], [170, 3]]][f]) { const p = off(u, v, r, a); s.dot(p[0], p[1], "M", { free: true }); }
    return s.g; } });
}

// ---- BOREAL STAFF (water) -- pale birch with its black scars, a ruff of packed snow, and out of it five
// lances of ice spread like a fan: the ones it hangs in the air behind you. A glint goes from one to the next.
{ const N = 24;
  const palette = { ...ramp("w", ["40383C", "766A66", "ACA094", "D8CEBC", "F8F2E2"]), ...ramp("n", ["6E86A8", "A8BED6", "D8E6F2", "F6FBFF", "FFFFFF"]), ...ramp("c", ICE), ...ramp("l", METAL.leather), G: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/BorealStaff", W: N, H: N, frames: 5, ticks: 7, palette, dark: "141A2A", glow: ["G"], draw: (f) => {
    const s = F.forge(N, palette);
    s.tube([[1.6, 0], [18, 0]], 1.1, ({ t, d, tone }) => (t > 5 && t < 10 ? wrap("l")({ t, d, tone }) : mod(t + (d > 0 ? 2 : 0), 4.4) < 0.8 ? "w1" : "w" + tone));
    [[-74, 5.4], [74, 5.4], [-38, 8.4], [38, 8.4], [0, 11.4]].forEach(([a, long], i) => {
      const lit = f === [0, 4, 1, 3, 2][i];
      s.blade({ path: [off(19.4, 0, 1, a), off(19.4, 0, long, a)], wide: [[[0, 0.7], [2, 1.25], [long - 1, 0]], [[0, 0.7], [2, 1.25], [long - 1, 0]]], skin: ({ t, d, long: L }) => (lit && Math.abs(t - L * 0.5) < 1.2 ? "G" : t > L - 2 ? "c5" : d < 0 ? "c5" : t < 2.4 ? "c2" : "c3") });
    });
    for (const [u, v, r] of [[18.8, -2, 1.7], [18.6, 2, 1.7], [19.8, 0, 2]]) s.ball(u, v, r, "n", { ink: 2 });
    s.ball(1.8, 0, 1.4, "n");
    return s.g; } });
}

// ---- GRANITE CORE (earth) -- a pole of dressed granite, a glowing core at its head, and five stones set
// about the core like petals. FRAMES: the stones it has thrown up round you are gone from it (0 out .. 5 out),
// and the barer the core, the brighter.
{ const N = 26;
  const palette = { ...ramp("k", ["1C2140", "343C66", "566090", "828EBC", "B8C2E2"]), ...ramp("s", METAL.steel), D: "1E4CB0", B: "3C94FF", C: "A8E4FF", W: "F2FDFF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/GraniteCore", W: N, H: N, frames: 6, ticks: 9, palette, dark: "0C0E1C", glow: ["D", "B", "C", "W"], draw: (f) => {
    const s = F.forge(N, palette), U = 24.4;
    s.tube([[1.8, 0], [18.6, 0]], 1.25, ({ t, d, tone }) => (mod(t * 3 + Math.round(d) * 5, 11) < 1.6 ? "k" + clamp(tone + 1, 1, 5) : "k" + tone));
    for (const [a, b] of [[1.4, 2.8], [9.4, 10.6], [16.4, 17.8]]) band(s, a, b, "s");
    [180, 180 - 72, 180 + 72, 180 - 144, 180 + 144].map((a) => a - 180).forEach((a, i) => {                        // from the front one back
      const [x, y] = off(U, 0, 4.7, a), full = [0, 2, 1, 4, 3].indexOf(i) >= f;
      if (!full) return;
      const ring = [0, 60, 120, 180, 240, 300].map((q, j) => off(x, y, [2.7, 2.2, 2.6, 2.3, 2.8, 2.2][(j + i) % 6], q + a + 12));
      s.plate(ring, "k", { bevel: 1, tones: [5, 4, 2, 1], face: 3, ink: 2 });
    });
    const r = 2.1 + f * 0.24;
    s.ball(U, 0, r + 0.9, ({ m }) => (m < 0.99 ? (f > 2 ? "B" : "D") : "k1"), { ink: 1 });
    s.ball(U, 0, r, ({ m, tone }) => (m < 0.42 ? "W" : tone > 3 || f > 3 ? "C" : "B"), { ink: 0 });
    return s.g; } });
}

// ---- GALE SCEPTER (wind) -- a wanderer's glider: an ash pole with two wings of cloth on ribs, spread at its
// head, and two ribbons that never lie still.
{ const N = 26;
  const palette = { ...ramp("w", METAL.wood), ...ramp("s", METAL.steel), ...ramp("v", ["1A5A50", "2E8E74", "58C498", "9CECBE", "E0FFEA"]), ...ramp("o", ["7A4A1E", "C88A34", "F4C862", "FFF0B8"]), W: "F4FFF8" };
  sprites.push({ path: "Content/Items/Weapons/Magic/GaleScepter", W: N, H: N, frames: 4, ticks: 7, palette, dark: "10201E", glow: ["W"], draw: (f) => {
    const s = F.forge(N, palette), beat = [0, 0.5, 0.9, 0.5][f];
    for (const e of [-1, 1]) {                                                                  // the ribbons, from the collar back
      const w = (i) => e * (1.6 + i * 0.75) + Math.sin(i * 1.1 + (f * Math.PI) / 2 + (e > 0 ? 1 : 0)) * 0.9 * Math.min(1, i / 2);
      s.tube([0, 1, 2, 3, 4, 5].map((i) => [15.6 - i * 1.5, w(i)]), [[0, 0.7], [8, 0.55]], ({ t }) => "o" + (mod(t, 3) < 1.4 ? 3 : 2), { ink: 0 });
    }
    s.tube([[1.6, 0], [26, 0]], [[0, 1.15], [20, 1.05], [25, 0.8]], ({ t, tone }) => (t < 2 || (t > 6 && t < 7.4) ? "s" + tone : "w" + tone));
    for (const e of [-1, 1]) {
      const tips = [[28 - beat, e * 4.6], [24.4 - beat, e * 9.6], [19.4 - beat * 0.6, e * 9.2], [16.4, e * 5.6]], root = [[25.4, e * 0.7], [15.8, e * 0.7]];
      const pts = [root[0], tips[0], [25.4 - beat, e * 6.6], tips[1], [21 - beat * 0.8, e * 8], tips[2], [17.6, e * 6.6], tips[3], root[1]];
      s.plate(pts, "v", { bevel: 0.8, tones: [5, 5, 3, 2], face: ({ u, v }) => "v" + (Math.abs(v) < 2.4 ? 2 : Math.abs(v) > 6.4 ? 4 : 3) });
      for (const t of tips.slice(1, 3)) s.stroke([[17.6 + (t[0] - 16) * 0.3, e * 0.9], [t[0] - 0.4, t[1] - e * 0.5]], "w5");         // its ribs
    }
    s.tube([[25, 0], [29.6, 0]], [[0, 1.3], [4.6, 0.3]], "s"); band(s, 14.6, 16.6, "s", 1.7);
    const g = [[27, -7.6], [23, -12], [18, 11.4], [27.6, 7]][f]; s.dot(g[0], g[1], "W", { free: true }); s.dot(g[0] - 1.4, g[1], "W", { free: true });
    return s.g; } });
}

// ---- MAGMA TOME (fire) -- the book lies open: boards of obsidian, leaves burnt brown at the edges, and out of the
// gutter lava wells up, stands on the page, and runs over the edge the book is tipped from.
{ const W = 24, H = 19;
  const palette = { ...ramp("c", ["1A1220", "302032", "523A4E", "806070", "B298A0"]), ...ramp("i", METAL.iron), ...ramp("p", ["3E1E18", "70402A", "A8764A", "D4AC74", "F2D8A4"]), D: "8A1C0C", L: "E04A14", M: "FF8E24", N: "FFCC50", W: "FFF8D0" };
  sprites.push({ path: "Content/Items/Weapons/Magic/MagmaTome", W, H, frames: 4, ticks: 7, palette, dark: "0E080C", glow: ["D", "L", "M", "N", "W"], draw: (f) => {
    const s = F.flat(W, H, palette), C = 11.6, rise = [0, 0.5, 0.9, 0.4][f];
    s.plate([[0.4, 5.4], [C, 8], [C, 17.4], [0.4, 14.8]], "c", { bevel: 1.1, face: 3 }); s.plate([[C, 8], [22.8, 5.4], [22.8, 14.8], [C, 17.4]], "c", { bevel: 1.1, face: 2 });
    const top = (q) => 5.6 - Math.sin(clamp(q / 9.6, 0, 1) * Math.PI) * 1.9 + (9.6 - q) * 0.1;
    for (const e of [-1, 1]) s.lay((u, v) => {                                                      // the leaves
      const q = (u - C) * e, d = v - top(q);
      if (q < 0 || q > 9.6 || d < 0 || d > 9.8) return "";
      const burnt = Math.min(9.6 - q, 8.6 - d) + Math.sin(u * 1.7 + v) * 0.5;                                // eaten in from the edge
      return d > 8.7 ? "p" + (mod(u, 2) < 1 ? 1 : 2) : burnt < 0.7 ? "p1" : burnt < 1.7 ? "p2" : d < 1 ? "p5" : mod(d, 2) < 1 && q > 6 && q < 8 && d < 7 ? "p3" : "p4";
    }, { ink: 1 });
    s.lay((u, v) => {                                                                            // the lava standing on them
      const q = u - C, e = q < 0 ? -1 : 1, d = v - top(Math.abs(q)), reach = (e < 0 ? 5.4 : 7) + rise * 0.8 + Math.sin(d * 1.1 + f * 1.57) * 0.8 - Math.abs(d - 4.6) * 0.5;
      if (Math.abs(q) > reach || d < 0.4 - rise * 0.5 || d > 8.8) return "";
      const rim = Math.min(reach - Math.abs(q), 8.8 - d), w = Math.sin(u * 0.9 + v * 0.8 + f * 1.57) + Math.sin(u * 0.5 - v * 1.1 - f * 1.57);
      return rim < 0.8 ? "L" : Math.abs(q) < 1.3 - d * 0.06 ? "W" : w > 0.7 ? "N" : w > -0.7 ? "M" : "L";
    }, { ink: "p1" });
    for (const [u, from, long] of [[16.4, 9, [14.6, 16, 17.2, 17.8][f]], [14.2, 11, [17.6, 15.2, 15.8, 16.8][f]], [8.4, 11, [15.4, 16.4, 14.8, 15][f]]])                            // and running over
      s.tube([[u, from], [u, long]], 0.8, ({ t, long: l }) => (t > l - 1.2 ? "W" : t > l - 3 ? "N" : "M"), { ink: 1 });
    for (const [u, v] of [[1.2, 6.2], [1.2, 14.2], [22, 6.2], [22, 14.2]]) s.ball(u, v, 1.2, "i", { ink: 1 });
    for (const [u, v] of [[[9, 2.6], [14, 3.4]], [[8.4, 1.4], [15, 2.2]], [[12, 2.8], [15.6, 0.8]], [[11.4, 1.4], [6.6, 1.6]]][f]) s.dot(u, v, "N", { free: true });
    return s.g; } });
}

// ---- ELEMENTAL APPRENTICE STAFF (all four) -- an oak pole with a crescent of gold for a head, open in front
// like a catcher's hand; what floats in it is your element. FRAMES: the four, fire water wind earth.
{ const N = 26;
  const palette = { ...ramp("w", METAL.wood), ...ramp("g", METAL.gold), ...ramp("F", FIRE), ...ramp("A", WATER), ...ramp("V", WIND), ...ramp("T", EARTH) };
  sprites.push({ path: "Content/Items/Weapons/Magic/ElementalApprenticeStaff", W: N, H: N, frames: 4, ticks: 10, palette, dark: "150D10", glow: ["F", "A", "V", "T"].flatMap((e) => [e + 3, e + 4, e + 5]), draw: (f) => {
    const s = F.forge(N, palette), e = ["F", "A", "V", "T"][f], U = 25.4;
    s.tube([[1.8, 0], [19, 0]], 1.15, ({ t, d, tone }) => (t > 5 && t < 10 ? e + clamp(mod(t + d, 2.4) < 0.9 ? 1 : tone - 1, 1, 4) : "w" + tone));
    for (const [a, b] of [[1.2, 2.6], [10.4, 11.6], [16.4, 18.4]]) band(s, a, b, "g");
    for (const side of [-1, 1]) {                                                                // the two horns
      s.tube([[18.4, 0], off(U, 0, 6, side * 140), off(U, 0, 6.4, side * 95), off(U, 0, 6.2, side * 58)], [[0, 1.5], [7, 1.35], [17, 0.35]], "g", { ink: side > 0 ? 0 : 9 });
      s.ball(...off(U, 0, 6.1, side * 122), 1.05, e, { ink: 1 });
    }
    s.ball(19.8, 0, 1.7, "g");
    s.ball(U, 0, 3.3, ({ dv, du, m, tone }) => {
      const q = Math.atan2(dv, du) + m * 2.6;
      return m < 0.36 ? e + 5 : e + clamp((Math.sin(q * 2) > 0.35 ? 1 : 0) + clamp(tone, 2, 4), 2, 5);                         // the ball, turning in on itself
    }, { ink: 0 });
    return s.g; } });
}

// ---- PHOENIX STAFF (fire) -- a firebird perched on red lacquer, breast to the foe, its wings thrown wide:
// gold at the shoulder, red in the vane, white-hot at the tips. They beat.
{ const N = 30;
  const palette = { ...ramp("l", ["3E0A16", "741420", "AE2A2A", "DE5A40", "FFA078"]), ...ramp("g", METAL.gold), ...ramp("F", FIRE), e: "2A0A10" };
  sprites.push({ path: "Content/Items/Weapons/Magic/PhoenixStaff", W: N, H: N, frames: 4, ticks: 6, palette, dark: "1C060C", glow: ["F3", "F4", "F5"], draw: (f) => {
    const s = F.forge(N, palette), beat = [0, 12, 24, 12][f], U = 24.6;
    for (const [v, long] of [[-2.6, 12], [2.6, 12], [0, 10.4]]) s.tube([[23, v * 0.2], [18, v * 0.7 + Math.sin(f * 1.57) * 0.3], [long, v]], [[0, 0.9], [8, 0.9], [13, 0.4]], ({ t, long: L }) => (t > L - 2 ? "F5" : t > L - 4.6 ? "F4" : "F2"), { ink: 0 });
    s.tube([[1.8, 0], [21, 0]], 1.2, "l");
    for (const [a, b] of [[1.2, 2.8], [8, 9], [14.6, 15.6]]) band(s, a, b, "g");
    for (const e of [-1, 1]) {                                                                 // each wing: five feathers off one arm
      const elbow = off(U, e * 1, 5.4, e * (74 + beat * 0.6)), hand = off(U, e * 1, 9.4, e * (66 + beat * 0.8));
      for (let i = 0; i < 6; i++) {
        const k = i / 5, from = [U - 0.6 + (hand[0] - U) * k, e * 1 + (hand[1] - e * 1) * k], long = [4.4, 5.4, 6.2, 6.6, 6, 4.6][i], a = e * (168 - k * 92 + beat * 0.3);
        s.tube([from, off(from[0], from[1], long, a)], [[0, 1.25], [long * 0.6, 1.05], [long, 0.35]], ({ t, d }) => "F" + (t > long - 1.5 ? 5 : t > long * 0.55 ? 4 : d * e < -0.4 ? 3 : 2), { ink: 1 });
      }
      s.tube([[U - 0.4, e * 0.8], elbow, hand], [[0, 1.4], [9, 0.8]], ({ tone, t }) => (t > 8 ? "F5" : "g" + tone), { ink: 1 });
    }
    s.oval(U - 0.4, 0, 3.4, 1.9, "g");                                                           // the breast
    s.tube([[U + 2, -0.2], [U + 5, -0.6]], [[0, 1.5], [3, 1.3]], "g", { ink: 0 });
    s.tube([[U + 6, -0.5], [U + 7.6, 0.3]], [[0, 0.8], [2, 0.3]], () => "F4", { ink: 0 });                  // the beak
    s.dot(U + 5, -1, "e"); for (const v of [-2.4, -1]) s.tube([[U + 3.6, v * 0.6], [U + 2.4, v - 1.6]], 0.55, () => "F5", { ink: 0 });          // eye, crest
    return s.g; } });
}

// ---- GLACIAL SCEPTER (water) -- a wall in the hand: three slabs of blue ice stood side by side in a jaw of
// cold steel, a tall one between two short, sheared off on top like the front of a glacier.
{ const N = 28;
  const palette = { ...ramp("s", METAL.steel), ...ramp("c", ICE), ...ramp("b", ["16305E", "24528E", "3C7EC0", "74B4E4"]), G: "FFFFFF", H: "B4F4FF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/GlacialScepter", W: N, H: N, frames: 4, ticks: 8, palette, dark: "0C162E", glow: ["G", "H"], draw: (f) => {
    const s = F.forge(N, palette);
    s.tube([[1.8, 0], [21, 0]], 1.2, ({ t, d, tone }) => (t > 5 && t < 11 ? "b" + clamp(mod(t + d, 2.6) < 0.9 ? 1 : tone, 1, 4) : "s" + tone));
    for (const [a, b] of [[1.2, 2.8], [11.4, 12.8]]) band(s, a, b, "s");
    [[-5.4, 27.4, 2.3], [5.4, 26.4, 2.3], [0, 34, 3.3]].forEach(([v, top, w], i) => {
      const low = 19.4, sweep = [20, 24, 28, 32][f];
      s.lay((u, y) => {
        const d = y - v, cut = top - Math.abs(d + w * 0.35) * 0.9;                                          // two faces and a sheared top each
        if (Math.abs(d) > w || u < low || u > cut) return "";
        if (Math.abs(u + d * 0.8 - sweep) < 0.8 && d < w * 0.5) return "G";
        const face = d < -w * 0.35 ? 0 : d < w * 0.5 ? 1 : 2, deep = u < low + 3.2 ? 1 : 0;
        return u > cut - 1.5 ? (face ? "c5" : "c6") : face === 0 ? (deep ? "c3" : "c5") : face === 1 ? (deep ? "c2" : i === 2 && u > 26 ? "c4" : "c3") : deep ? "b2" : i ? "c2" : "c2";
      }, { ink: 3 });
    });
    for (const e of [-1, 1]) s.tube([[17.4, 0], [18, e * 4], [19.6, e * 7.8], [23, e * 8.8]], [[0, 1.5], [6, 1.1], [13, 0.4]], "s", { ink: e > 0 ? 0 : 2 });       // the jaw
    s.oval(18.6, 0, 1.9, 2.4, "s"); s.ball(18.6, 0, 1.1, ({ m }) => (m < 0.5 ? "G" : "H"), { ink: 1 });
    return s.g; } });
}

// ---- STORM ORB (wind) -- a ball of glass between two horns of copper, and weather in it. FRAMES: its charge.
// White cloud; grey; the first spark; then black, the bolt standing in it and arcs crawling on the copper.
{ const N = 28;
  const palette = { ...ramp("i", METAL.iron), ...ramp("r", ["4A1E1A", "8A3E24", "CC6E34", "F4A864", "FFDCB0"]), ...ramp("q", ["2A3E6A", "4A6CA0", "86ACD4", "C4E0F4", "FFFFFF"]),
    ...ramp("n", ["34405C", "647694", "A2B4CC", "D8E4F0", "FFFFFF"]), Y: "FFE85A", W: "FFFFE8", V: "8AE8FF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/StormOrb", W: N, H: N, frames: 4, ticks: 8, palette, dark: "0E1220", glow: ["Y", "W", "V"], draw: (f) => {
    const s = F.forge(N, palette), U = 26.4, R = 5.6;
    s.tube([[1.8, 0], [20, 0]], 1.15, ({ t, d, tone }) => (t > 11 ? "r" + clamp(mod(t, 1.7) < 0.7 ? 1 : tone + 1, 1, 5) : "i" + tone));                      // wound with wire
    for (const [a, b] of [[1.2, 2.8], [10, 11.4]]) band(s, a, b, "r");
    s.ball(U, 0, R, ({ du, dv, m }) => {
      const x = du * R, y = dv * R, [sx, sy] = [(x + y) / Math.SQRT2, (y - x) / Math.SQRT2];                               // the cloud floats level, whatever the staff does
      const puff = Math.max(...[[-2.4, 0.6, 1.9], [0, -0.9, 2.3], [2.3, 0.4, 2], [0.2, 0.9, 1.9]].map(([a, b, r]) => 1 - Math.hypot(sx - a, sy - b) / r));
      if (m > 0.86) return "q" + (dv - du * 0.45 < -0.3 ? 5 : dv - du * 0.45 < 0.3 ? 3 : 1);
      if (puff > 0 && sy < 2.4) return "n" + clamp((sy < -1.4 ? 5 : sy < 0.2 ? 4 : sy < 1.4 ? 3 : 2) - f, 1, 5);
      return "q" + (f > 1 ? 1 : sy < 0 ? 2 : 1);
    });
    const px = (x, y) => [U + (x - y) / Math.SQRT2, (x + y) / Math.SQRT2];                        // level again: x right, y down
    if (f > 1) s.stroke([px(1.4, -0.6), px(-0.6, 1.4), px(0.8, 1.6), px(-0.8, 4.4)], f === 3 ? "W" : "Y");
    if (f === 3) { s.stroke([px(-2.6, 0.8), px(-3.4, 2.4), px(-2.4, 3.4)], "Y"); s.stroke([px(2.8, 0.8), px(2.4, 2.6)], "Y"); }
    for (const e of [-1, 1]) s.tube([[19.6, 0], [21, e * 4.6], [25, e * 7.4], [29.4, e * 6.8]], [[0, 1.5], [6, 1.1], [15, 0.4]], "r", { ink: e > 0 ? 0 : 1 });
    s.ball(20, 0, 1.8, "r");
    if (f) for (const [u, v] of [[], [[30.6, 6.4]], [[30.8, -6.4], [30.4, 7.4], [22, 7.6]], [[31, -5.6], [32, -4], [31, 5.4], [32.2, 4], [21, -7.4]]][f]) s.dot(u, v, f === 3 ? "W" : "V", { free: true });
    return s.g; } });
}

// ---- HURRICANE STAFF (wind) -- a war fan off a pirate's wall: seven ribs of iron, sea-green sailcloth between
// them, a white wave rolling across it, a gold skull at the pin.
{ const N = 30;
  const palette = { ...ramp("w", METAL.wood), ...ramp("i", METAL.iron), ...ramp("g", METAL.gold), ...ramp("v", ["0E3E4E", "1A6474", "2E929A", "62C4BC", "B4F0DC"]), ...ramp("f", ["9CC8D8", "D8F2F4", "FFFFFF"]), e: "24101A" };
  sprites.push({ path: "Content/Items/Weapons/Magic/HurricaneStaff", W: N, H: N, frames: 4, ticks: 6, palette, dark: "0C1620", glow: ["f3"], draw: (f) => {
    const s = F.forge(N, palette), U = 18.6, R = 13.4, WIDE = 72;
    s.tube([[1.8, 0], [18, 0]], 1.25, ({ t, d, tone }) => (t > 4 && t < 10 ? wrap("i", 2.6)({ t, d, tone }) : "w" + tone));
    band(s, 1, 3, "g", 1.6);
    s.lay((u, v) => {
      const r = Math.hypot(u - U, v), a = (Math.atan2(v, u - U) * 180) / Math.PI;
      if (r < 2 || r > R + 0.2 - Math.abs(mod(a + 12, 24) - 12) * -0.05 || Math.abs(a) > WIDE) return "";
      const fold = mod(a + WIDE, 24) / 24;                                                        // each fold: a lit face, a shaded one
      if (r > R - 1.3) return "i" + (fold < 0.5 ? 5 : 3);
      const wave = 7.4 + 2 * Math.sin((a / 24 + f * 0.25) * Math.PI * 2) * 0.8;
      if (Math.abs(r - wave) < 0.75) return "f" + (fold < 0.5 ? 3 : 2);
      if (r < wave && r > wave - 1.8 && fold > 0.55) return "f1";
      return "v" + clamp((r > wave ? 4 : 3) - (fold < 0.5 ? 0 : 1) - (r < 4.4 ? 1 : 0) + (a < -40 && fold < 0.5 ? 1 : 0), 1, 5);
    });
    for (let a = -WIDE; a <= WIDE + 1; a += 24) s.tube([off(U, 0, 1, a), off(U, 0, R + 0.6, a)], [[0, 0.75], [R, 0.6]], ({ tone, t }) => "i" + (t > R - 1 ? 5 : clamp(tone, 2, 5)), { ink: 1 });
    s.ball(U + 0.2, 0, 2.5, "g"); s.dot(U + 0.6, -1, "e"); s.dot(U + 0.6, 1, "e"); s.dot(U - 1, 0, "e");                            // the skull
    return s.g; } });
}

// ---- SEISMIC SCEPTER (earth) -- a hand of temple stone on a sun-stone bracelet. FRAMES: it closes while the thing
// under the ground is fed (open; half; fist; fist, and the light coming out of every joint).
{ const N = 30;
  const palette = { ...ramp("k", ["2E1812", "5A3420", "8A5830", "BA864C", "E8BE82"]), ...ramp("g", METAL.gold), ...ramp("b", ["241C22", "463840", "705E5C", "A08C7C"]), D: "B8420E", L: "FF8A1E", M: "FFD050", W: "FFFCDC" };
  sprites.push({ path: "Content/Items/Weapons/Magic/SeismicScepter", W: N, H: N, frames: 4, ticks: 9, palette, dark: "180C0A", glow: ["D", "L", "M", "W"], draw: (f) => {
    const s = F.forge(N, palette), shut = [0, 0.5, 1, 1][f], lit = ["", "D", "L", "M"][f];
    s.tube([[1.8, 0], [18, 0]], 1.3, ({ t, d, tone }) => (mod(t, 4) < 0.8 ? "b1" : "b" + clamp(tone, 1, 4)));
    band(s, 1, 3.4, "g", 1.7);
    const fold = (pts, w) => { for (let i = 1; i < pts.length; i++) s.tube([pts[i - 1], pts[i]], w, "k", { ink: 2 }); };
    const mix = (a, b) => [a[0] + (b[0] - a[0]) * shut, a[1] + (b[1] - a[1]) * shut];
    s.plate([[19.4, -4.4], [25, -5.2], [27, -3], [27, 3.6], [25, 5], [19.4, 4.2]], "k", { bevel: 1.1, face: 3 });            // the palm, a dressed block
    const open = [[[26, -4.2], [30, -7], [32.6, -8.6]], [[27, -1.6], [32.4, -3], [36, -3.8]], [[27, 1], [32.2, 1.6], [35.6, 2]], [[26, 3.4], [30, 5.8], [32.6, 7]]];
    const closed = [[[25.6, -4.4], [29.6, -4.8], [28.4, -3.6]], [[26, -1.7], [30.8, -1.9], [29.4, -1.4]], [[26, 0.9], [30.8, 0.9], [29.4, 0.9]], [[25.6, 3.4], [29.6, 3.5], [28.4, 3]]];
    open.forEach((pts, i) => fold(pts.map((p, j) => mix(p, closed[i][j])), 1.45));
    fold([[21, 4], mix([23.4, 8], [24.8, 6.4]), mix([26.8, 9.4], [28.6, 4.6])], 1.45);                                   // the thumb, over them at the end
    if (f) for (const v of [-3.1, -0.4, 2.2]) s.stroke([[f > 1 ? 26 : 28, v], [31.4, v]], lit);                                   // the light in its joints
    if (f > 1) s.stroke([[25.4, -4.6], [25.4, 3.2]], f === 3 ? "L" : "D");
    s.tube([[18.2, -3], [18.2, 3]], 1.7, ({ tone, t }) => (mod(t, 2.4) < 0.7 ? "g1" : "g" + tone));                                // the bracelet
    s.ball(18.2, 0, 1.5, ({ m }) => (m < 0.55 ? (f ? "W" : "M") : "L"), { ink: 1 });
    if (f === 3) for (const [u, v] of [[33.4, -3], [33.8, 1.4], [32, -6.4], [31.8, 6.6], [23, -7]]) s.dot(u, v, "M", { free: true });
    return s.g; } });
}

// ---- GRIMOIRE OF FIVE ELEMENTS (all four) -- a great book open on its page, the sign of the element burning on
// it. FRAMES: the page (fire water wind earth), and the leaves already turned lie thicker on the left.
{ const W = 24, H = 19;
  const palette = { ...ramp("c", ["12263A", "1E4458", "2E6A78", "5AA0A4", "A4DCD0"]), ...ramp("g", METAL.gold), ...ramp("p", ["6E5442", "B0926A", "DCC492", "F4E6BE", "FFFBE6"]), ...ramp("F", FIRE), ...ramp("A", WATER), ...ramp("V", WIND), ...ramp("T", EARTH), W: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/GrimoireOfFiveElements", W, H, frames: 4, ticks: 12, palette, dark: "0C141E", glow: ["F", "A", "V", "T"].flatMap((e) => [e + 3, e + 4, e + 5]), draw: (f) => {
    const s = F.flat(W, H, palette), e = ["F", "A", "V", "T"][f], M = 11.6;
    s.plate([[0.4, 5.4], [M, 8], [M, 18], [0.4, 15.4]], "c", { bevel: 1.1, face: 3 }); s.plate([[M, 8], [22.8, 5.4], [22.8, 15.4], [M, 18]], "c", { bevel: 1.1, face: 2 });
    const leaf = (side, thick) => {                                                                // a stack of leaves, curling into the gutter
      const x = (q) => M + side * q, top = (q) => 6.4 - thick * 0.45 - Math.sin(clamp(q / 9.6, 0, 1) * Math.PI) * 2 + (9.6 - q) * 0.06;
      s.lay((u, v) => {
        const q = (u - M) * side;
        if (q < 0 || q > 9.7 || v < top(q) || v > top(q) + 9.4 + thick * 0.6) return "";
        const low = v - top(q) - 8.4;
        return low > 0 ? "p" + (mod(low, 1.4) < 0.7 ? 2 : 3) : q < 1.2 ? "p2" : v - top(q) < 1 ? "p5" : side < 0 && q < 3 ? "p3" : "p4";
      }, { ink: 1 });
      return { x, top };
    };
    const L = leaf(-1, 0.5 + f * 0.8), R = leaf(1, 3 - f * 0.8);
    for (let i = 0; i < 4; i++) { const q0 = 2.6, q1 = [8, 6.6, 8, 5][i]; s.stroke([[L.x(q0), L.top(q0) + 2.2 + i * 1.7], [L.x(5), L.top(5) + 2.2 + i * 1.7], [L.x(q1), L.top(q1) + 2.2 + i * 1.7]], i === f ? e + 2 : "p2"); }     // its lines
    const cx = R.x(5), cy = R.top(5) + 4.6, sign = f % 2 ? 1 : -1, tri = f === 0 || f === 2 ? -1 : 1;                         // fire and wind point up; wind and earth are barred
    s.ball(cx, cy, 4, ({ m }) => (m > 0.8 ? e + 2 : ""), { ink: 0 });
    s.lay((u, v) => {
      const y = (v - cy) * tri, w = (2.6 - y) * 0.62, x = Math.abs(u - cx);
      if (y > 2.8 || y < -2 || x > w + 0.35) return "";
      return y < -1 || x > w - 0.8 || (f > 1 && Math.abs(y - 0.5) < 0.55) ? e + 1 : e + 4;
    }, { ink: 0 });
    for (const [u, v] of [[1.2, 6.2], [1.2, 14.8], [22, 6.2], [22, 14.8]]) s.ball(u, v, 1.2, "g", { ink: 1 });
    s.tube([[M, 16.6], [M, 18.2]], 0.9, "g"); s.stroke([[M + 1.4, 15], [M + 1.8, 18.4]], e + 3, { free: true });                      // a ribbon of its colour
    void sign;
    return s.g; } });
}

// ---- CATACLYSM STAFF (nebula) -- a crook of night-coloured wood, gold in its grain, curled round a red star that
// touches nothing. FRAMES: the circle it is opening in the sky (0 .. 3): the star swells, and throws its light.
{ const N = 32;
  const palette = { ...ramp("w", ["140C28", "2C1A4A", "4C2E72", "7A50A4", "B48AD4"]), ...ramp("g", METAL.gold), ...ramp("m", ["6A1450", "B82C80", "F060B0", "FFB4DC"]), D: "8A0E1C", L: "E8301E", M: "FF8A2C", N: "FFD868", W: "FFFCE8" };
  sprites.push({ path: "Content/Items/Weapons/Magic/CataclysmStaff", W: N, H: N, frames: 4, ticks: 8, palette, dark: "0C0618", glow: ["D", "L", "M", "N", "W", "m3", "m4"], draw: (f) => {
    const s = F.forge(N, palette), U = 30.2, V = 0.4;
    s.tube([[1.8, 0], [10, 0.4], [18, -0.4], [23, -3.4], [27.8, -7], [33.4, -6.2], [36.4, -1.4], [35.4, 3.8], [31.6, 6.6], [27.8, 5.4], [26.8, 3.2]], [[0, 1.2], [18, 1.35], [30, 1.75], [42, 1.3], [54, 0.45]],
      ({ t, d, tone }) => (t > 14 && Math.abs(d - Math.sin(t * 0.6) * 0.8) < 0.42 ? "g" + clamp(tone + 1, 3, 5) : t > 5 && t < 10 ? wrap("m", 2.6, 3, 1)({ t, d, tone }) : "w" + tone));
    for (const [a, b] of [[1, 3], [10.4, 11.8]]) band(s, a, b, "g", 1.7);
    s.tube([[20, -1.6], [21.4, 1.4], [23.6, 2.6]], [[0, 0.9], [5, 0.3]], "w", { ink: 1 }); s.tube([[29.6, -7.6], [30.4, -10.4]], [[0, 1], [3, 0.3]], "w", { ink: 1 });                 // its knots
    const r = [2.3, 2.7, 3.2, 3.7][f];
    if (f > 1) s.ball(U, V, r + 1, ({ m }) => (m > 0.8 ? "D" : ""), { ink: 0 });
    s.ball(U, V, r, ({ m, tone }) => (m < 0.3 + f * 0.08 ? "W" : tone > 3 ? "N" : tone > 2 ? "M" : "L"), { ink: 0 });
    for (const [u, v, k] of [[[33.6, 2.4, "m3"]], [[26.6, -2.6, "m3"], [33.4, 2.6, "N"]], [[26, 0.6, "N"], [33.8, -2.8, "m4"], [30.6, 5, "N"]], [[25.6, -1.6, "N"], [30, -4.4, "W"], [34.6, 0.6, "W"], [39, -4, "N"], [36.8, 6.6, "N"], [30, 9.6, "m4"]]][f]) s.dot(u, v, k, { free: true });
    return s.g; } });
}

// ---- HEART OF GAIA (all four) -- a small old tree pulled up with its roots, a bent trunk and three crowns with
// air between them, still in leaf, a green heart in its wood.
// FRAMES: the season of the element it casts (summer fire, winter water, spring wind, autumn earth).
{ const N = 32;
  const palette = { ...ramp("w", ["2A1A1E", "4E3228", "7E5638", "B08452", "DCB880"]), ...ramp("a", ["1C4A2C", "2E7A34", "54AC3A", "96D850", "DCF890"]), ...ramp("b", ["4A6A9A", "84AAD0", "BEDCF0", "EEF8FF", "FFFFFF"]),
    ...ramp("c", ["8A2C5E", "C8588A", "F490B4", "FFC4D6", "FFF0F4"]), ...ramp("d", ["6A1E16", "B0401C", "E8782A", "FFB84A", "FFEA9C"]), ...ramp("h", ["0E6A44", "1EB870", "6CF4A8", "E6FFF0"]), R: "FF9A30" };
  sprites.push({ path: "Content/Items/Weapons/Magic/HeartOfGaia", W: N, H: N, frames: 4, ticks: 14, palette, dark: "14100E", glow: ["h2", "h3", "h4", "R"], draw: (f) => {
    const s = F.forge(N, palette), m = ["a", "b", "c", "d"][f];
    for (const [v, u] of [[-3, 1.4], [2.8, 1.2], [0.2, 0.6]]) s.tube([[6.4, 0], [3.4, v * 0.5], [u + Math.abs(v) * 0.6, v]], [[0, 1.2], [7, 0.4]], "w", { ink: 1 });            // the roots
    s.tube([[5, 0], [11, 0.8], [16.6, -1], [21.4, 0.6], [26, 2], [30, 0.6]], [[0, 1.35], [8, 1.25], [16, 1.7], [26, 1.1]], ({ t, d, tone }) => "w" + (Math.abs(d - Math.sin(t * 0.8) * 0.7) < 0.35 ? clamp(tone - 1, 1, 5) : tone));
    s.tube([[19, -0.2], [20.6, -4], [21.4, -7.4]], [[0, 1.2], [8, 0.7]], "w", { ink: 1 }); s.tube([[25, 1.8], [26, 5], [27.4, 8]], [[0, 1.1], [8, 0.7]], "w", { ink: 1 });
    s.stroke([[7, 1], [9, -1.2], [11.4, 1.6], [13.6, -1.2], [16, 1]], m + 3); s.dot(9.4, -2, m + 4, { free: true }); s.dot(13.8, -2.2, m + 4, { free: true }); s.dot(12, 2.4, m + 3, { free: true });        // a vine
    const puffs = [[19.6, -8.6, 2.9], [23.2, -9.4, 3.4], [26.4, 9.6, 3], [29.8, 8.4, 3.3], [32.4, -4, 3.9], [36, -0.4, 4.1], [32.2, 1.4, 3.7]];
    puffs.forEach(([u, v, r], i) => s.ball(u, v, r, ({ tone, u: x, v: y }) => {
      const cell = mod(Math.floor(x * 0.9 + y * 0.35) * 7 + Math.floor(y * 0.9 - x * 0.35) * 5 + i * 3, 6);                  // the leaves break the light up
      return m + clamp(tone + (cell === 0 ? 1 : cell === 1 ? -1 : 0), 1, 5);
    }, { ink: 2 }));
    if (f === 0) for (const [u, v] of [[22.6, -9.4], [32.6, -3.6], [29, 8.6], [35.6, 0.6]]) s.dot(u, v, "R");
    s.ball(18.4, -0.6, 2.1, ({ tone, m: q }) => "h" + (q < 0.35 ? 4 : clamp(tone - 1, 1, 3)));                                 // the heart
    return s.g; } });
}

module.exports = { name: "ElementalArsenal", sprites };
