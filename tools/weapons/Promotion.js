// THE PROMOTION WEAPONS redrawn (D-069, 2026-12-17): the first weapon of five subclasses, given at the
// Wall of Flesh -- each its own object with the life WeaponAnimationSystem names. (The promotion guns,
// bows and whips are drawn with their families: RangerGuns, RangerBows, SummonerWhips.) The mace and the
// cleaver lie on the diagonal like vanilla's swung weapons, head top-right; the tome is vanilla's turned
// book (tools/weapon-magic.js); the focus is a lyre held up; the yoyo is round.
"use strict";
const K = require("../weapon-kit.js");
const { P4, headOf, shaft, around, ball, ring, seg, tome } = require("../weapon-magic.js");

const S2 = Math.SQRT2;
const SILVER = P4("s", "3A4458", "7A869C", "B8C4D4", "F0F4FF");
const GOLD = P4("y", "6A4A14", "B0862E", "E2BC52", "FFF0A0");
const LEATHER = P4("l", "2A160C", "4E2C18", "74462A", "9A6A44");
const PAGES = P4("p", "4A4434", "A49C84", "D4CCB0", "F4EEDA");
const sprites = [];

// ---- ARCANE FOCUS (the Arcane Bard) -- a silver lyre, its horns curling out, a gold yoke, four strings
// over a sound box set with a violet crystal: a string sings and a note rises off it.
{ const W = 16, H = 17;
  const pal = { ...SILVER, ...GOLD, ...P4("w", "4A2C1A", "74462A", "9A6A44", "C49A6A"), S: "E8D0FF", N: "D4A0FF", V: "B060FF", v: "F0D8FF", t: "C8C0B0" };
  sprites.push({ path: "Content/Items/Weapons/Promotion/ArcaneFocus", W, H, frames: 4, ticks: 8, palette: pal, dark: "100C14", glow: ["S", "N", "V", "v"], draw: (f) => {
    const g = K.grid(W, H), cx = 7.5;
    for (let y = 2; y <= 12; y++) { const hw = 4.2 + 1.6 * Math.cos((y - 2) / 10 * Math.PI) * 0.9; for (const side of [-1, 1]) { const x = Math.round(cx + side * hw - (side < 0 ? 0.5 : -0.5)); K.put(g, x, y, side < 0 ? "s4" : "s2"); K.put(g, x - side, y, side < 0 ? "s3" : "s1"); } }   // the two arms
    for (const side of [-1, 1]) { K.put(g, Math.round(cx + side * 6.4 - (side < 0 ? 0.5 : -0.5)), 1, side < 0 ? "s4" : "s2"); K.put(g, Math.round(cx + side * 7 - (side < 0 ? 0.5 : -0.5)), 0, "s3"); }   // the horns curl out
    for (let x = 3; x <= 12; x++) { K.put(g, x, 3, x < 8 ? "y4" : "y3"); K.put(g, x, 4, "y2"); }   // the gold yoke
    const sing = [5, 7, 8, 10][f];
    for (const x of [5, 7, 8, 10]) for (let y = 5; y <= 11; y++) K.put(g, x, y, x === sing && (y + f) % 2 ? "S" : "t");   // the strings, one singing
    for (let y = 11; y <= 15; y++) for (let x = 3; x <= 12; x++) { const dx = (x - cx) / 4.6, dy = (y - 13.2) / 2.3; if (dx * dx + dy * dy <= 1) K.put(g, x, y, "w" + (dy < -0.3 ? (dx < 0 ? "4" : "3") : dx < 0 ? "2" : "1")); }   // the sound box
    for (const [x, y, k] of [[7, 12, "v"], [8, 12, "V"], [7, 13, "V"], [8, 13, "V"], [7, 14, "V"], [8, 14, "V"]]) K.put(g, x, y, k);   // its crystal
    const ny = 9 - f * 2;
    if (ny >= 0) { K.put(g, 14, ny, "N"); K.put(g, 15, ny, "N"); K.put(g, 15, ny - 1, "N"); if (ny >= 2) K.put(g, 15, ny - 2, "N"); }   // a note rising
    return g; } });
}

// ---- INFINITY TOME (the Infinity Mage) -- deep blue boards under silver corners, a gold spiral -- the
// well -- on the cover: it fills with mana from its heart outward, and empties.
{ const W = 16, H = 17, cx = 7, cy = 7;
  const pal = { ...P4("c", "0E1838", "1A2C5A", "2A4682", "466CAC"), ...PAGES, ...SILVER, ...GOLD, M: "5AA8FF", N: "FFFFFF" };
  const FILL = [0.25, 0.55, 0.85, 1.0];
  sprites.push({ path: "Content/Items/Weapons/Promotion/InfinityTome", W, H, frames: 4, ticks: 8, palette: pal, dark: "040A18", glow: ["M", "N"], draw: (f) => {
    const T = tome(W, H, cx, cy, 7, 6, { corner: "s" }), g = T.g;
    const n = 70;
    for (let i = 0; i <= n; i++) { const t = i / n, a = t * Math.PI * 4.2, r = 0.6 + t * 4.2; const x = cx + 0.5 + Math.cos(a) * r, y = cy + 0.5 + Math.sin(a) * r; const c = T.cover(Math.floor(x), Math.floor(y)); if (!c || c.e < 2) continue; K.put(g, x, y, t <= FILL[f] ? (t > FILL[f] - 0.08 ? "N" : "M") : Math.sin(a) < 0 ? "y4" : "y2"); }
    return g; } });
}

