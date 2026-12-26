using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mythic;
using Eternia.Content.Taming;

namespace Eternia.Content.NPCs.Mythic
{
    // The mod's great beasts in the wild (D-053 step 5; D-090, 2026-12-26: "inspirate en monster hunter ... que te de
    // miedo"): the Griffin, the Manticore, the Phoenix, the Hydra and the Star Dragon. They appear for every player in their
    // biome and stage, one of each at a time; whoever does not tame them hunts them for their material. Only a Beast Tamer
    // can tame one (TameSpeciesRegistry: TamerOnly), the usual way: weaken it, carry its DELICACY, lash it with a whip, feed
    // it (TamingGlobalNPC). None is a boss.
    //
    // A HUNT, in four acts: it ROAMS (circles you, stalks you), it GATHERS itself -- stops, shows what is coming, and glows
    // where it will come from: the moment to get out of the way --, it STRIKES, and it RESTS: the moment to hit it. Below
    // the life a whip subdues it at it is TIRED: it drools, moves slower and takes longer to gather itself.
    //
    // The sheet (tools/gen_beasts.js, BeastSheet): ten frames facing LEFT, as vanilla's.
    //
    // Multiplayer (D-037): the server decides -- the acts change and the shots are fired only there, and NPC.ai travels with
    // the NPC; every client moves and draws it. ai[0] = act + 10 x move, ai[1] = the act's clock; ai[2], ai[3] are its own.
    public abstract class MythicCreature : ModNPC
    {
        protected enum Act
        {
            Roam,
            Gather,
            Strike,
            Rest
        }

        protected abstract BeastSheet Sheet { get; }
        protected abstract int FrameTicks { get; }
        protected abstract int MaterialType { get; }
        protected virtual int MaterialMin => 1;
        protected virtual int MaterialMax => 3;

        // Its colour: the light it gathers, its dust.
        protected abstract Color Glow { get; }
        protected abstract int GlowDust { get; }

        protected virtual bool Flies => true;

        protected Act Doing => (Act)((int)NPC.ai[0] % 10);

        // Which of its attacks is coming.
        protected int Move => (int)NPC.ai[0] / 10;

        protected int Clock => (int)NPC.ai[1];

        protected bool Tired => NPC.life < NPC.lifeMax * TamingRules.SubdueLife;

        protected bool Hurt => NPC.life < NPC.lifeMax / 2;

        protected float Pace => Tired ? 0.65f : 1f;

        // An act this long: a tired beast takes half as long again.
        protected int Ticks(int ticks) => Tired ? ticks * 3 / 2 : ticks;

        protected bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        // A walker's feet: what of it the ground stops (its head and its tail pass over it). And, on this machine alone,
        // whether they stand, whether a wall stops them, and for how long it has got nowhere.
        private const int FeetWidth = 52;
        private const int FeetHeight = 60;
        protected bool Landed { get; private set; }
        protected bool Blocked { get; private set; }
        private int lost;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = BeastSheet.Frames;

            // It is far longer than its body: drawn while any of it may be on the screen.
            NPCID.Sets.MustAlwaysDraw[Type] = true;
            NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers
            {
                Scale = Math.Min(1f, 84f / Sheet.Height * 0.55f),
                PortraitScale = Math.Min(1f, 84f / Sheet.Height * 0.8f),
                Position = new Vector2(0f, Flies ? 18f : 26f),
                PortraitPositionYOverride = Flies ? 10f : 30f
            };
        }

