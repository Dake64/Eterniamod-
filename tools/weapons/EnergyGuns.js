// THE ENERGY GUNNER'S GUNS, drawn a second time (D-078, 2026-12-25): every one of them its own machine, with the shape of
// what it does -- a clip that will fly, a hilt, an arm cannon, a boiler, a water gun, a ruby rod, a dish, a coil. Their
// FRAMES ARE WHAT THEY HOLD (HeldFrame in the C# of each): the cells left in the clip, a foe close, the step of the charge,
// the pressure, the drops, the shots till the line, the satellite's charge, the ball gone from the coil...
//
// Level on a flat sheet, barrel to the right (as GunslingerGuns.js): u runs along it, v down, light from the top left.
"use strict";
const F = require("../weapon-forge.js");
const { ramp, clamp, mod, roundTone } = F;
const TAU = Math.PI * 2, UP = [-0.51, -0.86];
const sprites = [];

const say = (mat, q) => (typeof mat === "function" ? mat(q) : mat + q.tone);
const cyl = (s, x0, x1, y, r, mat, opt = {}) => s.lay((u, v) => {
  if (u < x0 || u > x1) return "";
  const t = u - x0, w = F.along(r, t), d = v - y;
  return Math.abs(d) > w ? "" : say(mat, { t, d, r: w, long: x1 - x0, tone: roundTone(0, clamp(d / Math.max(w, 0.7), -1, 1), 5, UP) });
}, opt);
const box = (s, x0, y0, x1, y1, mat, opt = {}) => s.plate([[x0, y0], [x1, y0], [x1, y1], [x0, y1]], mat, opt);
const free = (s, list, k) => { for (const [x, y, own] of list) s.dot(x + 0.5, y + 0.5, own || k, { free: true }); };
const guard = (s, x, y, w, h, key, trig = key) => {
  s.stroke([[x + w * 0.45, y - 0.6], [x + w * 0.35, y + h * 0.55]], trig, { free: true });
  s.stroke([[x, y], [x + 0.5, y + h - 0.6], [x + 1.4, y + h], [x + w - 1, y + h], [x + w, y + h - 1.2], [x + w, y]], key, { free: true });
};
const ribs = (m, turn = 2, lo = 1) => ({ t, tone }) => m + clamp(mod(t, turn) < 0.8 ? lo : tone, 1, 5);
const grip = (s, x, y, h, m, turn = 2, r = 1.9) => s.tube([[x, y], [x - h * 0.22, y + h * 0.55], [x - h * 0.34, y + h]], [[0, r - 0.1], [h, r + 0.25]], ribs(m, turn));
const gun = (o, palette, draw) => ({ palette, dark: o.dark || "0C0A10", glow: o.glow || "", bare: o.bare || [], held: { grip: o.grip, muzzle: o.muzzle, kick: o.kick, two: !!o.two },
  draw: (f) => { const s = F.flat(o.W, o.H, palette); draw(s, f); return s.g; } });

const WHITE = ["4C5270", "8A94AE", "C2CCD8", "ECF0EE", "FFFFFF"];
const STEEL = ["23283A", "424C62", "6E7C92", "A6B4C2", "EAF2F4"];
const BLACK = ["14121C", "2A2836", "46445A", "6C6A84", "A6A4B8"];
const COPPER = ["4A1C18", "84382A", "BC6238", "E89A5A", "FFD8A4"];
const GOLD = ["5C2C1A", "9A6020", "D8982E", "F8D05A", "FFF4B4"];

// ---- ENERGY SIDEARM -- the subclass's own pistol, white enamel on rubber, with four orange cells in a clip that stands in its
// back: they go out two by two, and when the last does the whole clip flies.
{ const pal = { ...ramp("w", WHITE), ...ramp("k", BLACK), ...ramp("o", ["7C2A10", "D85A18", "FF9A30", "FFD070", "FFF6D0"]), N: "4A2430" };
  sprites.push({ path: "Content/Items/Weapons/Promotion/EnergySidearm", W: 24, H: 16, frames: 4, ticks: 8,
    ...gun({ W: 24, H: 16, grip: [6, 11], muzzle: [23, 7], kick: [0.2, 3], glow: ["o2", "o3", "o4", "o5"], bare: ["o3", "o4", "o5"] }, pal, (s, f) => {
    grip(s, 6.8, 9, 6, "k", 2, 2.1); s.dot(5.5, 13.5, "o3");
    // the clip, standing in its back
    for (let i = 0; i < 4; i++) { const x = 4.6 + i * 2.1, on = i < 4 - f; box(s, x, 1, x + 2, 5, on ? "o" : "k", { bevel: 0.7, face: on ? 4 : 2, tones: on ? [5, 5, 3, 2] : [3, 3, 1, 1], ink: 0 }); }
    s.plate([[2, 4.4], [15, 4.4], [17.6, 6], [17.6, 9], [3.6, 10.4], [1.4, 8]], "w", { bevel: 1, face: ({ u }) => "w" + (u < 5 ? 3 : 4) });
    cyl(s, 17, 23, 7.4, 1.7, "k"); cyl(s, 21, 24, 7.4, 2.2, "w"); s.dot(23.5, 7.5, "o4");
    s.stroke([[8, 8.5], [16.5, 8.5]], "w2"); s.dot(4.5, 6.5, "k2"); s.stroke([[12.5, 6.5], [14.5, 6.5]], f < 3 ? "o3" : "N");
    guard(s, 9, 10, 3.4, 2.6, "k3", "k4");
  }) });
}

// ---- BEAM PISTOL -- a sabre's hilt with a trigger: a ribbed steel tube, a swept knuckle bow, two quillons shut against its neck. With
// a foe close they spring out, and the emitter opens.
{ const pal = { ...ramp("s", STEEL), ...ramp("k", BLACK), ...ramp("g", GOLD), ...ramp("c", ["1A5E94", "36A8E0", "84E0FF", "CCF8FF", "FFFFFF"]) };
  sprites.push({ path: "Content/Items/Weapons/Ranger/BeamPistol", W: 27, H: 17, frames: 4, ticks: 6,
    ...gun({ W: 27, H: 17, grip: [6, 11], muzzle: [26, 7], kick: [0.2, 3], glow: ["c1", "c2", "c3", "c4", "c5"], bare: ["c2", "c3", "c4", "c5"] }, pal, (s, f) => {
    const close = f === 3, hot = close ? 3 : f;
    s.tube([[9, 7.6], [6.6, 10], [4.6, 13.6], [4, 16.4]], [[0, 2.2], [5, 1.9], [10, 2.3]], ribs("k", 2)); s.dot(4.5, 15.5, "g4");
    s.stroke([[5.5, 16], [9.5, 15], [12.5, 11.5], [12.5, 9]], "g3", { free: true }); s.stroke([[6.5, 15.5], [9.5, 14]], "g2", { free: true });
    cyl(s, 6, 20, 7, 2.5, ({ t, tone, d }) => (t > 4 && t < 9.4 ? "k" + clamp(mod(t, 1.8) < 0.8 ? 1 : tone, 1, 5) : "s" + tone));
    s.ball(5.6, 7, 2.8, "g"); s.dot(5, 6.5, "g5");
    cyl(s, 15.6, 17.4, 7, 3.2, "g", { ink: 2 });
    // the quillons
    const q = close ? [[18.6, 7], [18.8, 2.6], [20.6, 0.4]] : [[18.6, 7], [20.6, 4], [23.4, 3.4]];
    s.tube(q, 1.05, "s"); s.tube(q.map(([a, b]) => [a, 14 - b]), 1.05, "s");
    if (close) free(s, [[20, 0, "c4"], [21, 0, "c3"], [20, 13, "c4"], [21, 13, "c3"]]);
    cyl(s, 19, 26, 7, [[0, 2.6], [4.4, 2.2], [7, close ? 3.2 : 2]], "s", { ink: 2 });
    for (let x = 20; x < 26; x++) s.dot(x + 0.5, 7.5, close ? "c5" : hot === 2 ? "c" + (x > 22 ? 4 : 3) : hot === 1 ? (x > 22 ? "c3" : "c2") : "c1");
    if (close) free(s, [[26, 5, "c3"], [26, 6, "c5"], [26, 7, "c5"], [26, 8, "c3"]]); else s.dot(26, 7.5, hot ? "c4" : "c2");
    s.stroke([[11.4, 9.6], [11, 12]], "s4", { free: true });
  }) });
}

// ---- PHOTON BLASTER -- an arm cannon: a great blue barrel of a thing with a white cuff and a wide round mouth. Three lamps on its back, one
// for each step of its charge, and the mouth takes their colour.
{ const pal = { ...ramp("u", ["142460", "2444A8", "3C74E0", "7CB4FF", "DCF2FF"]), ...ramp("w", WHITE), ...ramp("k", BLACK), ...ramp("y", ["8A5A10", "E8A820", "FFDC58", "FFF6B8", "FFFFFF"]), A: "FFBE46", B: "6EF696", C: "70C8FF", L: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/PhotonBlaster", W: 27, H: 18, frames: 4, ticks: 7,
    ...gun({ W: 27, H: 18, grip: [6, 13], muzzle: [26, 7], kick: [0.25, 4], glow: ["A", "B", "C", "L", "y4", "y5"], bare: ["A", "B", "C", "L"] }, pal, (s, f) => {
    const tone = ["y3", "A", "B", "C"][f];
    grip(s, 7.4, 11, 6.4, "k", 2, 2);
    cyl(s, 1, 7, 7.4, [[0, 3.6], [1.4, 4.6], [6, 4.8]], "w"); s.stroke([[2.5, 4], [2.5, 11]], "w2"); s.dot(4.5, 6.5, "k2"); s.dot(4.5, 8.5, "k2");
    cyl(s, 6.4, 22, 7.4, [[0, 4.6], [5, 5.8], [10, 6], [15.6, 4.8]], "u"); s.stroke([[9.5, 10.5], [18.5, 10.5]], "u1"); s.stroke([[9.5, 4.5], [12.5, 3.5]], "u5");
    cyl(s, 20.4, 26.6, 7.4, [[0, 4.8], [2, 6], [6, 6]], "w");
    s.oval(25.6, 7.4, 1.9, 4.6, () => "k1", { ink: 0 });
    s.oval(25.8, 7.4, 1.6, [1.7, 2.6, 3.5, 4.4][f], ({ m }) => (m < 0.62 ? "L" : tone), { ink: 0 });
    // the lamps
    for (let i = 0; i < 3; i++) { const on = i < f; s.ball(10.4 + i * 3.6, 2.7 - (i === 1 ? 0.6 : 0), 1.7, () => (on ? ["A", "B", "C"][i] : "k2"), { ink: 1 }); s.dot(10 + i * 3.6, 2.2 - (i === 1 ? 0.6 : 0), on ? "L" : "k4"); }
    guard(s, 10, 13, 3.4, 2.4, "k3", "k5");
    if (f === 3) free(s, [[24, 0, "C"], [22, 15, "C"], [26, 14, "L"], [26, 0, "L"]]);
  }) });
}

