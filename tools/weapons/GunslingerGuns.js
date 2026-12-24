// THE GUNSLINGER'S GUNS redrawn (D-069, 2026-12-17): the Gunslinger's firearms and the promotion
// Training Pistol -- each its own object (its silhouette, its material, the part that makes it itself)
// with the life WeaponAnimationSystem names. (The Chatterbox is the D-069 sample's: Chatterbox.js.)
// Guns lie level, barrel right (tools/weapon-ranged.js). Each sprite's `held` is where the hand holds
// it and where its shot leaves it, in art pixels (its C# doubles them); `kick` its recoil.
"use strict";
const K = require("../weapon-kit.js");
const { P4, slab, wedge, grip, guard } = require("../weapon-ranged.js");

const IRON = P4("m", "1E2026", "3A3E4A", "646C7C", "B4BCCC");
const WOOD = P4("w", "3A2014", "5E3620", "87542E", "B07A48");
const BRASS = P4("b", "5A3C14", "9A7028", "D0A040", "F8D888");
const SILVER = P4("s", "4A5464", "8A96A8", "C0CAD8", "F0F4FF");
const sprites = [];
const px = (g, list) => { for (const [x, y, k] of list) K.put(g, x, y, k); };
const free = (g, x, y) => !K.get(g, Math.floor(x), Math.floor(y));
const disc = (g, cx, cy, r, fn) => { for (let y = Math.floor(cy - r); y <= Math.ceil(cy + r); y++) for (let x = Math.floor(cx - r); x <= Math.ceil(cx + r); x++) { const dx = x + 0.5 - cx, dy = y + 0.5 - cy, d = Math.hypot(dx, dy); if (d <= r) { const k = fn(dx, dy, d); if (k) K.put(g, x, y, k); } } };
const gun = (o, W, H, pal, dark, glow, held, draw, extra = {}) => sprites.push({ path: o.path, W, H, frames: o.frames, ticks: o.ticks, palette: pal, dark, glow, bare: extra.bare || ["e"], held, draw });

// ---- SCRAP PISTOL -- a rust pipe on a riveted scrap plate, a plank for a grip bound in tape; a loose red
// wire swings under it, and sparks.
gun({ path: "Content/Items/Weapons/Ranger/ScrapPistol", frames: 4, ticks: 10 }, 22, 13, { ...IRON, ...WOOD, ...SILVER, ...P4("r", "4A2410", "7A3C1A", "A8582A", "D08048"), ...P4("t", "5A5A5A", "8A8A8A", "B4B4B4", "D8D8D8"), e: "D03020", S: "FFE080" }, "120A06", ["S"],
  { grip: [6, 9], muzzle: [21, 4], kick: [0.3, 4] }, (f) => {
    const g = K.grid(22, 13);
    slab(g, 9, 3, 20, 5, "r", { at: (x) => (x === 13 || x === 17 ? (x === 13 ? "m3" : "m2") : "") });   // the pipe, clamped twice
    slab(g, 20, 2, 21, 6, "m");
    slab(g, 3, 2, 10, 7, "m", { at: (x, y) => ((x === 4 || x === 9) && (y === 3 || y === 6) ? "s4" : x === 6 && y === 5 ? "r2" : x === 7 && y === 4 ? "r3" : "") });   // the plate, riveted, rusting
    px(g, [[2, 2, "m3"], [2, 1, "m4"], [3, 1, "m3"]]);
    grip(g, 5, 8, 5, "w", { slant: 0.5, at: (j, i) => (i === 1 || i === 3 ? "t" + (j === 0 ? "4" : "2") : "") });
    guard(g, 8, 8, "m");
    const WIRE = [[[11, 8], [12, 9], [12, 10]], [[11, 8], [11, 9], [12, 10]], [[11, 8], [12, 9], [13, 10]], [[11, 8], [12, 9], [12, 10], [13, 11]]][f];
    WIRE.forEach(([x, y], i) => K.put(g, x, y, f === 2 && i === WIRE.length - 1 ? "S" : "e"));
    return g; });

