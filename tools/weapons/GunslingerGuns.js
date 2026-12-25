// THE GUNSLINGER'S GUNS, drawn a second time (D-078, 2026-12-24): each a thing of its own, and not one body in sixteen
// colours, and their FRAMES ARE WHAT THEY HOLD (HeldFrame in the C# of each): the rounds left in the scrap,
// the heat of two derringers fired in turn, a revolver's cylinder shut, turned, open and shining, a
// minigun's barrels going round, a lantern with nobody in it. (The Chatterbox has its own file.)
//
// A gun lies level on a flat sheet, its barrel to the right: u runs along it and v down, light from the top left.
// `held` is where the hand holds it and where its shot leaves it, in art pixels (its C# doubles them).
"use strict";
const F = require("../weapon-forge.js");
const { ramp, clamp, mod, METAL, roundTone } = F;
const TAU = Math.PI * 2, UP = [-0.51, -0.86];
const sprites = [];

// ---- the parts of a gun ----------------------------------------------------------------------------
const say = (mat, q) => (typeof mat === "function" ? mat(q) : mat + q.tone);
// a barrel: round, its ends cut square. r: a number or [[t, r], ...]; mat({ t, d, r, tone, long })
const cyl = (s, x0, x1, y, r, mat, opt = {}) => s.lay((u, v) => {
  if (u < x0 || u > x1) return "";
  const t = u - x0, w = F.along(r, t), d = v - y;
  return Math.abs(d) > w ? "" : say(mat, { t, d, r: w, long: x1 - x0, tone: roundTone(0, clamp(d / Math.max(w, 0.7), -1, 1), 5, UP) });
}, opt);
const box = (s, x0, y0, x1, y1, mat, opt = {}) => s.plate([[x0, y0], [x1, y0], [x1, y1], [x0, y1]], mat, opt);
const guard = (s, x, y, w, h, key, trig = key) => {
  s.stroke([[x + w * 0.45, y - 0.6], [x + w * 0.35, y + h * 0.55]], trig, { free: true });
  s.stroke([[x, y], [x + 0.5, y + h - 0.6], [x + 1.4, y + h], [x + w - 1, y + h], [x + w, y + h - 1.2], [x + w, y]], key, { free: true });
};
const star = (s, u, v, r, a, b) => { for (let i = -r; i <= r; i++) { const k = Math.abs(i) < r * 0.5 ? a : b; s.dot(u + i, v, k, { free: true }); s.dot(u, v + i, k, { free: true }); } };
const spin = (list, a, x0, y0) => list.map(([x, y]) => [x0 + (x - x0) * Math.cos(a) - (y - y0) * Math.sin(a), y0 + (x - x0) * Math.sin(a) + (y - y0) * Math.cos(a)]);
const wrapped = (m, turn = 2.4) => ({ t, d, tone }) => m + clamp(mod(t + d * 0.8, turn) < 0.8 ? 1 : tone, 1, 5);
const gun = (o, palette, draw) => ({ palette, dark: o.dark || "0C0A10", glow: o.glow || "", bare: o.bare || [], held: { grip: o.grip, muzzle: o.muzzle, kick: o.kick, two: !!o.two },
  draw: (f) => { const s = F.flat(o.W, o.H, palette); draw(s, f); return s.g; } });

const STEEL = ["23283A", "424C62", "6E7C92", "A6B4C2", "EAF2F4"];
const WALNUT = ["34191A", "5C2F22", "8A4C2C", "BA7840", "E8B26E"];
const BRASS = ["5C2C1A", "9A6020", "D8982E", "F8D05A", "FFF4B4"];

// ---- TRAINING PISTOL -- a marshal's long revolver, blued, with a brass star let into its walnut. Its fluted
// cylinder turns a chamber a shot; in a duel the hammer is all the way back and every chamber is lit.
{ const pal = { ...ramp("m", STEEL), ...ramp("w", WALNUT), ...ramp("b", BRASS), E: "FFD060", W: "FFFBE4" };
  sprites.push({ path: "Content/Items/Weapons/Promotion/TrainingPistol", W: 30, H: 17, frames: 4, ticks: 10,
    ...gun({ W: 30, H: 17, grip: [6, 11], muzzle: [29, 4], kick: [0.3, 4], glow: ["E", "W"] }, pal, (s, f) => {
    const duel = f === 3;
    s.tube([[8.6, 8.4], [6.6, 11.6], [4, 15]], [[0, 2.1], [4, 2], [8, 2.7]], ({ t, d, tone }) => "w" + clamp(mod(t * 1.2 + d, 2) < 0.6 && t > 1.5 && t < 6.5 ? tone - 1 : tone, 1, 5));
    s.dot(6.2, 11.4, "b4"); s.dot(5.2, 11.4, "b3"); s.dot(7.2, 11.4, "b3"); s.dot(6.2, 10.4, "b3"); s.dot(6.2, 12.4, "b2");
    cyl(s, 16, 21.4, 7.2, 0.9, "m");                                                                      // the ejector rod
    s.dot(21.5, 7.5, "b4", { free: true });
    cyl(s, 15, 30, 4.6, 1.45, ({ d }) => "m" + (d < -0.7 ? (duel ? 5 : 4) : d < 0.4 ? 3 : 2));               // eight-sided
    s.stroke([[27.5, 2.4], [28.5, 2.4]], "b4", { free: true }); s.dot(29.5, 4.5, "m1");
    s.plate([[6, 3.4], [9.6, 2.6], [16.6, 2.6], [16.6, 9.6], [12, 10.6], [7.4, 10], [5.4, 7]], "m", { bevel: 0.9, face: 3 });
    s.dot(8.5, 8.5, "m5"); s.dot(15.5, 8.5, "m5");
    cyl(s, 9.6, 15.4, 6.6, 3.5, ({ t, d, tone }) => { const flute = mod(d + f * 1.1 + 0.4, 3.2) < 1.1 && t > 1.6; return duel && flute ? (t > 4.6 ? "W" : "E") : "m" + (flute ? 1 : clamp(tone + (t < 1 ? 1 : 0), 1, 5)); }, { ink: 2 });
    s.stroke(duel ? [[6.5, 4.5], [4.5, 4.5], [2.5, 3.5]] : [[6.5, 3.5], [5.5, 2.5], [4.5, 1.5]], "b3", { free: true }); s.dot(duel ? 2.5 : 4.5, duel ? 2.5 : 1.5, "b5", { free: true });
    guard(s, 9.5, 10.5, 5, 3.4, "b2", "m4");
    if (duel) { star(s, 27.5, 2.5, 2, "W", "E"); s.stroke([[16, 3.5], [26, 3.5]], "m5"); }
  }) });
}

