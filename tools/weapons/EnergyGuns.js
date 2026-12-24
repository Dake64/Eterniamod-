// THE ENERGY GUNNER'S GUNS redrawn (D-069, 2026-12-17): the energy arsenal and the promotion Energy
// Sidearm -- each its own object (silhouette, shell, the light it runs on) with the life
// WeaponAnimationSystem names. Level, barrel right (tools/weapon-ranged.js); `held` in art pixels.
"use strict";
const K = require("../weapon-kit.js");
const { P4, slab, wedge, grip, guard } = require("../weapon-ranged.js");

const WHITE = P4("a", "5A6274", "9AA4B6", "CCD4E0", "F4F8FF");   // the lab's white alloy
const DARK = P4("k", "12141C", "22262F", "363C4A", "505868");    // dark alloy
const BRASS = P4("b", "5A3C14", "9A7028", "D0A040", "F8D888");
const sprites = [];
const px = (g, list) => { for (const [x, y, k] of list) K.put(g, x, y, k); };
const free = (g, x, y) => !K.get(g, Math.floor(x), Math.floor(y));
const disc = (g, cx, cy, r, fn) => { for (let y = Math.floor(cy - r); y <= Math.ceil(cy + r); y++) for (let x = Math.floor(cx - r); x <= Math.ceil(cx + r); x++) { const dx = x + 0.5 - cx, dy = y + 0.5 - cy, d = Math.hypot(dx, dy); if (d <= r) { const k = fn(dx, dy, d); if (k) K.put(g, x, y, k); } } };
const gun = (o, W, H, pal, dark, glow, held, draw) => sprites.push({ path: o.path, W, H, frames: o.frames, ticks: o.ticks, palette: pal, dark, glow, bare: ["e"], held, draw });
// a light's three tones as glow keys: L lit, M mid, N dim
const LIGHT = (l, m, n) => ({ L: l, M: m, N: n });

// ---- ENERGY SIDEARM (the Energy Gunner's promotion) -- a compact white pistol with a heat gauge in its
// side: it fills, then pings.
gun({ path: "Content/Items/Weapons/Promotion/EnergySidearm", frames: 4, ticks: 8 }, 20, 13, { ...WHITE, ...DARK, ...LIGHT("FFE070", "FF9A30", "5A2A10"), Z: "FFFFFF" }, "0A0C12", ["L", "M", "Z"],
  { grip: [5, 8], muzzle: [19, 4], kick: [0.2, 3] }, (f) => {
    const g = K.grid(20, 13);
    slab(g, 3, 2, 15, 6, "a"); slab(g, 15, 3, 18, 5, "k"); K.put(g, 19, 4, "k3");
    for (let i = 0; i < 3; i++) K.put(g, 7 + i * 2, 4, f === 3 ? "Z" : i <= f - 1 + (f === 0 ? 0 : 0) && i < f ? "L" : i === f ? "M" : "N");   // the gauge
    grip(g, 4, 7, 5, "k", { slant: 0.5, stripe: true }); guard(g, 7, 7, "a");
    return g; });

// ---- BEAM PISTOL -- a pistol whose barrel is a spearhead of white alloy; the beam runs down it.
gun({ path: "Content/Items/Weapons/Ranger/BeamPistol", frames: 4, ticks: 6 }, 22, 13, { ...WHITE, ...DARK, ...LIGHT("A0F0FF", "40B0E0", "1A4A6A") }, "0A0C12", ["L", "M", "N"],
  { grip: [5, 8], muzzle: [21, 5], kick: [0.2, 3] }, (f) => {
    const g = K.grid(22, 13);
    slab(g, 3, 3, 11, 6, "a");
    wedge(g, 11, 2, 7, 21, 5, 5, "a");                                                        // the spearhead
    for (let x = 12; x <= 19; x++) K.put(g, x, 5, K.mod(x - 12 - f * 2, 8) < 2 ? "L" : "N");   // the beam running down it
    grip(g, 4, 7, 5, "k", { slant: 0.5 }); guard(g, 7, 7, "k");
    return g; });

