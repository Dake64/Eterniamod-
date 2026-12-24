// THE ELEMENTAL ARSENAL redrawn (D-069, 2026-12-17): the Elementalist's staves and tomes, each its
// own object, its life the one WeaponAnimationSystem names. (The Elemental Sage Scepter has its own
// design.) Every staff lies on the diagonal, head top-right at headOf(N); every tome is vanilla's
// turned book (tools/weapon-magic.js). Element colours are ElementalAttunement.ColorOf's family:
// fire F, water A, wind V, earth T; tones 3 and 4 of a lit element glow.
"use strict";
const K = require("../weapon-kit.js");
const M = require("../weapon-magic.js");
const { P4, headOf, shaft, around, ball, ring, seg, tome } = M;

const S2 = Math.SQRT2;
const xy = (cx, cy, u, v) => [cx + (u + v) / S2, cy + (v - u) / S2];
const dot = (g, cx, cy, u, v, k) => { const [x, y] = xy(cx, cy, u, v); K.put(g, x, y, k); };
const ELEMENTS = {
  ...P4("F", "8A2A10", "D85A28", "FF7A32", "FFD890"), ...P4("A", "1E3C8A", "3A78D0", "5AA8FF", "C4E4FF"),
  ...P4("V", "2A7A5A", "5AB890", "96F0AA", "E8FFF0"), ...P4("T", "52300F", "9C6428", "D2A064", "F8E0B0"),
};
const GOLD = P4("g", "6A4A14", "B0862E", "E2BC52", "FFF0A0");
const BRASS = P4("r", "5A3A14", "9A6A28", "D0A050", "F4D890");
const SILVER = P4("s", "3A4458", "7A869C", "B8C4D4", "F0F4FF");
const IRON = P4("i", "1C1E26", "3A3E4A", "5E6474", "9098AC");
const sprites = [];

// ---- EMBER SPARK (White, fire) -- a charred wand bound in copper wire, a copper claw holding a live
// coal: the coal breathes brighter and darker, cinders rise off it.
{ const N = 20, [CX, CY] = headOf(N);
  const pal = { ...P4("w", "1A100C", "3A2418", "5C3A24", "84583A"), ...P4("r", "5A2A10", "9A4E22", "D07A3A", "F4B078"), ...P4("E", "5A1A0A", "D85A28", "FF9A40", "FFE080"), C: "FFB040", D: "FFF0B0" };
  const CINDERS = [[[16, 1]], [[16, 0], [13, 1]], [[13, 0], [17, 2]], [[17, 1], [12, 2]]];
  sprites.push({ path: "Content/Items/Weapons/Magic/EmberSpark", W: N, H: N, frames: 4, ticks: 8, palette: pal, dark: "100806", glow: ["E2", "E3", "E4", "C", "D"], draw: (f) => {
    const g = K.grid(N, N), heat = [0, 1, 1, 0][f];
    shaft(g, N, 1, 2 * CX - 4, "w", { bands: [[1, 3, "r"], [16, 16, "r"], [18, 18, "r"], [20, 20, "r"]] });
    around(g, CX, CY, 4, (u, v) => {
      if (u >= -3 && u < -1.6 && Math.abs(v) <= 2.2) return "r" + (v < 0 ? "3" : v < 1 ? "2" : "1");        // the claw's cup
      if (u >= -1.6 && u <= 1.4 && Math.abs(Math.abs(v) - (2.1 - Math.max(0, u) * 0.5)) < 0.55) return "r" + (v < 0 ? "4" : "1");   // its prongs
      return "";
    });
    ball(g, CX + 0.35, CY - 0.35, 1.9, "E", (dx, dy, d, t) => "E" + Math.min(4, (t > 0.4 ? 4 : t > -0.2 ? 3 : d > 1.4 ? 1 : 2) + (heat && t <= 0.4 ? 1 : 0)));
    for (const [x, y] of CINDERS[f]) K.put(g, x, y, y === 0 ? "D" : "C");
    return g; } });
}

