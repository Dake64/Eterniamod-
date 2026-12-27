"use strict";
// The class lines (D-095): twelve accessories, three a class, each made from the one before -- so each SHOWS the one before in
// it (the Spur's rowel is the pin of the Buckle, the Buckle's axe hangs from the Gorget...). And what two of them throw.
const F = require("../weapon-forge.js"), K = F.K;
const { iron, steel, black, gold, bone, bronze, leather, crimson } = F.METAL, TAU = Math.PI * 2;
const FIRE = { ...F.ramp("R", ["8E2416", "E0481A", "FF8436", "FFC46E", "FFF0CC"]), ...F.ramp("U", ["1050A0", "1C8CE8", "5CC4FF", "B4ECFF", "F2FDFF"]), ...F.ramp("E", ["1C7830", "36C840", "86F05C", "D0FF9C", "F8FFE4"]), ...F.ramp("T", ["7A1CA0", "C832D8", "F474E8", "FFBCF2", "FFF0FC"]) };
const LIT = ["R", "U", "E", "T"].flatMap((m) => [2, 3, 4, 5].map((n) => m + n));
const pal = { ...F.ramp("i", iron), ...F.ramp("s", steel), ...F.ramp("k", black), ...F.ramp("g", gold), ...F.ramp("b", bone), ...F.ramp("z", bronze), ...F.ramp("l", leather), ...F.ramp("r", crimson),
  ...F.ramp("h", ["10262E", "1C4450", "2C6C74", "4C9C98", "8CCCB8", "D0F0DC"]),         // beetle husk
  ...F.ramp("n", ["0A1030", "16204E", "24387C", "3C5CB0", "7098DC", "B8D4F8"]),         // night ink, blue glass
  ...F.ramp("w", ["4C5C78", "8094B0", "B0C4D8", "D8E8F2", "F2FAFF", "FFFFFF"]),         // clear glass
  ...F.ramp("e", ["0E2A20", "1C4C34", "2E7848", "50A85C", "94D480", "D4F4B0"]),         // green cloth, fletching
  ...F.ramp("t", ["2A1038", "4C1E64", "78348C", "A854B4", "D48CD8", "F6CCF4"]), ...FIRE }; // purple ribbon, crystal
const at = (c, r, a) => [c[0] + Math.cos(a) * r, c[1] + Math.sin(a) * r];
const twinkle = (s, u, v, k, big) => { s.dot(u, v, k + "5", { free: true }); if (big) for (const [x, y] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) s.dot(u + x, v + y, k + "3", { free: true }); };
const rowel = (s, c, r, n, turn, mat) => { for (let i = 0; i < n; i++) { const a = (i / n) * TAU + turn, w = 0.42; s.plate([at(c, r * 0.4, a - w), at(c, r, a), at(c, r * 0.4, a + w)], mat, { face: i < n / 2 ? 3 : 5, bevel: 0.5, ink: 0 }); } s.ball(c[0], c[1], r * 0.5, mat, { ink: 1 }); };
const ringed = (s, c, r, wide, mat, sx = 1) => s.lay((u, v) => { const d = Math.hypot((u - c[0]) / sx, v - c[1]); if (Math.abs(d - r) > wide) return ""; const k = (d - r) / wide; return mat + F.roundTone(((u - c[0]) / d) * k, ((v - c[1]) / d) * k, 5, [-0.51, -0.86]); });

// the same forge with its origin moved
const down = (s, du, dv) => { const m = (p) => [p[0] + du, p[1] + dv]; return {
  plate: (p, k, o) => s.plate(p.map(m), k, o && typeof o.face === "function" ? { ...o, face: (q) => o.face({ ...q, u: q.u - du, v: q.v - dv }) } : o),
  tube: (p, r, k, o) => s.tube(p.map(m), r, k, o), stroke: (p, k, o) => s.stroke(p.map(m), k, o), dot: (u, v, k, o) => s.dot(u + du, v + dv, k, o),
  ball: (u, v, ...a) => s.ball(u + du, v + dv, ...a), lay: (fn) => s.lay((u, v, ...a) => fn(u - du, v - dv, ...a)), at: (x, y, k) => s.at(x + du, y + dv, k) }; };

