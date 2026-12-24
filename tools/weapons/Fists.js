// The Fighter's fists (D-069, 2026-12-17): thirteen gauntlets, each in profile punching right, cuff on
// the left, knuckles first -- one shared build (the cuff, the back of the hand, the curled fingers, the
// thumb folded under them) and each fist's own material, details and life, the animation it already
// had (D-060): the wrap's loose end, the duster's glint, a coin flipping over the knuckles, spores, a
// maw and its blood, lava, ice, a boxer's wing, a halo, a crescent, venom, motes of light falling in,
// the four fragments waking. What glows is its own sheet. Light from the top-left.
"use strict";
const K = require("../weapon-kit.js");

// The gauntlet: L long (the canvas may be wider, for what sticks out). A cuff flaring back like a cone
// to the forearm, a narrow wrist, the back of the hand rising to the knuckles, the knuckles' bumps
// down its front (one per curled finger), the thumb folded under them.
function gauntlet(L, H, o = {}) {
  // (a pixel clear of the canvas's edges all round: the outline goes outside the shape)
  const cw = o.cuff ?? 6, top = o.top ?? 3, bot = H - 3, fx = L - (o.fingers ?? 6), R = o.round ?? 3, flare = o.flare ?? 2;
  const inCuff = (x, y) => x >= 1 && x < cw && y >= top + 1 - flare * (1 - x / cw) && y <= bot + 1 + (flare / 2) * (1 - x / cw);
  const inWrist = (x, y) => x >= cw && x < cw + 1.5 && y >= top + 1.5 && y <= bot + 1;
  const handTop = (x) => top + 1.6 - 1.6 * Math.sin(Math.min(1, (x - cw - 1) / Math.max(1, fx - cw - 1)) * Math.PI / 2);
  const inHand = (x, y) => {
    if (x < cw + 1 || x > L || y < handTop(x) || y > bot + 1.5) return false;
    const cx = L - R;
    if (x > cx && y < top + R && Math.hypot(x - cx, y - (top + R)) > R) return false;
    if (x > cx && y > bot + 1.5 - R && Math.hypot(x - cx, y - (bot + 1.5 - R)) > R) return false;
    if (x > L - 1 && K.mod(Math.floor(y) - top, 2) === 0) return false;                     // the knuckles' bumps
    return true;
  };
  return { cw, top, bot, fx, L, inside: (x, y) => inCuff(x, y) || inWrist(x, y) || inHand(x, y) };
}
const tone = (m, d, s, y, mid) => m + (d === 1 ? (s < 0 ? "4" : s > 0 ? "1" : "3") : d === 2 ? (s < 0 ? "3" : "2") : y < mid ? "3" : "2");

// Draw the gauntlet in materials c (cuff) and h (hand), then the fingers' folds and the thumb.
function body(W, H, G, mats, skin) {
  const g = K.grid(W, H), mid = (G.top + G.bot) / 2;
  K.fill(g, G.inside, (x, y, d, s) => {
    const m = x < G.cw ? mats.c : mats.h;
    const own = skin ? skin(x, y, d, s, m) : "";
    if (own) return own;
    if (x === G.cw - 1 && d > 1) return mats.c + "4";                                      // the cuff's lip
    if (x >= G.fx && d > 1) {
      if (x === G.fx) return mats.h + "1";                                                  // where the fingers fold
      if (K.mod(y - G.top, 2) === 1 && y > G.top + 1 && y < G.bot && x > G.fx + 1 && x < G.L - 1) return mats.h + "1";   // between the fingers
    }
    return tone(m, d, s, y, mid);
  });
  for (let x = G.fx - 3; x <= G.fx; x++) { K.put(g, x, G.bot - 1, mats.h + "4"); K.put(g, x, G.bot, mats.h + "3"); }   // the thumb
  K.put(g, G.fx + 1, G.bot - 1, mats.h + "3"); K.put(g, G.fx + 1, G.bot, mats.h + "1");
  return g;
}// The first drawn row of column x (-1: none): what sits on the back of the hand stands on it.
const topOf = (g, x) => { for (let y = 0; y < g.h; y++) if (K.get(g, x, y)) return y; return -1; };
const P4 = (k, a, b, c, d) => ({ [k]: c, [k + "1"]: a, [k + "2"]: b, [k + "3"]: c, [k + "4"]: d });

