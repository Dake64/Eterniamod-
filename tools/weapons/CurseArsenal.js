// THE CURSE ARSENAL, drawn a second time (D-078, 2026-12-24): the thirteen weapons of the Cursed Mage, each with
// the outline of what it does (D-077), and most with frames that COUNT instead of looping (HeldFrame in the C# of
// each): the nails in the straw doll, the word on the lips, how much of the brazier's fire is out in the
// world, the void's mouths, how grown the black sun is, the sin on the wheel, the sand run through the glass; and the
// last frame of the others is the weapon with its beast let out -- the jaws open, the skull gone, the pool with
// nothing on it but an eye.
//
// Staves lie on the diagonal with their head at u = N; the books stand up or lie open, seen straight on.
"use strict";
const F = require("../weapon-forge.js");
const { ramp, wrap, clamp, mod, METAL } = F;

const BONE = ["5C4A3E", "A08A6C", "D0BE98", "F0E4C8", "FFFCEE"];
const IRON = ["16141F", "343044", "565070", "8C86AC", "CCC8E4"];
const VIOLET = ["34106A", "6A24C0", "A854F0", "DCA6FF", "FCF0FF"];
const GREEN = ["1C4A10", "3E9A1C", "84DC34", "D0FF7C", "FAFFE4"];
const PAPER = ["6E5442", "B0926A", "DCC492", "F4E6BE", "FFFBE6"];
const sprites = [];
const off = (u, v, r, deg) => [u + r * Math.cos((deg * Math.PI) / 180), v + r * Math.sin((deg * Math.PI) / 180)];
const band = (s, a, b, mat, r = 1.5) => s.lay((u, v) => (u >= a && u <= b && Math.abs(v) <= r ? mat + (v < -r * 0.45 ? 5 : v < r * 0.1 ? 4 : v < r * 0.55 ? 3 : 2) : ""), { ink: 1 });

// A book standing shut, its cover to us and its pages to the right and below: from (a, b) to (c, d).
function standing(s, a, b, c, d, o = {}) {
  s.plate([[a + 1, b + 1.4], [c + 2.6, b + 1.4], [c + 2.6, d + 2.6], [a + 1, d + 2.6]], "c", { bevel: 0.9, tones: [3, 2, 1, 1], face: 1 });          // the back board
  s.lay((u, v) => (u > a + 1 && u < c + 1.6 && v > b + 1 && v < d + 1.6 ? "p" + (v > d ? (mod(u, 2) < 1 ? 1 : 2) : mod(v, 2) < 1 ? 2 : 4) : ""), { ink: 0 });
  s.plate([[a, b], [c, b], [c, d], [a, d]], "c", { bevel: 1.05, face: o.face || (({ u, v }) => "c" + (u + v < a + b + (c - a + d - b) * 0.45 ? 3 : 2)), ink: 1 });
  s.lay((u, v) => (u > a && u < a + 2 && v > b && v < d ? (mod(v - b, 5) < 1.2 ? (o.rib || "c") + "4" : u < a + 1 ? "c3" : "c1") : ""), { ink: 0 });    // the spine, its raised bands
}
// The pages of a book lying open round (C, top): each side `wide`, `deep` tall; key(q, d, e) may paint.
function open(s, C, top, wide, deep, key) {
  s.plate([[C - wide - 1.6, top + 1], [C, top + 3.4], [C, top + deep + 3.4], [C - wide - 1.6, top + deep + 1]], "c", { bevel: 1.1, face: 3 });
  s.plate([[C, top + 3.4], [C + wide + 1.6, top + 1], [C + wide + 1.6, top + deep + 1], [C, top + deep + 3.4]], "c", { bevel: 1.1, face: 2 });
  for (const e of [-1, 1]) s.lay((u, v) => {
    const q = (u - C) * e, line = top + 1 - Math.sin(clamp(q / wide, 0, 1) * Math.PI) * 1.7 + (wide - q) * 0.13, d = v - line;
    if (q < 0 || q > wide || d < 0 || d > deep) return "";
    const own = key && key(q, d, e, u, v);
    if (own) return own;
    return d > deep - 1 ? "p" + (mod(u, 2) < 1 ? 1 : 2) : q < 1.2 ? "p2" : d < 1 ? "p5" : mod(d, 2) < 1 && q > 2.6 && q < wide - 1 && d < deep - 2 ? "p3" : "p4";
  }, { ink: 1 });
}
// Letters or signs in whole pixels, `rows` of '#', their top-left at pixel (x, y).
const print = (s, x, y, rows, key) => rows.forEach((row, j) => [...row].forEach((ch, i) => { if (ch !== "." && ch !== " ") s.at(x + i, y + j, typeof key === "function" ? key(i, j, ch) : key); }));

// ---- INITIATE'S GRIMOIRE (White) -- a straw doll bound with red cord to a little black book. FRAMES: how many nails
// are in it: the belly, one hand, the other, the brow, the knee.
{ const W = 22, H = 25;
  const palette = { ...ramp("c", ["120E18", "2A2434", "443C54", "6C6284", "9C94B4"]), ...ramp("p", PAPER), ...ramp("w", ["6A4818", "A87C30", "D8B050", "F4DC88", "FFF6C8"]), ...ramp("i", IRON), R: "C81E34", k: "2A1810", ...ramp("m", VIOLET), W: "FFFFFF" };
  const NAILS = [[10, 14.4], [3.6, 11.4], [16.6, 11.4], [10.4, 5.2], [13, 20.6]];
  sprites.push({ path: "Content/Items/Weapons/Magic/InitiatesGrimoire", W: 22, H: 25, frames: 6, ticks: 10, palette, dark: "0A0810", glow: ["m3", "m4", "W"], draw: (f) => {
    const s = F.flat(W, H, palette);
    standing(s, 3.6, 5.4, 14, 18.4);
    const straw = ({ t, d, tone }) => "w" + clamp(tone - (mod(t * 1.3 + d * 2.2, 3) < 0.9 ? 1 : 0), 1, 5);
    s.tube([[8.4, 16], [7, 23.4]], [[0, 1.6], [6, 1.9], [7.6, 1.4]], straw, { ink: 9 }); s.tube([[11.6, 16], [13.2, 23.4]], [[0, 1.6], [6, 1.9], [7.6, 1.4]], straw, { ink: 9 });
    s.tube([[1.6, 12], [18.4, 12]], [[0, 1.9], [3, 1.5], [14, 1.5], [16.8, 1.9]], straw, { ink: 9 });
    s.oval(10, 14, 3.1, 4.4, ({ du, dv, tone }) => "w" + clamp(tone - (mod(du * 6 + dv * 2, 3) < 0.9 ? 1 : 0), 1, 5), { ink: 0 });
    s.oval(10, 6, 3.7, 3.8, ({ du, tone }) => "w" + clamp(tone - (mod(du * 7, 3) < 0.8 ? 1 : 0), 1, 5), { ink: 9 });
    s.stroke([[7.2, 9.7], [12.8, 9.7]], "R"); s.stroke([[7, 16.6], [13, 16.6]], "R"); s.stroke([[7.6, 11], [12.6, 15.4]], "R");       // the cord
    s.stroke([[4.6, 10.6], [4.6, 13.4]], "R"); s.stroke([[15.6, 10.6], [15.6, 13.4]], "R");
    for (const u of [7.7, 11]) for (const [x, y] of [[0, 0], [1.2, 1.2], [1.2, 0], [0, 1.2]]) if (x === y) s.dot(u + x, 5.4 + y, "k");              // crosses for eyes
    s.dot(9, 7.9, "k"); s.dot(10, 7.9, "k"); s.dot(11, 7.9, "k");
    NAILS.slice(0, f).forEach(([u, v]) => {
      for (const [x, y] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) s.dot(u + x, v + y, "m3", { free: true });
      for (let i = 0; i < 4; i++) s.dot(u + i, v - i, i === 0 ? "W" : i < 3 ? "i4" : "i5", { free: true });
      s.dot(u + 1, v, "i2", { free: true }); s.dot(u + 2, v - 1, "i2", { free: true });
      for (const [x, y, k] of [[3, -4, "i5"], [4, -3, "i4"], [4, -4, "i5"], [5, -3, "i2"], [2, -4, "i5"], [5, -2, "i2"]]) s.dot(u + x, v + y, k, { free: true });
    });
    return s.g; } });
}