// ---- SCRAP PISTOL -- a tin can with its label still on, a length of rusty pipe, a plank, tape. Four brass pairs in a
// rail under it are what is left; and as they go, so does the rest: the pipe droops, a seam opens, the
// spring gets out.
{ const pal = { ...ramp("c", ["4A4A54", "787882", "A8A8AC", "D4D2CC", "F8F4E8"]), ...ramp("l", ["8C2A1E", "C44430", "EC7044", "FFA868", "FFE0B0"]), ...ramp("r", ["42200F", "74381A", "A85C2C", "D88C4C", "F8C48C"]), ...ramp("w", ["4A2E1C", "7C5230", "AC7C48", "D8AC70", "F4D8A4"]),
    ...ramp("t", ["6E6E60", "A4A494", "D0D0BC", "F0F0E0", "FFFFFF"]), ...ramp("b", BRASS), ...ramp("k", ["1C1A22", "34323C", "56545E", "7E7C84", "B4B0B0"]), S: "FFD870", q: "8A8890" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/ScrapPistol", W: 26, H: 18, frames: 5, ticks: 10,
    ...gun({ W: 26, H: 18, grip: [6, 12], muzzle: [25, 5], kick: [0.3, 4], glow: ["S"], bare: ["q", "k3", "k4"], dark: "140C0A" }, pal, (s, f) => {
    const sag = [0, 0.2, 0.9, 2, 3.4][f], split = [0, 0, 0.6, 1.2, 1.8][f];
    s.plate([[5, 8], [10, 8], [8, 16.6], [3, 15.8]], "w", { bevel: 1, face: ({ u, v }) => "w" + (mod(u * 0.9 + v * 0.25, 2.2) < 0.7 ? 2 : 3) });    // a plank
    for (const y of [10.5, 13.5]) s.stroke([[4, y], [10, y + 0.6]], (j) => "t" + (j < 2 ? 4 : 3));                                          // tape
    const pipe = [[11, 6], [17, 6 + sag * 0.35], [25, 6 + sag]];
    s.tube(pipe, 1.7, ({ t, tone }) => "r" + clamp(mod(t * 7.3, 5) < 0.9 ? tone - 1 : tone, 1, 5));
    s.plate(spin([[23.4, 3.6], [25.8, 3.6], [25.8, 8.4], [23.4, 8.4]], sag * 0.06, 11, 6).map(([x, y]) => [x, y + sag * 0.35]), "r", { bevel: 0.9, face: 3 });       // its flange
    box(s, 14, 3.6 + sag * 0.12, 16.4, 8.6 + sag * 0.12, "k", { bevel: 0.8, face: 3 }); s.dot(15.2, 3 + sag * 0.12, "k5", { free: true });                    // the clamp
    // the rail of rounds: what is left, two by two
    box(s, 11, 9 + sag * 0.1, 20, 10.6 + sag * 0.2, "k", { bevel: 0.6, face: 2 });
    for (let i = 0; i < 4 - f; i++) { const x = 11.8 + i * 2; box(s, x, 10 + sag * 0.15, x + 1.7, 13, "b", { bevel: 0.7, face: 4, ink: 1 }); s.dot(x + 0.5, 13.2, "l3", { free: true }); s.dot(x + 1.3, 13.2, "l2", { free: true }); }
    // the can: label, ribs, a dent; and the seam that opens
    cyl(s, 3 - split * 0.5, 12, 5.8, 3.9, ({ t, tone, d }) => (t > 2.4 && t < 7 ? "l" + clamp(Math.abs(d + 0.4) < 0.7 && t > 3.4 && t < 6 ? 5 : tone, 1, 5) : "c" + clamp(mod(t, 1.8) < 0.8 ? tone - 1 : tone, 1, 5)));
    if (f > 1) s.stroke([[8.5, 2], [9.5, 4], [8.5, 6], [9.5, 9]].slice(0, f + 1), "k1");
    if (f > 1) s.plate([[3, 2.4], [3 - split * 1.2, 0.4], [6 - split, 0], [6.5, 2.2]], "c", { bevel: 0.8, face: 3 });                    // its lid coming up
    const jump = [0, 0.3, 1.2, 2.6, 4][f];                                                                                               // the spring
    s.stroke([[2.5, 7.5], [1.5, 6.5 - jump * 0.3], [2.5, 5.5 - jump * 0.5], [1.5, 4.5 - jump * 0.7], [2.5, 3.5 - jump * 0.8]], (j, m) => "k" + (j % 2 ? 5 : 3), { free: true });
    guard(s, 10.5, 9.6, 3.2, 0.01, "k3", "k4");
    if (f > 2) { for (const [x, y] of [[18.5, 1.5], [21.5, 12.5], [6.5, 0.5]]) s.dot(x + f - 3, y + f - 3, "k5", { free: true }); s.dot(10.5, 0.5, "q", { free: true }); s.dot(12.5, 1.5, "q", { free: true }); }
    if (f === 4) { for (const [x, y] of [[13.5, 0.5], [16.5, 2.5], [23.5, 13.5], [20.5, 14.5]]) s.dot(x, y, "q", { free: true }); s.dot(9.5, 4.5, "S"); s.dot(9.5, 5.5, "S"); s.dot(8.5, 6.5, "S"); }
  }) });
}

// ---- TWIN DERRINGER -- silver and rose gold, a pearl handle like a bird's head, one for each hand. The barrels say how
// good the rhythm is: cold silver, then rose, then orange, then white at the mouth.
{ const pal = { ...ramp("s", ["343A52", "66728C", "9CA8BC", "D2DCE4", "FFFFFF"]), ...ramp("b", ["5A2430", "9A4C48", "D48A6C", "F8C49C", "FFF0D8"]), ...ramp("p", ["7E7494", "B4ACC4", "DED8E4", "F6F2F4", "FFFFFF"]), ...ramp("h", ["7A2030", "C83C34", "FF7A3C", "FFC060", "FFF8D0"]), k: "181420" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/TwinDerringer", W: 21, H: 15, frames: 4, ticks: 7,
    ...gun({ W: 21, H: 15, grip: [5, 9], muzzle: [20, 5], kick: [0.35, 3], glow: ["h3", "h4", "h5"] }, pal, (s, f) => {
    const hot = ({ t, tone }) => { const k = t - 11 + f * 3.6; return k > 0 && f ? "h" + clamp(1 + Math.round(k * 0.42 + tone * 0.4), 2, 5) : "s" + tone; };
    s.tube([[7, 7.6], [5.4, 10], [4, 12.2]], [[0, 2.1], [3, 2.1], [5.4, 1.8]], "p");
    s.ball(3.6, 12.6, 1.5, "b", { ink: 2 });
    cyl(s, 9, 21, 7.6, 1.8, hot); cyl(s, 9, 21, 3.6, 1.8, hot);
    s.stroke([[10, 5.5], [19, 5.5]], "s1");
    for (const y of [3.5, 7.5]) { s.dot(20.5, y, "k"); s.dot(20.5, y + 1, "k"); }
    s.plate([[4, 2.6], [6.6, 1.4], [10.4, 1.4], [11, 9.6], [7.6, 10], [4.4, 7.6]], "b", { bevel: 1, face: 3 });
    s.stroke([[6.5, 4], [8.5, 3], [9.5, 5], [7.5, 6], [8.5, 8]], (j) => "b" + (f === 3 ? 5 : j % 3 ? 5 : 4));                                  // a rose stem, engraved
    s.ball(10.6, 5.6, 1.1, "s", { ink: 1 });                                                                                         // the hinge
    s.stroke([[4.5, 2.5], [3.5, 1.5]], "s4", { free: true }); s.dot(9.5, 11, "b4", { free: true }); s.dot(9.5, 10.4, "b4", { free: true }); s.dot(8.5, 12, "b3", { free: true });
    if (f > 1) for (const [x, y] of f === 2 ? [[18.5, 0.5]] : [[17.5, 0.5], [19.5, 0.5], [18.5, 1.5]]) s.dot(x, y, "h4", { free: true });
  }) });
}

