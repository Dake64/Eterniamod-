using System.IO;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Bosses;

namespace Eternia.Content.NPCs.Bosses
{
    // PROTOTYPE-01 AS A SUMMONER: THE VESSEL OF THE WHIP (D-070, 2026-12-18; docs/prototype01-forms.md
    // section 6). Woken by a Summoner, the vessel copies it: a tamer of bone in a long heavy coat, a
    // high collar of bone spikes behind its skull, its far hand raised with a rune burning in the palm
    // -- and its CHEST A CAGE, ribs of bone round the core, the souls of its creatures glinting
    // between the bars. Out of the cage and out of the ground come its pack; in its near hand, a whip
    // of its own chain with a hook of bone (D-056: it never loses its chains). It waits at middle
    // distance and lets its pack fight, closing in only to lash.
    //
    //   * PACK: it raises its hand and the cage blazes; 2 / 3 / 4 circles of runes open on the ground
    //     at your sides and a hound of bone climbs out of each (PrototypeBoneHound). Never more than 6.
    //   * SWARM: the cage opens and 4 / 6 / 8 wings of bone stream out of it and circle you; one by
    //     one they whiten and dive through you (PrototypeBoneWing).
    //   * LASH: it closes in, winds the whip back over its head (the hook glints) and cracks it
    //     forward. 1 / 2 / 3 lashes. From phase 2 every crack spurs its hounds: the living ones leap
    //     at you.
    //   * TOTEM (phase 2+): it whips the ground and a totem of bone (two in phase 3) bursts out of it
    //     near you and shoots at you (PrototypeBoneTotem). Never more than 3.
    //   * THE HOOK (phase 2+, D-079): a line marks its way, then the whip flies out along it as straight as a
    //     spear and bites the ground behind you; the vessel hauls itself in along its own chain, right through
    //     where you stood, and its pack leaps as it lands.
    //   * THE CAGE (phase 3, D-079): it whirls the whip over its head and a ring of ribs opens round you, still
    //     at first, with one way out (its two ribs burn white); the ring closes. Three, the way out on the
    //     other side each time.
    //   * the shared CORE VENT (phase 3), the whip hanging.
    //   * LEGION (phase 3): it rises and the cage opens wide -- three waves, each a hound from either
    //     side of the screen and two wings -- and it ends with a crack.
    //
    // Its body is a skeleton of pieces (PrototypeRig). The whip is drawn here, a link at a time, from its
    // handle to its hook (tools/prototype/summoner.js: "Prototype01_SummonerHandle", "_SummonerHook"): each
    // link points the way the arm pointed a little earlier (the further out, the longer ago), so the whip
    // trails the arm, then snaps -- and at rest it hangs. The arm's angles are remembered every tick on every
    // machine from the synced action, step and timer, so every client sees the same whip;
    // PrototypeBladeStrike hurts along its outer half while a crack is live, and along all of it thrown.
    public class PrototypeSummonerForm : PrototypeForm
    {
        public PrototypeSummonerForm(PrototypeBoss boss) : base(boss)
        {
            Rig = new PrototypeRig(boss, Sheet, new PrototypeRig.Pose(14f, -4f, -58f, 40f, -18f, 52f, 40f, -22f, -2f, -40f));
        }

        public override string Sheet => "Prototype01_Summoner";

        public const int Pack = 0;
        public const int Swarm = 1;
        public const int Lash = 2;
        public const int Totem = 3;
        public const int Legion = 4;
        public const int Hook = 5;
        public const int Cage = 6;

        // Damage before the boss's own scale (01: 0.75) and the Expert / Master step. The shared
        // fight's shots sit between 22 and 30; the other forms' between 16 and 36.
        private const int WhipDamage = 26;
        private const int HoundDamage = 18;
        private const int WingDamage = 18;
        private const int TotemDamage = 16;
        private const int RibDamage = 24;

        // How many of its creatures may be out at once (server: it counts before it calls more).
        public const int MaxHounds = 6;
        public const int MaxTotems = 3;

        // --- The whip's geometry (texture px; tools/prototype/summoner.js draws to it) ---------------------
        public const float ArmLength = 68f;       // shoulder to the fist
        public const float HandleOut = 32f;       // the fist to the handle's end, where the chain is tied

        // The pivots in the textures (each on its frame's middle row, so a flip keeps it).
        public static readonly Vector2 HandlePivot = new Vector2(24f, 16f);
        public static readonly Vector2 HookPivot = new Vector2(8f, 26f);

        // The whip: so many links, each so long; the further out a link, the longer ago the arm
        // pointed its way (Lag ticks a link).
        public const int Links = 16;
        public const float LinkLength = 14f;
        private const float Lag = 0.55f;
        private const float EdgeWidth = 16f;

        // --- Synced: what an attack locked in (SendExtraAI) -------------------------------------
        private Vector2 bite;     // the Hook: where it bites

        // --- The pose, on every machine (visual) ------------------------------------------------
        private float arm = MathHelper.ToRadians(60f);   // the whip arm's angle in facing space
        private float droop = 1f;                        // how much the whip hangs (1) or flies (0)
        private float cageOpen;                          // how wide the cage burns (0 to 1)
        private readonly float[] past = new float[40];   // the arm's angle, one a tick, newest first
        private readonly Vector2[] whip = new Vector2[Links + 1];
        private bool live;

        private static float D(float degrees) => MathHelper.ToRadians(degrees);

        private static float EaseOut(float k) => 1f - (1f - k) * (1f - k) * (1f - k);

        private static float EaseIn(float k) => k * k;

        private int Facing => NPC.spriteDirection == 1 ? 1 : -1;

        // An angle in facing space (0 straight ahead, negative up) as a world angle.
        private float World(float facing) => Facing == 1 ? facing : MathHelper.Pi - facing;

        private bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        // Whom its creatures hunt (the boss's target), and whether they burn (phase 3).
        private float Prey => NPC.target + (Boss.Phase >= 3 ? 256f : 0f);

        // Its phrases (D-079): in every one the pack comes first and the whip finishes. Phase 2 adds the totem and
        // the Hook; phase 3 opens with the Cage and closes with the Legion and its core bare.
        private static readonly int[][] First =
        {
            new[] { FormAction(Pack), FormAction(Lash) },
            new[] { FormAction(Swarm), FormAction(Lash) },
            new[] { FormAction(Pack), FormAction(Swarm) },
        };

        private static readonly int[][] Second =
        {
            new[] { FormAction(Totem), FormAction(Hook) },
            new[] { FormAction(Pack), FormAction(Lash), FormAction(Swarm) },
            new[] { FormAction(Hook), FormAction(Totem), FormAction(Lash) },
        };

        private static readonly int[][] Third =
        {
            new[] { FormAction(Cage), FormAction(Lash) },
            new[] { FormAction(Pack), FormAction(Hook), FormAction(Swarm) },
            new[] { FormAction(Legion), FormAction(Hook), PrototypeBoss.CoreVentAction },
        };

        protected override int[][] Score(int phase) => phase == 1 ? First : phase == 2 ? Second : Third;

        // With no room for more of its creatures it uses the whip.
        protected override int Instead(int attack)
        {
            if (attack == FormAction(Pack) && Count(ModContent.ProjectileType<PrototypeBoneHound>()) >= MaxHounds - 1)
            {
                return FormAction(Lash);
            }

            if (attack == FormAction(Totem) && Count(ModContent.ProjectileType<PrototypeBoneTotem>()) >= MaxTotems)
            {
                return FormAction(Hook);
            }

            return attack;
        }