const sprites = [];

// PADDED FISTS -- the starter's: padded cloth wound round and round; the wrap's loose end flutters behind (FLURRY).
{ const W = 17, H = 13, G = gauntlet(17, H, { top: 3 });
  const pal = { ...P4("c", "8A7A5A", "B0A07C", "D0C2A0", "F0E6CC"), ...P4("h", "9A8A6A", "C4B490", "E0D4B4", "FFF8E6"), W: "FFFFFF" };
  const TAIL = [[[3, 1], [2, 1], [1, 0], [0, 0]], [[3, 1], [2, 0], [1, 0], [0, 1]], [[3, 1], [2, 1], [1, 1], [0, 2]], [[3, 1], [2, 2], [1, 1], [0, 1]]];
  sprites.push({ path: "Content/Items/Weapons/Fighter/PaddedFists", W, H, frames: 4, ticks: 9, palette: pal, dark: "2A2218", glow: "W", draw: (f) => {
    const g = body(W, H, G, { c: "c", h: "h" }, (x, y, d, s, m) => (d > 1 && x < G.fx && K.mod(x + y, 4) === 0 ? m + "2" : ""));   // the wraps
    TAIL[f].forEach(([x, y], i) => K.put(g, x, y, i % 2 ? "c2" : "c3"));
    K.put(g, W - 2, G.top + 2 + f * 2 > G.bot ? G.top + 2 : G.top + 2 + f * 2, "W");
    return g; } }); }

// IRON KNUCKLES -- iron plates on leather, a brass knuckle-duster; a glint runs down the duster (THROUGH).
{ const W = 18, H = 13, G = gauntlet(17, H, { top: 3 });
  const pal = { ...P4("c", "3A2618", "5A3C26", "7A5434", "A07448"), ...P4("h", "50545E", "7C8290", "A4AAB6", "DCE0E8"), ...P4("b", "6A4E18", "A07C30", "D0A850", "F4D88A"), W: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Fighter/IronKnuckles", W, H, frames: 4, ticks: 7, palette: pal, dark: "141418", glow: "W", draw: (f) => {
    const g = body(W, H, G, { c: "c", h: "h" }, (x, y, d, s, m) => (m === "h" && d > 1 && y === G.top + 3 && x < G.fx ? "h1" : ""));
    K.put(g, G.cw + 1, G.top + 1, "h4"); K.put(g, G.cw + 1, G.top + 4, "h4");                // rivets
    for (let y = G.top + 1; y <= G.bot; y++) K.put(g, G.L - 2, y, K.mod(y - G.top, 2) ? "b4" : "b2");   // the duster's ring
    for (let y = G.top + 1; y < G.bot; y += 2) { K.put(g, G.L - 1, y, "b3"); K.put(g, G.L, y, "b4"); }    // its studs
    K.put(g, G.L, G.top + 1 + f * 2 >= G.bot ? G.top + 1 : G.top + 1 + f * 2, "W");
    return g; } }); }