// ---- CURSED APPRENTICE TOME (Light Red) -- a book that speaks: lips across its open pages, a mark at each corner of
// them. FRAMES: the word that is coming -- STOP, shut and violet; FALL, half open and green; BREAK, a red shout.
{ const W = 24, H = 21, C = 11.6;
  const palette = { ...ramp("c", ["1A0A2C", "341458", "542888", "8450BC", "BC94E8"]), ...ramp("p", PAPER), ...ramp("o", BONE), ...ramp("i", IRON), l1: "4A0E2A", l2: "8C2248", l3: "C84C70", l4: "F090A4", k: "14040E", t2: "A02840", t3: "E05868",
    ...ramp("m", VIOLET), ...ramp("g", GREEN), ...ramp("r", ["6A0A14", "C01C28", "FF4A40", "FFA088", "FFF0E0"]) };
  sprites.push({ path: "Content/Items/Weapons/Magic/CursedApprenticeTome", W: 24, H: 21, frames: 3, ticks: 7, palette, dark: "0C0414", glow: ["m3", "m4", "g3", "g4", "r3", "r4"], draw: (f) => {
    const s = F.flat(W, H, palette), M = ["m", "g", "r"][f], gape = [0.9, 3, 5.4][f], wide = [7.4, 7, 6.2][f], my = 11.4;
    open(s, C, 4, 9.6, 11);
    for (const [u, v] of [[1.2, 5.6], [1.2, 15.4], [22, 5.6], [22, 15.4]]) s.ball(u, v, 1.3, "i", { ink: 1 });
    for (const e of [-1, 1]) for (const [x, y] of [[0, -2], [1, -1], [1, 0], [1, 1], [0, 2], [2, 0]]) s.dot(C + e * (8 + x * 0.9), my + y, M + (x === 2 ? 4 : 3));   // the marks beside them
    s.oval(C, my, wide + 1.6, gape + 2.5, ({ du, dv }) => (dv < 0 && Math.abs(du) < 0.16 && dv < -0.86 ? "" : "l" + (dv < -0.62 ? 4 : dv < 0.35 ? 3 : dv < 0.75 ? 2 : 1)), { ink: 1 });
    s.oval(C, my, wide - 0.4, Math.max(0.55, gape), () => "k", { ink: 0 });
    s.lay((u, v) => {
      const du = (u - C) / (wide - 0.4), half = gape * Math.sqrt(Math.max(0, 1 - du * du)), d = v - my;
      if (Math.abs(du) >= 1 || Math.abs(d) > half) return "";
      if (f === 0) return mod(u, 3) < 1 ? "k" : M + "3";                                                    // light through the shut teeth
      const fang = Math.abs(Math.abs(u - C) - (f === 1 ? 3.4 : 3)) < 0.9 ? 2 : 0, long = [0, 1.1, 1.7][f];
      if (d < -half + long + fang * 0.8) return mod(u, 3) < 0.7 ? "o2" : "o4";
      if (d > half - long * 0.8) return mod(u + 1, 3) < 0.7 ? "o1" : "o3";
      if (f === 2 && d > 0.6 && Math.abs(u - C) < 3.4) return u < C - 1 ? "t3" : "t2";                          // the tongue
      return Math.hypot(u - C, d * 1.4) < [0, 1.7, 2.6][f] ? M + "2" : "k";
    }, { ink: 0 });
    const breath = [[], [[C - 1, 1.6], [C + 2, 0.6], [C + 0.6, 2.6]], [[C - 5, 1.6], [C - 2, 0.6], [C + 1.6, 1.6], [C + 5, 0.6], [C - 8, 2.6], [C + 8.6, 2.6]]][f];
    for (const [u, v] of breath) s.dot(u, v, M + "3", { free: true });
    return s.g; } });
}

// ---- VOID ROD (Blue) -- two hooks of black iron, and a mouth held open between them. FRAMES: it breathes (four); one
// of its mouths is out, and what is left stands half shut; both are, and the hooks hold a slit.
{ const N = 24, C = 25;
  const palette = { ...ramp("i", IRON), ...ramp("o", BONE), ...ramp("m", VIOLET), k: "070310", K: "1E0A3C", W: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/VoidRod", W: 24, H: 24, frames: 6, ticks: 8, palette, dark: "08060E", glow: ["m3", "m4", "W"], draw: (f) => {
    const s = F.forge(N, palette);
    s.tube([[1.6, 0], [18.4, 0]], 1.1, ({ t, d, tone }) => (t > 3 && t < 7.6 ? wrap("m", 3, 2, 1)({ t, d, tone: Math.min(tone, 3) }) : "i" + tone));
    s.ball(1.8, 0, 1.5, "o"); band(s, 9, 10.4, "m", 1.6); band(s, 12.6, 14, "m", 1.6);
    const ru = f < 4 ? 3.3 + [0, 0.4, 0.7, 0.4][f] : f === 4 ? 1.7 : 0.8, rv = f < 4 ? 6 : f === 4 ? 5.4 : 4.4;
    s.oval(C, 0, ru + 1.1, rv + 1.1, ({ du, dv }) => "m" + (du * 0.5 - dv * 0.6 > 0.2 ? 2 : dv < -0.2 ? 4 : 3), { ink: 0 });
    if (f < 5) s.oval(C, 0, ru, rv, ({ m, u, v }) => {
      const q = Math.atan2(v / rv, (u - C) / ru);
      if (m > (f === 4 ? 0.62 : mod(q * 5.1 / Math.PI + 0.3, 1) < 0.55 ? 0.55 : 0.8)) return "o" + (v < 0 ? 5 : v < 2.6 ? 4 : 3);           // teeth all round
      return Math.hypot((u - C) / ru, v / rv) < 0.3 ? "k" : mod(q + f * 1.57 + m * 3, 3.14) < 0.7 ? "K" : "k";
    }, { ink: 0 });
    else s.oval(C, 0, 0.7, 4.2, () => "k", { ink: 0 });
    for (const e of [-1, 1]) s.tube([[17, 0], [18.4, 4.4 * e], [22.4, 7.8 * e], [27.6, 7.2 * e], [30.4, 3.6 * e]], [[0, 1.7], [6, 1.35], [13, 1], [19, 0.3]], "i", { ink: 9 });
    s.ball(17.4, 0, 1.9, "i"); s.dot(17.4, 0, "m4");
    if (f < 4) for (let i = 0; i < 3; i++) { const [u, v] = off(C, 0, 2.6 - mod(f + i, 4) * 0.6, i * 120 + f * 50); s.dot(u, v, mod(f + i, 4) > 1 ? "W" : "m4"); }
    return s.g; } });
}

