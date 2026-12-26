// THE ADVANCED SUMMONER'S LEGION, drawn a second time (D-078, 2026-12-25): the seven standards and the seven who answer them.
// Each standard has the shape of what it calls -- a lantern full of wisps, a war banner, a rune stone in its claws, two stone
// arms round a live coal, an eye on a pylon, a ghost horse's head, a dark star with its thorns -- and each legionnaire is
// its own body, where they had been seven small lumps. What they fight with is drawn by the code (their spears, arms, threads,
// lances and claws), so it is not on their sheets.
//
// On a flat sheet: u to the right, v down, light from the top left; a standard's butt at the bottom left, the legion facing right.
"use strict";
const F = require("../weapon-forge.js");
const { ramp, clamp, mod } = F;
const N = 26, TAU = Math.PI * 2;
const sprites = [];

const icon = (at, palette, o, draw) => sprites.push({ ...at, palette, dark: o.dark, glow: o.glow || "", bare: o.bare || [],
  draw: (f) => { const s = F.flat(at.W, at.H, palette); draw(s, f); return s.g; } });
const body = icon;
const free = (s, list, k) => { for (const [x, y, own] of list) s.dot(x + 0.5, y + 0.5, own || k, { free: true }); };
const wrapped = (m, turn = 2.6, lo = 1) => ({ t, d, tone }) => m + (mod(t + d * 0.7, turn) < 0.85 ? Math.max(1, lo) : tone);
const banded = (m, b, at) => ({ t, tone }) => (at.some(([a, w]) => Math.abs(t - a) < w) ? b : m) + tone;

const WOOD = ["3A1F1A", "643824", "935C30", "BE8846", "E8C484"];
const GOLD = ["5C2C1A", "9A6020", "D8982E", "F8D05A", "FFF4B4"];
const BRONZE = ["40221C", "7A4822", "B47A32", "E0AE58", "FFE8A8"];
const STONE = ["2A3040", "4A5468", "747F94", "A4AEBC", "DCE2E4"];
const ROCK = ["38242E", "5C4046", "8A6A68", "B89A8C", "E8D2B8"];
const STEEL = ["262C42", "4A5470", "7C88A4", "B4BECE", "F0F4F6"];
const WISP = ["0E5058", "1E8478", "3CC494", "86F0B4", "E4FFE4"];
const GHOST = ["1E3E74", "3468A4", "5C9CD0", "9CD0F0", "E6FAFF"];
const RIDE = ["1C3A6A", "2C6890", "4AA4B4", "8CE0D8", "E8FFF8"];
const VOID = ["0C0618", "1C0E34", "341A5C", "5A2E94", "8E54D0"];

// a small flame with a face: what the wisps are, in their lantern and out of it
function wisp(s, x, y, r, f, m = "g") {
  const k = [0, 1, 0.3, -0.8][f], h = r * [2.3, 2.7, 2.5, 2.1][f];
  s.tube([[x, y], [x - 0.2 * r, y - r * 0.9], [x - 0.5 * r + k * 0.5, y - h * 0.75], [x - 0.2 * r + k, y - h]], [[0, r * 0.95], [r, r * 0.8], [h * 0.8, r * 0.3], [h, 0.35]], m);
  s.ball(x, y, r, m, { ink: 0 });
  s.oval(x + 0.1 * r, y + 0.25 * r, r * 0.6, r * 0.55, () => m + "5", { ink: 0 });
}