// ---- TWIN DERRINGER -- two silver barrels over and under on a brass frame, a pearl bird's-head grip; a
// glint runs each barrel in turn.
gun({ path: "Content/Items/Weapons/Ranger/TwinDerringer", frames: 4, ticks: 7 }, 19, 13, { ...SILVER, ...BRASS, ...P4("p", "8A8070", "C8C0B0", "E8E4DC", "FFFFFF"), k: "141418", Z: "FFFFFF" }, "0C0C10", ["Z"],
  { grip: [5, 8], muzzle: [18, 4], kick: [0.35, 3] }, (f) => {
    const g = K.grid(19, 13);
    slab(g, 7, 2, 17, 3, "s"); slab(g, 7, 5, 17, 6, "s");
    for (let x = 8; x <= 16; x++) K.put(g, x, 4, "s1");                                       // the rib between
    px(g, [[18, 2, "s3"], [18, 3, "k"], [18, 5, "s3"], [18, 6, "k"]]);                          // the bores
    slab(g, 3, 2, 8, 7, "b"); px(g, [[8, 4, "b4"], [2, 2, "b3"], [2, 1, "b4"]]);                 // the frame, its hinge, the hammer
    grip(g, 4, 8, 3, "p", { slant: 0.7 }); px(g, [[1, 11, "p2"], [2, 11, "p3"], [1, 12, "p1"]]);   // the bird's head
    px(g, [[7, 8, "b3"], [7, 9, "b2"]]);                                                      // a spur trigger
    const [gx, gy] = [[10, 2], [14, 2], [10, 5], [14, 5]][f]; K.put(g, gx, gy, "Z"); K.put(g, gx + 1, gy, "s4");
    return g; });

// ---- RATTLER SMG -- a scaled hide over its body, a rattle for a stock, a serpent's head at the muzzle
// with a fang beneath: the rattle shakes, venom drips off the fang.
gun({ path: "Content/Items/Weapons/Ranger/RattlerSMG", frames: 4, ticks: 8 }, 25, 14, { ...IRON, ...WOOD, ...P4("k", "5A4628", "8A7040", "B89A60", "E0C890"), f: "F0E8D0", x: "120C08", R: "FFD040", V: "90FF50", v: "50C020" }, "100A06", ["R", "V", "v"],
  { grip: [10, 9], muzzle: [24, 5], kick: [0.12, 3] }, (f) => {
    const g = K.grid(25, 14), sh = [0, 1, 0, 1][f];
    slab(g, 6, 3, 17, 7, "k", { at: (x, y) => (K.mod(x + y, 3) === 0 && y > 3 && y < 7 ? "k1" : "") });   // scales
    slab(g, 17, 4, 21, 5, "m");
    wedge(g, 21, 3, 6, 24, 4, 5, "k"); px(g, [[22, 3, "x"], [22, 4, "R"], [24, 5, "x"]]);       // the head, its eye, the mouth
    px(g, [[22, 7, "f"], [22, 8, "f"]]);                                                      // the fang
    const d = [9, 10, 11, 0][f]; if (d) K.put(g, 22, d, d === 9 ? "V" : "v");                 // venom drips
    for (let i = 0; i < 3; i++) slab(g, i * 2, 4 + (i === 0 ? sh : 0), i * 2 + 1, 6 + (i === 0 ? sh : 0), "k", { at: (x) => (x === i * 2 + 1 ? "k1" : "") });   // the rattle
    grip(g, 9, 8, 5, "w", { slant: 0.3 }); slab(g, 14, 8, 15, 12, "m"); guard(g, 11, 8, "m");
    return g; });

