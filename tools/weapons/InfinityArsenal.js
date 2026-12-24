// THE INFINITY ARSENAL redrawn (D-069, 2026-12-17): the Infinity Mage's weapons of pure mana, one per
// stage, each its own object with the life WeaponAnimationSystem names. Staves lie on the diagonal,
// head top-right at headOf(N); tomes are vanilla's turned book (tools/weapon-magic.js). Their light is
// mana's: M blue, N white.
"use strict";
const K = require("../weapon-kit.js");
const { P4, headOf, shaft, around, ball, ring, seg, tome } = require("../weapon-magic.js");

const S2 = Math.SQRT2;
const xy = (cx, cy, u, v) => [cx + (u + v) / S2, cy + (v - u) / S2];
const dot = (g, cx, cy, u, v, k) => { const [x, y] = xy(cx, cy, u, v); K.put(g, x, y, k); };
const GOLD = P4("g", "6A4A14", "B0862E", "E2BC52", "FFF0A0");
const SILVER = P4("s", "3A4458", "7A869C", "B8C4D4", "F0F4FF");
const PAGES = P4("p", "4A4434", "A49C84", "D4CCB0", "F4EEDA");
const MANA = { M: "5AA8FF", N: "FFFFFF", O: "B4DCFF" };
const sprites = [];

// ---- MANA SPARK (White) -- a white birch wand tipped with a little gold star; a mote of mana circles it.
{ const N = 20, [CX, CY] = headOf(N);
  const pal = { ...P4("w", "6A6458", "A09A8A", "CEC8B6", "F0ECE0"), ...GOLD, ...MANA };
  const ORBIT = [[3, -1], [1, -3], [-3, 0], [0, 3]];
  sprites.push({ path: "Content/Items/Weapons/Magic/ManaSpark", W: N, H: N, frames: 4, ticks: 8, palette: pal, dark: "1A1612", glow: ["M", "N", "O"], draw: (f) => {
    const g = K.grid(N, N);
    shaft(g, N, 1, 2 * CX - 6, "w", { at: (a, b) => (b === 1 && K.mod(a, 7) === 3 ? "w1" : ""), bands: [[1, 2, "g"], [2 * CX - 8, 2 * CX - 6, "g"]] });
    for (const [x, y, k] of [[0, -2, "g4"], [0, -1, "g4"], [-2, 0, "g3"], [-1, 0, "g4"], [0, 0, "N"], [1, 0, "g3"], [2, 0, "g2"], [0, 1, "g3"], [0, 2, "g2"], [-1, -1, "g3"], [1, 1, "g1"], [1, -1, "g3"], [-1, 1, "g2"]]) K.put(g, CX + x, CY + y, k);   // the star
    const [ox, oy] = ORBIT[f];
    K.put(g, CX + ox, CY + oy, "M"); K.put(g, CX + ox + Math.sign(ox), CY + oy + Math.sign(oy), "O");
    return g; } });
}

// ---- STARLIT WAND (Blue) -- a silver wand, a gold crescent cradling a sapphire; a star falls out of the
// sky into the stone, and it glints.
{ const N = 22, [CX, CY] = headOf(N);
  const pal = { ...SILVER, ...GOLD, ...P4("a", "142A6A", "2A4AB0", "4A7AE8", "A8C8FF"), ...MANA };
  const FALL = [[4, -4], [2, -2], null, null];
  sprites.push({ path: "Content/Items/Weapons/Magic/StarlitWand", W: N, H: N, frames: 4, ticks: 8, palette: pal, dark: "0C1020", glow: ["M", "N", "O"], draw: (f) => {
    const g = K.grid(N, N), ox = CX + 0.2, oy = CY - 0.2;
    shaft(g, N, 1, 2 * CX - 6, "s", { bands: [[1, 3, "g"], [9, 10, "g"]] });
    ring(g, ox, oy, 2.4, 3.4, (ang) => (Math.cos(ang - 2.36) > -0.35 ? "g" + (Math.cos(ang + 2.36) > 0.2 ? "4" : Math.sin(ang) > 0.3 ? "2" : "3") : ""));   // the crescent, open to the sky
    ball(g, ox, oy, 1.9, "a", f === 2 ? (dx, dy, d) => (d < 0.8 ? "N" : "") : null);
    if (f === 2) for (const [x, y] of [[0, -3], [3, 0], [-3, 0], [0, 3]]) K.put(g, ox + x - 0.5, oy + y - 0.5, "O");   // the glint
    if (FALL[f]) { const [x, y] = FALL[f]; K.put(g, ox + x, oy + y, "N"); K.put(g, ox + x + 1, oy + y - 1, "O"); K.put(g, ox + x + 2, oy + y - 2, "M"); }
    return g; } });
}