// ---- SPARK ROD (Blue, fire) -- an iron rod gripped in leather, forked at the top: a flint on one
// prong, a steel striker on the other; a spark leaps the gap, arcs, and falls as two embers.
{ const N = 22, [CX, CY] = headOf(N);
  const pal = { ...IRON, ...BRASS, ...P4("l", "2A1610", "4E2C1C", "704430", "94603E"), ...P4("f", "4A3A2A", "7A6448", "A88E6A", "D8C49C"), ...SILVER, S: "FFF6C8", T: "FFB040" };
  const SPARK = [[[3.6, 0]], [[3.2, -0.6], [3.8, 0.2], [3.2, 0.9], [4.6, -0.2]], [[2.6, -1.4], [3.4, -0.6], [2.8, 0.2], [3.6, 0.9], [2.8, 1.6], [4.6, 0.1], [5.4, 0.8], [4.8, -1.2], [1.8, 2.6]], [[2.0, 2.0], [1.2, -2.2], [5.0, 1.4]]];
  sprites.push({ path: "Content/Items/Weapons/Magic/SparkRod", W: N, H: N, frames: 4, ticks: 6, palette: pal, dark: "0E0C10", glow: ["S", "T"], draw: (f) => {
    const g = K.grid(N, N);
    shaft(g, N, 1, 2 * CX - 8, "i", { bands: [[1, 3, "r"], [6, 14, "l"], [15, 16, "r"], [2 * CX - 10, 2 * CX - 8, "r"]] });
    around(g, CX, CY, 6, (u, v) => {
      if (u < -4 || u > 4.6) return "";
      const off = 1.0 + (u + 4) * 0.3;                                                    // the fork opens upward
      if (u > 2.2 && Math.abs(-v - off) < 1.1) return "f" + (-v > off + 0.3 ? "4" : u > 3.6 ? "3" : "2");   // the flint, set on the lit prong
      if (u > 2.4 && Math.abs(v - off) < 1.0) return "s" + (v < off - 0.3 ? "4" : "2");                 // the steel striker
      if (Math.abs(-v - off) < 0.7) return "i" + "4";                                    // the prongs
      if (Math.abs(v - off) < 0.7) return "i" + "2";
      if (u < -2.6 && Math.abs(v) < 1.9) return "r" + (v < -0.5 ? "4" : v < 0.6 ? "3" : "1");                 // the brass knuckle
      return "";
    });
    SPARK[f].forEach(([u, v], i) => dot(g, CX, CY, u, v, f === 2 && i < 6 ? "S" : f === 1 && i < 2 ? "S" : "T"));
    return g; } });
}

// ---- BOREAL STAFF (Blue, water) -- pale boreal wood under a cap of packed snow, crowned with a long
// icicle and two small ones beside it; a glint runs up the icicle.
{ const N = 22, [CX, CY] = headOf(N);
  const pal = { ...P4("w", "3E342C", "6A5C4E", "948472", "BCAE9A"), ...P4("l", "2A1E18", "4A3628", "6A5040", "8A7058"), ...P4("c", "3A7A9C", "6AB4D8", "A8E4F8", "E8FAFF"), ...P4("n", "8AA0B4", "C4D4E2", "E8F0F8", "FFFFFF"), G: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/BorealStaff", W: N, H: N, frames: 4, ticks: 8, palette: pal, dark: "10141C", glow: ["G"], draw: (f) => {
    const g = K.grid(N, N);
    shaft(g, N, 1, 2 * CX - 6, "w", { bands: [[8, 13, "l"]] });
    around(g, CX, CY, 7, (u, v) => {
      const hw = 1.9 * (1 - (u + 3) / 9.5);                                               // the icicle tapers to its point
      if (u >= -3 && u <= 6.4 && Math.abs(v) <= hw) return Math.abs(u - (-2 + f * 2.3)) < 0.7 && v < 0.3 ? "G" : "c" + (v < -hw * 0.45 ? "4" : v < 0.2 ? "3" : v < hw * 0.6 ? "2" : "1");
      for (const s of [-1, 1]) { const su = u + 1, sv = v - s * 2.3; if (su >= 0 && su <= 2.6 && Math.abs(sv - s * su * 0.5) <= 0.7 * (1 - su / 3)) return "c" + (s < 0 ? "4" : "2"); }   // the small icicles
      if (u >= -4.6 && u < -3 && Math.abs(v) <= 2.3) return "n" + (v < -0.8 ? "4" : v < 0.8 ? "3" : "2");   // the snow cap
      return "";
    });
    return g; } });
}