// ---- WISP LANTERN -- a crooked root with a round lantern hanging from it, a wisp looking out through the glass; two more have got
// out and go round it. The lantern sways.
{ const pal = { ...ramp("w", WOOD), ...ramp("b", GOLD), ...ramp("g", WISP), q: "123C48", h: "DCFFF4" };
  icon({ path: "Content/Items/Weapons/Summoner/WispLantern", W: 26, H: 26, frames: 4, ticks: 9 }, pal, { dark: "160A0C", glow: ["g3", "g4", "g5", "h"], bare: ["h"] }, (s, f) => {
    const sw = [0, 0.7, 0, -0.7][f], x = 19 + sw;
    s.tube([[2.6, 23.6], [7.4, 18], [9, 12.4], [11, 6.4], [15, 2.8], [19.6, 3], [20.6, 5]], [[0, 1.7], [12, 1.4], [24, 1.1], [29, 0.8]], wrapped("w", 4.2, 1));
    s.tube([[8.6, 13.4], [6, 10.8], [5.6, 8.6]], [[0, 1.1], [5, 0.5]], "w");                             // a twig left on it
    s.tube([[4.6, 21.2], [6.2, 19.4]], 1.8, "b");
    s.stroke([[20, 5.6], [x + 0.4, 7.4]], "b3", { free: true });
    s.ball(x, 13.4, 4.7, ({ tone, m }) => (m > 0.8 ? "g" + Math.min(2, tone) : "q"));                      // the glass
    wisp(s, x, 14.6, 2.3, f);
    s.dot(x - 0.8, 14.4, "q"); s.dot(x + 1.2, 14.4, "q");
    s.stroke([[x - 3.2, 10.8], [x - 3.8, 13]], "h");
    s.plate([[x - 3.4, 9.6], [x - 1.2, 7], [x + 1.2, 7], [x + 3.4, 9.6]], "b"); s.plate([[x - 3, 17], [x + 3, 17], [x + 1.6, 19.6], [x - 1.6, 19.6]], "b");
    s.dot(x, 20.4, "b2", { free: true });
    const a = (f / 4) * TAU;
    for (const [q, r] of [[a, 1.2], [a + 2.6, 1]]) { const px = 18.4 + Math.cos(q) * 6.6, py = 14.6 + Math.sin(q) * 7.8; if (px > 1) { s.ball(px, py, r, "g", { ink: 0 }); s.dot(px, py, "g5"); } }
  });
  body({ path: "Content/Projectiles/Summoner/WispMinion", W: 15, H: 18, frames: 4 }, pal, { dark: "06262E", bare: ["g5"] }, (s, f) => {
    wisp(s, 7.4, 12, 4.3, f);
    const lick = [0, 1, 0, -1][f];
    s.tube([[4.2, 11], [2.2, 8.4], [2.6 + lick * 0.6, 5.8]], [[0, 1.3], [3, 0.8], [6, 0.35]], "g", { ink: 0 });
    s.tube([[10.6, 11], [12.4, 9], [12 - lick * 0.6, 7]], [[0, 1.2], [5, 0.4]], "g", { ink: 0 });
    s.oval(8, 12.6, 3.3, 3, () => "g5", { ink: 0 });
    for (const x of [6, 9]) for (const y of [11, 12]) s.at(x, y, "q");                                     // its eyes, looking ahead, and its mouth
    s.at(7, 14, "q"); s.at(8, 14, "q"); if (f % 2) s.at(8, 15, "q");
    free(s, [[[1, 13, 2, 0][f], [4, 2, 6, 3][f]], [[12, 2, 11, 13][f], [3, 5, 1, 5][f]]], "g4");
  }); }

// ---- SPIRIT BANNER -- the phalanx's standard: a spear with a ghost cloth hanging from it, a round shield sewn on the cloth, and a
// helmet's crest under the point. The cloth waves.
{ const pal = { ...ramp("w", ["22304E", "3E5478", "6680A0", "9CB4C6", "E4F0F0"]), ...ramp("b", BRONZE), ...ramp("g", GHOST), ...ramp("s", STEEL), e: "FFFFFF", q: "142A50" };
  icon({ path: "Content/Items/Weapons/Summoner/SpiritBanner", W: 26, H: 26, frames: 4, ticks: 8 }, pal, { dark: "0A1226", glow: ["g4", "g5", "e"], bare: [] }, (s, f) => {
    const w = [0, 0.8, 0, -0.8][f], z = [0.6, 0, -0.6, 0][f];
    s.tube([[2.6, 23.4], [20, 6]], 1.05, "w");
    s.plate([[17.4, 7.6], [9.6, 15.4], [12.6 + z, 19.8 + w], [15.6 + w, 24.4], [17.4 + z, 20.4 + w], [21.6 + w, 21], [21.6 + z, 15.6 + w], [23.6 + w, 13.4]], "g",
      { face: ({ u, v }) => "g" + clamp(3 + (mod(u - v * 0.35 + f * 1.4, 5.6) < 1.7 ? 1 : 0) - (mod(u - v * 0.35 + f * 1.4, 5.6) > 4.2 ? 1 : 0), 1, 5) });
    s.ball(16.8 + z * 0.5, 14.8 + w * 0.6, 3.1, "b", { bulge: 0.7 }); s.ball(16.8 + z * 0.5, 14.8 + w * 0.6, 1.4, () => "e", { ink: 0 });
    s.stroke([[17.4, 7.6], [9.6, 15.4]], "b4");
    s.tube([[14.8, 2.2], [17.4, 3.4], [20.6, 6.2], [22.2, 9]], [[0, 0.6], [4, 1.6], [10, 0.7]], ({ t, tone }) => "g" + clamp(mod(t, 1.8) < 0.7 ? tone - 1 : tone, 1, 5));   // the crest, across the shaft
    s.blade({ path: [[19, 7], [25, 1]], wide: [[[0, 0.9], [3, 1.9], [8.4, 0]], [[0, 0.9], [3, 1.9], [8.4, 0]]], skin: ({ d }) => (d < 0 ? "s5" : "s3") });
    s.ball(2.8, 23.2, 1.7, "b");
  });
  body({ path: "Content/Projectiles/Summoner/SpiritSoldierMinion", W: 22, H: 26, frames: 4 }, pal, { dark: "0A1838", bare: ["e"] }, (s, f) => {
    const b = [0, 0.5, 1, 0.5][f], z = [0, 1, 0, -1][f];
    for (const [x, x1, l] of [[7, 4.6 + z, 24.6], [9.6, 8.6 - z, 25.4], [12, 12 + z, 24.2]]) s.tube([[x, 17], [(x + x1) / 2 - 0.6, 20.6], [x1, l]], [[0, 1.7], [5, 1.1], [9, 0.4]], "g", { ink: 3 });   // no legs: it trails off
    s.tube([[7.4, 10 + b], [5, 14 + b], [2.4 - z * 0.4, 19 + b]], [[0, 1.8], [5, 1.8], [10, 0.6]], "g", { ink: 3 });    // the cloak
    s.tube([[9.4, 10.6 + b], [9.6, 17.6 + b]], [[0, 3.4], [5, 2.9], [7, 2.6]], "s");                       // the cuirass
    s.tube([[10.4, 2.6 + b], [6.6, 2 + b], [3.2, 4.6 + b], [1.8, 9 + b + z * 0.5]], [[0, 1.3], [4, 1.9], [9, 1.2], [12, 0.5]], ({ t, d, tone }) => "g" + clamp(mod(t, 2) < 0.8 ? tone - 1 : tone + 1, 1, 5));   // the crest
    s.oval(10.4, 6.6 + b, 3.6, 3.9, "b"); s.plate([[11, 5.8 + b], [14.6, 5.8 + b], [14.4, 10.6 + b], [12.4, 10.6 + b]], "b", { face: 3 });   // the helmet, its cheek plate
    s.stroke([[11.4, 7.4 + b], [14.2, 7.4 + b]], "q"); s.dot(13.4, 7.4 + b, "e");
    s.ball(13, 15.6 + b, 5.6, ({ m, tone }) => (m > 0.8 ? "b" + tone : "g" + clamp(tone, 2, 5)), { bulge: 0.8 });             // the shield
    s.ball(13, 15.6 + b, 1.7, "b"); for (const a of [0.3, 2.4, 4.5]) s.stroke([[13 + Math.cos(a) * 2.2, 15.6 + b + Math.sin(a) * 2.2], [13 + Math.cos(a) * 4, 15.6 + b + Math.sin(a) * 4]], "g1");
  }); }

