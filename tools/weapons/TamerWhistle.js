// THE TAMER'S WHISTLE, drawn a second time (D-078, 2026-12-25): a horn of bone carved with a wolf's head at its bell, green bands
// round it, and hanging from its cord a fang and a feather. The sound comes out of the wolf's mouth.
//
// On a flat sheet: u to the right, v down, light from the top left.
"use strict";
const F = require("../weapon-forge.js");
const { ramp, clamp, mod } = F;

const palette = { ...ramp("b", ["4E3A38", "86694F", "BCA077", "E6D6AC", "FFF8DC"]), ...ramp("c", ["2C1810", "56301C", "8A5228", "BC7E3E", "E8B878"]),
  ...ramp("g", ["14402C", "237048", "44A860", "8CDC80", "DCFFC0"]), e: "F4FFD0", E: "9CF070", q: "2A1C20" };
const sprites = [{
  path: "Content/Items/Weapons/Summoner/TamerWhistle", W: 22, H: 20, frames: 4, ticks: 8, palette, dark: "160E12", glow: ["e", "E"], bare: ["e", "E"],
  draw: (f) => {
    const s = F.flat(22, 20, palette), sw = [0, 0.7, 0, -0.7][f];
    s.tube([[4, 12.6], [5.4, 16], [9.4, 15.6], [11.6, 12]], 0.55, "c", { ink: 3 });                                         // the cord
    s.tube([[6 + sw * 0.4, 15.6], [6 + sw, 19.2]], [[0, 1.1], [3.8, 0.4]], "b");                                              // a fang on it
    s.tube([[9 + sw * 0.3, 15.4], [9.8 + sw, 17.4], [10.4 + sw * 1.3, 19.6]], [[0, 0.6], [2, 1.2], [4.6, 0.4]], "g");           // and a feather
    s.tube([[1.4, 12.8], [5.4, 11.6], [9.4, 8.8], [12.6, 6.6]], [[0, 1], [5, 1.6], [13, 2.6]], ({ t, tone }) => (Math.abs(t - 4.4) < 0.8 || Math.abs(t - 7.4) < 0.6 ? "g" : "b") + tone);   // the horn
    s.stroke([[6.4, 10.4], [7.6, 9.6]], "q");                                                                                 // its window
    s.plate([[9.6, 5.4], [10, 0.4], [13.6, 3.6]], "b", { face: 4, bevel: 0.5 }); s.plate([[12.6, 4], [15, 0.4], [16, 4.4]], "b", { face: 3, bevel: 0.5 });   // the wolf: its ears,
    s.oval(13, 6.4, 3.5, 3.4, "b"); s.tube([[14, 5.8], [18, 6.2]], [[0, 2.2], [4, 1.4]], "b"); s.tube([[13.6, 9], [17, 9.6]], [[0, 1.4], [3.4, 0.8]], "b");   // its skull, muzzle and jaw
    s.dot(14, 5.4, "E"); s.dot(18.6, 5.6, "q"); s.stroke([[15.4, 8], [18.4, 8]], "q"); s.dot(17.4, 8, "b5"); s.dot(15.8, 8.6, "b5");
    for (let i = 0; i < 3; i++) { const r = mod(f + i * 1.4, 4) * 1.2; if (r > 0.6 && r < 4) for (const a of [-0.55, -0.2, 0.2, 0.55]) s.dot(17.6 + Math.cos(a) * r * 1.1 + 0.4, 7.8 + Math.sin(a) * r * 1.7, r < 2.4 ? "e" : "E", { free: true }); }   // the sound
    return s.g;
  },
}];

module.exports = { name: "TamerWhistle", sprites };