// ---- PULSE SMG -- a small gun with a big boiler: a brass dial on its flank, a red valve wheel on its back and a pipe that goes the long way
// round. The needle climbs to the red, and it starts to hiss.
{ const pal = { ...ramp("w", WHITE), ...ramp("k", BLACK), ...ramp("b", GOLD), ...ramp("r", ["5C1018", "A8202A", "E84440", "FF9480", "FFE0D0"]), G: "50E890", Y: "FFE050", R: "FF4038", L: "FFFFFF", v: "D8F4EA", q: "8CD0B8" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/PulseSMG", W: 28, H: 18, frames: 4, ticks: 5,
    ...gun({ W: 28, H: 18, grip: [7, 12], muzzle: [27, 8], kick: [0.1, 2], glow: ["G", "Y", "R", "L"], bare: ["v", "q"] }, pal, (s, f) => {
    grip(s, 8, 11, 6, "k", 2, 1.9);
    s.plate([[14, 11], [18, 11], [17, 17.6], [13, 17.6]], "k", { bevel: 1, face: ({ v }) => "k" + (mod(v, 2) < 1 ? 1 : 3) });
    s.tube([[3, 6], [1.6, 8], [2.4, 11.6], [5, 12]], 1.2, "b");
    s.plate([[3.4, 4.6], [18, 4], [20.4, 5.6], [20.4, 10.6], [5, 11.8], [3, 9.4]], "w", { bevel: 1, face: 4 });
    cyl(s, 20, 27, 8, 1.5, "k"); cyl(s, 22, 24, 8, 2.4, "b", { ink: 2 }); cyl(s, 25.4, 28, 8, 2.2, "w", { ink: 2 }); s.dot(27.5, 8.5, "k1");
    // the dial
    s.ball(11.4, 7.8, 3.7, "b"); s.ball(11.4, 7.8, 2.6, () => "k1", { ink: 0 });
    const a = Math.PI * (0.92 + 0.36 * f), tone = ["G", "G", "Y", "R"][f];
    s.stroke([[11.4, 8.2], [11.4 + Math.cos(a) * 2, 8.2 + Math.sin(a) * 2]], tone); s.dot(11.4, 8.4, "L"); s.dot(13.4, 7, "R");
    // the wheel
    s.stroke([[16.5, 4.5], [16.5, 2.4]], "b3", { free: true }); s.tube([[14, 1.8], [19, 1.8]], 1.25, "r", { ink: 0 }); s.dot(16.5, 1.5, "b5");
    s.dot(17.5, 6.5, "k3"); for (let i = 0; i < 3; i++) s.stroke([[15.5 + i, 8.5], [15.5 + i, 9.5]], i < f ? tone : "k2");
    guard(s, 9.6, 12, 3, 2.4, "k3", "k5");
    if (f > 1) free(s, [[0, 5, "v"], [1, 4, "v"], [0, 3, "q"], [1, 5, "q"]]);
    if (f > 2) free(s, [[2, 2, "v"], [1, 1, "v"], [3, 1, "q"], [1, 2, "v"], [2, 3, "v"], [0, 1, "q"], [2, 0, "q"], [24, 4, "v"], [25, 3, "v"], [24, 2, "q"], [23, 3, "q"], [25, 2, "v"]]);
  }) });
}

// ---- PLASMA CARBINE -- a water gun nobody should be given: black and lime, with a fat glass tank of green plasma on its back that boils up
// with every drop on its foe.
{ const pal = { ...ramp("k", BLACK), ...ramp("l", ["34601C", "68A028", "A4DC3C", "DCFF8C", "FFFFE0"]), ...ramp("g", ["2C4C50", "5C8888", "98C4B8", "D8F4E0", "FFFFFF"]), ...ramp("p", ["0C6A40", "22B050", "66EC5C", "C0FF88", "F8FFE4"]), ...ramp("w", WHITE) };
  sprites.push({ path: "Content/Items/Weapons/Ranger/PlasmaCarbine", W: 32, H: 18, frames: 4, ticks: 6,
    ...gun({ W: 32, H: 18, grip: [9, 13], muzzle: [31, 9], kick: [0.15, 4], two: true, glow: ["p1", "p2", "p3", "p4", "p5"], bare: ["p3", "p4"] }, pal, (s, f) => {
    s.plate([[0, 8], [7, 7.6], [9, 9], [9, 12], [6, 12.4], [1.4, 15.6], [0, 15]], "k", { bevel: 1, face: 3 }); s.stroke([[1.5, 9.5], [6.5, 9.5]], "l3");
    grip(s, 10.6, 11.6, 5.8, "k", 2, 1.9);
    cyl(s, 19, 30, 9, 1.8, "k"); cyl(s, 28.4, 32, 9, [[0, 1.8], [1.4, 2.8], [3.6, 2.4]], "l"); s.dot(31.5, 9.5, "k1");
    cyl(s, 21, 27, 11.8, 1.6, ribs("l", 1.8));
    s.plate([[7, 7.4], [20, 6.6], [21.4, 8.2], [21.4, 11.8], [9, 12.6]], "k", { bevel: 1, face: 3 });
    s.plate([[9, 9], [19, 8.6], [17, 10.6], [10, 11]], "l", { bevel: 0.5, face: 3, tones: [4, 4, 2, 2], ink: 0 });
    // the tank and what is in it
    s.oval(13.6, 4, 6.4, 3.9, ({ du, dv, m, tone, u, v }) => {
      if (m > 0.76) return "g" + (dv < -0.3 ? 5 : du > 0.6 ? 2 : 3);
      const top = 5.4 - f * 1.35 + 0.5 * Math.sin(u * 1.3 + f * 2);
      if (v < top) return du < -0.1 && dv < -0.2 && du > -0.5 ? "g5" : "g" + (f === 3 ? 4 : 2);
      const b = Math.sin(u * 2.1 + f * 1.7) * Math.sin(v * 2.4 - f * 2.2);
      return v < top + 1 ? "p5" : b > 0.5 - f * 0.12 ? "p4" : dv > 0.45 ? "p2" : "p3";
    });
    cyl(s, 5.4, 7.8, 4, 1.7, "l", { ink: 2 }); s.tube([[19.4, 4.4], [21.6, 5], [22.4, 7.4]], 0.9, "l", { ink: 0 });
    guard(s, 12.6, 12.4, 3.4, 2.6, "k3", "l3");
    if (f === 3) free(s, [[10, 0, "p3"], [17, 0, "p4"], [20, 1, "p3"]]);
  }) });
}

// ---- LASER RIFLE -- a surveyor's rifle: a ruby rod as long as an arm held bare between two white rails, and a fat lens over it. The rod lights a
// third at a time, and with the third shot it is all white.
{ const pal = { ...ramp("w", WHITE), ...ramp("k", BLACK), ...ramp("r", ["5C0C1C", "B01C30", "FF4048", "FF9C90", "FFF0E8"]), ...ramp("g", ["30506C", "6CA4C0", "B4E4F0", "ECFFFF", "FFFFFF"]) };
  sprites.push({ path: "Content/Items/Weapons/Ranger/LaserRifle", W: 39, H: 16, frames: 4, ticks: 6,
    ...gun({ W: 39, H: 16, grip: [11, 11], muzzle: [38, 8], kick: [0.15, 4], two: true, glow: ["r2", "r3", "r4", "r5"], bare: ["r3", "r4", "r5"] }, pal, (s, f) => {
    s.plate([[0, 5.6], [2.4, 5.6], [3, 7], [10, 6.6], [10, 9], [4, 10], [2.4, 13], [0, 13]], "w", { bevel: 1, face: 4 }); s.stroke([[0.5, 7], [0.5, 12]], "k2");
    grip(s, 12, 9.6, 6, "k", 2, 1.8);
    // its rails, and the rod between them
    s.plate([[14, 2.8], [33, 2.8], [36.4, 4.4], [36.4, 5.6], [14, 5.6]], "w", { bevel: 0.8, face: 4 }); s.plate([[14, 9.8], [36.4, 9.8], [36.4, 10.8], [33, 12.4], [14, 12.4]], "w", { bevel: 0.8, face: 3 });
    cyl(s, 16, 37, 7.7, 2.1, ({ t, d }) => { const lit = f === 3 ? 21 : f * 7; return t < lit ? (f === 3 ? (Math.abs(d) < 1.3 ? "r5" : "r4") : d < -0.8 ? "r4" : d < 0.4 ? "r5" : "r3") : "r" + (d < -0.8 ? 2 : d < 0.4 ? 3 : 1); }, { ink: 0 });
    for (const x of [22.5, 29.5]) { s.stroke([[x, 3.5], [x, 5.5]], "k3"); s.stroke([[x, 9.5], [x, 12]], "k2"); s.dot(x, 6.5, "k2"); s.dot(x, 8.5, "k2"); }
    cyl(s, 35.4, 39, 7.6, [[0, 2.4], [1.6, 3.2], [3.6, 2.6]], "w"); s.dot(38.5, 7.5, f ? "r5" : "r2"); s.dot(38.5, 8.5, f ? "r3" : "r1");
    s.plate([[8, 5.6], [15, 5], [16.4, 6.4], [16.4, 10.6], [9, 11]], "w", { bevel: 1, face: 4 }); s.stroke([[10, 8.5], [14.5, 8.5]], f ? "r3" : "r1");
    // the glass over it
    cyl(s, 10, 19, 2.4, [[0, 1.7], [6, 1.7], [7.4, 2.4], [9, 2.4]], "k"); s.stroke([[18.5, 1], [18.5, 4]], f === 3 ? "r4" : "g4"); s.dot(10.5, 2.5, "g3"); s.dot(14, 4.6, "k3");
    guard(s, 13.8, 11, 3.2, 2.6, "k3", "r3");
    if (f === 3) free(s, [[38, 4, "r4"], [38, 11, "r4"], [37, 2, "r3"], [37, 13, "r3"]]);
  }) });
}

