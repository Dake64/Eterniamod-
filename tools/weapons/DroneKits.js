// THE TECH SUMMONER'S DRONES, drawn a second time (D-078, 2026-12-25): the seven kits, the seven machines they build, and the
// warship the Omegas join into. Each machine has the body of its trade -- an eye with a lamp, a gunship, a walking coil, a fat
// bomber, a rifle that flies, a rocket battery, a wedge of a warship -- and each kit is the thing you build it from: a lamp, a
// drum of rounds, a coil, a bomb in its cradle, a rifle's case, a rocket pod, a table with the ship in light over it.
// What they fire is drawn by the code.
//
// On a flat sheet: u to the right, v down, light from the top left; everything faces right.
"use strict";
const F = require("../weapon-forge.js");
const { ramp, clamp, mod } = F;
const TAU = Math.PI * 2;
const sprites = [];

const icon = (at, palette, o, draw) => sprites.push({ ...at, palette, dark: o.dark, glow: o.glow || "", bare: o.bare || [],
  draw: (f) => { const s = F.flat(at.W, at.H, palette); draw(s, f); return s.g; } });
const body = icon;
const free = (s, list, k) => { for (const [x, y, own] of list) s.dot(x + 0.5, y + 0.5, own || k, { free: true }); };
// a rotor seen from the side, its blades passing: whole, half, a sliver, half
const rotor = (s, x, y, r, f, m = "h") => { const w = r * [1, 0.72, 0.3, 0.72][f]; s.stroke([[x - w, y], [x + w, y]], (j, n) => (j < n * 0.28 || j > n * 0.72 ? m + "3" : m + "4"), { free: true }); if (f === 2) { s.dot(x - r, y, m + "3", { free: true }); s.dot(x + r - 1, y, m + "3", { free: true }); } s.dot(x, y + 1, m + "2", { free: true }); };
const rings = (m, b, turn = 3, w = 1) => ({ t, tone }) => (mod(t, turn) < w ? b : m) + tone;

const STEEL = ["262C42", "4A5470", "7C88A4", "B4BECE", "F0F4F6"];
const DARK = ["10121C", "262A3A", "424A5E", "6A7488", "A0AABA"];
const GOLD = ["5C2C1A", "9A6020", "D8982E", "F8D05A", "FFF4B4"];
const COPPER = ["40160E", "7C341C", "BE6A34", "EEA260", "FFDCA8"];
const OLIVE = ["1E2A20", "3C5030", "647C40", "98AC5A", "D4DC94"];
const WHITE = ["3C3E5C", "78809C", "B4BCCC", "E4E8EA", "FFFFFF"];
const HAZARD = ["5E1E18", "A8381E", "E86A28", "FFA84A", "FFE09C"];
const NAVY = ["161A40", "2A3474", "4658A8", "7C94D8", "BED0F8"];

