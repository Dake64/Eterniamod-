// THE LAB PROTOTYPES redrawn (D-069, 2026-12-17): the Ranger's experimental guns from the lab -- each its
// own half-finished object (bare coils, open rails, taped cables, hazard paint) with the life
// WeaponAnimationSystem names. Level, barrel right (tools/weapon-ranged.js); `held` in art pixels.
"use strict";
const K = require("../weapon-kit.js");
const { P4, slab, wedge, grip, guard } = require("../weapon-ranged.js");

const STEEL = P4("m", "2A2E36", "4A505C", "70788A", "A0A8B8");
const DARK = P4("k", "12141A", "22262E", "363C48", "505866");
const COPPER = P4("c", "4A2010", "7A3A1C", "B0602E", "E09A5C");
const HAZARD = P4("y", "6A5410", "B0901C", "E8C430", "FFE878");
const sprites = [];
const px = (g, list) => { for (const [x, y, k] of list) K.put(g, x, y, k); };
const disc = (g, cx, cy, r, fn) => { for (let y = Math.floor(cy - r); y <= Math.ceil(cy + r); y++) for (let x = Math.floor(cx - r); x <= Math.ceil(cx + r); x++) { const dx = x + 0.5 - cx, dy = y + 0.5 - cy, d = Math.hypot(dx, dy); if (d <= r) { const k = fn(dx, dy, d); if (k) K.put(g, x, y, k); } } };
const gun = (o, W, H, pal, dark, glow, held, draw) => sprites.push({ path: o.path, W, H, frames: o.frames, ticks: o.ticks, palette: pal, dark, glow, bare: ["e"], held, draw });
const LIGHT = (l, m, n) => ({ L: l, M: m, N: n });
const hazard = (x, y) => (K.mod(x + y, 4) < 2 ? "y3" : "k2");

// ---- COIL PISTOL -- a stubby steel pistol with three bare copper coils wound round its barrel; current
// runs from coil to coil.
gun({ path: "Content/Items/Weapons/Ranger/CoilPistol", frames: 4, ticks: 7 }, 21, 13, { ...STEEL, ...DARK, ...COPPER, ...LIGHT("C0F0FF", "60B0FF", "1A3A6A"), e: "D04020" }, "0A0A0E", ["L", "M"],
  { grip: [5, 8], muzzle: [20, 4], kick: [0.2, 3] }, (f) => {
    const g = K.grid(21, 13);
    slab(g, 2, 2, 9, 6, "m"); slab(g, 9, 3, 19, 5, "k"); K.put(g, 20, 4, "m3");
    [11, 14, 17].forEach((x, i) => { for (let y = 2; y <= 6; y++) K.put(g, x, y, i === f || (f === 3 && i === 0) ? (y === 4 ? "L" : "M") : y < 4 ? "c4" : y === 4 ? "c3" : "c2"); });   // the coils
    K.line(g, 6, 7, 10, 8, "e");                                                              // a taped cable
    grip(g, 4, 7, 5, "k", { slant: 0.5 }); guard(g, 6, 7, "m");
    return g; });

// ---- SPARK CARBINE -- a carbine ending in a fork of two prongs, a battery strapped on with tape; a spark
// jumps between the prongs.
gun({ path: "Content/Items/Weapons/Ranger/SparkCarbine", frames: 4, ticks: 6 }, 26, 12, { ...STEEL, ...DARK, ...COPPER, ...HAZARD, ...LIGHT("F0FAFF", "90D8FF", "2A4A7A"), t: "8A8A8A" }, "0A0A0E", ["L", "M"],
  { grip: [7, 8], muzzle: [25, 4], kick: [0.15, 3] }, (f) => {
    const g = K.grid(26, 12);
    wedge(g, 0, 3, 6, 5, 3, 6, "m"); slab(g, 5, 3, 16, 6, "m"); slab(g, 16, 4, 20, 5, "k");
    slab(g, 20, 2, 25, 2, "c"); slab(g, 20, 7, 25, 7, "c"); px(g, [[20, 3, "c2"], [20, 6, "c2"]]);   // the prongs
    slab(g, 9, 1, 13, 2, "y", { at: (x) => (x === 11 ? "t" : "") });                          // the taped battery
    const SPARK = [[[23, 4], [24, 5]], [[22, 3], [23, 4], [22, 5], [23, 6]], [[24, 3], [25, 4], [24, 5], [25, 6]], [[23, 5]]][f];
    SPARK.forEach(([x, y], i) => K.put(g, x, y, i % 2 ? "M" : "L"));
    grip(g, 6, 7, 5, "k", { slant: 0.4 });
    return g; });