// ---- WELLSPRING TOME (Orange) -- deep blue boards under silver corners, a silver cup on the cover: it
// fills with mana, brims, and spills a drop down its stem.
{ const W = 16, H = 17, cx = 7, cy = 7;
  const pal = { ...P4("c", "0E1A3A", "1A2E5E", "2A4A86", "4A70B0"), ...PAGES, ...SILVER, ...MANA };
  const LEVEL = [1, 2, 3, 3];
  sprites.push({ path: "Content/Items/Weapons/Magic/WellspringTome", W, H, frames: 4, ticks: 9, palette: pal, dark: "040A18", glow: ["M", "N", "O"], draw: (f) => {
    const T = tome(W, H, cx, cy, 7, 6, { corner: "s" }), g = T.g;
    for (let y = -3; y <= 0; y++) { const half = y === 0 ? 1 : 2; for (let x = -half; x <= half; x++) K.put(g, cx + x, cy + y, Math.abs(x) === half || y === 0 ? "s" + (x < 0 ? "4" : "2") : -y < LEVEL[f] ? (y === 1 - LEVEL[f] ? "O" : "M") : "c1"); }   // the bowl
    K.put(g, cx, cy + 1, "s3"); K.put(g, cx, cy + 2, "s3");                                // the stem
    for (let x = -2; x <= 2; x++) K.put(g, cx + x, cy + 3, "s" + (x < 0 ? "4" : "2"));     // the foot
    if (f >= 2) for (let x = -1; x <= 1; x++) K.put(g, cx + x, cy - 4, x === 0 ? "N" : "O");   // brimming
    if (f === 3) { K.put(g, cx + 3, cy - 3, "M"); K.put(g, cx + 3, cy - 1, "M"); K.put(g, cx + 3, cy + 1, "O"); }   // and spilling down
    return g; } });
}

// ---- ARCANE SIPHON (Light Red) -- a pale staff banded in mana-blue, a silver horn at its head that
// drinks: a mote of light and a mote of dark spiral into its mouth.
{ const N = 26, [CX, CY] = headOf(N);
  const pal = { ...P4("s", "3A3C58", "7A7C9C", "B4B8D4", "ECEEFF"), ...P4("b", "1A2A6A", "2E54B0", "5A8AF0", "B4D4FF"), k: "0A0A18", D: "6A2AB0", ...MANA };
  const IN = [[6.4, 1.6], [5.4, -1.2], [4.4, 0.6], [3.6, -0.2]];
  sprites.push({ path: "Content/Items/Weapons/Magic/ArcaneSiphon", W: N, H: N, frames: 4, ticks: 7, palette: pal, dark: "0A0A14", glow: ["M", "N", "O"], draw: (f) => {
    const g = K.grid(N, N);
    shaft(g, N, 1, 2 * CX - 8, "s", { bands: [[1, 3, "b"], [10, 11, "b"], [18, 19, "b"]] });
    around(g, CX, CY, 7, (u, v) => {
      if (u < -3.6 || u > 2.6) return "";
      const hw = 0.9 + (u + 3.6) * 0.5;                                                    // the horn flares to its mouth
      if (Math.abs(v) > hw) return "";
      if (u > 0.8 && Math.abs(v) < hw - 1) return u > 2 ? "M" : "k";                       // its throat, the mana at its lip
      return "s" + (v < -hw + 0.8 ? "4" : v < 0 ? "3" : v < hw - 0.8 ? "2" : "1");
    });
    const [lu, lv] = IN[f], [du, dv] = IN[(f + 2) % 4];
    dot(g, CX, CY, lu, lv, "N"); dot(g, CX, CY, lu + 0.7, lv + 0.7, "O");                  // the light mote
    dot(g, CX, CY, du, -dv, "D");                                                          // and the dark one
    return g; } });
}