// ---- CONSTRUCT CORE -- a keystone with a face of runes, held over the staff by three bronze claws and heavy enough to need them;
// chips of it hang around. The runes breathe.
{ const pal = { ...ramp("w", ["241C2C", "40344C", "62546C", "8C7E90", "C4B8BE"]), ...ramp("b", BRONZE), ...ramp("s", STONE), r: "2A8CB4", R: "68DCF8", e: "E4FCFF", q: "1E2432" };
  const rune = (f) => ["r", "R", "e", "R"][f];
  icon({ path: "Content/Items/Weapons/Summoner/ConstructCore", W: 26, H: 26, frames: 4, ticks: 9 }, pal, { dark: "0E0C16", glow: ["r", "R", "e"], bare: [] }, (s, f) => {
    const b = [0, 0.4, 0.8, 0.4][f];
    s.tube([[2.6, 23.4], [11.6, 14.4]], 1.5, banded("w", "b", [[4, 0.8], [8, 0.8]])); s.ball(2.8, 23.2, 2, "b");
    s.tube([[11.6, 14.4], [8.4, 11.6], [8, 8]], [[0, 1.6], [7, 0.9]], "b"); s.tube([[11.6, 14.4], [14.6, 17.6], [18.4, 17.6]], [[0, 1.6], [7, 0.9]], "b");
    s.plate([[11, 3.6 - b], [18, 1.4 - b], [24.4, 5 - b], [24.6, 12 - b], [18.8, 15.4 - b], [11.4, 13.4 - b], [9.8, 8.6 - b]], "s", { bevel: 1.5, face: ({ u, v }) => "s" + (mod(u * 0.7 + v * 1.3, 7) < 1.1 ? 2 : u + v < 24 ? 4 : 3) });
    for (const x of [14, 19]) for (const y of [7, 8]) for (const d of [0, 1]) s.at(x + d, Math.round(y - b), rune(f));
    s.stroke([[14, 11.6 - b], [20.4, 11.6 - b]], rune((f + 1) % 4)); s.stroke([[17.2, 3.4 - b], [17.2, 5.4 - b]], rune((f + 1) % 4));
    s.stroke([[22, 4.8 - b], [21.4, 6.6 - b], [22.8, 8.6 - b]], "q");
    s.tube([[11, 15], [12.6, 12.6]], 1.2, "b");
    for (const [x, y, k] of [[5.6, 6.4, 0], [21.8, 19.4, 2]]) { const q = [0, 0.7, 1.2, 0.6][(f + k) % 4]; s.plate([[x - 1.6, y - q], [x + 0.4, y - 1.8 - q], [x + 1.8, y + 0.4 - q], [x, y + 1.6 - q]], "s", { face: 4 }); }
  });
  body({ path: "Content/Projectiles/Summoner/ArcaneConstructMinion", W: 24, H: 25, frames: 4 }, pal, { dark: "10131E", bare: ["R", "e"] }, (s, f) => {
    const q = [0, 1, 1, 0][f];
    s.plate([[6, 20.6], [18, 20.6], [19.4, 23.4], [16, 24.6], [8, 24.6], [4.6, 23.4]], "s", { face: 2 });     // the foot it lands on
    s.plate([[4, 5.4], [20, 5.4], [22.4, 8.4], [22, 18.6], [19.6, 21.2], [4.4, 21.2], [2, 18.6], [1.6, 8.4]], "s", { bevel: 1.7, face: ({ u, v }) => "s" + (mod(v + (u > 12 ? 2.6 : 0), 5.4) < 0.9 && u > 4 && u < 20 ? 2 : v < 12 ? 4 : 3) });
    s.plate([[5.4, 2.4 - q * 0.6], [9, 0.6 - q * 0.6], [15, 0.6 - q * 0.6], [18.6, 2.4 - q * 0.6], [20, 5.6 - q * 0.6], [4, 5.6 - q * 0.6]], "s", { face: 4 });   // the cap
    s.plate([[4.6, 8.6], [19.4, 8.6], [18, 11], [13.2, 11.4], [12, 12.8], [10.8, 11.4], [6, 11]], "s", { face: 2, bevel: 0.7 });          // the brow
    for (const x of [6, 15]) for (let i = 0; i < 3; i++) { s.at(x + i, 12, rune(f)); s.at(x + i, 13, i === 1 ? "e" : rune(f)); }
    s.stroke([[7, 17.5], [17, 17.5]], rune((f + 2) % 4)); for (const x of [8.5, 11.5, 14.5]) s.dot(x, 18.5, rune((f + 1) % 4));
    s.dot(12, 3.4 - q * 0.6, rune(f)); s.dot(11, 2.4 - q * 0.6, rune(f)); s.dot(13, 2.4 - q * 0.6, rune(f));
    s.stroke([[18.4, 14.4], [20, 16], [19.4, 18.4]], "q"); s.stroke([[3.6, 15.4], [5, 17]], "q");
  }); }

