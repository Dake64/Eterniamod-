"use strict";
// tools/gen_ui_icons.js -- the icons of the hub's pages (the P menu), drawn with codixel.
//
//   Content/UI/EterniaIcons.png    one sheet: cells of 12x12 art pixels (24x24 at 2x), 8 a row
//
//   node tools/gen_ui_icons.js                   writes the sheet into Content/UI
//   node tools/gen_ui_icons.js --out <dir>       writes it (and icons_preview.png, 6x on the
//                                                panel's colour) into <dir> instead
//
// Why (owner, 2026-12-20, on the Soul page: "si puedes mejorarlas dimelas te puedes apoyar con
// pixel art tambien para la ui"): every page of the menu was text and rectangles. A row with an
// icon is read before its words: a heart is life, a shield is defence, a lock is closed.
//
// THE ORDER of ICONS is the order of EterniaIcons.Icon in Content/UI/EterniaIcons.cs: the C#
// finds a cell by its index. Add an icon at the END of both lists, never in the middle
// (tests/UIIconSheetSourceSmokeTest.ps1 compares them).
//
// How an icon is drawn: a map of at most 10x10 art pixels, one letter a pixel from PAL ("." is
// empty), centred in its cell; then every empty pixel that touches the drawing on a side becomes
// the outline (OUTLINE), so every icon wears the same 1-pixel edge. The light comes from the top
// left: the light letter (W, s, G, R...) sits on the top-left edge, the dark one on the bottom
// right. `from` + `swap` redraws an icon in other colours (the Energy bolt is the speed bolt in
// cyan).
const path = require("path");
const P = require("./codixel/pixel.js");

const repo = path.dirname(__dirname);
const args = process.argv.slice(2);
const outAt = args.indexOf("--out");
const outDir = outAt >= 0 ? path.resolve(args[outAt + 1]) : path.join(repo, "Content", "UI");

const CELL = 12;
const COLUMNS = 8;
const OUTLINE = [16, 12, 26];

const PAL = {
  W: [255, 255, 255],
  s: [204, 210, 226], S: [138, 144, 168], t: [86, 90, 116],                 // steel
  G: [255, 234, 150], g: [228, 178, 70], d: [158, 104, 32],                  // gold
  R: [255, 128, 128], r: [222, 44, 56], q: [130, 22, 42],                    // blood
  Y: [255, 240, 140], y: [255, 192, 60], o: [242, 112, 32], O: [168, 52, 20], // fire
  B: [178, 224, 255], b: [84, 152, 255], n: [40, 80, 182],                   // mana
  C: [190, 252, 255], c: [70, 212, 232], z: [24, 120, 150],                  // energy
  E: [178, 255, 150], e: [84, 202, 92], f: [30, 122, 62],                    // life, leaves
  P: [224, 196, 255], p: [162, 112, 240], m: [92, 52, 164],                  // summoner, curse
  w: [204, 144, 84], x: [134, 84, 42], X: [82, 46, 26],                      // wood, leather
  h: [242, 232, 204], H: [176, 160, 128],                                    // bone
  F: [242, 142, 152], k: OUTLINE,                                            // flesh, a dark detail
};