// ---- SCOUT -- the kit is the lamp itself, a big handled searchlight; the drone, an eye that flies with that lamp for a pupil.
{ const pal = { ...ramp("h", STEEL), ...ramp("k", DARK), ...ramp("y", GOLD), l: "2C9CB8", L: "7CECF8", e: "F4FFFF", R: "FF4A3C", r: "7A1C1C" };
  icon({ path: "Content/Items/Weapons/Summoner/ScoutDroneKit", W: 24, H: 18, frames: 4, ticks: 5 }, pal, { dark: "0A0E18", glow: ["L", "e", "R"], bare: ["e"] }, (s, f) => {
    s.tube([[5, 8], [5.6, 3.2], [11.6, 2.4], [14.6, 6]], 1.1, "k");                                         // its handle
    s.tube([[3.4, 10], [15, 10]], [[0, 2.4], [6, 2.6], [8, 2.9], [12, 5]], rings("h", "k", 5.4, 1.2));
    s.tube([[15.6, 10], [19, 10]], [[0, 5.4], [3, 6.6]], "y");
    s.oval(20, 10, 2.6, 6.2, ({ m }) => (m > 0.82 ? "l" : m < 0.34 + 0.12 * [0, 1, 2, 1][f] ? "e" : "L"));
    s.ball(3, 10, 2.4, "k"); s.dot(7.5, 8.5, ["R", "r", "r", "R"][f]);
    s.tube([[7, 13.4], [6.4, 16.6]], 1.3, "k");
    s.dot(7.5, 9.5, ["R", "r", "r", "R"][f]); s.stroke([[20.4, 6 + f * 2], [22, 5.4 + f * 2]], "e"); free(s, [[23, [4, 6, 13, 9][f]], [22, [15, 2, 3, 16][f]]], "e");
  });
  body({ path: "Content/Projectiles/Summoner/ScoutDrone", W: 21, H: 19, frames: 4 }, pal, { dark: "0A0E18", bare: ["e", "h3", "h4"] }, (s, f) => {
    for (const x of [4, 14]) { s.tube([[9.4, 9], [x, 4]], 0.8, "k"); rotor(s, x, 2.4, 3.6, (f + (x > 9 ? 2 : 0)) % 4); }
    s.tube([[7, 14], [5.4, 17.4]], 0.6, "k"); s.tube([[11.4, 14.4], [12, 17.6]], 0.6, "k");
    s.ball(9.4, 10.6, 5.4, ({ u, tone }) => (Math.abs(u - 5.8) < 0.6 ? "k" : "h") + tone);
    s.oval(13, 10.8, 3.6, 4, "y"); s.oval(13.9, 10.8, 2.6, 3, ({ m }) => (m > 0.8 ? "l" : m < 0.4 ? "e" : "L"));
    s.dot(14.5, 10.5, "k1"); s.dot(14.5, 11.5, "k1");
    s.tube([[4.4, 9], [1.4, 6.4]], 0.5, "h"); s.dot(1, 6, ["R", "r", "R", "r"][f], { free: true });
  }); }

// ---- REPEATER -- the kit is a drum of rounds with twin barrels on it; the drone, a gunship: a glass nose, a tail with its own
// little rotor, the drum under its belly and the two barrels ahead.
{ const pal = { ...ramp("o", OLIVE), ...ramp("k", DARK), ...ramp("y", GOLD), ...ramp("h", STEEL), g: "2E6A7A", G: "9CE8E0", F: "FFD860", e: "FFFCDC" };
  icon({ path: "Content/Items/Weapons/Summoner/RepeaterDroneKit", W: 28, H: 18, frames: 4, ticks: 4 }, pal, { dark: "0A0E10", glow: ["F", "e"], bare: ["F", "e"] }, (s, f) => {
    for (const [v, k] of [[6.4, 0], [11, 1]]) { const q = f % 2 === k ? 1 : 0; s.tube([[13, v], [24.4 - q, v]], 1.5, rings("k", "h", 4, 1)); s.ball(24.4 - q, v, 1.9, "k"); if (q) { s.dot(26.5, v, "e", { free: true }); s.dot(27.5, v, "F", { free: true }); s.dot(26.5, v - 1, "F", { free: true }); s.dot(26.5, v + 1, "F", { free: true }); } }
    s.plate([[13, 3.4], [17, 4.4], [17, 13], [13, 14]], "o", { face: 3 });
    s.ball(8.4, 9, 7.2, ({ m, tone }) => (m > 0.84 ? "o" : "k") + tone, { bulge: 0.7 });
    for (let i = 0; i < 8; i++) { const a = (i / 8) * TAU + (f / 4) * (TAU / 8); s.ball(8.4 + Math.cos(a) * 4.4, 9 + Math.sin(a) * 4.4, 1.25, "y", { ink: 3 }); }          // the rounds, going round
    s.ball(8.4, 9, 1.7, "h");
    s.tube([[14.6, 13.6], [13.6, 17]], 1.4, "k");
  });
  body({ path: "Content/Projectiles/Summoner/RepeaterDrone", W: 31, H: 21, frames: 4 }, pal, { dark: "0A0E10", bare: ["F", "e", "h3", "h4"] }, (s, f) => {
    s.tube([[13, 8.4], [2.6, 6.4]], [[0, 2], [11, 0.9]], "o"); s.plate([[1, 2.4], [3.4, 3.4], [4.6, 7.4], [1.8, 8]], "o", { face: 4 });
    s.stroke(f % 2 ? [[2.5, 1.5], [2.5, 8.5]] : [[0.5, 5.5], [5.5, 5.5]], "h4", { free: true }); s.dot(2.5, 5.5, "k1");
    s.tube([[14.6, 6], [14.6, 2.6]], 0.8, "k"); rotor(s, 15, 1.5, 11, f);
    for (const [v, k] of [[13.4, 0], [16.4, 1]]) { const q = f % 2 === k ? 1 : 0; s.tube([[16, v], [26.6 - q, v]], 0.95, "k"); s.ball(26.6 - q, v, 1.3, "k"); if (q) { s.dot(29, v, "e", { free: true }); s.dot(30, v, "F", { free: true }); } }
    s.tube([[11, 9.4], [20.6, 10]], [[0, 4.4], [10, 4.2]], ({ u, tone }) => (Math.abs(u - 14.6) < 0.6 ? "y" : "o") + tone);
    s.oval(21.4, 9.2, 3.7, 3.4, ({ du, dv, tone }) => (du + dv < -0.35 ? "G" : tone < 2 ? "k2" : "g"));       // the glass
    s.ball(13.6, 15.4, 3.4, ({ m, tone }) => (m < 0.4 ? "h" : m > 0.86 ? "k" : "y") + tone, { bulge: 0.8 });
    s.stroke([[8, 14.4], [6.4, 18.4], [18, 19.4]], "k3", { free: true });
  }); }

