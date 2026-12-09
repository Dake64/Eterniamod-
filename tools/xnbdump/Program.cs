// dimensions, using FNA's internal LzxDecoder via reflection. Ground truth for the pixel scale.
using System.Reflection;
using System.Text;

static int Read7(BinaryReader br){ int r=0, s=0; byte b; do { b=br.ReadByte(); r |= (b & 0x7f) << s; s+=7; } while((b & 0x80)!=0); return r; }

// FNA ships with tModLoader; its internal LzxDecoder is the only LZX we need.
string tml = Environment.GetEnvironmentVariable("TMODLOADER_DIR") ?? @"D:\Steam\steamapps\common\tModLoader";

// "--itemid FlintlockPistol Revolver ..." prints "<Name> <id>" per vanilla item (ItemID's
// constants, read from the installed tModLoader.dll), or "<name> ?" when there is no such item.
// tools/sprite_check.ps1 uses it to find Item_<id>.xnb from a name. (2026-12-04)
if (args.Length > 0 && args[0] == "--itemid")
{
    AppDomain.CurrentDomain.AssemblyResolve += (_, e) =>
    {
        string file = new AssemblyName(e.Name).Name + ".dll";
        string hit = Directory.GetFiles(Path.Combine(tml, "Libraries"), file, SearchOption.AllDirectories).FirstOrDefault();
        return hit == null ? null : Assembly.LoadFrom(hit);
    };
    var itemIds = Assembly.LoadFrom(Path.Combine(tml, "tModLoader.dll")).GetType("Terraria.ID.ItemID")
        ?? throw new InvalidOperationException("Terraria.ID.ItemID not found in tModLoader.dll");
    foreach (string name in args.Skip(1))
    {
        var field = itemIds.GetField(name, BindingFlags.Public | BindingFlags.Static | BindingFlags.IgnoreCase);
        Console.WriteLine(field != null && field.IsLiteral ? $"{field.Name} {field.GetRawConstantValue()}" : $"{name} ?");
    }
    return;
}
// "--itemstats ImpStaff Raven..." / "--projstats FlyingImp Raven..." print the constants that vanilla's
// own SetDefaults code writes into each field of that item or projectile, read straight from the IL of
// Item.SetDefaults* / Projectile.SetDefaults* in the installed tModLoader.dll (Terraria 1.4.4.9).
// Nothing is run: the methods are decoded, not called. A field set from a call (value = sellPrice(..))
// shows as "?". This replaces the lost ilitems/ilstore tools that the balance tests cite. (2026-12-06)
if (args.Length > 0 && (args[0] == "--itemstats" || args[0] == "--projstats" || args[0] == "--npcstats" || args[0] == "--il"))
{
    AppDomain.CurrentDomain.AssemblyResolve += (_, e) =>
    {
        string file = new AssemblyName(e.Name).Name + ".dll";
        string hit = Directory.GetFiles(Path.Combine(tml, "Libraries"), file, SearchOption.AllDirectories).FirstOrDefault();
        return hit == null ? null : Assembly.LoadFrom(hit);
    };
    bool proj = args[0] == "--projstats";
    bool npc = args[0] == "--npcstats"; // (2026-12-09) the same, for NPC.SetDefaults: a boss's damage, life, defense
    var game = Assembly.LoadFrom(Path.Combine(tml, "tModLoader.dll"));
    if (args[0] == "--il") // --il Terraria.Projectile AI_062 : the method's IL, named
    {
        IlStats.Dump(game.GetType(args[1]) ?? throw new InvalidOperationException(args[1] + " not found"), args[2]);
        return;
    }
    var owner = game.GetType(npc ? "Terraria.NPC" : proj ? "Terraria.Projectile" : "Terraria.Item");
    var idType = game.GetType(npc ? "Terraria.ID.NPCID" : proj ? "Terraria.ID.ProjectileID" : "Terraria.ID.ItemID");
    var wanted = new List<(string Name, int Id)>();
    foreach (string name in args.Skip(1))
    {
        var field = idType.GetField(name, BindingFlags.Public | BindingFlags.Static | BindingFlags.IgnoreCase);
        if (field != null && field.IsLiteral) wanted.Add((field.Name, Convert.ToInt32(field.GetRawConstantValue())));
        else if (int.TryParse(name, out int raw)) wanted.Add((name, raw));
        else Console.WriteLine($"{name} ?");
    }
    var stats = IlStats.Scan(owner);
    foreach (var (name, id) in wanted)
    {
        if (!stats.TryGetValue(id, out var fields)) { Console.WriteLine($"{name} ({id}): no SetDefaults block found"); continue; }
        Console.WriteLine($"{name} ({id}): " + string.Join(", ", fields.Select(kv => $"{kv.Key}={kv.Value}")));
    }
    return;
}
string fnaPath = Directory.GetFiles(Path.Combine(tml, "Libraries", "FNA"), "FNA.dll", SearchOption.AllDirectories).FirstOrDefault()
    ?? throw new FileNotFoundException("FNA.dll not found under " + tml + "; set TMODLOADER_DIR");