// ---- RECURSION SCEPTER (Pink) -- rose gold, crowned with diamonds nested in diamonds; the light falls
// inward, one diamond to the next, and flares in the heart.
{ const N = 26, [CX, CY] = headOf(N);
  const pal = { ...P4("r", "5A2A3A", "9A4A5E", "D07A8A", "F8C0C8"), ...GOLD, ...P4("e", "2A0A2A", "4A1648", "6A2468", "8A3A88"), M: "FF8AD8", N: "FFFFFF", O: "FFD0F0" };
  sprites.push({ path: "Content/Items/Weapons/Magic/RecursionScepter", W: N, H: N, frames: 4, ticks: 8, palette: pal, dark: "1A0A10", glow: ["M", "N", "O"], draw: (f) => {
    const g = K.grid(N, N), hx = CX, hy = CY;
    shaft(g, N, 1, 2 * CX - 8, "r", { bands: [[1, 3, "g"], [12, 13, "g"], [2 * CX - 10, 2 * CX - 8, "g"]] });
    for (let y = -5; y <= 5; y++) for (let x = -5; x <= 5; x++) {
      const d = Math.abs(x) + Math.abs(y), ring = [5, 3, 1, 0].indexOf(d);
      if (ring < 0) { if (d < 5) K.put(g, hx + x, hy + y, "e" + (x + y < 0 ? "3" : "2")); continue; }   // the enamel between the diamonds
      K.put(g, hx + x, hy + y, ring === f ? (ring === 3 ? "N" : "M") : ring === f - 1 ? "O" : "g" + (x + y < 0 ? "4" : x + y === 0 ? "3" : "2"));
    }
    return g; } });
}

// ---- LOOPSTAFF (Lime) -- a silver-blue staff whose head is a loop with a twist in it; a spark runs
// round the loop.
{ const N = 28, [CX, CY] = headOf(N);
  const pal = { ...P4("s", "2A3A5A", "5A7096", "94AAD0", "DCE8FF"), ...P4("b", "1A2A6A", "2E54B0", "5A8AF0", "B4D4FF"), ...MANA };
  sprites.push({ path: "Content/Items/Weapons/Magic/Loopstaff", W: N, H: N, frames: 4, ticks: 6, palette: pal, dark: "0A0E1A", glow: ["M", "N", "O"], draw: (f) => {
    const g = K.grid(N, N), ox = CX + 0.8, oy = CY - 0.8;
    shaft(g, N, 1, 2 * CX - 8, "s", { bands: [[1, 3, "b"], [11, 12, "b"], [21, 22, "b"]] });
    // the loop: the staff runs on into a curl that goes once round and crosses itself, ending in a knob
    const at = (t) => { const a = 2.36 - t * (Math.PI * 2 + 1.1); const r = 3.7 - t * 0.5; return [ox + Math.cos(a) * r, oy + Math.sin(a) * r]; };
    for (let i = 0; i <= 90; i++) { const t = i / 90, [x, y] = at(t), a = 2.36 - t * (Math.PI * 2 + 1.1); const lit = Math.cos(a + 2.36) > 0.3; K.put(g, x, y, "s" + (lit ? "4" : K.mod(Math.floor(t * 9), 2) ? "3" : "2")); K.put(g, x + (Math.cos(a) > 0 ? 1 : -1) * 0.8, y, "s" + (lit ? "3" : "1")); }
    { const [x, y] = at(1); K.put(g, x, y, "b4"); K.put(g, x + 1, y, "b3"); K.put(g, x, y + 1, "b2"); }
    for (let k = 0; k < 3; k++) { const [x, y] = at(K.mod(f / 4 - k * 0.04, 1)); K.put(g, x, y, k === 0 ? "N" : k === 1 ? "O" : "M"); }   // the spark and its trail
    return g; } });
}

