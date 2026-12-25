// THE NINE GUNS OF THE LAB, drawn a second time (D-078, 2026-12-24): half-finished things, each built round one idea and
// nothing else -- three coils, a fork, magnets that turn over, little towers on a rail, a trigger box with an
// aerial, a jar of plasma, a glass pipe, two bare rails, a boiler. Their FRAMES ARE WHAT THEY HOLD (HeldFrame in the
// C# of each): the coins left in the clip, the charge, the pole, the coils still on the rail, the mines out
// there, the pumps, the threads, the focus, the heat.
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
const wrapped = (m, turn = 2.4) => ({ t, d, tone }) => m + clamp(mod(t + d * 0.8, turn) < 0.8 ? 1 : tone, 1, 5);
const gun = (o, palette, draw) => ({ palette, dark: o.dark || "0C0A10", glow: o.glow || "", bare: o.bare || [], held: { grip: o.grip, muzzle: o.muzzle, kick: o.kick, two: !!o.two },
  draw: (f) => { const s = F.flat(o.W, o.H, palette); draw(s, f); return s.g; } });

const STEEL = ["23283A", "424C62", "6E7C92", "A6B4C2", "EAF2F4"];
const IRON = ["1C1A24", "383642", "5E5C68", "8E8C94", "CCCAC8"];
const COPPER = ["4A1C18", "84382A", "BC6238", "E89A5A", "FFD8A4"];
const BRASS = ["5C2C1A", "9A6020", "D8982E", "F8D05A", "FFF4B4"];

// ---- COIL PISTOL -- a blue bakelite grip and three fat copper coils on a bare rod, and that is all of it. Its coins stand in a
// clip on its back: one goes up, and one coil wakes.
{ const pal = { ...ramp("n", ["141E44", "24387A", "3C60B4", "74A0E0", "C4E4FC"]), ...ramp("m", STEEL), ...ramp("c", COPPER), ...ramp("b", BRASS), ...ramp("e", ["2060C8", "4CA0FF", "8CD8FF", "D4F8FF", "FFFFFF"]) };
  sprites.push({ path: "Content/Items/Weapons/Ranger/CoilPistol", W: 27, H: 17, frames: 4, ticks: 7,
    ...gun({ W: 27, H: 17, grip: [6, 11], muzzle: [26, 7], kick: [0.2, 3], glow: ["e1", "e2", "e3", "e4", "e5"], bare: ["e2", "e3"] }, pal, (s, f) => {
    s.plate([[3.4, 8], [9, 8], [8, 11.4], [7.4, 16.6], [2, 16.6], [3, 12]], "n", { bevel: 1, face: ({ v }) => "n" + (mod(v, 2) < 1 ? 2 : 3) });
    s.dot(5.5, 14.5, "b4");
    cyl(s, 8, 27, 7.4, 1.1, "m"); s.dot(26.5, 7.5, "m1");                                                       // the rod
    s.plate([[2, 5], [9.6, 4.4], [10.4, 6], [10.4, 9.6], [3.4, 10.4]], "n", { bevel: 1, face: 3 }); s.dot(8.5, 8.5, "b4");
    // the coins in the clip
    s.stroke([[2.5, 4.5], [8.5, 4.5]], "m2", { free: true });
    for (let i = 0; i < 3 - f; i++) { const x = 2 + i * 2; box(s, x, 0.6, x + 1.9, 4.6, "b", { bevel: 0.7, face: 4, ink: 1 }); }
    if (f) free(s, [[8, 3]], "b2");
    // the coils: turns of thick wire, side on
    [[11, 4.6], [16, 4], [21, 3.4]].forEach(([x, r], i) => {
      const on = i < f;
      cyl(s, x, x + 4, 7.4, r, ({ t, d, tone }) => { const seam = mod(t + d * 0.16, 1.4) < 0.42; return on ? "e" + clamp(seam ? 1 : tone + (f === 3 ? 1 : 0), 1, 5) : "c" + clamp(seam ? 1 : tone, 1, 5); });
      if (on) free(s, [[x + 1, Math.round(7.4 - r) - 2], [x + 3, Math.round(7.4 + r)]], "e2");
    });
    s.stroke([[9.5, 10.5], [11.5, 12.5], [14.5, 11.5]], "b2", { free: true });                                   // the wire to them
    guard(s, 8, 9.8, 3, 2.6, "m2", "m4");
  }) });
}