// ---- GRANITE CORE (Orange, earth) -- a shaft of speckled granite split into two prongs; between them
// a granite core floats and bobs, its blue veins pulsing like the Granite Elementals'.
{ const N = 24, [CX, CY] = headOf(N);
  const pal = { ...P4("k", "1E2438", "3A4262", "5A6488", "8C98BE"), ...SILVER, B: "3C9CFF", C: "C8F0FF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/GraniteCore", W: N, H: N, frames: 4, ticks: 9, palette: pal, dark: "0A0C14", glow: ["B", "C"], draw: (f) => {
    const g = K.grid(N, N), bob = [0, -1, -1, 0][f], hot = f === 1 || f === 2;
    shaft(g, N, 1, 2 * CX - 8, "k", { at: (a, b) => (K.mod(a * 7 + b * 3, 11) === 0 ? "k4" : ""), bands: [[1, 3, "s"], [2 * CX - 10, 2 * CX - 9, "s"]] });
    around(g, CX, CY, 6, (u, v) => {
      const off = 2.4 + Math.max(0, u + 1) * 0.25;
      if (u >= -4.4 && u <= 2.2 && Math.abs(Math.abs(v) - off) < 0.7) return "k" + (v < 0 ? (u > 1 ? "4" : "3") : "1");   // the prongs
      if (u >= -4.4 && u < -3 && Math.abs(v) < 2.4) return "k" + (v < 0 ? "3" : "2");
      return "";
    });
    ball(g, CX + 0.3, CY - 0.3 + bob, 3.1, "k", (dx, dy, d) => (d < 0.9 ? "C" : d < 2.6 && Math.abs(Math.sin(Math.atan2(dy, dx) * 1.5 + 0.6)) < 0.3 ? (hot ? "C" : "B") : ""));   // a glowing heart, three veins out of it
    return g; } });
}

// ---- GALE SCEPTER (Green, wind) -- ash wood ringed in silver, crowned with a little cloud; a gust
// curls round it, a quarter turn a frame.
{ const N = 24, [CX, CY] = headOf(N);
  const pal = { ...P4("w", "4A3E30", "7A6A54", "A8987A", "D0C2A2"), ...SILVER, ...P4("n", "7A8AA4", "B4C2D4", "E0E8F2", "FFFFFF"), ...P4("x", "1E6A54", "2E9070", "4AC090", "A0F0C8"), W: "E8FFF0" };
  sprites.push({ path: "Content/Items/Weapons/Magic/GaleScepter", W: N, H: N, frames: 4, ticks: 7, palette: pal, dark: "141820", glow: ["W"], draw: (f) => {
    const g = K.grid(N, N), ox = CX + 0.2, oy = CY - 0.2;
    shaft(g, N, 1, 2 * CX - 7, "w", { bands: [[1, 3, "s"], [12, 13, "s"], [2 * CX - 9, 2 * CX - 7, "s"]] });
    for (const [cx, cy, r] of [[-2.2, 0.6, 2.0], [0.2, -1.2, 2.7], [2.6, -0.2, 2.2], [0.4, 1.0, 2.2]]) ball(g, ox + cx, oy + cy, r, "n");   // a cloud of four puffs
    for (let x = Math.floor(ox - 4); x <= ox + 4; x++) if (K.get(g, x, Math.floor(oy + 2.6))) K.put(g, x, oy + 2.6, "n1");   // its flat, shaded underside
    for (let i = 0; i <= 12; i++) {                                                        // the gust: a curl that wheels round it
      const t = i / 12, ang = f * Math.PI / 2 + t * 3.4, r = 5.0 - t * 2.0;
      const x = ox + Math.cos(ang) * r, y = oy + Math.sin(ang) * r * 0.85;
      if (!K.get(g, Math.floor(x), Math.floor(y)) || t > 0.55) K.put(g, x, y, t > 0.85 ? "W" : t > 0.5 ? "x4" : "x3");
    }
    return g; } });
}