// ---- TESLA -- the kit is a hand coil: a grip, turns of copper and a ball on top; the drone, that coil on a ring of its own that
// keeps it up, crackling at the ball.
{ const pal = { ...ramp("c", COPPER), ...ramp("k", DARK), ...ramp("h", STEEL), n: "3468D0", M: "74C0FF", e: "F4FCFF" };
  const spark = (s, x, y, r, f, list) => { for (const [a, l] of list[f]) { const c = Math.cos(a), d = Math.sin(a); s.stroke([[x + c * r, y + d * r], [x + c * (r + l * 0.5) - d * 1.2, y + d * (r + l * 0.5) + c * 1.2], [x + c * (r + l), y + d * (r + l)]], (j, n) => (j < n * 0.6 ? "e" : "M"), { free: true }); } };
  icon({ path: "Content/Items/Weapons/Summoner/TeslaDroneKit", W: 24, H: 20, frames: 4, ticks: 5 }, pal, { dark: "0A0C1A", glow: ["n", "M", "e"], bare: ["M", "e"] }, (s, f) => {
    s.tube([[1.8, 12], [8, 12]], 2.4, rings("k", "h", 2.6, 0.8)); s.tube([[8, 14], [6.6, 18.4]], 1.6, "k");
    s.tube([[7.6, 7], [7.6, 17]], 1.6, "h");
    s.tube([[9, 12], [17, 12]], [[0, 5.4], [8, 3.4]], ({ t, d, tone }) => (mod(t + d * 0.12, 2) < 0.75 ? "c1" : "c" + tone));
    s.tube([[17.4, 9], [17.4, 15]], 1, "h");
    s.ball(20, 12, 2.9, ({ m, tone }) => (m < 0.5 ? "e" : m < 0.8 ? "M" : "n"));
    spark(s, 20, 12, 3, f, [[[-1.4, 6], [0.5, 3]], [[1.3, 5], [-0.6, 3]], [[-2, 6.4], [0.2, 3]], [[1.8, 5], [-1, 4]]]);
  });
  body({ path: "Content/Projectiles/Summoner/TeslaDrone", W: 22, H: 26, frames: 4 }, pal, { dark: "0A0C1A", bare: ["M", "e"] }, (s, f) => {
    s.ball(11, 21, 9, ({ u, v }) => { const q = Math.abs(v - 21.4 - (f % 2 ? 1 : 0)); return q < 0.5 && Math.abs(u - 11) < 7 ? (mod(u + f * 2, 4) < 2 ? "M" : "n") : ""; }, { ink: 0 });
    s.oval(11, 18.8, 9, 2.8, "h"); s.oval(11, 18, 5.4, 1.4, () => "k2", { ink: 0 });                        // the ring that keeps it up
    for (const x of [3.4, 18.6]) { s.ball(x, 18.6, 1.9, "k"); s.dot(x, 18.6, f % 2 ? "M" : "e"); }
    s.tube([[11, 18.6], [11, 8.6]], [[0, 4.6], [10, 2.7]], ({ t, d, tone }) => (mod(t + d * 0.14, 2) < 0.75 ? "c1" : "c" + tone));
    s.tube([[7.6, 8.4], [14.4, 8.4]], 0.9, "h");
    s.ball(11, 5, 3.5, ({ du, dv, m, tone }) => (m < 0.42 ? "e" : tone > 3 ? "M" : m > 0.86 ? "k3" : "n"));
    spark(s, 11, 5, 3.6, f, [[[-0.4, 5], [2.6, 4]], [[0.3, 5], [-2.6, 4.6]], [[-0.8, 4], [3, 5]], [[0.6, 5], [-2.9, 4]]]);
  }); }

