using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ETERNIA;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Progression;

namespace Eternia.Content.Globals
{
    // What the Gunslinger's WEAK POINTS did to a foe, and how they are drawn on it (2026-10-07, the
    // Gunslinger pass; the rules and numbers are WeakPointRules', the points WeakPointProfiles').
    //
    // A point that acted SCARS: it closes on this foe for everyone. The verbs live here as timers
    // every machine keeps -- the server runs the foe's AI (the freeze, the slow, the cut projectiles)
    // and every client deals its own damage (the shattered defense and the exposure), so the owner of
    // the bullet applies the verb at once and tells the server, which applies it and relays it (the
    // bleed's way, BleedGlobalNPC). The drawing is the Gunslinger's alone.
    //
    // A boss never freezes and never loses its AI: Interrupt cuts the projectiles of the part it hit
    // -- its volley -- once every twenty seconds a part, for everyone. Only an Eternia boss's own
    // windows (IWeakPointBoss: the Prototypes' Core Vent) reach into its AI.
    public class WeakPointGlobalNPC : GlobalNPC
    {
        public override bool InstancePerEntity => true;

        public readonly int[] Scar = new int[WeakPointRules.MaxSpots];
        public readonly int[] ScarTotal = new int[WeakPointRules.MaxSpots];

        public int Shatter;
        public float ShatterShare;
        public int Freeze;
        public int Cut;            // the projectiles it spawns are cut (Interrupt, Disarm)
        public int Cripple;
        public float CrippleSlow;
        public int Expose;
        public float ExposeBonus;
        public int Broken;         // a COUNTERSHOT's aftermath
        public float BrokenShare;
        public int Window;         // Weak Point III: its attack points are open (ticks left)
        public int BossRest;       // a boss part: ticks before Interrupt reaches it again

        // --- The foe's side ----------------------------------------------------------------------

        public override bool PreAI(NPC npc)
        {
            bool boss = WeakPointProfiles.IsBossLike(npc);

            // Interrupted or broken: it stands where it is (gravity still pulls it; a flier hangs).
            if (!boss && (Freeze > 0 || Broken > 0))
            {
                npc.velocity.X *= 0.8f;

                if (npc.noGravity)
                {
                    npc.velocity.Y *= 0.8f;
                }

                Tick();
                return false;
            }

            return true;
        }

        public override void PostAI(NPC npc)
        {
            if (Cripple > 0)
            {
                // Taken off before the move: what it covers this tick is (1 - slow) of its speed.
                npc.position -= npc.velocity * CrippleSlow;

                if (npc.noGravity && !WeakPointProfiles.IsBossLike(npc))
                {
                    npc.velocity.Y += WeakPointRules.CrippleSink;
                }
            }

            Tick();
        }

        // Once a tick, whether the AI ran or not (PreAI ticks a frozen foe itself).
        private uint lastTick;

        private void Tick()
        {
            if (lastTick == Main.GameUpdateCount)
            {
                return;
            }

            lastTick = Main.GameUpdateCount;

            for (int i = 0; i < Scar.Length; i++)
            {
                if (Scar[i] > 0)
                {
                    Scar[i]--;
                }
            }

            if (Shatter > 0) Shatter--;
            if (Freeze > 0) Freeze--;
            if (Cut > 0) Cut--;
            if (Cripple > 0) Cripple--;
            if (Expose > 0) Expose--;
            if (Broken > 0) Broken--;
            if (Window > 0) Window--;
            if (BossRest > 0) BossRest--;
        }

        public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
        {
            // Shattered and broken: every hit -- anyone's -- ignores part of its defense.
            if (Shatter > 0)
            {
                modifiers.ScalingArmorPenetration += ShatterShare;
            }

            if (Broken > 0)
            {
                modifiers.ScalingArmorPenetration += BrokenShare;
            }

            // Exposed: it takes more from everyone (never stacked: one timer, one bonus).
            if (Expose > 0)
            {
                modifiers.FinalDamage *= 1f + ExposeBonus;
            }
        }