// ---- FUSION MATRIX -- two stone arms grow out of the staff and close on a live coal, fists touching over it. The coal beats, and
// lights the cracks of the arms.
{ const pal = { ...ramp("k", ROCK), ...ramp("b", BRONZE), m: "A02C1C", M: "F0642C", y: "FFBC48", e: "FFF4B8", q: "24141C" };
  const crack = (f, lit) => ({ t, d, tone }) => (mod(t * 1.1 + Math.sin(t * 2.1) * 1.2 + d * 0.5, 4.6) < 0.75 ? (lit ? ["m", "M", "y", "M"][f] : "k1") : "k" + tone);
  const coal = (s, x, y, r, f) => s.ball(x, y, r, ({ m }) => { const q = m - [0, 0.1, 0.22, 0.1][f]; return q < 0.36 ? "e" : q < 0.62 ? "y" : q < 0.86 ? "M" : "m"; });
  icon({ path: "Content/Items/Weapons/Summoner/FusionMatrix", W: 26, H: 26, frames: 4, ticks: 6 }, pal, { dark: "160A12", glow: ["m", "M", "y", "e"], bare: ["e", "y"] }, (s, f) => {
    s.tube([[2.6, 23.4], [10.6, 15.4]], 1.6, banded("k", "b", [[3.6, 0.9], [7.4, 0.9]])); s.ball(2.8, 23.2, 2, "b");
    coal(s, 16.6, 9.4, 4.6, f);
    s.tube([[11, 15], [7.4, 10.4], [9.4, 4.6], [14, 2.6]], [[0, 2.2], [7, 2.1], [15, 1.6]], crack(f, true)); s.ball(15.6, 3, 2.5, "k"); s.stroke([[15, 1.8], [15.2, 4.4]], "k1"); s.stroke([[17, 2], [17, 4.4]], "k1");
    s.tube([[11, 15], [15.6, 18.6], [21.4, 16.6], [23.4, 12]], [[0, 2.2], [7, 2.1], [15, 1.6]], crack(f, true)); s.ball(23, 10.4, 2.5, "k"); s.stroke([[21.8, 10], [24.4, 10]], "k1"); s.stroke([[21.6, 11.8], [24, 11.8]], "k1");
    s.ball(10.8, 15.2, 2.6, "b");
    free(s, [[[17, 19, 20, 18][f], [3, 1, 4, 5][f]], [[24, 22, 20, 24][f], [6, 3, 6, 4][f]]], "y");
  });
  body({ path: "Content/Projectiles/Summoner/FusionGolemMinion", W: 26, H: 26, frames: 4 }, pal, { dark: "1A0C14", bare: ["e", "y"] }, (s, f) => {
    const b = [0, 0.4, 0.8, 0.4][f];
    for (const x of [8.4, 17.4]) { s.tube([[x, 17], [x + (x < 13 ? -0.6 : 0.6), 24]], [[0, 2.8], [6, 2.6]], "k"); s.plate([[x - 3.6, 22.6], [x + 3.4, 22.6], [x + 4, 25.4], [x - 4, 25.4]], "k", { face: 3 }); }
    s.oval(13, 13.4 + b, 9.4, 8.4, ({ u, v, tone }) => (Math.abs(mod(u * 1.15 + Math.sin(v * 1.1) * 1.4, 6.4) - 1) < 0.5 && v > 9 ? ["m", "M", "M", "m"][f] : "k" + tone));   // a boulder with fire in its cracks
    s.ball(4.6, 9.4 + b, 3.9, "k"); s.ball(21.4, 9.4 + b, 3.9, "k");                                        // the shoulders its arms grow from
    s.oval(14, 6.2 + b, 4.4, 3.8, "k"); s.plate([[10, 5.4 + b], [18.6, 5.4 + b], [18, 7 + b], [10.6, 7 + b]], "k", { face: 2, bevel: 0.6 });
    for (const x of [12, 16]) { s.at(x, Math.round(7 + b), "y"); s.at(x + 1, Math.round(7 + b), "e"); }
    coal(s, 13.4, 14.8 + b, 4, f);
    for (const x of [10.8, 13.4, 16]) s.stroke([[x, 11.4 + b], [x + (x - 13.4) * 0.3, 14.8 + b], [x, 18.4 + b]], "k1");               // ribs over the coal
    s.stroke([[9.8, 14.8 + b], [17.2, 14.8 + b]], "k2");
    free(s, [[[9, 6, 19, 22][f], [2, 4, 3, 1][f]], [[20, 23, 7, 5][f], [1, 3, 1, 3][f]]], "y");
  }); }