// ---- PLASMA -- the kit is a bomb lying in its cradle, a window on what is in it; the drone, a fat bomber with its bay open and the
// next one glowing inside.
{ const pal = { ...ramp("k", DARK), ...ramp("w", WHITE), ...ramp("h", STEEL), ...ramp("p", ["3A0E4C", "7A1E84", "C63CB4", "F67CD8", "FFD4F4"]), e: "FFF6FF", J: "7CC8FF" };
  icon({ path: "Content/Items/Weapons/Summoner/PlasmaDroneKit", W: 26, H: 20, frames: 4, ticks: 6 }, pal, { dark: "0E0818", glow: ["p3", "p4", "p5", "e"], bare: ["e"] }, (s, f) => {
    s.plate([[1.6, 2.4], [7.4, 6], [7.4, 14], [1.6, 17.4], [3.4, 10]], "h", { face: 3 }); s.stroke([[2, 9.8], [7.4, 9.8]], "h5");
    s.tube([[7, 9.8], [18.6, 9.8]], [[0, 3.4], [4, 6], [10, 6], [12, 5]], ({ t, tone }) => (Math.abs(t - 11) < 0.7 ? "k" : "w") + tone);
    s.oval(20, 9.8, 4.6, 4.8, "k");
    s.oval(12.4, 9.4, 3.6, 3.4, ({ m, du, dv }) => { const q = m + 0.16 * Math.sin(Math.atan2(dv, du) * 3 + f * TAU / 4); return m > 0.86 ? "k1" : q < 0.34 ? "e" : q < 0.55 ? "p5" : q < 0.75 ? "p4" : "p3"; });
    for (const x of [8, 17]) s.tube([[x - 2, 18.4], [x, 14.6], [x + 2, 18.4]], 1, "k"); s.tube([[4, 18.4], [21.6, 18.4]], 1, "h");
  });
  body({ path: "Content/Projectiles/Summoner/PlasmaDrone", W: 32, H: 21, frames: 4 }, pal, { dark: "0E0818", bare: ["e", "J"] }, (s, f) => {
    const j = [2, 3.4, 2.6, 4][f];
    s.tube([[4.6, 9.4], [4.4 - j, 9.4]], [[0, 2], [j, 0.4]], ({ t }) => (t < j * 0.4 ? "e" : "J"));
    s.plate([[3.6, 1], [7.4, 1.6], [10.4, 7], [4.6, 7.6]], "h", { face: 4 });                                  // the tail
    s.tube([[7, 9], [15, 9.4], [24, 9.4]], [[0, 3.4], [6, 6.2], [14, 6.2], [17, 5.2]], ({ u, tone }) => (Math.abs(u - 20.6) < 0.6 ? "k" : "w") + tone);   // the belly
    s.oval(25.4, 8.6, 4.4, 4.4, ({ du, dv, tone }) => (du + dv < -0.4 ? "J" : "k" + clamp(tone, 1, 4)));          // its glass
    s.plate([[9.4, 11.8], [20, 11.8], [18.4, 17], [11, 17]], "k", { face: 1, bevel: 0.8 });                       // the bay, open
    s.oval(14.8, 15 + [0, 0.4, 0.8, 0.4][f], 3.8, 3, ({ m }) => (m < 0.4 ? "e" : m < 0.7 ? "p5" : m < 0.9 ? "p4" : "p3"), { ink: 0 });
    s.plate([[8.4, 12.4], [10, 12], [9.6, 18.6], [7.8, 18]], "h", { face: 3, bevel: 0.7 }); s.plate([[19.6, 12], [21.2, 12.4], [21.6, 18], [19.8, 18.6]], "h", { face: 3, bevel: 0.7 });
    s.plate([[10, 7.6], [19, 7.6], [14, 11], [5, 11]], "h", { face: 4 }); s.tube([[9.6, 10.6], [15, 10.6]], 1.6, "k"); s.dot(16.5, 10.6, "p5");        // the near wing and its engine
  }); }

