// THE CURSE ARSENAL redrawn (D-069, 2026-12-17): the Cursed Mage's tomes and staves, each its own
// object with the life WeaponAnimationSystem names. Staves lie on the diagonal, head top-right at
// headOf(N); tomes are vanilla's turned book (tools/weapon-magic.js). The curse burns in two lights --
// shadowflame violet U and cursed green G -- and in each weapon's own (a socket's red, a rift's cyan).
"use strict";
const K = require("../weapon-kit.js");
const { P4, headOf, shaft, around, ball, ring, seg, tome } = require("../weapon-magic.js");

const S2 = Math.SQRT2;
const xy = (cx, cy, u, v) => [cx + (u + v) / S2, cy + (v - u) / S2];
const dot = (g, cx, cy, u, v, k) => { const [x, y] = xy(cx, cy, u, v); K.put(g, x, y, k); };
const IRON = P4("i", "121018", "2A2636", "4A4460", "8278A4");
const BONE = P4("o", "6A5E48", "A89A7C", "D4C8A8", "F4ECD8");
const GOLD = P4("g", "6A4A14", "B0862E", "E2BC52", "FFF0A0");
const SILVER = P4("s", "3A4458", "7A869C", "B8C4D4", "F0F4FF");
const PAGES = P4("p", "4A4034", "9C9078", "CCC0A4", "EEE6D0");
const sprites = [];

// ---- INITIATE'S GRIMOIRE (White) -- a worn leather primer with a web stitched over its cover; a
// spider lowers itself down the web on its thread, and climbs back.
{ const W = 16, H = 17, cx = 7, cy = 7;
  const pal = { ...P4("c", "1A1412", "302624", "4A3C36", "6A5A50"), ...PAGES, w: "B4ACA0", t: "F0ECE4", ...P4("k", "06040A", "0E0A10", "2A2230", "6A5E70"), R: "FF3030" };
  const DROP = [0, 1, 2, 1];
  sprites.push({ path: "Content/Items/Weapons/Magic/InitiatesGrimoire", W, H, frames: 4, ticks: 10, palette: pal, dark: "0A0806", glow: ["R"], draw: (f) => {
    const T = tome(W, H, cx, cy, 7, 6), g = T.g, hx = cx, hy = cy - 2;
    const inner = (x, y) => { const c = T.cover(x, y); return c && c.e >= 2; };
    for (const [ex, ey] of [[-6, 0], [6, 0], [-3, -4], [3, -4], [-4, 4], [4, 4]]) seg(g, hx, hy, hx + ex, hy + ey, (x, y) => (inner(x, y) ? "w" : ""));   // the web's spokes
    for (const r of [2, 4]) ring(g, hx + 0.5, hy + 0.5, r - 0.4, r + 0.4, (ang) => { const x = Math.floor(hx + 0.5 + Math.cos(ang) * r), y = Math.floor(hy + 0.5 + Math.sin(ang) * r); return inner(x, y) && K.mod(Math.round(ang * 3), 2) === 0 ? "w" : ""; });   // its rings
    const sy = hy + 2 + DROP[f];
    for (let y = hy; y < sy; y++) K.put(g, cx, y, "t");                                    // the thread
    for (const [x, y] of [[-1, -1], [2, -1], [-1, 1], [2, 1], [-2, 2], [3, 2], [-1, 3], [2, 3]]) K.put(g, cx + x, sy + y, "k1");   // eight legs
    for (const [x, y, k] of [[0, 0, "k3"], [1, 0, "k2"], [0, 1, "k4"], [1, 1, "k2"], [0, 2, "k2"], [1, 2, "k1"]]) K.put(g, cx + x, sy + y, k);   // the body, lit on its back
    K.put(g, cx, sy, "R"); K.put(g, cx + 1, sy, "R");
    return g; } });
}