// ---- SPARK CARBINE -- a tuning fork on a black rubber gun, with a glass battery for a belly: the charge climbs in the battery,
// and when it is full it jumps from tine to tine.
{ const pal = { ...ramp("k", ["14121A", "2A2834", "464452", "6E6C7A", "A8A6AE"]), ...ramp("y", ["6A3C10", "B07818", "ECB828", "FFE468", "FFFBCC"]), ...ramp("c", COPPER), ...ramp("g", ["2C4048", "54747C", "8CB0B0", "C4E0D8", "FFFFFF"]), L: "FFFFFF", M: "FFF078", N: "FFB020" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/SparkCarbine", W: 34, H: 17, frames: 4, ticks: 6,
    ...gun({ W: 34, H: 17, grip: [10, 10], muzzle: [33, 6], kick: [0.15, 3], glow: ["L", "M", "N"], bare: ["L", "M", "N"] }, pal, (s, f) => {
    s.stroke([[10, 5.5], [1.5, 5.5]], "k3", { free: true }); s.stroke([[10, 9.5], [1.5, 12.5]], "k2", { free: true });     // a wire stock
    box(s, 0, 4, 2.4, 14, "k", { bevel: 0.8, face: 3 });
    s.tube([[11, 8.6], [9.6, 12], [9, 15]], [[0, 1.8], [6, 2]], wrapped("k", 2));
    // the fork
    s.tube([[33.6, 1.6], [25, 1.8], [22.4, 3.4], [21.6, 6.6], [22.4, 9.8], [25, 11.4], [33.6, 11.6]], 1.15, "c", { ink: 0 });
    s.dot(33, 1.5, "c5"); s.dot(33, 11.5, "c4");
    cyl(s, 17, 22.6, 6.6, 1.6, ({ t, tone }) => "y" + clamp(mod(t, 2) < 0.7 ? 1 : tone, 1, 5));
    s.plate([[8, 4], [17.6, 3.6], [18.6, 5], [18.6, 9.4], [9, 9.8]], "k", { bevel: 1, face: ({ u, v }) => (mod(u + v * 0.9, 5) < 1.7 ? "y3" : "k3") });
    s.dot(10, 5.5, "k5");
    // the battery: a jar on its side, filling
    const full = [0, 2.4, 4.6, 7][f];
    cyl(s, 12, 19.4, 12.2, 2.3, ({ t, d, tone }) => (t < 1 || t > 6.4 ? "y" + clamp(tone, 2, 5) : t - 0.8 < full && d > -1.7 ? (t - 0.8 > full - 1.1 && f < 3 ? "M" : d < -0.4 ? "L" : f === 3 ? "M" : "N") : "g" + (d < -1 ? 5 : d < 0.6 ? 2 : 1)));
    s.stroke([[19.5, 11.5], [21.5, 10.5]], "c3", { free: true });
    guard(s, 11, 9.4, 1.2, 0.01, "k3", "y4");
    const arcs = [[], [[27, 3], [31, 9]], [[26, 3], [27, 4], [29, 9], [28, 8], [32, 3], [32, 4]], [[30, 3], [29, 4], [30, 5], [31, 6], [30, 7], [29, 8], [30, 9], [25, 4], [26, 5], [25, 8], [26, 7], [33, 5, "N"], [33, 7, "N"], [27, 6, "N"]]][f];
    free(s, arcs.map((q, i) => (q[2] ? q : [q[0], q[1], i % 3 === 0 ? "L" : "M"])));
  }) });
}