// ---- SENTINEL BEACON -- a pylon of blue crystal with an eye in it, between two horns of steel; sparks jump from horn to horn, and
// the eye looks about.
{ const pal = { ...ramp("s", STEEL), ...ramp("b", GOLD), ...ramp("c", ["1E2C78", "3454B4", "5A90E8", "9CCCFF", "F0FAFF"]), v: "9678F6", V: "D8CCFF", e: "FFFFFF", q: "0E143C" };
  const eye = (s, x, y, r, f) => { const l = [-0.5, 0.4, 0.8, 0.2][f]; s.oval(x, y, r * 1.5, r, () => "e"); s.ball(x + l, y, r * 0.8, () => "v", { ink: 0 }); s.dot(x + l, y, "q"); s.dot(x + l, y + 1, "q"); };
  icon({ path: "Content/Items/Weapons/Summoner/SentinelBeacon", W: 26, H: 26, frames: 4, ticks: 5 }, pal, { dark: "0A0E26", glow: ["c4", "c5", "v", "V", "e"], bare: ["V", "e"] }, (s, f) => {
    s.tube([[2.6, 23.4], [12.6, 13.4]], 1.2, banded("s", "b", [[5, 0.8], [6.8, 0.5], [10, 0.8]])); s.ball(2.8, 23.2, 1.8, "b");
    s.plate([[12, 14], [13, 7.4], [18.4, 3], [24.4, 1.6], [23, 7.6], [18.6, 13]], "c", { bevel: 1.2, face: ({ u, v }) => (u + v > 24.6 ? "c2" : "c4") });
    s.stroke([[13, 13], [23, 3]], "c5");
    eye(s, 17.8, 8.2, 2.3, f);
    s.tube([[11.8, 14.2], [8, 11.6], [9, 6.6]], [[0, 1.5], [8, 0.6]], "s"); s.tube([[11.8, 14.2], [14.4, 18], [19.4, 17]], [[0, 1.5], [8, 0.6]], "s"); s.ball(9, 5.6, 1.5, "b"); s.ball(20.4, 16.8, 1.5, "b");
    s.ball(11.8, 14.2, 2, "b");
    const Z = [[[9.5, 5.5], [11.5, 3], [14, 3.5], [16, 1]], [[21, 16.5], [23.5, 14], [22.5, 11.5], [25, 9.5]], [[9.5, 5.5], [12, 4.5], [13.5, 1.5], [17, 1.5]], [[21, 16.5], [22, 13.5], [24.5, 13], [24, 9.5]]][f];
    s.stroke(Z, (j) => (j % 3 ? "V" : "e"), { free: true });
  });
  body({ path: "Content/Projectiles/Summoner/ArcSentinelMinion", W: 22, H: 26, frames: 4 }, pal, { dark: "0A1034", bare: ["V", "e"] }, (s, f) => {
    const a = (f / 4) * Math.PI, orb = (o) => [11 + Math.cos(a + o) * 9.4, 13 + Math.sin(a + o) * 3];
    const back = [0, Math.PI].map(orb);
    for (const [x, y] of back) if (y < 13) s.ball(x, y, 1.6, "b");
    s.plate([[11, 0.8], [16.4, 8], [17.4, 13], [11, 25.2], [4.6, 13], [5.6, 8]], "c", { bevel: 1.3, face: ({ u, v }) => "c" + (u < 11 ? (v < 13 ? 4 : 3) : v < 13 ? 3 : 2) });
    s.stroke([[11, 2], [11, 8]], "c5"); s.stroke([[11, 17], [11, 24]], "c4"); s.stroke([[5.6, 13], [9, 7]], "c5");
    s.tube([[2.4, 13.6], [6, 15.8], [11, 16.6], [16, 15.8], [19.6, 13.6]], 0.75, "b");                      // the ring, before it
    eye(s, 11.4, 11.6, 3, f);
    for (const [x, y] of back) if (y >= 13) { s.ball(x, y + 0.4, 1.8, "b"); s.dot(x, y, "e"); }
    s.stroke([[[11, 1], [8.5, 0.5]], [[11, 1], [13.5, 2.5]], [[11, 1], [12.5, 0.5]], [[11, 1], [8.5, 3]]][f], "V", { free: true });
  }); }