        public override void DrawEffects(NPC npc, ref Color drawColor)
        {
            if (Broken > 0)
            {
                drawColor = Color.Lerp(drawColor, new Color(255, 120, 90), 0.45f);
            }
            else if (Freeze > 0)
            {
                drawColor = Color.Lerp(drawColor, ColorOf(WeakVerb.Interrupt), 0.35f);
            }

            if (Main.rand.NextBool(7))
            {
                WeakVerb? shown = Shatter > 0 ? WeakVerb.Shatter
                    : Cripple > 0 ? WeakVerb.Cripple
                    : Cut > 0 ? WeakVerb.Disarm
                    : Expose > 0 ? WeakVerb.Expose
                    : null;

                if (shown is WeakVerb verb)
                {
                    Dust dust = Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.TintableDustLighted, 0f, -1f, 120, ColorOf(verb), 0.9f);
                    dust.noGravity = true;
                    dust.velocity *= 0.4f;
                }
            }
        }

        // --- What a point is, for a viewer -------------------------------------------------------

        // Can this point be shot now, by a Gunslinger standing at `viewer`? windowLeft is the ticks
        // left in its window (0 when it has none or it is closed).
        public bool Available(NPC npc, int index, in WeakSpot spot, Vector2 viewer, int tier, out int windowLeft)
        {
            windowLeft = 0;

            if (spot.MinTier > tier || index >= Scar.Length || Scar[index] > 0)
            {
                return false;
            }

            switch (spot.When)
            {
                case SpotWhen.Behind:
                    int facing = npc.direction == 0 ? 1 : npc.direction;

                    if ((npc.Center.X - viewer.X) * facing <= 0f)
                    {
                        return false;
                    }

                    break;
                case SpotWhen.Airborne:
                    if (System.Math.Abs(npc.velocity.Y) < 0.1f)
                    {
                        return false;
                    }

                    break;
                case SpotWhen.Wounded:
                    if (npc.life >= npc.lifeMax / 2)
                    {
                        return false;
                    }

                    break;
            }

            // Weak Point II's layers: this one shows while the point that hides it heals.
            if (spot.RevealedBy >= 0 && (spot.RevealedBy >= Scar.Length || Scar[spot.RevealedBy] <= 0))
            {
                return false;
            }

            if (spot.Window)
            {
                // An Eternia boss's own window: open at every tier, by its own clock.
                if (npc.ModNPC is IWeakPointBoss authored)
                {
                    if (!authored.WindowOpen(index, out windowLeft))
                    {
                        return false;
                    }
                }
                // Weak Point III: an attack point opens only when the foe shoots.
                else if (tier >= WeakPointRules.TierThree)
                {
                    if (Window <= 0)
                    {
                        return false;
                    }

                    windowLeft = Window;
                }
            }

            // A boss part waits out its rest before Interrupt reaches it again.
            if (spot.Verb == WeakVerb.Interrupt && BossRest > 0 && WeakPointProfiles.IsBossLike(npc))
            {
                return false;
            }

            return true;
        }

        // A foe of this NPC shot: its attack points open (Weak Point III), if they were closed -- a
        // window runs its whole length, so its ring can reach the point.
        public void OpenWindow()
        {
            if (Window <= 0)
            {
                Window = WeakPointRules.WindowTicks;
            }
        }

        // --- A point acted -------------------------------------------------------------------------

        public const byte FlagCountershot = 1;
        public const byte FlagPointBlank = 2;
        public const byte FlagHighNoon = 4;     // High Noon: BROKEN holds a second longer