// ---- ECLIPSE STAFF (Green) -- a sunburst of old gold with nothing in it. FRAMES: the black sun that grows there until it
// covers the gold, and its fire stands out past every ray.
{ const N = 26, C = 24.8;
  const palette = { ...ramp("g", ["5C3410", "A06A20", "DCA838", "FCE088", "FFFCE0"]), ...ramp("b", ["1E1420", "3C2838", "5E4252", "8A6A74", "BCA0A0"]), k: "0A0510", K: "2A1230", O: "FF8A38", P: "FFD070", R: "D83A6A", W: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/EclipseStaff", W: 26, H: 26, frames: 5, ticks: 7, palette, dark: "120810", glow: ["O", "P", "R", "W"], draw: (f) => {
    const s = F.forge(N, palette);
    s.tube([[1.6, 0], [19.4, 0]], 1.1, ({ t, d, tone }) => (t > 3.4 && t < 9 ? wrap("g")({ t, d, tone }) : "b" + tone));
    s.ball(1.9, 0, 1.6, "g"); band(s, 11, 12.4, "g", 1.6); band(s, 15, 17, "g", 1.9);
    const sun = [0, 1.7, 2.8, 3.8, 4.7][f];
    s.lay((u, v) => {                                                                              // twelve rays, long and short, off a ring
      const r = Math.hypot(u - C, v), a = Math.atan2(v, u - C), i = Math.round(a / (Math.PI / 6)), da = Math.abs(a - i * Math.PI / 6) * r, long = mod(i, 2) ? 7.2 : 9;
      if (r < 4.2) return "";
      if (r < 5.5) return "g" + (v < -2 ? 5 : v < 2 ? 4 : v < 4 ? 3 : 2);
      return r < long && da < (long - r) * 0.42 + 0.2 ? "g" + (v < -1 ? 4 : v < 3 ? 3 : 2) : "";
    }, { ink: 1 });
    if (!f) { for (const [x, y] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) { const [px, py] = s.xy(C, 0).map(Math.round); s.at(px + x, py + y, "O"); s.at(px, py, "W"); } return s.g; }
    s.lay((u, v) => {
      const r = Math.hypot(u - C, v), a = Math.atan2(v, u - C), lick = 1 + 0.9 * Math.sin(a * 5 + f * 1.9) + 0.5 * Math.sin(a * 9 - f), e = r - sun;
      if (e < 0) return e > -1 && v < 0 ? "K" : "k";
      return e < 0.9 ? (v < 0 ? "W" : "P") : e < 1 + lick * (0.3 + f * 0.22) ? (e < 1.8 ? "O" : "R") : "";
    }, { ink: 0 });
    return s.g; } });
}

