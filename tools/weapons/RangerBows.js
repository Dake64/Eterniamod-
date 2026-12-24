// THE BOWS AND CROSSBOWS redrawn (D-069, 2026-12-17): the Ranger's and the Archer's bows, the Archer's
// promotion Longbow, the Virtuoso's Resonant Crossbow and the Nullsteel Repeater -- each its own object
// (shape, material, what hangs on it) with the life WeaponAnimationSystem names. Bows stand upright,
// string left (tools/weapon-ranged.js); crossbows lie level, prod at the front. Each sprite's `held`
// is where the hand holds it and where the arrow leaves it, in art pixels (its C# doubles them).
"use strict";
const K = require("../weapon-kit.js");
const { P4, bow, slab, wedge, grip, guard } = require("../weapon-ranged.js");

const STRING = { t: "E8E0D0", T: "FFFFFF" };
const sprites = [];
const held = (o) => { const cy = Math.round((o.top + o.bot) / 2); return { grip: [Math.round(o.xs + o.depth + o.w0 / 2), cy], muzzle: [Math.round(o.xs + o.depth + o.w0 + 1), cy] }; };
const free = (g, x, y) => !K.get(g, Math.floor(x), Math.floor(y));
const putFree = (g, x, y, k) => { if (free(g, x, y)) K.put(g, x, y, k); };
const disc = (g, cx, cy, r, fn) => { for (let y = Math.floor(cy - r); y <= Math.ceil(cy + r); y++) for (let x = Math.floor(cx - r); x <= Math.ceil(cx + r); x++) { const dx = x + 0.5 - cx, dy = y + 0.5 - cy, d = Math.hypot(dx, dy); if (d <= r) { const k = fn(dx, dy, d); if (k) K.put(g, x, y, k); } } };

// ---- TRAINING BOW -- plain ash, a red cloth grip; a red ribbon at the nocking point flutters.
{ const W = 12, H = 22, o = { top: 1, bot: 20, xs: 3, depth: 4, w0: 3, w1: 2, mat: "w", grip: { mat: "r", half: 2, stripe: true } };
  const pal = { ...P4("w", "6A4A2C", "9A7048", "C49A6A", "E8C898"), ...P4("r", "5A1010", "8E2020", "C03A30", "E06A58"), ...STRING };
  const TAIL = [[[-1, 0], [-2, 1]], [[-1, 1], [-2, 2]], [[-1, 1], [-2, 1]], [[-1, 0], [-2, 0]]];
  sprites.push({ path: "Content/Items/Weapons/Ranger/TrainingBow", W, H, frames: 4, ticks: 10, palette: pal, dark: "140A06", bare: ["t"], held: held(o), draw: (f) => {
    const g = K.grid(W, H), B = bow(g, o); B.string();
    const y = Math.round(B.cy) - 3; K.put(g, B.sx, y, "r4");
    for (const [dx, dy] of TAIL[f]) K.put(g, B.sx + dx, y + dy, "r3");
    return g; } });
}

// ---- HUNTER'S BRANCH -- a bow cut from a living branch: knotted bark, a twig still in leaf off the upper
// limb, another off the lower; the leaves flutter.
{ const W = 13, H = 22, o = { top: 1, bot: 20, xs: 2, depth: 4, w0: 3, w1: 2, p: 1.6, mat: "w", grip: { mat: "k", half: 2, stripe: true }, tone: (x, y, i, n) => (K.mod(y * 7, 11) === 3 && i === n - 1 ? "w1" : "") };
  const pal = { ...P4("w", "3A2414", "5E3C22", "82583A", "A87A52"), ...P4("k", "2A1A10", "4A2E1C", "6A4630", "8A6044"), ...P4("l", "1E4A14", "347A22", "52A834", "86D45A"), ...STRING };
  sprites.push({ path: "Content/Items/Weapons/Ranger/HuntersBranch", W, H, frames: 4, ticks: 9, palette: pal, dark: "100A06", bare: ["t"], held: held(o), draw: (f) => {
    const g = K.grid(W, H), B = bow(g, o); B.string();
    const s = f % 2;
    { const [x, y] = B.back(-0.5); K.put(g, x, y, "w2"); K.put(g, x + 1, y - 1, "w2"); K.put(g, x + 2, y - 2 + s, "l3"); K.put(g, x + 2, y - 1 + s, "l2"); K.put(g, x + 1, y - 2, "l4"); K.put(g, x + 3, y - 2 + s, "l2"); }
    { const [x, y] = B.back(0.55); K.put(g, x, y, "w2"); K.put(g, x + 1, y + 1, "l3"); K.put(g, x + 1 + s, y + 2, "l2"); }
    return g; } });
}