// ---- PHOTON BLASTER -- brass and white, a long neck flaring to a bell like a horn; light flows down the
// neck and the bell blazes.
gun({ path: "Content/Items/Weapons/Ranger/PhotonBlaster", frames: 4, ticks: 7 }, 24, 15, { ...WHITE, ...BRASS, ...DARK, ...LIGHT("FFF4B0", "FFD040", "6A5010") }, "0C0A06", ["L", "M", "N"],
  { grip: [5, 9], muzzle: [23, 6], kick: [0.25, 4] }, (f) => {
    const g = K.grid(24, 15);
    slab(g, 2, 4, 10, 8, "a"); slab(g, 10, 5, 17, 6, "b");
    wedge(g, 17, 5, 6, 22, 1, 10, "b");                                                       // the bell
    for (let y = 2; y <= 9; y++) K.put(g, 23, y, f === 2 ? "L" : y > 3 && y < 8 ? "M" : "N");
    for (let x = 11; x <= 17; x++) K.put(g, x, 5, K.mod(x - 11 - f * 2, 6) < 2 ? "L" : "b3");  // light down the neck
    grip(g, 4, 9, 5, "k", { slant: 0.5 });
    return g; });

// ---- PULSE SMG -- a squat white SMG with a round cooling fan in its flank; the fan spins.
gun({ path: "Content/Items/Weapons/Ranger/PulseSMG", frames: 4, ticks: 5 }, 25, 14, { ...WHITE, ...DARK, ...LIGHT("A0FFB0", "40D070", "1A5A30") }, "0A0C12", ["L", "M"],
  { grip: [6, 9], muzzle: [24, 5], kick: [0.1, 2] }, (f) => {
    const g = K.grid(25, 14);
    slab(g, 3, 2, 17, 8, "a"); slab(g, 17, 4, 23, 5, "k"); slab(g, 23, 3, 24, 6, "a");
    disc(g, 10.5, 5.5, 2.8, (dx, dy, d) => (d > 2.1 ? "k2" : "k1"));                         // the fan's housing
    for (let i = 0; i < 3; i++) { const a = i / 3 * Math.PI * 2 + f * Math.PI / 6; K.put(g, 10.5 + Math.cos(a) * 1.4 - 0.5, 5.5 + Math.sin(a) * 1.4 - 0.5, "a3"); }   // its blades, spinning
    K.put(g, 10, 5, "M"); K.put(g, 15, 3, "L");
    grip(g, 5, 9, 5, "k", { slant: 0.4 }); slab(g, 13, 9, 14, 12, "k");
    return g; });

// ---- PLASMA CARBINE -- a dark carbine with heat-sink fins up its back; the fins glow one by one.
gun({ path: "Content/Items/Weapons/Ranger/PlasmaCarbine", frames: 4, ticks: 6 }, 29, 13, { ...WHITE, ...DARK, ...LIGHT("FF90E0", "E040B0", "4A1840") }, "0A0810", ["L", "M"],
  { grip: [8, 8], muzzle: [28, 5], kick: [0.15, 4], two: true }, (f) => {
    const g = K.grid(29, 13);
    wedge(g, 0, 4, 7, 6, 3, 7, "k"); slab(g, 5, 3, 18, 7, "k"); slab(g, 18, 4, 27, 5, "a"); K.put(g, 28, 4, "a3"); K.put(g, 28, 5, "a2");
    for (let i = 0; i < 4; i++) { const x = 8 + i * 3; K.put(g, x, 2, i === f ? "L" : "a3"); K.put(g, x, 1, i === f ? "M" : "a2"); }   // the fins
    for (let x = 7; x <= 16; x++) K.put(g, x, 5, "N");
    grip(g, 7, 8, 5, "k", { slant: 0.4 }); slab(g, 11, 8, 12, 11, "a");
    return g; });