// ---- FORBIDDEN TOME (Green) -- it lies on its side with its teeth together, a chain about it. FRAMES: it drools and rolls
// its eye (four); the chain is broken and it is open to the root of its tongue.
{ const W = 26, H = 22;
  const palette = { ...ramp("c", ["0E1C14", "1E3A26", "346040", "5C9460", "A0CC90"]), ...ramp("o", BONE), ...ramp("i", IRON), ...ramp("g", GREEN), k: "0C0608", t1: "6A1830", t2: "A83048", t3: "E46878", Y: "FFE050", W: "FFFFFF" };
  const EYE = [[-1, 0], [0, 0], [1, 0], [0, 0]], DROOL = [[2, 0], [3, 1], [5, 2], [1, 4]];
  const hide = ({ u, v, deep }) => (mod(Math.floor(u / 2) + Math.floor(v / 1.5), 2) && deep > 0.6 ? "c2" : "c3");
  sprites.push({ path: "Content/Items/Weapons/Magic/ForbiddenTome", W: 26, H: 22, frames: 5, ticks: 8, palette, dark: "060C08", glow: ["g3", "g4", "Y"], draw: (f) => {
    const s = F.flat(W, H, palette);
    if (f === 4) {
      s.lay((u, v) => { const q = (u - 4) / 18; return q > 0 && q < 1 && v < 17 && v > 13 - q * 11.5 ? "k" : ""; }, { ink: 0 });                       // the throat
      s.tube([[4.6, 14], [11, 13.4], [17, 14.6], [22.6, 18.6], [24, 20.6]], [[0, 2], [8, 2.4], [16, 1.9], [23, 0.8]], ({ d, tone }) => (Math.abs(d) < 0.5 ? "t1" : "t" + clamp(tone - 1, 2, 3)), { ink: 0 });
      s.plate([[2.6, 9.6], [22, 0.4], [24.4, 3.2], [5.6, 13]], "c", { bevel: 1, face: hide });
      s.plate([[3, 15.4], [24, 16.6], [24, 20], [3, 19.4]], "c", { bevel: 1, face: hide });
      for (let i = 0; i < 6; i++) { const q = 0.12 + i * 0.165, u = 5.6 + 18.8 * q, v = 13 - 9.8 * q, l = i % 2 ? 3 : 4.4; s.plate([[u - 1.5, v + 0.9], [u + 1.3, v - 0.7], [u + 0.9, v + l]], "o", { bevel: 0.6, face: 4, ink: 1 }); }
      for (let i = 0; i < 6; i++) { const u = 5.4 + i * 3.4, l = i % 2 ? 4.2 : 2.8; if (i !== 4) s.plate([[u - 1.4, 16.4], [u + 1.4, 16.4], [u - 0.2, 16.4 - l]], "o", { bevel: 0.6, face: 4, ink: 1 }); }
      s.tube([[3.4, 9], [2.4, 14], [3.4, 19]], 2.1, ({ t, tone }) => (mod(t, 3.4) < 1 ? "c5" : "c" + tone));
      for (const [u, v] of [[14.4, 2.2], [15.4, 0.4], [24.4, 14.4], [25, 12.4]]) s.dot(u, v, "i4", { free: true });                                     // links of the chain
      s.oval(10.4, 7.4, 2, 1.7, ({ m }) => (m < 0.4 ? "k" : "Y"), { ink: 1 });
      for (const [u, v] of [[19.6, 10], [17.4, 12], [12.4, 12]]) s.dot(u, v, "g4", { free: true });
      return s.g;
    }
    const sag = f === 2 ? 0.6 : 0;
    s.lay((u, v) => (u > 3 && u < 23.6 && v > 9 && v < 14 ? "k" : ""), { ink: 0 });
    s.plate([[2.4, 12.6 + sag], [23.6, 12.4 + sag], [23, 14.6 + sag], [10, 18.8 + sag], [2.4, 19.4 + sag]], "c", { bevel: 1, face: hide });      // its boards taper like a snout
    s.plate([[2.4, 2.6], [8.6, 2.2], [13, 4.6], [21.4, 6.4], [24.8, 7.4], [24.8, 10.4], [2.4, 10.4]], "c", { bevel: 1, face: hide });
    for (let i = 0; i < 6; i++) { const u = 5.6 + i * 2.9; s.plate([[u - 1.5, 10.2], [u + 1.5, 10.2], [u, 13]], "o", { bevel: 0.6, face: 4, ink: 0 }); s.plate([[u + 0.1, 12.8 + sag], [u + 2.8, 12.8 + sag], [u + 1.45, 10.2 + sag]], "o", { bevel: 0.6, face: 3, ink: 0 }); }
    s.plate([[21, 10], [24, 10], [22.8, 15.6]], "o", { bevel: 0.6, face: 4, ink: 1 });                                                 // the one tooth that will not stay in
    s.dot(23.4, 8.4, "k");
    s.tube([[3, 3.4], [2, 11], [3, 18.6]], 2.1, ({ t, tone }) => (mod(t, 3.4) < 1 ? "c5" : "c" + tone));
    s.oval(9.4, 6.4, 2.4, 1.9, ({ m }) => (m > 0.75 ? "g2" : "Y"), { ink: 1 }); s.dot(9.4 + EYE[f][0], 5.9, "k"); s.dot(9.4 + EYE[f][0], 6.9, "k");   // its eye
    const link = (u, v) => Math.abs(u - 16 - (v - 11) * 0.1) < (mod(Math.floor(v), 3) === 0 ? 0.7 : 1.6);
    s.lay((u, v) => (v > 4.4 && v < 18 && link(u, v) ? "i" + (mod(Math.floor(v), 3) === 0 ? 5 : u < 16 ? 4 : 2) : ""), { ink: 0 });                        // the chain about it
    s.plate([[13.8, 16.6], [19.4, 16.6], [19.4, 21], [13.8, 21]], "i", { bevel: 1, face: 3, ink: 1 }); s.dot(16.6, 18, "k"); s.dot(16.6, 19, "k"); s.dot(15.8, 18, "k");   // and the lock, hanging
    const [long, from] = DROOL[f];
    for (let i = 0; i < long; i++) s.dot(22, 15 + from + i, i === long - 1 ? "g4" : "g3", { free: true });
    if (f === 2 || f === 3) s.dot(21, 15 + from * 0.5, "g3", { free: true });
    return s.g; } });
}

// ---- ABYSSAL CODEX (Orange) -- a crimson codex with a skull grown out of its cover, too big for it, and ribs round its
// boards. FRAMES: its sockets burn up and down (four); it has gone, and there is a hole where it was.
{ const W = 26, H = 26;
  const palette = { ...ramp("c", ["1C0610", "3E1020", "661E34", "983A50", "D07A88"]), ...ramp("p", PAPER), ...ramp("o", BONE), ...ramp("m", VIOLET), k: "0C040C", W: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/AbyssalCodex", W: 26, H: 26, frames: 5, ticks: 8, palette, dark: "0E040A", glow: ["m3", "m4", "W"], draw: (f) => {
    const s = F.flat(W, H, palette), C = 12;
    standing(s, 5.8, 5.4, 17.8, 23, { rib: "o" });
    for (const [v, far] of [[13.4, 4.6], [17, 5], [20.6, 4]]) for (const e of [-1, 1]) {                                     // the ribs: out from behind the boards, and round to the front of them
      const side = e < 0 ? 5.8 : 19.4;
      s.tube([[side, v], [side + e * far * 0.8, v - 0.6], [side + e * far, v + 1.6], [side + e * far * 0.4, v + 2.6], [side - e * 3.4, v + 2.2]], [[0, 0.9], [6, 1], [11, 0.45]], "o", { ink: 9 });
    }
    if (f === 4) {
      s.oval(C, 9.6, 6, 6.2, ({ m, dv, du }) => (m > 0.8 ? (dv < -0.2 ? "c1" : "c4") : m > 0.6 ? "m1" : m > 0.4 && du + dv > 0 ? "m2" : "k"), { ink: 0 });
      s.lay((u, v) => (v > 14 && v < 17 && Math.abs(u - C) < 3.6 ? (v > 16 ? "m1" : "k") : ""), { ink: 0 });
      for (const [u, v] of [[C - 5, 6], [C - 5.6, 11], [C + 5, 7], [C + 5.2, 12.4]]) { s.dot(u, v, "k"); s.dot(u - 1, v - 1, "k"); }                 // cracks from it
      for (const [u, v] of [[C - 1, 8], [C + 2, 11], [C + 1, 6.4]]) s.dot(u, v, "m4");
      return s.g;
    }
    s.lay((u, v) => {                                                                                // the skull, and its jaw
      const du = (u - C) / 6.6, dv = (v - 7.6) / 6.6, m = Math.hypot(du, dv);
      if (m <= 1) return "o" + (du + dv * 1.3 < -0.75 ? 5 : du + dv < 0.1 ? 4 : du + dv < 0.85 ? 3 : 2);
      return v > 12 && v < 16.6 && Math.abs(u - C) < 4.4 - (v > 15.6 ? 1 : 0) ? "o" + (u < C - 1 ? 4 : u < C + 2.4 ? 3 : 2) : "";
    }, { ink: 9 });
    const hot = [0, 1, 2, 1][f];
    for (const e of [-1, 1]) s.oval(C + e * 2.9, 8.6, 2.1, 2.2, ({ m }) => (m < [0.5, 0.62, 0.9][hot] ? (hot === 2 && m < 0.5 ? "W" : "m" + (hot === 0 ? 3 : 4)) : hot ? "m2" : "k"), { ink: 1 });
    s.dot(C - 0.5, 11.4, "k"); s.dot(C + 0.5, 11.4, "k"); s.dot(C, 10.6, "k");
    s.lay((u, v) => (v > 13 && v < 15.8 && Math.abs(u - C) < 3.6 ? (v > 14 && v < 15 ? "k" : mod(u - C + 0.5, 2) < 1 ? "o5" : "o1") : ""), { ink: 0 });        // its teeth
    s.stroke([[C + 3.6, 2.6], [C + 2.6, 4], [C + 3.8, 5.2]], "o1");
    if (hot === 2) for (const e of [-1, 1]) { s.dot(C + e * 5.4, 5, "m4"); s.dot(C + e * 4.4, 6, "m3"); }
    return s.g; } });
}