const ITEMS = {
  // ---- the Warrior
  FirstBloodSpur: [22, 17, 7, "160A0A", (s, f) => {
    // the yoke that clasps the heel, its strap, the shank, and the rowel turning, wet
    s.tube([[4.5, 2.6], [3.4, 6], [4.4, 9.6], [8, 11.4]], 1.7, "i"); s.tube([[4.6, 2.8], [8.4, 2.4], [10.6, 3.6]], 1.4, "l"); s.plate([[8, 1.4], [11, 1.8], [11, 4.8], [8, 4.4]], "g", { face: 4, bevel: 0.7 });
    s.tube([[7, 11], [10, 10.4], [12.6, 8.8]], 1.3, "i"); for (let i = 0; i < 6; i++) { const a = ((i + f / 4) / 6) * TAU, c = [15.4, 9], w = 0.5; s.plate([at(c, 1.4, a - 1.2), at(c, 2.6, a - w), at(c, 6, a), at(c, 2.6, a + w), at(c, 1.4, a + 1.2)], "s", { face: Math.sin(a) + Math.cos(a) < 0.2 ? 5 : 3, bevel: 0.4, tones: [6, 5, 3, 2], ink: 1 }); } s.ball(15.4, 9, 2.1, "g"); s.ball(15.4, 9, 1, "r", { ink: 0 });
    const v = [12.4, 13.4, 14.6, 15.8][f]; s.dot(19, v, "r5", { free: true }); if (f === 1 || f === 2) s.dot(19, v - 1, "r4", { free: true });
  }],
  HeadsmansBuckle: [22, 18, 8, "140E12", (s, f) => {
    s.plate([[1, 6], [21, 6], [21, 12.4], [1, 12.4]], "l", { face: 3, bevel: 1 }); for (const u of [3, 19]) s.dot(u, 9, "g4");
    ringed(s, [11, 9], 6.2, 1.5, "g");
    // the axe laid over it, two edges, and the rowel for a pin
    for (const m of [-1, 1]) { const x = (n) => 11 + n * m; s.plate([[x(1), 5.6], [x(5), 2.2], [x(7.4), 5], [x(8), 9], [x(7.4), 13], [x(5), 15.8], [x(1), 12.4], [x(2.6), 9]], "s", { face: m < 0 ? 4 : 3, bevel: 1, tones: [6, 5, 4, 3] }); }
    s.tube([[11, 1.4], [11, 16.6]], 1.1, "k"); rowel(s, [11, 9], 3, 6, 0.26, "g"); s.ball(11, 9, 1.2, "R", { ink: 0, top: [3, 4, 5, 4][f] });
    const g = [[4, 6], [3.6, 9], [4, 12], [18.4, 6]][f]; twinkle(s, g[0], g[1], "w", true);
  }],
  GiantfallGorget: [22, 19, 8, "0A1216", (s, f) => {
    // a collar of husk in three lames, hemmed in gold; the axe hangs from it, and what fell cracks in fire
    s.tube([[2.6, 2], [3, 6], [7, 9.4], [11, 10.4], [15, 9.4], [19, 6], [19.4, 2]], [[0, 1.4], [14, 2.8], [28, 1.4]], "h");
    s.plate([[2.4, 6], [6, 9], [11, 10.2], [16, 9], [19.6, 6], [18.6, 11], [14.6, 14.4], [11, 15.6], [7.4, 14.4], [3.4, 11]], "h", { face: 3, bevel: 1.2, tones: [5, 4, 2, 1] });
    s.stroke([[3, 6.6], [7, 9.6], [11, 10.8], [15, 9.6], [19, 6.6]], "g4"); s.stroke([[3.8, 11], [7.6, 14], [11, 15], [14.4, 14], [18.2, 11]], "g3");
    for (const [pts, k] of [[[[6, 10.4], [7, 12], [6.4, 13]], 0], [[[16, 10.4], [15, 12], [16, 13]], 1], [[[4.4, 8.6], [5, 10]], 2], [[[17.6, 8.6], [17, 10]], 3]]) s.stroke(pts, (f + k) % 4 < 2 ? "R4" : "R2");
    for (const m of [-1, 1]) { const x = (n) => 11 + n * m; s.plate([[x(0.6), 10.4], [x(3.6), 8.6], [x(4.4), 12.4], [x(3.6), 16.4], [x(0.6), 14.4]], "s", { face: m < 0 ? 5 : 4, bevel: 0.8, tones: [6, 6, 4, 3] }); }
    s.tube([[11, 8.6], [11, 17.4]], 0.9, "g"); s.ball(11, 12.4, 1.3, "R", { ink: 0, top: f % 2 ? 5 : 4 });
  }],
  // ---- the Mage
  InkwellOfStars: [18, 20, 8, "080A18", (s, f) => {
    s.plate([[9.4, 9], [12, 5], [15.6, 1], [16.6, 2], [15.6, 6], [12.6, 9.6], [10.4, 11]], "w", { face: 5, bevel: 0.8 }); s.stroke([[9.6, 11], [12.6, 6.6], [16, 1.6]], "w2");
    s.plate([[4.6, 9.4], [12.4, 9.4], [14.4, 13], [14, 17.4], [11.6, 19], [5.4, 19], [3, 17.4], [2.6, 13]], "w", { face: 3, bevel: 1, tones: [6, 5, 3, 2] });
    s.plate([[4, 12.6], [13, 12.6], [13.2, 16.8], [11.2, 18], [5.8, 18], [3.8, 16.8]], "n", { face: 2, bevel: 0.8, tones: [3, 3, 2, 1], ink: 0 }); s.stroke([[4, 12.6], [13, 12.6]], "n5");
    s.plate([[5.4, 6.8], [11.6, 6.8], [12, 9.8], [5, 9.8]], "g", { face: 4, bevel: 0.8 });
    const st = [[6, 14.4], [10.6, 16], [8.4, 14], [6.8, 16.4]]; st.forEach(([u, v], i) => { if (i === f) twinkle(s, u, v, "U", true); else if ((i + 1) % 4 !== f) s.dot(u, v, "U4"); }); s.dot(4.2, 11.4, "w6"); s.dot(4.2, 13.4, "w6");
  }],
  LeylineLantern: [16, 22, 7, "0A0C16", (s, f) => {
    ringed(s, [8, 3.6], 2.6, 0.8, "g"); s.plate([[8, 4], [13, 8], [3, 8]], "g", { face: 4, bevel: 1 }); s.plate([[2.4, 7.6], [13.6, 7.6], [13.6, 9.6], [2.4, 9.6]], "g", { face: 4, bevel: 0.8 });
    s.plate([[3.2, 9.6], [12.8, 9.6], [12.2, 17.4], [3.8, 17.4]], "n", { face: 1, bevel: 0.8, tones: [3, 2, 2, 1] });
    // the line's light, standing in it like a flame, and the inkwell's star in its heart
    const rows = [["...3....", "..33....", "..343...", ".3443...", ".34543..", ".345543.", "..3553..", "...33..."], ["....3...", "...33...", "..343...", "..3443..", ".34543..", ".345543.", "..3553..", "...33..."], ["....3...", "....33..", "...343..", "...3443.", "..34543.", ".345543.", "..3553..", "...33..."], ["...3....", "...33...", "...343..", "..3443..", "..34543.", ".345543.", "..3553..", "...33..."]][f];
    rows.forEach((row, y) => [...row].forEach((c, x) => { if (c !== ".") s.at(4 + x, 9 + y, "U" + c); }));
    for (const u of [3.4, 12.6]) s.tube([[u, 9.4], [u, 17.6]], 0.75, "g"); s.plate([[2, 17], [14, 17], [13, 19.8], [3, 19.8]], "g", { face: 3, bevel: 0.9 }); s.plate([[5, 19.6], [11, 19.6], [10, 21.2], [6, 21.2]], "g", { face: 3, bevel: 0.7 });
    [[4.6, 18.4], [7, 18.4], [9.4, 18.4], [11.6, 18.4]].forEach(([u, v], i) => s.dot(u, v, i === f ? "U5" : "U2"));
  }],
  StarfallAstrolabe: [21, 22, 7, "0A0A16", (s, f) => {
    ringed(s, [10.5, 2.6], 1.8, 0.7, "g"); s.plate([[8.6, 3.6], [12.4, 3.6], [13, 6], [8, 6]], "g", { face: 4, bevel: 0.7 });
    s.ball(10.5, 13, 7.4, "n", { bulge: 0.35, top: 3 }); ringed(s, [10.5, 13], 7.6, 1.15, "g");
    for (let i = 0; i < 12; i++) s.dot(...at([10.5, 13], 7.6, (i / 12) * TAU), i % 3 ? "g2" : "g6");
    // the ring that turns, tilted, and the rule across it
    const a = (f / 4) * (TAU / 4), sx = [0.95, 0.66, 0.3, 0.66][f]; ringed(s, [10.5, 13], 5, 0.7, "h", sx);
    s.tube([at([10.5, 13], 6.6, a - 0.7), at([10.5, 13], 6.6, a - 0.7 + Math.PI)], 0.7, "g", { ink: 1 });
    s.plate([[10.5, 8.6], [11.5, 12], [14.9, 13], [11.5, 14], [10.5, 17.4], [9.5, 14], [6.1, 13], [9.5, 12]], "U", { face: 4, bevel: 0.6, tones: [5, 5, 3, 3], ink: 0 }); s.dot(10.5, 13, "U5"); twinkle(s, ...at([10.5, 13], 5.6, a + 0.9), "U", f % 2 === 0);
  }],
  // ---- the Ranger
  FletchersSatchel: [20, 22, 9, "120C0C", (o, f) => {
    const s = down(o, 0.6, 2);
    // three shafts, one lifting: the next to be drawn
    [[5.6, 0], [9, 1], [12.4, 2]].forEach(([u, i]) => { const up = f === i + 1 ? -1.4 : 0; s.tube([[u, 3 + up], [u, 11]], 0.7, "b"); s.plate([[u, 1 + up], [u + 2, 2.6 + up], [u + 2, 6 + up], [u, 7.4 + up], [u - 2, 6 + up], [u - 2, 2.6 + up]], i === 1 ? "b" : "e", { face: 4, bevel: 0.7 }); s.stroke([[u, 1.6 + up], [u, 7 + up]], i === 1 ? "b2" : "E3"); });
    s.plate([[2.6, 8.6], [15.6, 8.6], [16.8, 13], [16, 18], [13.6, 19.2], [4.6, 19.2], [2.2, 18], [1.4, 13]], "l", { face: 3, bevel: 1.2 }); s.plate([[2.2, 8.4], [16, 8.4], [15.4, 12.6], [9.1, 15], [2.8, 12.6]], "l", { face: 4, bevel: 1 });
    for (const [u, v] of [[4, 12.4], [6.4, 13.2], [11.8, 13.2], [14.2, 12.4]]) s.dot(u, v, "b4"); s.plate([[7.6, 12.6], [10.6, 12.6], [10.6, 16], [7.6, 16]], "g", { face: 4, bevel: 0.8 }); s.dot(9.1, 14.2, "l1"); s.tube([[16, 9.6], [18, 6], [17.4, 2]], 0.7, "l");
  }],
  LongshotMonocle: [20, 20, 7, "0E1014", (s, f) => {
    const c = [8.6, 8.4]; for (const [u, v] of [[13.8, 13.4], [15.4, 14.6], [16.4, 16.2], [16.2, 18]]) s.ball(u, v, 0.95, "g", { ink: 1 });
    s.ball(c[0], c[1], 6, "e", { bulge: 0.5, top: 3 }); ringed(s, c, 6.4, 1.3, "g"); s.ball(3.6, 3.4, 1.4, "z"); s.ball(13.4, 12.6, 1.5, "z");
    // its reticle, closing on what is far
    const r = [4.2, 3.4, 2.6, 3.4][f]; for (const [x, y] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) s.stroke([[c[0] + x * (r + 0.6), c[1] + y * (r + 0.6)], [c[0] + x * (r - 0.8), c[1] + y * (r - 0.8)]], "E4"); s.dot(c[0], c[1], f === 2 ? "E5" : "E3");
    s.stroke([[5.2, 6.4], [6.8, 4.6]], "w6"); s.dot(5, 7.6, "w5");
  }],
  RicochetCompass: [20, 21, 7, "0E1410", (s, f) => {
    s.ball(10, 2.2, 1.7, "g"); s.plate([[8.8, 2.6], [11.2, 2.6], [11.6, 5], [8.4, 5]], "g", { face: 4, bevel: 0.6 });
    s.ball(10, 12, 7.4, "h", { bulge: 0.4, top: 3 }); ringed(s, [10, 12], 7.6, 1.35, "g"); for (let i = 0; i < 4; i++) s.dot(...at([10, 12], 5.4, (i / 4) * TAU), "g5");
    // the bolt that leaps round the dial, and the needle hunting for the next
    const p = [[6, 15.4], [7.6, 9], [12.4, 14.4], [14, 8.8]]; s.stroke(p.slice(0, 2 + Math.min(f, 2)), "E3"); s.dot(...p[Math.min(3, f + 1)], "E5");
    const a = [-0.9, -0.2, 0.5, -0.2][f]; s.plate([at([10, 12], 5, a), at([10, 12], 1.5, a + 1.57), at([10, 12], 5, a + Math.PI), at([10, 12], 1.5, a - 1.57)], "r", { face: 4, bevel: 0.6, ink: 1 }); s.ball(10, 12, 1.2, "g", { ink: 1 });
  }],
  // ---- the Summoner
  ShepherdsBell: [19, 20, 8, "160A14", (s, f) => {
    const t = [-0.16, 0, 0.16, 0][f], q = ([u, v]) => { const x = u - 9.5, y = v - 4; return [9.5 + x * Math.cos(t) - y * Math.sin(t), 4 + x * Math.sin(t) + y * Math.cos(t)]; };
    s.ball(...q([9.5 - t * 14, 17.4]), 1.8, "z"); s.plate([[9.5, 4.4], [13, 6.6], [14, 11], [15.6, 14.6], [16.4, 16.6], [2.6, 16.6], [3.4, 14.6], [5, 11], [6, 6.6]].map(q), "g", { face: ({ u, v }) => { const x = u - 9.5 - t * -10; return "g" + (x < -4 ? 5 : x < -1 ? 4 : x < 3 ? 4 : 3); }, bevel: 1.1 });
    s.stroke([[4.6, 12.4], [14.4, 12.4]].map(q), "g2"); s.stroke([[3.4, 14.8], [15.6, 14.8]].map(q), "g6"); s.stroke([[7, 7.4], [6.2, 11]].map(q), "g6");
    // the ribbon it hangs by
    s.plate([[9.5, 4.6], [4.6, 1], [2.6, 3.4], [5, 5.8]], "t", { face: 4, bevel: 0.8 }); s.plate([[9.5, 4.6], [14.4, 1], [16.4, 3.4], [14, 5.8]], "t", { face: 3, bevel: 0.8 }); s.ball(9.5, 4, 1.7, "t");
    if (f !== 1) for (const [u, v] of f === 0 ? [[1.4, 10], [1, 12]] : f === 2 ? [[17.6, 10], [18, 12]] : []) s.dot(u, v, "T4", { free: true });
  }],
  MenagerieRing: [20, 19, 8, "140E1A", (s, f) => {
    ringed(s, [10, 11.6], 5.8, 1.5, "g"); s.stroke([[6.4, 15.4], [10, 16.8], [13.6, 15.4]], "g2");
    // four stones, a creature's colour each, waking in turn; the bell's ribbon knotted under them
    s.plate([[4.4, 7], [10, 4.4], [15.6, 7], [13.6, 9.6], [6.4, 9.6]], "t", { face: 3, bevel: 0.9 });
    [["R", 3.6, 6.6], ["E", 7.8, 3.8], ["U", 12.2, 3.8], ["T", 16.4, 6.6]].forEach(([k, u, v], i) => { s.ball(u, v, 2.5, "g"); s.ball(u, v, i === f ? 1.9 : 1.6, k, { ink: 0, top: i === f ? 5 : 4 }); if (i === f) twinkle(s, u - 0.4, v - 0.6, k, false); });
    s.ball(10, 8, 1.4, "g");
  }],
  Choirstone: [21, 22, 6, "160A1C", (s, f) => {
    // three pipes of crystal, one voice at a time, on the ring's gold
    [[5.6, 7.4, 0], [15.4, 8.6, 2], [10.5, 2, 1]].forEach(([u, top, i]) => { const on = i === f || f === 3; s.plate([[u, top], [u + 2.6, top + 3], [u + 2.4, 16], [u - 2.4, 16], [u - 2.6, top + 3]], on ? "T" : "t", { face: on ? 3 : 4, bevel: 1, tones: on ? [5, 4, 2, 2] : [6, 5, 3, 2] }); s.stroke([[u, top + 1], [u, 15]], on ? "T5" : "t6"); });
    s.plate([[2.4, 14.6], [18.6, 14.6], [17, 18], [4, 18]], "g", { face: 4, bevel: 1 }); s.plate([[5.6, 17.6], [15.4, 17.6], [14, 20.8], [7, 20.8]], "h", { face: 3, bevel: 0.9 });
    [["R", 5], ["E", 8.6], ["U", 12.4], ["T", 16]].forEach(([k, u], i) => s.dot(u, 16.2, k + (f === 3 || i === f ? 5 : 3)));
    if (f === 3) for (const [u, v] of [[2, 6], [1.4, 8.4], [2, 10.8], [19, 6], [19.6, 8.4], [19, 10.8], [7.4, 1], [13.6, 1]]) s.dot(u, v, "T3", { free: true });
  }],
};