// ---- LASER RIFLE -- a long white rifle with a ruby rod in a glass tube down its length; light runs the
// rod.
gun({ path: "Content/Items/Weapons/Ranger/LaserRifle", frames: 4, ticks: 6 }, 34, 13, { ...WHITE, ...DARK, ...LIGHT("FF8080", "E02030", "5A0A14"), g: "C8E0E8" }, "0A0C12", ["L", "M", "N"],
  { grip: [10, 8], muzzle: [33, 4], kick: [0.15, 4], two: true }, (f) => {
    const g = K.grid(34, 13);
    wedge(g, 0, 3, 8, 8, 3, 7, "a"); slab(g, 7, 3, 30, 6, "a"); slab(g, 30, 3, 33, 5, "k");
    for (let x = 12; x <= 28; x++) { K.put(g, x, 4, K.mod(x - f * 4, 8) < 2 ? "L" : "M"); K.put(g, x, 5, "N"); K.put(g, x, 3, "g"); }   // the rod in its tube
    grip(g, 9, 7, 5, "k", { slant: 0.4 }); guard(g, 11, 7, "k");
    return g; });

// ---- ION RIFLE -- a dark rifle with four charge lamps on its flank and a ring at its muzzle; the lamps
// fill and an ion circles the ring.
gun({ path: "Content/Items/Weapons/Ranger/IonRifle", frames: 4, ticks: 8 }, 33, 14, { ...WHITE, ...DARK, ...LIGHT("B0F8FF", "40C0F0", "143A5A") }, "06080C", ["L", "M", "N"],
  { grip: [9, 9], muzzle: [32, 5], kick: [0.15, 4], two: true }, (f) => {
    const g = K.grid(33, 14);
    wedge(g, 0, 4, 8, 8, 4, 7, "k"); slab(g, 7, 3, 24, 7, "k"); slab(g, 24, 4, 29, 6, "a");
    for (let i = 0; i < 4; i++) K.put(g, 11 + i * 3, 5, i <= f ? "L" : "N");                  // the lamps
    disc(g, 30.5, 5.5, 2.6, (dx, dy, d) => (d > 1.6 ? "a" + (dy < 0 ? "4" : "2") : "k1"));   // the ring
    const a = f * Math.PI / 2; K.put(g, 30.5 + Math.cos(a) * 2.1 - 0.5, 5.5 + Math.sin(a) * 2.1 - 0.5, "L");
    grip(g, 8, 8, 5, "a", { slant: 0.4 }); slab(g, 13, 8, 15, 11, "k");
    return g; });

// ---- TESLA CANNON -- a brass-banded cannon ending in a trident of three prongs; lightning leaps between
// the prongs.
gun({ path: "Content/Items/Weapons/Ranger/TeslaCannon", frames: 4, ticks: 6 }, 32, 16, { ...WHITE, ...DARK, ...BRASS, ...LIGHT("F0FAFF", "80C8FF", "2A4A7A") }, "06080C", ["L", "M"],
  { grip: [9, 10], muzzle: [31, 7], kick: [0.25, 6], two: true }, (f) => {
    const g = K.grid(32, 16);
    wedge(g, 0, 5, 9, 7, 4, 10, "k"); slab(g, 6, 4, 22, 10, "k", { at: (x) => (x === 12 || x === 17 ? "b3" : "") });
    slab(g, 22, 6, 25, 8, "a");
    for (const [y0, y1] of [[2, 3], [6, 7], [11, 12]]) slab(g, 25, y0, 30, y1, "b");          // the trident
    px(g, [[25, 4, "b2"], [25, 5, "b2"], [25, 9, "b2"], [25, 10, "b2"]]);
    const BOLT = [[[28, 4], [29, 5]], [[27, 9], [28, 10]], [[29, 4], [28, 5], [29, 9], [28, 10]], [[27, 5], [28, 4]]][f];
    BOLT.forEach(([x, y], i) => K.put(g, x, y, i % 2 ? "M" : "L"));
    grip(g, 8, 11, 4, "a", { slant: 0.3 });
    return g; });