// ---- MAGMA TOME (Orange, fire) -- obsidian boards cracked with magma under iron corners, a flame
// glyph burning in the middle: the cracks breathe, dull to white-hot and back.
{ const W = 16, H = 17;
  const pal = { ...P4("c", "140C14", "2A1A26", "44303E", "6A5060"), ...P4("p", "5A4A3A", "A8946E", "D8C49C", "F4E8C8"), ...IRON, L: "C84A18", M: "FF9A30", N: "FFE080" };
  const CRACKS = [[[0, 0], [-2, -2], [-3, -2], [-5, -4]], [[0, 0], [2, -1], [3, -3], [4, -3]], [[0, 0], [1, 2], [3, 3], [4, 5]], [[0, 0], [-2, 1], [-2, 3], [-4, 4]]];
  sprites.push({ path: "Content/Items/Weapons/Magic/MagmaTome", W, H, frames: 4, ticks: 7, palette: pal, dark: "0A0408", glow: ["L", "M", "N"], draw: (f) => {
    const T = tome(W, H, 7, 7, 7, 6, { corner: "i" }), g = T.g, hot = ["L", "M", "N", "M"][f];
    for (const c of CRACKS) for (let i = 1; i < c.length; i++) seg(g, 7 + c[i - 1][0], 7 + c[i - 1][1], 7 + c[i][0], 7 + c[i][1], (x, y) => { const at = T.cover(x, y); return at && at.e >= 2 ? (i === 1 ? hot : f === 2 ? "M" : "L") : ""; });
    for (const [x, y, k] of [[7, 4, "M"], [6, 5, "M"], [8, 5, "L"], [7, 5, "N"], [6, 6, "M"], [7, 6, "N"], [8, 6, "M"], [7, 7, "M"], [6, 7, "L"], [8, 7, "L"]]) K.put(g, x, y, f === 0 && k === "N" ? "M" : k);   // the flame glyph
    return g; } });
}

// ---- ELEMENTAL APPRENTICE STAFF (Light Red, all four) -- a plain oak staff with a brass holder and a
// glass prism that takes each element's colour in turn.
{ const N = 24, [CX, CY] = headOf(N);
  const pal = { ...P4("w", "3A2414", "6A4428", "9A6A40", "C49A68"), ...BRASS, ...ELEMENTS };
  const EL = ["F", "A", "T", "V"];
  sprites.push({ path: "Content/Items/Weapons/Magic/ElementalApprenticeStaff", W: N, H: N, frames: 4, ticks: 8, palette: pal, dark: "120C08", glow: ["F3", "F4", "A3", "A4", "T3", "T4", "V3", "V4"], draw: (f) => {
    const g = K.grid(N, N), e = EL[f];
    shaft(g, N, 1, 2 * CX - 8, "w", { bands: [[1, 3, "r"], [10, 11, "r"], [2 * CX - 10, 2 * CX - 8, "r"]] });
    around(g, CX, CY, 7, (u, v) => {
      const hw = 3.3 - (u + 2.2) * 0.58;                                                   // the prism, point up the axis
      if (u >= -2.2 && u <= 3.6 && Math.abs(v) <= hw) return Math.abs(v) > hw - 0.7 ? e + (v < 0 ? "4" : "2") : e + (v < -0.4 ? "4" : "3");
      if (u >= -4.2 && u < -2.2 && Math.abs(v) <= 2.2) return "r" + (v < -0.6 ? "4" : v < 0.6 ? "3" : "1");      // the holder
      if (u >= -2.2 && u <= 0.6 && Math.abs(Math.abs(v) - 3.3 + (u + 2.2) * 0.3) < 0.6) return "r" + (v < 0 ? "4" : "1");   // its prongs
      return "";
    });
    return g; } });
}