// ---- ELECTROMAGNETIC RIFLE -- a long rifle with three red horseshoe magnets clamped on its barrel; the
// field wakes magnet by magnet, then all.
gun({ path: "Content/Items/Weapons/Ranger/ElectromagneticRifle", frames: 4, ticks: 7 }, 31, 13, { ...STEEL, ...DARK, ...P4("r", "5A0C10", "9A1A20", "D03A3A", "F07A70"), ...LIGHT("D0F8FF", "70C8FF", "2A4A7A") }, "0A0A0E", ["L", "M", "N"],
  { grip: [9, 8], muzzle: [30, 5], kick: [0.18, 5], two: true }, (f) => {
    const g = K.grid(31, 13);
    wedge(g, 0, 3, 8, 7, 3, 7, "m"); slab(g, 6, 3, 15, 7, "m"); slab(g, 15, 4, 29, 6, "k");
    [17, 21, 25].forEach((x, i) => { const on = i === f || f === 3; px(g, [[x, 2, "r4"], [x + 1, 2, "m4"], [x, 3, "r3"], [x + 1, 3, "m3"], [x, 7, "r2"], [x + 1, 7, "m2"], [x, 8, "r1"], [x + 1, 8, "m1"]]); if (on) { K.put(g, x + 2, 1, "M"); K.put(g, x + 2, 9, "M"); K.put(g, x, 5, "L"); } });   // the magnets
    for (let x = 16; x <= 28; x++) if (K.get(g, x, 5) !== "L") K.put(g, x, 5, "N");
    grip(g, 8, 8, 5, "k", { slant: 0.4 }); guard(g, 10, 8, "m");
    return g; });

// ---- EXPERIMENTAL PHOTON RIFLE -- a glass tube for a barrel, a prism set behind it; photons run the tube
// and the prism's colours turn.
gun({ path: "Content/Items/Weapons/Ranger/ExperimentalPhotonRifle", frames: 4, ticks: 6 }, 32, 13, { ...STEEL, ...DARK, g: "B8D8E8", h: "E8F8FF", A: "FF6060", B: "60FF80", C: "6080FF", D: "FFE060", L: "FFFFFF", M: "C0E0FF" }, "0A0A0E", ["A", "B", "C", "D", "L", "M"],
  { grip: [9, 8], muzzle: [31, 5], kick: [0.15, 4], two: true }, (f) => {
    const g = K.grid(32, 13);
    wedge(g, 0, 3, 8, 7, 3, 7, "m"); slab(g, 6, 3, 14, 7, "m"); slab(g, 28, 3, 31, 7, "k");
    for (let x = 14; x <= 27; x++) { K.put(g, x, 3, "h"); K.put(g, x, 7, "g"); for (let y = 4; y <= 6; y++) K.put(g, x, y, K.mod(x - f * 3, 7) === 0 && y === 5 ? "L" : K.mod(x - f * 3 - 1, 7) === 0 && y === 5 ? "M" : "g"); }   // the glass tube
    const COL = ["A", "B", "C", "D"];
    px(g, [[9, 0, COL[f]], [8, 1, COL[(f + 1) % 4]], [9, 1, "h"], [10, 1, COL[(f + 2) % 4]], [7, 2, COL[(f + 3) % 4]], [8, 2, "h"], [9, 2, "h"], [10, 2, "h"], [11, 2, COL[f]]]);   // the prism
    grip(g, 8, 8, 5, "k", { slant: 0.4 });
    return g; });