// ---- RATTLER SMG -- desert leather and gunmetal; its magazine is a basket, and what is coiled in the basket is
// alive: it shakes the rattle at the end of the stock. Let out, it leaves the basket empty.
{ const pal = { ...ramp("m", ["1E1C26", "3A3844", "605E6A", "928E94", "D8D2C8"]), ...ramp("g", ["1C3A1C", "347028", "5EA834", "A2DC50", "E8FFA0"]), ...ramp("k", ["4A2C1A", "80542C", "B8864A", "E4BE7C", "FFECB8"]), ...ramp("w", ["3C2618", "684428", "986C3C", "C89C5C", "F0D090"]), R: "FF5030", Y: "FFE45C", x: "120E10" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/RattlerSMG", W: 30, H: 19, frames: 4, ticks: 8,
    ...gun({ W: 30, H: 19, grip: [10, 11], muzzle: [29, 5], kick: [0.12, 3], glow: ["R", "Y"], bare: ["R"] }, pal, (s, f) => {
    const out = f === 3, sh = [0, -1.3, 1.2, 0][f];
    // the rattle: beads that grow toward the gun
    s.tube([[9, 6], [6, 6], [3.4, 5.4 + sh * 0.5], [0.8, 4.4 + sh]], [[0, 2.1], [5, 1.9], [8.6, 1]], ({ t, tone }) => "k" + clamp(mod(t, 2) < 0.75 ? tone - 2 : tone, 1, 5));
    s.tube([[11, 8.4], [9.8, 11.4], [9, 14.6]], [[0, 1.9], [6, 1.9]], wrapped("w"));
    cyl(s, 19, 30, 5.5, 1.2, "m"); cyl(s, 20, 27, 5.5, 2, ({ t, d, tone }) => (mod(t, 2.4) < 1 && Math.abs(d) < 1 ? "x" : "m" + tone));                           // the shroud, holed
    s.dot(28.5, 3.8, "m4", { free: true });
    cyl(s, 8, 20.6, 5.8, 2.9, ({ t, d, tone }) => { const q = Math.abs(mod(t, 4.4) - 2.2) + Math.abs(d) * 0.9; return q < 0.9 ? "k5" : q < 1.8 ? "k1" : "k" + tone; });     // the hide, in diamonds
    s.stroke([[8, 3.5], [20, 3.5]], "m2"); s.dot(9.5, 2.5, "m4", { free: true }); s.dot(18.5, 2.5, "m4", { free: true });
    // the basket and who lives there
    s.ball(16.6, 12.6, 4.6, ({ m, du, dv, tone }) => (m > 0.78 ? (mod(Math.atan2(dv, du) * 5 / Math.PI + 9, 1) < 0.5 ? "w4" : "w2") : out ? (dv > 0.3 ? "w1" : "x") : "x"), { ink: 1 });
    if (!out) {
      const ph = f * 0.7;
      s.lay((u, v) => { const du = u - 16.6, dv = v - 12.6, r = Math.hypot(du, dv); if (r > 3.7) return ""; const a = Math.atan2(dv, du) + ph, q = mod(r - (a / TAU) * 1.9, 1.9); return q < 0.45 ? "g1" : "g" + (mod(a * 3 + r, 2) < 0.5 ? 5 : du + dv < -0.6 ? 4 : du + dv < 2 ? 3 : 2); }, { ink: 0 });
      const hx = 20.8 + [0, 0.8, 0.4][f], hy = 10.8 + [0, -0.8, 0.5][f];                                                                  // its head, out over the rim
      s.tube([[18, 12], [19.6, hy + 0.4], [hx + 1.6, hy]], [[0, 1.1], [2, 1.5], [4.6, 1]], "g", { ink: 2 }); s.dot(hx, hy - 0.6, "R");
      s.stroke([[hx + 3, hy + 0.4], [hx + 4 + (f === 1 ? 1 : 0), hy + (f === 2 ? 1.4 : 0.2)]], "R", { free: true });
    } else s.stroke([[13.6, 9.4], [15.4, 8.6]], "g3", { free: true });                                                                          // a scale left behind
    guard(s, 10.5, 9.5, 3, 2.4, "m2", "m4");
  }) });
}

// ---- HELLFIRE REPEATER -- a lever rifle cut from obsidian and bound in hellstone, a big brass loop under it. Cold, its
// cracks only smoulder; with the coal in the chamber they run white and the barrel burns along its back.
{ const pal = { ...ramp("o", ["120C16", "261C2C", "423248", "6E5872", "B09CB0"]), ...ramp("h", ["3E0E12", "762018", "B4401E", "E87830", "FFC070"]), ...ramp("b", BRASS), M: "9A2C10", L: "FF9A2C", F: "FFE070", W: "FFFFE0", f: "FF5A1C" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/HellfireRepeater", W: 37, H: 17, frames: 4, ticks: 7,
    ...gun({ W: 37, H: 17, grip: [11, 10], muzzle: [36, 5], kick: [0.2, 4], two: true, glow: ["M", "L", "F", "W", "f"], bare: ["F", "f", "W"], dark: "0A0508" }, pal, (s, f) => {
    const hot = f > 1, w = f % 2, a = hot ? "F" : "M", b = hot ? "W" : "L";
    s.plate([[0, 7], [9, 5], [13, 5.4], [13, 9.6], [9, 10.4], [1.4, 14], [0, 13]], "o", { bevel: 1, face: ({ u, v }) => "o" + (mod(u * 0.7 + v * 1.6, 7) < 1.6 ? 4 : 3) });
    s.tube([[12, 9], [10.4, 12]], 1.7, "o");
    s.stroke([[2, 11], [4, 9], [6, 10], [8, 7], [11, 8]], (j) => (mod(j - w * 2, 4) < 1.5 ? b : a));                                                 // the crack in the stock
    s.stroke([[4, 9], [5, 7]], a);
    cyl(s, 20, 33, 8.4, 1.3, "h"); cyl(s, 20, 37, 5.2, 1.6, ({ d }) => "o" + (d < -0.7 ? (hot ? 5 : 4) : d < 0.5 ? 3 : 2));
    for (const x of [25, 31.5]) box(s, x, 3.2, x + 1.8, 10, "b", { bevel: 0.7, face: 3 });
    cyl(s, 20.4, 25, 8.4, 1.9, ({ t, tone }) => "o" + clamp(mod(t, 1.6) < 0.6 ? 1 : tone, 1, 5));                                                    // the hand's rest
    s.dot(35.5, 3, "b4", { free: true }); s.dot(36.5, 5.5, hot ? "W" : "o1");
    s.plate([[11, 3.4], [13, 2.6], [21, 2.6], [21, 10.4], [12, 10.4], [11, 8]], "h", { bevel: 1, face: 3 });
    s.stroke([[13.5, 5], [15, 7], [17, 5], [18.5, 8]], (j) => (mod(j + w, 3) < 1 ? b : a)); s.dot(19.5, 4.5, "b4"); s.dot(12.5, 9.5, "b3");
    if (hot) s.oval(16.6, 5.4, 2, 1.1, () => "W", { ink: 0 });                                                                                         // the coal, through the port
    // the loop
    s.stroke([[13, 11], [13, 13], [14.4, 15.4], [18, 15.4], [19.4, 13.6], [19, 11.4], [20.6, 11]], (j) => "b" + (j < 6 ? 4 : 3), { free: true }); s.stroke([[15.6, 11], [15.4, 12.6]], "b4", { free: true });
    s.stroke([[11.5, 2.5], [10.5, 1.5]], "b4", { free: true });
    if (hot) for (const [x, h] of w ? [[23, 2], [28, 3], [33, 2], [36, 1]] : [[21, 1], [25, 3], [30, 2], [35, 3]]) { for (let i = 0; i < h; i++) s.dot(x + 0.5 + (i % 2 ? 0.8 : 0), 3 - i, i === h - 1 ? "f" : i ? "L" : "F", { free: true }); s.dot(x - 0.5, 3, "f", { free: true }); s.dot(x + 1.5, 3, "L", { free: true }); }
    else { s.dot(27 + w * 4, 1.5, "f", { free: true }); s.dot(9 + w * 3, 3, "L", { free: true }); }
  }) });
}