// ---- ARC CANNON -- a hazard-banded cannon carrying a Jacob's ladder: two rods on its back, an arc
// climbing between them.
gun({ path: "Content/Items/Weapons/Ranger/ArcCannon", frames: 4, ticks: 6 }, 35, 17, { ...WHITE, ...DARK, ...P4("y", "6A5410", "B0901C", "E8C430", "FFE878"), ...LIGHT("F0FAFF", "A0D0FF", "2A4A7A") }, "06080C", ["L", "M"],
  { grip: [9, 12], muzzle: [34, 9], kick: [0.25, 6], two: true }, (f) => {
    const g = K.grid(35, 17);
    wedge(g, 0, 7, 11, 7, 6, 12, "k"); slab(g, 6, 6, 28, 12, "k", { at: (x, y) => (y === 11 ? (K.mod(x, 4) < 2 ? "y3" : "k1") : "") });
    slab(g, 28, 8, 34, 10, "a");
    for (let y = 0; y <= 5; y++) { K.put(g, 14 + Math.floor((5 - y) / 3), y, "a3"); K.put(g, 21 - Math.floor((5 - y) / 3), y, "a2"); }   // the two rods, spreading as they rise
    const ay = 4 - f; const xl = 14 + Math.floor((5 - ay) / 3), xr = 21 - Math.floor((5 - ay) / 3);
    for (let x = xl + 1; x < xr; x++) K.put(g, x, ay + (x % 2), x % 3 ? "M" : "L");            // the arc climbing
    grip(g, 8, 13, 4, "a", { slant: 0.3 });
    return g; });

// ---- PLASMA SHOTGUN -- a broad dark shotgun with five plasma cells in a row down its side; they light
// down the row.
gun({ path: "Content/Items/Weapons/Ranger/PlasmaShotgun", frames: 4, ticks: 7 }, 31, 14, { ...WHITE, ...DARK, ...LIGHT("FFB0FF", "D050F0", "3A1448") }, "0A0810", ["L", "M", "N"],
  { grip: [8, 9], muzzle: [30, 5], kick: [0.35, 7], two: true }, (f) => {
    const g = K.grid(31, 14);
    wedge(g, 0, 4, 9, 7, 4, 8, "k"); slab(g, 6, 3, 20, 8, "k"); slab(g, 20, 3, 29, 4, "a"); slab(g, 20, 6, 27, 7, "a"); K.put(g, 30, 3, "a3"); K.put(g, 30, 4, "a2");
    for (let i = 0; i < 5; i++) { const lit = K.mod(i - f, 5) === 0 || K.mod(i - f - 1, 5) === 0; K.put(g, 9 + i * 2, 5, lit ? "L" : "N"); K.put(g, 9 + i * 2, 6, lit ? "M" : "N"); }   // the cells
    grip(g, 7, 9, 5, "k", { slant: 0.4 }); slab(g, 21, 8, 25, 9, "k");
    return g; });

// ---- FUSION RIFLE -- a white rifle with a cage at its middle and a core burning in it; the core blazes
// and the barrel's end glows.
gun({ path: "Content/Items/Weapons/Ranger/FusionRifle", frames: 4, ticks: 6 }, 34, 14, { ...WHITE, ...DARK, ...LIGHT("FFF0A0", "FFA030", "5A2A08"), Z: "FFFFFF" }, "0A0806", ["L", "M", "N", "Z"],
  { grip: [9, 9], muzzle: [33, 5], kick: [0.18, 5], two: true }, (f) => {
    const g = K.grid(34, 14);
    wedge(g, 0, 4, 8, 7, 4, 7, "a"); slab(g, 6, 4, 13, 7, "a"); slab(g, 20, 4, 30, 7, "a"); slab(g, 30, 5, 32, 6, "k");
    for (let x = 13; x <= 20; x++) { K.put(g, x, 2, x % 2 ? "k3" : "k2"); K.put(g, x, 9, x % 2 ? "k2" : "k1"); }   // the cage's bars
    for (const x of [13, 20]) for (let y = 2; y <= 9; y++) K.put(g, x, y, "k2");
    const r = [1.8, 2.3, 2.6, 2.0][f]; disc(g, 16.8, 6, r, (dx, dy, d) => (d < 0.9 ? "Z" : d < 1.6 ? "L" : "M"));   // the core
    K.put(g, 33, 5, f === 2 ? "L" : "M"); K.put(g, 33, 6, "N");
    grip(g, 8, 8, 5, "k", { slant: 0.4 });
    return g; });