// ---- IMPACT MACE (the Stunner) -- a leather-wrapped haft, a steel head with four flanges round a brass
// core; the stun crackles from flange to flange.
{ const N = 22, [CX, CY] = headOf(N);
  const pal = { ...P4("m", "2A2E38", "545A6A", "8A92A4", "C8D0E0"), ...P4("b", "4E3418", "8A6030", "C49A50", "F0D490"), ...LEATHER, Y: "9AE8FF", Z: "FFFFFF" };
  const ARC = [[0, 1], [1, 2], [2, 3], [3, 0]];
  sprites.push({ path: "Content/Items/Weapons/Promotion/ImpactMace", W: N, H: N, frames: 4, ticks: 7, palette: pal, dark: "0C0E12", glow: ["Y", "Z"], draw: (f) => {
    const g = K.grid(N, N);
    shaft(g, N, 1, 2 * CX - 8, "l", { at: (a, b) => (K.mod(a, 3) === 0 && a < 12 ? "l1" : ""), bands: [[1, 2, "b"], [12, 13, "b"], [2 * CX - 9, 2 * CX - 8, "b"]] });
    around(g, CX, CY, 6, (u, v, dx, dy, d) => {
      const fl = (Math.abs(dx) < 1.1 && Math.abs(dy) <= 5.2) || (Math.abs(dy) < 1.1 && Math.abs(dx) <= 5.2);   // flanges up, down, fore and back
      if (d <= 1.5) return "b" + (dx + dy < 0 ? "4" : "2");                                  // the brass core
      if (d <= 3.4) return "m" + (dx + dy < -1.5 ? "4" : dx + dy < 0.5 ? "3" : "2");         // the head
      if (fl && d <= 5.2) return "m" + (dx < -0.2 || dy < -0.2 ? (d > 4.4 ? "4" : "3") : d > 4.4 ? "2" : "1");   // its flanges
      return "";
    });
    const tips = [[0, -5], [5, 0], [0, 5], [-5, 0]].map(([dx, dy]) => [CX + dx, CY + dy]);
    const [p, q] = ARC[f].map((i) => tips[i]);
    seg(g, p[0], p[1], q[0], q[1], (x, y, i, n) => (i === 0 || i === n ? "" : (i % 2 ? "Y" : "Z")));   // the stun leaps between two flanges
    return g; } });
}

// ---- RAGE CLEAVER (the Berserker) -- a short wrapped grip, a great square blade with a notched edge and
// a black spine, three rage runes down it: they wake one by one, then all burn.
{ const N = 22, [CX, CY] = headOf(N);
  const pal = { ...P4("e", "2E2A2A", "5E5854", "9A928A", "DCD4CA"), ...P4("k", "120E0E", "221C1C", "3A3030", "524646"), ...LEATHER, ...P4("b", "4E2A18", "7A3E22", "A85A30", "D08850"), R: "FF3020", Q: "FFB060" };
  const LIT = [[0], [0, 1], [0, 1, 2], [0, 1, 2]];
  sprites.push({ path: "Content/Items/Weapons/Promotion/RageCleaver", W: N, H: N, frames: 4, ticks: 8, palette: pal, dark: "0A0606", glow: ["R", "Q"], draw: (f) => {
    const g = K.grid(N, N), hx = CX - 1, hy = CY + 1;
    shaft(g, N, 1, 2 * hx - 9, "l", { at: (a, b) => (K.mod(a, 2) === 0 ? "l1" : ""), bands: [[1, 2, "b"], [2 * hx - 11, 2 * hx - 9, "b"]] });
    around(g, hx, hy, 10, (u, v) => {
      if (u < -4.4 || u > 6.6 || v < -1.6 || v > 6.2) return "";
      const notch = v > 5.4 && K.mod(Math.round(u), 4) === 1;
      if (notch) return "";
      if (v < -0.6) return "k" + (u < 1 ? "4" : "3");                                         // the black spine
      if (v > 5.0) return "e4";                                                                // the bright edge
      if (u > 5.8) return "e2";
      return "e" + (v < 2.2 ? "3" : "2");
    });
    const runes = [[-2.4, 2.4], [0.8, 2.4], [4.0, 2.4]];
    runes.forEach(([u, v], i) => { const [x, y] = [hx + (u + v) / S2, hy + (v - u) / S2]; const on = LIT[f].includes(i); K.put(g, x, y, on ? (f === 3 ? "Q" : "R") : "k2"); K.put(g, x + 1, y, on ? "R" : "k2"); });   // the rage runes
    return g; } });
}

// ---- PRACTICE YOYO (the Yoyo Master) -- two wooden halves round a red band, a string looped on its axle;
// it spins: a mark runs round the band.
{ const W = 12, H = 12;
  const pal = { ...P4("w", "4A2C1A", "7A4C2C", "A87444", "D4A46C"), ...P4("r", "5A0E10", "9A1E20", "D23A34", "FF7A6A"), t: "E8E0D0", Z: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Promotion/PracticeYoyo", W, H, frames: 4, ticks: 6, palette: pal, dark: "100806", glow: ["Z"], draw: (f) => {
    const g = K.grid(W, H), cx = 5.5, cy = 6.5;
    ball(g, cx, cy, 4.6, "w");
    ring(g, cx, cy, 2.4, 3.4, (ang) => "r" + (Math.cos(ang + 2.36) > 0.3 ? "4" : Math.cos(ang + 2.36) > -0.4 ? "3" : "2"));   // the red band
    ball(g, cx, cy, 1.4, "w", (dx, dy) => (dx + dy < 0 ? "w4" : "w2"));                     // the axle's cap
    const a = -f * Math.PI / 2 - 0.8;
    K.put(g, cx + Math.cos(a) * 2.9, cy + Math.sin(a) * 2.9, "Z");                          // the spinning mark
    for (const [x, y] of [[9, 2], [10, 1], [10, 0], [11, 1]]) K.put(g, x, y, "t");          // the string's loop
    return g; } });
}

module.exports = { name: "Promotion", sprites };
