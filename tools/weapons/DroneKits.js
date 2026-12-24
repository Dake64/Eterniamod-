// THE TECH SUMMONER'S DRONE KITS redrawn (D-069, 2026-12-17): the seven drones, from the Scout to the
// Omega -- each its own hull, its own weapon and its own way of staying up (a rotor, side fans, a
// hover ring, jets, fins, a thruster), with the life WeaponAnimationSystem names. They face right,
// level, as HeldWeapon holds them.
"use strict";
const K = require("../weapon-kit.js");
const { P4, slab, wedge } = require("../weapon-ranged.js");

const sprites = [];
const art = (g, x, y, rows, map = {}) => rows.forEach((r, j) => [...r].forEach((c, i) => { if (c !== ".") K.put(g, x + i, y + j, map[c] || c); }));
const disc = (g, cx, cy, r, fn) => { for (let y = Math.floor(cy - r); y <= Math.ceil(cy + r); y++) for (let x = Math.floor(cx - r); x <= Math.ceil(cx + r); x++) { const dx = x + 0.5 - cx, dy = y + 0.5 - cy, d = Math.hypot(dx, dy); if (d <= r) { const k = fn(dx, dy, d); if (k) K.put(g, x, y, k); } } };
const shade = (m) => (dx, dy, d) => m + (dx + dy < -1.2 * d * 0.6 ? "4" : dx + dy < 0.4 ? "3" : dy > d * 0.5 ? "1" : "2");
const kit = (o, W, H, palette, dark, glow, draw) => sprites.push({ path: o.path, W, H, frames: o.frames, ticks: o.ticks, palette, dark, glow, draw });
const GREY = P4("g", "2E343E", "4E5664", "7A8494", "B0BAC8");
const DARK = P4("k", "12141A", "22262E", "363C48", "505866");

// SCOUT -- the first build: a small grey pod on a little rotor, a red camera eye at its nose that blinks.
kit({ path: "Content/Items/Weapons/Summoner/ScoutDroneKit", frames: 4, ticks: 5 }, 17, 14, { ...GREY, ...DARK, R: "FF3030", r: "7A1010", Z: "FFC0C0" }, "0A0C10", ["R", "Z"], (f) => {
  const g = K.grid(17, 14);
  disc(g, 8, 8.5, 4.6, shade("g"));                                                              // the pod
  slab(g, 3, 8, 13, 8, "k");                                                                     // its seam
  art(g, 12, 6, ["kk", "kR", "kk"]); K.put(g, 13, 7, ["R", "Z", "R", "r"][f]);                   // the camera eye, blinking
  art(g, 7, 2, ["k", "k"]);                                                                      // the rotor's mast
  const ROTOR = [["ggggggg"], [".ggggg."], ["..ggg.."], [".ggggg."]][f]; art(g, 4, 1, ROTOR, { g: "g4" });   // the rotor, spinning
  art(g, 6, 13, ["k...k"]);                                                                      // its feet
  return g; });

// REPEATER -- rapid fire: an olive body with an ammunition drum on its back, twin barrels out front, the
// muzzles flashing by turns; a fan at each side.
kit({ path: "Content/Items/Weapons/Summoner/RepeaterDroneKit", frames: 4, ticks: 4 }, 20, 14, { ...P4("o", "2A3418", "48582A", "6E8440", "9CB468"), ...DARK, ...P4("b", "5A3C14", "9A7028", "D0A040", "F8D888"), F: "FFF0A0", f: "FF9030" }, "0C1006", ["F", "f"], (f) => {
  const g = K.grid(20, 14);
  slab(g, 3, 5, 13, 10, "o"); wedge(g, 13, 5, 10, 15, 6, 9, "o");
  disc(g, 7.5, 4, 2.8, shade("b")); K.put(g, 7, 4, "b1"); K.put(g, 8, 3, "b1");                // the drum
  slab(g, 15, 6, 18, 6, "k"); slab(g, 15, 9, 18, 9, "k");                                      // twin barrels
  if (f % 2 === 0) { K.put(g, 19, 6, "F"); K.put(g, 19, 5, "f"); } else { K.put(g, 19, 9, "F"); K.put(g, 19, 10, "f"); }   // the muzzles, by turns
  const fan = f % 2 ? "k3" : "k2"; art(g, 1, 6, ["k", "f", "k"].map(() => "k"), { k: fan }); art(g, 0, 7, ["k"], { k: "k1" }); art(g, 4, 11, ["kk.kk"]);   // a side fan, the skids
  return g; });

// TESLA -- a copper coil round a charged ball on its back, two prongs at its nose and the spark jumping
// between them; a hover ring under it.
kit({ path: "Content/Items/Weapons/Summoner/TeslaDroneKit", frames: 4, ticks: 5 }, 18, 15, { ...GREY, ...DARK, ...P4("c", "4A2010", "7A3A1C", "B0602E", "E09A5C"), L: "F0FAFF", M: "80C8FF", N: "2A4A7A" }, "0A0C10", ["L", "M", "N"], (f) => {
  const g = K.grid(18, 15);
  slab(g, 3, 6, 12, 10, "g"); wedge(g, 12, 6, 10, 14, 7, 9, "g");
  disc(g, 7.5, 3.5, 2.6, (dx, dy, d) => (d < 1.4 ? (f === 3 ? "L" : "M") : "c" + (K.mod(Math.floor(dy + 3), 2) ? "3" : "2")));   // the coil round the ball
  art(g, 14, 5, ["ccc", "...", "...", "...", "ccc"], { c: "c3" });                             // the prongs
  const SP = [[[16, 6], [16, 7]], [[15, 7], [16, 8]], [[16, 8], [15, 9]], [[16, 6], [15, 7], [16, 8]]][f]; SP.forEach(([x, y], i) => K.put(g, x, y, i % 2 ? "M" : "L"));
  for (let x = 4; x <= 11; x++) K.put(g, x, 12, K.mod(x + f, 3) === 0 ? "M" : "N");             // the hover ring
  return g; });