// ---- PHOENIX STAFF (Light Red, fire) -- red lacquer banded in gold, a golden firebird on top beating
// its wings of flame, its tail of fire trailing down the staff.
{ const N = 26, [CX, CY] = headOf(N);
  const pal = { ...P4("l", "4A0E0E", "8A1E18", "C03A28", "E8704A"), ...GOLD, ...ELEMENTS, e: "1A0806" };
  // the wing tip's reach along the staff, frame by frame: raised, level, swept down, level
  const TIP = [2.8, 0.6, -2.0, 0.6];
  // which side of the line p->q a point lies on, for the wing's triangle
  const side = (u, v, p, q) => (q[0] - p[0]) * (v - p[1]) - (q[1] - p[1]) * (u - p[0]);
  sprites.push({ path: "Content/Items/Weapons/Magic/PhoenixStaff", W: N, H: N, frames: 4, ticks: 6, palette: pal, dark: "160608", glow: ["F3", "F4"], draw: (f) => {
    const g = K.grid(N, N);
    shaft(g, N, 1, 2 * CX - 9, "l", { bands: [[1, 3, "g"], [10, 11, "g"], [18, 19, "g"]] });
    around(g, CX, CY, 9, (u, v) => {
      if (u >= -2.6 && u <= 2.8 && Math.abs(v) <= 1.5 * (1 - ((u - 0.1) / 2.8) ** 2) + 0.3) return u > 1.8 && v < -0.1 && v > -1 ? "e" : "g" + (v < -0.5 ? "4" : v < 0.5 ? "3" : "2");   // the body, its eye
      if (u > 2.8 && u <= 3.9 && Math.abs(v) <= 0.6) return "g4";                                                   // the beak
      if (u > 1.4 && u < 3.4 && v < -1 && v > -2.2 && Math.abs(v + 1 + (u - 1.4) * 0.6) < 0.6) return "F4";       // the crest of flame
      for (const s of [-1, 1]) {                                                           // the wings: triangles of flame feathers, swept back
        const root = [1.0, s * 1.1], tip = [1.0 + TIP[f], s * 6.0], tail = [-2.6, s * 1.1];
        const a = side(u, v, root, tip), b = side(u, v, tip, tail), c = side(u, v, tail, root);
        if ((a >= 0 && b >= 0 && c >= 0) || (a <= 0 && b <= 0 && c <= 0)) {
          const far = Math.abs(v) / 6;
          return "F" + (far > 0.72 ? "4" : K.mod(Math.floor((u - v * s * 0.4) * 0.9), 2) ? "3" : "2");
        }
      }
      if (u >= -6.4 && u < -2.4 && Math.abs(Math.abs(v) - (-2.4 - u) * 0.5) < 0.7) return "F" + (u < -5 ? "4" : "3");   // the tail of fire, forked
      return "";
    });
    return g; } });
}

// ---- GLACIAL SCEPTER (Lime, water) -- silver-blue steel, four claws holding a great ice crystal cut
// in facets, a cold light at its heart; a glint sweeps across the ice.
{ const N = 26, [CX, CY] = headOf(N);
  const pal = { ...P4("s", "1E2A40", "3E4E6C", "6A7E9E", "B4C6E0"), ...P4("c", "2A6A90", "5AA8D8", "A0DCF8", "E4F8FF"), n: "FFFFFF", G: "FFFFFF", H: "9CE8FF" };
  sprites.push({ path: "Content/Items/Weapons/Magic/GlacialScepter", W: N, H: N, frames: 4, ticks: 8, palette: pal, dark: "0C1420", glow: ["G", "H"], draw: (f) => {
    const g = K.grid(N, N), sweep = -4 + f * 2.8;
    shaft(g, N, 1, 2 * CX - 10, "s", { bands: [[1, 3, "c"], [12, 13, "c"], [20, 21, "c"]] });
    around(g, CX, CY, 9, (u, v) => {
      const cu = u - 1.2, inside = Math.abs(cu) / 5.2 + Math.abs(v) / 3.3;
      if (inside <= 1) {
        if (inside > 0.84) return "c" + (v < 0 ? "3" : "1");                               // the facet edges
        if (Math.abs(cu - sweep - v * 0.5) < 0.6) return "G";                             // the glint, sweeping
        if (Math.hypot(cu, v) < 1.1) return "H";                                         // the cold light at its heart
        return "c" + (v < 0 ? (cu > 0 ? "4" : "3") : cu > 0 ? "2" : "1");
      }
      for (const s of [-1, 1]) if (u >= -5.4 && u <= -1.4 && Math.abs(v - s * (1.5 + (u + 5.4) * 0.45)) < 0.7) return "s" + (s < 0 ? "4" : "1");   // the four claws
      if (u >= -5.6 && u < -4 && Math.abs(v) < 2) return "s" + (v < -0.6 ? "4" : v < 0.6 ? "3" : "2");
      if (u < -3.6 && u > -5 && Math.abs(Math.abs(v) - 3.2) < 0.5) return "n";                                     // rime on the claws
      return "";
    });
    return g; } });
}