// ---- CURSED APPRENTICE TOME (Light Red) -- violet boards under silver corners, a silver clasp, and a
// shadowflame on the cover that flickers, its tongue leaning one way, then the other.
{ const W = 16, H = 17, cx = 7, cy = 7;
  const pal = { ...P4("c", "1E0A2E", "3A1658", "5A2A80", "8A50B0"), ...PAGES, ...SILVER, ...P4("U", "3A0A5A", "8A2AD0", "C060FF", "F0C8FF") };
  const LEAN = [0, 1, 0, -1], TALL = [5, 6, 6, 5];
  sprites.push({ path: "Content/Items/Weapons/Magic/CursedApprenticeTome", W, H, frames: 4, ticks: 7, palette: pal, dark: "0C0414", glow: ["U3", "U4"], draw: (f) => {
    const T = tome(W, H, cx, cy, 7, 6, { corner: "s" }), g = T.g;
    for (let r = 0; r < TALL[f]; r++) {                                                    // the flame: rows from its root up
      const y = cy + 2 - r, half = [2, 2, 2, 1, 1, 0][Math.min(5, r + 6 - TALL[f])] ?? 0, lean = Math.round(LEAN[f] * r / 4);
      for (let x = -half; x <= half; x++) K.put(g, cx + x + lean, y, r === TALL[f] - 1 || (x === 0 && r < 3) ? "U4" : Math.abs(x) === half && half > 0 ? "U2" : "U3");
    }
    K.put(g, cx + 6, cy, "s4"); K.put(g, cx + 6, cy + 1, "s2");                            // the clasp
    return g; } });
}

// ---- VOID ROD (Blue) -- a rod of black iron ringed in violet, a dark silver ring at its tip round a
// hole into nothing; motes spiral in and are gone.
{ const N = 22, [CX, CY] = headOf(N);
  const pal = { ...IRON, ...P4("s", "2A2638", "4A4460", "746C90", "A8A0C8"), ...P4("U", "3A0A5A", "8A2AD0", "C060FF", "F0C8FF"), v: "06020C" };
  sprites.push({ path: "Content/Items/Weapons/Magic/VoidRod", W: N, H: N, frames: 4, ticks: 8, palette: pal, dark: "06040A", glow: ["U3", "U4"], draw: (f) => {
    const g = K.grid(N, N), ox = CX + 0.4, oy = CY - 0.4;
    shaft(g, N, 1, 2 * CX - 6, "i", { bands: [[1, 3, "s"], [9, 9, "U"], [13, 13, "U"], [2 * CX - 8, 2 * CX - 6, "s"]] });
    ring(g, ox, oy, 2.5, 3.6, (ang) => "s" + (Math.cos(ang + 2.36) > 0.3 ? "4" : Math.cos(ang + 2.36) > -0.4 ? "3" : "1"));
    around(g, ox, oy, 2.6, (u, v, dx, dy, d) => (d < 1.5 ? "v" : d < 2.5 ? "U2" : ""));
    for (let i = 0; i < 3; i++) {                                                          // motes spiralling in
      const s = (f + i) % 4, r = 5.6 - s * 1.0, ang = i * 2.1 + s * 0.9;
      if (r > 2.6) K.put(g, ox + Math.cos(ang) * r, oy + Math.sin(ang) * r, s > 1 ? "U4" : "U3");
    }
    return g; } });
}

// ---- ECLIPSE STAFF (Green) -- dark bronze, crowned with a black sun: its corona turns round it and a
// bead of light burns on its rim.
{ const N = 24, [CX, CY] = headOf(N);
  const pal = { ...P4("b", "2A1A0E", "4E341A", "7A5428", "A87C44"), k: "0C0810", k1: "0C0810", k2: "1A1424", k3: "2A2238", k4: "3A3050", O: "FF9A20", P: "FFE890", Q: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/EclipseStaff", W: N, H: N, frames: 4, ticks: 7, palette: pal, dark: "080608", glow: ["O", "P", "Q"], draw: (f) => {
    const g = K.grid(N, N), ox = CX + 0.4, oy = CY - 0.4;
    shaft(g, N, 1, 2 * CX - 6, "b", { bands: [[1, 3, "b"], [2 * CX - 8, 2 * CX - 6, "b"]] });
    ring(g, ox, oy, 2.9, 5.2, (ang, d) => (Math.abs(Math.sin(4 * (ang - f * Math.PI / 16))) < (d < 3.9 ? 0.55 : 0.28) ? (d < 3.9 ? "P" : "O") : d < 3.4 ? "O" : ""));   // the corona's rays
    ball(g, ox, oy, 2.9, "k");
    const a = -0.6 + f * Math.PI / 2;
    K.put(g, ox + Math.cos(a) * 2.6, oy + Math.sin(a) * 2.6, "Q");                         // the bead on the rim
    return g; } });
}