// name, map (top row first). Keep this order in step with EterniaIcons.Icon.
const ICONS = [
  // --- the tabs ------------------------------------------------------------------------------
  ["Soul", [                 // the soul crystal: the four Souls' colours round a white heart
    "....o....",
    "...oWb...",
    "..ooWbb..",
    ".oooWbbb.",
    "ooooWbbbb",
    ".pppPeee.",
    "..ppPee..",
    "...pPe...",
    "....P....",
  ]],
  ["Stats", [                // an arrow up: growth
    "...Gg...",
    "..GGgg..",
    ".GGgggd.",
    "GGgggddd",
    "..Gggd..",
    "..Gggd..",
    "..Gggd..",
    "..gddd..",
  ]],
  ["Passives", [             // a tree
    "...eEe...",
    "..eEEee..",
    ".eEEeeef.",
    "eEeeeeeff",
    "eeeeeefff",
    ".effefff.",
    "...wx....",
    "...wx....",
    "..wwxx...",
  ]],
  ["Codex", [                // a bound book with a gold seal
    "mmmmmmmm.",
    "mPpppppmg",
    "mPpgGppmg",
    "mPpggdpmg",
    "mPppdppmg",
    "mPpppppmg",
    "mmmmmmmmg",
    ".hhhhhhhH",
  ]],
  ["Stable", [               // a paw
    "..ww.ww..",
    "..wW.wW..",
    "ww.....ww",
    "wW.....wW",
    "...www...",
    "..wwWwx..",
    ".wwWwwxx.",
    ".wwwwxxx.",
    "..xx.xx..",
  ]],
  // --- the four Souls --------------------------------------------------------------------------
  ["Warrior", [              // a sword
    ".........W",
    "........Ws",
    ".......WsS",
    "......WsS.",
    ".....WsS..",
    ".g..WsS...",
    "..gWsS....",
    "...gg.....",
    "..xddg....",
    ".xx...g...",
  ]],
  ["Mage", [                 // a staff with a mana orb
    "......bB.",
    ".....bWBb",
    ".....bBbn",
    "......nn.",
    ".....x...",
    "....xw...",
    "...xw....",
    "..xw.....",
    ".xw......",
    "xw.......",
  ]],
  ["Ranger", [               // a bow with an arrow nocked
    "...xh....",
    "..wx.h...",
    ".wx...h..",
    ".wx....s.",
    "wxSSSSSWs",
    ".wx....s.",
    ".wx...h..",
    "..wx.h...",
    "...xh....",
  ]],
  ["Summoner", [             // a staff with a summoning gem
    "....pPp..",
    "...pPWPp.",
    "....pPm..",
    ".....m...",
    ".....x...",
    "....xw...",
    "...xw....",
    "..xw.....",
    ".xw......",
    "xw.......",
  ]],
  // --- the path: the bosses that open the subclass and deepen it ---------------------------------
  ["WallOfFlesh", [          // an eye of flesh
    "..qqqqq..",
    ".qFFFFFq.",
    "qFhhhhhFq",
    "qhhrrrhhq",
    "qhrkkkrhq",
    "qhrkWkrhq",
    "qhhrrrhhq",
    ".qFhhhFq.",
    "..qqqqq..",
  ]],
  ["Plantera", [             // a bulb with leaves
    "..e...e..",
    "...eFe...",
    "..FFFFF..",
    ".FRRFFFF.",
    ".FRFFFFq.",
    ".FFFFFqq.",
    "..FqqFq..",
    "...efe...",
    "..e.f.e..",
  ]],
  ["MoonLord", [             // a pale head, an eye on its brow, tendrils
    "..hhhhh..",
    ".hhhhhhH.",
    "hhkcCkhhH",
    "hhhkkkhHH",
    "hHhhhhhHH",
    ".hHkkkHH.",
    ".H.H.H.H.",
    "H..H.H..H",
  ]],
  ["Lock", [                 // closed: a subclass still being built (D-061)
    "..SSSS..",
    ".S....S.",
    ".S....t.",
    "GGgggggd",
    "Ggggkggd",
    "Gggkkkgd",
    "ggggkggd",
    "gggggggd",
    "dddddddd",
  ]],
  // --- the stat rows ------------------------------------------------------------------------------
  ["Star", [                 // all damage
    "....Y....",
    "...YYy...",
    "YYYYWyyyo",
    ".yYYyyyo.",
    "..yyyyo..",
    "..yyoyo..",
    ".yyo.oyo.",
    ".oo...oo.",
  ]],
  ["Crosshair", [            // critical chance
    "....r....",
    "..rrRrr..",
    ".r..r..r.",
    ".r.....q.",
    "rRr.Y.rRq",
    ".r.....q.",
    ".r..r..q.",
    "..rqqqq..",
    "....q....",
  ]],
  ["Bolt", [                 // attack speed
    "....YYy",
    "...Yyy.",
    "..Yyy..",
    ".Yyyyyy",
    "yyyyyy.",
    "...yyo.",
    "..yyo..",
    ".yoo...",
    ".o.....",
  ]],
  ["Spear", [                // armour penetration
    "......WWs",
    "......WsS",
    ".....WsSS",
    "....xs...",
    "...xw....",
    "..xw.....",
    ".xw......",
    "xw.......",
  ]],
  ["Minion", [               // minion slots
    "..pppp..",
    ".pPPPpp.",
    "pPkPPkpm",
    "pPkPPkpm",
    "pppppppm",
    "ppppppmm",
    "pp.pp.pm",
    "p..p..m.",
  ]],
  ["Whip", [                 // whip speed
    "...wwww..",
    "..w....w.",
    ".w......x",
    ".w.....x.",
    "..w...x..",
    "...wwx...",
    "..gd.....",
    ".gd......",
    "dd.......",
  ]],
  ["ManaDrop", [             // mana cost
    "....b....",
    "...bbb...",
    "...Bbb...",
    "..BWbbb..",
    "..Bbbbn..",
    ".bBbbbbn.",
    ".bbbbbbn.",
    "..bbbbn..",
    "...nnn...",
  ]],
  ["Heart", [                // life
    ".rr...rr.",
    "rRWr.rrrq",
    "rWRrrrrrq",
    "rRrrrrrrq",
    ".rrrrrrq.",
    "..rrrrq..",
    "...rrq...",
    "....q....",
  ]],
  ["Shield", [               // defence (and the Defense affinity)
    "gggggggg",
    "gWsssSSg",
    "gWssssSg",
    "gssssSSg",
    "gssssSSg",
    ".gssSSg.",
    ".gsSSSg.",
    "..gSSg..",
    "...gg...",
  ]],
  ["Helmet", [               // damage reduction
    "..ssss..",
    ".sWWsss.",
    "sWsssssS",
    "sssssSSS",
    "skkkkkSS",
    "sSs..sSS",
    "sS....SS",
  ]],
  ["Regen", [                // life regeneration
    "..EEe..",
    "..Eef..",
    "EEEEeee",
    "Eeeeeef",
    "effeeff",
    "..eef..",
    "..fff..",
  ]],
  ["ManaStar", [             // mana, mana regeneration
    "....b....",
    "...bBb...",
    "bbbBWBbbn",
    ".nbBBbbn.",
    "..nbbbn..",
    "..nbnbn..",
    ".nn...nn.",
  ]],
  ["Boot", [                 // move speed
    "..www....",
    "..wwx....",
    "..wwx....",
    "..wwx....",
    "..wwwwx..",
    ".wwwwwwx.",
    "wwwwwwwwx",
    "XXXXXXXXX",
  ]],
  ["Dash", [                 // run speed: a shape flying, its wake behind it
    "....BB...",
    "bbb..BB..",
    ".....WBB.",
    "bbbbbWBBn",
    ".....WBn.",
    "bbb..Bn..",
    "....nn...",
  ]],
  // --- the affinities -----------------------------------------------------------------------------
  ["Blood", [                // Bleed -> Swordsman
    "....r....",
    "...rrr...",
    "...Rrr...",
    "..RWrrr..",
    "..Rrrrrq.",
    ".rRrrrrq.",
    ".rrrrrrq.",
    "..rrrrq..",
    "...qqq...",
  ]],
  ["Fist", [                 // Combo -> Fighter
    ".sSsSsSs.",
    "WsSsSsSsS",
    "WsSsSsSsS",
    "sssssssSS",
    "sWWWWsSSt",
    "sssssSSSt",
    ".ssSSSSt.",
    "..ggggd..",
    "..dddd...",
  ]],
  ["Yoyo", [                 // Precision -> Yoyo Master
    ".......h",
    "......h.",
    "..rrrh..",
    ".rRWrrr.",
    "rRrrrrrq",
    "rrkkkkrq",
    "rrrrrrrq",
    ".rrrrrq.",
    "..qqqq..",
  ]],
  ["Flame", [                // Rage -> Berserker
    "....o....",
    "...oo....",
    "...oyo...",
    "..oyyo.o.",
    ".oyYyyoo.",
    ".oyYWyyo.",
    ".oyyYyyo.",
    "..oyyyo..",
    "...OOO...",
  ]],
  ["Chain", [                // Control -> Stunner
    ".sss..SSS.",
    "s...sS...S",
    "s..WsSs..S",
    ".sss..SSt.",
  ]],
  ["Elements", [             // Elemental -> Elementalist
    "..ooyy...",
    ".ooYyyb..",
    "oooYybbb.",
    "oOoybbbbn",
    "ooeeBbbn.",
    ".eeEeen..",
    "..eeef...",
  ]],
  ["Skull", [                // Curse -> Cursed Mage
    "..PPPPP..",
    ".PPPPppm.",
    "PPkkPkkpm",
    "PPkkPkkmm",
    "PPPPkppmm",
    ".PmPPpmm.",
    "..PkPkm..",
  ]],
  ["Infinity", [             // Infinity -> Infinity Mage
    ".CCc.cCc.",
    "C..cCc..c",
    "c...c...z",
    "c..czc..z",
    ".czz.zzz.",
  ]],
  ["Rune", [                 // Arcane -> Arcane Bard
    "....P....",
    "....P....",
    "...PpP...",
    "PPPpWppmm",
    "...ppm...",
    "....m....",
    "....m....",
  ]],
  ["Energy", null, "Bolt", { Y: "C", y: "c", o: "z" }], // Energy -> Energy Gunner
  ["Gun", [                  // Gun -> Gunslinger
    "SSSSSSSSs",
    "sWWWWsSSt",
    "ssStsS...",
    ".xwx.....",
    "xwx......",
    "xx.......",
  ]],
  ["Note", [                 // Music -> Virtuoso
    "....gggg",
    "....gGgg",
    "....g..g",
    "....g..g",
    ".ggg..gg",
    "gGgg.ggg",
    "gggd.ggd",
    ".gd...d.",
  ]],
  ["Fusion", [               // Fusion -> Advanced Summoner
    ".ppp.....",
    "pPWpp....",
    "pPppPcc..",
    ".pppcCWc.",
    "...cCccz.",
    "...ccccz.",
    "....zzz..",
  ]],
  ["Gear", [                 // Tech -> Tech Summoner
    "...ss...",
    ".s.sW.s.",
    ".ssssss.",
    "sss..sss",
    "sss..SSS",
    ".ssSSSS.",
    ".S.SS.S.",
    "...SS...",
  ]],
  ["Bone", null, "Skull", { P: "h", p: "h", m: "H" }], // Shadow -> Necromancer
  // --- the Codex and the Stable (2026-12-20) ------------------------------------------------
  ["Bag", [                  // a boss's treasure bag: leather, a gold knot and seal
    "..g...g..",
    "...ggg...",
    "...xwx...",
    "..xwWwx..",
    ".xwWwwwx.",
    ".xwwwwwx.",
    ".xwwGwwx.",
    ".xwwwwxx.",
    "..xxxxx..",
  ]],
  ["Leaf", [                 // before the Wall: the green world
    "......eE",
    "....eeEe",
    "...eEeee",
    "..eEefee",
    ".eEefeee",
    ".eefeee.",
    ".efeee..",
    ".fee....",
    "f.......",
  ]],
  ["Hourglass", [            // a best time
    "ddddddd",
    ".s...s.",
    ".sgggs.",
    "..sgs..",
    "...g...",
    "..s.s..",
    ".s.g.s.",
    ".sgggs.",
    "ddddddd",
  ]],
  ["Crown", [                // the pack's leader
    "Y...Y...Y",
    "G..gGg..G",
    "gG.ggg.Gg",
    "gggGgGggg",
    "ggRgggBgg",
    "ggggggggg",
    "ddddddddd",
  ]],
  // --- what a passive node gives (2026-12-23) -----------------------------------------------
  ["Stone", [                // the earth of the Elementalist
    "...sss...",
    "..sSSSS..",
    ".sSStSSt.",
    ".SSStSSt.",
    "sSStSSStt",
    "SStSSSStt",
    "SSSSttttt",
    ".tttttkt.",
  ]],
  ["Reach", [                // farther, wider: rings round a point
    "..BbbbB..",
    ".b.....b.",
    "B..BbB..B",
    "b.b...b.b",
    "b.b.W.b.b",
    "b.b...b.b",
    "B..BbB..B",
    ".b.....b.",
    "..BbbbB..",
  ]],
];