// ---- ELECTROMAGNETIC RIFLE -- two horseshoe magnets astride a long barrel. North, they stand on it, red; turned round, they hang
// under it, blue. While it fires the field stands out between their feet.
{ const pal = { ...ramp("m", ["1E2436", "3A465E", "60708A", "98A8BA", "E4EEF2"]), ...ramp("r", ["54101C", "9C1C28", "DC3C38", "FF8468", "FFD4B8"]), ...ramp("u", ["14205C", "2444A8", "3C7CEC", "80BCFF", "D8F0FF"]), ...ramp("w", ["5C5C68", "9898A0", "D0D0D0", "F4F4F0", "FFFFFF"]), ...ramp("k", IRON), L: "FFFFFF", R: "FFA088", U: "98D0FF" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/ElectromagneticRifle", W: 38, H: 19, frames: 4, ticks: 7,
    ...gun({ W: 38, H: 19, grip: [11, 12], muzzle: [37, 9], kick: [0.18, 5], two: true, glow: ["L", "R", "U"], bare: ["R", "U"] }, pal, (s, f) => {
    const south = f > 1, on = f % 2 === 1, y = 9, p = south ? "u" : "r", way = south ? 1 : -1;
    s.plate([[0, 7], [9, 6], [13, 6.6], [13, 11], [9, 11.4], [2, 14.6], [0, 13.6]], "k", { bevel: 1, face: ({ u }) => "k" + (u > 3 && u < 4.4 ? 5 : 3) });
    s.plate([[2.6, 9], [7, 8.4], [7, 10], [3, 11.8]], "k", { bevel: 0.4, face: 1, tones: [1, 1, 1, 1], ink: 0 });
    s.tube([[13, 10], [11.4, 13], [10.8, 16]], [[0, 1.8], [6, 2.1]], wrapped("k", 2));
    cyl(s, 13, 38, y, 1.7, "m"); cyl(s, 35.6, 38, y, 2.2, "m"); s.dot(37.5, y + 0.4, "m1");
    s.plate([[9, 6], [18, 5.6], [19, 7], [19, 11.4], [10, 12]], "m", { bevel: 1, face: 3 }); s.dot(11.5, 8.5, p + "4"); s.dot(16.5, 8.5, "m5"); s.dot(16.5, 10, "m1");
    [20.4, 29.8].forEach((x) => {
      const foot = y - way * 1.4;
      s.tube([[x, foot], [x, y + way * 4], [x + 0.7, y + way * 6.2], [x + 2.5, y + way * 7.2], [x + 4.3, y + way * 6.2], [x + 5, y + way * 4], [x + 5, foot]], 1.15, ({ t, tone, long }) => (t < 3 || t > long - 3 ? "w" + clamp(tone, 2, 5) : p + tone), { ink: 2 });
      if (on) free(s, [[x + 2 | 0, y + way * 2.4 | 0, "L"], [x + 3 | 0, y + way * 3.4 | 0, "L"], [x + 2 | 0, y + way * 4.4 | 0, south ? "U" : "R"]]);
    });
    if (on) free(s, [[18, y + way * 6], [26, y + way * 8], [36, y + way * 5], [27, y + way * 5]], south ? "U" : "R");
    guard(s, 13.4, 11.6, 3.6, 2.8, "m2", "m4");
  }) });
}

// ---- EXPERIMENTAL PHOTON RIFLE -- white enamel, a clear glass pipe for a barrel and a prism as big as a fist behind it. The light it left
// in the air is in its glass: a colour, three, and then the whole rainbow.
{ const pal = { ...ramp("e", ["4C5068", "8C94A8", "C4CCD4", "ECF0EC", "FFFFFF"]), ...ramp("g", ["3C6078", "74A8BC", "A8D8E0", "DCF8F8", "FFFFFF"]), ...ramp("b", BRASS), ...ramp("k", IRON), A: "FF5C5C", B: "FFB040", C: "FFF068", D: "60F088", E: "58B8FF", G: "B878FF", L: "FFFFFF", q: "CFF4F8" };
  const BOW = ["A", "B", "C", "D", "E", "G"];
  sprites.push({ path: "Content/Items/Weapons/Ranger/ExperimentalPhotonRifle", W: 40, H: 18, frames: 4, ticks: 6,
    ...gun({ W: 40, H: 18, grip: [11, 12], muzzle: [39, 9], kick: [0.15, 4], two: true, glow: ["A", "B", "C", "D", "E", "G", "L"], bare: ["A", "B", "C", "D", "E", "G"] }, pal, (s, f) => {
    const n = [0, 2, 4, 6][f];
    s.plate([[0, 8], [8, 7.4], [12, 8], [12, 11.4], [8, 12], [1.6, 15], [0, 14]], "e", { bevel: 1, face: 4 }); s.stroke([[2, 10], [2, 13]], "b3");
    s.tube([[12.6, 10.6], [11.2, 13.4], [10.6, 16]], [[0, 1.8], [6, 2]], "k");
    // the pipe, and what is in it
    cyl(s, 18, 38, 9.4, 2.7, ({ t, d }) => { const lane = Math.floor((d + 1.5) / 0.5); if (Math.abs(d) < 1.5 && n) { const c = n === 6 ? lane : Math.floor(((d + 1.5) / 3) * n); return mod(t * 0.9 - f, 9) < 1.2 ? "L" : BOW[clamp(c + (n === 2 ? 3 : n === 4 ? 1 : 0), 0, 5)]; } return "g" + (d < -1.8 ? 5 : d < -0.6 ? 3 : d < 1.6 ? 2 : 1); });
    for (const x of [18, 25, 32]) cyl(s, x, x + 1.6, 9.4, 3.1, "b", { ink: 2 });
    cyl(s, 37, 40, 9.4, [[0, 3.2], [3, 2.6]], "e"); s.dot(39.5, 9.5, "k1");
    s.plate([[10, 7.4], [18.4, 7], [19, 8.4], [19, 12], [11, 12.6]], "e", { bevel: 1, face: 4 }); s.dot(17.5, 10.5, n ? "D" : "k3");
    // the prism
    s.plate([[14.6, 0.2], [19.4, 8], [9.8, 8]], "g", { bevel: 1, face: ({ u, v }) => { if (!n) return "g" + (u + v * 0.6 < 16 ? 4 : 2); const c = Math.floor((v - 2.4 + (u - 14) * 0.35) * 1.2); return c >= 0 && c < n ? BOW[c] : "g4"; } });
    s.dot(14.5, 2.5, "g5");
    if (f > 1) free(s, [[20, 3, "C"], [21, 4, "E"]].slice(0, f - 1));
    if (f === 3) free(s, [[9, 2, "A"], [8, 4, "G"], [15, 0, "L"], [21, 2, "D"], [22, 5, "G"]]);
    guard(s, 12.6, 12.2, 3.4, 2.6, "e2", "b4");
  }) });
}