// ---- CURSED STAFF (Light Red) -- a thigh bone that carries a basket of iron, and the cursed fire in it. FRAMES: the fire
// whole (two); lower, and lower, with every flame that stands out in the world; all of it gone but the smoke.
{ const N = 26;
  const palette = { ...ramp("o", BONE), ...ramp("i", IRON), ...ramp("g", GREEN), k: "0A0E06", s1: "4A4A5A", s2: "78788C", W: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/CursedStaff", W: 26, H: 26, frames: 5, ticks: 6, palette, dark: "0C0A12", glow: ["g3", "g4", "g5", "W"], draw: (f) => {
    const s = F.forge(N, palette), [bx, by] = s.xy(25.6, 0).map((q) => q + 0.5), tall = [8.6, 8, 5.8, 3.2, 0][f], lean = [0.9, -0.9, 0.6, -0.3, 0][f];
    s.tube([[2, 0], [21, 0]], [[0, 1.4], [6, 1], [14, 1], [19, 1.6]], "o");
    s.ball(1.8, -1.2, 1.5, "o", { ink: 0 }); s.ball(1.8, 1.2, 1.4, "o", { ink: 0 });                                    // the knuckle of the bone
    for (const u of [8.4, 14.4]) band(s, u, u + 1.6, "i", 1.7);
    if (tall) s.lay((u, v, x, y) => {                                                                   // the fire, up the page however the staff lies
      const up = (by + 1 - (y + 0.5)) / tall, dx = x + 0.5 - bx - lean * Math.sin(up * 3) * 1.4;
      if (up < 0 || up > 1) return "";
      const half = (up < 0.3 ? 3.4 + up * 3.4 : 4.4 * (1 - (up - 0.3) / 0.72)) * (f > 2 ? 0.86 : 1) + Math.sin(up * 9 + f * 2) * 0.5, a = Math.abs(dx);
      return a > half ? "" : a < half * 0.34 && up < 0.42 ? "k" : a < half * 0.5 ? "g5" : a < half * 0.78 ? "g4" : dx < 0 ? "g3" : "g2";
    }, { ink: 0 });
    else for (const [x, y, k] of [[0, -3, "s2"], [1, -4, "s1"], [1, -5, "s1"], [0, -6, "s1"], [-1, -7, "s1"], [-2, -2, "g3"], [1, -1, "g2"], [0, -1, "g3"]]) s.at(Math.round(bx + x), Math.round(by + y), k);
    s.lay((u, v, x, y) => {                                                                       // the basket: a bowl, and four tines that lean out
      const dx = x + 0.5 - bx, dy = y + 0.5 - by, a = Math.abs(dx);
      if (dy > -0.4 && dy < 4 && a < 5.2 - dy * dy * 0.24) return "i" + (dy < 0.6 ? 5 : dx < -1.6 ? 4 : dx < 2 ? 3 : 2);
      if (dy <= -0.4 && dy > -4.4) { const w = 4.7 + (-dy) * 0.42; if (Math.abs(a - w) < 0.62) return "i" + (dx < 0 ? 5 : 3); }
      return "";
    }, { ink: 1 });
    if (f < 4) for (const [x, y] of [[-3, 1], [0, 1], [3, 1]]) s.at(Math.round(bx + x - 0.5), Math.round(by + y + 0.4), "g" + (f < 2 ? 4 : 3));                // it shows through the bowl
    if (f === 0) s.at(Math.round(bx - 5), Math.round(by - 7), "g3"); if (f === 1) s.at(Math.round(bx + 4), Math.round(by - 8), "g3");
    return s.g; } });
}

// ---- GRIMOIRE OF SIN (Light Red) -- a book cut to seven sides, a stud at each corner and a round window in its middle.
// FRAMES: the sin that is lit in it (the wheel's own signs), and the stud that burns for it.
{ const W = 25, H = 26, C = 11.5, M = 12;
  const palette = { ...ramp("c", ["2C0612", "5C0E20", "941C30", "CC4450", "F49488"]), ...ramp("p", PAPER), ...ramp("g", METAL.gold), k: "16040C",
    A: "FF9646", B: "FF4646", D: "7896FF", E: "FFD654", G: "6EF078", H: "FF78C8", J: "D696FF" };
  const TINT = ["A", "B", "D", "E", "G", "H", "J"], corner = (i, r) => off(C, M, r, -90 + (i * 360) / 7);
  const SIGNS = [["#####", "#.#.#", "#...#", "#.#.#", "#####"], ["..#..", ".##..", ".####", "#####", ".###."], ["###..", "..#..", ".#...", "#.###", "###.#"], [".###.", "#.#.#", "###.#", "#.#.#", ".###."],
    [".....", ".###.", "##.##", ".###.", "....."], [".#.#.", "#####", "#####", ".###.", "..#.."], ["#.#.#", "#.#.#", "#####", "#####", "....."]];
  sprites.push({ path: "Content/Items/Weapons/Magic/GrimoireOfSin", W: 25, H: 26, frames: 7, ticks: 9, palette, dark: "14040A", glow: TINT, draw: (f) => {
    const s = F.flat(W, H, palette), seven = (r, x = 0, y = 0) => [0, 1, 2, 3, 4, 5, 6].map((i) => { const [u, v] = corner(i, r); return [u + x, v + y]; });
    s.plate(seven(10.8, 1.9, 2.1), "c", { bevel: 1, tones: [2, 2, 1, 1], face: 1 });
    s.plate(seven(10.4, 1.1, 1.2), "p", { bevel: 1.2, tones: [4, 4, 3, 2], face: 3, ink: 0 });
    s.plate(seven(10.9), "c", { bevel: 1.1, face: ({ u, v }) => "c" + (u + v < C + M - 3 ? 4 : u + v < C + M + 5 ? 3 : 2), ink: 1 });
    for (let i = 0; i < 7; i++) { const a = corner(i, 5.6), b = corner(i, 9.6); s.stroke([a, b], i === f ? TINT[f] : "g3"); }                          // the spokes
    s.oval(C, M, 5.7, 5.7, ({ du, dv }) => "g" + (du + dv < -0.5 ? 5 : du + dv < 0.3 ? 4 : du + dv < 0.9 ? 3 : 2), { ink: 1 });
    s.oval(C, M, 4.4, 4.4, () => "k", { ink: 0 });
    print(s, 9, 10, SIGNS[f], TINT[f]);
    for (let i = 0; i < 7; i++) { const [u, v] = corner(i, 9.7); s.ball(u, v, 1.7, "g", { ink: 1 }); if (i === f) { s.dot(u, v, TINT[f]); s.dot(u - 1, v, TINT[f]); s.dot(u, v - 1, TINT[f]); s.dot(u - 1, v - 1, TINT[f]); } else s.dot(u, v, "c2"); }
    s.lay((u, v) => (Math.abs(u - 17.4) < 1.1 && v > 20 && v < 25.6 - Math.abs(u - 17.4) * 0.9 ? (u < 17.4 ? TINT[f] : "c3") : ""), { ink: 1 });               // its ribbon takes the colour
    return s.g; } });
}

