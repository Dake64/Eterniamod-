// Reads vanilla's SetDefaults code without running it: decodes the IL of every SetDefaults* method of
// Terraria.Item or Terraria.Projectile, finds where each "type == N" (if-chain or switch) block starts,
// and records the constant each field is set to inside that block. Used by Program.cs --itemstats and
// --projstats so balance numbers come from 1.4.4.9's own code, not from the wiki (which shows 1.4.5).
using System.Globalization;
using System.Reflection;
using System.Reflection.Emit;

static class IlStats
{
    static readonly Dictionary<short, OpCode> Codes = typeof(OpCodes)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Select(f => (OpCode)f.GetValue(null))
        .ToDictionary(o => o.Value);

    sealed class Ins
    {
        public int Offset, Next, Token;
        public OpCode Op;
        public long Int;
        public double Real;
        public bool HasInt, HasReal;
        public int[] Targets = Array.Empty<int>();
    }

    public static Dictionary<int, SortedDictionary<string, string>> Scan(Type owner)
    {
        var result = new Dictionary<int, SortedDictionary<string, string>>();
        const BindingFlags all = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        foreach (var method in owner.GetMethods(all))
        {
            if (!method.Name.StartsWith("SetDefaults", StringComparison.Ordinal)) continue;
            byte[] il = method.GetMethodBody()?.GetILAsByteArray();
            if (il == null) continue;
            ScanMethod(owner, method.Module, Decode(il), result);
        }
        return result;
    }

    // Prints a method's IL, one instruction a line, with fields, methods and branch targets named, so
    // vanilla's AI (fire rates, cooldowns) can be read without a decompiler: --il Terraria.Projectile AI_062.
    public static void Dump(Type owner, string methodName)
    {
        const BindingFlags all = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        foreach (var method in owner.GetMethods(all).Where(m => m.Name == methodName))
        {
            byte[] il = method.GetMethodBody()?.GetILAsByteArray();
            if (il == null) continue;
            Console.WriteLine($"// {owner.FullName}.{method.Name}({string.Join(", ", method.GetParameters().Select(p => p.ParameterType.Name))})");
            foreach (var ins in Decode(il))
            {
                string operand = "";
                if (ins.Targets.Length > 0) operand = string.Join(",", ins.Targets.Select(t => $"IL_{t:X4}"));
                else if (ins.HasInt || ins.HasReal) operand = ConstText(ins);
                else if (ins.Op.OperandType == OperandType.InlineField)
                    try { var f = method.Module.ResolveField(ins.Token); operand = $"{f.DeclaringType?.Name}.{f.Name}"; } catch { operand = $"field {ins.Token:X8}"; }
                else if (ins.Op.OperandType == OperandType.InlineMethod)
                    try { var m = method.Module.ResolveMethod(ins.Token); operand = $"{m.DeclaringType?.Name}.{m.Name}"; } catch { operand = $"method {ins.Token:X8}"; }
                else if (ins.Op.OperandType is OperandType.ShortInlineVar or OperandType.InlineVar) operand = ins.Int.ToString(CultureInfo.InvariantCulture);
                Console.WriteLine($"IL_{ins.Offset:X4}: {ins.Op.Name} {operand}");
            }
        }
    }

    static List<Ins> Decode(byte[] il)
    {
        var list = new List<Ins>();
        int p = 0;
        while (p < il.Length)
        {
            var ins = new Ins { Offset = p };
            short code = il[p] == 0xFE ? (short)(0xFE00 | il[p + 1]) : il[p];
            p += il[p] == 0xFE ? 2 : 1;
            ins.Op = Codes[code];
            switch (ins.Op.OperandType)
            {
                case OperandType.InlineNone: break;
                case OperandType.ShortInlineBrTarget: ins.Targets = new[] { p + 1 + (sbyte)il[p] }; p += 1; break;
                case OperandType.ShortInlineI: ins.Int = (sbyte)il[p]; ins.HasInt = true; p += 1; break;
                case OperandType.ShortInlineVar: ins.Int = il[p]; p += 1; break;
                case OperandType.InlineVar: ins.Int = BitConverter.ToUInt16(il, p); p += 2; break;
                case OperandType.InlineBrTarget: ins.Targets = new[] { p + 4 + BitConverter.ToInt32(il, p) }; p += 4; break;
                case OperandType.InlineI: ins.Int = BitConverter.ToInt32(il, p); ins.HasInt = true; p += 4; break;
                case OperandType.ShortInlineR: ins.Real = BitConverter.ToSingle(il, p); ins.HasReal = true; p += 4; break;
                case OperandType.InlineI8: ins.Int = BitConverter.ToInt64(il, p); ins.HasInt = true; p += 8; break;
                case OperandType.InlineR: ins.Real = BitConverter.ToDouble(il, p); ins.HasReal = true; p += 8; break;
                case OperandType.InlineSwitch:
                    int n = BitConverter.ToInt32(il, p); p += 4;
                    int end = p + 4 * n;
                    ins.Targets = new int[n];
                    for (int i = 0; i < n; i++) ins.Targets[i] = end + BitConverter.ToInt32(il, p + 4 * i);
                    p = end;
                    break;
                default: ins.Token = BitConverter.ToInt32(il, p); p += 4; break; // field, method, type, string, sig, tok
            }
            // ldc.i4.m1 .. ldc.i4.8 carry their value in the opcode
            string name = ins.Op.Name;
            if (name.StartsWith("ldc.i4.", StringComparison.Ordinal) && name != "ldc.i4.s")
            {
                ins.Int = name == "ldc.i4.m1" ? -1 : int.Parse(name.Substring(7), CultureInfo.InvariantCulture);
                ins.HasInt = true;
            }
            ins.Next = p;
            list.Add(ins);
        }
        return list;
    }