// ---- ION RIFLE -- what calls the satellite: a slim navy rifle with a dish folded up on its back and four lamps down its flank. When
// they are all lit the dish speaks.
{ const pal = { ...ramp("n", ["10163A", "20306C", "3A54A4", "6C90D8", "C0DCFC"]), ...ramp("w", WHITE), ...ramp("k", BLACK), ...ramp("i", ["124A6A", "1C98C8", "58E0FC", "BCFCFF", "FFFFFF"]) };
  sprites.push({ path: "Content/Items/Weapons/Ranger/IonRifle", W: 37, H: 20, frames: 4, ticks: 8,
    ...gun({ W: 37, H: 20, grip: [10, 15], muzzle: [36, 11], kick: [0.15, 4], two: true, glow: ["i2", "i3", "i4", "i5"], bare: ["i3", "i4"] }, pal, (s, f) => {
    s.plate([[0, 9], [3, 9], [9, 10], [9, 13], [4, 13.4], [2.6, 17], [0, 17]], "n", { bevel: 1, face: ({ u }) => "n" + (u > 4 && u < 5.4 ? 5 : 3) });
    grip(s, 11.4, 13.6, 6, "k", 2, 1.8);
    cyl(s, 20, 36, 11, 1.6, "w"); cyl(s, 33, 37, 11, [[0, 1.8], [1.2, 2.7], [4, 2.7]], "n"); s.dot(36.5, 11.5, "i4");
    cyl(s, 21, 28, 13.4, 1.4, ribs("k", 2));
    // the mast and the dish
    s.tube([[18, 9], [19.4, 6.6], [20.6, 5]], 1, "k", { ink: 0 });
    s.lay((u, v) => { const x = u - 23.4, y = v - 3.4, a = 0.62 * x + 0.78 * y, b = -0.78 * x + 0.62 * y; const deep = 2.6 - (a * a) / 11; return Math.abs(a) < 5.4 && b > -0.4 && b < deep ? (b < 0.7 ? (f === 3 ? "i4" : Math.abs(a) < 3 ? "w2" : "w3") : b > deep - 1.2 ? "w3" : "w5") : ""; });
    s.stroke([[24, 3.5], [26.5, 1.5]], "k4", { free: true }); s.dot(27, 1, f === 3 ? "i5" : "i2", { free: true });
    s.plate([[8, 9.6], [21, 8.4], [22.6, 9.8], [22.6, 13.4], [10, 14.4]], "n", { bevel: 1, face: 3 });
    for (let i = 0; i < 4; i++) { const on = i < f + (f === 3 ? 1 : 0); box(s, 10.6 + i * 2.8, 10, 12.6 + i * 2.8, 13, on ? "i" : "k", { bevel: 0.5, face: on ? 4 : 1, tones: on ? [5, 5, 3, 3] : [1, 1, 3, 3], ink: 0 }); }
    guard(s, 13, 14.2, 3.2, 2.6, "k3", "k5");
    if (f === 3) free(s, [[29, 0, "i4"], [30, 1, "i3"], [30, 2, "i3"], [29, 4, "i3"], [32, 0, "i2"], [33, 1, "i2"], [33, 2, "i2"], [33, 3, "i2"], [32, 5, "i2"]]);
  }) });
}

// ---- TESLA CANNON -- a coil with a trigger: a cone of copper wire wound to a neck, and a great steel ball on the end of it. While its thunder
// ball is out there the neck is bare.
{ const pal = { ...ramp("c", COPPER), ...ramp("s", ["2A3048", "5A6884", "94A8C0", "D0E0EC", "FFFFFF"]), ...ramp("k", BLACK), ...ramp("b", GOLD), ...ramp("z", ["2048B0", "4C8CFF", "A0D4FF", "E4F8FF", "FFFFFF"]) };
  sprites.push({ path: "Content/Items/Weapons/Ranger/TeslaCannon", W: 35, H: 20, frames: 4, ticks: 6,
    ...gun({ W: 35, H: 20, grip: [9, 15], muzzle: [33, 9], kick: [0.25, 6], two: true, glow: ["z1", "z2", "z3", "z4", "z5"], bare: ["z2", "z3", "z4", "z5"] }, pal, (s, f) => {
    const out = f === 3;
    box(s, 0, 5, 7, 14, "k", { bevel: 1, face: 3 }); for (const y of [7.5, 9.5, 11.5]) s.stroke([[1.5, y], [5, y]], "k1"); s.stroke([[5.5, 6], [5.5, 13]], "b3");
    grip(s, 10, 13.4, 6, "k", 2, 2);
    // the cone
    cyl(s, 6.4, 25, 9, [[0, 5.4], [2, 5.8], [18.6, 2.2]], ({ t, d, tone }) => "c" + clamp(mod(t + d * 0.1, 2) < 0.8 ? 1 : tone, 1, 5));
    cyl(s, 6, 8.6, 9, 6, "b", { ink: 2 }); cyl(s, 23.4, 25.6, 9, 3, "b", { ink: 2 });
    if (out) { cyl(s, 25, 29, 9, 1.4, "s"); free(s, [[29, 7, "z3"], [30, 9, "z4"], [28, 11, "z2"], [31, 8, "z2"], [27, 6, "z2"]]); }
    else {
      cyl(s, 25, 28, 9, 1.4, "k", { ink: 0 }); s.ball(30, 9, 4.8, "s"); s.stroke([[26.5, 10.5], [33.5, 10.5]], "s2");
      const arcs = [[[30, 3], [31, 2]], [[29, 3], [28, 2], [27, 3], [26, 4], [34, 13], [33, 14]], [[31, 3], [32, 2], [33, 3], [27, 13], [26, 14], [25, 13], [24, 13], [26, 3], [25, 4], [24, 3]]][f];
      free(s, arcs.map((q, i) => [q[0], q[1], i % 2 ? "z3" : "z4"]));
      if (f) { s.dot(28.5, 6.5, "z5"); s.dot(29.5, 6.5, "z4"); s.dot(28.5, 7.5, "z4"); if (f === 2) { s.dot(30.5, 7.5, "z5"); s.dot(31.5, 11.5, "z3"); s.dot(32.5, 8.5, "z4"); } }
    }
    s.tube([[5, 13.6], [9, 16.4], [15, 15.6], [19, 12.4]], 0.8, "b", { ink: 0 });
    guard(s, 11.6, 14.4, 3, 2.4, "k3", "b4");
  }) });
}

// ---- ARC CANNON -- a wand off a ghost-catcher's back: a black box with a hazard band, a bare steel nozzle, a red hose looped under it and a
// Jacob's ladder standing on top, where the arc climbs as long as the stream runs.
{ const pal = { ...ramp("k", BLACK), ...ramp("y", ["6A3C10", "B07818", "ECB828", "FFE468", "FFFBCC"]), ...ramp("s", STEEL), ...ramp("r", ["54101C", "9C1C28", "DC3C38", "FF8468", "FFD4B8"]), ...ramp("o", ["A03810", "F07818", "FFB048", "FFE4A0", "FFFFFF"]), z: "6CA8FF", Z: "E4F6FF" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/ArcCannon", W: 37, H: 21, frames: 4, ticks: 6,
    ...gun({ W: 37, H: 21, grip: [9, 16], muzzle: [36, 11], kick: [0.25, 6], two: true, glow: ["o2", "o3", "o4", "o5", "z", "Z"], bare: ["o3", "o4", "o5", "z", "Z"] }, pal, (s, f) => {
    s.tube([[4, 14], [7, 18.6], [14, 19.6], [21, 18.4], [24, 13.6]], 1.05, ribs("r", 2), { ink: 0 });
    grip(s, 10, 14, 5.8, "k", 2, 1.9);
    // the ladder
    s.tube([[8.6, 8], [7.8, 4], [6.2, 0.4]], 0.9, "s", { ink: 0 }); s.tube([[13.4, 8], [14.2, 4], [15.8, 0.4]], 0.9, "s", { ink: 0 });
    cyl(s, 21, 34, 11, 1.7, "s"); cyl(s, 24, 25.8, 11, 2.7, "y", { ink: 2 }); cyl(s, 28, 29.8, 11, 2.7, "y", { ink: 2 });
    cyl(s, 32.6, 36.6, 11, [[0, 1.8], [2, 3], [4, 2.4]], "s"); s.dot(36.2, 11.5, f ? "o5" : "k1"); if (f) { s.dot(35.5, 10.5, "o4"); s.dot(35.5, 11.5, "o5"); s.dot(35.5, 12.5, "o3"); free(s, [[36, 9 + (f % 2) * 4, "o3"]]); }
    s.plate([[1, 8.6], [20, 7.6], [22.6, 9], [22.6, 13.6], [20, 14.8], [2.6, 14.8], [0.6, 13]], "k", { bevel: 1, face: ({ u, v }) => (v > 9.8 && v < 12.8 && u > 3 && u < 16 ? (mod(u + v, 4.4) < 2.2 ? "y3" : "k1") : "k3") });
    s.dot(18.5, 10.5, f ? "o4" : "o1"); s.dot(18.5, 12.5, "r3"); s.dot(20.5, 11.5, "k5");
    // the arc, a rung higher each time
    if (f) {
      const y = [0, 6, 3.6, 1.2][f], w = [0, 0.4, 1, 1.7][f];
      const L = [[8.6 - w, y], [9.8, y - 1.2], [11, y + 0.6], [12.2, y - 0.8], [13.6 + w, y]];
      s.stroke(L.map(([a, b]) => [a + 0.4, b + 0.5]), (j) => (j % 3 ? "Z" : "z"), { free: true });
    }
    guard(s, 12, 14.4, 3.2, 2.6, "k3", "y4");
  }) });
}