// PROSPECTOR'S GAUNTLETS -- a miner's leather glove with gold-capped knuckles; a coin flips over them (GOLD FEVER).
{ const W = 17, H = 14, G = gauntlet(17, H, { top: 4 });
  const pal = { ...P4("c", "4A2E18", "6E4626", "8A6038", "B08458"), ...P4("h", "6A4A28", "8A6838", "B08850", "D8B07A"), ...P4("y", "7A5418", "B08A28", "E0B840", "FFE48A"), G: "FFE070" };
  const COIN = [[-1, 0, 1], [0], [-1, 0, 1], [0]];
  sprites.push({ path: "Content/Items/Weapons/Fighter/ProspectorsGauntlets", W, H, frames: 4, ticks: 8, palette: pal, dark: "1E1208", glow: "G", draw: (f) => {
    const g = body(W, H, G, { c: "c", h: "h" }, (x, y, d, s) => (x >= G.fx + 1 && (y === G.top + 1 || x >= G.L - 2) && d <= 2 ? (s < 0 ? "y4" : "y2") : ""));
    for (let y = G.top + 1; y < G.bot; y += 2) K.put(g, 2, y, "c4");                         // the cuff's stitches
    for (const dx of COIN[f]) { K.put(g, W - 5 + dx, 1, f % 2 ? "y2" : f === 2 ? "y3" : "G"); K.put(g, W - 5 + dx, 2, f === 0 ? "y3" : "y2"); }
    return g; } }); }

// THORNFIST GAUNTLETS -- living wood bound in vine, thorns on the knuckles; spores drift off them (BRAMBLE).
{ const W = 18, H = 14, G = gauntlet(16, H, { top: 3 });
  const pal = { ...P4("c", "2E4A1C", "46682A", "5E8A36", "88B44E"), ...P4("h", "4A3A1E", "6A5430", "8A7040", "B09460"), t: "E8DCB8", S: "D8FF80" };
  const SPORES = [[[16, 2], [13, 1]], [[16, 1], [14, 0]], [[17, 0], [12, 1]], [[15, 0], [13, 2]]];
  sprites.push({ path: "Content/Items/Weapons/Fighter/ThornfistGauntlets", W, H, frames: 4, ticks: 8, palette: pal, dark: "141008", glow: "S", draw: (f) => {
    const g = body(W, H, G, { c: "c", h: "h" }, (x, y, d, s) => (d > 1 && x >= G.cw && x < G.fx && K.mod(x - y, 5) === 0 ? "c3" : ""));   // the vine round the hand
    for (const y of [G.top + 1, G.top + 5, G.top + 9]) { K.put(g, G.L, y, "t"); K.put(g, G.L + 1, y - 1, "t"); }   // thorns on the knuckles
    for (const x of [8, 11]) { const y = topOf(g, x); K.put(g, x, y - 1, "t"); K.put(g, x - 1, y - 2, "t"); }   // and down the back
    for (const [x, y] of SPORES[f]) K.put(g, x, y, "S");
    return g; } }); }

// BLOODFEAST GAUNTLETS -- a gauntlet of crimson flesh on a bone cuff, talons of bone off its knuckles; its vein pulses and blood drips off a talon (FEAST).
{ const W = 19, H = 15, G = gauntlet(17, H - 1, { top: 3 });
  const pal = { ...P4("c", "D0C0A0", "E0D4B8", "F0E8D4", "FFFFF4"), ...P4("h", "4A0E16", "6E1622", "8A1E2A", "B8404C"), t: "FFF4E0", V: "FF3048", B: "D01828" };
  const VEIN = [[7, 5], [8, 6], [9, 6], [10, 7]];
  sprites.push({ path: "Content/Items/Weapons/Fighter/BloodfeastGauntlets", W, H, frames: 4, ticks: 8, palette: pal, dark: "1A0408", glow: "VB", draw: (f) => {
    const g = body(W, H, G, { c: "c", h: "h" });
    for (const y of [G.top + 1, G.top + 3, G.top + 5]) { K.put(g, G.L, y, "c4"); K.put(g, G.L + 1, y + 1, "c3"); }   // talons
    for (const [x, y] of VEIN) K.put(g, x, y, f % 2 === 0 ? "V" : "h4");
    K.put(g, G.L - 2, G.bot + 1 + (f > 0 ? 1 : 0), f < 3 ? "B" : "");                          // the drop
    return g; } });
  sprites[sprites.length - 1].ol = { c: "h1", c1: "h1", c2: "h1", c3: "h1", c4: "h1" }; }   // the bone outlined in the flesh's dark