// ---- TOME OF THE ABYSS (Lime) -- the pages are a pool, and arms come up out of it. FRAMES: they sway (four); they have all
// gone out, and what they belong to looks through.
{ const W = 25, H = 27, C = 12;
  const palette = { ...ramp("c", ["06101C", "102438", "1C3E5C", "3A6C8C", "88B4C4"]), ...ramp("p", ["4A4450", "7C7484", "A8A0AC", "D0CCD0", "F4F0EC"]), ...ramp("a", ["1E0C38", "44206C", "7440A8", "B07CDC", "E8C8FF"]), k: "06020E", K: "1C0A36", ...ramp("m", VIOLET), Y: "FFE66A", W: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/TomeOfTheAbyss", W: 25, H: 27, frames: 5, ticks: 8, palette, dark: "04060E", glow: ["m3", "m4", "Y", "W"], draw: (f) => {
    const s = F.flat(W, H, palette), top = 13, beat = Math.sin((f * Math.PI) / 2), other = Math.cos((f * Math.PI) / 2), out = f === 4;
    open(s, C, top, 9.8, 9.4);
    s.oval(C, top + 6, 8.6, 4, ({ m, du, dv, u }) => (m > 0.84 ? (dv < 0 ? "m1" : "m3") : m > 0.66 && mod(u + f, 4) < 1.6 ? "m2" : m < 0.5 ? "k" : "K"), { ink: 1 });                       // the pool
    if (out) {
      s.oval(C, top + 5.8, 5, 2.7, ({ m }) => (m > 0.8 ? "a4" : m > 0.4 ? "Y" : "W"), { ink: 0 }); s.lay((u, v) => (Math.abs(u - C) < 0.9 && Math.abs(v - top - 5.8) < 2.4 ? "k" : ""), { ink: 0 });
      for (const [u, v] of [[C - 6, 10], [C + 5, 11.4], [C - 1, 8.4], [C + 1.4, 11]]) s.dot(u, v, "m3", { free: true });
      return s.g;
    }
    const arm = (path, r) => s.tube(path, [[0, r], [9, r * 0.74], [18, 0.5]], ({ t, d, r: w, tone }) => (d > w * 0.35 && mod(t, 2.6) < 1.1 && w > 0.9 ? "a5" : "a" + clamp(tone - 1, 1, 4)), { ink: 9 });
    arm([[C - 4.6, top + 6], [C - 7.6 - beat, top + 0.6], [C - 5.4 + beat, top - 5], [C - 9.2 + other * 0.9, top - 9], [C - 10.4 + beat, top - 5.8]], 1.7);
    arm([[C + 5, top + 6], [C + 8 - other, top + 0.4], [C + 6 + beat * 1.2, top - 4], [C + 9.6 - beat, top - 7], [C + 10.6, top - 3.6 + other]], 1.6);
    arm([[C + 0.4, top + 6.8], [C - 1.4 + beat, top + 0.6], [C + 1.6 - beat, top - 5], [C - 0.6 + other, top - 10], [C + 2.8 + beat * 0.6, top - 11.4], [C + 3.4, top - 8.6]], 2);
    for (const u of [C - 5, C + 0.6, C + 5.2]) for (const e of [-2, 2]) s.dot(u + e, top + 7, "m4");                                        // where they break the water
    return s.g; } });
}

// ---- DOOM ORB (Yellow) -- the head of a hound in black iron, an orb between its teeth and the end of a chain on its
// collar. FRAMES: the eye in the orb looks round (four); the orb is out at the end of its chain, and the jaws are shut.
{ const N = 28;
  const palette = { ...ramp("i", IRON), ...ramp("o", BONE), ...ramp("x", ["2C0410", "70101E", "B42A34", "F0707A", "FFC8B8"]), Y: "FFD040", Z: "FFF8C0", k: "0C0208", ...ramp("m", VIOLET) };
  const LOOK = [[-1, 0], [0, -1], [1, 0], [0, 1]];
  sprites.push({ path: "Content/Items/Weapons/Magic/DoomOrb", W: 28, H: 28, frames: 5, ticks: 9, palette, dark: "08060C", glow: ["Y", "Z", "m4"], draw: (f) => {
    const s = F.forge(N, palette), out = f === 4, gape = out ? 0.2 : 1;
    s.tube([[1.8, 0], [19, 0]], 1.2, ({ t, d, tone }) => (t > 4 && t < 9.4 ? wrap("x", 3, 3, 1)({ t, d, tone }) : "i" + tone));
    s.ball(2, 0, 1.7, "i");
    // the chain, straight down off its collar; let out, a link is left
    { const [cx, cy] = s.xy(15.4, 3).map(Math.round);
      for (let i = 0; i < (out ? 1 : 4); i++) {
        const y = cy + i * 3;
        if (i % 2) for (let j = 0; j < 4; j++) s.at(cx + 1, y + j, "i" + [4, 5, 4, 3][j]);
        else for (const [a, b, k] of [[0, 1, 5], [0, 2, 4], [1, 0, 5], [2, 1, 3], [2, 2, 3], [1, 3, 3]]) s.at(cx + a, y + b, "i" + k);
      } }
    s.plate([[16.4, -2], [20.6, -5], [14.4, -10.6], [13.4, -9]], "i", { bevel: 0.9, face: 2 });                                     // its ears, laid back
    s.plate([[17.4, -3], [20, -6.4], [24.6, -6.4 - 0.6 * gape], [27.4, -3.8 - 3 * gape], [33.4, -1.6 - 3.4 * gape], [34, -0.4 - 1.8 * gape], [27, -0.4 - 2.6 * gape], [21, 1.4]], "i", { bevel: 1, face: 3 });      // brow, muzzle, nose
    s.plate([[18, 1.2], [22, 0.6 + gape], [27, 0.8 + 2.4 * gape], [32, 0.4 + 3.2 * gape], [31.4, 2 + 3.6 * gape], [25.6, 3.4 + 2.2 * gape], [19.4, 4.2]], "i", { bevel: 1, face: 2 });      // the lower jaw
    for (const [u, l] of [[25.4, 1.8], [28.4, 1.6], [32, 2.6]]) { s.plate([[u - 0.9, -1.6 - 2.3 * gape], [u + 0.9, -1.6 - 2.3 * gape], [u + 0.2, -1.6 - 2.3 * gape + l]], "o", { bevel: 0.4, face: 5, ink: 0 }); s.plate([[u - 0.8, 1.6 + 2 * gape], [u + 1, 1.6 + 2 * gape], [u + 0.1, 1.6 + 2 * gape - l * 0.8]], "o", { bevel: 0.4, face: 4, ink: 0 }); }
    s.oval(22.6, -4, 1.5, 1.1, ({ du }) => (du > 0.3 ? "Z" : "Y"), { ink: 1 });                                      // its own eye
    band(s, 15.4, 18, "x", 3); for (const v of [-3.6, -1.2, 1.2, 3.6]) { s.dot(16.4, v, "o5", { free: true }); s.dot(17.2, v * 1.1, "o4", { free: true }); }                                       // the collar, studded
    if (out) { s.dot(33.4, 0, "m4", { free: true }); return s.g; }
    s.ball(28.8, 0.2, 3.5, "x", { ink: 9 });
    const [lx, ly] = LOOK[f], [x, y] = s.xy(28.6, 0).map(Math.round);
    for (const [a, b, k] of [[0, -1, "Z"], [-1, 0, "Y"], [0, 0, "k"], [1, 0, "Y"], [0, 1, "k"], [-1, -1, "Y"], [1, 1, "Y"], [-1, 1, "Y"], [1, -1, "Z"], [0, 2, "Y"]]) s.at(x + lx + a, y + ly + b, k);
    return s.g; } });
}