// ---- TRAINING PISTOL (the Gunslinger's promotion) -- a plain iron revolver with a walnut grip; its
// cylinder turns.
gun({ path: "Content/Items/Weapons/Promotion/TrainingPistol", frames: 4, ticks: 10 }, 22, 14, { ...IRON, ...WOOD, x: "101014" }, "0C0C10", "",
  { grip: [5, 9], muzzle: [21, 4], kick: [0.3, 4] }, (f) => {
    const g = K.grid(22, 14);
    slab(g, 11, 3, 20, 5, "m"); for (let x = 11; x <= 16; x++) K.put(g, x, 6, "m1"); K.put(g, 19, 2, "m3");
    slab(g, 7, 2, 11, 7, "m", { at: (x, y) => (x === 9 && K.mod(y + f, 2) === 0 && y > 2 && y < 7 ? "x" : x === 8 && y === 3 ? "m4" : "") });   // the cylinder, turning
    slab(g, 3, 2, 7, 7, "m"); px(g, [[2, 1, "m4"], [3, 1, "m3"]]);
    grip(g, 4, 8, 5, "w", { slant: 0.6, stripe: true }); guard(g, 7, 8, "m");
    return g; });

// ---- AUTOLOADER -- a red-painted shotgun on a walnut stock, a drum slung beneath; the drum turns a
// shell to the chamber.
gun({ path: "Content/Items/Weapons/Ranger/Autoloader", frames: 4, ticks: 7 }, 28, 14, { ...IRON, ...WOOD, ...BRASS, ...P4("r", "4A0E0E", "8A1E1E", "CC4434", "FF9C88"), ...P4("e", "6A1010", "A82020", "D84030", "F07060") }, "100606", "",
  { grip: [7, 9], muzzle: [27, 4], kick: [0.35, 7], two: true }, (f) => {
    const g = K.grid(28, 14);
    wedge(g, 0, 4, 9, 7, 3, 7, "w");
    slab(g, 6, 3, 15, 7, "r"); slab(g, 15, 3, 26, 4, "m"); slab(g, 15, 5, 24, 6, "m"); K.put(g, 27, 3, "m3");
    disc(g, 12, 10, 3.3, (dx, dy, d) => "m" + (dx + dy < -1.5 ? "4" : dx + dy < 1 ? "3" : "2"));   // the drum
    for (let i = 0; i < 6; i++) { const a = i / 6 * Math.PI * 2 + f * Math.PI / 3; K.put(g, 12 + Math.cos(a) * 2, 10 + Math.sin(a) * 2, i === 0 ? "b4" : "e3"); }   // its shells, turning
    K.put(g, 11.5, 9.5, "m1");
    grip(g, 6, 8, 5, "w", { slant: 0.5 });
    return g; }, { bare: [] });

// ---- MYTHRIL RIPPER -- a lean rifle of mythril on a skeleton stock, a long scope over it; the scope's
// lens breathes.
gun({ path: "Content/Items/Weapons/Ranger/MythrilRipper", frames: 4, ticks: 8 }, 27, 15, { ...IRON, ...SILVER, ...P4("t", "1E4A44", "3A7A70", "5EAA9C", "9AD8CC"), l: "40A0C0", L: "80E0FF", Z: "E8FFFF" }, "08100E", ["l", "L", "Z"],
  { grip: [10, 10], muzzle: [26, 6], kick: [0.18, 5], two: true }, (f) => {
    const g = K.grid(27, 15);
    wedge(g, 0, 5, 10, 7, 5, 8, "t", { at: (x, y) => (x >= 2 && x <= 4 && y >= 7 && y <= 8 ? null : "") });   // the skeleton stock
    wedge(g, 6, 5, 9, 18, 5, 8, "t"); slab(g, 18, 6, 26, 7, "s"); slab(g, 24, 5, 25, 8, "t");
    slab(g, 9, 2, 17, 3, "m"); px(g, [[11, 4, "m2"], [15, 4, "m2"], [8, 2, "m3"], [8, 3, "m2"]]);   // the scope
    const L = ["l", "L", "Z", "L"][f]; K.put(g, 18, 2, L); K.put(g, 18, 3, L);
    grip(g, 9, 9, 5, "m", { slant: 0.4 }); slab(g, 14, 9, 16, 12, "t"); guard(g, 11, 9, "m");
    return g; });