// MOLTEN KNUCKLES -- hellstone plates split by lava on an obsidian cuff; the lava pulses, flame licks off the knuckles (HEAT).
{ const W = 17, H = 14, G = gauntlet(17, H, { top: 4 });
  const pal = { ...P4("c", "1A1222", "2A1E34", "3A2A46", "7A64A0"), ...P4("h", "2E1210", "642C26", "8A4038", "F0AC8C"), L: "FF7A20", M: "FFD060" };
  const CRACK = [[7, 6], [8, 7], [9, 7], [10, 8], [11, 8], [9, 9], [8, 10]];
  sprites.push({ path: "Content/Items/Weapons/Fighter/MoltenKnuckles", W, H, frames: 4, ticks: 6, palette: pal, dark: "140808", glow: "LM", draw: (f) => {
    const g = body(W, H, G, { c: "c", h: "h" });
    for (const [x, y] of CRACK) K.put(g, x, y, f % 2 ? "M" : "L");
    for (let y = G.top + 2; y <= G.bot - 1; y++) K.put(g, G.L - 1, y, (y + f) % 3 === 0 ? "M" : "L");   // the knuckles glow
    const fl = [[0, 1, 2], [1, 2, 3], [0, 2, 3], [1, 2]][f];
    fl.forEach((h, i) => { for (let k = 1; k <= h; k++) K.put(g, G.L - 4 + i * 2, G.top + 1 - k, k === h ? "M" : "L"); });   // flame licks off the knuckles
    return g; } }); }

// MYTHRIL BRAWLERS -- mythril plates with three ice shards over the knuckles; the middle shard grows (ICICLES).
{ const W = 19, H = 14, G = gauntlet(16, H, { top: 3 });
  const pal = { ...P4("c", "16302C", "284E48", "3A6A62", "5A928A"), ...P4("h", "123A2A", "3A8A64", "5AB88A", "B4F4D4"), I: "B8F4FF", J: "FFFFFF" };
  sprites.push({ path: "Content/Items/Weapons/Fighter/MythrilBrawlers", W, H, frames: 4, ticks: 8, palette: pal, dark: "0A1E16", glow: "IJ", draw: (f) => {
    const g = body(W, H, G, { c: "c", h: "h" }, (x, y, d, s) => (d > 1 && x > G.cw && x < G.fx && y === G.top + 2 ? "h4" : ""));
    for (const [y, n] of [[G.top + 1, 3], [G.top + 5, 2 + Math.min(f, 2)], [G.bot - 1, 2]]) for (let i = 0; i < n; i++) K.put(g, G.L + i, y - Math.floor(i / 2), i === n - 1 ? "J" : "I");   // the shards
    return g; } }); }

// TRAINING GAUNTLET -- the Fighter's own: a red boxing glove laced at a white cuff, a gold star on its back, and the little wing on the cuff beats (FOOTWORK).
{ const W = 18, H = 15, G = gauntlet(18, H, { top: 2, round: 5, fingers: 6, flare: 0 });
  const pal = { ...P4("c", "9CA0B0", "C4C8D4", "E4E6EE", "FFFFFF"), ...P4("h", "6A1018", "A01C26", "C83030", "F06A60"), G: "FFD860", w: "F4F4FF", w1: "B8B8D0" };
  const WING = [[[1, 1], [0, 0], [2, 0]], [[1, 1], [0, 1], [2, 1]], [[1, 1], [0, 2], [2, 1]], [[1, 1], [0, 1], [2, 0]]];
  sprites.push({ path: "Content/Items/Weapons/Fighter/TrainingGauntlet", W, H, frames: 4, ticks: 8, palette: pal, dark: "200608", glow: "G", draw: (f) => {
    const g = body(W, H, G, { c: "c", h: "h" }, (x, y, d, s) => (x < G.cw && d > 1 && x === 2 && K.mod(y, 2) === 0 ? "h2" : ""));   // the laces
    for (const [x, y] of [[10, 4], [9, 5], [10, 5], [11, 5], [10, 6]]) K.put(g, x, y, "G");   // the star
    for (const [x, y] of WING[f]) K.put(g, x, y, y === 0 ? "w" : "w1");
    return g; } }); }

