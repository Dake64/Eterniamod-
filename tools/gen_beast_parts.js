"use strict";
// tools/gen_beast_parts.js -- the eight parts the Beastkeeper takes for a lesson (D-104, 2026-12-30): of the 23 creatures that
// can be tamed these eight dropped nothing of their own. One part each, and no two the same thing: a wing, a fang, an ear, a
// claw, a leg, a feather, a pincer, a snout. The colours are the creature's own in the game, so that you know whose it is.
//
//   node tools/gen_beast_parts.js                writes Content/Items/Taming/<Name>.png
//   node tools/gen_beast_parts.js --out <dir>    writes them into <dir> instead
//
// Hand-set on the art grid and written at 2x2 (D-028); the light comes from the upper left. The size is that of the game's own
// materials (Lens, Stinger, Feather, Shark Fin: 8 to 13 pixels of art).
const path = require("path");
const P = require("./codixel/pixel.js");

const argOut = process.argv.indexOf("--out");
const outDir = argOut > 0 ? path.resolve(process.argv[argOut + 1]) : path.join(path.dirname(__dirname), "Content", "Items", "Taming");
const hex = (h) => [parseInt(h.slice(0, 2), 16), parseInt(h.slice(2, 4), 16), parseInt(h.slice(4, 6), 16)];

// name: [the palette, from the outline (0) to the brightest, and the drawing]
const PARTS = {
  // the blue of the Cave Bat; the arm above, three fingers and the skin hung between them
  CaveBatWing: [{ 0: "001626", 1: "003557", 2: "00568A", 3: "0E74B4", 4: "56B4E6", 5: "C2EBFF" }, [
    "......0............",
    ".....050...........",
    ".....05500.........",
    "....04445500.......",
    "....041414455000...",
    "...04141413445550..",
    "...041414122344450.",
    "..04134134122234420",
    "..04134134122222220",
    ".041234123412222220",
    ".040034123412200220",
    "040..0341003410.000",
    ".0....040..0410....",
    "......040...040....",
    ".......0.....0.....",
  ]],
  // a long tooth of ice, frosted at the root
  IceBatFang: [{ 0: "17323F", 1: "2F6478", 2: "4C98AB", 3: "7ED0DB", 4: "BFF3F4", 5: "FFFFFF", 6: "8FA9B8", 7: "C9D9E2" }, [
    "..0000....",
    ".0776700..",
    "0777667600",
    "0677766660",
    ".064443210",
    "..05443210",
    "..05443210",
    "..0543210.",
    "..0543210.",
    ".0543210..",
    ".054320...",
    ".05320....",
    "05420.....",
    "0420......",
    "030.......",
    "00........",
  ]],
  // the Jungle Bat's amber; the inside of the ear is skin, and at its foot the fur it was pulled with
  JungleBatEar: [{ 0: "2A1700", 1: "5A3300", 2: "8A4E00", 3: "BC7418", 4: "E8A544", 5: "F9DDA6", 6: "E39C86", 7: "B5604C", 8: "6E2E26" }, [
    ".0..........",
    "0500........",
    "045500......",
    "0344550.....",
    "034665500...",
    ".0346664500.",
    ".03476664430",
    ".03487666430",
    "..0348766430",
    "..0348876430",
    "...034887320",
    "...033487320",
    "..0433332210",
    ".04303332010",
    "0430043020.0",
    "000..0300...",
    "......0.....",
  ]],
  // black with soot, and its talons still hot
  HellbatClaw: [{ 0: "1E0402", 1: "4A0A06", 2: "7E1409", 3: "B52A10", 4: "FB5A0A", 5: "FFB63A", 6: "FFF2A8" }, [
    "......000...",
    ".....03320..",
    ".....03210..",
    "....033210..",
    "...0332210..",
    "..033222100.",
    ".03322322320",
    "033203220320",
    "0320033200320",
    "0320.0320.030",
    "0430.0430.040",
    "0540.0540.050",
    "050..0560.060",
    "060...060..0.",
    ".0.....0.....",
  ]],
  // the long one: the thigh, the knee above, and down to the hook it hangs by
  WallCreeperLeg: [{ 0: "1A1000", 1: "3C2502", 2: "6B4205", 3: "946012", 4: "C08B34", 5: "E3BE7A" }, [
    "......000.....",
    ".....05430....",
    "....0543230...",
    "...054300230..",
    "..05430..0320.",
    "00542000..030.",
    ".043200...0320",
    "0432030...0230",
    "03210......020",
    "0210.....00320",
    "000.......0230",
    "...........020",
    "...........030",
    "..........0420",
    "..........050.",
    "...........0..",
  ]],
  // ragged and striped, the way it wears them
  VultureFeather: [{ 0: "1B1713", 1: "3A2F26", 2: "5C4B3B", 3: "8C765C", 4: "B09878", 5: "D8CCA6", 6: "F5EECF" }, [
    "...........000",
    ".........00560",
    "........055650",
    ".......0556430",
    "......0446440.",
    ".....02463330.",
    "....0226322200",
    "...0556455540.",
    "...056455400..",
    "..024633200...",
    "..02632220....",
    "..0633500.....",
    ".063000.......",
    "050...........",
    "00............",
  ]],
  // the big one of the two, and it still wants to close
  CrabClaw: [{ 0: "382102", 1: "6E3F06", 2: "A8640C", 3: "E08610", 4: "F3B058", 5: "FFE9C4" }, [
    ".....0000......",
    "....0544300....",
    "...05443330....",
    "..0544330030.0.",
    ".0544330..0.030",
    ".054430....0430",
    "0544330...05430",
    "0544300..054320",
    "0544330.0543320",
    "054433300433320",
    "044433333333320",
    ".04433333333210",
    ".0333333333210.",
    "..00333322100..",
    "....00221000...",
    "....0543210....",
    "....0432210....",
    ".....00000.....",
  ]],
  // nose first: the skin of it, two holes to breathe by and a tusk at each side
  PigronSnout: [{ 0: "1E0E43", 1: "3E0878", 2: "6A14BC", 3: "8C20E0", 4: "BE62FA", 6: "2A0A24", 7: "FFFFFF", 8: "BDB4D2", A: "F0B4D4", B: "C47CA8", C: "8E4C7C" }, [
    "....00000000....",
    "..004444333300..",
    ".04444333333220.",
    ".04300000000320.",
    "0430AAAABBB00220",
    "040AABBBBBBBC020",
    "030AB66BB66BC020",
    "030AB66BB66BC020",
    "030BB66BB66BC020",
    "030BBBBBBBBCC020",
    ".000CCBBBCCC000.",
    "0780000000000870",
    "0778022222208770",
    ".07770000007780.",
    "..000......000..",
  ]],
};

for (const name in PARTS) {
  const [palette, rows] = PARTS[name];
  const width = Math.max(...rows.map((r) => r.length));
  const art = new P.Buf(width, rows.length);

  rows.forEach((row, y) => {
    for (let x = 0; x < row.length; x++) {
      if (row[x] !== ".") {
        art.pset(x, y, hex(palette[row[x]]));
      }
    }
  });

  P.save(art.scaled(2), path.join(outDir, name + ".png"));
  console.log(name, width * 2 + "x" + rows.length * 2);
}