        // How many of a creature are out now.
        private static int Count(int type)
        {
            int n = 0;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.type == type)
                {
                    n++;
                }
            }

            return n;
        }

        // It waits at middle distance, a little above: its pack does the fighting.
        public override bool Reposition(Player player, int phase, out Vector2 anchor, out float speed, out int hover)
        {
            float side = Boss.Core.X < player.Center.X ? -1f : 1f;
            anchor = player.Center + new Vector2(side * 330f, -130f);
            speed = (phase == 3 ? 11f : phase == 2 ? 9.5f : 8f) * Boss.Speed;
            hover = phase == 3 ? 28 : phase == 2 ? 38 : 52;
            return true;
        }

        // A lash and a crack of the ground keep the side they began on.
        public override bool HoldsFacing =>
            Resting || (Boss.CurrentAction == FormAction(Hook) && Boss.Step >= 2) ||
            (Boss.CurrentAction == FormAction(Lash) && Boss.Step >= 1) ||
            Boss.CurrentAction == FormAction(Totem) ||
            (Boss.CurrentAction == FormAction(Legion) && Boss.Step == 2);

        public override void Act(int attack, Player player)
        {
            switch (attack)
            {
                case Pack: DoPack(player); break;
                case Swarm: DoSwarm(player); break;
                case Lash: DoLash(player); break;
                case Totem: DoTotem(player); break;
                case Legion: DoLegion(player); break;
                case Hook: DoHook(player); break;
                case Cage: DoCage(player); break;
                default: Boss.Done(); break;
            }
        }

        // ==========================================================================================
        // The attacks
        // ==========================================================================================

        private const int CallAt = 14;

        private void DoPack(Player player)
        {
            int t = Boss.ActionTimer;

            switch (Boss.Step)
            {
                case 0:
                    // It raises its hand and the cage blazes; the circles open at your sides.
                    NPC.velocity *= 0.85f;

                    if (t == 1)
                    {
                        CallSound();
                    }

                    if (t == CallAt && Server)
                    {
                        int n = Boss.Phase == 3 ? 4 : Boss.Phase == 2 ? 3 : 2;
                        float[] offsets = { -280f, 280f, -420f, 420f };

                        for (int i = 0; i < n; i++)
                        {
                            CallHound(player.Center.X + offsets[i], player.Center.Y);
                        }
                    }

                    if (t >= 30)
                    {
                        Boss.Next(1);
                    }

                    break;

                default:
                    // It lets them climb out.
                    NPC.velocity *= 0.9f;

                    if (t >= PrototypeBoneHound.EmergeTicks)
                    {
                        Boss.Done();
                    }

                    break;
            }
        }

        private int SwarmCount => Boss.Phase == 3 ? 8 : Boss.Phase == 2 ? 6 : 4;
        private int DiveGap => Boss.Phase == 3 ? 10 : Boss.Phase == 2 ? 12 : 14;
        private const int StreamEvery = 4;
        private const int FirstDive = 80;

        private void DoSwarm(Player player)
        {
            int t = Boss.ActionTimer;

            switch (Boss.Step)
            {
                case 0:
                    // Back and up, so the ring has room.
                    float side = Boss.Core.X < player.Center.X ? -1f : 1f;
                    Boss.Move(player.Center + new Vector2(side * 380f, -170f), 10f * Boss.Speed, 0.35f);

                    if (t == 1)
                    {
                        CallSound();
                    }

                    if (t >= 20)
                    {
                        Boss.Next(1);
                    }

                    break;

                case 1:
                    // The cage opens and they stream out of it, one every few ticks.
                    NPC.velocity *= 0.88f;

                    if (t % StreamEvery == 0 && t / StreamEvery < SwarmCount)
                    {
                        int i = t / StreamEvery;
                        SoundEngine.PlaySound(SoundID.Item44 with { Pitch = 0.4f + 0.05f * i, Volume = 0.35f }, CageWorld());

                        if (Server)
                        {
                            CallWing(i, SwarmCount, FirstDive - t + i * DiveGap);
                        }
                    }

                    if (t >= StreamEvery * SwarmCount + 20)
                    {
                        Boss.Next(2);
                    }

                    break;

                default:
                    NPC.velocity *= 0.9f;

                    if (t >= 20)
                    {
                        Boss.Done();
                    }

                    break;
            }
        }

        private int WindTicks => Boss.Phase == 3 ? 16 : Boss.Phase == 2 ? 22 : 28;
        private const int CrackTicks = 10;
        private const int RewindTicks = 14;
        private const int CrackAt = CrackTicks + 5;   // when the hook snaps through (the lag of the tip)

        private void DoLash(Player player)
        {
            int t = Boss.ActionTimer;

            switch (Boss.Step)
            {
                case 0:
                    // In to the whip's reach, a little above you.
                    float side = Boss.Core.X < player.Center.X ? -1f : 1f;
                    Boss.Move(player.Center + new Vector2(side * 170f, -40f), 11f * Boss.Speed, 0.4f);

                    if (t >= 22)
                    {
                        Boss.Next(1);
                    }

                    break;

                case 1:
                case 3:
                    // The whip goes back over its head; the hook glints before the crack.
                    NPC.velocity *= 0.85f;
                    int wind = Boss.Step == 1 ? WindTicks : RewindTicks;

                    if (t == 1)
                    {
                        SoundEngine.PlaySound(SoundID.Item152 with { Pitch = -0.5f, Volume = 0.7f }, Boss.Core);
                    }

                    if (t == wind - 8)
                    {
                        Glint();
                    }

                    if (t >= wind)
                    {
                        StartCrack();
                        Boss.Next(2);
                    }

                    break;

                case 2:
                    NPC.velocity *= 0.9f;

                    if (t == CrackAt)
                    {
                        Crack(Boss.Phase >= 2);
                    }

                    if (t >= CrackAt + 12)
                    {
                        Boss.Reps++;
                        Boss.Next(Boss.Reps < Boss.Phase ? 3 : 4);
                    }

                    break;

                default:
                    NPC.velocity *= 0.9f;

                    if (t >= 20)
                    {
                        Boss.Done();
                    }

                    break;
            }
        }

        private const int TotemWind = 20;
        private const int TotemSlam = 6;

        private void DoTotem(Player player)
        {
            int t = Boss.ActionTimer;

            switch (Boss.Step)
            {
                case 0:
                    // The whip goes back; the hook glints.
                    NPC.velocity *= 0.85f;

                    if (t == 1)
                    {
                        SoundEngine.PlaySound(SoundID.Item152 with { Pitch = -0.6f, Volume = 0.7f }, Boss.Core);
                    }

                    if (t == TotemWind - 8)
                    {
                        Glint();
                    }

                    if (t >= TotemWind)
                    {
                        Boss.Next(1);
                    }

                    break;

                case 1:
                    // It whips the ground, and the totems burst out of it near you.
                    NPC.velocity *= 0.85f;

                    if (t == TotemSlam)
                    {
                        Crack(false);

                        if (Server)
                        {
                            float away = Boss.Core.X < player.Center.X ? 1f : -1f;

                            if (Boss.Phase >= 3)
                            {
                                CallTotem(player.Center.X - 260f, player.Center.Y);
                                CallTotem(player.Center.X + 260f, player.Center.Y);
                            }
                            else
                            {
                                CallTotem(player.Center.X + away * 240f, player.Center.Y);
                            }
                        }
                    }

                    if (t >= 34)
                    {
                        Boss.Done();
                    }

                    break;

                default:
                    Boss.Done();
                    break;
            }
        }

        private const int Waves = 3;
        private const int WaveEvery = 40;

        private void DoLegion(Player player)
        {
            int t = Boss.ActionTimer;

            switch (Boss.Step)
            {
                case 0:
                    // It rises over you.
                    if (t == 1)
                    {
                        SoundEngine.PlaySound(SoundID.Roar with { Pitch = 0.2f }, Boss.Core);
                    }

                    Boss.Move(player.Center + new Vector2(0f, -320f), 10f * Boss.Speed, 0.35f);

                    if (t >= 30)
                    {
                        Boss.Next(1);
                    }

                    break;

                case 1:
                    // The cage opens wide: a hound from either side of the screen and two wings, three times.
                    Boss.Move(player.Center + new Vector2(0f, -320f), 6f * Boss.Speed, 0.2f);

                    if (t % WaveEvery == 2 && t / WaveEvery < Waves)
                    {
                        CallSound();

                        if (Server)
                        {
                            CallHound(player.Center.X - 460f, player.Center.Y);
                            CallHound(player.Center.X + 460f, player.Center.Y);
                            CallWing(0, 2, 60);
                            CallWing(1, 2, 60 + DiveGap);
                        }
                    }

                    if (t >= Waves * WaveEvery + 10)
                    {
                        Boss.Next(2);
                    }

                    break;

                case 2:
                    // And it ends with a crack: the pack leaps at you.
                    NPC.velocity *= 0.9f;

                    if (t == 1)
                    {
                        SoundEngine.PlaySound(SoundID.Item152 with { Pitch = -0.5f, Volume = 0.7f }, Boss.Core);
                    }

                    if (t == 10)
                    {
                        Glint();
                    }

                    if (t == 18 + CrackAt)
                    {
                        Crack(true);
                    }

                    if (t >= 18 + CrackAt + 16)
                    {
                        Boss.Done();
                    }

                    break;

                default:
                    Boss.Done();
                    break;
            }
        }

        // ---- the Hook -----------------------------------------------------------------------------------

        private int HookAim => Boss.Phase == 3 ? 14 : 20;
        private int HookLock => Boss.Phase == 3 ? 20 : 25;
        private const int HookFly = 8;            // from its hand to the bite
        private const int HookTaut = 14;          // the chain pulls tight
        private const float HookPast = 170f;      // how far past you it flies, if the ground does not stop it
        private const float HaulSpeed = 27f;
        private const int HaulTicks = 32;

        private void DoHook(Player player)
        {
            int t = Boss.ActionTimer;

            switch (Boss.Step)
            {
                case 0:
                {
                    float side = Boss.Core.X < player.Center.X ? -1f : 1f;
                    Boss.Move(player.Center + new Vector2(side * 390f, -70f), 11f * Boss.Speed, 0.4f);

                    if (t >= 24)
                    {
                        Boss.Next(1);
                    }

                    break;
                }

                case 1:
                    // The whip goes back; then the line locks: that is the way it will go.
                    NPC.velocity *= 0.82f;

                    if (t == 1)
                    {
                        SoundEngine.PlaySound(SoundID.Item152 with { Pitch = -0.7f, Volume = 0.7f }, Boss.Core);
                    }

                    if (t == HookAim)
                    {
                        if (Server)
                        {
                            bite = Bite(player);
                            Vector2 way = bite - Boss.Core;
                            Warn(Boss.Core, way.ToRotation(), way.Length(), HookLock);
                            NPC.netUpdate = true;
                        }

                        Glint();
                    }

                    if (t >= HookAim + HookLock)
                    {
                        SoundEngine.PlaySound(SoundID.Item153 with { Pitch = 0.2f }, Boss.Core);
                        Strike(HookFly + 8);
                        Boss.Next(2);
                    }

                    break;

                case 2:
                    NPC.velocity *= 0.8f;

                    if (t == HookFly)
                    {
                        SoundEngine.PlaySound(SoundID.Item89 with { Pitch = 0.2f, Volume = 0.6f }, bite);
                        SoundEngine.PlaySound(SoundID.Unlock with { Pitch = -0.4f }, bite);

                        if (!Main.dedServ)
                        {
                            ParticleBursts.Sparks(bite, Boss.Light, 14, 7f, 22);
                            ParticleBursts.Puff(bite, new Color(90, 80, 104), 5, 34);
                        }
                    }

                    if (t >= HookFly + HookTaut)
                    {
                        SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.8f }, Boss.Core);
                        SoundEngine.PlaySound(SoundID.Roar with { Pitch = 0.5f, Volume = 0.6f }, Boss.Core);
                        Boss.Next(3);
                    }

                    break;

                case 3:
                {
                    // Along its own chain, through where you stood.
                    Vector2 left = bite - Boss.Core;
                    NPC.velocity = left.SafeNormalize(Vector2.UnitY) * System.Math.Min(HaulSpeed, 8f + 5f * t);

                    if (!Main.dedServ && t % 3 == 0)
                    {
                        ParticleBursts.Sparks(Rig.Hand, new Color(142, 128, 168), 3, 5f, 16);
                    }

                    if (t >= HaulTicks || left.Length() < 40f || (Rig.Grounded && System.Math.Abs(left.X) < 40f))
                    {
                        NPC.velocity = new Vector2(System.Math.Sign(NPC.velocity.X) * 6f, 0f);
                        SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.1f, Volume = 0.6f }, Boss.Core);
                        Crack(true);
                        Boss.Next(4);
                    }

                    break;
                }

                default:
                    NPC.velocity *= 0.86f;

                    if (t >= 26)
                    {
                        Boss.Done();
                    }

                    break;
            }
        }

        // From its heart through you, and on until the ground stops it.
        private Vector2 Bite(Player player)
        {
            Vector2 way = (player.Center - Boss.Core).SafeNormalize(Vector2.UnitX * Facing);
            Vector2 at = player.Center;

            for (float gone = 0f; gone < HookPast; gone += 10f)
            {
                Vector2 next = at + way * 10f;

                if (way.Y > 0.05f && gone > 20f && Collision.SolidCollision(next - new Vector2(4f), 8, 8))
                {
                    break;
                }

                at = next;
            }

            return at;
        }

        // Where the hook is while it is thrown (its hand to the bite).
        private bool Thrown => Boss.CurrentAction == FormAction(Hook) && !Boss.Dying && (Boss.Step == 2 || Boss.Step == 3);

        private Vector2 HookAt => Boss.Step == 3 ? bite : Vector2.Lerp(Rig.Hand, bite, MathHelper.Clamp(Boss.ActionTimer / (float)HookFly, 0f, 1f));

        public override float Stance => Boss.CurrentAction == FormAction(Hook) && Boss.Step == 3 ? 96f : base.Stance;

        // ---- the Cage -----------------------------------------------------------------------------------

        private const int Rings = 3;
        private const int RingEvery = 92;
        private const int RingWaits = 46;
        private const int RibsRound = 20;
        private const float WayOut = 14f;         // degrees over level: the ground is under you

        private void DoCage(Player player)
        {
            int t = Boss.ActionTimer;

            switch (Boss.Step)
            {
                case 0:
                    if (t == 1)
                    {
                        SoundEngine.PlaySound(SoundID.Roar with { Pitch = -0.2f }, Boss.Core);
                    }

                    Boss.Move(player.Center + new Vector2(0f, -400f), 12f * Boss.Speed, 0.4f);

                    if (t >= 34)
                    {
                        Boss.Next(1);
                    }

                    break;

                case 1:
                {
                    // Over you, out of the ring, whirling the whip; each ring comes with a crack of it.
                    Boss.Move(player.Center + new Vector2(0f, -400f), 6f * Boss.Speed, 0.2f);
                    int ring = t / RingEvery;

                    if (t % RingEvery == 2 && ring < Rings)
                    {
                        CallSound();
                        SoundEngine.PlaySound(SoundID.Item153 with { Pitch = -0.4f }, Boss.Core);

                        if (Server)
                        {
                            Ring(player.Center, ring % 2 == 0 ? 1f : -1f);
                        }
                    }

                    if (t % RingEvery == 2 + RingWaits && ring < Rings)
                    {
                        SoundEngine.PlaySound(SoundID.NPCDeath2 with { Pitch = -0.5f, Volume = 0.6f }, player.Center);
                    }

                    if (t >= Rings * RingEvery + 34)
                    {
                        Boss.Next(2);
                    }

                    break;
                }

                default:
                    NPC.velocity *= 0.9f;

                    if (t >= 24)
                    {
                        Boss.Done();
                    }

                    break;
            }
        }

        // A ring of ribs round a point, open on one side (1 = right).
        private void Ring(Vector2 middle, float side)
        {
            float way = side > 0f ? D(-WayOut) : D(180f + WayOut);
            float slot = MathHelper.TwoPi / RibsRound;

            for (int i = 0; i < RibsRound; i++)
            {
                float angle = i * slot;
                float off = System.Math.Abs(MathHelper.WrapAngle(angle - way));

                if (off < slot * 2f)
                {
                    continue;
                }

                Vector2 out1 = angle.ToRotationVector2();
                Spawn(middle + out1 * PrototypeCageRib.Radius, -out1 * PrototypeCageRib.Speed, ModContent.ProjectileType<PrototypeCageRib>(), RibDamage, RingWaits, off < slot * 3f ? 1f : 0f);
            }
        }

        // ==========================================================================================
        // Its creatures (server only)
        // ==========================================================================================

        // A hound out of the ground near x, if the pack is not full.
        private void CallHound(float x, float nearY)
        {
            if (!Server || Count(ModContent.ProjectileType<PrototypeBoneHound>()) >= MaxHounds)
            {
                return;
            }

            float ground = FindGround(x, nearY - 160f);
            Spawn(new Vector2(x, ground - 13f), Vector2.Zero, ModContent.ProjectileType<PrototypeBoneHound>(), HoundDamage, Prey, 0f);
        }

        // Wing i of n out of the cage: its place on the ring (i / n of a turn) and its tick to dive.
        private void CallWing(int i, int n, int diveAt)
        {
            if (!Server)
            {
                return;
            }

            float place = (i + 0.5f) / n;
            Vector2 velocity = (MathHelper.TwoPi * place).ToRotationVector2() * 5f + new Vector2(0f, -3f);
            Spawn(CageWorld(), velocity, ModContent.ProjectileType<PrototypeBoneWing>(), WingDamage, Prey,
                System.Math.Max(PrototypeBoneWing.WarnTicks + 2, diveAt) + place * 0.98f);
        }

        // A totem out of the ground at x, if there is room for one more.
        private void CallTotem(float x, float nearY)
        {
            if (!Server || Count(ModContent.ProjectileType<PrototypeBoneTotem>()) >= MaxTotems)
            {
                return;
            }

            float ground = FindGround(x, nearY - 160f);
            Spawn(new Vector2(x, ground - 38f), Vector2.Zero, ModContent.ProjectileType<PrototypeBoneTotem>(), TotemDamage, Prey, 0f);
        }

        // Every creature and every lash, spawned for everyone by the server in the Prototype's colour.
        private void Spawn(Vector2 at, Vector2 velocity, int type, int damage, float ai0, float ai1)
        {
            if (!Server)
            {
                return;
            }

            Projectile.NewProjectile(
                NPC.GetSource_FromAI(), at, velocity, type,
                PrototypeBoss.Damage((int)(damage * Boss.DamageScale)), 0f, Main.myPlayer, ai0, ai1, Boss.Colour);
        }

        // ==========================================================================================
        // Helpers
        // ==========================================================================================

        // A crack begins: the whip's outer half hurts while it flies (PrototypeBladeStrike), the body
        // leans in.
        private void StartCrack()
        {
            NPC.velocity = new Vector2(Facing * 5f * Boss.Speed, NPC.velocity.Y * 0.3f);
            Strike(CrackAt + 14);
            SoundEngine.PlaySound(SoundID.Item152 with { Pitch = 0.1f }, Boss.Core);
        }

        // The whip hurts for so many ticks, wherever Blade says it is.
        private void Strike(int ticks)
        {
            if (Server)
            {
                Projectile.NewProjectile(
                    NPC.GetSource_FromAI(), Boss.Core, Vector2.Zero,
                    ModContent.ProjectileType<PrototypeBladeStrike>(),
                    PrototypeBoss.Damage((int)(WhipDamage * Boss.DamageScale)), 4f, Main.myPlayer, NPC.whoAmI, ticks, Boss.Colour);
                NPC.netUpdate = true;
            }
        }

        // The hook snaps through: the crack, a burst at the tip -- and, spurring, every living hound
        // is ordered to leap (its ai[1], which travels with it).
        private void Crack(bool spur)
        {
            Vector2 tip = whip[Links];
            SoundEngine.PlaySound(SoundID.Item153 with { Pitch = -0.2f }, tip);

            // Sparks, no white flash: the glint before it is the flash, and three cracks running in
            // phase 3 would otherwise flash four times a second (the rule is three at most).
            if (!Main.dedServ)
            {
                ParticleBursts.Sparks(tip, Boss.Light, 10, 6f, 18);
            }

            if (!spur || !Server)
            {
                return;
            }

            int hound = ModContent.ProjectileType<PrototypeBoneHound>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.type == hound)
                {
                    p.ai[1] = 1f;
                    p.netUpdate = true;
                }
            }
        }

        // The hook flares at the end of the whip: the cue that a crack is coming (every client).
        private void Glint()
        {
            SoundEngine.PlaySound(SoundID.Item9 with { Pitch = 0.5f, Volume = 0.6f }, Boss.Core);

            if (!Main.dedServ)
            {
                ParticleBursts.Flash(whip[Links], Color.White, 1, 4, 14);
                ParticleBursts.Sparks(whip[Links], Boss.Light, 8, 5f, 18);
            }
        }

        // A summoner's call: the staff's own sound, and the cage and the palm flare.
        private void CallSound()
        {
            SoundEngine.PlaySound(SoundID.Item44 with { Pitch = -0.4f, Volume = 0.8f }, Boss.Core);

            if (!Main.dedServ)
            {
                ParticleBursts.Ring(CageWorld(), Boss.Light, 6f, 70f, 16, 2);
                ParticleBursts.Sparks(Rig.FreeHand, Boss.Light, 8, 4f, 18);
            }
        }

        // ==========================================================================================
        // The pose: worked out every tick on every machine from the synced action, step and timer
        // ==========================================================================================

        private const float RestArm = 60f;
        private const float WoundBack = -155f;
        private const float Forward = 35f;
        private const float LegionArm = -50f;

        // How it stands (D-079): one long hand up to call, thrown back behind the whip, dragged flat along its
        // own chain, and tall over the cage it closes.
        private static readonly PrototypeRig.Pose Calls = new PrototypeRig.Pose(-8f, -18f, -40f, 30f, 6f, 48f, 60f, 20f);
        private static readonly PrototypeRig.Pose Winds = new PrototypeRig.Pose(-22f, 6f, -46f, 40f, -4f, 46f, 70f, 40f);
        private static readonly PrototypeRig.Pose Hauled = new PrototypeRig.Pose(64f, -52f, 34f, 52f, 62f, 70f, -40f, -20f);
        private static readonly PrototypeRig.Pose Whirls = new PrototypeRig.Pose(-4f, -10f, -36f, 44f, 8f, 58f, 60f, 20f);

        public override void Update()
        {
            bool shared = SharedPose();
            bool calls = false;
            float tArm = D(RestArm + 4f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 1.4f));
            float tDroop = 1f;
            float tCage = 0f;
            bool snap = false;
            live = false;

            int t = Boss.ActionTimer;
            int step = Boss.Step;
            int action = Boss.CurrentAction;

            if (shared)
            {
                tArm = D(90f);
            }
            else if (action == 0)
            {
                Rig.Take(Calls, 0.1f);
                // The intro: it raises the whip and the cage burns.
                tArm = D(-40f);
                tDroop = 0.5f;
                tCage = 0.6f;

                // Its entrance (D-071) ends with a crack: its lash's own wind and crack, harmless.
                int arriving = Boss.Arriving ? t - RitualTicks : int.MaxValue;

                if (arriving >= ArrivalWind && arriving < ArrivalCrack)
                {
                    tArm = D(MathHelper.Lerp(-40f, WoundBack, EaseOut((arriving - ArrivalWind) / (float)(ArrivalCrack - ArrivalWind))));
                    tDroop = 0f;
                    snap = true;
                    Rig.Take(Winds, 0.2f);
                }
                else if (arriving >= ArrivalCrack && arriving < ArrivalCrack + CrackAt + 14)
                {
                    int k = arriving - ArrivalCrack;
                    tArm = D(MathHelper.Lerp(WoundBack, Forward, EaseIn(MathHelper.Clamp(k / (float)CrackTicks, 0f, 1f))));
                    tDroop = k > CrackAt + 6 ? 0.5f : 0f;
                    snap = true;
                    Rig.Take(PrototypeRig.Lunge, 0.3f);
                }
            }
            else if (action == PrototypeBoss.CoreVentAction)
            {
                // The whip hanging while the core opens.
                Rig.Take(PrototypeRig.Open);
                tArm = D(85f);
            }
            else if (action == FormAction(Pack))
            {
                Rig.Take(Calls, 0.2f);
                calls = true;
                tArm = D(-25f);
                tDroop = 0.6f;
                tCage = step == 0 ? MathHelper.Clamp(t / (float)CallAt, 0f, 1f) : 0.4f;
            }
            else if (action == FormAction(Swarm))
            {
                Rig.Take(step == 1 ? PrototypeRig.Open : Rig.Rest, 0.2f);
                tCage = step == 1 ? 1f : step == 0 ? 0.3f : 0.2f;
            }
            else if (action == FormAction(Lash) || (action == FormAction(Legion) && step == 2))
            {
                // Legion's last crack runs the lash's own wind and crack, 18 ticks into its step.
                int s = step;
                int k = t;

                if (action == FormAction(Legion))
                {
                    s = t < 18 ? 1 : 2;
                    k = t < 18 ? t : t - 18;
                }

                Rig.Take(s == 1 || s == 3 ? Winds : s == 2 ? PrototypeRig.Lunge : Rig.Rest, s == 2 ? 0.36f : 0.2f);

                switch (s)
                {
                    case 0:
                        tArm = D(RestArm);
                        tDroop = 0.8f;
                        break;
                    case 1:
                    case 3:
                    {
                        int wind = action == FormAction(Legion) ? 18 : s == 1 ? WindTicks : RewindTicks;
                        float from = action == FormAction(Legion) ? LegionArm : s == 1 ? RestArm : Forward;
                        tArm = D(MathHelper.Lerp(from, WoundBack, EaseOut(MathHelper.Clamp(k / (float)wind, 0f, 1f))));
                        tDroop = 0f;
                        snap = true;
                        break;
                    }
                    case 2:
                        tArm = D(MathHelper.Lerp(WoundBack, Forward, EaseIn(MathHelper.Clamp(k / (float)CrackTicks, 0f, 1f))));
                        tDroop = k > CrackAt + 6 ? 0.5f : 0f;
                        snap = true;
                        live = action == FormAction(Lash) && k >= 3 && k <= CrackAt + 10;
                        break;
                    default:
                        tArm = D(Forward);
                        tDroop = 1f;
                        break;
                }
            }
            else if (action == FormAction(Totem))
            {
                Rig.Take(step == 0 ? Winds : PrototypeRig.Kneel, step == 0 ? 0.2f : 0.34f);
                if (step == 0)
                {
                    tArm = D(MathHelper.Lerp(RestArm, -120f, EaseOut(MathHelper.Clamp(t / (float)TotemWind, 0f, 1f))));
                    tDroop = 0f;
                    snap = true;
                }
                else
                {
                    // Down onto the ground in front of it.
                    tArm = D(MathHelper.Lerp(-120f, 80f, EaseIn(MathHelper.Clamp(t / (float)TotemSlam, 0f, 1f))));
                    tDroop = t > TotemSlam + 8 ? 1f : 0f;
                    snap = t <= TotemSlam;
                }
            }
            else if (action == FormAction(Legion))
            {
                Rig.Take(step == 1 ? PrototypeRig.Open : Calls, 0.16f);
                calls = step == 0;
                tArm = D(LegionArm);
                tDroop = 0.4f;
                tCage = step == 1 ? 1f : 0.5f;
            }
            else if (action == FormAction(Hook))
            {
                Vector2 to = (step == 0 || (step == 1 && t < HookAim) ? TargetCenter : bite) - Rig.Front;
                float at = (float)System.Math.Atan2(to.Y, to.X * Facing);
                Rig.Take(step == 1 ? Winds : step == 2 ? (t < HookFly + 4 ? PrototypeRig.Lunge : PrototypeRig.Coil) : step == 3 ? Hauled : step == 4 ? PrototypeRig.Kneel : Rig.Rest, step >= 2 ? 0.34f : 0.2f);

                if (step == 1)
                {
                    tArm = D(MathHelper.Lerp(RestArm, WoundBack, EaseOut(MathHelper.Clamp(t / (float)HookAim, 0f, 1f))));
                    tDroop = 0.15f;
                    snap = true;
                }
                else if (step == 2 || step == 3)
                {
                    tArm = at;
                    tDroop = 0f;
                    snap = true;
                    live = step == 2 && t <= HookFly + 6;
                }
            }
            else if (action == FormAction(Cage))
            {
                Rig.Take(step == 2 ? Rig.Rest : Whirls, 0.16f);
                calls = step <= 1;
                tCage = step == 1 ? 0.9f : 0.4f;

                if (step == 1 && t < Rings * RingEvery)
                {
                    // Round and round over its head.
                    tArm = D(-90f) + t * 0.2f;
                    tDroop = 0.12f;
                    snap = true;
                }
                else
                {
                    tArm = D(-70f);
                    tDroop = 0.4f;
                }
            }
            else
            {
                Rig.Take(Rig.Rest, 0.12f);
            }

            if (snap)
            {
                arm = tArm;
            }
            else
            {
                arm = tArm + MathHelper.WrapAngle(arm - tArm);
                arm = MathHelper.Lerp(arm, tArm, 0.2f);
            }

            // The whip flies at once and only slowly comes to hang again.
            droop = tDroop < droop ? MathHelper.Lerp(droop, tDroop, 0.5f) : MathHelper.Lerp(droop, tDroop, 0.06f);
            cageOpen = MathHelper.Lerp(cageOpen, Boss.Phase >= 3 ? System.Math.Max(tCage, 0.35f) : tCage, 0.15f);

            // The whip in one fist; the other hand calls (the shared pose may have both).
            if (!shared)
            {
                Rig.HandAngle = World(arm);
                Rig.HandOut = ArmLength;

                if (calls)
                {
                    Rig.FreeAngle = FaceAngle(-112f + 6f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 5f));
                    Rig.FreeOut = 84f;
                }
            }

            // Remember the arm, newest first.
            for (int i = past.Length - 1; i > 0; i--)
            {
                past[i] = past[i - 1];
            }

            past[0] = arm;

            if (!seeded)
            {
                seeded = true;

                for (int i = 1; i < past.Length; i++)
                {
                    past[i] = arm;
                }
            }

            LayWhip();

            // Souls stream out of the open cage.
            if (!Main.dedServ && !Boss.Dying && Main.rand.NextFloat() < cageOpen * 0.6f)
            {
                Vector2 at = CageWorld() + Main.rand.NextVector2Circular(10f, 14f);
                Vector2 velocity = new Vector2(Facing * Main.rand.NextFloat(0.5f, 2f), -Main.rand.NextFloat(0.3f, 1.4f));
                ParticleSystem.Spawn(new PixelParticle(at, velocity, Boss.Light, Main.rand.Next(16, 30)) { Drag = 0.96f });
            }
        }

        private bool seeded;

        // The way the handle points: along its arm (in the shared poses, along its forearm).
        private float HandleAngle => Resting || Boss.Dying || Boss.Turning ? Rig.Forearm : World(arm);

        private Vector2 TargetCenter
        {
            get
            {
                Player player = NPC.target >= 0 && NPC.target < Main.maxPlayers ? Main.player[NPC.target] : null;
                return player != null && player.active ? player.Center : Boss.Core + new Vector2(Facing * 300f, 0f);
            }
        }

        // The arm's angle `ago` ticks back (between two remembered ticks).
        private float Past(float ago)
        {
            int a = System.Math.Min((int)ago, past.Length - 2);
            float k = MathHelper.Clamp(ago - a, 0f, 1f);
            return past[a] + MathHelper.WrapAngle(past[a + 1] - past[a]) * k;
        }

        // The whip from the handle's end out to the hook: each link the way the arm pointed a little
        // earlier, bent down toward hanging as far as it droops, swaying as it hangs.
        private void LayWhip()
        {
            Vector2 p = Rig.Hand + HandleAngle.ToRotationVector2() * HandleOut;
            whip[0] = p;

            // Thrown, it is a straight chain from its hand to the bite.
            if (Thrown)
            {
                Vector2 hook = HookAt;

                for (int i = 1; i <= Links; i++)
                {
                    whip[i] = Vector2.Lerp(p, hook, i / (float)Links);
                }

                return;
            }

            float time = Main.GlobalTimeWrappedHourly;
            float floor = droop > 0.5f ? FindGround(p.X, p.Y) - 6f : 0f;

            // Too high for the chain to reach it (or no ground at all).
            if (floor - p.Y > 190f)
            {
                floor = 0f;
            }

            for (int i = 1; i <= Links; i++)
            {
                float s = i / (float)Links;
                float a = Past(i * Lag);
                float hang = D(90f) + 0.3f * s * (float)System.Math.Sin(time * 1.6f + i * 0.35f);
                float bend = droop * MathHelper.SmoothStep(0f, 1f, MathHelper.Clamp(s * 2.2f, 0f, 1f));
                a += MathHelper.WrapAngle(hang - a) * bend;
                p += World(a).ToRotationVector2() * LinkLength;

                // Hanging, what is too long for its height lies along the ground.
                if (floor > 0f && p.Y > floor)
                {
                    p = new Vector2(whip[i - 1].X + Facing * LinkLength * MathHelper.Clamp(1f - (floor - whip[i - 1].Y) / LinkLength, 0.3f, 1f), floor);
                }

                whip[i] = p;
            }
        }

        public override bool Blade(out Vector2 from, out Vector2 to, out float width)
        {
            from = Thrown ? whip[0] : whip[Links / 2];
            to = whip[Links];
            width = EdgeWidth;
            return live && !Boss.Dying;
        }

        // ==========================================================================================
        // The entrance (D-071): it calls its pack first. Circles of runes open on the ground round the
        // summoner, bone hounds climb out of them, raise their heads and howl, and crumble into
        // smoke; a great circle opens beyond them, the vessel rises out of it, and its whip cracks.
        // The hounds are only drawn: nothing in the entrance can hurt or be hurt.
        // ==========================================================================================

        public override Color SoulColour => Color.MediumPurple;

        private const int HoundsRise = 14;     // hound i climbs out from HoundsRise + 8 i, for HoundClimb
        private const int HoundClimb = 34;
        private const int Howl = 70;
        private const int HoundsCrumble = 84;  // to HoundsGone
        private const int HoundsGone = 102;
        private const int GreatCircle = 40;
        private const int BodyRises = 60;      // to BodyRisen
        private const int BodyRisen = 108;
        private const int ArrivalWind = 106;   // its whip winds back, then cracks
        private const int ArrivalCrack = 122;

        private static readonly float[] HoundX = { -190f, 150f, 440f };

        private static Asset<Texture2D> houndAsset;
        private static Asset<Texture2D> houndGlowAsset;
        private static Asset<Texture2D> runeAsset;

        private static Vector2 Ground(Vector2 spot, float x) => new Vector2(x, FindGround(x, spot.Y - 40f));

        private static Vector2 HoundFoot(Vector2 spot, int side, int i) => Ground(spot, spot.X + side * HoundX[i]);

        private static Vector2 GreatFoot(Vector2 spot, int side) => Ground(spot, spot.X + side * 290f);

        protected override Vector2 ArrivalCenter(int t, Vector2 spot, int side)
        {
            Vector2 foot = GreatFoot(spot, side);
            float half = NPC.height / 2f;
            Vector2 sunk = foot + new Vector2(0f, -half + 80f);
            Vector2 risen = foot + new Vector2(0f, -half - 70f);

            if (t < BodyRises)
            {
                return sunk;
            }

            float k = EaseOutQuad(MathHelper.Clamp((t - BodyRises) / (float)(BodyRisen - BodyRises), 0f, 1f));
            return Vector2.Lerp(sunk, risen, k) + new Vector2(0f, 3f * (float)System.Math.Sin(t * 0.07f));
        }

        protected override float ArrivalAlpha(int t) => (t - BodyRises) / 36f;

        protected override void ArrivalEffects(int t, Vector2 spot, int side)
        {
            if (t == 0)
            {
                SoundEngine.PlaySound(SoundID.Item44 with { Pitch = -0.4f, Volume = 0.8f }, spot);
            }

            for (int i = 0; i < HoundX.Length; i++)
            {
                Vector2 foot = HoundFoot(spot, side, i);

                if (t == HoundsRise + 8 * i)
                {
                    SoundEngine.PlaySound(SoundID.DD2_SkeletonSummoned with { Volume = 0.5f, Pitch = 0.2f - 0.1f * i }, foot);
                }
                else if (t == HoundsCrumble + 3 * i)
                {
                    SoundEngine.PlaySound(SoundID.DD2_SkeletonDeath with { Volume = 0.35f }, foot);

                    if (!Main.dedServ)
                    {
                        ParticleBursts.Puff(foot + new Vector2(0f, -14f), new Color(70, 60, 90), 8, 44);

                        for (int d = 0; d < 8; d++)
                        {
                            Dust.NewDustDirect(foot + new Vector2(-20f, -26f), 40, 24, DustID.Bone, Main.rand.NextFloat(-1.5f, 1.5f), -Main.rand.NextFloat(1f, 2.5f));
                        }
                    }
                }

                // Bone grit as it climbs out.
                if (!Main.dedServ && t >= HoundsRise + 8 * i && t < HoundsRise + 8 * i + HoundClimb && t % 4 == 0)
                {
                    Dust.NewDustDirect(foot + new Vector2(-22f, -4f), 44, 6, DustID.Bone, 0f, -Main.rand.NextFloat(1f, 2.5f));
                }
            }

            if (t == Howl)
            {
                SoundEngine.PlaySound(SoundID.Roar with { Pitch = 0.6f, Volume = 0.45f }, spot);
            }
            else if (t == GreatCircle)
            {
                SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.6f, Volume = 0.8f }, GreatFoot(spot, side));
            }
            else if (t == ArrivalCrack)
            {
                SoundEngine.PlaySound(SoundID.Item152 with { Pitch = 0.1f }, Boss.Core);
            }
            else if (t == ArrivalCrack + CrackAt)
            {
                SoundEngine.PlaySound(SoundID.Item153 with { Pitch = -0.2f }, whip[Links]);

                if (!Main.dedServ)
                {
                    ParticleBursts.Sparks(whip[Links], SoulColour, 12, 6f, 18);
                }
            }
            else if (t == ArrivalCrack + CrackAt + 12)
            {
                SoundEngine.PlaySound(SoundID.Roar, Boss.Core);
            }

            // The great circle sheds motes while the body rises out of it.
            if (!Main.dedServ && t >= GreatCircle && t < BodyRisen && t % 3 == 0)
            {
                Vector2 at = GreatFoot(spot, side) + new Vector2(Main.rand.NextFloat(-110f, 110f), -2f);
                ParticleSystem.Spawn(new PixelParticle(at, new Vector2(0f, -Main.rand.NextFloat(0.8f, 2f)), SoulColour, 30) { Drag = 0.98f });
            }
        }

        protected override void DrawArrival(SpriteBatch spriteBatch, Vector2 screenPos, int t, Vector2 spot, int side)
        {
            runeAsset ??= ModContent.Request<Texture2D>("ETERNIA/Content/Projectiles/Bosses/PrototypeRuneTrap", AssetRequestMode.ImmediateLoad);
            houndAsset ??= ModContent.Request<Texture2D>("ETERNIA/Content/Projectiles/Bosses/PrototypeBoneHound", AssetRequestMode.ImmediateLoad);
            houndGlowAsset ??= ModContent.Request<Texture2D>("ETERNIA/Content/Projectiles/Bosses/PrototypeBoneHound_Glow", AssetRequestMode.ImmediateLoad);

            Texture2D rune = runeAsset.Value;
            Rectangle runeSrc = new Rectangle(0, rune.Height / 4 * (t / 6 % 4), rune.Width, rune.Height / 4);
            Color runeLight = Projectiles.ShotFx.Light(SoulColour);

            // The great circle, the boss's own way out.
            if (t >= GreatCircle)
            {
                Vector2 foot = GreatFoot(spot, side);
                float open = EaseOutQuad(MathHelper.Clamp((t - GreatCircle) / 24f, 0f, 1f));
                float close = 1f - MathHelper.Clamp((t - 140) / 30f, 0f, 1f);

                if (close > 0f)
                {
                    spriteBatch.Draw(rune, (foot - screenPos).Floor(), runeSrc, runeLight * (0.85f * close), 0f, runeSrc.Size() / 2f, new Vector2(2.6f, 1f) * open, SpriteEffects.None, 0f);
                    LightRing(spriteBatch, screenPos, foot, 130f * open, 22f * open, SoulColour, 0.7f * close, 2, 32, t * 0.03f);
                }
            }

            Texture2D body = houndAsset.Value;
            Texture2D glow = houndGlowAsset.Value;
            int frameHeight = body.Height / 8;

            for (int i = 0; i < HoundX.Length; i++)
            {
                int from = HoundsRise + 8 * i;

                if (t < from - 10 || t >= HoundsGone + 3 * i)
                {
                    continue;
                }

                Vector2 foot = HoundFoot(spot, side, i);
                Vector2 at = (foot - screenPos).Floor();

                // Its circle opens just before it, and goes when it does.
                float open = EaseOutQuad(MathHelper.Clamp((t - from + 10) / 14f, 0f, 1f));
                float fade = t < HoundsCrumble + 3 * i ? 1f : 1f - (t - HoundsCrumble - 3 * i) / (float)(HoundsGone - HoundsCrumble);
                spriteBatch.Draw(rune, at, runeSrc, runeLight * (0.7f * fade), 0f, runeSrc.Size() / 2f, new Vector2(1.1f, 0.44f) * open, SpriteEffects.None, 0f);

                // Only what has climbed above the ground shows.
                float climbed = MathHelper.Clamp((t - from) / (float)HoundClimb, 0f, 1f);
                int shown = (int)(frameHeight * climbed) / 2 * 2;

                if (shown <= 0)
                {
                    continue;
                }

                int facing = foot.X < spot.X ? 1 : -1;
                SpriteEffects fx = facing < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                bool howling = t >= Howl - 4 && t < HoundsCrumble + 3 * i;
                int frame = howling ? 0 : t / 7 % 4;
                Rectangle src = new Rectangle(0, frame * frameHeight, body.Width, shown);
                Vector2 origin = new Vector2(body.Width / 2f, shown);

                // Howling, it raises its head (the whole hound tips back on its hind feet).
                float tip = howling ? -0.35f * facing * MathHelper.Clamp((t - Howl + 4) / 6f, 0f, 1f) : 0f;
                Color lit = Lighting.GetColor((int)(foot.X / 16f), (int)(foot.Y / 16f) - 1);

                spriteBatch.Draw(body, at, src, lit * fade, tip, origin, 1f, fx, 0f);
                spriteBatch.Draw(glow, at, src, Projectiles.ShotFx.Light(Color.White) * (0.85f * fade), tip, origin, 1f, fx, 0f);
            }
        }

        // ==========================================================================================
        // Geometry
        // ==========================================================================================

        // The cage in its chest, where its wings come out.
        private Vector2 CageWorld() => Rig.Soul;

        // ==========================================================================================
        // Phase 3 and drawing
        // ==========================================================================================

        // Phase 3: the cage bursts -- its bars snap outward and what it held pours out.
        public override bool BreakApart(Vector2 soul)
        {
            Vector2 cage = CageWorld();
            ParticleBursts.Ring(cage, Boss.Light, 8f, 100f, 20, 2);
            ParticleBursts.Sparks(cage, Boss.Light, 20, 9f, 30);

            for (int i = 0; i < 16; i++)
            {
                Dust.NewDustDirect(cage - new Vector2(20f), 40, 40, DustID.Bone, Main.rand.NextFloat(-5f, 5f), Main.rand.NextFloat(-5f, 2f), 0, default, 1.3f);
            }

            for (int i = 0; i < 24; i++)
            {
                Vector2 velocity = Main.rand.NextVector2Circular(4f, 4f) + new Vector2(0f, -1.5f);
                ParticleSystem.Spawn(new PixelParticle(cage, velocity, Main.rand.NextBool(3) ? Color.White : Boss.Light, Main.rand.Next(30, 60)) { Drag = 0.95f });
            }

            SoundEngine.PlaySound(SoundID.Item44 with { Pitch = -0.8f }, Boss.Core);
            SoundEngine.PlaySound(SoundID.NPCDeath2 with { Pitch = -0.4f, Volume = 0.8f }, Boss.Core);
            return true;
        }

        private static Asset<Texture2D> handleAsset;
        private static Asset<Texture2D> handleGlowAsset;
        private static Asset<Texture2D> hookAsset;
        private static Asset<Texture2D> hookGlowAsset;
        private static Asset<Texture2D> coreAsset;

        private static Texture2D Load(ref Asset<Texture2D> asset, string path)
        {
            asset ??= ModContent.Request<Texture2D>(path, AssetRequestMode.ImmediateLoad);
            return asset.Value;
        }

        private const string Here = "ETERNIA/Content/NPCs/Bosses/";

        public override void Draw(SpriteBatch spriteBatch, Vector2 screenPos, Color tint, float opacity, int dying)
        {
            // While it dies its whip slips from its hand, falls and burns away.
            float dropped = dying > 12 ? 0.22f * (dying - 12) * (dying - 12) : 0f;
            float held = dying < 0 ? opacity : opacity * (1f - MathHelper.Clamp((dying - 24) / 30f, 0f, 1f));
            bool holding = dying < PrototypeBoss.RigHolds;

            if (dying >= 0 && held <= 0f && !holding)
            {
                return;
            }

            if (dying < 0)
            {
                LayWhip();
            }

            bool broken = Boss.Phase >= 3;
            float beat = 0.75f + 0.25f * (float)System.Math.Sin(Main.GlobalTimeWrappedHourly * 4f);
            float power = (0.55f + 0.45f * Boss.Glow) * beat * held;

            // The cage's blaze, over the body (its souls are about to come out).
            if (cageOpen > 0.02f && dying < 0)
            {
                Texture2D core = Load(ref coreAsset, Here + "PrototypeCore");
                Vector2 at = CageWorld() - screenPos;
                spriteBatch.Draw(core, at, null, Glow(0.55f * cageOpen * opacity, Boss.Light), 0f, core.Size() / 2f, 1.2f + 1.6f * cageOpen, SpriteEffects.None, 0f);
                spriteBatch.Draw(core, at, null, Glow(0.35f * cageOpen * opacity, Color.White), 0f, core.Size() / 2f, 0.8f + 0.6f * cageOpen, SpriteEffects.None, 0f);
                Lighting.AddLight(CageWorld(), Boss.Light.ToVector3() * 0.6f * cageOpen * opacity);
            }

            Texture2D handleTex = Load(ref handleAsset, Here + "Prototype01_SummonerHandle");
            Texture2D handleGlow = Load(ref handleGlowAsset, Here + "Prototype01_SummonerHandle_Glow");
            Texture2D hookTex = Load(ref hookAsset, Here + "Prototype01_SummonerHook");
            Texture2D hookGlow = Load(ref hookGlowAsset, Here + "Prototype01_SummonerHook_Glow");
            int frame = broken ? 1 : 0;
            Rectangle handleSrc = new Rectangle(0, frame * handleTex.Height / 2, handleTex.Width, handleTex.Height / 2);
            Rectangle hookSrc = new Rectangle(0, frame * hookTex.Height / 2, hookTex.Width, hookTex.Height / 2);

            // Facing left the pieces are turned past the vertical: flipped top to bottom, their top
            // stays on top (each pivot sits on the middle row, so the flip keeps it).
            SpriteEffects fx = Facing == 1 ? SpriteEffects.None : SpriteEffects.FlipVertically;
            Vector2 fall = new Vector2(0f, dropped);

            if (holding)
            {
                Rig.DrawFrontArm();
            }

            // The whip, link by link from the handle out; a thread of light runs along it while it flies (and
            // always in phase 3).
            float thread = (1f - droop) * 0.5f + (broken ? 0.3f : 0f);

            if (dying < 0)
            {
                if (Thrown)
                {
                    Rig.DrawChain(whip[0], whip[Links], 0f, Boss.Step == 2 ? 9f * (float)System.Math.Exp(-Boss.ActionTimer / 9f) : 2f);
                }
                else
                {
                    for (int i = 1; i <= Links; i++)
                    {
                        Rig.DrawLink((whip[i - 1] + whip[i]) * 0.5f, (whip[i] - whip[i - 1]).ToRotation(), i, 1f);
                    }
                }

                for (int i = 0; i < Links && thread > 0.05f; i++)
                {
                    PixelLine(spriteBatch, whip[i] - screenPos, whip[i + 1] - screenPos, Glow(thread * held * (0.4f + 0.6f * i / Links), Boss.Light));
                }
            }

            // The hook at its end, turned along the last link (its top kept on top).
            Vector2 last = whip[Links] - whip[Links - 1];
            float hookAngle = last.ToRotation();
            SpriteEffects hookFx = System.Math.Cos(hookAngle) < 0 ? SpriteEffects.FlipVertically : SpriteEffects.None;
            spriteBatch.Draw(hookTex, whip[Links] + fall - screenPos, hookSrc, tint * held, hookAngle, HookPivot, 1f, hookFx, 0f);
            Glows(spriteBatch, hookGlow, whip[Links] + fall - screenPos, hookSrc, hookAngle, HookPivot, hookFx, power * (1f + (1f - droop)));

            // The handle, and the fist closed round it.
            Vector2 grip = Rig.Hand + fall - screenPos;
            spriteBatch.Draw(handleTex, grip, handleSrc, tint * held, HandleAngle, HandlePivot, 1f, fx, 0f);
            Glows(spriteBatch, handleGlow, grip, handleSrc, HandleAngle, HandlePivot, fx, power);

            if (holding)
            {
                Rig.DrawGrip();
            }

            Lighting.AddLight(whip[Links], Boss.Light.ToVector3() * (0.25f + 0.5f * (1f - droop)) * held);
        }

        // A piece's lights over it, with a soft copy a step out each way.
        private static void Glows(SpriteBatch spriteBatch, Texture2D glow, Vector2 at, Rectangle src, float angle, Vector2 pivot, SpriteEffects fx, float power)
        {
            for (int i = 0; i < 4; i++)
            {
                Vector2 step = i == 0 ? new Vector2(2f, 0f) : i == 1 ? new Vector2(-2f, 0f) : i == 2 ? new Vector2(0f, 2f) : new Vector2(0f, -2f);
                spriteBatch.Draw(glow, at + step, src, Glow(0.25f * power, Color.White), angle, pivot, 1f, fx, 0f);
            }

            spriteBatch.Draw(glow, at, src, Glow(0.7f * power, Color.White), angle, pivot, 1f, fx, 0f);
        }

        // A line of the game's own 2x2 pixels from a to b (screen space).
        private static void PixelLine(SpriteBatch spriteBatch, Vector2 a, Vector2 b, Color color)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;
            Vector2 d = b - a;
            int steps = System.Math.Max(1, (int)(d.Length() / 2f));

            for (int i = 0; i <= steps; i++)
            {
                Vector2 p = a + d * (i / (float)steps);
                int x = (int)System.Math.Floor(p.X / 2f) * 2;
                int y = (int)System.Math.Floor(p.Y / 2f) * 2;
                spriteBatch.Draw(pixel, new Rectangle(x, y, 2, 2), color);
            }
        }

        // Light that ADDS to what is under it (no alpha in a premultiplied batch).
        private static Color Glow(float strength, Color color)
        {
            Color c = color * strength;
            c.A = 0;
            return c;
        }

        // ==========================================================================================
        // Sync: only where the Hook bites (its creatures carry their orders; the whip is worked out from
        // the boss's synced action, step and timer).
        // ==========================================================================================

        public override void Send(BinaryWriter writer)
        {
            writer.Write(bite.X);
            writer.Write(bite.Y);
        }

        public override void Receive(BinaryReader reader)
        {
            bite = new Vector2(reader.ReadSingle(), reader.ReadSingle());
        }
    }
}