// ---- PHANTOM RELIQUARY -- the ghost of a war horse, head and neck, bridled in gold, on the butt of a broken lance; its mane is a
// cold fire that streams back.
{ const pal = { ...ramp("w", ["22304E", "3E5478", "6680A0", "9CB4C6", "E4F0F0"]), ...ramp("b", GOLD), ...ramp("g", RIDE), ...ramp("s", STEEL), e: "FFFFFF", q: "0E2244" };
  icon({ path: "Content/Items/Weapons/Summoner/PhantomReliquary", W: 26, H: 26, frames: 4, ticks: 7 }, pal, { dark: "081430", glow: ["g4", "g5", "e"], bare: ["g5"] }, (s, f) => {
    const z = [0, 1, 0, -1][f];
    s.tube([[2.6, 23.4], [9.6, 16.4]], 1.3, wrapped("w", 3)); s.ball(2.8, 23.2, 1.9, "b");
    for (const [x, y, x1, y1, k] of [[13, 5, 6.6, 1.6 + z, 1], [11, 7.6, 4, 5.4 - z, 0], [9.6, 10.6, 2.6, 10 + z, 1], [9, 13.4, 3.6, 14.6 - z, 0]]) s.tube([[x, y], [(x + x1) / 2, (y + y1) / 2 - 1], [x1, y1]], [[0, 1.9], [4, 1.3], [8, 0.4]], ({ tone }) => "g" + clamp(tone + k, 2, 5), { ink: 2 });   // the mane
    s.tube([[10.4, 16.6], [11.6, 11], [14.6, 6.4]], [[0, 3.8], [6, 3.4], [11, 2.8]], "g");
    s.tube([[14.8, 6.6], [18.6, 9], [22.4, 13]], [[0, 3], [4, 2.5], [9.4, 1.9]], "g");
    s.plate([[13, 5], [12.8, 0.8], [15.6, 3.6]], "g", { face: 4 }); s.plate([[15.6, 4.6], [17, 0.8], [18, 4.8]], "g", { face: 3 });
    s.dot(17.6, 7.4, "e"); s.dot(18.6, 7.4, "e"); s.dot(18.6, 8.4, "q"); s.dot(22.8, 12.4, "q"); s.stroke([[20.4, 14.4], [22.6, 14.6]], "q");
    s.stroke([[20.6, 9.2], [18, 13]], "b4"); s.stroke([[14, 4.6], [17.2, 12.2]], "b4"); s.stroke([[18, 13], [13.6, 14.4], [11, 18]], "b3"); s.ball(18, 12.6, 1.3, "b");
    s.tube([[7.8, 15.4], [11, 18.8], [14.4, 19.4]], [[0, 1.3], [4, 1.7], [8, 1.2]], "b");
  });
  // the horse gallops through four beats: gathered, reaching, stretched, landing
  const LEGS = [[[[24, 20], [27, 24.6]], [[21, 21], [19.4, 25]], [[10, 21], [13, 25]], [[8, 20.6], [6, 24.6]]], [[[26, 19], [31, 21.6]], [[24, 20.6], [27.4, 25]], [[8, 21], [6.4, 25.4]], [[6.4, 19.6], [2.6, 23]]],
    [[[26.4, 18], [32, 17.8]], [[25, 19.6], [30, 21.4]], [[6.4, 19.4], [1.6, 21.6]], [[6, 18.4], [1, 18.6]]], [[[25, 20.4], [28, 25.4]], [[22, 21.4], [23.4, 25.4]], [[9.4, 20], [9, 24.6]], [[7.4, 20.4], [4, 23.4]]]];
  body({ path: "Content/Projectiles/Summoner/PhantomLancerMinion", W: 36, H: 28, frames: 4 }, pal, { dark: "081430", bare: ["g5", "e"] }, (s, f) => {
    const b = [0.6, 0, -0.4, 0.4][f], z = [0, 1, 0, -1][f], y = 2 + b;
    const leg = (k, from, m) => s.tube([from, LEGS[f][k][0].map((v, i) => v + (i ? 0.6 : 0)), LEGS[f][k][1].map((v, i) => v + (i ? 0.6 : 0))], [[0, 2.1], [4, 1.2], [9, 0.8]], m, { ink: 3 });
    const far = ({ tone }) => "g" + clamp(tone - 1, 1, 3);
    leg(1, [23, 15 + y], far); leg(3, [10, 15 + y], far);
    s.tube([[8, 12.4 + y], [4, 11 + y + z], [0.8, 14 + y - z]], [[0, 2], [4, 1.7], [8, 0.4]], ({ tone }) => "g" + clamp(tone + 1, 2, 5), { ink: 2 });   // the tail
    s.tube([[9.6, 13 + y], [16, 13.8 + y], [23.4, 13 + y]], [[0, 3.9], [7, 3.4], [14, 3.9]], "g");              // its barrel
    leg(0, [24, 15 + y], "g"); leg(2, [9.4, 15 + y], "g");
    s.tube([[23.6, 12 + y], [26, 7.4 + y], [28, 4.8 + y]], [[0, 3.4], [5, 2.6], [8, 2]], "g");
    for (const [x, v, k] of [[26, 3.4, 1], [24.2, 5.8, 0], [22.6, 8.4, 1]]) s.tube([[x, v + y], [x - 2.6, v - 0.8 + y + z * 0.4], [x - 5, v + 0.4 + y - z * 0.6]], [[0, 1.5], [5, 0.4]], ({ tone }) => "g" + clamp(tone + k, 2, 5), { ink: 1 });
    s.tube([[28, 4.8 + y], [31, 6.6 + y], [34, 9.4 + y]], [[0, 2.2], [3, 1.9], [8, 1.3]], "g"); s.plate([[26.6, 3.2 + y], [27, 0.6 + y], [28.8, 2.8 + y]], "g", { face: 4 });
    s.plate([[28.4, 3 + y], [33, 5.8 + y], [32.4, 7.4 + y], [28.8, 5.6 + y]], "s", { face: 4, bevel: 0.6 }); s.dot(30.4, 5.8 + y, "e");       // its chamfron
    s.plate([[8.4, 10 + y], [18.6, 10 + y], [19.6, 15.6 + y], [14, 17.6 + y], [7.6, 16 + y]], "b", { bevel: 1, face: () => "g2" });              // the caparison
    s.tube([[15, 10.6 + y], [17.6, 14.4 + y], [17, 18.4 + y]], [[0, 1.8], [8, 1.2]], "s");                       // the rider: leg, body, helm, arm
    s.tube([[14.4, 9.6 + y], [15.2, 5 + y]], [[0, 2.5], [5, 2.9]], "s"); s.ball(13.2, 4.8 + y, 1.9, "s");
    s.tube([[13.8, -0.2 + y], [10.4, -0.6 + y + z * 0.3], [7, 1.6 + y - z * 0.5]], [[0, 1.2], [4, 1.1], [8, 0.4]], ({ tone }) => "g" + clamp(tone + 1, 3, 5), { ink: 0 });
    s.oval(15.8, 1.4 + y, 2.7, 2.8, "s"); s.stroke([[16.4, 1.6 + y], [18.4, 1.6 + y]], "q"); s.dot(17.4, 1.6 + y, "e");
    s.tube([[16.6, 5.4 + y], [20.6, 8.4 + y]], [[0, 1.4], [5, 1.1]], "s"); s.ball(20.8, 8.6 + y, 1.4, "b");
  }); }