// ---- MYTHRIL RIPPER -- a great revolver of mythril: a vented rib, a lens for a sight, ebony in the hand. Its cylinder
// turns; swung out, it shows its six chambers; and there is a moment when they shine.
{ const pal = { ...ramp("t", ["143A40", "2A6A68", "4CA494", "8CDCC0", "E0FFF0"]), ...ramp("k", ["17141E", "2C2836", "484252", "746C7C", "B4ACB4"]), ...ramp("s", STEEL), ...ramp("y", ["8A5A18", "D09830", "FFE080", "FFF8D0", "FFFFFF"]), L: "78F0FF", x: "0E1418" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/MythrilRipper", W: 31, H: 19, frames: 4, ticks: 8,
    ...gun({ W: 31, H: 19, grip: [6, 12], muzzle: [30, 5], kick: [0.28, 6], glow: ["L", "y3", "y4", "y5"], dark: "08100E" }, pal, (s, f) => {
    const open = f > 1, shine = f === 3;
    s.tube([[9, 9.4], [7, 12.6], [4.4, 16.4]], [[0, 2.2], [4, 2.1], [9, 2.8]], ({ t, d, tone }) => "k" + clamp(mod(t + d, 2) < 0.7 && t > 2 && t < 7 ? tone + 1 : tone, 1, 5));
    s.plate([[2.4, 16], [6, 18.4], [7, 17], [3.4, 14.8]], "t", { bevel: 0.8, face: 4 });
    cyl(s, 17, 27, 9.2, 1.4, "t");                                                                                                    // the lug
    cyl(s, 17, 31, 6, 2, "t"); box(s, 17, 2.8, 30, 4.6, "s", { bevel: 0.7, face: ({ x }) => (mod(x, 3) < 1 ? "x" : "s3") });                         // barrel, vented rib
    s.dot(29.5, 1.8, "y3", { free: true }); s.dot(30.5, 5.5, "x"); s.dot(30.5, 6.5, "x");
    s.plate([[6, 4], [10, 2.8], [18.4, 2.8], [18.4, 11], [13, 12], [8, 11.6], [5.4, 8]], "t", { bevel: 1, face: 3 });
    s.ball(12, 2, 1.7, ({ m }) => (m > 0.6 ? "s4" : "L"), { ink: 1 });                                                                    // the sight's lens
    const lathe = ({ t, d, tone }) => (mod(d + (f % 2) * 1.6 + 0.3, 3.2) < 1.1 && t > 1.6 ? "t1" : "s" + clamp(tone + (t < 1 ? 1 : 0), 1, 5));
    if (!open) cyl(s, 10.4, 17, 7.4, 3.8, lathe, { ink: 2 });
    else {
      box(s, 10.4, 4.8, 17, 10, "x", { bevel: 0, face: 3, tones: ["", "", "", ""] });
      s.lay((u, v) => (u > 10.4 && u < 17 && v > 4.8 && v < 10 ? "x" : ""), { ink: 2 });
      s.stroke([[17, 10], [16, 13]], "s4", { free: true });                                                                            // the crane
      s.ball(14, 14, 4.4, ({ du, dv, m, tone }) => { for (let i = 0; i < 6; i++) { const a = (i * TAU) / 6 + 0.5; if (Math.hypot(du * 4.4 - 2.7 * Math.cos(a), dv * 4.4 - 2.7 * Math.sin(a)) < 0.95) return shine ? "y4" : "x"; } return m < 0.2 ? "s5" : shine && m > 0.8 ? "y3" : "s" + tone; }, { ink: 2 });
      if (shine) star(s, 18.5, 11.5, 2, "y5", "y3");
    }
    s.stroke([[6.5, 4], [5.5, 3], [4.5, 2]], "k4", { free: true });
    if (!open) guard(s, 10, 12, 5, 3.6, "t2", "s4"); else s.stroke([[9, 12], [8.6, 14.6]], "t2", { free: true });
  }) });
}

// ---- FROST SWEEPER -- a blunderbuss a glacier has begun to swallow: ice stands on its back and hangs from its bell.
// Each blast shakes the ice off and leaves it breathing; it grows back before the next.
{ const pal = { ...ramp("i", ["2C5C9C", "5C9CD4", "98D0F0", "D0F2FF", "FFFFFF"]), ...ramp("s", ["26304A", "46587A", "7488A8", "AEC0D2", "F0FAFF"]), ...ramp("d", ["161C36", "28325A", "42528A", "6A80B8", "A8C0E4"]), ...ramp("f", ["8C8CA0", "BCC0D0", "E0E6F0", "F8FCFF", "FFFFFF"]), C: "A0F0FF", c: "D8F4FF" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/FrostSweeper", W: 34, H: 19, frames: 4, ticks: 8,
    ...gun({ W: 34, H: 19, grip: [10, 12], muzzle: [33, 8], kick: [0.35, 7], two: true, glow: ["C"], bare: ["c"], dark: "0A1228" }, pal, (s, f) => {
    const cold = [1, 0.7, 0.36, 0][f];
    s.plate([[0, 8], [8, 6], [12, 6.4], [12, 11], [8, 12], [1.4, 15.4], [0, 14.4]], "d", { bevel: 1, face: 3 }); s.stroke([[0.5, 8], [0.5, 14]], "f4"); s.stroke([[1.5, 8], [1.5, 14]], "f3");  // a cuff of fur
    s.tube([[11.6, 10.6], [10, 13.6]], 1.8, "d");
    const spike = (x, y, a, long, wide) => { if (long > 0.8) { const c = Math.cos(a), q = Math.sin(a); s.plate([[x - q * wide, y + c * wide], [x + c * long, y + q * long], [x + q * wide, y - c * wide]], "i", { bevel: 0.7, face: 4, ink: 1 }); } };
    for (const [x, a, l, w] of [[11.6, -2.1, 6.4, 1.6], [15.4, -1.6, 8, 2], [19.6, -1.25, 6.8, 1.8], [24, -1.35, 5.6, 1.5]]) spike(x, 6.4, a, l * (0.3 + 0.7 * cold), w);
    cyl(s, 15, 33, 8, [[0, 2.6], [9, 2.4], [14, 3.4], [18, 5]], ({ t, d, r, tone }) => (t > 16.6 ? "i" + clamp(tone + 1, 2, 5) : mod(t, 5) < 0.9 ? "d3" : "s" + tone));                       // the bell
    s.oval(33, 8, 1, 3.8, () => (f === 3 ? "C" : "d1"), { ink: 0 });
    for (const [x, l] of [[26, 3], [28.6, 5.4], [31.4, 4]]) spike(x, 11 + (x - 26) * 0.24, 1.57, l * (0.2 + 0.8 * cold), 1.3);                                          // icicles
    s.plate([[10, 5.4], [18, 5], [18, 11], [11, 11.4]], "s", { bevel: 1, face: 3 });
    s.plate([[14.2, 5.8], [16.8, 8], [14.2, 10.4], [11.6, 8]], "i", { bevel: 0.9, face: () => (cold > 0.5 ? "C" : cold > 0.2 ? "i3" : "i2") });                             // the cold at its heart
    cyl(s, 18.6, 25, 12, 1.5, ({ t, tone }) => "d" + clamp(mod(t, 1.7) < 0.6 ? 1 : tone, 1, 5));                                                                       // the pump
    guard(s, 12, 11.6, 4, 2.8, "s2", "s4");
    if (f === 3) for (const [x, y, r] of [[30.5, 2, 1.6], [28, 2.6, 1.2], [26, 1.5, 0.8], [32.5, 1.2, 0.9], [31.5, 15.5, 1.2], [29.5, 16.5, 0.8]]) s.ball(x, y, r, ({ dv, m }) => (dv > 0.2 && m > 0.5 ? "i3" : "c"), { ink: 0 });
    if (f === 2) for (const [x, y, r] of [[28.5, 1.5, 1.2], [26.5, 2.2, 0.8]]) s.ball(x, y, r, ({ dv, m }) => (dv > 0.2 && m > 0.5 ? "i3" : "c"), { ink: 0 });
    if (f < 2) s.dot([17.5, 21.5][f], [0.5, 1.5][f], "C", { free: true });
  }) });
}