// ---- WOODLAND LONGBOW -- a long pale birch bow, green leather at its grip and its tips; a firefly
// circles it.
{ const W = 12, H = 24, o = { top: 1, bot: 22, xs: 2, depth: 3, w0: 3, w1: 1.6, p: 2.6, mat: "w", grip: { mat: "g", half: 2, stripe: true } };
  const pal = { ...P4("w", "7A6A50", "A89878", "D4C4A0", "F4ECD4"), ...P4("g", "1A3A1A", "2E5A2A", "4A8040", "6AA858"), ...STRING, F: "F0FF90", E: "A8E050" };
  const FLY = [[9, 5], [10, 11], [9, 17], [7, 11]];
  sprites.push({ path: "Content/Items/Weapons/Ranger/WoodlandLongbow", W, H, frames: 4, ticks: 10, palette: pal, dark: "100E08", glow: ["F", "E"], bare: ["t"], held: held(o), draw: (f) => {
    const g = K.grid(W, H), B = bow(g, o); B.string();
    for (const y of B.tipY) { const s = B.span[y]; for (let x = s[0]; x <= s[1]; x++) K.put(g, x, y, "g3"); }   // leather at the tips
    const [x, y] = FLY[f]; putFree(g, x, y, "F"); putFree(g, x - 1, y, "E"); putFree(g, x, y + 1, "E");
    return g; } });
}

// ---- FALCON BOW -- a recurve in warm brown, falcon feathers hanging off its grip; three pips on the
// upper limb count to the third shot, then flash.
{ const W = 15, H = 22, o = { top: 1, bot: 20, xs: 2, depth: 6.5, w0: 3, w1: 2, curl: 3, ca: 0.62, mat: "w", grip: { mat: "k", half: 2, stripe: true } };
  const pal = { ...P4("w", "4A2A14", "7A4A24", "A8723C", "D4A060"), ...P4("k", "1E120A", "3A2414", "56381E", "74502E"), ...P4("e", "5A5A5A", "A0A0A0", "D8D8D8", "FFFFFF"), x: "1A1614", ...STRING, Y: "FFD860", Z: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/FalconBow", W, H, frames: 4, ticks: 8, palette: pal, dark: "120A06", glow: ["Y", "Z"], bare: ["t"], held: held(o), draw: (f) => {
    const g = K.grid(W, H), B = bow(g, o); B.string();
    const lit = [1, 2, 3, 3][f];
    [-0.3, -0.5, -0.7].forEach((t, i) => { const [x, y] = B.mid(t); K.put(g, x, y, f === 3 ? "Z" : i < lit ? "Y" : "w1"); });
    const [bx, by] = B.back(0.25);
    for (const [dx, dy, k] of [[0, 0, "k3"], [0, 1, "e4"], [0, 2, "e3"], [1, 3, "e3"], [1, 4, "x"], [1, 1, "e3"], [2, 2, "e4"], [2, 3, "e2"], [3, 4, "x"]]) putFree(g, bx + dx, by + dy, k);
    return g; } });
}