        // Apply a verb: the timers (every machine), the window's owner (where the AI runs), the word
        // and the sparks (every screen). `power` is the verb's strength (Shatter's share, Cripple's
        // slow, Expose's bonus) -- capped here for a boss.
        public void Apply(NPC npc, int index, WeakVerb verb, int ticks, float power, int scarTicks, byte flags)
        {
            bool boss = WeakPointProfiles.IsBossLike(npc);
            bool countershot = (flags & FlagCountershot) != 0;

            if (index >= 0 && index < Scar.Length)
            {
                Scar[index] = scarTicks;
                ScarTotal[index] = scarTicks;
            }

            switch (verb)
            {
                case WeakVerb.Shatter:
                    Shatter = System.Math.Max(Shatter, boss ? System.Math.Min(ticks, WeakPointRules.BossShatterTicks) : ticks);
                    ShatterShare = boss ? System.Math.Min(power, WeakPointRules.BossShatterShare) : power;
                    break;
                case WeakVerb.Interrupt:
                    if (boss)
                    {
                        Cut = System.Math.Max(Cut, WeakPointRules.BossInterruptCut);
                        BossRest = WeakPointRules.BossInterruptRest;
                    }
                    else
                    {
                        Freeze = System.Math.Max(Freeze, ticks);
                        Cut = System.Math.Max(Cut, ticks + 15);
                    }

                    break;
                case WeakVerb.Cripple:
                    Cripple = System.Math.Max(Cripple, boss ? System.Math.Min(ticks, WeakPointRules.BossCrippleTicks) : ticks);
                    CrippleSlow = boss ? System.Math.Min(power, WeakPointRules.BossCrippleSlow) : power;
                    break;
                case WeakVerb.Disarm:
                    if (!boss)
                    {
                        Cut = System.Math.Max(Cut, ticks);
                    }

                    break;
                case WeakVerb.Expose:
                    Expose = System.Math.Max(Expose, ticks);
                    ExposeBonus = boss ? System.Math.Min(power, WeakPointRules.BossExposeBonus) : power;
                    break;
            }

            if (countershot)
            {
                Broken = (boss ? WeakPointRules.BossBrokenTicks : WeakPointRules.BrokenTicks) +
                    ((flags & FlagHighNoon) != 0 ? WeakPointRules.HighNoonBrokenTicks : 0);
                BrokenShare = boss ? WeakPointRules.BossBrokenShare : 1f;
                Window = 0;

                if (Main.netMode != NetmodeID.MultiplayerClient)
                {
                    WeakPointGlobalProjectile.CutInFlight(npc.whoAmI);
                }
            }

            // An Eternia boss's window: its AI answers (where the AI runs).
            if (Main.netMode != NetmodeID.MultiplayerClient &&
                npc.ModNPC is IWeakPointBoss authored &&
                index >= 0 && index < authored.WeakSpots.Length && authored.WeakSpots[index].Window)
            {
                authored.OnWindowHit(index, countershot);
            }

            if (Main.netMode != NetmodeID.Server)
            {
                Show(npc, index, verb, flags);
            }
        }

        // The point breaks into shards of its colour, the glass rings, and the word rises.
        private static void Show(NPC npc, int index, WeakVerb verb, byte flags)
        {
            WeakSpot[] spots = WeakPointProfiles.For(npc);
            Vector2 at = index >= 0 && index < spots.Length ? WeakPointProfiles.WorldPosition(npc, spots[index]) : npc.Center;
            Color color = ColorOf(verb);
            bool countershot = (flags & FlagCountershot) != 0;

            ParticleBursts.Sparks(at, color, countershot ? 22 : 12, countershot ? 8f : 5f, 18);
            ParticleBursts.Flash(at, color, 1, countershot ? 4 : 2, 10);

            SoundEngine.PlaySound(SoundID.Shatter with { Volume = 0.45f, Pitch = 0.5f }, at);
            SoundEngine.PlaySound(SoundID.Tink with { Volume = 0.7f, Pitch = 0.3f }, at);

            string word = countershot ? "COUNTERSHOT!"
                : (flags & FlagPointBlank) != 0 ? "POINT BLANK! " + WeakPointRules.Word(verb)
                : WeakPointRules.Word(verb);

            CombatText.NewText(npc.Hitbox, countershot ? new Color(255, 215, 90) : color, word, countershot);
        }

        // --- Multiplayer: the owner's hit, applied by the server and on every screen ---------------

        public static void Send(Mod mod, NPC npc, int index, WeakVerb verb, int ticks, float power, int scarTicks, byte flags, int ignoreClient)
        {
            ModPacket packet = mod.GetPacket();
            packet.Write((byte)EterniaMessageType.WeakPoint);
            packet.Write((short)npc.whoAmI);
            packet.Write((byte)index);
            packet.Write((byte)verb);
            packet.Write(ticks);
            packet.Write(power);
            packet.Write(scarTicks);
            packet.Write(flags);
            packet.Send(-1, ignoreClient);
        }

        public static void Receive(Mod mod, System.IO.BinaryReader reader, int whoAmI)
        {
            int target = reader.ReadInt16();
            int index = reader.ReadByte();
            WeakVerb verb = (WeakVerb)reader.ReadByte();
            int ticks = reader.ReadInt32();
            float power = reader.ReadSingle();
            int scarTicks = reader.ReadInt32();
            byte flags = reader.ReadByte();

            if (target < 0 || target >= Main.maxNPCs || !Main.npc[target].active)
            {
                return;
            }

            NPC npc = Main.npc[target];
            WeakSpot[] spots = WeakPointProfiles.For(npc);

            // The server trusts a point only if the foe has it, with that verb.
            if (index >= spots.Length || spots[index].Verb != verb)
            {
                return;
            }

            ticks = System.Math.Clamp(ticks, 1, 900);
            scarTicks = System.Math.Clamp(scarTicks, WeakPointRules.MinScarTicks, 900);
            power = System.Math.Clamp(power, 0f, 1f);

            npc.GetGlobalNPC<WeakPointGlobalNPC>().Apply(npc, index, verb, ticks, power, scarTicks, flags);

            if (Main.netMode == NetmodeID.Server)
            {
                Send(mod, npc, index, verb, ticks, power, scarTicks, flags, ignoreClient: whoAmI);
            }
        }