// ---- PULSE ACCELERATOR -- a long green-grey barrel strung with accelerator rings; light jumps ring to ring,
// ever closer.
gun({ path: "Content/Items/Weapons/Ranger/PulseAccelerator", frames: 4, ticks: 5 }, 35, 13, { ...DARK, ...P4("o", "2A3424", "4A5A3A", "6E8456", "9CB47E"), ...LIGHT("E0FF80", "A0E040", "3A5010") }, "080A06", ["L", "M"],
  { grip: [9, 8], muzzle: [34, 5], kick: [0.12, 3], two: true }, (f) => {
    const g = K.grid(35, 13);
    wedge(g, 0, 4, 8, 7, 3, 7, "o"); slab(g, 6, 3, 14, 7, "o"); slab(g, 14, 4, 33, 5, "k");
    const RINGS = [16, 21, 25, 28, 30, 32];
    RINGS.forEach((x, i) => { const lit = i === f || i === f + 2; for (let y = 2; y <= 7; y++) K.put(g, x, y, lit ? (y === 2 || y === 7 ? "M" : "L") : y < 4 ? "o3" : "o2"); });
    grip(g, 8, 8, 5, "k", { slant: 0.4 }); guard(g, 10, 8, "o");
    return g; });

// ---- RAILGUN MK II -- two long red rails over a heavy breech; heat pulses between the rails.
gun({ path: "Content/Items/Weapons/Ranger/RailgunMkII", frames: 4, ticks: 8 }, 38, 14, { ...DARK, ...P4("k", "12141C", "282C36", "48505E", "929CB0"), ...P4("r", "3A0A0A", "781A1A", "B83232", "F68070"), ...LIGHT("FFD0A0", "FF6020", "5A1A08") }, "080404", ["L", "M", "N"],
  { grip: [9, 9], muzzle: [37, 6], kick: [0.3, 8], two: true }, (f) => {
    const g = K.grid(38, 14);
    wedge(g, 0, 4, 9, 7, 3, 9, "k"); slab(g, 6, 3, 17, 9, "r", { at: (x, y) => (y === 6 && x > 8 && x < 15 ? "k1" : "") });
    slab(g, 17, 3, 36, 4, "k"); slab(g, 17, 8, 36, 9, "k");                                  // the rails
    for (let x = 18; x <= 35; x++) K.put(g, x, 6, K.mod(x - 18 - f * 5, 18) < 4 ? "L" : K.mod(x - 18 - f * 5, 18) < 7 ? "M" : "N");   // heat between them
    for (const x of [22, 29]) for (let y = 5; y <= 7; y++) if (y !== 6) K.put(g, x, y, "r2");
    grip(g, 8, 10, 4, "k", { slant: 0.4 });
    return g; });

// ---- NOVA CANNON -- a navy cannon whose muzzle is a gold star with a sun in it; the sun flares.
gun({ path: "Content/Items/Weapons/Ranger/NovaCannon", frames: 4, ticks: 7 }, 33, 17, { ...DARK, ...BRASS, ...P4("n", "141A3A", "202C5A", "34447E", "5068A8"), ...LIGHT("FFF8C0", "FFC040", "8A5010"), Z: "FFFFFF" }, "060812", ["L", "M", "Z"],
  { grip: [8, 11], muzzle: [32, 8], kick: [0.3, 7], two: true }, (f) => {
    const g = K.grid(33, 17);
    wedge(g, 0, 6, 10, 6, 5, 11, "n"); slab(g, 5, 5, 22, 11, "n", { at: (x, y) => (y === 6 ? "b3" : "") });
    const cx = 27, cy = 8;
    for (const [dx, dy] of [[0, -7], [0, 7], [5, 0], [-4, -4], [-4, 4], [4, -4], [4, 4]]) K.line(g, cx, cy, cx + Math.sign(dx) * Math.min(Math.abs(dx), 5), cy + Math.sign(dy) * Math.min(Math.abs(dy), 7), "b3");   // the star's points
    const r = [2.4, 3.0, 3.6, 2.8][f]; disc(g, cx + 0.5, cy + 0.5, r, (dx, dy, d) => (d < 1 ? "Z" : d < r - 0.8 ? "L" : "M"));   // the sun, flaring
    grip(g, 7, 12, 4, "k", { slant: 0.3 });
    return g; });