// ---- FORBIDDEN TOME (Green) -- bound in green-black scales, chained shut across the cover and locked
// in iron; cursed ooze seeps past the lock and drips down.
{ const W = 16, H = 17, cx = 7, cy = 7;
  const pal = { ...P4("c", "0E1A10", "1E3020", "2E4A30", "4A6A48"), ...PAGES, ...IRON, ...P4("G", "2A5A0A", "5AA81A", "9AF03A", "E0FFB0") };
  const DRIP = [[[0, 3]], [[0, 3], [0, 4]], [[0, 3], [0, 4], [0, 5]], [[0, 3], [0, 6]]];
  sprites.push({ path: "Content/Items/Weapons/Magic/ForbiddenTome", W, H, frames: 4, ticks: 8, palette: pal, dark: "060A06", glow: ["G3", "G4"], draw: (f) => {
    const T = tome(W, H, cx, cy, 7, 6), g = T.g;
    for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) { const c = T.cover(x, y); if (c && c.e >= 2 && K.mod(x + 2 * y, 3) === 0) K.put(g, x, y, "c3"); }   // scales
    for (const [ex, ey] of [[-6, 0], [6, 0], [0, -6], [0, 6]]) seg(g, cx, cy, cx + ex, cy + ey, (x, y, i) => { const c = T.cover(x, y); return c && c.e >= 1 ? (i % 2 ? "i4" : "i3") : ""; });   // the chains, across both ways
    for (let y = -1; y <= 2; y++) for (let x = -1; x <= 1; x++) K.put(g, cx + x, cy + y, x === 0 && y === 1 ? "i1" : y < 0 || x < 0 ? "i4" : "i3");   // the padlock, its keyhole
    for (const [x, y] of [[-1, -2], [0, -3], [1, -2]]) K.put(g, cx + x, cy + y, "i4");                                // its shackle
    for (const [x, y] of DRIP[f]) K.put(g, cx + x, cy + y, y === DRIP[f][DRIP[f].length - 1][1] ? "G4" : "G3");
    K.put(g, cx + 1, cy + 2, "G3"); K.put(g, cx - 1, cy + 3, "G3");
    return g; } });
}

// ---- ABYSSAL CODEX (Orange) -- a codex bound in black-crimson hide with corners of bone, a skull on its
// cover; the sockets burn, brighter and dimmer.
{ const W = 16, H = 17, cx = 7, cy = 7;
  const pal = { ...P4("c", "1A0608", "34101A", "4E1A28", "74303E"), ...PAGES, ...BONE, R: "C02A60", S: "FF70B0" };
  const SKULL = [" ooo ", "ooooo", "oXoXo", "ooooo", " o.o "];
  sprites.push({ path: "Content/Items/Weapons/Magic/AbyssalCodex", W, H, frames: 4, ticks: 8, palette: pal, dark: "0A0204", glow: ["R", "S"], draw: (f) => {
    const T = tome(W, H, cx, cy, 7, 6, { corner: "o" }), g = T.g, hot = f === 1 || f === 2 ? "S" : "R";
    SKULL.forEach((row, j) => [...row].forEach((ch, i) => { const x = cx - 2 + i, y = cy - 3 + j; if (ch === "o") K.put(g, x, y, "o" + (j === 0 || i === 0 ? "4" : j > 2 ? "2" : "3")); if (ch === "X") K.put(g, x, y, hot); if (ch === ".") K.put(g, x, y, "c1"); }));
    return g; } });
}