// ---- PLASMA SHOTGUN -- it eats: a short black gun with a wolf's jaws for a muzzle, and three round windows in its flank, one for each shot it has
// swallowed.
{ const pal = { ...ramp("k", BLACK), ...ramp("s", STEEL), ...ramp("p", ["6C1070", "C02CC0", "FF6CF0", "FFB4FF", "FFF4FF"]), ...ramp("t", ["8A7C8C", "C4BCC0", "F0ECE0", "FFFFFF", "FFFFFF"]) };
  sprites.push({ path: "Content/Items/Weapons/Ranger/PlasmaShotgun", W: 34, H: 18, frames: 4, ticks: 7,
    ...gun({ W: 34, H: 18, grip: [8, 13], muzzle: [33, 8], kick: [0.35, 7], two: true, glow: ["p1", "p2", "p3", "p4", "p5"], bare: ["p3", "p4"] }, pal, (s, f) => {
    s.plate([[0, 6.6], [7, 5.6], [8, 7], [8, 11], [6, 11.6], [2, 15.6], [0, 15]], "k", { bevel: 1, face: 3 }); s.stroke([[1.5, 8.5], [6, 7.8]], "p2");
    grip(s, 9.6, 11.4, 6, "k", 2, 2);
    // the throat, and the jaws round it
    box(s, 21, 5.6, 28, 10.6, "p", { bevel: 0, face: ({ u }) => "p" + (f === 3 ? 5 : f ? 3 : u > 24 ? 1 : 2) });
    s.plate([[19, 2], [27, 1], [33, 3], [34, 5.4], [30, 6], [24, 6.4], [19, 7]], "s", { bevel: 1, face: 3 });
    s.plate([[19, 10], [24, 10.2], [30, 11], [33.4, 11.6], [32, 14], [26, 15], [19, 14]], "s", { bevel: 1, face: 2 });
    for (const x of [24, 27, 30]) { free(s, [[x, 6, "t3"], [x + 1, 6, "t3"], [x, 7, "t4"]]); free(s, [[x + 1, 10, "t2"], [x, 10, "t3"], [x + 1, 9, "t4"]]); }
    s.dot(27.5, 3.5, "p4"); s.dot(28.5, 3.5, f ? "p5" : "p3"); s.stroke([[21.5, 3.5], [23.5, 3]], "s1");
    s.plate([[7, 4.6], [20, 3.6], [21.6, 5], [21.6, 12], [9, 12.6]], "k", { bevel: 1, face: 3 });
    // what it has swallowed
    for (let i = 0; i < 3; i++) { const x = 10.4 + i * 4, on = i < f; s.ball(x, 8.4 - i * 0.2, 2.1, "s", { ink: 0 }); s.ball(x, 8.4 - i * 0.2, 1.5, () => (on ? "p4" : "k1"), { ink: 0 }); if (on) { s.dot(x - 0.4, 7.9 - i * 0.2, "p5"); s.dot(x + 0.6, 9 - i * 0.2, "p3"); } }
    guard(s, 11.6, 12.2, 3.2, 2.6, "k3", "p3");
  }) });
}

// ---- FUSION RIFLE -- two white arms reaching out either side of nothing, and a caged core behind them. The charge walks out along the arms,
// and when it is there the cage stands open.
{ const pal = { ...ramp("w", WHITE), ...ramp("k", BLACK), ...ramp("o", ["8A2C08", "E86810", "FFA838", "FFE090", "FFFFFF"]), ...ramp("b", GOLD) };
  sprites.push({ path: "Content/Items/Weapons/Ranger/FusionRifle", W: 38, H: 18, frames: 4, ticks: 6,
    ...gun({ W: 38, H: 18, grip: [10, 13], muzzle: [37, 8], kick: [0.18, 5], two: true, glow: ["o1", "o2", "o3", "o4", "o5"], bare: ["o2", "o3", "o4", "o5"] }, pal, (s, f) => {
    s.plate([[0, 6.4], [9, 6], [10, 7.4], [10, 10.4], [5, 11], [2.4, 14.6], [0, 14]], "w", { bevel: 1, face: 4 }); s.plate([[2.4, 8], [7, 7.8], [6, 9.4], [2.4, 11]], "k", { bevel: 0, face: 2, ink: 0 });
    grip(s, 11.4, 11.4, 6, "k", 2, 1.9);
    // the light between the arms
    const far = [22, 26, 31, 37][f];
    for (let x = 21; x < far; x++) { s.dot(x + 0.5, 8.5, f === 3 ? "o5" : x > far - 3 ? "o4" : "o3", { free: true }); if (f > 1 || x < 24) { s.dot(x + 0.5, 7.5, f === 3 ? "o4" : "o2", { free: true }); s.dot(x + 0.5, 9.5, f === 3 ? "o3" : "o2", { free: true }); } }
    // the arms
    s.plate([[18, 2.4], [30, 2], [36.6, 4], [37.4, 6], [35, 6.4], [30, 5.6], [18, 6]], "w", { bevel: 1, face: 4 }); s.plate([[18, 11], [30, 11.4], [35, 10.6], [37.4, 11], [36.4, 13], [30, 14.8], [18, 14.4]], "w", { bevel: 1, face: 3 });
    for (const x of [24, 28, 32]) { const on = x < far; s.dot(x + 0.5, 4.5, on ? "o4" : "k2"); s.dot(x + 0.5, 12.5, on ? "o3" : "k2"); }
    // the cage
    s.plate([[8.6, 4.6], [13, 3], [20.6, 3], [21.6, 5], [21.6, 11.8], [20.6, 13.6], [12, 13.6], [9, 11.8]], "k", { bevel: 1, face: 2 });
    s.ball(16.4, 8.3, [2.4, 3, 3.6, 4.4][f], ({ m }) => (f === 0 ? (m < 0.5 ? "o3" : "o1") : m < 0.35 + f * 0.14 ? "o5" : m < 0.8 ? "o4" : "o3"), { ink: 0 });
    if (f < 3) for (const x of [14, 16.5, 19]) s.stroke([[x, 4], [x, 13]], "b" + (x === 14 ? 4 : 3));
    else { s.stroke([[12.4, 4], [12.4, 13]], "b4"); s.stroke([[20.4, 4], [20.4, 13]], "b3"); s.plate([[12, 0.4], [20, 0], [19.4, 2.2], [13, 2.6]], "w", { bevel: 0.8, face: 4 }); s.plate([[12, 14.4], [19.4, 14.4], [20, 16.6], [13, 16.8]], "w", { bevel: 0.8, face: 3 }); }
    guard(s, 13, 13.4, 3.2, 2.4, "k3", "b4");
  }) });
}

// ---- PULSE ACCELERATOR -- a racing engine: bottle green with a white stripe, two chrome pipes sweeping out of its back and four rings on its
// barrel that light as it goes up the gears.
{ const pal = { ...ramp("g", ["0C2A20", "185038", "2C8450", "68C478", "D4F8C0"]), ...ramp("s", ["303850", "687890", "A8BCC8", "E4F0F0", "FFFFFF"]), ...ramp("k", BLACK), ...ramp("w", WHITE), ...ramp("l", ["3C6010", "80C020", "C4FF50", "F0FFB0", "FFFFFF"]), O: "FF9030", R: "FFE070" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/PulseAccelerator", W: 40, H: 17, frames: 4, ticks: 5,
    ...gun({ W: 40, H: 17, grip: [12, 12], muzzle: [39, 8], kick: [0.12, 3], two: true, glow: ["l2", "l3", "l4", "l5", "O", "R"], bare: ["l3", "l4", "l5", "O", "R"] }, pal, (s, f) => {
    // the pipes
    s.tube([[13, 5], [8, 3.6], [2.4, 1.4]], [[0, 1.3], [8, 1.4], [11, 2]], "s"); s.tube([[13, 8], [8, 6.6], [2.4, 4.8]], [[0, 1.3], [8, 1.4], [11, 2]], "s"); s.dot(2, 1.5, "k1"); s.dot(2, 4.8, "k1");
    if (f) free(s, [[1, 1, "O"], [0, 1, "R"], [1, 4, "O"], ...(f > 1 ? [[0, 4, "R"], [0, 0, "O"]] : []), ...(f > 2 ? [[0, 5, "O"], [1, 0, "R"], [0, 3, "O"], [2, 3, "R"]] : [])]);
    grip(s, 13.4, 10.8, 5.8, "k", 2, 1.9);
    cyl(s, 20, 39, 8, 1.5, "k"); cyl(s, 37, 40, 8, [[0, 1.7], [1, 2.6], [3, 2.6]], "s"); s.dot(39.5, 8.5, f === 3 ? "l5" : "l3");
    for (let i = 0; i < 4; i++) { const x = 22 + i * 3.8, on = i <= f; cyl(s, x, x + 2, 8, 3.8 - i * 0.3, ({ tone }) => (on ? "l" + clamp(tone, 2, 5) : "g" + clamp(tone - 1, 1, 5)), { ink: 1 }); }
    s.plate([[9, 5.6], [13, 3.4], [19, 3.4], [22, 5.4], [22, 10.4], [18, 12.2], [10, 12.2]], "g", { bevel: 1, face: 3 });
    s.stroke([[12.5, 5.5], [20.5, 5.5]], "w5"); s.stroke([[12, 6.5], [21, 6.5]], "w3");
    // the clutch disc
    s.ball(15.4, 9.4, 2, "s", { ink: 1 }); const a = f * 0.7; s.dot(15.4 + Math.cos(a), 9.4 + Math.sin(a), "k1"); s.dot(15.4 - Math.cos(a), 9.4 - Math.sin(a), "k1"); s.dot(19.5, 9.5, on3(f));
    guard(s, 15, 12, 3.2, 2.4, "k3", "l3");
  }) });
}
function on3(f) { return f === 3 ? "O" : f ? "l3" : "k2"; }