// ---- EXPERIMENTAL PLASMA SHOTGUN -- a farm shotgun, rust and scratches, with a jar of pink plasma screwed onto its back and a wooden
// pump. Each pump drives the slide home and the jar fills; the third one makes it boil over.
{ const pal = { ...ramp("r", ["2C1C24", "54343A", "86564C", "B8846A", "ECC8A4"]), ...ramp("w", ["3C2018", "6C3C22", "A4622E", "D89850", "FCD898"]), ...ramp("k", IRON), ...ramp("g", ["48345C", "7C6890", "B4A4C0", "E0D8E8", "FFFFFF"]), ...ramp("b", BRASS), ...ramp("p", ["7C1470", "C82CA8", "FF60CC", "FFA8E4", "FFF0FC"]) };
  sprites.push({ path: "Content/Items/Weapons/Ranger/ExperimentalPlasmaShotgun", W: 37, H: 20, frames: 4, ticks: 7,
    ...gun({ W: 37, H: 20, grip: [10, 14], muzzle: [36, 11], kick: [0.35, 7], two: true, glow: ["p1", "p2", "p3", "p4", "p5"], bare: ["p2", "p3", "p4"] }, pal, (s, f) => {
    s.plate([[0, 11], [9, 9], [12, 9.4], [12, 13.6], [9, 14], [1.6, 18.4], [0, 17.6]], "w", { bevel: 1, face: ({ u, v }) => "w" + (mod(u * 0.5 + v * 1.4, 4) < 1 ? 2 : 3) });
    s.tube([[12, 13], [10.6, 15.6], [10, 18]], [[0, 1.8], [5, 2]], "w");
    // two barrels, one over the other, and a flared mouth
    cyl(s, 16, 36, 13.6, 1.5, "k"); cyl(s, 16, 36, 10.6, 1.9, ({ t, tone }) => "k" + clamp(mod(t * 5.7, 7) < 0.9 ? tone + 1 : tone, 1, 5));
    s.plate([[33.4, 8.4], [36.8, 7.4], [36.8, 15.8], [33.4, 14.8]], "k", { bevel: 1, face: 3 }); s.stroke([[36.4, 9], [36.4, 14]], "k1");
    // the pump, further back each time
    const x = 24.4 - f * 1.7;
    cyl(s, x, x + 7, 14.4, 2.1, ({ t, tone }) => "w" + clamp(mod(t, 1.8) < 0.7 ? 1 : tone, 1, 5));
    s.plate([[9, 9], [19.6, 8.4], [20.6, 10], [20.6, 14], [11, 14.6]], "r", { bevel: 1, face: 3 });
    s.stroke([[12, 11.5], [15, 10.5]], "r5"); s.stroke([[14, 13], [18, 12]], "r4"); s.dot(18.5, 10.5, "b4"); s.dot(11.5, 10, "b4");
    // the jar
    const line = [5.6, 4.6, 3.2, 1.6][f];
    cyl(s, 10.4, 20.4, 5, 3.6, ({ t, d }) => { const y = 5 + d; if (t < 1.4 || t > 8.6) return "b" + (d < -2 ? 5 : d < 0 ? 4 : d < 1.6 ? 3 : 2); if (y > line + (f ? 0.5 * Math.sin(t * 1.6 + f * 2) : 0)) return "p" + (y < line + 1.1 ? 5 : mod(t * 2.3 + d * 3.1 + f * 1.7, 5) < 0.9 ? 5 : d < 1 ? (f === 3 ? 4 : 3) : f === 3 ? 3 : 2); return "g" + (d < -2.2 ? 5 : t < 3 ? 4 : 2); });
    s.stroke([[20.5, 6.5], [22.5, 7.5], [22.5, 9.5]], "b3", { free: true });                                    // the pipe down to the breech
    if (f > 1) free(s, [[13, 0], [17, 0]], "p3");
    if (f === 3) free(s, [[15, 0, "p4"], [19, 1, "p4"], [9, 3, "p3"], [22, 4, "p3"], [23, 6, "p4"], [9, 6, "p2"]]);
    guard(s, 12.6, 14.2, 3.8, 2.6, "k3", "b4");
  }) });
}