// ---- WIND WHISPER -- a silver-blue recurve whose tips curl like gusts; the wind streams past it.
{ const W = 14, H = 22, o = { top: 1, bot: 20, xs: 2, depth: 6, w0: 3, w1: 2, curl: 3, ca: 0.58, mat: "s", grip: { mat: "b", half: 2, stripe: true } };
  const pal = { ...P4("s", "3A4A6A", "6A80A8", "A0B8D8", "DCEAFF"), ...P4("b", "1A2A4A", "2A4070", "40609A", "6080C0"), ...STRING, Q: "F0FCFF", q: "90D0EC" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/WindWhisper", W, H, frames: 4, ticks: 7, palette: pal, dark: "0A0E18", glow: ["Q", "q"], bare: ["t"], held: held(o), draw: (f) => {
    const g = K.grid(W, H), B = bow(g, o); B.string();
    [[3, 0], [10, 5], [16, 2]].forEach(([y, off]) => { const head = W - 1 - K.mod(f * 4 + off * 3, W + 3); for (let i = 0; i < 3; i++) putFree(g, head + i, y, i === 0 ? "Q" : "q"); });
    return g; } });
}

// ---- JUNGLE STINGER -- jungle green banded black and gold like a hornet, a sting at each tip; a hornet
// buzzes round it.
{ const W = 13, H = 22, o = { top: 2, bot: 19, xs: 2, depth: 4.5, w0: 3, w1: 2, p: 1.5, mat: "j", grip: { mat: "k", half: 2, stripe: true },
    tone: (x, y, i, n, t) => (Math.abs(t) > 0.4 && K.mod(y, 3) === 0 ? (i === 0 ? "y4" : i === n - 1 ? "y2" : "y3") : Math.abs(t) > 0.4 && K.mod(y, 3) === 1 && i === n - 1 ? "k1" : "") };
  const pal = { ...P4("j", "1E3A12", "3A6A22", "5E9A34", "8ACC52"), ...P4("y", "6A5410", "B0901C", "E8C430", "FFE878"), ...P4("k", "141008", "282014", "3E3220", "54462E"), h: "DCEEFF", ...STRING };
  const BUZZ = [[10, 4], [11, 9], [10, 15], [8, 6]];
  sprites.push({ path: "Content/Items/Weapons/Ranger/JungleStinger", W, H, frames: 4, ticks: 8, palette: pal, dark: "0C0A04", bare: ["t", "h"], held: held(o), draw: (f) => {
    const g = K.grid(W, H), B = bow(g, o); B.string();
    { const x = Math.round(B.xc(-1)); K.put(g, x, B.tipY[0] - 1, "y4"); K.put(g, x, B.tipY[0] - 2, "k1"); }
    { const x = Math.round(B.xc(1)); K.put(g, x, B.tipY[1] + 1, "y3"); K.put(g, x, B.tipY[1] + 2, "k1"); }
    const [x, y] = BUZZ[f]; putFree(g, x, y, "y3"); putFree(g, x + 1, y, "k2"); putFree(g, x + (f % 2), y - 1, "h");
    return g; } });
}

// ---- CORRUPT HUNTER -- ebonwood, thorns along its back; a worm lives in the grip and peeks out.
{ const W = 13, H = 22, o = { top: 1, bot: 20, xs: 2, depth: 4.5, w0: 3, w1: 2, p: 1.25, mat: "p", grip: { mat: "k", half: 2, stripe: true } };
  const pal = { ...P4("p", "2A1A3A", "4A305E", "6E4E86", "9878B0"), ...P4("k", "1A1020", "2A1A30", "3E2A46", "524060"), ...P4("v", "4A3A50", "7A6A84", "A898B0", "D0C4D8"), G: "B8FF60", ...STRING };
  const PEEK = [0, 1, 2, 1];
  sprites.push({ path: "Content/Items/Weapons/Ranger/CorruptHunter", W, H, frames: 4, ticks: 9, palette: pal, dark: "0A060E", glow: ["G"], bare: ["t"], held: held(o), draw: (f) => {
    const g = K.grid(W, H), B = bow(g, o); B.string();
    for (const t of [-0.8, -0.55, -0.3, 0.3, 0.55, 0.8]) { const [x, y] = B.back(t); K.put(g, x, y, "p3"); K.put(g, x + 1, y + (t < 0 ? -1 : 1), "p4"); }   // thorns, raking back
    const [bx] = B.back(0), cy = Math.round(B.cy), n = PEEK[f];
    K.put(g, bx + 1, cy, "k1");                                                              // the hole in the grip
    for (let i = 1; i <= n; i++) K.put(g, bx + 1 + i, cy, i === n ? "v4" : "v3");
    if (n) { K.put(g, bx + 1 + n, cy - 1, "G"); K.put(g, bx + 1 + n, cy + 1, "v1"); }       // its eye, its jaw
    return g; } });
}