// ---- HYPER BEAM -- a lance: a long, thin, tapering white body with a crackling beam down its spine.
gun({ path: "Content/Items/Weapons/Ranger/HyperBeam", frames: 4, ticks: 5 }, 38, 12, { ...WHITE, ...DARK, ...LIGHT("FFB0F8", "E050D0", "4A1A48") }, "0A0810", ["L", "M", "N"],
  { grip: [9, 8], muzzle: [37, 5], kick: [0.12, 3], two: true }, (f) => {
    const g = K.grid(38, 12);
    wedge(g, 0, 3, 8, 7, 3, 7, "k"); wedge(g, 6, 2, 8, 36, 4, 6, "a");                        // the lance
    for (let x = 8; x <= 35; x++) K.put(g, x, 5, K.mod(x * 7 + f * 3, 5) === 0 ? "L" : K.mod(x + f, 3) === 0 ? "M" : "N");   // the beam crackling
    K.put(g, 37, 5, "L");
    grip(g, 8, 8, 4, "k", { slant: 0.4 });
    return g; });

// ---- NEUTRON LAUNCHER -- a launcher with a three-clawed cradle at its front holding an orb of light; the
// orb's light turns and a mote circles it.
gun({ path: "Content/Items/Weapons/Ranger/NeutronLauncher", frames: 4, ticks: 7 }, 32, 17, { ...WHITE, ...DARK, ...LIGHT("D0F0FF", "60B0FF", "1A3A6A"), Z: "FFFFFF" }, "06080C", ["L", "M", "N", "Z"],
  { grip: [8, 11], muzzle: [31, 8], kick: [0.3, 7], two: true }, (f) => {
    const g = K.grid(32, 17);
    wedge(g, 0, 6, 11, 6, 5, 11, "k"); slab(g, 5, 5, 20, 11, "a", { at: (x, y) => (y === 8 && x > 7 ? "k2" : "") });
    for (const [x0, y0, x1, y1] of [[20, 5, 25, 1], [20, 11, 25, 15], [21, 8, 23, 8]]) K.line(g, x0, y0, x1, y1, "k3");   // the claws
    disc(g, 26.5, 8.5, 3.4, (dx, dy, d) => { const a = Math.atan2(dy, dx) - f * Math.PI / 2; return d < 1.2 ? "Z" : Math.cos(a) > 0.5 ? "L" : d < 2.4 ? "M" : "N"; });   // the orb, its light turning
    const a = f * Math.PI / 2 + 0.6; K.put(g, 26.5 + Math.cos(a) * 4.6, 8.5 + Math.sin(a) * 4.6, "L");
    grip(g, 7, 12, 4, "k", { slant: 0.3 });
    return g; });

// ---- QUANTUM RIFLE -- a dark rifle with a second barrel that is only half there: it is, flickers, and is
// not.
gun({ path: "Content/Items/Weapons/Ranger/QuantumRifle", frames: 4, ticks: 8 }, 33, 15, { ...DARK, ...P4("q", "1A2A3A", "2A4A5A", "3E6A80", "5A94B0"), ...LIGHT("B0FFFF", "40E0F0", "1A5A6A") }, "060A0C", ["L", "M", "N"],
  { grip: [9, 10], muzzle: [32, 8], kick: [0.15, 4], two: true }, (f) => {
    const g = K.grid(33, 15);
    wedge(g, 0, 6, 9, 7, 5, 9, "k"); slab(g, 6, 5, 20, 9, "q"); slab(g, 20, 7, 31, 8, "k"); K.put(g, 32, 7, "q3");
    const ghost = ["L", "M", null, "N"][f];
    if (ghost) for (let x = 14; x <= 30; x++) if (f !== 3 || x % 2) { K.put(g, x, 2, ghost); if (x % 4 === 0) K.put(g, x, 3, ghost); }   // the ghost barrel
    K.put(g, 12, 7, "L");
    grip(g, 8, 10, 4, "k", { slant: 0.4 }); slab(g, 13, 10, 14, 13, "q");
    return g; });