var fna = Assembly.LoadFrom(fnaPath);
var lzxType = fna.GetType("Microsoft.Xna.Framework.Content.LzxDecoder");
if (lzxType == null) { Console.WriteLine("no LzxDecoder in FNA"); return; }

foreach (var path in args)
{
    using var fs = File.OpenRead(path);
    using var br = new BinaryReader(fs);
    if (Encoding.ASCII.GetString(br.ReadBytes(3)) != "XNB") { Console.WriteLine($"{path}: not xnb"); continue; }
    br.ReadByte(); br.ReadByte(); byte flags = br.ReadByte(); uint size = br.ReadUInt32();
    Stream content;
    if ((flags & 0x80) != 0)
    {
        uint decompSize = br.ReadUInt32();
        // FNA's decompression loop (ContentManager.Decompress), reproduced
        var decoder = Activator.CreateInstance(lzxType, new object[] { 16 });
        var decompress = lzxType.GetMethod("Decompress");
        var outStream = new MemoryStream((int)decompSize);
        long compressedTodo = size - 14; long pos = 14;
        while (pos - 14 < compressedTodo)
        {
            fs.Seek(pos, SeekOrigin.Begin);
            int hi = fs.ReadByte(); int lo = fs.ReadByte();
            int blockSize = (hi << 8) | lo; int frameSize = 0x8000;
            if (hi == 0xFF) { hi = lo; lo = fs.ReadByte(); frameSize = (hi << 8) | lo; hi = fs.ReadByte(); lo = fs.ReadByte(); blockSize = (hi << 8) | lo; pos += 5; } else pos += 2;
            if (Environment.GetEnvironmentVariable("XNB_TRACE") == "1") Console.WriteLine($"   block at {pos}: hi={hi:X2} lo={lo:X2} blockSize={blockSize} frameSize={frameSize} (file size {size})");
            if (blockSize == 0 || frameSize == 0) break;
            decompress.Invoke(decoder, new object[] { fs, blockSize, outStream, frameSize });
            pos += blockSize;
        }
        outStream.Seek(0, SeekOrigin.Begin); content = outStream;
    }
    else content = fs;
    using var cr = new BinaryReader(content, Encoding.UTF8, true);
    int readers = Read7(cr); for (int i=0;i<readers;i++){ int len=Read7(cr); cr.ReadBytes(len); cr.ReadInt32(); }
    Read7(cr); Read7(cr);
    int fmt = cr.ReadInt32(); uint w = cr.ReadUInt32(); uint h = cr.ReadUInt32(); uint mips = cr.ReadUInt32(); uint len2 = cr.ReadUInt32();
    byte[] data = cr.ReadBytes((int)len2);
    if (data.Length < w*h*4) { Console.WriteLine($"{Path.GetFileName(path),-22} {w}x{h} fmt={fmt}: got {data.Length} bytes, expected {w*h*4} (decompressed {content.Length})"); continue; }
    string outBase = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(path)) ?? ".", Path.GetFileNameWithoutExtension(path));
    // measure 2x2 uniformity directly here
    int filled=0, uniform=0;
    for (int y=0;y<h-1;y+=2) for (int x=0;x<w-1;x+=2){
        int i0=((int)(y*w)+x)*4, i1=i0+4, i2=i0+(int)w*4, i3=i2+4;
        bool empty = data[i0+3]<8 && data[i1+3]<8 && data[i2+3]<8 && data[i3+3]<8; if (empty) continue;
        filled++;
        bool same = true; for (int k=0;k<4;k++) if (data[i0+k]!=data[i1+k]||data[i0+k]!=data[i2+k]||data[i0+k]!=data[i3+k]) { same=false; break; }
        if (same) uniform++;
    }
    Console.WriteLine($"{Path.GetFileName(path),-22} {w}x{h} fmt={fmt} mips={mips}  uniform2x2={(filled==0?0:100*uniform/filled)}%  ({filled} blocks)");
    File.WriteAllBytes(outBase + ".rgba", data); File.WriteAllText(outBase + ".dim", $"{w} {h}");
}