// ---- CRIMSON HUNTER -- limbs of crimson flesh threaded with veins, a heart in the grip that beats.
{ const W = 14, H = 22, o = { top: 1, bot: 20, xs: 2, depth: 3.5, w0: 3, w1: 2, p: 2.6, mat: "c", grip: { mat: "c", half: 2 }, tone: (x, y, i, n) => (i === 1 && K.mod(y, 4) === 1 ? "c1" : "") };
  const pal = { ...P4("c", "4A0A10", "7A1820", "A8303A", "D86068"), ...P4("h", "A01830", "E02848", "FF5068", "FFA0B0"), H: "FFE0E8", ...STRING };
  const SMALL = ["h.h", "hhh", ".h."], BIG = ["hh.hh", "hhhhh", ".hhh.", "..h.."];
  sprites.push({ path: "Content/Items/Weapons/Ranger/CrimsonHunter", W, H, frames: 4, ticks: 8, palette: pal, dark: "100406", glow: ["H"], bare: ["t"], held: held(o), draw: (f) => {
    const g = K.grid(W, H), B = bow(g, o); B.string();
    const bx = B.back(0)[0] + 1, cy = Math.round(B.cy), HT = f === 1 ? BIG : SMALL;
    HT.forEach((row, j) => [...row].forEach((c, i) => { if (c === "h") K.put(g, bx + i, cy - 1 + j, j === 0 ? "h3" : j === HT.length - 1 ? "h1" : "h2"); }));
    K.put(g, bx, cy - 1, "H");
    return g; } });
}

// ---- MOLTEN LONGBOW -- obsidian limbs split by a crack of lava that runs down them; sparks rise.
{ const W = 12, H = 24, o = { top: 1, bot: 22, xs: 2, depth: 3.5, w0: 3, w1: 2, mat: "o", grip: { mat: "o", half: 2 } };
  const pal = { ...P4("o", "140E14", "2A2028", "443440", "5E4C58"), L: "FFB040", M: "D05010", S: "FFE080", ...STRING };
  sprites.push({ path: "Content/Items/Weapons/Ranger/MoltenLongbow", W, H, frames: 4, ticks: 7, palette: pal, dark: "080406", glow: ["L", "M", "S"], bare: ["t"], held: held(o), draw: (f) => {
    const g = K.grid(W, H);
    o.tone = (x, y, i, n) => (i === 1 && n >= 3 ? (K.mod(y - f * 2, 6) < 2 ? "L" : "M") : "");
    const B = bow(g, o); B.string();
    for (const [t, dx] of [[-0.3, 1], [0.4, 2]]) { const [x, y] = B.back(t); putFree(g, x + dx, y - K.mod(f * 2, 6), "S"); }
    return g; } });
}