// ---- PULSE LAUNCHER -- a drain pipe in army green with a mouth to swallow a fist, a trigger box bolted on its side and an aerial. A lamp comes on
// for what waits out there, and the aerial goes up.
{ const pal = { ...ramp("o", ["1C2A24", "35493A", "5A7448", "8CA462", "D0DC9C"]), ...ramp("k", IRON), ...ramp("r", ["5C2010", "A83C14", "F06C20", "FFA850", "FFE0A0"]), ...ramp("m", STEEL), ...ramp("p", ["0C5040", "18A070", "50F0A0", "B0FFD0", "FFFFFF"]) };
  sprites.push({ path: "Content/Items/Weapons/Ranger/PulseLauncher", W: 35, H: 20, frames: 4, ticks: 8,
    ...gun({ W: 35, H: 20, grip: [11, 14], muzzle: [34, 10], kick: [0.3, 6], two: true, glow: ["p2", "p3", "p4", "p5"], bare: ["p3", "p4"] }, pal, (s, f) => {
    s.tube([[13, 13], [11.6, 15.8], [11, 18.4]], [[0, 1.9], [5, 2.1]], wrapped("k", 2)); s.tube([[23.6, 13.6], [23.4, 17.6]], 1.6, wrapped("k", 2));
    cyl(s, 0, 34, 10, 3.6, ({ t, tone }) => (t > 6 && t < 8 ? "r" + tone : "o" + clamp(mod(t, 9) < 0.7 ? 1 : tone, 1, 5)));                    // the pipe
    cyl(s, 0, 2.6, 10, 4.4, "o", { ink: 2 });
    cyl(s, 28, 35, 10, [[0, 4], [2, 5.2], [7, 5.4]], ({ t, tone }) => (t > 2 && t < 3.6 ? "r" + tone : "o" + tone));                                // the mouth
    s.oval(34, 10, 1.6, 4.2, () => "k1", { ink: 0 }); if (f) s.oval(33.8, 10.6, 0.9, 2.2, ({ m }) => "p" + (f === 3 ? (m < 0.6 ? 5 : 3) : 2), { ink: 0 });
    // the trigger box, with its lamps
    s.plate([[11, 3.6], [23, 3.6], [23.6, 5], [23.6, 10.4], [11, 10.4]], "k", { bevel: 1, face: 3 });
    const lit = [0, 1, 3, 5][f];
    for (let i = 0; i < 5; i++) { const x = 12.5 + i * 2; s.dot(x, 5.5, i < lit ? "p5" : "k1"); s.dot(x, 6.5, i < lit ? "p3" : "k1"); }
    s.stroke([[12.5, 8.5], [18.5, 8.5]], f ? "p2" : "k2"); s.ball(21.4, 8.4, 1.1, "r", { ink: 1 }); if (f === 3) s.dot(21.5, 8.5, "r5");
    const up = [3, 1.6, 0.4, 0.4][f];
    s.stroke([[12.5, 3.5], [9.5 + (f > 1 ? 0 : 0.6), up]], "m4", { free: true }); s.dot(9.5 + (f > 1 ? 0 : 0.6), up, f ? "p4" : "r4", { free: true });
    if (f > 1) free(s, [[7, 0], [6, 2], [12, 0]], "p3");
    if (f === 3) free(s, [[4, 1], [4, 3], [14, 1]], "p2");
    guard(s, 13.8, 13.4, 3.8, 2.6, "k3", "r4");
  }) });
}

