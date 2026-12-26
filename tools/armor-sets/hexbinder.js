// tools/armor-sets/hexbinder.js -- Hexbinder, the Cursed Mage's first Hardmode rung.
// Its own set since D-067; drawn a second time with armor-forge.js on 2026-12-25.
//
// The witch: a tall deep violet hat whose crooked tip leans forward over the face, a brass band with a
// buckle lit magenta, a wide drooping brim; long pale hair; a violet robe bound by brass straps with a
// magenta hex between them; a cat's-eye charm; and her familiar, a crow, riding on the back.
"use strict";
const A = require("../armor-forge.js");

const pal = A.palette({ v: A.mat("1C0C34", "5C2C84", "B478DC"), g: A.mat("54300C", "CC9038", "FFE8A0"), m: A.mat("A01080", "FF50C8", "FFDCF8"), k: A.mat("0C0814", "28203C", "544C78"), h: A.mat("6C5C84", "D0C0DC", "FFFFFF") });

module.exports = A.set({
  name: "Hexbinder", main: "3E2458", accent: "D060F0", hair: "hat",
  helmItem: "HexbinderHat", bodyItem: "HexbinderRobe", legsItem: "HexbinderLeggings",
  pal,
  glow: "m", bare: "m",
  helm: (s) => {
    s.plate([[4.8, 8], [6.4, 3.4], [7, 0.2], [10.6, -0.8], [14.2, 0.4], [17.4, 3], [18, 5], [14, 3.4], [12.2, 3.6], [14.4, 8]], "v", { bevel: 1.1, face: ({ u }) => "v" + (u < 9 ? 4 : 3) });
    s.stroke([[8.5, 2.5], [7.5, 5.5]], "v5"); s.stroke([[10.5, 1.5], [11.5, 3.5]], "v2");
    s.tube([[5.4, 6.6], [14.2, 6.6]], 0.9, "g"); s.plate([[10, 5.4], [13, 5.4], [13, 8], [10, 8]], "g", { face: 5, bevel: 0 }); s.dot(11.5, 6.5, "m5");
    s.plate([[-0.2, 10.4], [4.4, 7.4], [15, 7.4], [19.8, 10], [15, 9], [4.8, 9.2]], "v", { face: 4, bevel: 0.8 });
  },
  torso: (s) => { s.fill("v", 3); s.stroke([[8.5, 14.5], [14.5, 14.5]], "g4"); s.stroke([[8.5, 18.5], [14, 18.5]], "g4"); s.plate([[11.5, 14.8], [13.4, 16.6], [11.5, 18.4], [9.6, 16.6]], "m", { face: 4, bevel: 0 }); s.dot(11.5, 16.5, "m6"); s.belt("k", 19.8); s.dot(11.5, 19.5, "g5"); },
  hang: (s) => { s.plate([[7.4, 20], [9.4, 20], [9.4, 23], [7.6, 23]], "g", { face: 4, bevel: 0.6 }); s.dot(8.5, 21.5, "m4"); },
  shoulder: (s) => { s.plate([[1, 17.4], [2.4, 12.8], [5.4, 11.4], [8.4, 13.6], [8, 17], [6, 16], [4.4, 18], [2.8, 16.6]], "v", { face: 4, bevel: 1 }); s.tube([[2.6, 14.6], [7.6, 14.4]], 0.6, "g"); s.dot(4.5, 14.5, "m4"); },
  far: (s) => { s.plate([[13.6, 13], [16.8, 13.2], [17.8, 17.2], [16, 16.2], [14.6, 17.6]], "v", { face: 3, bevel: 0.8 }); },
  arm: [[0.56, "v", { t: [5, 4, 2] }], [0.76, "g", { wide: 1, t: [5, 4, 2] }], [1, "k", { t: [5, 4, 2] }]],
  skirt: { cloth: "v", hem: ["g", 1], front: (i) => (i % 2 ? "k4" : "m4"), flare: 1.8, feet: "k", waist: "g" },
  behind: (s, sw, f) => { A.cloth(s, sw, { m: "v", top: 14, long: 26, wide: 3.8, x0: 5, torn: 2.6 }); const b = f % 7 === 3 ? 1 : 0; s.plate([[-0.2, 23.4], [1, 19], [3.4, 17], [5.4, 18.4], [5, 21.6], [2.4, 23]], "k", { face: 4, bevel: 0.8 }); s.oval(3.2, 16.6 + b, 1.9, 1.8, "k"); s.plate([[1.8, 15.8 + b], [-0.4, 17 + b], [1.8, 17.6 + b]], "g", { face: 5, bevel: 0 }); s.dot(2.5, 16.5 + b, "m6"); },
});