// ---- RAIL -- the kit is a stock, a scope and two bare rails with a charge running between them; the drone, the rifle: all barrel, a glass on top
// and two small jets behind to hold it still.
{ const pal = { ...ramp("w", WHITE), ...ramp("k", DARK), ...ramp("n", NAVY), ...ramp("y", GOLD), M: "7CB4FF", e: "F6FAFF", R: "FF4860", r: "7A1C34" };
  icon({ path: "Content/Items/Weapons/Summoner/RailDroneKit", W: 32, H: 15, frames: 4, ticks: 5 }, pal, { dark: "0A0C1E", glow: ["M", "e", "R"], bare: ["M", "e"] }, (s, f) => {
    s.plate([[1.4, 8], [4, 5.4], [11.4, 5.4], [13, 7.4], [13, 12], [5.6, 13.6], [1.4, 12.6]], "n", { face: 3 }); s.stroke([[4, 9.8], [10, 9.8]], "n5");   // the stock
    s.tube([[12, 6.5], [30.6, 6.5]], 0.95, "w"); s.tube([[12, 11.5], [30.6, 11.5]], 0.95, "w");                      // the two rails
    for (const v of [6, 12]) s.tube([[14, v], [18, v]], 1.3, "k");
    const c = 14 + f * 4.2; for (const v of [8.5, 9.5]) s.stroke([[13.5, v], [29.5, v]], (j) => (Math.abs(j + 13.5 - c) < 1.6 ? "e" : Math.abs(j + 13.5 - c) < 3 ? "M" : "n1"), { free: true });
    s.tube([[6, 2.6], [15, 2.6]], [[0, 1.7], [6, 1.5], [9, 2.1]], "k"); s.dot(15.6, 2.6, ["R", "r", "R", "R"][f]); s.tube([[9, 4], [9, 5.6]], 0.7, "y"); s.tube([[8, 13], [7, 14.6]], 1.1, "k");
  });
  body({ path: "Content/Projectiles/Summoner/RailDrone", W: 32, H: 17, frames: 4 }, pal, { dark: "0A0C1E", bare: ["M", "e"] }, (s, f) => {
    const j = [1.4, 3, 2, 3.6][f];
    for (const v of [6.4, 11.4]) { s.tube([[4.4, v], [4 - j, v]], [[0, 1.2], [j, 0.3]], ({ t }) => (t < j * 0.4 ? "e" : "M")); s.tube([[3.6, v], [8, v]], 1.6, "k"); }
    s.plate([[6, 5.6], [10, 1.4], [12.6, 1.4], [12, 6]], "n", { face: 3 }); s.plate([[6.4, 12], [11, 12.4], [11, 16], [8.6, 16]], "n", { face: 2 });
    s.tube([[14, 9], [30, 9]], [[0, 1.8], [10, 1.4], [16, 1.4]], rings("w", "k", 5, 0.9)); s.plate([[27, 6.6], [30.6, 6.6], [30.6, 11.4], [27, 11.4]], "k", { face: 3, bevel: 0.8 }); s.stroke([[28, 9], [30, 9]], f % 2 ? "e" : "M");
    s.tube([[7, 9], [17.4, 9]], [[0, 3.6], [8, 3.2], [11, 2.1]], ({ t, tone }) => (Math.abs(t - 7) < 0.6 ? "y" : "n") + tone);
    s.tube([[11.4, 3], [19, 3]], [[0, 1.6], [5, 1.4], [8, 2]], "k"); s.dot(19.6, 3, "R"); s.dot(18.6, 2.4, ["R", "r", "R", "r"][f]); s.tube([[14, 4.6], [14, 6.4]], 0.7, "y");
    s.stroke([[9, 8], [13, 8]], "n5"); s.stroke([[16 + f * 3, 9], [18 + f * 3, 9]], "M");                            // the charge, going up the barrel
  }); }