// ---- RAILGUN PROTOTYPE -- nothing but two rails, the porcelain that holds them apart, a rack of capacitors, and cable. The current creeps
// out along the rails until they are white from end to end. Its two legs are folded under it.
{ const pal = { ...ramp("m", ["262A38", "4C5466", "7C8898", "B4BEC6", "F4F6F2"]), ...ramp("w", ["60607C", "A4A4B8", "DCDCE0", "FFFFFF", "FFFFFF"]), ...ramp("n", ["101C40", "1E3A7C", "3064BC", "60A0E8", "B8E0FF"]), ...ramp("k", IRON), ...ramp("h", ["8C2C10", "E06018", "FFA030", "FFDC78", "FFFFF0"]) };
  sprites.push({ path: "Content/Items/Weapons/Ranger/RailgunPrototype", W: 43, H: 18, frames: 4, ticks: 8,
    ...gun({ W: 43, H: 18, grip: [12, 12], muzzle: [42, 7], kick: [0.3, 8], two: true, glow: ["h1", "h2", "h3", "h4", "h5"], bare: ["h2", "h3"] }, pal, (s, f) => {
    const far = [0, 9, 18, 27][f];
    s.stroke([[33, 11.5], [21, 14.5]], "k4", { free: true }); s.stroke([[33, 12.5], [21, 15.5]], "k2", { free: true }); free(s, [[20, 14], [20, 15], [19, 15]], "k3");     // the legs, folded
    s.stroke([[1.5, 6.5], [10, 6.5]], "m3", { free: true }); s.stroke([[1.5, 11.5], [11, 9.5]], "m2", { free: true }); box(s, 0, 4.4, 2.4, 13.4, "k", { bevel: 0.8, face: 3 });
    s.tube([[14, 10.6], [12.4, 13.4], [11.8, 16]], [[0, 1.8], [5, 2]], wrapped("k", 2));
    const rail = (y) => cyl(s, 15, 43, y, 1.35, ({ t, tone }) => (t < far ? "h" + clamp((t > far - 3 ? 1 : 2) + (f === 3 ? 1 : 0) + Math.floor(tone / 2), 1, 5) : "m" + tone));
    rail(3.8); rail(10.4);
    if (f) for (let x = 17; x < 15 + far; x += 3) free(s, [[x, 6 + mod(x, 2)], [x + 1, 7 - mod(x, 2)]], f === 3 ? "h5" : "h3");
    for (const x of [19.4, 27, 34.6]) { box(s, x, 1.6, x + 2.6, 12.6, "w", { bevel: 0.8, face: 3, ink: 2 }); s.dot(x + 1.3, 3.5, "k2"); s.dot(x + 1.3, 10.5, "k2"); s.stroke([[x + 0.8, 6.5], [x + 1.6, 6.5]], "w1"); }
    cyl(s, 41.4, 43, 3.8, 1.8, "m"); cyl(s, 41.4, 43, 10.4, 1.8, "m");
    // the rack: three blue cans on a frame
    s.plate([[8, 6.4], [18, 6], [18.6, 11.4], [9, 11.8]], "k", { bevel: 1, face: 3 });
    for (let i = 0; i < 3; i++) { const x = 8.4 + i * 3.3; s.lay((u, v) => (u < x || u > x + 2.9 || v < 1.4 || v > 9 ? "" : v < 2.6 ? "m" + (u < x + 1.6 ? 5 : 3) : v > 6.4 && v < 7.6 && f > i ? "h" + (f === 3 ? 5 : 4) : "n" + (u < x + 1 ? 4 : u < x + 2 ? 3 : 1)), { ink: 2 }); }
    s.stroke([[9.5, 1], [11, 0.4], [13, 1], [14.5, 0.4], [16.5, 1], [18.5, 2.5]], "h1", { free: true });
    guard(s, 14.4, 11.4, 3.4, 2.4, "k3", "h2");
  }) });
}