// HALLOWED KNUCKLES -- pearl plates on a gold cuff, a halo over the knuckles with a light running round it (RADIANCE).
{ const W = 18, H = 15, G = gauntlet(18, H, { top: 4 });
  const pal = { ...P4("c", "86601A", "B88A2A", "E0B040", "FFE48A"), ...P4("h", "9C90B8", "C4B8DA", "E4DCF0", "FFFFFF"), H: "FFE8A0", W: "FFFFFF" };
  const HALO = [[11, 1], [12, 0], [13, 0], [14, 0], [15, 1], [14, 2], [13, 2], [12, 2]];
  sprites.push({ path: "Content/Items/Weapons/Fighter/HallowedKnuckles", W, H, frames: 4, ticks: 7, palette: pal, dark: "1E1628", glow: "HW", draw: (f) => {
    const g = body(W, H, G, { c: "c", h: "h" }, (x, y, d, s) => (d > 1 && x >= G.cw && x < G.fx && y === G.top + 3 ? "c3" : ""));
    HALO.forEach(([x, y], i) => K.put(g, x, y, K.mod(i - f * 2, 8) < 2 ? "W" : "H"));
    return g; } }); }

// NIGHTFALL GAUNTLETS -- night-violet plates, a gold crescent guarding the knuckles with a glint running along it; ichor drips (ECLIPSE).
{ const W = 19, H = 15, G = gauntlet(17, H, { top: 3 });
  const pal = { ...P4("c", "1E1E2C", "363648", "50506A", "A4A4C4"), ...P4("h", "1A1232", "362A5E", "5A4890", "9480D4"), ...P4("y", "6A4A10", "A07A20", "D0A840", "FFE080"), W: "FFF4D0", I: "FFE040" };
  sprites.push({ path: "Content/Items/Weapons/Fighter/NightfallGauntlets", W, H, frames: 4, ticks: 8, palette: pal, dark: "0A0812", glow: "WI", draw: (f) => {
    const g = body(W, H, G, { c: "c", h: "h" });
    const arc = []; for (let y = G.top - 1; y <= G.bot + 1; y++) arc.push([G.L + 1 - Math.round(Math.pow((y - (G.top + G.bot) / 2) / 5.5, 2) * 3), y]);
    arc.forEach(([x, y], i) => K.put(g, x, y, i === K.mod(f * 3, arc.length) ? "W" : i < arc.length / 2 ? "y4" : "y2"));
    K.put(g, G.L - 3, G.bot + 2 + (f % 2), f === 3 ? "" : "I");
    return g; } }); }

// PLAGUEBRINGER FISTS -- beetle husk on a chlorophyte cuff, a husk horn over the knuckles; venom drips from the horn (CONTAGION).
{ const W = 19, H = 15, G = gauntlet(17, H, { top: 4 });
  const pal = { ...P4("c", "1E5A16", "3A8A28", "5ABA3A", "8AE260"), ...P4("h", "34142C", "5A2848", "7A3A64", "A85E8C"), V: "8CFF4A", B: "E0FFB0" };
  const HORN = [[11, 3], [12, 2], [12, 1], [13, 1], [14, 0], [15, 0], [16, 1]];
  sprites.push({ path: "Content/Items/Weapons/Fighter/PlaguebringerFists", W, H, frames: 4, ticks: 8, palette: pal, dark: "120610", glow: "VB", draw: (f) => {
    const g = body(W, H, G, { c: "c", h: "h" }, (x, y, d, s) => (d > 1 && x >= G.cw && x < G.fx && K.mod(x, 3) === 0 && y < G.top + 4 ? "h1" : ""));
    HORN.forEach(([x, y], i) => K.put(g, x, y, i < 4 ? "h4" : "h3"));
    K.put(g, 9, 7, "V"); K.put(g, 9, 8, f % 2 ? "B" : "V");                                 // a venom vial on the back
    K.put(g, 17, 3 + f, "V");                                                                // venom drips from the horn
    return g; } }); }

