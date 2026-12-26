// The bosses' emblems in the guides' routes: our own pixel art, never the game's (Re-Logic's textures stay out of the repo).
// A map of at most 12x12 art pixels, one letter a pixel; the outline is added here, as in tools/gen_ui_icons.js.
const P = require("../codixel/pixel.js");
const PAL = {
    W: [255, 255, 255], s: [204, 210, 226], S: [138, 144, 168], t: [86, 90, 116], k: [34, 26, 44], G: [255, 234, 150], g: [228, 178, 70], d: [158, 104, 32],
    R: [255, 128, 128], r: [222, 44, 56], q: [130, 22, 42], Y: [255, 240, 140], y: [255, 192, 60], o: [242, 112, 32], O: [168, 52, 20],
    B: [178, 224, 255], b: [84, 152, 255], n: [40, 80, 182], C: [190, 252, 255], c: [70, 212, 232], z: [24, 120, 150], E: [178, 255, 150], e: [84, 202, 92], f: [30, 122, 62],
    P: [224, 196, 255], p: [162, 112, 240], m: [92, 52, 164], w: [204, 144, 84], x: [134, 84, 42], h: [242, 232, 204], H: [176, 160, 128], K: [255, 190, 232], j: [236, 110, 190], J: [150, 50, 130]
};
const MAPS = {
    KS: ["...g..g..g..", "...gg.gG.g..", "...gGgrgGg..", "...dggggdd..", "..BBbbbbbb..", ".BBbbbbbbbn.", ".BbbWbbWbbn.", "BbbbkbbkbbnB", "Bbbbbbbbbbnn", "bbbbnnnnbbnn", ".nnnnnnnnnn."],
    EYE: ["..sWWWWs....", ".WWWWWWWWs..", "rWWWWWWWWWs.", "WWrWWWbbbWs.", "rWWWWbnnnbWs", "WWrrWbnkkbWs", "rWWWWbnkkbWs", "WWrWWWbbbWs.", "rWWWWWWWWWs.", ".sWWWWWWWs..", "..sssssss..."],
    EVIL: ["..PPp.......", ".PWkpp......", ".PppppP.....", "..mppppPp...", "...mmpppPp..", ".....mpppPp.", "......mppppp", "..m....mpppp", ".mpp...mpppm", ".mpppmmpppm.", "..mppppppm..", "...mmmmmm..."],
    BEE: ["..BB....BB..", ".BWWB..BWWB.", ".BWWWBBWWWB.", "..BWWkkWWB..", "...ykkkky...", "..yyyyyyyy..", "..kkkkkkkk..", "..yyyyyyyy..", "..kkkkkkkk..", "...yyyyyy...", "....kkkk....", ".....SS....."],
    SKEL: ["...hhhhhh...", "..hhhhhhhH..", ".hhhhhhhhHH.", ".hhhhhhhhHH.", ".hkkkhhkkkH.", ".hkrkhhkrkH.", ".hkkkhhkkkH.", "..hhhkkhhH..", "...hhhhhH...", "...hkhkhH...", "...HkHkHH..."],
    DEER: ["w.w......w.w", "w.ww....ww.w", ".www....www.", "..xw....wx..", "...xSSSSx...", "...SSSSSt...", "..SSkSSkSt..", "..SrkSSkrt..", "...SSSSSt...", "...SWWWWt...", "....WkkW....", ".....tt....."],
    P1: ["..sssssss...", ".sSSSkSSSt..", ".sSSkSSSSt..", ".sSkkSSSkt..", ".sSpPpSSkt..", ".sSPWPSkkt..", ".sSpPpSSSt..", "..tSSSSSt...", "...stStSt...", "...tktktt...", "....mPm.....", "...mPWPm...."],
    WALL: ["qrrrrrrrrrq.", "rrWWWrrrWWrr", "rWWkWWrWkWWr", "rrWWWrrrWWrr", "rrrrrrrrrrrr", "rqqqqqqqqqqr", "rhqhqhqhqhqr", "rqkkkkkkkkqr", "rkkkkkkkkkkr", "rqhqhqhqhqqr", "rrqqqqqqqqrr", "qrrrrrrrrrrq"],
    QS: ["....K..K....", "..K.KKKK.K..", "..KKjCCjKK..", "..JjjjjjjJ..", "..KKjjjjjj..", ".KKjjjjjjjJ.", ".KjjWjjWjjJ.", "KjjjkjjkjjJK", "KjjjjjjjjjJJ", "jjjjJJJJjjJJ", ".JJJJJJJJJJ."],
    TWINS: [".ssss.......", "sSSSSt......", "sSrrSt.ssss.", "sSrWStsSSSSt", "sSrrSttSeeSt", ".tttt.tSeWSt", "..tt..tSeeSt", "..t....tttt.", ".t......tt..", "..t....t....", "...tttt....."],
    DEST: ["..ssss......", ".sSSSSt.....", ".SrkrSSs....", ".SSSSSSSs...", "..tSSrSSSs..", "...ttSSSSSs.", ".....tSSrSSs", "......tSSSSS", "..s...tSrSSt", ".sSSssSSSSt.", ".tSrSSSSrt..", "..tttttttt.."],
    PRIME: ["...ssssss...", "..sSSSSSSt..", ".sSSSSSSStt.", ".sSSSSSSStt.", ".skkkSSkkkt.", ".skrkSSkrkt.", ".skkkSSkkkt.", "..sSSkkSSt..", "...SSSSSt...", "...SkSkSt...", "...tktktt..."],
    P2: ["g..g.gg.g..g", "gg.gggggg.gg", ".ggggGggggg.", ".sSSSSSSSSt.", ".sSrrSSrrSt.", ".sSrWSSWrSt.", ".sSSSSSSSSt.", "..tSkkkkSt..", "...tSSSSt...", "...oYYYYo...", "....oYYo....", ".....oo....."],
    PLANT: ["....jKj.....", ".jKKjKjKKj..", ".KjjjjjjjK..", ".jjjWhWjjj..", "jKjhkkkhjKj.", "KjjWkkkWjjK.", "jKjhkkkhjKj.", ".jjjWhWjjj..", ".KjjjjjjjK..", ".jKKjKjKKje.", "..e.jKj..ee.", ".eee....f..."],
    GOLEM: ["..oooooooo..", ".oOOOOOOOOo.", ".oyyOOOOyyo.", ".oyYOOOOYyo.", ".oOOOkkOOOo.", ".oOkyyyykOo.", ".oOkkkkkkOo.", "..OOOOOOOO..", "ooO.oOOo.Ooo", "oOO.OyyO.OOo", "ooO.OOOO.Ooo"],
    FISH: ["......zz....", "....zzcz....", "..zcccccz..z", ".zccccccczzc", "zcWccccccccz", "zckcccczcczz", "zccccccz.zcz", ".hkhkccz..zz", "..zccccz....", "...CCCCz....", "....CC......"],
    CULT: ["....nnnn....", "...nbggbn...", "..nbggggbn..", "..nbWWWWbn..", ".nbWWWWWWbn.", ".nbkkWWkkbn.", ".nbWkkkkWbn.", ".nbWWWWWWbn.", ".nbbWkkWbbn.", ".nbbbWWbbbn.", "nnbbggggbbnn", "nnnbbbbbbnnn"],
    ML: ["..HhhhhhhH..", ".HhhCCCChhH.", ".hhCcccCChh.", ".hhCckkcChh.", ".hhCcccCChh.", ".hhhCCCChhh.", ".hhhhhhhhhH.", ".hCkhhhhkCH.", ".Hhhhhhhhhk.", "..HhkhkhkH..", "..hkhkhkhk..", "..z..z..z..."],
    END: [".....CC.....", ".....CC.....", "....CWWC....", "...CWWWWC...", "CCCCWWWWCCCC", ".cCWWWWWWCc.", "..cCWWWWCc..", "..CCWWWWCC..", "..CWCccCWC..", ".CCcc..ccCC.", ".cc......cc."]
};
const OUT = [12, 8, 20];
function emblem(id) {
    const rows = MAPS[id], w = Math.max(...rows.map(r => r.length)), h = rows.length, b = new P.Buf(w + 2, h + 2);
    const on = (x, y) => rows[y] && rows[y][x] && rows[y][x] !== ".";
    for (let y = -1; y <= h; y++) for (let x = -1; x <= w; x++) {
        if (on(x, y)) { if (!PAL[rows[y][x]]) throw new Error(`emblem ${id}: no colour ${rows[y][x]}`); b.pset(x + 1, y + 1, PAL[rows[y][x]]); }
        else if (on(x - 1, y) || on(x + 1, y) || on(x, y - 1) || on(x, y + 1)) b.pset(x + 1, y + 1, OUT);
    }
    return b;
}
module.exports = { emblem, ids: Object.keys(MAPS) };