// ---- CURSED STAFF (Light Red) -- a staff of bone bound in black iron, an iron brazier on top where a
// cursed flame burns green, swaying.
{ const N = 26, [CX, CY] = headOf(N);
  const pal = { ...BONE, ...IRON, ...P4("G", "2A5A0A", "5AA81A", "9AF03A", "E8FFC0") };
  const SWAY = [0.6, -0.2, 0.9, -0.6];
  sprites.push({ path: "Content/Items/Weapons/Magic/CursedStaff", W: N, H: N, frames: 4, ticks: 6, palette: pal, dark: "0A080C", glow: ["G3", "G4"], draw: (f) => {
    const g = K.grid(N, N), bx = CX - 0.6, by = CY + 0.8;
    shaft(g, N, 1, 2 * CX - 7, "o", { bands: [[1, 3, "i"], [9, 10, "i"], [17, 18, "i"]] });
    around(g, bx, by, 4, (u, v, dx, dy) => (dy >= -0.6 && dy <= 1.8 && Math.abs(dx) <= 3.2 - dy * 0.6 ? "i" + (dy < 0 ? "4" : dx < 0 ? "3" : "2") : ""));   // the brazier's bowl
    for (const s of [-1, 1]) K.put(g, bx + s * 3.6, by - 1.2, "i3");                       // its lip's spikes
    for (let r = 0; r <= 6; r++) {                                                         // the flame, rising
      const y = by - 1 - r, half = 2.6 * (1 - r / 6.5), sway = SWAY[f] * r / 3;
      for (let x = Math.floor(bx - half + sway); x <= bx + half + sway; x++) K.put(g, x, y, r > 4 || Math.abs(x + 0.5 - bx - sway) < half * 0.4 ? "G4" : "G3");
    }
    return g; } });
}

// ---- GRIMOIRE OF SIN (Light Red) -- crimson boards under gold corners, a gold seal round a red gem, and
// a chain hanging off its clasp that swings.
{ const W = 17, H = 17, cx = 7, cy = 7;
  const pal = { ...P4("c", "3A0812", "6A1020", "A02030", "D8505A"), ...PAGES, ...GOLD, ...IRON, R: "FF3050", S: "FFB0C0" };
  const SWING = [-1, 0, 1, 0];
  sprites.push({ path: "Content/Items/Weapons/Magic/GrimoireOfSin", W, H, frames: 4, ticks: 9, palette: pal, dark: "10020A", glow: ["R", "S"], draw: (f) => {
    const T = tome(W, H, cx, cy, 7, 6, { corner: "g" }), g = T.g;
    ring(g, cx + 0.5, cy + 0.5, 1.8, 2.7, (ang) => "g" + (Math.cos(ang + 2.36) > 0.3 ? "4" : "2"));
    K.put(g, cx, cy, "S"); K.put(g, cx + 1, cy, "R"); K.put(g, cx, cy + 1, "R"); K.put(g, cx + 1, cy + 1, "R");
    K.put(g, cx + 6, cy, "g4"); K.put(g, cx + 7, cy, "g3");                                // the clasp
    for (let j = 1; j <= 6; j++) K.put(g, cx + 8 + Math.round(SWING[f] * j / 6), cy + j, j % 2 ? "i3" : "i4");   // the chain
    return g; } });
}

// ---- TOME OF THE ABYSS (Lime) -- boards of the deep's blue-black under silver corners, torn down the
// middle: the rift opens, throws its shards out across the cover, and closes.
{ const W = 16, H = 17, cx = 7, cy = 7;
  const pal = { ...P4("c", "060A1A", "101A34", "1E2C50", "34487A"), ...PAGES, ...SILVER, R: "8A5CFF", Q: "D8FFFF" };
  const OPEN = [0, 1, 2, 1], SHARDS = [[], [], [[-3, -2], [3, 1], [-2, 3]], [[-4, -3], [4, 2]]];
  sprites.push({ path: "Content/Items/Weapons/Magic/TomeOfTheAbyss", W, H, frames: 4, ticks: 8, palette: pal, dark: "02040A", glow: ["R", "Q"], draw: (f) => {
    const T = tome(W, H, cx, cy, 7, 6, { corner: "s" }), g = T.g;
    for (let y = -4; y <= 4; y++) {                                                        // the rift: a jagged tear, wide in the middle
      const w = Math.round(OPEN[f] * (1 - Math.abs(y) / 5)), jag = K.mod(y, 2) ? 0 : 1;
      for (let x = -w; x <= w; x++) K.put(g, cx + x + jag - 1 + (y < 0 ? 1 : 0), cy + y, Math.abs(x) < w || w === 0 ? (w > 0 ? "Q" : "R") : "R");
    }
    for (const [x, y] of SHARDS[f]) K.put(g, cx + x, cy + y, "Q");
    return g; } });
}