// ---- SINGULARITY RIFLE -- a long violet-dark rifle with a black hole caught at its muzzle; the light round
// the hole turns.
gun({ path: "Content/Items/Weapons/Ranger/SingularityRifle", frames: 4, ticks: 6 }, 38, 16, { ...DARK, ...P4("n", "2A2240", "4A3E6A", "6E5E98", "9C8CC8"), x: "020104", ...LIGHT("FFE0FF", "C070FF", "4A2070") }, "040208", ["L", "M", "N"],
  { grip: [9, 10], muzzle: [37, 7], kick: [0.2, 5], two: true }, (f) => {
    const g = K.grid(38, 16);
    wedge(g, 0, 5, 9, 7, 4, 9, "k"); slab(g, 6, 4, 26, 9, "n"); slab(g, 26, 6, 30, 7, "k");
    disc(g, 33.5, 7, 3.4, (dx, dy, d) => { if (d < 2) return "x"; const a = Math.atan2(dy, dx) - f * Math.PI / 2; return Math.cos(a) > 0.6 ? "L" : Math.cos(a) > -0.2 ? "M" : "N"; });
    grip(g, 8, 10, 4, "k", { slant: 0.4 }); slab(g, 13, 10, 15, 13, "n");
    return g; });

// ---- STELLAR RAILGUN -- rails of night-blue set with stars like a constellation; the stars twinkle one
// by one.
gun({ path: "Content/Items/Weapons/Ranger/StellarRailgun", frames: 4, ticks: 9 }, 39, 13, { ...DARK, ...P4("k", "12141C", "282C36", "48505E", "929CB0"), ...BRASS, ...P4("n", "0C1234", "1A2860", "30469C", "7090F0"), ...LIGHT("FFFFFF", "C0D8FF", "5070B0") }, "040616", ["L", "M", "N"],
  { grip: [9, 8], muzzle: [38, 5], kick: [0.3, 8], two: true }, (f) => {
    const g = K.grid(39, 13);
    wedge(g, 0, 3, 8, 7, 3, 7, "n"); slab(g, 6, 3, 37, 7, "n", { at: (x, y) => (y === 5 && x > 14 ? "k1" : x === 20 || x === 30 ? "b3" : "") });
    const STARS = [[10, 4], [16, 3], [19, 6], [24, 4], [27, 6], [33, 3], [36, 5]];
    STARS.forEach(([x, y], i) => K.put(g, x, y, K.mod(i - f * 2, 7) === 0 ? "L" : K.mod(i - f * 2, 7) === 1 ? "M" : "N"));
    grip(g, 8, 8, 4, "k", { slant: 0.4 });
    return g; });