// ---- MISSILE -- the kit is a rocket pod for the shoulder, three warheads looking out; the drone, a battery with four on each side
// of its lid, hanging from two rotors.
{ const pal = { ...ramp("o", ["1E2C2A", "34504A", "588072", "8CB49A", "CCE4C0"]), ...ramp("k", DARK), ...ramp("r", HAZARD), ...ramp("h", STEEL), ...ramp("w", WHITE), R: "FF5038", x: "701C18" };
  const head = (s, x, y, r) => { s.oval(x, y, r * 1.5, r, "r"); s.dot(x - 0.6, y - 0.6, "r5"); };
  icon({ path: "Content/Items/Weapons/Summoner/MissileDroneKit", W: 27, H: 20, frames: 4, ticks: 6 }, pal, { dark: "0A1212", glow: ["R"], bare: [] }, (s, f) => {
    s.tube([[9, 14], [7.4, 19]], 1.4, "k");
    for (const [v, k] of [[3.4, 0], [9.4, 1], [15.4, 2]]) {                                               // three long rockets, each with its own tube
      const q = [[0, 1, 0, 0], [0, 0, 1, 0], [0, 0, 0, 1]][k][f] * 1.4;
      s.tube([[1.4, v], [6, v]], [[0, 1.9], [4, 1.3]], "k");
      s.tube([[14, v], [20.6 + q, v]], 1.3, ({ t, tone }) => (Math.abs(t - 4) < 0.7 ? "r" : "w") + tone); head(s, 22.4 + q, v, 1.45);
    }
    s.plate([[4.4, 3], [6.4, 1.2], [13.4, 1.2], [15.4, 3], [15.4, 15.8], [13.4, 17.6], [6.4, 17.6], [4.4, 15.8]], "o", { bevel: 1.3, face: ({ u, v }) => (v > 12.6 && v < 15.2 ? (mod(u + v, 4) < 2 ? "r4" : "k1") : "o3") });
    s.plate([[6.4, 4], [13.4, 4], [13.4, 11.2], [6.4, 11.2]], "o", { face: 4, bevel: 0.8 }); s.stroke([[8, 6.5], [11, 6.5]], "o2");
    s.dot(9, 9, f % 2 ? "x" : "R"); s.dot(11, 9, f % 2 ? "R" : "x");
  });
  body({ path: "Content/Projectiles/Summoner/MissileDrone", W: 30, H: 24, frames: 4 }, pal, { dark: "0A1212", bare: ["h3", "h4"] }, (s, f) => {
    for (const x of [6, 21]) { s.tube([[x, 7], [x, 3]], 0.9, "k"); rotor(s, x, 2, 6, (f + (x > 9 ? 1 : 0)) % 4); }
    s.tube([[8, 19], [5.6, 22.6], [3, 22.6]], 0.8, "k"); s.tube([[18, 19], [20, 22.6], [23, 22.6]], 0.8, "k");
    for (const v of [9.6, 13, 16.4]) { s.tube([[20, v], [23.6, v]], 1.4, "w"); head(s, 25.4, v, 1.5); }
    s.plate([[2.4, 8], [5.4, 5.6], [20, 5.6], [22.6, 7.4], [22.6, 18.4], [20, 20], [5.4, 20], [2.4, 17]], "o", { bevel: 1.4, face: ({ u, v }) => (v > 15 && v < 17.6 ? (mod(u + v, 4) < 2 ? "r4" : "k1") : "o3") });
    s.plate([[5.4, 8], [17.4, 8], [17.4, 13.6], [5.4, 13.6]], "o", { face: 4, bevel: 0.8 });
    for (const x of [7.5, 10.5, 13.5]) { s.ball(x + 0.2, 10.8, 1.3, "k", { ink: 0 }); s.dot(x, 10.5, "r4"); }
    s.ball(20, 9, 1.5, "k"); s.dot(20, 9, f % 2 ? "x" : "R");
  }); }