// ---- AUTOLOADER -- a fire engine of a shotgun: red enamel, a white band, a drum slung under it with its shells
// showing. A shell comes up each blast, and the third is hot; off the ground, all of them are.
{ const pal = { ...ramp("r", ["4A0A18", "8A1822", "CC342C", "F46A48", "FFB494"]), ...ramp("k", ["18161E", "302E38", "54525C", "888690", "D0CCCC"]), ...ramp("w", WALNUT), ...ramp("b", BRASS), W: "FFF4E8", w: "B8A8A8", O: "FF8C2C", Y: "FFE070", Z: "FFFFE8" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/Autoloader", W: 33, H: 19, frames: 4, ticks: 7,
    ...gun({ W: 33, H: 19, grip: [9, 11], muzzle: [32, 5], kick: [0.35, 7], two: true, glow: ["O", "Y", "Z"], bare: ["Y"] }, pal, (s, f) => {
    const air = f === 3;
    s.plate([[0, 6], [8, 4.4], [11, 5], [11, 9], [7.6, 10], [1.4, 13.6], [0, 12.8]], "w", { bevel: 1, face: ({ u, v }) => "w" + (mod(v * 1.7 + u * 0.35, 4) < 1 ? 2 : 3) }); s.stroke([[0.5, 6.5], [0.5, 12.5]], "k2");
    s.tube([[10.6, 9], [9, 12.6]], 1.8, "w");
    cyl(s, 19, 30, 8.4, 1.2, "k"); cyl(s, 19, 33, 5, 1.8, "k");
    box(s, 20, 2, 29, 3.6, "k", { bevel: 0.6, face: ({ x }) => (mod(x, 3) < 1 ? "k1" : "k3") });                                                // the heat shield
    s.dot(31.5, 2.6, "b4", { free: true }); s.dot(32.5, 4.5, "k1"); s.dot(32.5, 5.5, "k1");
    s.plate([[9, 3.6], [11, 2.4], [20.6, 2.4], [20.6, 9.8], [10, 9.8]], "r", { bevel: 1, face: ({ u, v }) => (v > 6.6 && v < 8 ? "W" : "r3") });
    box(s, 14, 3.6, 18.6, 5.8, "k", { bevel: 0, face: 1 }); s.stroke([[14.5, 4.5], [17.5, 4.5]], air ? "Z" : f === 2 ? "Y" : "k3"); if (air) s.stroke([[14.5, 5.5], [17.5, 5.5]], "O");   // the port
    s.ball(16, 13, 5, ({ m, tone, du, dv }) => (m > 0.8 ? "k" + (du + dv < 0 ? 5 : 3) : "r" + clamp(tone, 1, 4)), { ink: 2 });
    for (let i = 0; i < 6; i++) { const a = -Math.PI / 2 + (i * TAU) / 6 - (f % 3) * (TAU / 18), lit = air || (f === 2 && i === 0); s.ball(16 + 3 * Math.cos(a), 13 + 3 * Math.sin(a), 0.95, () => (lit ? "Y" : i % 2 ? "b4" : "b3"), { ink: 1 }); }
    s.ball(16, 13, 1.1, () => (air ? "O" : "k4"), { ink: 0 });
    guard(s, 9.6, 10, 2.6, 2.6, "k2", "k4"); s.stroke([[20.6, 10], [23, 12.4], [24.4, 12.4]], "k3", { free: true });
    if (air) for (const [x, y] of [[8.5, 2.5], [6.5, 1.5], [7.5, 3.5], [4.5, 2.5]]) s.dot(x, y, x < 7 ? "O" : "Y", { free: true });
  }) });
}

// ---- STORM MINIGUN -- six barrels coming out of a thunderhead. They go round, a step a shot, and the sparks between
// them climb.
{ const pal = { ...ramp("c", ["262C4C", "46527C", "7486AC", "AEC2DA", "F0FAFF"]), ...ramp("k", ["14161E", "2A2E3C", "4A5264", "7E8A9E", "CCD8E0"]), ...ramp("b", BRASS), Y: "FFF08C", y: "FFC848", W: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/StormMinigun", W: 41, H: 23, frames: 4, ticks: 6,
    ...gun({ W: 41, H: 23, grip: [10, 18], muzzle: [40, 10], kick: [0.06, 2], two: true, glow: ["Y", "y", "W"], bare: ["Y", "y", "W"] }, pal, (s, f) => {
    // the barrels, the far ones first
    const all = Array.from({ length: 6 }, (_, i) => { const a = ((i + f / 4) * TAU) / 6; return { y: 10.4 + 4.6 * Math.sin(a), z: Math.cos(a) }; }).sort((p, q) => p.z - q.z);
    for (const { y, z } of all) { cyl(s, 19, 40, y, 1.35, ({ tone }) => "k" + clamp(tone + (z > 0.4 ? 1 : z < -0.4 ? -1 : 0), 1, 5), { ink: 1 }); s.dot(39.5, y, "k1"); }
    for (const x of [24, 33]) cyl(s, x, x + 2, 10.4, 6.2, ({ tone, d }) => "b" + clamp(tone, 1, 5), { ink: 2 });
    // the thunderhead
    const puff = [[4.6, 11, 3.6], [8, 7.4, 4.2], [13, 5.4, 4.6], [17.6, 8, 4], [18, 12.6, 4], [13, 13.6, 4.6], [8, 13.4, 4], [12.6, 9.6, 5]];
    s.lay((u, v) => { let best = null; for (const [x, y, r] of puff) { const m = Math.hypot(u - x, v - y) / r; if (m < 1 && (!best || m < best[0])) best = [m, (u - x) / r, (v - y) / r]; } return best ? "c" + clamp(roundTone(best[1] * 0.9, best[2] * 0.9, 5, UP) - (v > 13 ? 1 : 0), 1, 5) : ""; });
    box(s, 5, 9.6, 17, 12, "k", { bevel: 0.8, face: 2 }); for (const x of [7, 11, 15]) s.dot(x, 10.6, "b4");                                              // a strap round it
    s.tube([[7, 4.6], [9, 1.6], [14, 1.4], [16.4, 3.4]], 0.9, "k", { ink: 2 });                                                                      // the handle
    s.tube([[10.6, 16], [10, 21]], 1.8, wrapped("k"));
    s.plate([[14, 16.6], [21, 16.6], [21, 21.6], [15, 21.6]], "k", { bevel: 1, face: 3 }); for (const x of [16, 18, 20]) s.stroke([[x, 18], [x, 20]], "b4");   // the belt's box
    const BOLT = [[[22, 7], [25, 5], [27, 8], [30, 6]], [[25, 14], [28, 12], [30, 15], [33, 13]], [[29, 5], [32, 7], [35, 4], [38, 6]], [[21, 12], [23, 15], [27, 13], [29, 16]]][f];
    s.stroke(BOLT, (j) => (j % 4 === 0 ? "W" : "Y"), { free: true });
    s.stroke([[[8, 6], [10, 8], [9, 9]], [[14, 4], [13, 6], [15, 8]], [[17, 7], [16, 9]], [[10, 13], [12, 15]]][f], "y");
  }) });
}