// ---- DOOM ORB (Yellow) -- a black iron staff grown thorns, three talons closing round a blood-dark orb:
// an eye in it, slit-pupilled, that looks round.
{ const N = 28, [CX, CY] = headOf(N);
  const pal = { ...IRON, ...P4("x", "2A0408", "6A0E1A", "A82A34", "F0707A"), Y: "FFD040", Z: "FFF4B0", k: "0A0204" };
  const LOOK = [[-1, 0], [0, -1], [1, 0], [0, 1]];
  sprites.push({ path: "Content/Items/Weapons/Magic/DoomOrb", W: N, H: N, frames: 4, ticks: 9, palette: pal, dark: "060406", glow: ["Y", "Z"], draw: (f) => {
    const g = K.grid(N, N), ox = CX + 0.5, oy = CY - 0.5;
    shaft(g, N, 1, 2 * CX - 9, "i", { bands: [[2 * CX - 11, 2 * CX - 9, "x"]] });
    for (let a = 8; a < 2 * CX - 12; a += 8) { const [x, y] = K.xyOf(N, a, -2); K.put(g, x, y, "i4"); K.put(g, x - 1, y, "i3"); const [x2, y2] = K.xyOf(N, a + 4, 2); K.put(g, x2, y2, "i2"); }   // thorns, a pair each side
    for (const t of [-1, 0, 1]) {                                                          // the talons
      const base = 2.36 + t * 0.9;
      for (let i = 0; i < 6; i++) { const a = base + (t === 0 ? 0 : -t * i * 0.22), r = 4.6 - Math.abs(i - 1) * 0.2 + (i > 3 ? -0.4 : 0); K.put(g, ox + Math.cos(a) * r, oy + Math.sin(a) * r, "i" + (i > 3 ? "4" : "3")); }
    }
    ball(g, ox, oy, 3.4, "x");
    const [lx, ly] = LOOK[f];
    for (const [x, y, k] of [[0, -1, "Z"], [-1, 0, "Y"], [0, 0, "k"], [1, 0, "Y"], [0, 1, "Y"], [-1, -1, "Y"]]) K.put(g, ox + lx + x - 0.5, oy + ly + y - 0.5, k);   // the iris round its pupil
    return g; } });
}

// ---- BOOK OF COLLAPSE (Yellow) -- grey-violet boards under dark iron corners; rings close in across the
// cover, one after another, and flash where they meet.
{ const W = 16, H = 17, cx = 7, cy = 7;
  const pal = { ...P4("c", "1E1A2A", "383250", "56507A", "8078A8"), ...PAGES, ...IRON, U: "B080FF", V: "6A40C0", Q: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/BookOfCollapse", W, H, frames: 4, ticks: 7, palette: pal, dark: "08060E", glow: ["U", "V", "Q"], draw: (f) => {
    const T = tome(W, H, cx, cy, 7, 6, { corner: "i" }), g = T.g;
    for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) {
      const c = T.cover(x, y); if (!c || c.e < 2) continue;
      const r = Math.abs(x - cx) + Math.abs(y - cy);                                        // diamonds, the cover's own shape
      if (r === 0) { K.put(g, x, y, f === 3 ? "Q" : "U"); continue; }
      if (r === 5 - f || r === 9 - f) K.put(g, x, y, r === 5 - f ? "U" : "V");
    }
    if (f === 3) for (const [x, y] of [[-1, 0], [1, 0], [0, -1], [0, 1]]) K.put(g, cx + x, cy + y, "U");
    return g; } });
}