// ---- SUPPRESSOR -- a black slide and frame, a long ringed suppressor, a laser under it: the diode
// pulses and throws its beam.
gun({ path: "Content/Items/Weapons/Ranger/Suppressor", frames: 4, ticks: 8 }, 28, 13, { ...IRON, ...P4("k", "0E1014", "1E222A", "3A4250", "74808E"), R: "FF3030", r: "B01818" }, "060708", ["R", "r"],
  { grip: [5, 9], muzzle: [27, 4], kick: [0.2, 3] }, (f) => {
    const g = K.grid(28, 13);
    slab(g, 3, 3, 14, 5, "k", { at: (x, y) => (y === 4 && x >= 5 && x <= 8 && x % 2 ? "k1" : "") });   // the slide, its serrations
    slab(g, 14, 3, 26, 6, "m", { at: (x) => ([17, 20, 23].includes(x) ? "m1" : "") });
    slab(g, 4, 6, 13, 7, "k");
    slab(g, 9, 8, 13, 9, "m"); K.put(g, 14, 9, f % 2 ? "R" : "r");                             // the laser
    if (f % 2) for (const x of f === 1 ? [17, 20] : [17, 21, 25]) K.put(g, x, 9, "r");
    grip(g, 4, 8, 5, "k", { slant: 0.5, stripe: true });
    return g; });

// ---- HELLFIRE REPEATER -- obsidian split by a crack of lava, a hellstone barrel; lava runs the crack and
// flames lick the barrel.
gun({ path: "Content/Items/Weapons/Ranger/HellfireRepeater", frames: 4, ticks: 7 }, 32, 13, { ...P4("o", "160E14", "30222C", "523C4A", "86687A"), ...P4("h", "4A1008", "86240E", "C04420", "F88440"), L: "FFB040", M: "D05010", F: "FFD060", f: "FF7020" }, "080406", ["L", "M", "F", "f"],
  { grip: [9, 8], muzzle: [31, 3], kick: [0.2, 4], two: true }, (fr) => {
    const g = K.grid(32, 13);
    wedge(g, 0, 3, 8, 7, 3, 7, "o");
    slab(g, 7, 3, 20, 6, "o");
    [[8, 5], [9, 4], [10, 4], [11, 5], [12, 5], [13, 4], [14, 4], [15, 5], [16, 5], [17, 4], [18, 4], [19, 5]].forEach(([x, y]) => K.put(g, x, y, K.mod(x - fr * 2, 6) < 2 ? "L" : "M"));   // the crack
    slab(g, 20, 3, 29, 4, "h"); for (let x = 20; x <= 27; x++) K.put(g, x, 5, "o2");
    const FL = [[[30, 3, "F"], [31, 2, "f"]], [[30, 4, "F"], [31, 3, "F"], [31, 4, "f"]], [[30, 3, "f"], [31, 3, "F"]], [[30, 2, "f"], [30, 3, "F"], [31, 4, "f"]]][fr];
    for (const [x, y, k] of FL) K.put(g, x, y, k);
    K.put(g, 22 + fr * 2, 2, "f"); if (fr % 2) K.put(g, 23 + fr * 2, 1, "f");                 // flames lick along it
    grip(g, 8, 7, 5, "o", { slant: 0.5 }); guard(g, 10, 7, "h");
    return g; });