// ---- CHLOROPHYTE AUTOGUN -- two vines grown into a barrel, a leaf for a sight, and on its back a bud, full, breathing,
// pink where it is about to open. Planted, all that is left of it is an empty calyx.
{ const pal = { ...ramp("g", ["143C24", "247030", "48AC3C", "8CE058", "E0FFA0"]), ...ramp("v", ["3A2A18", "664A24", "96743C", "C8A45C", "F0D898"]), ...ramp("p", ["8C1C5C", "D0408C", "FF7CB4", "FFB8D4", "FFF0F4"]), G: "E4FF70", x: "10241C" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/ChlorophyteAutogun", W: 36, H: 20, frames: 4, ticks: 9,
    ...gun({ W: 36, H: 20, grip: [11, 13], muzzle: [35, 9], kick: [0.12, 3], two: true, glow: ["G", "p4", "p5"], bare: ["G"], dark: "081410" }, pal, (s, f) => {
    const gone = f === 3, r = [3.6, 4, 4.4][f] || 0;
    s.plate([[0, 9.4], [8, 7.4], [12, 8], [12, 11.6], [8, 12.4], [1.4, 16], [0, 15]], "v", { bevel: 1, face: ({ u, v }) => "v" + (mod(u * 0.5 - v * 1.4, 3.4) < 0.9 ? 2 : 3) });
    s.tube([[12, 11], [10.6, 16]], 1.8, "v");
    const vine = (ph) => Array.from({ length: 12 }, (_, i) => [17 + i * 1.65, 9.6 + Math.sin(i * 1.15 + ph) * 1.5]);
    s.tube(vine(0), 1.35, "v"); s.tube(vine(Math.PI), 1.35, "g", { ink: 2 });
    s.plate([[33, 7], [36, 5.6], [35.6, 9.6], [36, 13.4], [33, 12]], "g", { bevel: 1, face: 4 }); s.dot(35.5, 9.5, "x"); s.dot(34.5, 9.5, "x");                            // its mouth, a leaf's
    s.plate([[9, 7], [14, 6], [21, 6.6], [20, 12.4], [11, 12.6]], "g", { bevel: 1.1, face: ({ u, v }) => "g" + (Math.abs(v - 9.4 - (u - 15) * 0.1) < 0.5 ? 5 : mod(u * 1.1 + Math.abs(v - 9.4), 2.8) < 0.7 ? 2 : 3) });    // the body is one big leaf
    const leaf = (u, v, a, long, wide) => { const c = Math.cos(a), q = Math.sin(a); s.lay((x, y) => { const t = (x - u) * c + (y - v) * q, d = -(x - u) * q + (y - v) * c, w = wide * Math.sin(clamp(t / long, 0, 1) * Math.PI); return t > 0 && t < long && Math.abs(d) < w ? "g" + (Math.abs(d) < 0.5 ? 2 : d < 0 ? 5 : 3) : ""; }, { ink: 1 }); };
    leaf(24, 8.4, -1.1 + (f % 2) * 0.12, 5.4, 1.5); leaf(28, 11, 1.1 - (f % 2) * 0.15, 5, 1.5);
    if (!gone) {
      s.lay((u, v) => { const du = (u - 14.5) / r, dv = (v - 6.6 + r * 0.6) / (r * 1.2), m = Math.hypot(du, dv * (dv < 0 ? 0.92 : 1.2)); if (m > 1) return ""; const tip = dv < -0.1 - 0.35 * Math.abs(du); return (tip ? "p" : "g") + clamp(roundTone(du * 0.9, dv * 0.9, 5, UP) + (mod(du * 4 + 9, 2) < 0.5 ? -1 : 0), 1, 5); }, { ink: 2 });
      s.dot(13.5, 3.4 - f * 0.4, "p5"); if (f === 2) { s.dot(19.5, 0.8, "G", { free: true }); s.dot(9.5, 1.8, "G", { free: true }); } if (f === 1) s.dot(20.5, 3.5, "G", { free: true });
    } else {
      for (const a of [-2.7, -2.1, -1.05, -0.45]) leaf(14.5, 6.6, a, 5.4, 1.3);
      s.oval(14.5, 6.2, 2.2, 1, () => "x", { ink: 0 }); s.dot(14.5, 5.4, "v4", { free: true });
    }
    s.stroke([[16.4, 12.6], [17.4, 16], [16.2, 18.6]], "g3", { free: true }); s.dot(15.4, 18.6, "g4", { free: true });                                             // a tendril
    guard(s, 12.8, 12.6, 3, 2.6, "v2", "v4");
  }) });
}

// ---- SPECTRAL SHREDDER -- a rifle of old silver and somebody's ribs, a lantern on it with a soul for a flame. When your
// ghost is out, the lantern's door stands open and it is dark in there.
{ const pal = { ...ramp("e", ["26305A", "4A5C8C", "7E94BC", "BACCE4", "F6FCFF"]), ...ramp("n", ["5A5470", "908AA4", "C4C0CC", "ECE8E8", "FFFFFF"]), ...ramp("k", ["14141E", "2A2C3A", "484C5E", "747A8C", "B8BEC8"]), ...ramp("c", ["1C4A6C", "2E7C9C", "54B8CC", "9CECEC", "F0FFFF"]), Q: "50E8F8", q: "1E90C0", W: "F4FFFF", x: "0A0C18" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/SpectralShredder", W: 38, H: 21, frames: 4, ticks: 8,
    ...gun({ W: 38, H: 21, grip: [11, 14], muzzle: [37, 9], kick: [0.12, 3], two: true, glow: ["Q", "q", "W"], bare: ["Q", "q"] }, pal, (s, f) => {
    const dark = f === 3, w = [0, 0.8, -0.6, 0.2][f];
    s.plate([[0, 10], [7, 8.4], [12, 8.4], [12, 12], [8, 13], [4, 16.6], [0, 16]], "e", { bevel: 1, face: 3 }); s.lay((u, v) => (Math.hypot(u - 5, (v - 12) * 1.3) < 1.7 ? "x" : ""), { ink: 0 });       // the stock, hollow
    s.tube([[12, 12], [10.6, 17]], 1.8, wrapped("k"));
    for (let i = 0; i < 4; i++) { const x = 21 + i * 3.7, d = 6.4 - i * 1.1; s.stroke([[x, 11], [x + 1, 11 + d * 0.45], [x + 0.6, 11 + d * 0.8], [x - 1, 11 + d]], (j, m) => (j > m - 1 ? "n3" : "n5"), { free: true }); s.stroke([[x - 1, 11], [x - 0.2, 11 + d * 0.45]], "n2", { free: true }); }                               // the ribs
    cyl(s, 19, 37, 9.6, 1.5, "e"); s.stroke([[19, 7.6], [33, 7.6]], (j) => (j % 3 ? "n3" : "n5"), { free: true });                                                          // a spine along the top
    s.plate([[34, 7], [38, 6], [36.6, 9.6], [38, 13.4], [34, 12.4]], "n", { bevel: 0.9, face: 4 }); s.dot(36.5, 9.5, dark ? "x" : "Q");
    s.plate([[10, 8], [20.6, 7.4], [20.6, 12.4], [11, 13]], "e", { bevel: 1, face: 3 }); s.stroke([[13, 10.5], [15, 9.5], [17, 10.5], [19, 9.5]], dark ? "e2" : "Q");
    // the lantern
    box(s, 12, 1.4, 19, 7.4, "k", { bevel: 1, face: 1 }); s.stroke([[13, 0.6], [15.5, 0], [18, 0.6]], "k4", { free: true });
    if (!dark) {
      const h = [2.2, 2.9, 2.5][f];
      s.lay((u, v) => { const du = u - 15.5 - w * 0.5 * clamp((6 - v) / 4, 0, 1), dv = v - 4.8, m = Math.hypot(du / 1.9, dv / (dv < 0 ? h : 1.7)); return m > 1 ? (u > 13 && u < 18 && v > 2.2 && v < 6.6 ? "q" : "") : m < 0.45 ? "W" : "Q"; }, { ink: 0 });
      s.dot(14.6, 4.6, "x"); s.dot(16.6, 4.6, "x");                                                                                                    // it looks back
      s.stroke([[15.5 + w, 1.4], [15.5 + w * 2, 0.4]], "Q", { free: true });
    } else {
      s.lay((u, v) => (u > 13 && u < 18 && v > 2.2 && v < 6.6 ? "x" : ""), { ink: 0 }); s.dot(15.5, 5.6, "k4");
      s.plate([[19, 1.8], [23, 0.8], [23, 6], [19, 7]], "k", { bevel: 0.8, face: () => "k3" });                                                                 // its door, open
    }
    for (let i = 0; i < 5; i++) s.stroke([[5.5 + (i % 3), 15.5 + Math.floor(i / 3)], [4.5 + (i % 3) + w * (0.4 + i * 0.1), 18 + (i % 2) * 1.6]], "c" + (2 + (i % 3)), { free: true });               // a rag that moves by itself
    guard(s, 13, 13, 3.4, 2.6, "k3", "k5");
  }) });
}