// ---- REVENITE LONGBOW -- revenite steel in bronze bands, five soul-stones set down it: they wake from
// the grip out, then blaze.
{ const W = 12, H = 24, o = { top: 1, bot: 22, xs: 2, depth: 3.5, w0: 3, w1: 2, mat: "s", grip: { mat: "k", half: 2, stripe: true } };
  const pal = { ...P4("s", "26342F", "445A54", "6E8C84", "A6C4BA"), ...P4("b", "4E442E", "8A7A5A", "BCA87C", "E8D8A8"), ...P4("k", "1E181C", "3A3036", "5A4E54", "7A6E74"), o: "1E5A3E", O: "40D890", Q: "B0FFD8", ...STRING };
  sprites.push({ path: "Content/Items/Weapons/Ranger/ReveniteLongbow", W, H, frames: 4, ticks: 9, palette: pal, dark: "0A0E0C", glow: ["O", "Q"], bare: ["t"], held: held(o), draw: (f) => {
    const g = K.grid(W, H), cyy = (o.top + o.bot) / 2, hh = (o.bot - o.top) / 2;
    o.tone = (x, y, i, n) => { const a = Math.abs(y - cyy) / hh; return Math.abs(a - 0.36) < 0.05 || Math.abs(a - 0.72) < 0.05 ? "b" + (i === 0 ? "4" : i === n - 1 ? "2" : "3") : ""; };
    const B = bow(g, o); B.string();
    [[0], [-0.36, 0.36], [-0.72, 0.72]].forEach((ts, ring) => ts.forEach((t) => { const [x, y] = ring === 0 ? [B.back(0)[0] + 1, Math.round(B.cy)] : B.back(t); const k = f === 3 ? "Q" : ring <= f ? "O" : "o"; K.put(g, x, y, k); K.put(g, x, y + 1, k); if (ring === 0) { K.put(g, x + 1, y, k); K.put(g, x + 1, y + 1, k); } }));
    return g; } });
}

// ---- MYTHRIL PRECISION BOW -- a compound bow: a long dark riser, short mythril limbs, a cam at each
// tip, a stabilizer and a sight; the cams turn, the sight pin brightens.
{ const W = 15, H = 26, o = { top: 3, bot: 22, xs: 3, depth: 2.5, w0: 4, w1: 3, mat: "m", grip: { mat: "k", half: 5 } };
  const pal = { ...P4("m", "1E4A44", "3A7A70", "5EAA9C", "9AD8CC"), ...P4("k", "141820", "262C38", "3C4454", "566074"), ...P4("c", "3A4048", "6A7480", "A0AAB6", "D8E0EA"), x: "0A0C10", G: "80FF90", H: "E0FFE0", ...STRING };
  const PIN = ["m4", "G", "H", "G"];
  sprites.push({ path: "Content/Items/Weapons/Ranger/MythrilPrecisionBow", W, H, frames: 4, ticks: 8, palette: pal, dark: "080C0E", glow: ["G", "H"], bare: ["t"], held: held(o), draw: (f) => {
    const g = K.grid(W, H), B = bow(g, o);
    for (let y = B.tipY[0] - 1; y <= B.tipY[1] + 1; y++) K.put(g, B.sx, y, "t");
    const RING = [[0, -1], [1, -1], [1, 0], [1, 1], [0, 1], [-1, 1], [-1, 0], [-1, -1]];
    for (const cy of [B.tipY[0] - 1, B.tipY[1] + 1]) { const cx = B.sx + 1; RING.forEach(([dx, dy], i) => K.put(g, cx + dx, cy + dy, i === K.mod(f * 2, 8) ? "x" : dy < 0 || dx < 0 ? "c3" : "c1")); K.put(g, cx, cy, "c4"); }   // the cams
    const [bx] = B.back(0), cy = Math.round(B.cy);
    for (let i = 1; i <= 3; i++) K.put(g, bx + i, cy - 3, "k3"); K.put(g, bx + 3, cy - 4, PIN[f]);   // the sight
    for (let i = 1; i <= 4; i++) K.put(g, bx + i, cy + 3, i === 4 ? "m4" : "k2");             // the stabilizer
    return g; } });
}