// ---- FROST SWEEPER -- a frosted shotgun flaring to a wide mouth, ice growing on its back; the muzzle's
// cold light glows, and frost sparkles round it.
gun({ path: "Content/Items/Weapons/Ranger/FrostSweeper", frames: 4, ticks: 8 }, 30, 14, { ...SILVER, ...P4("i", "3A4A6A", "6A80A8", "A0B8D8", "DCEAFF"), ...P4("d", "1A2440", "2A3A60", "405888", "6080B0"), c: "7AC8E8", C: "C8F4FF", Z: "FFFFFF" }, "0A1020", ["c", "C", "Z"],
  { grip: [9, 9], muzzle: [29, 5], kick: [0.35, 7], two: true }, (f) => {
    const g = K.grid(30, 14);
    wedge(g, 0, 4, 8, 7, 4, 7, "d");
    slab(g, 6, 4, 17, 7, "i"); wedge(g, 17, 4, 7, 27, 3, 8, "s");
    const C = ["c", "C", "Z", "C"][f]; for (let y = 4; y <= 7; y++) K.put(g, 28, y, C); if (f === 2) { K.put(g, 29, 5, "C"); K.put(g, 29, 6, "C"); }
    px(g, [[9, 3, "i4"], [10, 2, "i4"], [10, 3, "i3"], [14, 3, "i3"], [15, 2, "i4"], [15, 1, "Z"], [21, 3, "i4"], [22, 2, "i3"]]);   // ice growing
    const [zx, zy] = [[12, 0], [20, 1], [16, 10], [25, 1]][f]; if (free(g, zx, zy)) K.put(g, zx, zy, "Z");
    grip(g, 8, 8, 5, "d", { slant: 0.5 }); slab(g, 18, 8, 22, 9, "d");
    return g; });

// ---- CHLOROPHYTE AUTOGUN -- a living gun: green alloy, a vine round its barrel, a leaf at its mouth, a
// spore bulb on its back that breathes and lets a spore go.
gun({ path: "Content/Items/Weapons/Ranger/ChlorophyteAutogun", frames: 4, ticks: 9 }, 33, 14, { ...P4("c", "1A4A10", "2E7A1E", "4EAA30", "86DA5A"), ...P4("v", "2A2A10", "4A4418", "6E6424", "948838"), ...P4("p", "3A5A10", "5E8A1A", "8AB82A", "C0E050"), G: "E0FF70" }, "081008", ["G"],
  { grip: [10, 9], muzzle: [32, 5], kick: [0.12, 3], two: true }, (f) => {
    const g = K.grid(33, 14);
    wedge(g, 0, 4, 8, 8, 4, 7, "v");
    slab(g, 7, 4, 19, 7, "c"); slab(g, 19, 5, 30, 6, "c", { at: (x, y) => (K.mod(x + y, 3) === 0 ? "v2" : "") });
    px(g, [[31, 4, "c3"], [31, 7, "c2"], [32, 5, "c4"], [32, 6, "c2"], [31, 5, "c3"], [31, 6, "c2"]]);   // the leaf at its mouth
    const r = [1.7, 2.1, 2.4, 1.9][f];
    disc(g, 13.5, 2.6, r, (dx, dy, d) => (d < 0.9 ? "G" : "p" + (dx + dy < 0 ? "4" : "2")));   // the bulb, breathing
    if (f === 3) K.put(g, 17, 0, "G"); if (f === 0) K.put(g, 19, 0, "G");                     // a spore let go
    grip(g, 9, 8, 5, "v", { slant: 0.4 }); slab(g, 13, 8, 15, 11, "c");
    return g; });