// ---- BOUNDLESS ORB (Yellow) -- a gold staff holding, in a silver crescent, a hole into nothing; a ring
// of light turns round it, passing in front.
{ const N = 28, [CX, CY] = headOf(N);
  const pal = { ...GOLD, ...SILVER, k: "04040C", k1: "04040C", k2: "0A0A1A", k3: "141430", k4: "24244A", ...MANA };
  sprites.push({ path: "Content/Items/Weapons/Magic/BoundlessOrb", W: N, H: N, frames: 4, ticks: 8, palette: pal, dark: "08060A", glow: ["M", "N", "O"], draw: (f) => {
    const g = K.grid(N, N), ox = CX + 0.6, oy = CY - 0.6;
    shaft(g, N, 1, 2 * CX - 9, "g", { bands: [[1, 3, "s"], [12, 13, "s"], [2 * CX - 11, 2 * CX - 9, "s"]] });
    ring(g, ox, oy, 3.4, 4.3, (ang) => (Math.cos(ang - 2.36) > 0.2 ? "s" + (Math.cos(ang + 2.36) > 0 ? "4" : "2") : ""));   // the crescent
    const disk = [];
    for (let i = 0; i < 40; i++) { const a = i / 40 * Math.PI * 2; disk.push([ox + Math.cos(a) * 5.4, oy + Math.sin(a) * 1.7, a]); }
    for (const [x, y, a] of disk) if (Math.sin(a) < 0) K.put(g, x, y, "M");                 // the ring behind
    ball(g, ox, oy, 3.0, "k");
    for (const [x, y, a] of disk) if (Math.sin(a) >= 0) { const lit = K.mod(a - f * Math.PI / 2, Math.PI * 2) < 0.9; K.put(g, x, y, lit ? "N" : "O"); }   // and in front, its bright arc turning
    return g; } });
}

// ---- CODEX OF THE INFINITE (Red) -- violet boards under gold corners, an infinity in gold on the cover;
// a light runs round it, never ending.
{ const W = 17, H = 18, cx = 8, cy = 8;
  const pal = { ...P4("c", "1A1030", "2E2058", "4A3A86", "7A6AB8"), ...PAGES, ...GOLD, ...MANA };
  sprites.push({ path: "Content/Items/Weapons/Magic/CodexOfTheInfinite", W, H, frames: 4, ticks: 6, palette: pal, dark: "08041A", glow: ["M", "N", "O"], draw: (f) => {
    const T = tome(W, H, cx, cy, 8, 7, { corner: "g" }), g = T.g;
    const at = (t) => { const s = Math.sin(t), c = Math.cos(t), d = 1 + s * s; return [cx + 0.5 + 4.6 * c / d, cy + 0.5 + 4.6 * s * c / d]; };
    for (let i = 0; i < 64; i++) { const [x, y] = at(i / 64 * Math.PI * 2); K.put(g, x, y, y < cy + 0.5 ? "g4" : "g2"); }   // the infinity
    for (let t = 0; t < 3; t++) { const [x, y] = at(f * Math.PI / 2 - t * 0.3); K.put(g, x, y, t === 0 ? "N" : t === 1 ? "O" : "M"); }   // the light running round it
    return g; } });
}

module.exports = { name: "InfinityArsenal", sprites };