        // Its body, off its sheet; call it in SetDefaults. It moves itself: through the air, or on its own feet (Walk).
        protected void TakeBody()
        {
            NPC.width = Sheet.Width;
            NPC.height = Sheet.Height;
            NPC.aiStyle = -1;
            NPC.noGravity = true;
            NPC.noTileCollide = true;

            // vanilla stands a sheet's bottom 4 pixels under the hitbox's
            DrawOffsetY = Sheet.FrameHeight - Sheet.Ground - 4f;
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.spriteDirection = NPC.direction;
            int frame = NPC.frame.Y / frameHeight;

            if (NPC.IsABestiaryIconDummy)
            {
                NPC.velocity = new Vector2(1f, 0f);
            }

            if (Doing == Act.Gather)
            {
                frame = BeastSheet.GatherFrame;
            }
            else if (Doing == Act.Strike)
            {
                frame = BeastSheet.StrikeFrame + Clock / 8 % 2;
            }
            else
            {
                // A walker's legs go as fast as it does, and stop with it.
                NPC.frameCounter += Flies ? Pace : Math.Min(1.6f, Math.Abs(NPC.velocity.X) * 0.45f);

                if (frame >= BeastSheet.MoveFrames)
                {
                    frame = 0;
                }

                if (NPC.frameCounter >= FrameTicks)
                {
                    NPC.frameCounter = 0;
                    frame = (frame + 1) % BeastSheet.MoveFrames;
                }
            }

            NPC.frame.Y = frame * frameHeight;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(MaterialType, 1, MaterialMin, MaterialMax));
        }

        // Its body is huge: brushing it hurts, what it aims at you hurts more.
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (Doing != Act.Strike)
            {
                modifiers.SourceDamage *= 0.6f;
            }
        }

        // --- The acts ---------------------------------------------------------------------------------

        // The server's word: the next act begins (every client sees Clock 1 in its first tick).
        protected void Begin(Act act, int move = 0)
        {
            if (!Server)
            {
                return;
            }

            NPC.ai[0] = move * 10 + (int)act;
            NPC.ai[1] = 0f;
            NPC.netUpdate = true;
        }

        // Every tick of every beast: its clock, and its breath when it is spent.
        protected void Breathe()
        {
            NPC.ai[1]++;

            if (Main.dedServ)
            {
                return;
            }

            if (Doing == Act.Gather)
            {
                Gathering();
            }

            if (Tired && Main.rand.NextBool(6))
            {
                Dust drool = Dust.NewDustPerfect(Mouth(Sheet.Points - 1) + Main.rand.NextVector2Circular(6f, 4f), DustID.Water,
                    new Vector2(0f, 1.2f), 90, default, 1f);
                drool.velocity.X *= 0.3f;
            }
        }

        // The signal: light runs to the place the blow will come from.
        private void Gathering()
        {
            Vector2 at = Signal;

            if (Clock == 1)
            {
                ParticleBursts.Flash(at, Glow, 1, 3, 14);
            }

            Lighting.AddLight(at, Glow.ToVector3() * 0.8f);
            Vector2 out_ = Main.rand.NextVector2CircularEdge(46f, 46f);
            Dust dust = Dust.NewDustPerfect(at + out_, GlowDust, -out_ * 0.07f + NPC.velocity, 60, default, 1.25f);
            dust.noGravity = true;
        }

        protected virtual Vector2 Signal => Mouth(0);

        // Where a mouth of it is now (the sheet's own points).
        protected Vector2 Mouth(int index) => NPC.Center + Sheet.Point(index, NPC.direction).RotatedBy(NPC.rotation);

        // --- Moving ------------------------------------------------------------------------------------

        // The player it hunts (null when there is none left to hunt).
        protected Player Hunt()
        {
            NPC.TargetClosest(false);
            Player player = Main.player[NPC.target];

            return player.active && !player.dead ? player : null;
        }

        // No one left: it flies off, or waits where it stands.
        protected void Leave()
        {
            NPC.EncourageDespawn(120);

            if (Flies)
            {
                NPC.velocity.Y -= 0.15f;
                NPC.velocity.X *= 0.98f;
            }
            else
            {
                Walk(0f, 0.3f, false);
            }
        }

        protected void Fly(Vector2 to, float speed, float inertia)
        {
            Vector2 want = (to - NPC.Center).SafeNormalize(Vector2.Zero) * speed;
            NPC.velocity = (NPC.velocity * (inertia - 1f) + want) / inertia;
        }

        // Falling on its prey it does not dive into the ground: level with it, it sweeps up again.
        protected void Sweep(Player prey)
        {
            if (NPC.velocity.Y > 0f && NPC.Bottom.Y > prey.Bottom.Y)
            {
                NPC.velocity.Y = NPC.velocity.Y * 0.7f - 1f;
            }
        }

        protected void Face(float towardX)
        {
            NPC.direction = towardX > NPC.Center.X ? 1 : -1;
        }

        // On its feet: toward this speed, over steps, and down through platforms when what it wants is below.
        protected void Walk(float speed, float grip, bool down, bool throughWalls = false)
        {
            NPC.velocity.X += Math.Clamp(speed - NPC.velocity.X, -grip, grip);
            NPC.velocity.Y = Math.Min(NPC.velocity.Y + 0.4f, 13f);
            Landed = false;
            Blocked = false;

            if (throughWalls)
            {
                return;
            }

            Vector2 lift = new Vector2(NPC.width / 2f - FeetWidth / 2f, NPC.height - FeetHeight);
            Vector2 feet = NPC.position + lift;
            Vector2 want = NPC.velocity;
            Collision.StepUp(ref feet, ref NPC.velocity, FeetWidth, FeetHeight, ref NPC.stepSpeed, ref NPC.gfxOffY);
            NPC.velocity = Collision.TileCollision(feet, NPC.velocity, FeetWidth, FeetHeight, down, down);
            Landed = want.Y > 0f && NPC.velocity.Y < want.Y;
            Blocked = Math.Abs(NPC.velocity.X - want.X) > 0.01f;
            NPC.position = feet - lift;
        }

        // Stalking: it walks up to its prey, jumps what is in its way, and says when it is time to leap (it has been
        // getting nowhere, or its prey is out of reach of legs).
        protected bool Stalk(Player prey, float speed, float near)
        {
            float dx = prey.Center.X - NPC.Center.X;
            bool close = Math.Abs(dx) < near;

            Face(prey.Center.X);
            Walk(close ? 0f : Math.Sign(dx) * speed * Pace, 0.18f, prey.Bottom.Y > NPC.Bottom.Y + 20f);

            if (Landed && Blocked && !close)
            {
                NPC.velocity.Y = -9f;
            }

            bool stuck = !close && Math.Abs(NPC.velocity.X) < 0.6f || Math.Abs(prey.Bottom.Y - NPC.Bottom.Y) > 200f ||
                Math.Abs(dx) > 800f;
            lost = stuck ? lost + 1 : Math.Max(0, lost - 2);

            return lost > 70;
        }

        // A leap that comes down on this spot, through whatever stands between: the server sets it off.
        protected const int LeapTicks = 46;

        protected void Leap(Vector2 onto)
        {
            lost = 0;
            Vector2 way = onto - NPC.Bottom;
            NPC.velocity = new Vector2(Math.Clamp(way.X / LeapTicks, -15f, 15f),
                Math.Clamp(way.Y / LeapTicks - 0.2f * LeapTicks, -19f, -5f));
            NPC.netUpdate = true;
        }

        // In the air on that leap; true when it lands (a thud, dust, and the ground shakes near it).
        protected bool Leaping(Player prey)
        {
            bool buried = Collision.SolidCollision(NPC.Bottom - new Vector2(FeetWidth / 2f, FeetHeight), FeetWidth, FeetHeight);
            bool above = prey != null && NPC.Bottom.Y < prey.Top.Y - 8f;

            Walk(NPC.velocity.X, 0f, above, throughWalls: NPC.velocity.Y < 0f || buried && Clock < LeapTicks * 3);

            if (!Landed)
            {
                return false;
            }

            Thud(NPC.Bottom);
            return true;
        }

        protected void Thud(Vector2 at)
        {
            if (Main.dedServ)
            {
                return;
            }

            SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.55f, Pitch = -0.5f }, at);

            for (int i = 0; i < 26; i++)
            {
                Dust.NewDustDirect(at - new Vector2(NPC.width * 0.6f, 8f), (int)(NPC.width * 1.2f), 8, DustID.Smoke,
                    Main.rand.NextFloat(-4f, 4f), -1.4f, 110, default, 1.7f);
            }

            if (Vector2.DistanceSquared(Main.LocalPlayer.Center, at) < 700f * 700f)
            {
                Main.instance.CameraModifiers.Add(new PunchCameraModifier(at, Vector2.UnitY, 5f, 6f, 16, 900f, FullName));
            }
        }

        // One shot, fired by the server. hit = what it should take off a player: a hostile shot
        // hurts a player for twice its own damage (vanilla's Projectile.Damage, read off
        // tModLoader.dll), so it carries half -- the way vanilla's own enemies fire
        // (NPC.GetAttackDamage_ForProjectiles: the normal and the expert value).
        protected void Shoot<T>(Vector2 from, Vector2 velocity, int hit) where T : MythicShot
        {
            if (!Server)
            {
                return;
            }

            int damage = NPC.GetAttackDamage_ForProjectiles(hit / 2f, hit * 0.4f);
            MythicShot.Fire(NPC.GetSource_FromAI(), from, velocity, ModContent.ProjectileType<T>(), damage, 2f, wild: true);
        }
    }
}