// ---- RAILGUN MK II -- two red rails and a horseshoe magnet hung under them, with its six steel rods in a rack on its back, two by two: they go
// out there, and the magnet wants them home.
{ const pal = { ...ramp("r", ["4A0C18", "8C1824", "D03430", "FF7858", "FFD0B0"]), ...ramp("k", BLACK), ...ramp("s", ["343C54", "74849C", "B8C8D4", "F0F8FA", "FFFFFF"]), ...ramp("w", WHITE), O: "FF8030", Y: "FFD890", L: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/RailgunMkII", W: 41, H: 20, frames: 4, ticks: 8,
    ...gun({ W: 41, H: 20, grip: [11, 15], muzzle: [40, 9], kick: [0.3, 8], two: true, glow: ["O", "Y", "L"], bare: ["O", "Y", "L"] }, pal, (s, f) => {
    s.plate([[0, 7], [8, 6.6], [9, 8], [9, 12.4], [6, 12.8], [2, 16.6], [0, 16]], "k", { bevel: 1, face: 3 }); s.stroke([[1.5, 9], [7, 9]], "r3");
    grip(s, 12.4, 13, 6, "k", 2, 2);
    // the magnet
    s.tube([[25, 11], [25, 14.4], [26, 17], [28.4, 18.2], [30.8, 17], [31.8, 14.4], [31.8, 11]], 1.4, ({ t, tone, long }) => (t < 4.8 || t > long - 4.8 ? "w" + tone : "r" + tone), { ink: 2 });
    // the rails
    s.stroke([[20, 9.5], [38, 9.5]], f ? "O" : "k1", { free: true }); s.stroke([[20, 8.5], [38, 8.5]], f > 1 ? "Y" : f ? "O" : "k1", { free: true });
    s.plate([[19, 4.8], [39, 4.8], [41, 6.4], [41, 8], [19, 8]], "r", { bevel: 1, face: 3 }); s.plate([[19, 10.4], [41, 10.4], [41, 11.6], [39, 13], [19, 13]], "r", { bevel: 1, face: 3 });
    for (const x of [22, 34.4]) box(s, x, 4.6, x + 1.8, 13.2, "k", { bevel: 0.6, face: 3, ink: 2 });
    s.plate([[8, 6], [19, 5], [21, 6.4], [21, 12.6], [10, 13.6]], "k", { bevel: 1, face: 3 });
    s.dot(10.5, 8, "k5"); s.dot(18.5, 11.5, "k5"); s.stroke([[12.5, 9.5], [16.5, 9.5]], f ? "O" : "r2"); s.stroke([[12.5, 11], [15.5, 11]], f > 1 ? "Y" : "r1");
    // the rack: three pairs of rods, their points forward
    box(s, 9, 3.6, 21, 5.4, "k", { bevel: 0.6, face: 2 });
    for (let i = 0; i < 3 - f; i++) { const x = 9.4 + i * 1.4, y = 3 - i * 1.3; s.stroke([[x, y + 0.5], [x + 14, y + 0.5]], "s4", { free: true }); s.stroke([[x, y + 1.3], [x + 13, y + 1.3]], "s2", { free: true }); s.dot(x + 14.6, y + 0.5, "L", { free: true }); s.dot(x + 0.4, y + 0.5, "r3"); }
    guard(s, 14, 13.4, 3.2, 2.4, "k3", "r3");
    if (f === 3) free(s, [[27, 13, "Y"], [29, 13, "O"], [28, 15, "Y"], [24, 14, "O"], [33, 14, "O"]]);
  }) });
}

// ---- NOVA CANNON -- a ship's gun, midnight blue, with a gold sun for a mouth and a small star lying in it. Let the star go and the
// mouth is dark; its rays light again as the star out there grows.
{ const pal = { ...ramp("n", ["0E1238", "1C2868", "3448A0", "6480DC", "BCD4FC"]), ...ramp("b", GOLD), ...ramp("k", BLACK), ...ramp("o", ["9A2C14", "F07820", "FFC048", "FFECA0", "FFFFFF"]) };
  sprites.push({ path: "Content/Items/Weapons/Ranger/NovaCannon", W: 37, H: 21, frames: 4, ticks: 7,
    ...gun({ W: 37, H: 21, grip: [9, 15], muzzle: [33, 10], kick: [0.3, 7], two: true, glow: ["o1", "o2", "o3", "o4", "o5"], bare: ["o2", "o3", "o4", "o5"] }, pal, (s, f) => {
    grip(s, 10, 13, 6, "k", 2, 2);
    cyl(s, 0, 3, 10, [[0, 1.6], [1, 2.6], [3, 2.6]], "b"); cyl(s, 2, 5, 10, [[0, 3], [1.4, 4.4], [3, 4.4]], "b");
    cyl(s, 5, 27, 10, [[0, 4.2], [6, 4.2], [14, 3.6], [22, 2.8]], "n"); for (const x of [8.4, 20]) cyl(s, x, x + 1.8, 10, x < 9 ? 5 : 3.9, "b", { ink: 2 });
    s.stroke([[11.5, 9.5], [13.5, 8.5], [16.5, 10.5], [18.5, 9.5]], "n5"); s.dot(11.5, 9.5, "b5"); s.dot(13.5, 8.5, "b5"); s.dot(16.5, 10.5, "b5"); s.dot(18.5, 9.5, "b5");
    // the sun: eight rays round a mouth
    const X = 29.4, Y = 10;
    for (let i = 0; i < 8; i++) {
      const a = (i / 8) * TAU + TAU / 16, lit = f === 0 || i < [0, 3, 6, 8][f], c = Math.cos(a), q = Math.sin(a), at = (r, w) => [X + c * r - q * w, Y + (q * r + c * w)];
      s.plate([at(4, -1.9), at(8.6, 0), at(4, 1.9)], lit && f ? "o" : "b", { bevel: 0.7, face: 4, ink: 0, tones: lit && f ? [5, 4, 3, 3] : [5, 4, 2, 2] });
    }
    s.ball(X, Y, 5.4, "b", { ink: 1 }); s.ball(X, Y, 3.9, () => "k1", { ink: 0 });
    if (f === 0) { s.ball(X, Y, 3.3, ({ m, du, dv }) => (m < 0.5 ? "o5" : m < 0.8 ? "o4" : "o3"), { ink: 0 }); s.dot(X - 2, Y + 1.5, "o3"); s.dot(X + 2, Y - 1, "o3"); }
    else { s.dot(X, Y, f === 3 ? "o5" : "o2"); if (f > 1) { s.dot(X - 1, Y, "o2"); s.dot(X + 1, Y, "o2"); s.dot(X, Y - 1, "o2"); s.dot(X, Y + 1, "o2"); } if (f === 3) { s.dot(X - 1, Y, "o4"); s.dot(X + 1, Y, "o4"); s.dot(X, Y - 1, "o4"); s.dot(X, Y + 1, "o4"); } }
    guard(s, 12, 14, 3.4, 2.6, "b2", "b4");
  }) });
}