// ---- TESLA REPEATER -- brass and walnut, a parlour gun with three little coils standing on its rail. Each one that goes leaves its socket sparking.
{ const pal = { ...ramp("b", BRASS), ...ramp("w", ["34191A", "5C2F22", "8A4C2C", "BA7840", "E8B26E"]), ...ramp("m", ["2A3048", "56627C", "8E9CB0", "CCD8E0", "FFFFFF"]), ...ramp("c", COPPER), L: "FFFFFF", M: "98DCFF", N: "4890FF", x: "181420" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/TeslaRepeater", W: 34, H: 20, frames: 4, ticks: 6,
    ...gun({ W: 34, H: 20, grip: [9, 14], muzzle: [33, 11], kick: [0.15, 3], glow: ["L", "M", "N"], bare: ["M", "N", "L"] }, pal, (s, f) => {
    s.plate([[0, 11], [7, 9.4], [11, 10], [11, 14], [7, 14.4], [1.4, 18], [0, 17]], "w", { bevel: 1, face: ({ u, v }) => "w" + (mod(u * 0.7 + v * 1.3, 4.4) < 1.1 ? 4 : 3) }); s.stroke([[1.5, 12], [1.5, 16]], "b3");
    s.tube([[11, 13.4], [9.6, 16], [9, 18.4]], [[0, 1.8], [5, 2]], "w");
    cyl(s, 22, 33, 11.8, 1.5, "b"); cyl(s, 31, 34, 11.8, [[0, 2.4], [3, 2.9]], "b"); s.stroke([[33.5, 10.6], [33.5, 13]], "x");
    cyl(s, 25, 30, 11.8, 2.2, ({ t, tone }) => (mod(t, 2.2) < 1 ? "c" : "b") + tone);
    s.plate([[8, 9.4], [24.4, 9], [25.4, 10.4], [25.4, 14.2], [10, 14.8]], "b", { bevel: 1, face: 3 }); s.stroke([[12, 12.5], [15, 11.5], [18, 12.5], [21, 11.5]], "b5"); s.dot(10.5, 11.5, "b1");
    [23, 16.8, 10.6].forEach((x, i) => {                      // from the front to the back
      if (i >= f) {
        s.lay((u, v) => (Math.abs(u - x) < 1.25 && v > 4 && v < 9.6 ? "c" + (mod(v, 1.8) < 0.8 ? 1 : u < x ? 4 : 3) : ""), { ink: 1 });
        s.lay((u, v) => (Math.abs(u - x) < 2 && v >= 8 && v < 9.8 ? "m" + (u < x ? 4 : 2) : ""), { ink: 1 });
        s.oval(x, 3, 2.35, 1.9, "m", { ink: 2 }); s.dot(x - 1, 2, "m5"); s.dot(x + 0.2, 3.4, "m1");
      } else {
        box(s, x - 1.6, 8, x + 1.6, 9.8, "m", { bevel: 0.7, face: 2, ink: 1 });
        free(s, i % 2 ? [[Math.floor(x), 6], [Math.floor(x) - 1, 5, "N"]] : [[Math.floor(x) - 1, 6], [Math.floor(x), 5, "N"], [Math.floor(x), 7, "L"]], "M");
      }
    });
    if (f < 3) free(s, [[[13, 1], [14, 2]], [[8, 1], [7, 2]], [[13, 0], [7, 3]]][f], "M");
    guard(s, 11.6, 14.2, 3.6, 2.6, "b2", "m4");
  }) });
}

