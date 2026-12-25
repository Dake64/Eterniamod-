// THE RESONANT CROSSBOW AND THE NULLSTEEL REPEATER (D-069, 2026-12-17; the repeater again D-078, 2026-12-24): the Virtuoso's promotion and the lab's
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

// ---- NULLSTEEL REPEATER -- drawn a second time (D-078, 2026-12-24): a crossbow whose prod is in pieces, and the void between
// them is what bends. Its frames are its string (HeldFrame in the C#): let go, half back, a bolt in the groove; and
// the last is the cable out, its reel turning, nothing in the groove and nothing on the nose.
{ const F = require("../weapon-forge.js"), { ramp, clamp, mod } = F, W = 34, H = 21, cy = 9.5;
  const pal = { ...ramp("n", ["16182E", "333A5C", "5E6A94", "A0B0D8", "EEF4FF"]), ...ramp("k", ["0C0A16", "1E1A2C", "3A3450", "5E567A", "9C94B4"]), ...ramp("o", ["4A4E5A", "7E8494", "B8BECC", "E8ECF4", "FFFFFF"]), v: "3C1478", V: "9B43EF", Q: "D8A0FF", W: "F8ECFF", t: "D8C8F0", B: "F4F8FF", b: "A8B0C4" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/NullsteelRepeater", W: 34, H: 21, frames: 4, ticks: 8, palette: pal, dark: "06060C", glow: ["v", "V", "Q", "W"], bare: ["t", "V", "Q", "B", "b", "W"], held: { grip: [10, 13], muzzle: [32, 9] }, draw: (f) => {
    const s = F.flat(W, H, pal), out = f === 3, box = (x0, y0, x1, y1, m, o) => s.plate([[x0, y0], [x1, y0], [x1, y1], [x0, y1]], m, o);
    s.plate([[0, 7.6], [7, 7], [12, 7.4], [12, 11.4], [7, 12], [3, 15.4], [0, 14.6]], "n", { bevel: 1, face: 3 }); s.lay((u, v) => (Math.hypot(u - 4.6, (v - 11) * 1.4) < 1.5 ? "V" : ""), { ink: 1 });   // a hole in the stock, not empty
    s.tube([[11.4, 11], [9.8, 16]], 1.8, ({ t, d, tone }) => "k" + clamp(mod(t + d * 0.8, 2.4) < 0.8 ? 1 : tone, 1, 5));
    // the prod, in pieces, the void between them
    const bend = [0, 0.7, 1.6, 0][f], at = (e, k) => [26.6 - k * k * (4.6 + bend * 1.6), cy + e * k * (9 - bend * 0.5)];
    for (const e of [-1, 1]) {
      s.stroke([at(e, 0.1), at(e, 0.4), at(e, 0.7), at(e, 0.98)], (j) => (mod(j + f, 3) ? "V" : "Q"), { free: true });
      for (const [a, b, r] of [[0.08, 0.36, 1.7], [0.46, 0.7, 1.5], [0.8, 1.02, 1.1]]) s.tube([at(e, a), at(e, b)], r, "n", { ink: 1 });
    }
    for (const e of [-1, 1]) for (const k of [0.41, 0.75]) { const [x, y] = at(e, k); s.dot(x, y, "Q"); s.dot(x - 1, y, "V"); s.dot(x + 1, y, "V"); }
    const latch = [24.4, 19.4, 13.6, 24.4][f];
    for (const e of [-1, 1]) s.stroke([at(e, 1.02), [latch, cy - 1.5]], f === 2 ? "Q" : "t", { free: true });
    box(11, 8, 27, 11.4, "n", { bevel: 1, face: 3 }); s.stroke([[13, 8.5], [27, 8.5]], out ? "k1" : "v"); s.stroke([[14.5, 10.5], [24.5, 10.5]], (j) => (j % 3 ? "n2" : "n4"));
    // its box of bolts, their points showing
    box(12.4, 1.4, 20, 6.8, "k", { bevel: 1, face: 2 }); for (let i = 0; i < 3 - (f === 2 ? 1 : 0); i++) { s.stroke([[13.5, 5.5 - i * 1.5], [17.5, 5.5 - i * 1.5]], "o3"); s.dot(18.5, 5.5 - i * 1.5, "Q"); }
    if (f === 2) { s.stroke([[14, 7.5], [27, 7.5]], (j) => (j % 5 ? "B" : "b"), { free: true }); s.dot(27.5, 7.5, "W", { free: true }); s.dot(28.5, 7.5, "Q", { free: true }); }
    // the nose: a claw that holds the hook, or a hole the cable comes out of
    s.plate([[26, 7], [29, 6.4], [31, 8], [30, cy], [31, 11], [29, 12.6], [26, 12]], "n", { bevel: 1, face: 3 }); s.dot(28.5, cy, out ? "W" : "V"); s.dot(27.5, cy, "V");
    if (!out) { s.stroke([[30.5, cy], [32.5, cy]], "o4", { free: true }); s.dot(32.5, cy - 1, "o3", { free: true }); s.dot(32.5, cy + 1, "o2", { free: true }); s.dot(33.5, cy, "Q", { free: true }); }
    else for (let x = 29.5; x < 34; x++) s.dot(x, cy + (x % 2 < 1 ? 0 : 0.2), x % 4 < 2 ? "W" : "Q", { free: true });
    // the reel
    s.ball(19.4, 13.8, 3.6, ({ m, du, dv, tone }) => (m > 0.76 ? "n" + clamp(tone + 1, 2, 5) : m < 0.28 ? (out ? "W" : "o3") : mod((Math.atan2(dv, du) / (Math.PI * 2)) * 4 + (out ? 0.5 : f * 0.12), 1) < 0.34 ? (out ? "Q" : "k4") : out ? "v" : "V"), { ink: 2 });
    s.stroke([[12.5, 12], [13, 14], [15.4, 14.2]], "n3", { free: true }); s.dot(13.5, 12.5, "o4", { free: true });
    return s.g; } });
}

module.exports = { name: "RangerBows", sprites };