const sprites = Object.entries(ITEMS).map(([n, [W, H, ticks, dark, draw]]) => ({ path: "Content/Items/Accessories/" + n, W: W + 2, H: H + 2, frames: 4, ticks, palette: pal, dark, glow: LIT, draw(f) { const s = F.flat(W + 2, H + 2, pal); draw(down(s, 1, 1), f); return s.g; } }));   // (a pixel of room all round, for the outline)
// the Astrolabe's star, turning, and the Compass's leap: a dart of light that points up
sprites.push({ path: "Content/Projectiles/Accessories/AstrolabeStar", W: 17, H: 17, frames: 4, palette: pal, dark: "0A1030", glow: LIT, draw(f) {
  const s = F.flat(17, 17, pal), c = [8.5, 8.5], long = f % 2 ? 7 : 8, short = f % 2 ? 5 : 4;
  for (const [n, r, w, k] of [[1, short, 1.5, 2], [0, long, 1.9, 3]]) for (let i = 0; i < 4; i++) { const a = (i / 4 + n / 8) * TAU; s.plate([at(c, w, a - TAU / 8), at(c, r, a), at(c, w, a + TAU / 8), c], "U", { face: k, bevel: 0, ink: 0 }); }
  for (let y = -3; y <= 3; y++) for (let x = -3; x <= 3; x++) { const d = Math.abs(x) + Math.abs(y); if (d <= 3) s.at(8 + x, 8 + y, d < 2 ? "U5" : "U4"); } return s.g; } });
sprites.push({ path: "Content/Projectiles/Accessories/RicochetSpark", W: 9, H: 19, frames: 4, palette: pal, dark: "0E2A14", glow: LIT, draw(f) {
  const s = F.flat(9, 19, pal), k = [0, 0.7, 0, -0.7][f]; s.plate([[4.5, 0.6], [7.6, 5.6], [5.8, 11], [4.5 + k, 18.2], [3.2, 11], [1.4, 5.6]], "E", { face: 3, bevel: 0.9, tones: [4, 4, 2, 2], ink: 0 }); s.plate([[4.5, 2.6], [5.8, 5.8], [4.5 + k * 0.4, 12], [3.2, 5.8]], "E", { face: 5, bevel: 0, ink: 0 }); return s.g; } });
module.exports = { sprites };