// ---- BOOK OF COLLAPSE (Yellow) -- a book whose two boards want each other: they close on whatever is held between them.
// FRAMES (a loop): wide open on a seed of light; closer; closer; shut, and what was there goes out at the edges.
{ const W = 26, H = 22, C = 12.5, M = 10.6;
  const palette = { ...ramp("c", ["1A1628", "383056", "5C5088", "8C80C0", "C8BEF0"]), ...ramp("p", PAPER), ...ramp("i", METAL.gold), ...ramp("m", VIOLET), W: "FFFFFF", k: "08040E" };
  sprites.push({ path: "Content/Items/Weapons/Magic/BookOfCollapse", W: 26, H: 22, frames: 4, ticks: 7, palette, dark: "0A0812", glow: ["m3", "m4", "m5", "W"], draw: (f) => {
    const s = F.flat(W, H, palette), gap = [7.4, 5.2, 3, 0.9][f], tilt = [2.4, 1.7, 1, 0.3][f];
    for (const e of [-1, 1]) {
      const a = C + e * gap, b = C + e * (gap + 3.8);
      s.lay((u, v) => { const q = (u - C) * e; return q > gap - 1.8 && q < gap + 0.4 && Math.abs(v - M) < 8.2 - (gap + 0.4 - q) * 0.7 ? "p" + (mod(v, 2) < 1 ? 2 : e < 0 ? 3 : 5) : ""; }, { ink: 0 });       // the pages, bristling inward
      s.plate([[a, M - 9.4], [b, M - 9.4 + tilt], [b, M + 9.4 - tilt], [a, M + 9.4]], "c", { bevel: 1.1, face: ({ v }) => "c" + (e < 0 ? (v < M ? 4 : 3) : v < M ? 3 : 2), ink: 1 });
      for (const v of [M - 6, M, M + 6]) s.lay((u, w) => { const q = (u - C) * e; return q > gap - 0.2 && q < gap + 4.8 && Math.abs(w - v) < 0.9 ? "i" + (w < v ? 5 : 3) : ""; }, { ink: 1 });                     // straps of gold
      s.ball(b + e * 0.3, M, 1.8, "m", { ink: 1 });
    }
    if (f < 3) {
      const r = [2.1, 2.7, 1.9][f];
      s.lay((u, v) => { const x = Math.abs(u - C), y = Math.abs(v - M), d = Math.min(x + y * 0.36, y * 1.4 + x * 1.2); return d < r * 0.5 ? "W" : d < r ? "m4" : d < r + 0.9 && f ? "m3" : ""; }, { ink: 0 });
      for (const y of [-1, 1]) for (let i = 0; i < 2; i++) s.dot(C + (i ? 1.6 : -1.6) * (1 - f * 0.3), M + y * (6.6 + i * 1.6 - f), "m3", { free: true });
    } else for (const [x, y] of [[0, -10.4], [0, 10], [-2, -10], [2, -10], [-3, 9.8], [3, 9.8], [0, -9], [0, 9]]) s.dot(C + x, M + y, Math.abs(x) < 1 ? "W" : "m4", { free: true });
    return s.g; } });
}