// ---- FROSTPIERCER -- limbs of clear ice, faceted; an icicle grows under the top tip, and breaks.
{ const W = 14, H = 26, o = { top: 2, bot: 23, xs: 2, depth: 5, w0: 3, w1: 2, p: 1.35, mat: "i", grip: { mat: "s", half: 2 }, tone: (x, y, i) => (i === 1 && K.mod(y, 3) === 0 ? "i4" : "") };
  const pal = { ...P4("i", "2A4A7A", "4A7AB0", "8AB8E8", "D8F0FF"), ...P4("s", "3A4458", "7A869C", "B8C4D4", "F0F4FF"), Z: "F0FCFF", ...STRING };
  sprites.push({ path: "Content/Items/Weapons/Ranger/Frostpiercer", W, H, frames: 4, ticks: 8, palette: pal, dark: "0A1020", glow: ["Z"], bare: ["t"], held: held(o), draw: (f) => {
    const g = K.grid(W, H), B = bow(g, o); B.string();
    const [x, y] = B.back(-0.8);
    if (f < 3) { for (let i = 0; i <= f + 1; i++) { K.put(g, x, y + i, i === f + 1 ? "Z" : "i3"); if (i <= f - 1) K.put(g, x + 1, y + i, "i2"); } }
    else { K.put(g, x, y, "i3"); K.put(g, x + 1, y + 3, "i4"); K.put(g, x, y + 5, "Z"); }       // it breaks and falls
    for (const t of [-0.4, 0.15, 0.5]) { const [sx, sy] = B.back(t); K.put(g, sx, sy, "i4"); K.put(g, sx + 1, sy - 1, "i3"); K.put(g, sx, sy - 1, "i3"); }   // ice shards on its back
    const [gx, gy] = B.mid(0.6); K.put(g, gx, gy, f === 1 ? "Z" : "i4");                        // a glint
    return g; } });
}

// ---- CHLOROPHYTE SNIPER BOW -- a long chlorophyte bow with a seed pod at its grip; a tendril uncurls
// from the pod.
{ const W = 15, H = 28, o = { top: 1, bot: 26, xs: 2, depth: 5, w0: 3, w1: 2, mat: "c", grip: { mat: "k", half: 2, stripe: true } };
  const pal = { ...P4("c", "1A4A10", "2E7A1E", "4EAA30", "86DA5A"), ...P4("k", "1A2A10", "2A4018", "3E5A24", "567834"), ...P4("p", "3A5A10", "5E8A1A", "8AB82A", "C0E050"), G: "E0FF70", ...STRING };
  const TEND = [[[0, -1]], [[0, -1], [1, -2]], [[0, -1], [1, -2], [2, -2], [3, -3]], [[0, -1], [1, -2], [2, -2], [3, -3], [3, -4], [2, -5]]];
  sprites.push({ path: "Content/Items/Weapons/Ranger/ChlorophyteSniperBow", W, H, frames: 4, ticks: 9, palette: pal, dark: "081008", glow: ["G"], bare: ["t"], held: held(o), draw: (f) => {
    const g = K.grid(W, H), B = bow(g, o); B.string();
    const px = B.back(0)[0] + 2, py = Math.round(B.cy);
    for (let y = -2; y <= 2; y++) for (let x = -1; x <= 1; x++) if (Math.abs(x) + Math.abs(y) < 3) K.put(g, px + x, py + y, "p" + (y < 0 && x <= 0 ? "4" : x < 1 ? "3" : "1"));   // the pod
    K.put(g, px, py, "G"); K.put(g, px, py + 1, "G");                                          // its seeds, lit
    TEND[f].forEach(([dx, dy], i, a) => K.put(g, px + dx, py - 2 + dy, i === a.length - 1 ? "c4" : "c3"));
    return g; } });
}

// ---- ECLIPSE RECURVE -- black limbs edged in gold, a sun at the grip; the moon crosses it.
{ const W = 18, H = 28, o = { top: 1, bot: 26, xs: 2, depth: 6.5, w0: 3, w1: 2, curl: 3.5, ca: 0.6, mat: "k", grip: { mat: "k", half: 2, stripe: true }, tone: (x, y, i, n, t) => (i === 0 && Math.abs(t) > 0.15 ? "o" + (t < 0 ? "4" : "3") : "") };
  const pal = { ...P4("k", "0E0A0A", "1E1818", "34282A", "4E3E3E"), ...P4("o", "6A3A08", "A86010", "E09A28", "FFC860"), Y: "FFB030", Z: "FFF0A0", m: "060406", ...STRING };
  const MOON = [-2.6, -1.3, 0, 1.3];
  sprites.push({ path: "Content/Items/Weapons/Ranger/EclipseRecurve", W, H, frames: 4, ticks: 9, palette: pal, dark: "060404", glow: ["Y", "Z"], bare: ["t"], held: held(o), draw: (f) => {
    const g = K.grid(W, H), B = bow(g, o); B.string();
    const sx = B.back(0)[0] + 3.5, sy = B.cy + 0.5;
    disc(g, sx, sy, 2.6, (dx, dy, d) => (d < 1.2 ? "Z" : "Y"));
    disc(g, sx + MOON[f], sy, 2.1, () => "m");                                                // the moon passes
    return g; } });
}