// ---- SCEPTER OF THE END (Red) -- a black-lacquer scepter banded in gold bearing an hourglass of gold and
// glass; crimson sand runs from the upper bulb to the lower.
{ const N = 30, [CX, CY] = headOf(N);
  const pal = { ...P4("k", "0E0A10", "1E1820", "32283A", "4E4258"), ...GOLD, ...P4("q", "4A5A6A", "8AA0B4", "C0D4E4", "F0F8FF"), R: "E02040", S: "FF8090" };
  const TOP = [3, 2, 1, 0], BOT = [0, 1, 2, 3];
  sprites.push({ path: "Content/Items/Weapons/Magic/ScepterOfTheEnd", W: N, H: N, frames: 4, ticks: 9, palette: pal, dark: "08060A", glow: ["R", "S"], draw: (f) => {
    const g = K.grid(N, N), hx = Math.round(CX), hy = Math.round(CY);
    shaft(g, N, 1, 2 * CX - 8, "k", { bands: [[1, 3, "g"], [12, 13, "g"], [22, 23, "g"]] });
    for (let y = -4; y <= 4; y++) {                                                        // the glass: two bulbs, a neck
      const half = y === 0 ? 0 : Math.min(2, Math.abs(y) - (Math.abs(y) === 4 ? 1 : 0));
      for (let x = -half; x <= half; x++) {
        let k = "q" + (x < 0 ? "4" : x === 0 ? "3" : "2");
        if (y < 0 && -y <= TOP[f] && Math.abs(y) < 4) k = x === -half ? "S" : "R";          // the sand above, sinking
        if (y > 0 && 4 - y < BOT[f] && y < 4) k = x === -half ? "S" : "R";                 // and below, rising
        K.put(g, hx + x, hy + y, k);
      }
    }
    if (f < 3) for (let y = 0; y <= 2; y++) K.put(g, hx, hy + y, "S");                     // the falling stream
    for (const y of [-5, 5]) for (let x = -3; x <= 3; x++) K.put(g, hx + x, hy + y, "g" + (y < 0 ? (x < 0 ? "4" : "3") : x < 0 ? "2" : "1"));   // the gold plates
    for (const x of [-3, 3]) for (let y = -4; y <= 4; y++) K.put(g, hx + x, hy + y, "g" + (x < 0 ? "3" : "1"));   // the posts
    return g; } });
}

// ---- NECRONOMICON OF ETERNIA (Purple) -- a book bound in pale skin, stitched with a face; a specter
// rises off its pages and its eyes kindle.
{ const W = 17, H = 20, cx = 8, cy = 10;
  const pal = { ...P4("c", "4A3A30", "7A6450", "A8907A", "D0BCA4"), ...PAGES, ...IRON, t: "2A1E18", e: "1A1010", G: "7AFFB0", Q: "D8FFF0" };
  const GHOST = [[[0, -9]], [[0, -9], [0, -10], [-1, -9]], [[0, -9], [0, -10], [-1, -10], [1, -10], [0, -11], [-1, -9], [1, -8]], [[0, -10], [1, -11]]];
  sprites.push({ path: "Content/Items/Weapons/Magic/NecronomiconOfEternia", W, H, frames: 4, ticks: 8, palette: pal, dark: "0A0606", glow: ["G", "Q"], draw: (f) => {
    const T = tome(W, H, cx, cy, 8, 7, { corner: "i" }), g = T.g, lit = f >= 2;
    for (const x of [-2, 2]) { K.put(g, cx + x, cy - 1, lit ? "G" : "e"); K.put(g, cx + x, cy - 2, "t"); }   // the eyes, the stitched brows
    for (let x = -2; x <= 2; x++) K.put(g, cx + x, cy + 2, K.mod(x, 2) ? "t" : "c1");                    // the stitched mouth
    K.put(g, cx, cy, "c1");
    for (const [x, y] of GHOST[f]) K.put(g, cx + x, cy + y + 1, y === GHOST[f][GHOST[f].length - 1][1] || f === 2 ? "Q" : "G");
    return g; } });
}

module.exports = { name: "CurseArsenal", sprites };