// ---- HYPER BEAM -- a long white lance of a gun that ends in two cupped hands. They hold nothing, then a spark, then a ball that
// pushes them apart, and then the whole wave goes out between them.
{ const pal = { ...ramp("w", WHITE), ...ramp("k", BLACK), ...ramp("m", ["6A1058", "C828A0", "FF60D0", "FFB4EC", "FFFFFF"]), ...ramp("b", GOLD) };
  sprites.push({ path: "Content/Items/Weapons/Ranger/HyperBeam", W: 42, H: 18, frames: 4, ticks: 5,
    ...gun({ W: 42, H: 18, grip: [11, 13], muzzle: [40, 8], kick: [0.12, 3], two: true, glow: ["m1", "m2", "m3", "m4", "m5"], bare: ["m2", "m3", "m4", "m5"] }, pal, (s, f) => {
    s.plate([[0, 8.4], [9, 5.4], [11, 6.6], [11, 10.4], [7, 11.4], [3, 12.4]], "w", { bevel: 1, face: 4 }); s.stroke([[3, 9.6], [9, 7.6]], "m2");
    grip(s, 12.4, 11, 6, "k", 2, 1.8);
    s.plate([[9, 5.4], [22, 4.6], [31, 6.4], [31, 10], [22, 12], [11, 12]], "w", { bevel: 1, face: ({ v }) => "w" + (v < 8 ? 4 : 3) });
    s.stroke([[12.5, 8.5], [30, 8.5]], (j) => (f === 0 ? "m1" : j > 17 - f * 7 ? (f === 3 ? "m5" : "m4") : "m2")); s.stroke([[12.5, 9.5], [30, 9.5]], f === 3 ? "m3" : "k3");
    cyl(s, 21, 22.8, 8.4, 4.6, "b", { ink: 2 }); cyl(s, 29.6, 31.4, 8.3, 2.8, "b", { ink: 2 });
    // the hands: shut they are the lance's point, open they are two palms with their fingers spread
    const o = [0, 0.32, 0.74, 0.95][f], r = [0, 1.6, 3, 3.4][f];
    const hand = (k) => {
      const at = (x, y) => { const a = -o * (y < 1 ? 0.6 : 0.62) , c = Math.cos(a), q = Math.sin(a); return [31 + x * c + y * q, 8.4 + k * (y * c - x * q)]; };
      s.plate([at(0, 0.1), at(5, 0), at(9.6, 0), at(9.4, 1.4), at(6, 3.4), at(2, 3.8), at(-0.6, 2.4)], "w", { bevel: 1, face: k < 0 ? 4 : 3, ink: 1 });
      s.stroke([at(4.2, 2.4), at(8.4, 1.2)], "w2"); s.stroke([at(1.6, 2.6), at(3, 2.4)], "b4"); s.dot(...at(9, 0.8), "b4");
    };
    hand(1); hand(-1);
    if (r) s.ball(37, 8.4, r, ({ m }) => (m < 0.55 ? "m5" : m < 0.85 ? "m4" : "m3"), { ink: 0 });
    if (f === 3) for (let x = 36; x < 42; x++) { s.dot(x + 0.5, 8.5, "m5", { free: true }); s.dot(x + 0.5, 7.5, "m5", { free: true }); s.dot(x + 0.5, 9.5, "m5", { free: true }); s.dot(x + 0.5, 6.5, "m3", { free: true }); s.dot(x + 0.5, 10.5, "m3", { free: true }); }
    guard(s, 14, 12, 3.2, 2.4, "k3", "m3");
  }) });
}

// ---- NEUTRON LAUNCHER -- a mortar for one star: a fat steel barrel with lead weights hung on it, and a cradle of three claws with the star
// in it, held away from everything. When the star is out there, the claws hang open.
{ const pal = { ...ramp("s", ["20283C", "44566E", "7890A8", "B8CCD8", "F4FCFC"]), ...ramp("k", BLACK), ...ramp("b", COPPER), ...ramp("z", ["1C3C9C", "4080F0", "90C8FF", "DCF4FF", "FFFFFF"]) };
  sprites.push({ path: "Content/Items/Weapons/Ranger/NeutronLauncher", W: 36, H: 22, frames: 4, ticks: 7,
    ...gun({ W: 36, H: 22, grip: [8, 17], muzzle: [33, 10], kick: [0.3, 7], two: true, glow: ["z1", "z2", "z3", "z4", "z5"], bare: ["z2", "z3", "z4", "z5"] }, pal, (s, f) => {
    const out = f === 3;
    grip(s, 9.4, 15, 6, "k", 2, 2);
    cyl(s, 0, 21, 10, [[0, 5], [2, 6.2], [12, 6.2], [21, 5]], "s"); s.oval(0.8, 10, 1.6, 3.4, () => "k1", { ink: 0 });
    for (const x of [4.6, 10.6, 16.6]) cyl(s, x, x + 2.4, 10, [6.9, 6.9, 6.2][(x - 4.6) / 6 | 0], "k", { ink: 2 });
    // the weights
    for (const x of [13.6, 19]) { s.stroke([[x + 1, 14], [x + 1, 16]], "k4", { free: true }); s.plate([[x, 16], [x + 2.4, 16], [x + 3.2, 20], [x - 0.8, 20]], "b", { bevel: 0.8, face: 3 }); }
    box(s, 7.4, 7.6, 10.2, 12, "k", { bevel: 0.6, face: 1, ink: 0 }); for (let i = 0; i < 3; i++) s.stroke([[8, 8.5 + i * 1.5], [9.6, 8.5 + i * 1.5]], out ? "k3" : i <= f ? "z4" : "z1");
    cyl(s, 20.6, 23.4, 10, 3.6, "b", { ink: 2 });
    // the claws
    const o = out ? 2.2 : 0;
    s.tube([[22, 7.4], [25, 3.2 - o * 0.6], [29.6, 1.8 - o * 0.3], [33.6, 4.2 - o * 1.4]], [[0, 1.6], [8, 1.4], [14, 0.7]], "s", { ink: 1 });
    s.tube([[22, 12.6], [25, 16.8 + o * 0.6], [29.6, 18.2 + o * 0.5], [33.6, 15.8 + o * 1.4]], [[0, 1.6], [8, 1.4], [14, 0.7]], "s", { ink: 1 });
    if (!out) {
      const r = 3.6 + f * 0.6;
      s.ball(28.6, 10, r, ({ m, tone }) => (m < 0.5 ? "z5" : m < 0.78 ? "z4" : tone > 2 ? "z3" : "z2"), { ink: 0 });
      s.stroke([[28.6 - r - 1, 12], [28.6, 10.6], [28.6 + r + 1.4, 8]], "z2", { free: true });
      if (f) free(s, [[33, 7, "z4"], [24, 13, "z3"], ...(f === 2 ? [[30, 4, "z3"], [27, 15, "z3"], [34, 10, "z3"]] : [])]);
    } else { cyl(s, 23, 26, 10, [[0, 2.4], [3, 1.2]], "k", { ink: 0 }); free(s, [[27, 10, "z2"], [29, 8, "z1"], [29, 12, "z1"]]); }
    guard(s, 11.4, 16, 2.6, 2.2, "k3", "z3");
  }) });
}

// ---- QUANTUM RIFLE -- a rifle in two halves with nothing joining them but light, and three blue keys floating in the gap: each is a door left
// on a foe, and the place where it was is an outline.
{ const pal = { ...ramp("t", ["0A2434", "14485C", "28808C", "60C4C4", "C8FCF0"]), ...ramp("k", BLACK), ...ramp("w", WHITE), ...ramp("q", ["2030A0", "4C68F0", "8CB0FF", "D8ECFF", "FFFFFF"]), N: "38C8E0", L: "C8FFFF", v: "B070FF" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/QuantumRifle", W: 39, H: 18, frames: 4, ticks: 8,
    ...gun({ W: 39, H: 18, grip: [10, 13], muzzle: [38, 9], kick: [0.15, 4], two: true, glow: ["q1", "q2", "q3", "q4", "q5", "N", "L", "v"], bare: ["q1", "q2", "q3", "q4", "N", "L", "v"] }, pal, (s, f) => {
    s.plate([[0, 5], [4, 5], [6, 7], [10, 7], [10, 11], [5, 11.6], [3, 14.6], [0, 14.6]], "t", { bevel: 1, face: ({ u }) => "t" + (u < 2.4 ? 2 : 3) }); s.stroke([[1.5, 7], [1.5, 13]], "N");
    grip(s, 11.4, 11.6, 6, "k", 2, 1.8);
    s.plate([[8, 5.4], [17, 5], [18.6, 7], [17, 9], [18.6, 11], [17, 12.6], [10, 12.6]], "t", { bevel: 1, face: 3 }); box(s, 10.6, 7.4, 14.6, 10.4, "k", { bevel: 0.5, face: 1, ink: 0 });
    // the front half, that came along
    s.plate([[27, 5], [33, 5], [36, 7], [36, 11], [33, 12.6], [27, 12.6], [28.6, 11], [27, 9], [28.6, 7]], "t", { bevel: 1, face: 3 });
    cyl(s, 34.6, 39, 9, [[0, 2.6], [2, 2.2], [4.4, 1.7]], "w"); s.dot(38.5, 9.5, "N"); s.stroke([[30.5, 8.5], [33.5, 8.5]], "N"); s.dot(31.5, 10.5, "v");
    // light across the gap
    for (let x = 18; x < 28; x++) { const y = 9 + Math.sin(x * 0.9 + f * 1.6) * 1.1, z = 9 - Math.sin(x * 0.9 + f * 1.6) * 1.1; s.dot(x + 0.5, Math.floor(z) + 0.5, "v", { free: true }); s.dot(x + 0.5, Math.floor(y) + 0.5, x % 3 ? "N" : "L", { free: true }); }
    // the keys: the barrel's missing length is made of them
    for (let i = 0; i < 3; i++) {
      const x = 19.7 + i * 3.6, y = 8.9, here = i >= f;
      if (here) { s.plate([[x, y - 5], [x + 1.9, y], [x, y + 5], [x - 1.9, y]], "q", { bevel: 0.8, face: 4, tones: [5, 4, 3, 2], ink: 0 }); s.dot(x, y - 1, "q5"); s.dot(x, y, "q5"); }
      else free(s, [[x - 0.5, y - 4.4], [x - 1.5, y - 2.4], [x + 0.7, y - 2.4], [x - 1.5, y + 1.6], [x + 0.7, y + 1.6], [x - 0.5, y + 3.6]].map(([a, b]) => [Math.round(a), Math.round(b)]), "q2");
    }
    s.dot(12.5 - 1, 9, f < 3 ? "q4" : "q1"); s.dot(12.5, 9, f < 2 ? "q4" : "q1"); s.dot(13.5, 9, f < 1 ? "q4" : "q1");
    guard(s, 13, 12.4, 3.2, 2.4, "k3", "N");
  }) });
}