// LUMINITE KNUCKLES -- luminite plates with a moon crystal on the back; motes of light fall into the fist (GRAVITY).
{ const W = 19, H = 16, G = gauntlet(18, H, { top: 5 });
  const pal = { ...P4("c", "0E1E28", "1C3442", "2A4A5A", "46708A"), ...P4("h", "1A5A56", "2E8A82", "4AB8AC", "84E6DA"), M: "E8FFF8", N: "7AF0E0" };
  const MOTES = [[[17, 0], [12, 1]], [[16, 1], [13, 2]], [[16, 2], [14, 3]], [[15, 3], [18, 1]]];
  sprites.push({ path: "Content/Items/Weapons/Fighter/LuminiteKnuckles", W, H, frames: 4, ticks: 6, palette: pal, dark: "06141A", glow: "MN", draw: (f) => {
    const g = body(W, H, G, { c: "c", h: "h" });
    for (const [x, y] of [[10, 7], [9, 8], [10, 8], [11, 8], [10, 9]]) K.put(g, x, y, (x === 10 && y === 8) ? "M" : "N");   // the moon crystal
    for (const [x, y] of MOTES[f]) K.put(g, x, y, "M");
    return g; } }); }

// ETERNAL FURY -- the Fighter's capstone: a black gauntlet trimmed in violet, a fragment gem on each knuckle (solar, vortex, nebula, stardust) waking in turn, shadowflame flickering off them (FURY).
{ const W = 21, H = 16, G = gauntlet(19, H, { top: 3 });
  const pal = { ...P4("c", "3A2068", "5A34A0", "8A5AE0", "B48CFF"), ...P4("h", "120C1A", "201628", "2A2236", "463A58"), a: "6A3018", b: "185048", e: "5A2050", d: "1E3A6A", A: "FFA050", B: "60FFE0", C: "FF70D8", D: "8AC0FF", F: "B060FF", H: "E0B8FF" };
  const DULL = ["a", "b", "e", "d"], LIT = ["A", "B", "C", "D"];
  const FLAME = [[[19, 3], [20, 2]], [[19, 4], [20, 3], [20, 5]], [[19, 6], [20, 7]], [[19, 3], [20, 4], [19, 9]]];
  sprites.push({ path: "Content/Items/Weapons/Fighter/EternalFury", W, H, frames: 4, ticks: 6, palette: pal, dark: "0A0612", glow: "ABCDFH", draw: (f) => {
    const g = body(W, H, G, { c: "c", h: "h" }, (x, y, d, s) => (d > 1 && x >= G.cw && x < G.fx && (y === G.top + 2 || y === G.bot - 1) ? "c3" : ""));   // violet trims
    for (let i = 0; i < 4; i++) { K.put(g, G.L - 2, G.top + 2 + i * 2, i === f ? LIT[i] : DULL[i]); K.put(g, G.L - 3, G.top + 2 + i * 2, i === f ? LIT[i] : DULL[i]); }
    for (const x of [1, 3]) { const y = topOf(g, x); K.put(g, x, y - 1, "c4"); }       // spikes on the cuff
    for (const [x, y] of FLAME[f]) K.put(g, x, y, y % 2 ? "F" : "H");
    return g; } });
  sprites[sprites.length - 1].ol = { c: "h1", c1: "h1", c2: "h1", c3: "h1", c4: "h1" }; }   // the violet outlined in the black

module.exports = { name: "Fists", sprites };