    static int? LocalIndex(Ins ins, string prefix)
    {
        string n = ins.Op.Name;
        if (!n.StartsWith(prefix, StringComparison.Ordinal)) return null;
        if (n.Length == prefix.Length + 2 && char.IsDigit(n[^1])) return n[^1] - '0'; // stloc.0 / ldloc.3
        if (n == prefix || n == prefix + ".s") return (int)ins.Int;
        return null;
    }

    static bool IsConst(Ins ins) => ins.Op.Name.StartsWith("ldc.", StringComparison.Ordinal);

    static string ConstText(Ins ins) => ins.HasReal
        ? ins.Real.ToString("0.###", CultureInfo.InvariantCulture)
        : ins.Int.ToString(CultureInfo.InvariantCulture);

    static void ScanMethod(Type owner, Module module, List<Ins> code, Dictionary<int, SortedDictionary<string, string>> result)
    {
        // Where the item/projectile type is loaded: the "type" argument, this.type, or a local copied from them.
        var typeLocals = new HashSet<int>();
        bool IsTypeField(Ins ins)
        {
            if (ins.Op != OpCodes.Ldfld) return false;
            try { var f = module.ResolveField(ins.Token); return f.Name == "type" && f.DeclaringType == owner; } catch { return false; }
        }
        bool IsTypeSource(Ins ins) => ins.Op == OpCodes.Ldarg_1 || IsTypeField(ins)
            || (LocalIndex(ins, "ldloc") is int l && typeLocals.Contains(l));
        for (int i = 0; i + 1 < code.Count; i++)
            if ((code[i].Op == OpCodes.Ldarg_1 || IsTypeField(code[i])) && LocalIndex(code[i + 1], "stloc") is int l)
                typeLocals.Add(l);

        // Block starts: offset -> the type values whose block begins there.
        var starts = new Dictionary<int, List<int>>();
        void Mark(int offset, long id)
        {
            if (!starts.TryGetValue(offset, out var ids)) starts[offset] = ids = new List<int>();
            ids.Add((int)id);
        }
        for (int i = 0; i + 2 < code.Count; i++)
        {
            if (!IsTypeSource(code[i])) continue;
            var a = code[i + 1];
            var b = code[i + 2];
            if (a.HasInt && a.Op.Name.StartsWith("ldc.i4", StringComparison.Ordinal))
            {
                string br = b.Op.Name;
                if (br == "bne.un" || br == "bne.un.s") Mark(b.Next, a.Int);
                else if (br == "beq" || br == "beq.s") Mark(b.Targets[0], a.Int);
                else if (br == "sub" && i + 3 < code.Count && code[i + 3].Op == OpCodes.Switch)
                    MarkSwitch(code, i + 3, a.Int, Mark);
            }
            else if (a.Op == OpCodes.Switch) MarkSwitch(code, i + 1, 0, Mark);
        }

        // Walk the method: every stfld of the owner's fields inside a type block is that type's value.
        List<int> current = null;
        for (int i = 0; i < code.Count; i++)
        {
            var ins = code[i];
            if (starts.TryGetValue(ins.Offset, out var ids)) current = ids;
            if (current == null) continue;
            string key = null, value = null;
            if (ins.Op == OpCodes.Stfld)
            {
                FieldInfo f;
                try { f = module.ResolveField(ins.Token); } catch { continue; }
                if (f.DeclaringType != owner) continue;
                key = f.Name;
                value = i > 0 && IsConst(code[i - 1]) ? ConstText(code[i - 1]) : "?";
            }
            else if (ins.Op == OpCodes.Call || ins.Op == OpCodes.Callvirt)
            {
                MethodBase m;
                try { m = module.ResolveMethod(ins.Token); } catch { continue; }
                if (m.DeclaringType != owner || !m.Name.StartsWith("DefaultTo", StringComparison.Ordinal)) continue;
                int count = m.GetParameters().Length;
                var args = new List<string>();
                for (int k = i - count; k < i; k++) args.Add(k >= 0 && IsConst(code[k]) ? ConstText(code[k]) : "?");
                key = m.Name;
                value = "(" + string.Join(" ", args) + ")";
            }
            if (key == null) continue;
            foreach (int id in current)
            {
                if (!result.TryGetValue(id, out var fields)) result[id] = fields = new SortedDictionary<string, string>(StringComparer.Ordinal);
                // A field written twice in one block shows both, in order ("8>6"), so nothing is hidden.
                if (!fields.TryGetValue(key, out var had)) fields[key] = value;
                else if (value != "?" && had != value) fields[key] = had == "?" ? value : had + ">" + value;
            }
        }
    }

    static void MarkSwitch(List<Ins> code, int at, long first, Action<int, long> mark)
    {
        var sw = code[at];
        // Roslyn fills the gaps of a switch with its default label, which the br after the switch also takes.
        int? fallback = at + 1 < code.Count && code[at + 1].Op.FlowControl == FlowControl.Branch ? code[at + 1].Targets[0] : null;
        for (int j = 0; j < sw.Targets.Length; j++)
            if (sw.Targets[j] != fallback) mark(sw.Targets[j], first + j);
    }
}
