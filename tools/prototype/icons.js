"use strict";
// The heads of Prototype-01's five forms as the map and the boss bar show them: 22x22 art pixels each,
// drawn again at that size (a big head shrunk turns to mud), each keeping what tells it apart: the horns
// and the crown, the ember visor, the mitre, the hood, the antlers. All look right, with one star for an eye.
// And Prototype-02's (tools/gen_prototype02.js): it looks straight at you, haloed, a Soul's fire on each side of its crown.
const { canvas } = require("./kit.js");

const W = 22, H = 22;
const small = (pal) => canvas(pal, W, H);
const eye = (s, u, v) => { s.dot(u, v - 2, "v3", { free: true }); s.dot(u, v + 2, "v3", { free: true }); s.dot(u - 1, v, "v4", { free: true }); s.dot(u + 1, v, "v4", { free: true }); s.dot(u, v - 1, "v5", { free: true }); s.dot(u, v + 1, "v5", { free: true }); return s.dot(u, v, "v6", { free: true }); };

const icons = {
  chained(pal) {
    const s = small(pal);
    s.plate([[17, 9], [20.5, 7], [20.6, 1.4], [18.4, 5]], "b", { face: 3, bevel: 0 });
    s.plate([[5, 8.4], [8, 6], [16, 6], [19, 9], [18, 14], [12.6, 20.6], [7, 15]], "b", { face: 3, bevel: 1 });
    s.plate([[9, 9.6], [17, 9], [17, 13], [12.8, 18.2], [9.6, 14]], "a", { face: 1, bevel: 0 });
    s.plate([[5, 9.4], [9, 6.4], [13, 8], [12, 10.4], [7, 11]], "b", { face: 4, bevel: 0 });
    for (const [u, v, w] of [[7.6, 1.6, 1.5], [11.4, 0.8, 1.6], [15.4, 2, 1.5]]) s.plate([[u - w, 7], [u, v], [u + w, 7]], "b", { face: 4, bevel: 0 });
    s.plate([[7, 11], [1.6, 8.6], [1.2, 2], [4, 6.2], [8, 7.6]], "b", { face: 4, bevel: 0.8 });
    s.dot(11, 5, "v4"); s.dot(11, 6, "v3"); s.dot(12, 7, "v3");
    return eye(s, 13, 12);
  },
  warrior(pal) {
    const s = small(pal);
    s.plate([[16, 9], [19.4, 7.4], [20.6, 1.2], [18, 4.4], [15, 6]], "c", { face: 3, bevel: 0 });
    s.plate([[5, 8], [8, 5.6], [15, 5.4], [18.6, 9], [17.6, 15], [13.4, 20], [8, 17]], "b", { face: 3, bevel: 1 });
    s.plate([[9.6, 10], [17.6, 9.6], [17, 14], [13.6, 18], [10.4, 14.6]], "a", { face: 1, bevel: 0 });
    s.plate([[5.4, 9.8], [9, 6.6], [18, 7.4], [18.6, 10], [13, 10.4], [7, 12]], "b", { face: 4, bevel: 0.8 });
    for (const [u, v] of [[8.4, 2], [12, 1.2], [15, 2.6]]) s.plate([[u - 1.4, 6.6], [u, v], [u + 1.4, 6.6]], "b", { face: 4, bevel: 0 });
    s.plate([[8.4, 11.6], [2.6, 11], [1, 6], [2, 1.2], [4.4, 5.6], [8, 7.6]], "c", { face: 4, bevel: 1 });
    s.stroke([[7, 13], [9, 17]], "s3"); s.dot(13, 7, "s4"); s.dot(13, 8, "s3");
    return eye(s, 14, 13);
  },
  mage(pal) {
    const s = small(pal);
    s.plate([[5.6, 11], [17, 10], [17, 15], [12.4, 20.6], [7.6, 17]], "b", { face: 3, bevel: 1 });
    s.plate([[9.4, 12], [16.4, 11.4], [16, 14.8], [12.6, 18.6], [10, 15.4]], "a", { face: 1, bevel: 0 });
    s.plate([[4.6, 10.8], [6, 5.6], [11, 0.8], [15.6, 5], [17.6, 10.2]], "b", { face: 4, bevel: 1 });
    s.stroke([[11, 2], [11, 9]], "v4"); s.stroke([[7, 9], [8, 5], [10, 3]], "g4"); s.stroke([[15, 8], [14, 5]], "g4");
    s.tube([[3.6, 11.2], [11, 10.6], [18.6, 9.8]], 1.1, "g"); s.dot(11, 10, "s5"); s.dot(11, 11, "s4");
    return eye(s, 13, 14);
  },
  ranger(pal) {
    const s = small(pal);
    s.plate([[14, 6], [18, 5], [17.6, 1], [15.4, 2.6], [12, 4]], "c", { face: 3, bevel: 0 });
    s.plate([[1.4, 11], [4.6, 5.6], [10, 2.6], [15.6, 3.8], [19, 8], [18.6, 14], [15, 18], [12, 20.4], [5, 19.4], [4, 13]], "t", { face: 3, bevel: 1.2 });
    s.stroke([[3, 10], [6, 6], [10, 4]], "t5"); s.stroke([[6, 12], [7, 18]], "t1");
    s.plate([[9.4, 9], [13, 7], [17.6, 9], [17.4, 14.4], [13.6, 19], [10, 15.4]], "b", { face: 3, bevel: 1 });
    s.plate([[11, 10], [16.6, 9.8], [16.4, 13.8], [13.6, 17], [11.4, 14]], "a", { face: 1, bevel: 0 });
    s.plate([[7.6, 7.4], [4.6, 4.6], [4.8, 0.8], [7, 3.4], [10.4, 5.4]], "c", { face: 4, bevel: 0 });
    s.dot(9, 18, "s4"); s.dot(10, 19, "s3");
    return eye(s, 14, 13);
  },
  summoner(pal) {
    const s = small(pal);
    s.tube([[14, 9], [18, 6.4], [18.6, 1.4]], 1.1, "q"); s.tube([[17.6, 6.6], [20.6, 4.4]], 0.9, "q");
    s.plate([[6.4, 11], [9, 8], [14.6, 7.8], [18.6, 11.4], [20, 17], [17.6, 20], [12, 18.6], [7.6, 16]], "b", { face: 3, bevel: 1 });
    s.plate([[11, 11.6], [16.4, 10.8], [18.2, 14.4], [17, 17], [13, 16.4]], "a", { face: 1, bevel: 0 });
    s.plate([[7, 11.4], [11, 8.6], [14.4, 11], [11, 13]], "b", { face: 4, bevel: 0 });
    s.tube([[9.6, 9.6], [5, 7.4], [3, 4.4], [3.4, 1.2]], [[0, 1.5], [8, 1.1], [14, 0.7]], "q"); s.tube([[5.6, 7.6], [1.4, 9]], 0.9, "q"); s.tube([[8, 8.6], [9, 4.6], [8, 1.4]], [[0, 1.2], [8, 0.7]], "q");
    s.dot(12, 9, "v4"); s.dot(3, 1, "s4"); s.dot(8, 1, "s4"); s.dot(19, 1, "s4");
    return eye(s, 15, 14);
  },
  whole(pal) {
    const s = small(pal);
    // the halo, and the four fires set in it
    s.lay((u, v) => { const d = Math.hypot(u - 11, v - 10.5); return d > 8.1 && d < 9.9 ? (v < 9 ? "g4" : "g3") : ""; });
    for (const [f, u, v] of [["R", 4.4, 4], ["U", 17.6, 4], ["T", 4.4, 17], ["E", 17.6, 17]]) { s.ball(u, v, 1.7, f, { top: 4 }); s.dot(u - 0.4, v - 0.4, f + "5"); }
    // the horns, the mask of bone, the dark in it
    for (const m of [1, -1]) { const x = (n) => 11 + n * m; s.plate([[x(4), 11], [x(7), 9.4], [x(8.6), 5], [x(9.4), 10], [x(5), 13]], "b", { face: m < 0 ? 5 : 3, bevel: 0 }); }
    s.plate([[5.6, 9], [16.4, 9], [16.6, 13], [14, 17.4], [11, 21], [8, 17.4], [5.4, 13]], "b", { face: 4, bevel: 1 });
    s.plate([[7.6, 11], [14.4, 11], [14, 14.6], [11, 18.6], [8, 14.6]], "a", { face: 1, bevel: 0 });
    // the crown
    for (const [u, tip, half] of [[6.6, 4.6, 1.5], [15.4, 4.6, 1.5], [11, 1, 2]]) s.plate([[u - half, 9], [u, tip], [u + half, 9]], "g", { face: 4, bevel: 0 });
    s.plate([[5, 7.8], [17, 7.8], [17, 10.4], [5, 10.4]], "g", { face: 4, bevel: 0.8 }); s.dot(11, 5, "v5"); s.dot(11, 6, "v4");
    return eye(s, 11, 14);
  },
};

module.exports = { W, H, icons };