// ---- SPECTRAL SHREDDER -- pale spectral metal, a lantern on its back with a soul burning in it, a
// tattered cloth tied under the barrel: the soul flickers, the cloth waves.
gun({ path: "Content/Items/Weapons/Ranger/SpectralShredder", frames: 4, ticks: 8 }, 34, 14, { ...IRON, ...P4("e", "3A4A6A", "7088B0", "A8C0E0", "E0F0FF"), ...P4("l", "4A5468", "7A86A0", "A4B0C8", "C8D4E8"), Q: "80FFF0", q: "30C0D0" }, "0A0E18", ["Q", "q"],
  { grip: [10, 9], muzzle: [33, 5], kick: [0.12, 3], two: true }, (f) => {
    const g = K.grid(34, 14);
    wedge(g, 0, 4, 8, 8, 4, 7, "e");
    slab(g, 7, 4, 20, 7, "e"); slab(g, 20, 5, 31, 6, "e", { at: (x) => (K.mod(x, 3) === 0 ? "e1" : "") });
    px(g, [[32, 4, "e3"], [32, 5, "e3"], [32, 6, "e2"], [32, 7, "e2"], [33, 5, "e2"], [33, 6, "e1"]]);
    slab(g, 11, 1, 15, 3, "m", { at: (x, y) => (x > 11 && x < 15 && y > 1 ? "q" : "") });     // the lantern
    px(g, [[13, 0, "m3"], [12, 0, "m2"], [14, 0, "m2"]]);
    const SOUL = [[[13, 2, "Q"]], [[12, 2, "Q"], [13, 3, "Q"]], [[13, 2, "Q"], [14, 2, "Q"], [13, 3, "Q"]], [[14, 2, "Q"]]][f]; for (const [x, y, k] of SOUL) K.put(g, x, y, k);
    const w = [0, 1, 0, -1][f];
    for (let i = 0; i < 4; i++) { const x0 = 22 + (i > 1 ? w : 0); for (let j = 0; j < 3; j++) if (!(i === 3 && j === 1)) K.put(g, x0 + j, 7 + i, "l" + (j === 0 ? "3" : "2")); }   // the cloth
    grip(g, 9, 8, 5, "m", { slant: 0.4 });
    return g; });

// ---- VORTEX RIPPER -- vortex-green alloy, four rings down its barrel; a light runs round the rings.
gun({ path: "Content/Items/Weapons/Ranger/VortexRipper", frames: 4, ticks: 6 }, 35, 15, { ...P4("v", "0E3A30", "1E6A54", "34A080", "70E0B8"), ...P4("k", "0E1416", "1C2428", "2E3A40", "465860"), Q: "A0FFE0" }, "040C0A", ["Q"],
  { grip: [10, 10], muzzle: [34, 6], kick: [0.15, 4], two: true }, (f) => {
    const g = K.grid(35, 15);
    wedge(g, 0, 5, 9, 7, 4, 8, "k");
    wedge(g, 6, 4, 9, 18, 4, 8, "v"); slab(g, 18, 6, 33, 7, "k");
    for (const x of [20, 23, 26, 29]) { slab(g, x, 4, x + 1, 9, "v"); const [lx, ly] = [[x, 4], [x + 1, 6], [x + 1, 9], [x, 7]][f]; K.put(g, lx, ly, "Q"); }
    K.put(g, 34, 6, "v3"); K.put(g, 34, 7, "v2");
    grip(g, 9, 9, 5, "k", { slant: 0.4 }); slab(g, 13, 9, 15, 12, "v");
    return g; });

// ---- TWIN VORTEX SMG -- two barrels on one vortex frame, a cell for each: they light and fire in turn.
gun({ path: "Content/Items/Weapons/Ranger/TwinVortexSMG", frames: 4, ticks: 7 }, 29, 15, { ...P4("v", "0E3A30", "1E6A54", "34A080", "70E0B8"), ...P4("k", "0E1416", "1C2428", "2E3A40", "465860"), q: "1E5A48", Q: "A0FFE0", Z: "FFFFFF" }, "040C0A", ["Q", "Z"],
  { grip: [7, 10], muzzle: [28, 4], kick: [0.12, 3] }, (f) => {
    const g = K.grid(29, 15);
    slab(g, 12, 2, 26, 3, "k"); slab(g, 12, 6, 26, 7, "k"); slab(g, 24, 4, 26, 5, "v"); slab(g, 12, 4, 15, 5, "v");
    slab(g, 4, 2, 12, 8, "v");
    const A = f < 2, B = f >= 2;
    for (let x = 6; x <= 9; x++) { K.put(g, x, 3, A ? "Q" : "q"); K.put(g, x, 6, B ? "Q" : "q"); }   // the two cells
    if (f === 1) { K.put(g, 27, 2, "Z"); K.put(g, 28, 3, "Q"); } if (f === 3) { K.put(g, 27, 6, "Z"); K.put(g, 28, 7, "Q"); }
    wedge(g, 0, 3, 7, 4, 3, 7, "k");
    grip(g, 6, 9, 5, "k", { slant: 0.4 }); slab(g, 10, 9, 11, 13, "v");
    return g; });