// ---- SUPPRESSOR -- black on black, a can as long as the pistol, one red point. Fired, the slide comes back and a case
// goes; out of the shadow its light is violet, and so is what leaves it.
{ const pal = { ...ramp("k", ["0E0E16", "1E1F2C", "363848", "5C6072", "9AA0B0"]), ...ramp("m", ["181A24", "2E3240", "4E5466", "7C8496", "C4CCD4"]), ...ramp("b", BRASS), R: "FF4038", r: "A01C24", V: "B070FF", v: "6A38C0", W: "F0E0FF", x: "08080C" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/Suppressor", W: 32, H: 17, frames: 4, ticks: 8,
    ...gun({ W: 32, H: 17, grip: [6, 11], muzzle: [31, 5], kick: [0.2, 3], glow: ["R", "r", "V", "v", "W"], bare: ["R", "V", "v", "W"], dark: "050508" }, pal, (s, f) => {
    const back = f % 2 ? 2.4 : 0, dusk = f > 1;
    s.tube([[8.4, 8.6], [6.6, 11.6], [5, 15]], [[0, 2.2], [4, 2.2], [8, 2.3]], ({ t, d, tone }) => "k" + clamp(mod(t * 1.3 + d * 1.3, 2) < 0.8 && t > 1.6 ? tone - 1 : tone + (dusk ? 0 : 0), 1, 5));
    cyl(s, 15, 32, 5, 2.7, ({ t, tone }) => (mod(t, 4) < 0.9 && t > 3 ? "x" : dusk && tone >= 4 ? "v" : "m" + tone));                                                 // the can
    s.dot(31.5, 4.5, dusk ? "V" : "x"); s.dot(31.5, 5.5, dusk ? "W" : "x");
    s.plate([[5, 6.6], [17, 6.6], [17, 9.4], [12, 10], [5.6, 9.8]], "k", { bevel: 0.9, face: 3 });
    if (back) { box(s, 13, 3, 17, 6.8, "m", { bevel: 0.6, face: 4 }); }                                                                                       // the bare barrel
    s.plate([[3.4 - back, 3.4], [5 - back, 2.2], [16.4 - back, 2.2], [16.4 - back, 6.8], [4 - back, 6.8]].map(([x, y]) => [Math.max(0, x), y]), "k", { bevel: 1, face: ({ u }) => (u < 8.4 - back && mod(u, 2) < 0.9 ? "k1" : "k3") });
    s.dot(5 - back + 0.5, 1.5, "k5", { free: true }); box(s, 10.4 - back, 3, 13.6 - back, 4.8, "k", { bevel: 0, face: 1 });
    if (back) { s.stroke([[9.5, 0.8], [11, 0.5]], "b4", { free: true }); s.dot(12, 1, "b3", { free: true }); }
    box(s, 12, 9.4, 17, 11.6, "m", { bevel: 0.7, face: 3 }); const a = dusk ? "V" : "R", b = dusk ? "v" : "r";
    s.dot(17.5, 10.5, f === 0 ? b : a, { free: true }); if (back) for (const x of [19.5, 22.5, 25.5, 28.5]) s.dot(x, 10.5, b, { free: true });
    guard(s, 8.6, 10, 3.4, 2.8, "k3", "m4");
    if (dusk) for (const [x, y] of f === 2 ? [[21.5, 0.8], [26.5, 1.2], [18.5, 1.4], [29.5, 9]] : [[23.5, 1], [28.5, 0.6], [30.5, 9.4], [26.5, 9.2], [20.5, 1.4], [18.5, 0.8]]) { s.dot(x, y, "V", { free: true }); s.dot(x - 1, y + 0.2, "v", { free: true }); }
  }) });
}

// ---- VORTEX RIPPER -- three rings that nothing holds, and a needle of light through them. In stasis the rings stand wide
// and turn no more; and the fuller the air is of its rounds, the brighter it is in there.
{ const pal = { ...ramp("v", ["0C3A3C", "186C64", "30A890", "7CE8BC", "E4FFEC"]), ...ramp("k", ["0C1018", "1C222E", "323C4A", "566474", "9CB0B8"]), Q: "50F0C8", q: "1C8C88", W: "F0FFF8" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/VortexRipper", W: 39, H: 21, frames: 4, ticks: 6,
    ...gun({ W: 39, H: 21, grip: [10, 13], muzzle: [38, 9], kick: [0.15, 4], two: true, glow: ["Q", "q", "W"], bare: ["Q", "q", "W"], dark: "040C10" }, pal, (s, f) => {
    const still = f > 1, full = f === 3, cy = 9.5;
    s.plate([[0, 7], [6, 6], [12, 7], [12, 11.6], [7, 12], [2, 16], [0, 15]], "k", { bevel: 1, face: 3 }); s.stroke([[1.5, 9], [5, 8.6], [9, 9.6]], still ? "W" : "Q");
    s.tube([[11.6, 11.4], [10, 16]], 1.8, "k");
    // a ring stands across the needle: its far side behind it, its near side over it
    const rv = [4.4, 4.4, 6.2, 7.4][f], rings = [[22.5, 1], [28.5, 0.92], [34.5, 0.84]];
    const ring = (x, k, i, near) => { const lit = still ? full || i === 1 : i === f || (f === 1 && i === 2), h = rv * k;
      s.lay((u, v) => { const du = u - x, dv = v - cy, m = Math.hypot(du / 2.5, dv / h), n = Math.hypot(du / 1.1, dv / (h - 1.7)); return m > 1 || n < 1 || (near ? du > 0 : du <= 0) ? "" : "v" + clamp((near ? 4 : 2) + (dv < -h * 0.4 ? 1 : dv > h * 0.45 ? -1 : 0) + (lit && near ? 1 : 0), 1, 5); }, { ink: 0 }); };
    rings.forEach(([x, k], i) => ring(x, k, i, false));
    cyl(s, 18, 39, cy, 0.9, ({ d }) => (full || (still && d < 0) ? "W" : "Q"), { ink: 0 });
    rings.forEach(([x, k], i) => ring(x, k, i, true));
    s.plate([[9, 6], [13, 4.4], [18.6, 5.4], [18.6, 12.6], [14, 13.4], [10, 12]], "v", { bevel: 1.1, face: 3 }); s.ball(14.4, 9, 2.2, ({ m }) => (m > 0.7 ? "k2" : still ? "W" : "Q"), { ink: 1 });
    s.plate([[12, 4.8], [16, 1.4], [18.4, 1.6], [17.4, 5.4]], "v", { bevel: 0.9, face: 4 });                                                                        // a fin
    guard(s, 12.6, 13.2, 3.4, 2.6, "k3", "v4");
    if (still) for (const [x, y] of full ? [[25.5, 4.5], [25.5, 14.5], [31.5, 4.5], [31.5, 14.5], [37.5, 5.5], [37.5, 13.5], [20.5, 3.5]] : [[25.5, 5.5], [31.5, 13.5], [37.5, 6.5]]) { s.dot(x, y, "W", { free: true }); s.dot(x - 1, y, "Q", { free: true }); }
  }) });
}