// ---- CELESTIAL BEAM -- white and gold, a halo standing at its muzzle; a star falls into the halo.
gun({ path: "Content/Items/Weapons/Ranger/CelestialBeam", frames: 4, ticks: 7 }, 36, 15, { ...WHITE, ...BRASS, ...DARK, ...LIGHT("FFFFFF", "FFE070", "8A6A20") }, "0C0A06", ["L", "M", "N"],
  { grip: [9, 10], muzzle: [35, 7], kick: [0.2, 5], two: true }, (f) => {
    const g = K.grid(36, 15);
    wedge(g, 0, 5, 9, 7, 5, 9, "a"); slab(g, 6, 5, 26, 9, "a", { at: (x, y) => (y === 7 ? "b3" : "") }); slab(g, 26, 6, 29, 8, "b");
    for (let i = 0; i < 20; i++) { const a = i / 20 * Math.PI * 2; K.put(g, 32 + Math.cos(a) * 1.6, 7 + Math.sin(a) * 5, Math.sin(a) < 0 ? "b4" : "b2"); }   // the halo, edge-on
    const STAR = [[34, 0], [33, 2], [32, 5], null][f]; if (STAR) { K.put(g, STAR[0], STAR[1], "L"); K.put(g, STAR[0] + 1, STAR[1] - 1, "M"); } else { K.put(g, 32, 7, "L"); K.put(g, 32, 6, "M"); K.put(g, 32, 8, "M"); }
    grip(g, 8, 10, 4, "k", { slant: 0.4 });
    return g; });

// ---- ANTIMATTER CANNON -- a heavy black cannon with a containment window in its flank, a drop of
// antimatter held in it: the drop turns itself inside out.
gun({ path: "Content/Items/Weapons/Ranger/AntimatterCannon", frames: 4, ticks: 7 }, 35, 17, { ...DARK, ...WHITE, x: "020104", ...LIGHT("FFC0F0", "FF50C0", "5A1848"), Z: "FFFFFF" }, "040206", ["L", "M", "N", "Z"],
  { grip: [9, 12], muzzle: [34, 8], kick: [0.3, 8], two: true }, (f) => {
    const g = K.grid(35, 17);
    wedge(g, 0, 6, 11, 7, 5, 12, "k"); slab(g, 6, 4, 27, 12, "k"); slab(g, 27, 6, 34, 10, "a", { at: (x) => (x === 30 ? "k2" : "") });
    slab(g, 11, 5, 21, 11, "a", { at: (x, y) => (x > 11 && x < 21 && y > 5 && y < 11 ? "x" : "") });   // the window
    const inv = f % 2 === 1;
    disc(g, 16.5, 8.5, f === 2 ? 2.8 : 2.2, (dx, dy, d) => (inv ? (d > 1.4 ? "L" : "x") : d < 1 ? "Z" : "M"));   // the drop, inside out
    grip(g, 8, 13, 4, "k", { slant: 0.3 });
    return g; });

// ---- ETERNIA REACTOR CANNON -- the last: twin barrels over twin reactor cores in a gold-trimmed white
// housing; the cores pulse and light runs the barrels.
gun({ path: "Content/Items/Weapons/Ranger/EterniaReactorCannon", frames: 4, ticks: 7 }, 37, 17, { ...WHITE, ...BRASS, ...DARK, ...LIGHT("E8FFFF", "60E0FF", "1A4A6A"), V: "C080FF", Z: "FFFFFF" }, "06080C", ["L", "M", "N", "V", "Z"],
  { grip: [9, 12], muzzle: [36, 8], kick: [0.3, 8], two: true }, (f) => {
    const g = K.grid(37, 17);
    wedge(g, 0, 6, 11, 7, 4, 12, "a"); slab(g, 6, 3, 22, 13, "a", { at: (x, y) => (y === 3 || y === 13 ? "b3" : "") });
    slab(g, 22, 4, 35, 6, "k"); slab(g, 22, 10, 35, 12, "k");                                 // the twin barrels
    for (let x = 23; x <= 34; x++) { K.put(g, x, 5, K.mod(x - f * 3, 6) < 2 ? "L" : "N"); K.put(g, x, 11, K.mod(x - f * 3 - 3, 6) < 2 ? "L" : "N"); }
    disc(g, 12, 6, f % 2 ? 2.2 : 1.7, (dx, dy, d) => (d < 0.9 ? "Z" : "M")); disc(g, 17, 10, f % 2 ? 1.7 : 2.2, (dx, dy, d) => (d < 0.9 ? "Z" : "V"));   // the twin cores
    slab(g, 35, 7, 36, 9, "b");
    grip(g, 8, 14, 3, "k", { slant: 0.3 });
    return g; });

module.exports = { name: "EnergyGuns", sprites };