// ---- STORM ORB (Lime, wind) -- a lightning rod of dark iron wound with copper, an iron cage holding a
// glass orb full of storm cloud; lightning forks through it, a different fork each flash, and a dark beat.
{ const N = 26, [CX, CY] = headOf(N);
  const pal = { ...IRON, ...P4("r", "5A2A10", "9A4E22", "D07A3A", "F4B078"), ...P4("m", "1E2438", "34405C", "56648A", "8A98BE"), ...P4("g", "4A6A8A", "7A9CBC", "AACCE6", "E4F2FF"), q: "FFFFFF", Y: "FFF28A", Z: "FFFFFF" };
  const FORK = [[[-1, -2.4], [0, -0.6], [-0.8, 0.4], [0.6, 2.2]], [[1.6, -1.8], [0.4, -0.2], [1.2, 0.8], [-0.4, 2.4]], [[-0.4, -2.6], [0.6, -0.8], [-0.6, 0.6], [0.4, 2.4]], []];
  sprites.push({ path: "Content/Items/Weapons/Magic/StormOrb", W: N, H: N, frames: 4, ticks: 6, palette: pal, dark: "0A0C14", glow: ["Y", "Z"], draw: (f) => {
    const g = K.grid(N, N), ox = CX + 0.6, oy = CY - 0.6;
    shaft(g, N, 1, 2 * CX - 10, "i", { bands: [[1, 3, "r"], [8, 8, "r"], [10, 10, "r"], [12, 12, "r"], [2 * CX - 12, 2 * CX - 10, "r"]] });
    ring(g, ox, oy, 3.7, 4.7, (ang) => (Math.abs(Math.sin(2 * (ang + Math.PI / 4))) > 0.8 || Math.cos(ang - 2.36) > 0.7 ? "i" + (Math.cos(ang + 2.36) > 0 ? "4" : "3") : ""));   // the cage
    ball(g, ox, oy, 3.6, "m", (dx, dy, d, t) => (d > 2.9 ? "g" + (t > 0.2 ? "4" : t > -0.4 ? "3" : "2") : ""));   // the glass round the cloud
    K.put(g, ox - 1.8, oy - 1.9, "q");
    const fk = FORK[f];
    for (let i = 1; i < fk.length; i++) K.line(g, ox + fk[i - 1][0], oy + fk[i - 1][1], ox + fk[i][0], oy + fk[i][1], i === 2 ? "Z" : "Y");
    return g; } });
}

// ---- HURRICANE STAFF (Yellow, wind) -- weathered teak lashed with rope, a funnel of wind on top, wide
// above and narrow where it grips the staff: its bands roll upward and debris circles it.
{ const N = 28, [CX, CY] = headOf(N);
  const pal = { ...P4("w", "3A2410", "6A4220", "94622E", "BC8A4E"), ...P4("y", "5A4A2A", "9A8456", "C8B484", "ECDCB0"), ...P4("t", "4E5C6C", "8492A4", "B8C6D2", "E8F0F6"), d: "6A4A2A", e: "4A6A30", V: "B8FFD0" };
  sprites.push({ path: "Content/Items/Weapons/Magic/HurricaneStaff", W: N, H: N, frames: 4, ticks: 5, palette: pal, dark: "10141A", glow: ["V"], draw: (f) => {
    const g = K.grid(N, N);
    shaft(g, N, 1, 2 * CX - 9, "w", { bands: [[6, 12, "y"], [2 * CX - 12, 2 * CX - 10, "y"]] });
    around(g, CX, CY, 9, (u, v) => {
      if (u < -4.4 || u > 5) return "";
      const hw = 0.7 + (u + 4.4) * 0.42;
      if (Math.abs(v) > hw) return "";
      if (Math.abs(v) < 0.5 && u > -1 && K.mod(Math.floor(u * 1.4 - f), 3) === 0) return "V";          // the eye's draught
      const band = K.mod(Math.floor((u + 4.4) * 0.8 - f * 0.5), 2);
      return "t" + (v < -hw * 0.55 ? "4" : v > hw * 0.6 ? "1" : band ? "3" : "2");
    });
    for (let i = 0; i < 3; i++) {                                                          // debris in orbit
      const ang = f * Math.PI / 2 + i * 2.1, u = 1.6 + Math.sin(ang) * 1.6, v = Math.cos(ang) * 5.4;
      dot(g, CX, CY, u, v, i === 1 ? "e" : "d");
    }
    return g; } });
}