// ---- SINGULARITY CORE -- a black sun on a staff: its rays are thorns that stretch and draw back by turns, and it has two eyes.
{ const pal = { ...ramp("k", VOID), ...ramp("n", ["2A2034", "483A58", "74628A", "AC9CBC", "E8DCEC"]), v: "9A38E8", V: "D890FF", e: "FCECFF", x: "05020C" };
  icon({ path: "Content/Items/Weapons/Summoner/SingularityCore", W: 26, H: 26, frames: 4, ticks: 6 }, pal, { dark: "06030E", glow: ["v", "V", "e"], bare: ["v", "V", "e"] }, (s, f) => {
    s.tube([[2.6, 23.4], [12, 14]], [[0, 1.3], [12, 1.6]], banded("k", "n", [[3.4, 0.8], [7, 0.8]])); s.ball(2.8, 23.2, 2, "n");
    const cx = 16.4, cy = 9.6, long = [[4, 3], [3.4, 3.6], [3, 4], [3.4, 3.6]][f];
    for (let i = 0; i < 8; i++) {                                                                     // its rays: thorns, long and short by turns
      const a = (i / 8) * TAU + 0.12, c = Math.cos(a), d = Math.sin(a), l = 4.4 + long[i % 2] + (i % 2 ? 0 : 1.2);
      s.tube([[cx + c * 3.6, cy + d * 3.6], [cx + c * (l - 1.6) - d * 0.7, cy + d * (l - 1.6) + c * 0.7], [cx + c * l + d * 0.5, cy + d * l - c * 0.5]], [[0, 1.7], [l - 5, 0.9], [l - 3.4, 0.35]], ({ t, tone }) => (t > l - 5.4 ? "n" : "k") + tone, { ink: 2 });
    }
    s.ball(cx, cy, 5.4, ({ du, dv, m }) => { if (m < 0.8) return "x"; const q = mod(Math.atan2(dv, du) * 2 - (f * TAU) / 4, TAU); return q < 0.8 ? "e" : q < 2.2 ? "V" : "v"; }, { ink: 0 });
    for (const x of [14, 18]) { if (f !== 3) s.at(x, 8, "e"); s.at(x, 9, f === 3 ? "V" : "e"); s.at(x + (x < 16 ? 1 : -1), 9, "V"); }
    s.ball(11, 15, 2, "n");
  });
  body({ path: "Content/Projectiles/Summoner/SingularityWraithMinion", W: 28, H: 29, frames: 4 }, pal, { dark: "05020C", bare: ["v", "V", "e"] }, (s, f) => {
    const z = [0, 1, 0, -1][f], b = [0, 0.4, 0.8, 0.4][f];
    for (const [x, x1, l, k] of [[8, 3.6 + z, 27.6, 1], [11, 8.6 - z, 28.6, 0], [14.4, 14 + z, 27.4, 1], [17.4, 18.6 - z, 28.4, 0], [9.6, 6.6 + z, 24.8, 1]]) s.tube([[x, 16], [(x + x1) / 2 + 0.6, 21.6], [x1, l]], [[0, 2.6], [6, 1.7], [12, 0.4]], ({ tone }) => "k" + clamp(tone + k, 1, 5), { ink: 2 });
    const claw = (hx, hy, w, o) => { for (const [dx, dy] of o) s.tube([[hx, hy], [hx + dx * 0.6 * w, hy + dy * 0.5], [hx + dx * w, hy + dy]], [[0, 0.95], [5, 0.4]], "n", { ink: 3 }); };
    s.tube([[8.6, 12 + b], [4, 10.6 + b], [3.2, 6 + b - z * 0.5]], [[0, 2.7], [5, 1.8], [10, 1.2]], "k"); claw(3.4, 5.4 + b - z * 0.5, 1, [[-2, -3.4], [0.6, -4.4], [2.8, -3]]);        // one arm raised
    s.tube([[13, 9.6 + b], [12.8, 18.6 + b]], [[0, 5.2], [5, 5], [9, 4.4]], ({ u, v, tone }) => "k" + clamp(mod(u * 1.2 + v * 0.3, 4) < 0.9 ? tone - 1 : tone, 1, 5));
    s.ball(12.8, 15.4 + b, 3.4, ({ du, dv, m }) => { const a = mod(Math.atan2(dv, du) + m * 3.4 - f * TAU / 4, TAU / 2); return m < 0.34 ? "x" : a < 0.8 ? "V" : a < 1.6 ? "v" : "k1"; }, { ink: 0 });   // the hole in its chest
    s.tube([[17, 11.4 + b], [21, 13.6 + b], [23.6, 12 + b]], [[0, 2.8], [5, 1.9], [8, 1.3]], "k"); claw(23.8, 11.8 + b, 1, [[2.8, -3.2], [3.8, -0.4], [3, 2.6]]);                     // the other reaching
    s.tube([[7.8, 13 + b], [8.4, 6.6 + b], [13.4, 2 + b], [19.4, 3.6 + b]], [[0, 1.6], [6, 2.6], [12, 2.4], [18, 0.6]], "k");                                                             // the hood
    s.oval(14.4, 7 + b, 5, 5, "k"); s.oval(16, 7.8 + b, 3.4, 3.7, () => "x", { ink: 0 });
    for (const [x, y] of [[15, 7], [18, 7]]) { s.dot(x + 0.5, y + b + 0.5, f === 3 ? "V" : "e"); s.dot(x + 0.5, y + b + 1.5, "V"); }
    free(s, [[[24, 1, 22, 2][f], [21, 16, 24, 20][f]], [[21, 25, 3, 24][f], [25, 19, 23, 16][f]]], "v");
  }); }

module.exports = { name: "LegionStandards", sprites };
