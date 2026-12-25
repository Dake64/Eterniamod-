// THE RESONANT CROSSBOW AND THE NULLSTEEL REPEATER (D-069, 2026-12-17): the Virtuoso's promotion and the lab's
// repeater. They lie level, prod at the front; each sprite's `held` is where the hand holds it and where the bolt
// leaves it, in art pixels (its C# doubles them). The nineteen bows that were here are drawn in ArcherBows.js
// since their second redraw (D-078, 2026-12-24).
"use strict";
const K = require("../weapon-kit.js");
const { P4, bow, slab, wedge, grip, guard } = require("../weapon-ranged.js");

const STRING = { t: "E8E0D0", T: "FFFFFF" };
const sprites = [];
const held = (o) => { const cy = Math.round((o.top + o.bot) / 2); return { grip: [Math.round(o.xs + o.depth + o.w0 / 2), cy], muzzle: [Math.round(o.xs + o.depth + o.w0 + 1), cy] }; };
const free = (g, x, y) => !K.get(g, Math.floor(x), Math.floor(y));
const putFree = (g, x, y, k) => { if (free(g, x, y)) K.put(g, x, y, k); };
const disc = (g, cx, cy, r, fn) => { for (let y = Math.floor(cy - r); y <= Math.ceil(cy + r); y++) for (let x = Math.floor(cx - r); x <= Math.ceil(cx + r); x++) { const dx = x + 0.5 - cx, dy = y + 0.5 - cy, d = Math.hypot(dx, dy); if (d <= r) { const k = fn(dx, dy, d); if (k) K.put(g, x, y, k); } } };

// ---- RESONANT CROSSBOW (the Virtuoso's promotion) -- a crossbow in walnut and brass with a tuning fork
// on its nose: the fork rings, and a note rises off it.
{ const W = 31, H = 16;
  const pal = { ...P4("w", "3A2010", "5E3620", "87542E", "B07A48"), ...P4("b", "5A3C14", "9A7028", "D0A040", "F8D888"), ...P4("s", "4A5464", "8A96A8", "C0CAD8", "F0F4FF"), k: "1A1410", ...STRING, R: "C8F0FF", N: "FFE890" };
  sprites.push({ path: "Content/Items/Weapons/Promotion/ResonantCrossbow", W, H, frames: 4, ticks: 8, palette: pal, dark: "0E0806", glow: ["R", "N"], bare: ["t"], held: { grip: [12, 11], muzzle: [29, 7] }, draw: (f) => {
    const g = K.grid(W, H);
    wedge(g, 0, 7, 12, 9, 6, 9, "w");                                                         // the stock
    slab(g, 9, 6, 27, 8, "w");                                                                // the tiller
    for (let x = 11; x <= 26; x++) K.put(g, x, 5, x < 15 ? "b3" : "k");                      // the groove
    grip(g, 12, 9, 5, "w", { slant: 0.4 }); guard(g, 14, 9, "b");
    for (const x of [9, 20, 27]) { K.put(g, x, 6, "b4"); K.put(g, x, 7, "b3"); K.put(g, x, 8, "b2"); }
    for (let y = 0; y <= 14; y++) { const u = (y - 7) / 7.5, x = 22 + Math.round(2.2 * (1 - u * u)); K.put(g, x, y, y < 7 ? "b4" : "b3"); K.put(g, x + 1, y, "b1"); }   // the prod
    K.line(g, 22, 0, 14, 5, "t"); K.line(g, 22, 14, 14, 6, "t");                               // its string, drawn to the latch
    for (const [x, y, k] of [[27, 4, "s3"], [27, 3, "s3"], [26, 2, f % 2 ? "R" : "s4"], [26, 1, f % 2 ? "R" : "s4"], [28, 2, f % 2 ? "s2" : "R"], [28, 1, f % 2 ? "s2" : "R"]]) K.put(g, x, y, k);   // the tuning fork, ringing
    if (f < 3) { const ny = 3 - f; K.put(g, 30, ny, "N"); K.put(g, 29, ny + 1, "N"); K.put(g, 30, ny + 1, "N"); }   // a note rising
    return g; } });
}

// ---- NULLSTEEL REPEATER -- a repeating crossbow of nullsteel, its magazine on top, a void burning at the
// heart of its prod; a bolt slides into the groove.
{ const W = 30, H = 15;
  const pal = { ...P4("n", "16182A", "2E3250", "5A6288", "A0AAD8"), ...P4("k", "0E0C16", "1E1A2A", "34304A", "4A4466"), ...P4("o", "4A4E5A", "8A8E9C", "C0C4D0", "ECEEF8"), v: "04020A", V: "9B43EF", W: "F2E0FF", ...STRING };
  const SLIDE = [0, 2, 4, 6];
  sprites.push({ path: "Content/Items/Weapons/Ranger/NullsteelRepeater", W, H, frames: 4, ticks: 8, palette: pal, dark: "06060C", glow: ["V", "W"], bare: ["t"], held: { grip: [10, 11], muzzle: [28, 7] }, draw: (f) => {
    const g = K.grid(W, H);
    wedge(g, 0, 6, 11, 8, 6, 9, "n");                                                         // the stock
    slab(g, 7, 6, 25, 8, "n");                                                                // the body
    slab(g, 10, 1, 17, 5, "k", { at: (x, y) => (y > 1 && y < 5 && x % 2 === 0 ? "k1" : "") });   // the magazine
    for (let x = 18; x <= 25; x++) K.put(g, x, 5, "v");                                       // the groove
    const bx = 18 + SLIDE[f]; for (let x = bx; x < Math.min(bx + 4, 26); x++) K.put(g, x, 5, x === bx + 3 ? "W" : "o3");   // a bolt slides in
    grip(g, 10, 9, 5, "k", { slant: 0.4 }); guard(g, 12, 9, "n");
    for (let y = 0; y <= 13; y++) { const u = (y - 6.5) / 7, x = 22 + Math.round(2 * (1 - u * u)); K.put(g, x, y, y < 7 ? "n4" : "n3"); K.put(g, x + 1, y, "n1"); }   // the prod
    K.line(g, 22, 0, 16, 5, "t"); K.line(g, 22, 13, 16, 6, "t");
    K.put(g, 25, 7, f % 2 ? "W" : "V"); K.put(g, 25, 6, "V"); K.put(g, 26, 7, "V"); K.put(g, 25, 8, "V");   // the void at the prod's heart
    for (let y = 6; y <= 8; y++) { K.put(g, 27, y, "n2"); K.put(g, 28, y, y === 7 ? "v" : "n1"); }   // the nose
    return g; } });
}

module.exports = { name: "RangerBows", sprites };