// ---- SEISMIC SCEPTER (Yellow, earth) -- a dark haft bound in bronze bearing a block of basalt split by
// a glowing crack; three stones hover round it, bobbing.
{ const N = 28, [CX, CY] = headOf(N);
  const pal = { ...P4("d", "1E120C", "3E2A1A", "66482E", "9A7650"), ...P4("b", "4E3418", "8A6030", "BC8C4C", "F0CC8C"), ...P4("k", "2A2420", "4E443C", "786A5E", "B0A294"), L: "FF9A30", M: "FFD890" };
  const STONES = [[5.6, 0.2, 1.2], [0.4, -5.3, 1], [0.2, 5.1, 1]];
  sprites.push({ path: "Content/Items/Weapons/Magic/SeismicScepter", W: N, H: N, frames: 4, ticks: 8, palette: pal, dark: "100C0A", glow: ["L", "M"], draw: (f) => {
    const g = K.grid(N, N), hot = f === 1 || f === 2 ? "M" : "L";
    shaft(g, N, 1, 2 * CX - 8, "d", { bands: [[1, 3, "b"], [9, 10, "b"], [17, 18, "b"], [2 * CX - 10, 2 * CX - 8, "b"]] });
    around(g, CX, CY, 6, (u, v) => {
      if (Math.abs(u) > 2.8 || Math.abs(v) > 3 || Math.abs(u) + Math.abs(v) > 4.8) return "";
      if (Math.abs(v - (u * 0.45 + (K.mod(Math.floor(u + 3), 2) ? 0.5 : -0.4))) < 0.5 && Math.abs(u) < 2.4) return hot;   // the crack
      return "k" + (v < -1.8 || (u > 2 && v < 0) ? "4" : v < 0 ? "3" : v < 1.8 ? "2" : "1");
    });
    STONES.forEach(([u, v, r], i) => {
      const bob = [0, 1, 1, 0][(f + i) % 4];
      const [x, y] = xy(CX, CY, u, v);
      for (const [dx, dy, k] of [[0, 0, "k4"], [1, 0, "k2"], [0, 1, "k3"], [1, 1, "k1"]]) if (r > 1 || dx + dy < 2) K.put(g, x + dx, y + dy - bob, k);
    });
    return g; } });
}

// ---- GRIMOIRE OF THE FOUR ELEMENTS (Cyan, all four) -- teal leather under gold corners, a gold rune
// ring round a white heart, each element's sigil in its quarter; the quarters light in turn.
{ const W = 17, H = 18;
  const pal = { ...P4("c", "0E2A30", "1E4A52", "2E6A72", "4E949A"), ...P4("p", "5A5040", "B0A488", "DCD0B4", "F8F0DC"), ...GOLD, ...ELEMENTS, C: "FFFFFF" };
  const SIGILS = [
    { e: "F", at: [0, -4], px: [[0, -1], [-1, 0], [0, 0], [1, 0], [-1, 1], [0, 1], [1, 1]] },                     // fire: a flame
    { e: "A", at: [4, 0], px: [[0, -1], [-1, 0], [0, 0], [1, 0], [0, 1]] },                                        // water: a drop
    { e: "T", at: [0, 4], px: [[-1, -1], [0, -1], [1, -1], [-1, 0], [1, 0], [-1, 1], [0, 1], [1, 1]] },            // earth: a stone ring
    { e: "V", at: [-4, 0], px: [[-1, -1], [0, -1], [1, 0], [0, 1], [-1, 1]] },                                     // wind: a curl
  ];
  sprites.push({ path: "Content/Items/Weapons/Magic/GrimoireOfFiveElements", W, H, frames: 4, ticks: 8, palette: pal, dark: "06141A", glow: ["F3", "F4", "A3", "A4", "T3", "T4", "V3", "V4", "C"], draw: (f) => {
    const T = tome(W, H, 8, 8, 8, 7, { corner: "g" }), g = T.g;
    ring(g, 8.5, 8.5, 1.6, 2.4, (ang) => "g" + (Math.cos(ang + 2.36) > 0.3 ? "4" : "2"));
    K.put(g, 8, 8, "C");
    SIGILS.forEach((s, i) => { for (const [x, y] of s.px) K.put(g, 8 + s.at[0] + x, 8 + s.at[1] + y, s.e + (i === f ? (y < 0 ? "4" : "3") : y < 0 ? "2" : "1")); });
    return g; } });
}