// ---- TWIN VORTEX SMG -- small enough for one hand, because there are two: a fin for a stock, and a helix of light wound
// round its barrel that turns a quarter a shot.
{ const pal = { ...ramp("v", ["0C3440", "146470", "2AA49C", "70E4C4", "E0FFF0"]), ...ramp("k", ["10141E", "222A3A", "3E4A5E", "6C7C92", "B4C4D0"]), Q: "40F0D0", q: "1A7C94", W: "F0FFFC" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/TwinVortexSMG", W: 28, H: 17, frames: 4, ticks: 7,
    ...gun({ W: 28, H: 17, grip: [7, 11], muzzle: [27, 5], kick: [0.12, 3], glow: ["Q", "q", "W"], bare: ["Q", "q", "W"], dark: "040A10" }, pal, (s, f) => {
    s.plate([[0, 1.4], [6, 3.6], [8, 4], [8, 9], [5.4, 9], [3, 6.4]], "v", { bevel: 1, face: 3 });
    s.tube([[8.4, 8.6], [7.2, 11.6], [6.4, 15.4]], [[0, 1.9], [7, 2]], wrapped("k"));
    s.plate([[12, 9], [15.6, 9], [17.2, 15.6], [14, 16.4]], "k", { bevel: 0.9, face: 3 }); for (let i = 0; i < 4; i++) { s.dot(13.8 + i * 0.4, 10.6 + i * 1.3, i <= f ? "W" : "q"); s.dot(14.8 + i * 0.4, 10.6 + i * 1.3, i <= f ? "Q" : "q"); }   // its cells
    // the helix: two pixels wide, over the barrel and under it in turn
    const strand = (over) => { for (let i = 0; i <= 60; i++) { const u = 15.6 + i * 0.17, a = i * 0.17 * 0.92 + (f * TAU) / 4, z = Math.cos(a), v = 5.6 + 3 * Math.sin(a); if (z > 0 === over) for (const e of [0, 1]) s.dot(u + e, v, over ? (e ? "Q" : "W") : "q", { free: true }); } };
    strand(false); cyl(s, 15, 27, 5.6, 1, "k", { ink: 0 }); strand(true);
    cyl(s, 25.6, 28, 5.6, 2.1, "v"); s.dot(27.5, 5.5, "W");
    s.plate([[5, 3.4], [8, 1.6], [15, 1.6], [17, 5.4], [15.4, 9.4], [6, 9.4]], "v", { bevel: 1.2, face: 3 });
    s.plate([[8, 4], [13, 4], [14.4, 5.6], [13, 7.6], [8.6, 7.6]], "k", { bevel: 0, face: 2 }); s.stroke([[8.5, 5.5], [13.5, 5.5]], (j) => (mod(j - f, 4) < 1.5 ? "W" : "Q")); s.dot(12.5, 2.5, "k2"); s.dot(10.5, 2.5, "k2");
    s.stroke([[10.5, 9.5], [10.5, 11.5]], "v4", { free: true });
  }) });
}

// ---- SINGULARITY BARRAGE -- a black hole in a mounting, and five barrels that lean toward it. Its disc turns, a step a
// shot; the metal round it has begun to bend.
{ const pal = { ...ramp("k", ["0C0A18", "1C1832", "342E54", "5A5084", "A098C4"]), ...ramp("n", ["2C1450", "54289C", "8850D8", "BC90FF", "F0E0FF"]), O: "FF9A3C", Y: "FFE0A0", W: "FFFFF4", V: "A858FF", x: "030208" };
  sprites.push({ path: "Content/Items/Weapons/Ranger/SingularityBarrage", W: 43, H: 25, frames: 4, ticks: 6,
    ...gun({ W: 43, H: 25, grip: [11, 19], muzzle: [42, 12], kick: [0.3, 8], two: true, glow: ["O", "Y", "W", "V"], bare: ["Y", "O", "W"], dark: "050310" }, pal, (s, f) => {
    s.plate([[0, 8], [8, 6], [12, 8], [12, 16], [8, 17], [0, 19], [2, 13.4]], "k", { bevel: 1.1, face: 3 });
    s.tube([[11.4, 16.6], [10.6, 22.6]], 1.9, wrapped("k"));
    // the barrels lean in where they leave the ring
    for (const [y0, y1] of [[7, 4.4], [18, 20.4], [9.6, 8.2], [15.4, 16.6], [12.5, 12.4]]) { s.tube([[23, y0], [29, y1], [41, y1]], [[0, 1.5], [18, 1.5]], ({ t, tone }) => (mod(t, 6) < 1 ? "n" : "k") + tone, { ink: 2 }); cyl(s, 40, 43, y1, 1.9, "n", { ink: 1 }); s.dot(42.5, y1, "x"); s.dot(41.5, y1, "V"); }
    cyl(s, 32, 34.4, 12.4, 10, ({ tone }) => "k" + clamp(tone, 2, 5), { ink: 2 });                                                                                     // what binds them
    s.ball(19, 12.4, 9.4, ({ m, du, dv, tone }) => (m > 0.8 ? (mod(Math.atan2(dv, du) * 4 / Math.PI, 1) < 0.16 ? "n5" : "k" + clamp(tone + 1, 2, 5)) : m > 0.72 ? "n2" : "x"), { ink: 2 });
    // the disc: far half, the hole, near half
    const disc = (near) => s.lay((u, v) => { const du = u - 19, dv = v - 12.4 - du * 0.16, m = Math.hypot(du / 7.2, dv / 2.5), n = Math.hypot(du / 3.6, dv / 1.05); if (m > 1 || n < 1 || (near ? dv < 0 : dv >= 0)) return ""; const a = Math.atan2(dv / 2.5, du / 7.2), k = mod(a / TAU * 2 - f / 4 + m * 0.5, 1); return k < 0.22 ? "W" : k < 0.5 ? "Y" : k < 0.8 ? "O" : "V"; }, { ink: 0 });
    disc(false);
    s.ball(19, 12.2, 3.3, ({ m, dv }) => (m > 0.8 ? (dv < 0 ? "W" : "Y") : "x"), { ink: 0 });
    disc(true);
    const a = (f * TAU) / 16; for (let i = 0; i < 4; i++) { const q = a + (i * TAU) / 4; s.dot(19 + 6 * Math.cos(q), 12.4 + 6 * Math.sin(q), i % 2 ? "V" : "Y", { free: true }); }                         // what is falling in
    s.stroke([[10, 4.6], [14, 2], [19, 1.4]], "n4", { free: true }); s.tube([[27, 21.6], [26.4, 24]], 1.3, "k");
    guard(s, 13, 19.4, 3, 2.8, "n2", "n4");
  }) });
}

module.exports = { name: "GunslingerGuns", sprites };