// ---- SINGULARITY RIFLE -- a violet spine of a gun grown round a great ring, and in the ring a black hole on a leash. Send it out and the ring
// is empty; it spins the brighter the more the hole has eaten.
{ const pal = { ...ramp("v", ["1C1030", "3C2468", "6844A4", "A080DC", "E4D0FC"]), ...ramp("k", BLACK), ...ramp("o", ["8C2C10", "F07828", "FFC070", "FFF0D0", "FFFFFF"]), ...ramp("p", ["4A1880", "8C3CE0", "C88CFF", "F0DCFF", "FFFFFF"]), X: "000000" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/SingularityRifle", W: 42, H: 21, frames: 4, ticks: 6,
    ...gun({ W: 42, H: 21, grip: [10, 16], muzzle: [41, 9], kick: [0.2, 5], two: true, glow: ["o2", "o3", "o4", "o5", "p2", "p3", "p4", "p5"], bare: ["o2", "o3", "o4", "p2", "p3", "p4", "X"] }, pal, (s, f) => {
    // the stock: three ribs
    s.tube([[13, 8], [7, 6], [1, 2]], [[0, 1.8], [13, 0.9]], "v"); s.tube([[13, 10], [7, 10.4], [0.6, 9]], [[0, 1.8], [13, 0.9]], "v"); s.tube([[12, 12], [7, 14], [3, 17.4]], [[0, 1.7], [12, 0.9]], "v");
    grip(s, 11.4, 14, 6, "k", 2, 1.9);
    // the claws that make the muzzle
    s.tube([[27, 6], [32, 5.4], [37, 6.4], [41.4, 8.4]], [[0, 2], [8, 1.6], [15, 0.8]], "v"); s.tube([[27, 12.6], [32, 13.2], [37, 12], [41.4, 9.8]], [[0, 2], [8, 1.6], [15, 0.8]], "v");
    for (let x = 31; x < 40; x++) s.dot(x + 0.5, 9.5, x % 2 ? "p3" : "p2", { free: true });
    s.plate([[9, 7], [16, 5.6], [18, 7], [18, 12.6], [16, 14], [10, 14]], "v", { bevel: 1, face: 3 }); s.dot(12.5, 9.5, "p4"); s.dot(12.5, 11.5, "p2"); s.stroke([[14.5, 8], [14.5, 12]], "v1");
    // the ring
    s.lay((u, v) => { const x = u - 23.4, y = v - 9.6, r = Math.hypot(x, y); return r < 8.4 && r > 5.8 ? "v" + clamp(Math.round(3 - (x * 0.5 + y * 0.86) / 4.4 + (r > 7 ? 0.4 : -0.6)), 1, 5) : ""; });
    for (let i = 0; i < 4; i++) { const a = i / 4 * TAU + 0.78; s.dot(23.4 + Math.cos(a) * 7.1, 9.6 + Math.sin(a) * 7.1, f ? "p4" : "o4"); }
    if (f === 0) {
      s.ball(23.4, 9.6, 4.4, ({ m }) => (m > 0.8 ? "o4" : "X"), { ink: 0 });
      for (let x = -7; x <= 7; x++) { const y = 0.22 * x; s.dot(23.4 + x, 9.6 + y + 0.5, Math.abs(x) > 5 ? "o2" : "o4", { free: true }); if (Math.abs(x) < 6) s.dot(23.4 + x, 9.6 + y + 1.5, "o3", { free: true }); }
    } else {
      // what is left turns
      s.lay((u, v) => { const x = u - 23.4, y = v - 9.6, r = Math.hypot(x, y); if (r > 5.8) return ""; const a = mod(Math.atan2(y, x) + r * 0.55 - f * 1.3, TAU / 3) / (TAU / 3); return a < 0.16 + f * 0.13 ? (r < 2.4 ? "p5" : f === 3 ? "o4" : "p3") : a < 0.34 + f * 0.13 ? "p2" : "X"; }, { ink: 0 });
      s.dot(23.4, 9.6, "p5");
    }
    guard(s, 13.4, 14, 3, 2.4, "k3", "p3");
  }) });
}

// ---- STELLAR RAILGUN -- a night sky with a barrel: deep blue with a gold crescent for a stock and a constellation inlaid down its whole
// length. As the light gathers its stars are joined one to the next, till the last of them sits in the muzzle.
{ const pal = { ...ramp("n", ["0A0E30", "162058", "28388C", "4C68C8", "A8C0F4"]), ...ramp("b", GOLD), ...ramp("k", BLACK), ...ramp("l", ["6888DC", "90B4FF", "D8E8FF", "FFFFFF", "FFFFFF"]) };
  sprites.push({ path: "Content/Items/Weapons/Ranger/StellarRailgun", W: 44, H: 18, frames: 4, ticks: 9,
    ...gun({ W: 44, H: 18, grip: [13, 13], muzzle: [43, 7], kick: [0.3, 8], two: true, glow: ["l1", "l2", "l3", "l4", "l5"], bare: ["l2", "l3", "l4"] }, pal, (s, f) => {
    // the crescent
    s.lay((u, v) => { const r = Math.hypot(u - 6.6, v - 8), q = Math.hypot(u - 9, v - 7.4); return r < 6.6 && q > 5.2 ? "b" + clamp(Math.round(3.2 - ((u - 6.6) * 0.5 + (v - 8) * 0.86) / 3.4), 1, 5) : ""; });
    cyl(s, 5, 13, 7.6, 1.3, "b", { ink: 1 });
    grip(s, 14.4, 11, 6, "k", 2, 1.8);
    // two rails, the lower one shorter
    s.plate([[14, 3.4], [40, 3.4], [44, 5.4], [42, 6.8], [14, 6.8]], "n", { bevel: 0.9, face: 3 }); s.plate([[14, 8.4], [40, 8.4], [42, 9.6], [38, 11.6], [14, 11.6]], "n", { bevel: 0.9, face: 2 });
    s.stroke([[21, 7.5], [42, 7.5]], (j) => (f === 3 ? "l4" : j < f * 7 ? "l2" : "n1"), { free: true });
    for (const x of [25, 35]) box(s, x, 3, x + 1.6, 12, "b", { bevel: 0.5, face: 3, ink: 2 });
    s.plate([[11, 4.8], [15, 2.6], [21, 2.6], [22.6, 5], [22.6, 11], [20, 12.8], [12, 12.4]], "n", { bevel: 1, face: 3 });
    s.stroke([[12.5, 11.5], [21, 11.5]], "b3"); 
    // the constellation
    const st = [[14, 7], [17, 4.6], [19.6, 8.6], [23.6, 5], [28.4, 10], [32, 5], [38.4, 5.2]];
    const n = [0, 2, 4, 6][f];
    for (let i = 0; i < n; i++) s.stroke([st[i], st[i + 1]].map(([a, b]) => [a + 0.5, b + 0.5]), "l1");
    st.forEach(([a, b], i) => { s.dot(a + 0.5, b + 0.5, i <= n && f ? "l4" : "l2"); if (i % 2 === 1 && i <= n && f) { s.dot(a - 0.5, b + 0.5, "l2"); s.dot(a + 1.5, b + 0.5, "l2"); } });
    if (f === 3) free(s, [[43, 7, "l4"], [42, 7, "l4"], [43, 6, "l3"], [43, 8, "l3"], [42, 5, "l2"], [43, 9, "l2"]]); else s.dot(43, 6, "b4");
    guard(s, 16, 12.6, 3.2, 2.4, "b2", "b4");
  }) });
}

// ---- CELESTIAL BEAM -- an angel's flute: white and gold, a small wing folded for a stock, and at the front a halo with a crystal
// hung in it. Set the crystal down somewhere and the halo keeps the colours it left.
{ const pal = { ...ramp("w", ["585878", "9C9CB4", "D4D0D4", "F8F4E8", "FFFFFF"]), ...ramp("b", GOLD), ...ramp("c", ["5884C8", "98C8F4", "D0F0FF", "FFFFFF", "FFFFFF"]), ...ramp("k", BLACK), A: "FF6464", B: "FFB040", C: "FFF068", D: "60F088", E: "58B8FF", G: "B878FF", L: "FFFFFF" };
  const BOW = ["A", "B", "C", "D", "E", "G"];
  sprites.push({ path: "Content/Items/Weapons/Ranger/CelestialBeam", W: 41, H: 21, frames: 4, ticks: 7,
    ...gun({ W: 41, H: 21, grip: [12, 15], muzzle: [39, 10], kick: [0.2, 5], two: true, glow: ["c2", "c3", "c4", "c5", "A", "B", "C", "D", "E", "G", "L"], bare: ["c2", "c3", "c4", "A", "B", "C", "D", "E", "G", "L"] }, pal, (s, f) => {
    // the wing: three rows of feathers
    s.tube([[14, 8], [9, 5.4], [4, 2.8], [0.6, 2]], [[0, 2], [8, 1.7], [14, 0.8]], "w"); s.tube([[14, 9.6], [9, 8.6], [4, 7.6], [1.4, 7.4]], [[0, 1.9], [8, 1.6], [13, 0.8]], "w"); s.tube([[13.4, 11.4], [9, 11.6], [5, 12.4], [3.2, 13]], [[0, 1.8], [7, 1.5], [11, 0.8]], "w");
    grip(s, 13.4, 12.6, 6.4, "b", 2, 1.7);
    // the flute
    cyl(s, 15, 31, 10, [[0, 2.6], [16, 1.7]], "w"); for (const x of [20, 24, 28]) cyl(s, x, x + 1.4, 10, 2.7, "b", { ink: 1 });
    s.plate([[10, 7.4], [18, 6.6], [19.4, 8.2], [19.4, 12], [12, 13]], "w", { bevel: 1, face: 4 }); s.ball(15, 9.8, 1.9, "b", { ink: 0 }); s.dot(15, 9.8, f ? BOW[(f * 2) % 6] : "c3");
    // the halo
    s.lay((u, v) => { const r = Math.hypot(u - 34.4, (v - 10) * 0.86); return r < 6 && r > 4.1 ? "b" + clamp(Math.round(3.4 - ((u - 34.4) * 0.5 + (v - 10) * 0.86) / 2.6), 1, 5) : ""; });
    s.plate([[34.4, 0], [35.8, 3.4], [33, 3.4]], "b", { bevel: 0.5, face: 4, ink: 0 }); s.plate([[33, 16.6], [35.8, 16.6], [34.4, 20]], "b", { bevel: 0.5, face: 2, ink: 0 });
    if (!f) { s.plate([[34.4, 5.8], [36.9, 10], [34.4, 14.4], [31.9, 10]], "c", { bevel: 0.9, face: 3, tones: [4, 3, 2, 1], ink: 0 }); s.stroke([[34.4, 7], [34.4, 13]], "c4"); s.dot(33.5, 9, "L"); }
    else for (let y = 5; y < 15; y++) for (let x = 30; x < 39; x++) { const r = Math.hypot(x + 0.5 - 34.4, (y + 0.5 - 10) * 0.86); if (r > 4.1) continue; const a = mod(Math.floor((Math.atan2(y + 0.5 - 10, x + 0.5 - 34.4) / TAU) * 6 + r * 0.35 + f * 2), 6); s.dot(x + 0.5, y + 0.5, r < 1.2 ? "L" : BOW[a], { free: true }); }
    guard(s, 15, 12.8, 3, 2.4, "b2", "b4");
  }) });
}