// ---- EXPERIMENTAL PLASMA SHOTGUN -- a scratched shotgun with a glass canister of plasma bolted on top;
// the plasma bubbles.
gun({ path: "Content/Items/Weapons/Ranger/ExperimentalPlasmaShotgun", frames: 4, ticks: 7 }, 29, 14, { ...STEEL, ...DARK, ...COPPER, ...LIGHT("FFB0FF", "E050E0", "5A1A5A"), g: "C8D8E0" }, "0A080E", ["L", "M", "N"],
  { grip: [8, 9], muzzle: [28, 6], kick: [0.35, 7], two: true }, (f) => {
    const g = K.grid(29, 14);
    wedge(g, 0, 5, 9, 7, 4, 8, "m"); slab(g, 6, 4, 18, 8, "m"); slab(g, 18, 5, 27, 6, "k"); slab(g, 18, 7, 25, 7, "k"); K.put(g, 28, 5, "m3"); K.put(g, 28, 6, "m2");
    slab(g, 9, 0, 15, 3, "c", { at: (x, y) => (x > 9 && x < 15 && y > 0 && y < 3 ? "N" : "") }); // the canister
    const BUB = [[[11, 2]], [[12, 1], [13, 2]], [[13, 1], [10, 2]], [[11, 1], [14, 2]]][f]; BUB.forEach(([x, y], i) => K.put(g, x, y, i ? "M" : "L"));
    grip(g, 7, 9, 5, "k", { slant: 0.4 }); slab(g, 19, 9, 23, 10, "k");
    return g; });

// ---- PULSE LAUNCHER -- an olive launcher with a short fat tube and three rounds racked on its side; the
// rounds glow in turn.
gun({ path: "Content/Items/Weapons/Ranger/PulseLauncher", frames: 4, ticks: 8 }, 28, 15, { ...DARK, ...HAZARD, ...P4("o", "2A3424", "4A5A3A", "6E8456", "9CB47E"), ...LIGHT("E0FF90", "A0E040", "3A5010") }, "080A06", ["L", "M", "N"],
  { grip: [8, 10], muzzle: [27, 5], kick: [0.3, 7], two: true }, (f) => {
    const g = K.grid(28, 15);
    wedge(g, 0, 4, 9, 6, 3, 9, "o"); slab(g, 6, 2, 26, 8, "o", { at: (x, y) => (y === 2 && x > 18 ? hazard(x, y) : "") });
    for (let y = 3; y <= 7; y++) K.put(g, 27, y, "k2");
    for (let i = 0; i < 3; i++) { const x = 10 + i * 4; slab(g, x, 9, x + 2, 11, "o"); K.put(g, x + 1, 12, i === f || f === 3 ? "L" : "N"); K.put(g, x + 1, 11, i === f ? "M" : "o2"); }   // the rounds
    grip(g, 7, 9, 5, "k", { slant: 0.3 });
    return g; });

// ---- RAILGUN PROTOTYPE -- two rails held open on bare struts, cables looping under them; the charge
// creeps between the rails.
gun({ path: "Content/Items/Weapons/Ranger/RailgunPrototype", frames: 4, ticks: 8 }, 35, 13, { ...STEEL, ...DARK, ...HAZARD, ...LIGHT("C0F0FF", "50A0F0", "1A3A6A"), e: "3070D0" }, "0A0A0E", ["L", "M", "N"],
  { grip: [9, 8], muzzle: [34, 5], kick: [0.3, 8], two: true }, (f) => {
    const g = K.grid(35, 13);
    wedge(g, 0, 3, 8, 7, 3, 7, "m"); slab(g, 6, 3, 15, 7, "m", { at: (x, y) => (y === 7 ? hazard(x, y) : "") });
    slab(g, 15, 2, 33, 2, "m"); slab(g, 15, 8, 33, 8, "m");                                   // the open rails
    for (const x of [18, 24, 30]) for (let y = 3; y <= 7; y++) K.put(g, x, y, y === 5 ? "k2" : "k1");   // its struts
    const n = 3 + f * 4; for (let x = 16; x < 16 + n && x <= 33; x++) if (K.get(g, x, 5) !== "k2") K.put(g, x, 5, x === 15 + n ? "L" : "M");   // the charge creeping
    K.line(g, 16, 9, 20, 10, "e"); K.line(g, 20, 10, 24, 9, "e");                              // a cable loop
    grip(g, 8, 8, 5, "k", { slant: 0.4 });
    return g; });