// ---- CATACLYSM STAFF (Red, all four) -- a haft of starmetal banded in gold, four gold prongs holding a
// nebula that swirls; a comet of each element wheels round it.
{ const N = 30, [CX, CY] = headOf(N);
  const pal = { ...P4("m", "1A1430", "34285A", "56468A", "8A7AC0"), ...GOLD, ...ELEMENTS, ...P4("q", "3A1A5A", "6A2A8A", "B04AB8", "F4A8EC"), W: "FFFFFF" };
  const EL = ["F", "A", "T", "V"];
  sprites.push({ path: "Content/Items/Weapons/Magic/CataclysmStaff", W: N, H: N, frames: 4, ticks: 6, palette: pal, dark: "0A0814", glow: ["q3", "q4", "W", "F3", "F4", "A3", "A4", "T3", "T4", "V3", "V4"], draw: (f) => {
    const g = K.grid(N, N), ox = CX + 0.4, oy = CY - 0.4;
    shaft(g, N, 1, 2 * CX - 9, "m", { bands: [[1, 3, "g"], [12, 13, "g"], [22, 23, "g"], [2 * CX - 11, 2 * CX - 9, "g"]] });
    ring(g, ox, oy, 3.5, 4.3, (ang) => (K.mod(ang + Math.PI / 4, Math.PI / 2) < 0.5 ? "g" + (Math.cos(ang + 2.36) > 0 ? "4" : "2") : ""));   // the prongs
    ball(g, ox, oy, 3.4, "q", (dx, dy, d) => (d < 0.9 ? "W" : "q" + (1 + K.mod(Math.floor(Math.atan2(dy, dx) * 2 / Math.PI * 2 + d * 1.3 - f), 4))));
    EL.forEach((e, i) => {                                                                 // the comets, a sixteenth of a turn a frame
      const ang = i * Math.PI / 2 + f * Math.PI / 8;
      for (let t = 0; t < 3; t++) { const a = ang - t * 0.28; K.put(g, ox + Math.cos(a) * 5.6, oy + Math.sin(a) * 5.6, e + (t === 0 ? "4" : "3")); }
    });
    return g; } });
}

// ---- HEART OF GAIA (Purple, all four) -- a living staff of bark sprouting leaves, its roots curled into a
// cradle round a little world: oceans and lands turning, clouds drifting over, its air aglow.
{ const N = 30, [CX, CY] = headOf(N);
  const pal = { ...P4("w", "2A1C10", "4E3620", "74543A", "9A7A58"), ...P4("l", "1E4A1E", "3A7A30", "5AA848", "96D878"), ...P4("o", "143A6A", "2A6AB0", "4A9AE0", "A8DCFF"), n: "FFFFFF", H: "B8FFC8" };
  sprites.push({ path: "Content/Items/Weapons/Magic/HeartOfGaia", W: N, H: N, frames: 4, ticks: 8, palette: pal, dark: "0C0A08", glow: ["H"], draw: (f) => {
    const g = K.grid(N, N), ox = CX + 0.4, oy = CY - 0.4;
    shaft(g, N, 1, 2 * CX - 9, "w", { at: (a, b) => (b === -1 && K.mod(a, 9) === 4 ? "l3" : b === 1 && K.mod(a, 9) === 0 ? "l2" : "") });
    for (const [a, s] of [[12, -1], [22, 1], [28, -1]]) { const [x, y] = K.xyOf(N, a, s * 2); K.put(g, x, y, "l" + (s < 0 ? "4" : "2")); K.put(g, x + (s < 0 ? -1 : 1), y, "l3"); }   // sprouting leaves
    ring(g, ox, oy, 3.5, 4.4, (ang) => (Math.cos(ang - 2.36) > -0.15 ? "w" + (Math.cos(ang + 2.36) > 0.2 ? "4" : K.mod(Math.floor(ang * 3), 2) ? "2" : "3") : ""));   // the root cradle
    ring(g, ox, oy, 3.4, 4.1, (ang) => (Math.cos(ang - 2.36) <= -0.15 && Math.cos(ang + 2.36) > -0.4 ? "H" : ""));   // the air, where the roots leave it
    ball(g, ox, oy, 3.4, "o", (dx, dy, d, t) => {
      if (Math.sin(dx * 0.9 - f * 0.9 + dy * 2.1) > 0.86) return "n";                       // clouds
      if (Math.sin(dx * 1.3 + f * 1.1) + Math.cos(dy * 1.7 + 0.4) > 0.75) return "l" + (t > 0.3 ? "4" : t > -0.3 ? "3" : "2");   // land
      return "";
    });
    return g; } });
}

module.exports = { name: "ElementalArsenal", sprites };