        // --- The drawing: on the foe, on the Gunslinger's screen alone -----------------------------

        public static Color ColorOf(WeakVerb verb)
        {
            return verb switch
            {
                WeakVerb.Shatter => new Color(255, 205, 60),
                WeakVerb.Interrupt => new Color(90, 170, 255),
                WeakVerb.Cripple => new Color(110, 220, 110),
                WeakVerb.Disarm => new Color(255, 145, 50),
                WeakVerb.Expose => new Color(255, 70, 70),
                _ => new Color(190, 110, 255)
            };
        }

        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            Player player = Main.LocalPlayer;
            var gunslinger = player.GetModPlayer<GunslingerPlayer>();

            if (!gunslinger.IsActiveGunslinger() || !npc.active || Vector2.Distance(player.Center, npc.Center) > WeakPointRules.CalledRange)
            {
                return;
            }

            WeakSpot[] spots = WeakPointProfiles.For(npc);
            int tier = MechanicTier.Current();
            float time = Main.GlobalTimeWrappedHourly;

            for (int i = 0; i < spots.Length && i < Scar.Length; i++)
            {
                WeakSpot spot = spots[i];

                if (spot.MinTier > tier)
                {
                    continue;
                }

                Vector2 at = WeakPointProfiles.WorldPosition(npc, spot) - screenPos;
                int half = System.Math.Clamp((int)(spot.Radius * gunslinger.SpotRadiusMult / 2f), 6, 14);

                // Scarred: a small grey rhombus that grows back.
                if (Scar[i] > 0)
                {
                    float heal = 1f - Scar[i] / (float)System.Math.Max(1, ScarTotal[i]);
                    DrawRhombus(spriteBatch, at, System.Math.Max(3, (int)(half * (0.45f + 0.55f * heal))), new Color(150, 150, 160) * 0.45f, false);
                    continue;
                }

                if (!Available(npc, i, spot, player.Center, tier, out int windowLeft))
                {
                    // A boss part at rest: the same grey, filling as the rest runs out.
                    if (spot.Verb == WeakVerb.Interrupt && BossRest > 0 && WeakPointProfiles.IsBossLike(npc))
                    {
                        float back = 1f - BossRest / (float)WeakPointRules.BossInterruptRest;
                        DrawRhombus(spriteBatch, at, System.Math.Max(3, (int)(half * (0.45f + 0.55f * back))), new Color(150, 150, 160) * 0.45f, false);
                    }

                    continue;
                }

                Color color = ColorOf(spot.Verb);
                bool bright = WeakPointSight.IsBright(npc.whoAmI, i);
                bool called = gunslinger.CalledNpc == npc.whoAmI && gunslinger.CalledSpot == i && gunslinger.CalledTimer > 0;

                if (!bright && !called)
                {
                    // Far from the cursor: a faint dot of its colour.
                    spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)at.X - 2, (int)at.Y - 2, 4, 4), color * 0.35f);
                    continue;
                }

                float pulse = 0.8f + 0.2f * (float)System.Math.Sin(time * 6f + i);
                DrawRhombus(spriteBatch, at, half, color * pulse, true);
                DrawGlyph(spriteBatch, at, spot.Verb, color * pulse);

                // A window: the ring closes on the point; gold as it touches (the COUNTERSHOT).
                if (windowLeft > 0)
                {
                    bool contra = tier >= WeakPointRules.TierThree && WeakPointRules.IsCountershot(windowLeft, gunslinger.ContraTicks);
                    float radius = half * 2f + 4f + windowLeft / (float)WeakPointRules.WindowTicks * 44f;
                    DrawRing(spriteBatch, at, radius, contra ? new Color(255, 215, 90) : Color.White * 0.85f);
                }

                // The called shot's point: a white rhombus around it.
                if (called)
                {
                    DrawRhombus(spriteBatch, at, half + 4, Color.White * (0.6f + 0.4f * (float)System.Math.Sin(time * 12f)), false);
                }
            }
        }

        // A rhombus of art pixels (two screen pixels each: Eternia's 2x), with a tick past each of its
        // four corners -- an old gun sight.
        private static void DrawRhombus(SpriteBatch spriteBatch, Vector2 at, int half, Color color, bool ticks)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            int cx = (int)at.X;
            int cy = (int)at.Y;

            for (int x = -half; x <= half; x++)
            {
                int y = half - System.Math.Abs(x);
                spriteBatch.Draw(pixel, new Rectangle(cx + x * 2 - 1, cy + y * 2 - 1, 2, 2), color);

                if (y != 0)
                {
                    spriteBatch.Draw(pixel, new Rectangle(cx + x * 2 - 1, cy - y * 2 - 1, 2, 2), color);
                }
            }

            if (!ticks)
            {
                return;
            }

            for (int step = 2; step <= 3; step++)
            {
                int d = (half + step) * 2;
                spriteBatch.Draw(pixel, new Rectangle(cx + d - 1, cy - 1, 2, 2), color);
                spriteBatch.Draw(pixel, new Rectangle(cx - d - 1, cy - 1, 2, 2), color);
                spriteBatch.Draw(pixel, new Rectangle(cx - 1, cy + d - 1, 2, 2), color);
                spriteBatch.Draw(pixel, new Rectangle(cx - 1, cy - d - 1, 2, 2), color);
            }
        }

        // The verb's five-by-five shape inside the rhombus.
        private static void DrawGlyph(SpriteBatch spriteBatch, Vector2 at, WeakVerb verb, Color color)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            string[] rows = WeakPointRules.Glyph(verb);

            for (int y = 0; y < rows.Length; y++)
            {
                for (int x = 0; x < rows[y].Length; x++)
                {
                    if (rows[y][x] == '#')
                    {
                        spriteBatch.Draw(pixel, new Rectangle((int)at.X + (x - 2) * 2 - 1, (int)at.Y + (y - 2) * 2 - 1, 2, 2), color);
                    }
                }
            }
        }

        // A ring of art-pixel dots.
        private static void DrawRing(SpriteBatch spriteBatch, Vector2 at, float radius, Color color)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            int dots = System.Math.Clamp((int)(radius / 2.5f), 16, 48);

            for (int i = 0; i < dots; i++)
            {
                Vector2 p = at + (MathHelper.TwoPi * i / dots).ToRotationVector2() * radius;
                spriteBatch.Draw(pixel, new Rectangle((int)p.X - 1, (int)p.Y - 1, 2, 2), color);
            }
        }
    }

    // Which points shine: the six nearest the cursor, for the local Gunslinger -- the rest are faint
    // dots, so a crowded event does not turn into a field of sights.
    public class WeakPointSight : ModSystem
    {
        public const int Bright = 6;

        private static readonly HashSet<int> bright = new HashSet<int>();
        private static readonly List<(float Distance, int Key)> candidates = new List<(float, int)>();

        public static bool IsBright(int npc, int spot) => bright.Contains(npc * WeakPointRules.MaxSpots + spot);

        public override void PostUpdateNPCs()
        {
            bright.Clear();

            if (Main.dedServ)
            {
                return;
            }

            Player player = Main.LocalPlayer;

            if (!player.active || !player.GetModPlayer<GunslingerPlayer>().IsActiveGunslinger())
            {
                return;
            }

            int tier = MechanicTier.Current();
            candidates.Clear();

            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (Vector2.Distance(player.Center, npc.Center) > WeakPointRules.CalledRange)
                {
                    continue;
                }

                WeakSpot[] spots = WeakPointProfiles.For(npc);

                if (spots.Length == 0)
                {
                    continue;
                }

                var state = npc.GetGlobalNPC<WeakPointGlobalNPC>();

                for (int i = 0; i < spots.Length && i < WeakPointRules.MaxSpots; i++)
                {
                    if (state.Available(npc, i, spots[i], player.Center, tier, out _))
                    {
                        float d = Vector2.Distance(Main.MouseWorld, WeakPointProfiles.WorldPosition(npc, spots[i]));
                        candidates.Add((d, npc.whoAmI * WeakPointRules.MaxSpots + i));
                    }
                }
            }

            candidates.Sort((a, b) => a.Distance.CompareTo(b.Distance));

            for (int i = 0; i < candidates.Count && i < Bright; i++)
            {
                bright.Add(candidates[i].Key);
            }
        }

        public override void OnWorldUnload()
        {
            bright.Clear();
            candidates.Clear();
        }
    }
}