// ---- TESLA REPEATER -- a brass-and-steel repeater with a tesla sphere on a post above it; the sphere
// throws arcs.
gun({ path: "Content/Items/Weapons/Ranger/TeslaRepeater", frames: 4, ticks: 6 }, 27, 14, { ...STEEL, ...DARK, ...COPPER, ...P4("b", "5A3C14", "9A7028", "D0A040", "F8D888"), ...LIGHT("F0FAFF", "90D0FF", "2A4A7A") }, "0A0A0E", ["L", "M"],
  { grip: [7, 10], muzzle: [26, 7], kick: [0.15, 3] }, (f) => {
    const g = K.grid(27, 14);
    wedge(g, 0, 6, 9, 5, 5, 9, "m"); slab(g, 5, 5, 17, 9, "b"); slab(g, 17, 6, 25, 8, "m"); K.put(g, 26, 7, "m3");
    K.put(g, 11, 4, "c3"); K.put(g, 11, 3, "c2");
    disc(g, 11.5, 1.8, 1.9, (dx, dy, d) => "m" + (dx + dy < 0 ? "4" : "2"));                 // the sphere
    const ARC = [[[14, 1], [15, 0]], [[8, 0], [7, 1]], [[14, 2], [15, 3], [16, 2]], [[9, 3], [8, 4]]][f]; ARC.forEach(([x, y], i) => K.put(g, x, y, i % 2 ? "M" : "L"));
    grip(g, 6, 10, 4, "k", { slant: 0.4 }); slab(g, 12, 10, 13, 12, "b");
    return g; });

// ---- UNSTABLE PLASMA CANNON -- a bulky cannon in hazard paint with a cracked window into its plasma; the
// window flickers and plasma drips from the crack.
gun({ path: "Content/Items/Weapons/Ranger/UnstablePlasmaCannon", frames: 4, ticks: 9 }, 33, 16, { ...STEEL, ...DARK, ...HAZARD, ...LIGHT("FFD0FF", "E060F0", "5A1A60"), ...P4("g", "5A6874", "8A9CA8", "B0C0CC", "D8E8F0") }, "0A080E", ["L", "M", "N"],
  { grip: [9, 11], muzzle: [32, 7], kick: [0.35, 8], two: true }, (f) => {
    const g = K.grid(33, 16);
    wedge(g, 0, 5, 10, 7, 4, 11, "m"); slab(g, 6, 3, 25, 11, "m", { at: (x, y) => (y === 3 || y === 11 ? hazard(x, y) : "") });
    slab(g, 25, 5, 31, 9, "k"); for (let y = 5; y <= 9; y++) K.put(g, 32, y, "m2");
    const lit = ["M", "L", "N", "M"][f];
    slab(g, 11, 5, 20, 9, "g", { at: (x, y) => (x > 11 && x < 20 && y > 5 && y < 9 ? lit : "") });   // the window
    px(g, [[14, 6, "g1"], [15, 7, "g1"], [16, 7, "g1"], [17, 8, "g1"]]);                            // its crack
    const d = [0, 12, 13, 14][f]; if (d) K.put(g, 17, d, d === 12 ? "M" : "N");                // plasma drips
    grip(g, 8, 12, 4, "k", { slant: 0.3 });
    return g; });

module.exports = { name: "LabGuns", sprites };