// ---- ANTIMATTER CANNON -- two glass tanks that must never meet, one blue and one rose, in a black iron cradle with a wall of lead between
// them. What it fires it takes from one or the other, and the glass is empty while its matter is out.
{ const pal = { ...ramp("k", ["0E0C16", "242230", "403E52", "68667E", "A8A6BC"]), ...ramp("w", WHITE), ...ramp("g", ["34384C", "5C6478", "98A4B4", "D8E4EC", "FFFFFF"]), ...ramp("u", ["103C90", "2C80F0", "70C8FF", "CCF4FF", "FFFFFF"]), ...ramp("p", ["6C0C58", "D028A0", "FF70CC", "FFC4F0", "FFFFFF"]), ...ramp("y", ["6A3C10", "B07818", "ECB828", "FFE468", "FFFBCC"]) };
  sprites.push({ path: "Content/Items/Weapons/Ranger/AntimatterCannon", W: 40, H: 22, frames: 4, ticks: 7,
    ...gun({ W: 40, H: 22, grip: [9, 17], muzzle: [39, 10], kick: [0.3, 8], two: true, glow: ["u1", "u2", "u3", "u4", "u5", "p1", "p2", "p3", "p4", "p5"], bare: ["u3", "u4", "p3", "p4"] }, pal, (s, f) => {
    const left = f === 0 || f === 2, right = f === 0 || f === 1;
    s.tube([[7, 9.4], [1.6, 9.4], [1.6, 17]], 1.2, "k"); s.tube([[7, 14.4], [2.6, 14.4]], 1, "k", { ink: 0 }); s.stroke([[1.5, 11.5], [1.5, 16]], "y3");
    grip(s, 10.4, 15, 6, "k", 2, 2);
    // the bore
    cyl(s, 28, 40, 10.4, [[0, 3.6], [6, 2.8], [8, 4], [12, 3.6]], "k"); cyl(s, 30.4, 32, 10.4, 4.2, "w", { ink: 2 }); s.oval(39.4, 10.4, 1.4, 2.9, () => "k1", { ink: 0 });
    s.stroke([[33.5, 9], [37, 9]], left ? "u3" : "k2"); s.stroke([[33.5, 11.5], [37, 11.5]], right ? "p3" : "k2"); s.dot(39, 9.5, left ? "u3" : "k1"); s.dot(39, 11, right ? "p3" : "k1");
    // the cradle
    s.plate([[6, 9], [30, 9], [30, 15], [28, 17], [9, 17], [6, 15]], "k", { bevel: 1, face: 2 });
    for (const [x, on, m] of [[13, left, "u"], [23.4, right, "p"]]) {
      cyl(s, x - 1.6, x + 1.6, 2.6, 1.6, "w", { ink: 2 }); s.ball(x, 9.2, 5.6, "g", { ink: 1 });
      s.ball(x, 9.2, 4.4, ({ du, dv, m: r, u, v }) => { if (!on) return dv < -0.45 && du < 0 ? "g3" : r > 0.85 ? "g1" : "k1"; const w = Math.sin(du * 5 + dv * 4 + f * 2) + Math.sin(dv * 6 - du * 3 - f); return r < 0.32 ? m + 5 : w > 0.9 ? m + 4 : r > 0.82 ? m + 1 : w < -0.8 ? m + 2 : m + 3; }, { ink: 0 });
      s.dot(x - 2.4, 7, "g5"); s.dot(x - 1.4, 6, "g5");
      if (!on) { s.dot(x, 9.5, m + 2); s.dot(x + 1, 10.5, m + 1); }
    }
    box(s, 17.2, 5, 19.4, 18, "w", { bevel: 0.7, face: 3, ink: 2 }); for (const y of [8, 12, 16]) s.dot(18.4, y + 0.5, "k2");
    for (let x = 9; x < 28; x += 3) if (x < 17 || x > 19) s.stroke([[x, 16.5], [x + 1.4, 15.5]], "y3");
    guard(s, 12, 17, 3, 2.2, "k3", "y4");
  }) });
}

// ---- ETERNIA REACTOR CANNON -- the last gun: two reactors side by side in a white and gold hull that opens like a beetle's back. Shut, a slit,
// ajar, and then both cores bare with the wing cases up.
{ const pal = { ...ramp("w", WHITE), ...ramp("b", GOLD), ...ramp("k", BLACK), ...ramp("c", ["145C80", "24B8E0", "78F4FF", "D4FFFF", "FFFFFF"]), ...ramp("v", ["40187C", "8444E0", "C088FF", "ECD4FF", "FFFFFF"]) };
  sprites.push({ path: "Content/Items/Weapons/Ranger/EterniaReactorCannon", W: 43, H: 24, frames: 4, ticks: 7,
    ...gun({ W: 43, H: 24, grip: [10, 19], muzzle: [42, 12], kick: [0.3, 8], two: true, glow: ["c1", "c2", "c3", "c4", "c5", "v2", "v3", "v4", "v5"], bare: ["c3", "c4", "v3", "v4"] }, pal, (s, f) => {
    s.tube([[3, 11], [9, 11]], 1.2, "b"); s.plate([[0, 7.6], [2.6, 6.4], [4, 7.6], [4, 16.6], [1.6, 20.4], [0, 20]], "w", { bevel: 1, face: 4 }); s.stroke([[2.5, 9.5], [2.5, 16]], "b4");
    grip(s, 11.4, 17, 6, "k", 2, 2);
    // the twin bores
    for (const [y, m] of [[7.6, "c"], [16.4, "v"]]) { cyl(s, 26, 42, y, 2, "k"); cyl(s, 38.6, 43, y, 2.7, "b"); s.dot(42.5, y + 0.1, f ? m + 4 : "k1"); s.stroke([[29, y + 0.1], [37, y + 0.1]], (j) => (f === 3 ? m + 5 : j < f * 4 ? m + 3 : "k1")); }
    
    // the cores
    s.plate([[8, 7], [28, 6.4], [30, 8.4], [30, 16], [27, 18], [9, 18]], "k", { bevel: 1, face: 2 });
    for (const [x, m] of [[13.4, "c"], [23, "v"]]) {
      const r = [2, 3, 4, 4.6][f];
      s.ball(x, 12, r, ({ m: q, du, dv }) => (q < 0.42 ? m + 5 : q < 0.72 ? m + 4 : m + 3), { ink: 0 });
      if (f === 3) s.lay((u, v) => { const d = Math.hypot(u - x, v - 12); return d < 5.6 && d > 4.7 ? "b" + (v < 12 ? 5 : 3) : ""; }, { ink: 0 });
    }
    // the wing cases, further up each time; the lower ones go down
    const up = [0, 1.4, 3.2, 5][f], lean = [0, 0, 1, 2.4][f];
    s.plate([[8 - lean, 7 - up * 0.7], [12, 4 - up * 0.7], [18.2, 4 - up * 0.7], [18.2, 11.8 - up * 1.5], [8, 11.8 - up * 1.3]], "w", { bevel: 1, face: 4, ink: 2 });
    s.plate([[18.4, 4.6 - up * 0.7], [25, 3.8 - up * 0.7], [30 + lean, 6 - up * 0.5], [30, 11.8 - up * 1.3], [18.4, 11.8 - up * 1.5]], "w", { bevel: 1, face: 4, ink: 2 });
    s.plate([[8, 12.4 + up * 0.9], [30, 12.4 + up * 0.9], [27, 18.4 + up * 0.25], [11, 18.4 + up * 0.25]], "w", { bevel: 1, face: 3, ink: 2 });
    s.stroke([[8.5, 10.6 - up * 1.3], [17, 10.6 - up * 1.5]], "b4"); s.stroke([[19.5, 10.6 - up * 1.5], [28.6, 10.6 - up * 1.3]], "b4"); s.stroke([[9, 13.6 + up * 0.9], [28, 13.6 + up * 0.9]], "b3");
    s.dot(12.5, 7.4 - up, "c3"); s.dot(24.5, 7.4 - up, "v3");
    if (f > 1) for (const x of [7.5, 18.3, 28.5]) s.stroke([[x, 11 - up * 1.35], [x, 7.5]], x === 18.3 ? "b3" : "b2", { free: true });   // the hinges
    guard(s, 13, 18.6, 3, 2.4, "b2", "b4");
  }) });
}

module.exports = { name: "EnergyGuns", sprites };