// ---- STORM MINIGUN -- a storm-grey housing billowing like a cloud, three barrels clamped together;
// lightning crackles round them.
gun({ path: "Content/Items/Weapons/Ranger/StormMinigun", frames: 4, ticks: 6 }, 36, 17, { ...SILVER, ...P4("m", "2A303A", "4A5464", "70809A", "A8B8D0"), ...P4("k", "141820", "242A34", "38404E", "505A6A"), Y: "F0FAFF", y: "80C8FF" }, "080A10", ["Y", "y"],
  { grip: [9, 12], muzzle: [35, 6], kick: [0.06, 2], two: true }, (f) => {
    const g = K.grid(36, 17);
    slab(g, 5, 3, 18, 11, "m"); px(g, [[6, 2, "m4"], [7, 2, "m4"], [8, 1, "m4"], [9, 1, "m4"], [10, 2, "m4"], [12, 2, "m4"], [13, 1, "m4"], [14, 2, "m4"]]);   // the cloud
    slab(g, 1, 5, 5, 6, "k");
    slab(g, 18, 4, 33, 5, "s"); slab(g, 18, 7, 33, 8, "s"); slab(g, 18, 10, 30, 10, "s");
    slab(g, 26, 3, 27, 9, "m"); slab(g, 33, 3, 34, 9, "m");
    const BOLT = [[[20, 6], [21, 6], [22, 6]], [[23, 6], [24, 9], [25, 9]], [[28, 2], [29, 1], [30, 2]], [[29, 6], [30, 9], [31, 9]]][f];
    BOLT.forEach(([x, y], i) => K.put(g, x, y, i === 1 ? "Y" : "y"));
    grip(g, 8, 12, 4, "k", { slant: 0 }); slab(g, 12, 12, 17, 15, "k", { at: (x, y) => (y === 13 && x % 2 ? "m3" : "") });
    return g; });

// ---- SINGULARITY BARRAGE -- a heavy dark cannon with a black hole held in a ring at its heart; the black
// hole's disc turns.
gun({ path: "Content/Items/Weapons/Ranger/SingularityBarrage", frames: 4, ticks: 6 }, 39, 18, { ...P4("k", "0E0A18", "1E1830", "342C4E", "4E446E"), ...P4("n", "2A2240", "4A3E6A", "6E5E98", "9C8CC8"), x: "020104", V: "C070FF", W: "FFE0FF" }, "040208", ["V", "W"],
  { grip: [11, 13], muzzle: [38, 8], kick: [0.3, 8], two: true }, (f) => {
    const g = K.grid(39, 18);
    wedge(g, 0, 6, 10, 7, 4, 12, "k");
    slab(g, 6, 4, 30, 12, "k");
    disc(g, 18, 8.5, 4.8, (dx, dy, d) => (d > 3.6 ? "n" + (dx + dy < 0 ? "4" : "2") : "x"));  // the ring, the hole
    for (let i = 0; i < 24; i++) { const a = i / 24 * Math.PI * 2; const x = 18 + Math.cos(a) * 3.4, y = 8.5 + Math.sin(a) * 1.1; K.put(g, x, y, K.mod(i - f * 6, 24) < 4 ? "W" : "V"); }   // its disc, turning
    slab(g, 30, 5, 37, 6, "n"); slab(g, 30, 10, 37, 11, "n"); slab(g, 30, 8, 36, 8, "n");
    grip(g, 10, 13, 4, "n", { slant: 0.3 }); slab(g, 24, 13, 25, 16, "n");
    return g; }, { bare: [] });

module.exports = { name: "GunslingerGuns", sprites };