// PLASMA -- a dark round hull, its core glowing hotter and hotter, a heavy cannon out front; a jet under
// it.
kit({ path: "Content/Items/Weapons/Summoner/PlasmaDroneKit", frames: 4, ticks: 6 }, 19, 15, { ...DARK, ...GREY, L: "FFF0FF", M: "FF70E0", N: "A02890", n: "4A1040", J: "70C0FF" }, "06060A", ["L", "M", "N", "n", "J"], (f) => {
  const g = K.grid(19, 15);
  disc(g, 7.5, 7.5, 5.6, shade("k"));
  disc(g, 7.5, 7.5, 2.4, (dx, dy, d) => (d < [0.6, 1.2, 1.8, 2.4][f] ? (d < 0.9 ? "L" : "M") : f === 0 ? "n" : "N"));   // the core, hotter and hotter
  slab(g, 13, 6, 17, 9, "g"); K.put(g, 18, 7, "g3"); K.put(g, 18, 8, "g2"); K.put(g, 17, 7, "N");   // the heavy cannon
  K.put(g, 7, 14, f % 2 ? "J" : "N"); K.put(g, 8, 14, "J");                                       // the jet
  return g; });

// RAIL -- a long hallowed body and two gold rails reaching far out front, a charge sliding down them;
// fins along its back.
kit({ path: "Content/Items/Weapons/Summoner/RailDroneKit", frames: 4, ticks: 5 }, 22, 14, { ...P4("a", "6A6A7A", "A0A0B4", "D0D0E0", "FFFFFF"), ...P4("y", "6A4A10", "A07818", "D8A830", "FFE080"), ...DARK, L: "E0FAFF", M: "80D0FF" }, "14141C", ["L", "M"], (f) => {
  const g = K.grid(22, 14);
  wedge(g, 1, 6, 10, 11, 5, 11, "a");
  art(g, 3, 3, ["a...a", "aa..aa"], { a: "a3" });                                               // the fins
  slab(g, 11, 5, 21, 5, "y"); slab(g, 11, 10, 21, 10, "y"); slab(g, 11, 7, 13, 8, "k");          // the rails
  const x = 13 + f * 2; for (const y of [6, 9]) K.put(g, x, y, "M"); K.put(g, x, 7, "L"); K.put(g, x, 8, "L");   // the charge, sliding
  return g; });

// MISSILE -- a chlorophyte body with two launch tubes; a missile leaves the upper one on a flame; a
// thruster behind it.
kit({ path: "Content/Items/Weapons/Summoner/MissileDroneKit", frames: 4, ticks: 6 }, 20, 15, { ...P4("c", "1A4A10", "2E7A1E", "4EAA30", "86DA5A"), ...DARK, ...P4("m", "6A6A70", "9A9AA4", "C8C8D0", "F0F0F8"), F: "FFE080", f: "FF8030", R: "FF4040" }, "081008", ["F", "f"], (f) => {
  const g = K.grid(20, 15);
  slab(g, 3, 6, 13, 11, "c"); wedge(g, 13, 6, 11, 15, 7, 10, "c");
  slab(g, 6, 2, 12, 4, "k"); slab(g, 6, 12, 12, 13, "k");                                       // the launch tubes
  const mx = [10, 13, 15, 0][f];
  if (mx) { art(g, mx, 3, ["mmmR"].map((r) => r), { m: "m3" }); K.put(g, mx - 1, 3, "F"); if (f > 1) K.put(g, mx - 2, 3, "f"); }   // the missile, leaving on a flame
  else { K.put(g, 12, 3, "R"); }
  K.put(g, 2, 8, "f"); K.put(g, 1, 9, f % 2 ? "F" : "f"); K.put(g, 2, 9, "F");                  // the thruster
  return g; });

// OMEGA -- the engineer's masterpiece: a sleek arrowhead of luminite, a stripe down its back, and a long
// cannon whose core charges cyan; a thruster flame behind.
kit({ path: "Content/Items/Weapons/Summoner/OmegaDroneKit", frames: 4, ticks: 5 }, 23, 15, { ...P4("l", "1E4A4A", "3A7A78", "60B0A8", "A0E8DC"), ...DARK, y: "F0D070", L: "E0FFFF", M: "60E8FF", N: "1A6A7A", F: "C0FFF8" }, "040A0A", ["L", "M", "N", "F", "y"], (f) => {
  const g = K.grid(23, 15);
  wedge(g, 1, 3, 12, 14, 6, 9, "l");                                                            // the arrowhead
  for (let x = 2; x <= 12; x++) K.put(g, x, 7, "y");                                            // its stripe
  slab(g, 14, 6, 21, 9, "k"); K.put(g, 22, 7, "k3"); K.put(g, 22, 8, "k2");
  for (let x = 15; x <= 20; x++) { const on = x - 15 <= f * 2; K.put(g, x, 7, on ? "M" : "N"); K.put(g, x, 8, on && x - 15 < f * 2 ? "L" : "N"); }   // the core, charging
  K.put(g, 0, 7, "F"); K.put(g, 0, 8, f % 2 ? "M" : "F");                                       // the thruster
  return g; });

module.exports = { name: "DroneKits", sprites };