// ---- SCEPTER OF THE END (Red) -- an hourglass set in gold, and one great blade over it. FRAMES: how much of its sand has
// run (it keeps time with the glass over the foe); at the last grain the blade burns.
{ const N = 30, C = 28;
  const palette = { ...ramp("k", ["120C1A", "281E38", "443660", "705E98", "B4A6D8"]), ...ramp("g", METAL.gold), ...ramp("q", ["3C3A58", "6E7698", "A8B4D0", "DCE8F6", "FFFFFF"]), ...ramp("x", ["4A0614", "901028", "D42840", "FF7068", "FFE4D0"]), H: "2A1830" };
  sprites.push({ path: "Content/Items/Weapons/Magic/ScepterOfTheEnd", W: 30, H: 30, frames: 5, ticks: 9, palette, dark: "0A0610", glow: ["x3", "x4", "x5"], draw: (f) => {
    const s = F.forge(N, palette), run = f / 4;
    s.tube([[1.8, 0], [20, 0]], 1.25, ({ t, d, tone }) => (t > 4 && t < 10 ? wrap("g")({ t, d, tone }) : "k" + tone));
    s.ball(2, 0, 1.8, "g"); band(s, 11.6, 13, "g", 1.8); band(s, 16, 17.6, "g", 2);
    s.blade({ path: [[20.4, -4.4], [22, -8.6], [27, -10], [32.4, -7.2], [36.6, -1]], wide: [[[0, 1.4], [8, 2.6], [16, 2], [22, 0.2]], [[0, 1], [8, 1.2], [16, 1], [22, 0.2]]],
      skin: ({ d, a, t }) => (d < -a + 1 ? (f === 4 ? "x5" : "q5") : d < -a + 2 ? (f === 4 ? "x4" : "q4") : mod(t, 6) < 1.2 ? "x3" : "x2") });                                       // the blade, its edge outward
    s.lay((u, v) => {                                                                            // the glass along the staff: its far bulb is the upper one
      const q = Math.abs(u - C) / 5.6, w = 0.9 + 2.9 * Math.sin(Math.min(1, q) * Math.PI / 2), a = Math.abs(v), far = u > C;
      if (q > 1 || a > w + 0.4) return "";
      if (a > w - 0.7) return "q" + (v < 0 ? 5 : 3);
      const sand = far ? (u - C) / 5.6 < 0.94 - run * 0.94 && f < 4 : (C - u) / 5.6 > 1 - run * 0.86 && f > 0;
      return sand ? "x" + (v < -0.6 ? 4 : 3) : !far && a < 0.6 && f > 0 && f < 4 ? "x4" : v < -1.2 ? "q3" : "H";
    }, { ink: 1 });
    for (const u of [C - 6.4, C + 6.2]) s.lay((a, v) => (Math.abs(a - u) <= 1 && Math.abs(v) <= 4.4 ? "g" + (v < -2 ? 5 : v < 1.4 ? 4 : v < 3.2 ? 3 : 2) : ""), { ink: 1 });       // its plates
    s.tube([[C - 6, 4.3], [C + 6, 4.3]], 0.6, "g", { ink: 0 }); s.tube([[C - 6, -4.3], [C + 6, -4.3]], 0.6, "g", { ink: 0 });
    s.ball(C + 8.4, 0, 1.2, "x", { ink: 1 });
    return s.g; } });
}

// ---- NECRONOMICON OF ETERNIA (Purple) -- a face sewn over a book, a spine on its spine, and a hand of bone that will not
// let go of it. FRAMES: it breathes and its dead go up from it (four); in the domain its eyes are open and its stitches part.
{ const W = 24, H = 28, C = 10.6;
  const palette = { ...ramp("c", ["34241E", "6A4C3C", "9C7860", "CCAA8C", "F0D8BC"]), ...ramp("p", PAPER), ...ramp("o", BONE), ...ramp("e", ["0C4A40", "1C8C6C", "48D498", "A4FFCC", "F0FFF4"]), k: "100808", t: "3A1C18", W: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/NecronomiconOfEternia", W: 24, H: 28, frames: 5, ticks: 8, palette, dark: "0C0608", glow: ["e3", "e4", "e5", "W"], draw: (f) => {
    const s = F.flat(W, H, palette), woke = f === 4, top = 7;
    const wisps = woke ? [[4, 7, 0.6], [8.6, 8, -0.5], [13, 7.4, 0.5], [17, 6, -0.6]] : [[5 + mod(f, 2) * 0.6, [3.4, 5.4, 6.6, 4.6][f], 0.5], [13.6 - mod(f, 2) * 0.8, [6, 4.4, 3, 5.4][f], -0.5]];
    for (const [u, tall, bend] of wisps) s.tube([[u, top + 3], [u + bend * 2, top - tall * 0.5 + 1], [u - bend, top + 0.4 - tall]], [[0, 1.6], [3, 2.1], [5.4, 1.5], [9, 0.3]], ({ t, d, r }) => (woke || t < 1.6 || r < 1.1 ? (Math.abs(d) < 0.55 ? "e5" : d < 0 ? "e4" : "e3") : mod(t, 9) > 3 && mod(t, 9) < 4.2 && Math.abs(Math.abs(d) - 0.7) < 0.42 ? "k" : d > r * 0.4 ? "e3" : "e4"), { ink: 1 });
    standing(s, 3.6, top, 17, 25.4, { face: ({ u, v, deep }) => { const q = Math.hypot((u - C) / 7, (v - 15.6) / 9.6); return "c" + (deep < 1.6 ? 2 : q < 0.5 && u + v < C + 15 ? 4 : q < 0.92 ? 3 : 2); } });
    for (let v = top + 0.6; v < 26; v += 3.2) { s.ball(2.7, v + 0.6, 1.55, "o", { ink: 1 }); s.dot(1, v + 1.4, "o3", { free: true }); }                                             // vertebrae down its back
    for (const e of [-1, 1]) {                                                                     // the eyes
      const u = C + e * 3.4;
      if (woke) s.oval(u, 13.2, 2.4, 2.1, ({ m }) => (m > 0.8 ? "k" : m < 0.42 ? "W" : "e4"), { ink: 1 });
      else { s.oval(u, 13.4, 2.3, 1.9, ({ dv }) => (dv > -0.1 && dv < 0.5 ? "k" : dv < 0 ? "c4" : "c2"), { ink: 1 }); if (f === 2) s.dot(u, 13.6, "e3"); }
      s.stroke([[u - 2 * e, 11.4], [u + 2 * e, woke ? 9.4 : 10.4]], "t");
    }
    s.dot(C - 0.6, 16.4, "t"); s.dot(C + 0.8, 16.4, "t"); s.dot(C, 15.4, "c5");
    const my = 20;
    s.lay((u, v) => { const half = (woke ? 2.1 : 0.55) * Math.sqrt(Math.max(0, 1 - ((u - C) / 5.2) ** 2)); return Math.abs(u - C) < 5.2 && Math.abs(v - my) < half + 0.1 ? (woke ? (Math.abs(v - my) < 0.9 ? "e4" : "e2") : "k") : ""; }, { ink: woke ? 1 : 0 });
    for (let i = -2; i <= 2; i++) { const u = C + i * 2, t = woke && i % 2 === 0; for (const v of t ? [my - 2.6, my + 2.4] : [my - 1.2, my, my + 1]) s.dot(u, v, "t"); }                      // the stitches
    s.stroke([[C + 5, 9.4], [C + 3.6, 11]], "t"); s.stroke([[C - 6, 18], [C - 4.8, 22]], "t");
    for (let i = 0; i < 4; i++) {                                                                   // the hand: four fingers of two bones, round the edge of the boards
      const v = 11.6 + i * 3.6, tip = [15.4, 14.4, 14.6, 16][i];
      s.lay((u, w) => {
        if (u < tip || u > 21.4 || Math.abs(w - v) > 1.5) return "";
        const knuckle = Math.abs(u - 18.4) < 0.8 || u > 20.6, half = u < tip + 1 ? 0.6 : knuckle ? 1.5 : 1;
        return Math.abs(w - v) > half ? "" : u < tip + 1.4 ? "k" : "o" + (w < v - 0.4 ? 5 : w < v + 0.5 ? 4 : 2);
      }, { ink: 9 });
    }
    return s.g; } });
}

module.exports = { name: "CurseArsenal", sprites };