// ---- TEMPLE JUDGEMENT -- blocky lihzahrd stone, notched; its glyphs light one after another.
{ const W = 15, H = 28, o = { top: 1, bot: 26, xs: 2, depth: 4, w0: 4, w1: 3, p: 3.2, mat: "z", grip: { mat: "x", half: 2 }, tone: (x, y, i, n) => (K.mod(y, 4) === 0 && i === n - 1 ? "z1" : "") };
  const pal = { ...P4("z", "4A2410", "7A3E1A", "A85E28", "D08A44"), ...P4("x", "2A1A10", "3E2818", "583A22", "70502E"), G: "FFD040", h: "C08020", ...STRING };
  sprites.push({ path: "Content/Items/Weapons/Ranger/TempleJudgement", W, H, frames: 4, ticks: 8, palette: pal, dark: "0E0804", glow: ["G", "h"], bare: ["t"], held: held(o), draw: (f) => {
    const g = K.grid(W, H), B = bow(g, o); B.string();
    [-0.7, -0.35, 0.35, 0.7].forEach((t, i) => { const [x, y] = B.mid(t); for (const [dx, dy] of [[0, 0], [1, 0], [0, 1], [1, 1]]) K.put(g, x + dx, y + dy, i === f ? (dx === dy ? "G" : "h") : dx === dy ? "z1" : "z2"); });
    const [bx] = B.back(0), cy = Math.round(B.cy);
    for (const [dx, dy] of [[1, -1], [2, 0], [1, 1], [0, 0]]) K.put(g, bx + 1 + dx, cy + dy, "x3"); K.put(g, bx + 2, cy, "h");   // the sun glyph on the grip
    return g; } });
}

// ---- DRAGONBONE BOW -- a dragon's spine for limbs, spurred, its skull at the grip: the eye glows, and
// mist curls from its jaws.
{ const W = 17, H = 30, o = { top: 1, bot: 28, xs: 2, depth: 5, w0: 3, w1: 2, mat: "b", grip: { mat: "k", half: 2, stripe: true }, tone: (x, y, i, n) => (K.mod(y, 3) === 0 ? (i === n - 1 ? "b1" : "b2") : "") };
  const pal = { ...P4("b", "6A6250", "A89E84", "D4CCB2", "F4F0E0"), ...P4("k", "2A1E16", "44322A", "604A3C", "7C6452"), x: "1A1410", R: "FF6020", Q: "FFD080", M: "D0F0E8", N: "88B0A8", ...STRING };
  const SKULL = [".bbb..", "bbxbbb", "bbbbbbb", ".b.b.b."];
  const MIST = [[], [[3, 4]], [[3, 4], [4, 5]], [[4, 5], [5, 6]]], EYE = ["x", "R", "Q", "R"];
  sprites.push({ path: "Content/Items/Weapons/Ranger/DragonboneBow", W, H, frames: 4, ticks: 8, palette: pal, dark: "0C0A08", glow: ["R", "Q", "M", "N"], bare: ["t"], held: held(o), draw: (f) => {
    const g = K.grid(W, H), B = bow(g, o); B.string();
    for (const t of [-0.75, -0.5, -0.25, 0.25, 0.5, 0.75]) { const [x, y] = B.back(t); K.put(g, x, y, "b3"); }   // the spurs
    const bx = B.back(0)[0] + 1, by = Math.round(B.cy) - 2;
    SKULL.forEach((row, j) => [...row].forEach((c, i) => { if (c === "b") K.put(g, bx + i, by + j, j === 0 ? "b4" : j === 3 ? "b2" : "b3"); else if (c === "x") K.put(g, bx + i, by + j, EYE[f]); }));
    MIST[f].forEach(([dx, dy], i) => putFree(g, bx + dx, by + 2 + dy, i ? "N" : "M"));
    return g; } });
}