function mapOf(entry) {
  if (entry[1]) return entry[1];
  const base = ICONS.find((e) => e[0] === entry[2]);
  if (!base || !base[1]) throw new Error(`${entry[0]}: no base ${entry[2]}`);
  return base[1].map((row) => [...row].map((ch) => entry[3][ch] ?? ch).join(""));
}

function drawIcon(buf, entry, cx0, cy0) {
  const map = mapOf(entry);
  const h = map.length, w = Math.max(...map.map((r) => r.length));
  if (w > CELL - 2 || h > CELL - 2) throw new Error(`${entry[0]} is ${w}x${h}: at most ${CELL - 2}x${CELL - 2}`);
  const ox = cx0 + Math.floor((CELL - w) / 2), oy = cy0 + Math.floor((CELL - h) / 2);
  const filled = new Set();
  for (let y = 0; y < h; y++) {
    for (let x = 0; x < map[y].length; x++) {
      const ch = map[y][x];
      if (ch === ".") continue;
      if (!PAL[ch]) throw new Error(`${entry[0]}: no colour '${ch}'`);
      buf.pset(ox + x, oy + y, PAL[ch]);
      filled.add(`${ox + x},${oy + y}`);
    }
  }
  // The outline: every empty pixel of the cell that touches the drawing on a side.
  for (let y = cy0; y < cy0 + CELL; y++) {
    for (let x = cx0; x < cx0 + CELL; x++) {
      if (filled.has(`${x},${y}`)) continue;
      if (filled.has(`${x - 1},${y}`) || filled.has(`${x + 1},${y}`) || filled.has(`${x},${y - 1}`) || filled.has(`${x},${y + 1}`)) {
        buf.pset(x, y, OUTLINE);
      }
    }
  }
}