// ---- UNSTABLE PLASMA CANNON -- a boiler on a strap: hazard paint, rivets, a gauge, and a round window somebody has already cracked. It dims, it
// fills, it is full; and then it is white, and coming out of the crack.
{ const pal = { ...ramp("y", ["5C3410", "A86C14", "E8A820", "FFDC50", "FFF8B8"]), ...ramp("k", ["15131C", "2C2A36", "4C4A58", "787684", "B8B6BC"]), ...ramp("m", STEEL), ...ramp("p", ["0C4438", "189048", "5CE858", "C0FF98", "FFFFFF"]), ...ramp("v", ["30105C", "6C28B8", "A858F4", "D8A8FF", "F8ECFF"]), R: "FF4038" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/UnstablePlasmaCannon", W: 39, H: 21, frames: 4, ticks: 9,
    ...gun({ W: 39, H: 21, grip: [12, 16], muzzle: [38, 9], kick: [0.35, 8], two: true, glow: ["p2", "p3", "p4", "p5", "v3", "v4", "v5", "R"], bare: ["p3", "p4", "v3", "R"] }, pal, (s, f) => {
    s.tube([[14, 14], [12.6, 16.8], [12, 19.4]], [[0, 1.9], [5, 2.1]], wrapped("k", 2)); s.tube([[25, 14.6], [25, 18.8]], 1.6, wrapped("k", 2));
    s.tube([[3, 5], [1.4, 9], [3.4, 13]], 1.2, "m");                                                                 // the back pipe
    cyl(s, 26, 38, 9.4, [[0, 4], [3, 3], [8, 3]], "k"); cyl(s, 34.4, 39, 9.4, [[0, 4], [2, 5], [5, 5]], ({ t, d, tone }) => (mod(t + d * 0.7, 3) < 1.5 ? "y" + tone : "k" + clamp(tone - 1, 1, 5)));
    s.oval(38.4, 9.4, 1.5, 3.6, ({ m }) => (f ? "p" + clamp(f + (m < 0.6 ? 2 : 0), 1, 5) : "k1"), { ink: 0 });
    // the boiler
    cyl(s, 3, 28, 9.4, [[0, 4.6], [2.4, 6.6], [22, 6.6], [25, 4.8]], ({ t, d, r, tone }) => (t > 18.6 && t < 24 ? (mod(t + d * 0.8, 4.6) < 2.4 ? "y" + tone : "k" + clamp(tone - 1, 1, 3)) : t < 3.4 && t > 1.2 ? "y" + tone : t < 5 && t > 3.4 ? "k" + clamp(tone, 1, 5) : "k" + clamp(tone - (tone > 3 ? 1 : 0), 2, 4)));
    for (const y of [5.5, 9.5, 13.5]) s.dot(9.5, y, "k5");
    // the window
    const hot = [1, 2, 3, 4][f];
    s.ball(16, 9.4, 4.7, ({ m, tone, du, dv, u, v }) => {
      if (m > 0.8) return "m" + tone;
      const swirl = Math.sin(Math.atan2(dv, du) * 2 + m * 6 + f * 1.9);
      return f === 3 ? (swirl > 0.7 ? "v4" : "p5") : f === 2 ? (swirl > 0.6 ? "v3" : m < 0.4 ? "p5" : "p4") : f === 1 ? (swirl > 0.55 ? "v2" : v > 9 ? "p3" : "p1") : v > 11 ? "p2" : du + dv < -0.6 ? "p2" : "p1";
    }, { ink: 2 });
    s.stroke([[14, 5.5], [15.5, 8.5], [14.5, 10.5], [16.5, 13.5]], f === 3 ? "v2" : "k1"); s.stroke([[15.5, 8.5], [18.5, 7.5]], f === 3 ? "v2" : "k1");
    s.dot(13.5, 7.5, "p5");
    // the gauge, its needle further round
    s.ball(22.6, 3, 2.7, ({ m, du, dv }) => (m > 0.68 ? "m" + (du + dv < 0 ? 5 : 2) : f === 3 ? "R" : "m5"), { ink: 2 });
    const a = Math.PI + [0.3, 1.1, 2, 2.8][f]; s.stroke([[22.5, 3.5], [22.5 + Math.cos(a) * 1.6, 3.5 + Math.sin(a) * 1.6]], "k1");
    if (f > 1) free(s, [[17, 15, "p3"], [17, 16, "p3"]]);
    if (f === 3) free(s, [[17, 17, "p4"], [17, 18, "p3"], [15, 16, "p4"], [20, 15, "p3"], [20, 16, "p3"], [12, 1, "p4"], [14, 0, "p3"], [18, 1, "v3"], [9, 1, "p3"], [16, 1, "p4"], [30, 4, "p3"], [31, 3, "p4"]]);
    guard(s, 14.8, 15, 3.8, 2.4, "k3", "y4");
  }) });
}

module.exports = { name: "LabGuns", sprites };