// ---- CELESTIAL HORIZON -- lunar limbs set with the four fragments; each flares in turn.
{ const W = 17, H = 32, o = { top: 1, bot: 30, xs: 2, depth: 6.5, w0: 3, w1: 2, curl: 3, ca: 0.62, mat: "l", grip: { mat: "s", half: 2 } };
  const pal = { ...P4("l", "1E3A3A", "2E6A66", "4AA49A", "8AE0D0"), ...P4("s", "2A3040", "485268", "6E7A94", "A0AAC4"), A: "FF8A30", B: "30E8B8", C: "FF70D8", D: "70B8FF", a: "8A4418", b: "1A7A60", c: "8A3A78", d: "3A5E8A", Z: "FFFFFF", ...STRING };
  sprites.push({ path: "Content/Items/Weapons/Ranger/CelestialHorizon", W, H, frames: 4, ticks: 8, palette: pal, dark: "060A10", glow: ["A", "B", "C", "D", "Z"], bare: ["t"], held: held(o), draw: (f) => {
    const g = K.grid(W, H), B = bow(g, o); B.string();
    [-0.7, -0.3, 0.3, 0.7].forEach((t, i) => { const [bx, by] = B.back(t), on = i === f; for (const [dx, dy] of [[0, 0], [1, 0], [0, 1], [1, 1]]) K.put(g, bx + dx, by + dy, on ? (dx + dy === 0 ? "Z" : "ABCD"[i]) : dx + dy === 0 ? "ABCD"[i] : "abcd"[i]); if (on) putFree(g, bx + 2, by, "ABCD"[i]); });
    return g; } });
}

// ---- ETERNAL HORIZON -- white-gold limbs curling at the tips, a void held in the grip; a dawn climbs the
// limbs toward it.
{ const W = 19, H = 32, o = { top: 1, bot: 30, xs: 2, depth: 6.5, w0: 3, w1: 2, curl: 3.5, ca: 0.58, mat: "e", grip: { mat: "k", half: 2, stripe: true } };
  const pal = { ...P4("e", "7A6A40", "C4AC6A", "ECDCA0", "FFFAE8"), ...P4("k", "1A1424", "2C2238", "403450", "584A6C"), v: "04020A", V: "A050FF", D: "FFE070", d: "FF9A40", ...STRING };
  sprites.push({ path: "Content/Items/Weapons/Ranger/EternalHorizon", W, H, frames: 4, ticks: 9, palette: pal, dark: "08060C", glow: ["V", "D", "d"], bare: ["t"], held: held(o), draw: (f) => {
    const g = K.grid(W, H), B = bow(g, o); B.string();
    const a = 0.92 - f * 0.22;
    for (const s of [-1, 1]) { const [x, y] = B.mid(s * a); K.put(g, x, y, "D"); const [x2, y2] = B.mid(s * (a + 0.08)); K.put(g, x2, y2, "d"); }
    disc(g, B.back(0)[0] + 2.5, B.cy + 0.5, 2.4, (dx, dy, d) => (d > 1.5 ? "V" : "v"));     // the void
    return g; } });
}

// ---- LONGBOW (the Archer's promotion) -- a tall yew self bow, plain and true; its string hums.
{ const W = 11, H = 24, o = { top: 1, bot: 22, xs: 2, depth: 2.6, w0: 3, w1: 1.6, mat: "y", grip: { mat: "k", half: 2, stripe: true } };
  const pal = { ...P4("y", "3A1E10", "5E321C", "864A2A", "B06A40"), ...P4("k", "1E140C", "34241A", "4C3626", "644A36"), ...STRING };
  sprites.push({ path: "Content/Items/Weapons/Promotion/Longbow", W, H, frames: 4, ticks: 10, palette: pal, dark: "0E0806", glow: ["T"], bare: ["t", "T"], held: held(o), draw: (f) => {
    const g = K.grid(W, H), B = bow(g, o); B.string(f % 2 ? "T" : "t", f % 2);
    return g; } });
}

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