const rows = Math.ceil(ICONS.length / COLUMNS);
const sheet = new P.Buf(COLUMNS * CELL, rows * CELL);
ICONS.forEach((entry, i) => drawIcon(sheet, entry, (i % COLUMNS) * CELL, Math.floor(i / COLUMNS) * CELL));

const fs = require("fs");
fs.mkdirSync(outDir, { recursive: true });
P.save(sheet.scaled(2), path.join(outDir, "EterniaIcons.png"));

if (outAt >= 0) {
  // The preview: the sheet at 6x on the panel's own colour, each cell framed.
  const S = 6, pad = 2;
  const prev = new P.Buf(COLUMNS * (CELL + pad) + pad, rows * (CELL + pad) + pad);
  prev.clear([26, 22, 40]);
  ICONS.forEach((entry, i) => {
    const x = pad + (i % COLUMNS) * (CELL + pad), y = pad + Math.floor(i / COLUMNS) * (CELL + pad);
    prev.rect(x, y, x + CELL, y + CELL, [38, 32, 64]);
    drawIcon(prev, entry, x, y);
  });
  P.save(prev.scaled(S), path.join(outDir, "icons_preview.png"));
}

console.log(`${ICONS.length} icons -> ${path.join(outDir, "EterniaIcons.png")} (${COLUMNS * CELL * 2}x${rows * CELL * 2})`);
module.exports = { ICONS, CELL, COLUMNS };