// ---- OMEGA -- the kit is a commander's table with the great ship standing in light over it; the drone, a wedge of dark plate edged
// in gold, one quarter of that ship; and the ship, long as a street, with a bridge, four engines and the gun's seat under its bow.
{ const pal = { ...ramp("n", ["121434", "262A60", "464E94", "7680C8", "BCC8F4"]), ...ramp("k", DARK), ...ramp("y", GOLD), ...ramp("h", STEEL), v: "6A34D0", V: "B48CFF", e: "F8F2FF", c: "2C7CB0", C: "7CE4FF" };
  icon({ path: "Content/Items/Weapons/Summoner/OmegaDroneKit", W: 27, H: 23, frames: 4, ticks: 5 }, pal, { dark: "080A1E", glow: ["v", "V", "e", "C"], bare: ["v", "V", "e", "C"] }, (s, f) => {
    s.lay((u, v) => { const w = 3 + (15.4 - v) * 0.62; return v > 8.6 && v < 15.4 && Math.abs(u - 13.4) < w && mod(Math.floor(v) + f, 3) === 0 && mod(Math.floor(u), 2) === 0 ? "v" : ""; }, { ink: 0 });
    const b = [0, 0, 1, 1][f];
    s.lay((u, v) => { const q = v - 5.6 - b, x = u - 13.4; const in_ = Math.abs(q) < 3.2 * (1 - Math.max(0, x) / 12) * (x < -9.6 ? 0 : 1) && x < 11.6; const top = x > -7 && x < -1.6 && q < 0 && q > -5.2; return in_ || top ? (Math.abs(q) < 0.6 ? "e" : mod(Math.floor(v) + f, 4) ? (q > 1.6 ? "v" : "V") : "v") : ""; }, { ink: 0 });   // the ship, of light
    s.plate([[4, 15.4], [22.6, 15.4], [25, 19.4], [21, 22], [5.6, 22], [1.6, 19.4]], "n", { bevel: 1.2, face: 3 }); s.tube([[4.4, 15.8], [22.4, 15.8]], 1, "y");
    s.oval(13.4, 16, 4, 1.4, () => "V", { ink: 3 }); s.stroke([[11, 16], [15.4, 16]], "e");
    for (const [x, k] of [[6, 0], [9, 1], [18, 2], [21, 3]]) s.dot(x, 19.2, f === k ? "e" : "C");
  });
  body({ path: "Content/Projectiles/Summoner/OmegaDrone", W: 32, H: 20, frames: 4 }, pal, { dark: "080A1E", bare: ["v", "V", "e", "C"] }, (s, f) => {
    const j = [2.6, 4, 3, 4.4][f];
    for (const v of [6.6, 13]) { s.tube([[6, v], [6 - j, v]], [[0, 1.7], [j, 0.4]], ({ t }) => (t < j * 0.35 ? "e" : t < j * 0.7 ? "V" : "v")); }
    s.plate([[8, 5.6], [3.4, 1], [11.4, 1.6], [16, 5.6]], "n", { face: 4 }); s.plate([[8, 14], [3.4, 18.8], [11.4, 18], [16, 14]], "n", { face: 2 });
    s.plate([[5, 4.8], [15, 4], [30.6, 10], [15, 15.8], [5, 15], [7.4, 10]], "n", { bevel: 1.3, face: ({ v }) => (v < 10 ? "n4" : "n2") });
    s.stroke([[8, 10], [29, 10]], "n5"); s.stroke([[11, 5.4], [14, 10], [11, 14.6]], "y4"); s.stroke([[12, 5.4], [15, 10], [12, 14.6]], "y2");
    s.oval(20, 9.4, 3.2, 1.9, ({ du, dv }) => (du + dv < -0.3 ? "e" : du < 0.4 ? "C" : "c"));
    s.dot(10, 7.5, f % 2 ? "V" : "e"); s.dot(10, 12.5, f % 2 ? "e" : "V");
  });
  body({ path: "Content/Projectiles/Summoner/SummonMoves/OmegaWarship", W: 72, H: 34, frames: 2 }, pal, { dark: "080A1E", bare: ["v", "V", "e", "C"] }, (s, f) => {
    const j = [5, 7][f];
    for (const v of [10.4, 15, 19.6, 24]) s.tube([[9, v], [9 - j, v]], [[0, 1.9], [j, 0.4]], ({ t }) => (t < j * 0.35 ? "e" : t < j * 0.7 ? "V" : "v"));
    s.plate([[13, 9], [6, 1.4], [17, 2.4], [27, 9]], "n", { face: 4 }); s.plate([[15, 24], [9, 32], [21, 30.6], [31, 24]], "n", { face: 2 });         // the fins
    s.plate([[23, 9], [25, 3.4], [35, 3.4], [41, 9.4]], "n", { face: 3 }); s.plate([[27.4, 4.2], [28, 1], [32, 1], [33, 4.2]], "k", { face: 3 }); s.stroke([[30, 0.6], [30, 1.6]], "y4", { free: true });   // the bridge
    s.stroke([[27, 5.6], [36, 5.6]], (i) => (mod(i, 2) ? "c" : "C")); s.stroke([[26, 7.4], [38.4, 7.4]], "n5");
    s.plate([[8, 9], [40, 8], [56, 11], [71, 18.4], [56, 22], [40, 26.4], [8, 26], [12, 17.4]], "n", { bevel: 1.6, face: ({ u, v }) => (v < 15.6 ? "n4" : v < 21 ? "n3" : "n2") });   // the hull
    s.stroke([[12.6, 15.8], [66, 15.8]], "n5"); s.stroke([[12.6, 16.8], [69, 17.6]], "n1"); s.stroke([[11, 21.4], [57, 21.2]], "n1");
    for (const x of [20, 34, 47]) { s.stroke([[x, 9.6], [x + 3, 15.6]], "n2"); s.stroke([[x, 25.4], [x + 3, 21.4]], "n1"); }
    s.stroke([[13, 10], [17, 17], [13, 25]], "y4"); s.stroke([[14, 10], [18, 17], [14, 25]], "y2"); s.stroke([[15, 10], [19, 17], [15, 25]], "y3");
    s.stroke([[54, 11.4], [60, 17.4], [54, 22]], "y4"); s.stroke([[55, 11.6], [61, 17.4], [55, 21.8]], "y2");
    for (let x = 23; x < 52; x += 3) s.dot(x, 18.8, mod(x + f, 6) < 3 ? "C" : "c");
    for (const x of [26, 38]) { s.tube([[x, 12.4], [x + 6, 12]], 0.8, "k"); s.ball(x, 12.4, 1.8, "h"); }                                                // two deck guns
    s.oval(51, 23, 5, 3, "k"); s.oval(51, 23.6, 3, 1.7, "y"); s.dot(51, 23.6, f ? "e" : "V");                                                             // the great gun's seat
  }); }

module.exports = { name: "DroneKits", sprites };
