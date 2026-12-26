using System.IO;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Particles;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Bosses;

namespace Eternia.Content.NPCs.Bosses
{
    // PROTOTYPE-01 WITH NO SOUL TO COPY: THE CHAINED VESSEL (D-079, 2026-12-25; the owner's design, D-056).
    // Woken by someone without a class Soul it copies nobody: bare bone and iron, held by its great chains.
    // It fights with the machine's own old attacks (PrototypeBoss: the rush of claws, the volley, the lance,
    // the wisps, the chain lash), now in phrases like every form, and with two of its own:
    //
    //   * PENDULUM (phases 1 and 2): its chains come down out of the sky, take it by the wrists and hoist it to
    //     one side; the arc it will cross is drawn in the air; then it swings through you, from side to side.
    //     High at both ends: go under it there. 2 / 3 swings; from phase 2 it throws bolts from each end.
    //   * FREE FALL (phase 3, its chains broken): it leaps out of sight, a line marks where, and it comes down
    //     on you with a ring of its light. Three times.
    public class PrototypeChainedForm : PrototypeForm
    {
        public PrototypeChainedForm(PrototypeBoss boss) : base(boss)
        {
            Rig = new PrototypeRig(boss, Sheet, new PrototypeRig.Pose(0f, 0f, -16f, 6f, 10f, 22f, 46f, 10f, -40f, -14f));
        }

        public override string Sheet => "Prototype01";

        public const int Pendulum = 0;
        public const int FreeFall = 1;

        private const int BoltDamage = 20;
        private const int RingDamage = 28;

        // --- Synced: what an attack locked in (SendExtraAI) -------------------------------------
        private Vector2 pivot;     // where the chains hang from while it swings
        private float way = -1f;   // the end of the arc it is on, or swings from (-1 left, 1 right)

        private int Facing => NPC.spriteDirection == 1 ? 1 : -1;

        private static bool Server => Main.netMode != NetmodeID.MultiplayerClient;

        private static readonly int[][] First =
        {
            new[] { PrototypeBoss.LashAction, PrototypeBoss.VolleyAction },
            new[] { PrototypeBoss.RushAction, PrototypeBoss.LashAction },
            new[] { FormAction(Pendulum), PrototypeBoss.VolleyAction },
        };

        private static readonly int[][] Second =
        {
            new[] { FormAction(Pendulum), PrototypeBoss.SeekersAction },
            new[] { PrototypeBoss.LashAction, PrototypeBoss.RushAction, PrototypeBoss.VolleyAction },
            new[] { PrototypeBoss.LanceAction, FormAction(Pendulum), PrototypeBoss.LashAction },
        };

        private static readonly int[][] Third =
        {
            new[] { FormAction(FreeFall), PrototypeBoss.LashAction },
            new[] { PrototypeBoss.RushAction, PrototypeBoss.VolleyAction, FormAction(FreeFall) },
            new[] { PrototypeBoss.SeekersAction, PrototypeBoss.LanceAction, PrototypeBoss.CoreVentAction },
        };

        protected override int[][] Score(int phase) => phase == 1 ? First : phase == 2 ? Second : Third;

        // The machine's own waiting spot (PrototypeBoss.DoReposition), kept here so its phrases run together.
        public override bool Reposition(Player player, int phase, out Vector2 anchor, out float speed, out int hover)
        {
            float side = Boss.Core.X < player.Center.X ? -1f : 1f;
            anchor = player.Center + new Vector2(side * (phase == 1 ? 340f : 300f), -170f);
            speed = (phase == 3 ? 13f : phase == 2 ? 11f : 9f) * Boss.Speed;
            hover = phase == 3 ? 26 : phase == 2 ? 36 : 58;
            return true;
        }

        public override bool HoldsFacing =>
            Resting ||
            (Boss.CurrentAction == FormAction(Pendulum) && Boss.Step >= 1) ||
            (Boss.CurrentAction == PrototypeBoss.LashAction && Boss.ActionTimer >= 24) ||
            ((Boss.CurrentAction == PrototypeBoss.RushAction || Boss.CurrentAction == PrototypeBoss.LanceAction) && Boss.Step >= 1);

        public override void Act(int attack, Player player)
        {
            switch (attack)
            {
                case Pendulum: DoPendulum(player); break;
                case FreeFall: DoFreeFall(player); break;
                default: Boss.Done(); break;
            }
        }

        // ==========================================================================================
        // The pendulum
        // ==========================================================================================

        private const float ChainLong = 520f;
        private const float Lowest = 130f;        // its core passes this far over yours
        private const int Hoist = 40;
        private const int HoistLocks = 26;        // the arc stops following you
        private const int HangTime = 20;
        private const int SwingTicks = 52;
        private static readonly float Wide = MathHelper.ToRadians(56f);

        private int Swings => Boss.Phase == 1 ? 2 : 3;

        // The arc's angle from straight down (+ to the right) this tick.
        private float SwingAngle =>
            Boss.Step == 2 ? way * Wide * (float)System.Math.Cos(MathHelper.Pi * MathHelper.Clamp(Boss.ActionTimer / (float)SwingTicks, 0f, 1f)) : way * Wide;

        private Vector2 OnArc(float angle) => pivot + new Vector2((float)System.Math.Sin(angle), (float)System.Math.Cos(angle)) * ChainLong;

        private bool Swinging => Boss.CurrentAction == FormAction(Pendulum) && !Boss.Dying && !Boss.Turning;

        private void DoPendulum(Player player)
        {
            int t = Boss.ActionTimer;

            switch (Boss.Step)
            {
                case 0:
                    if (t == 1)
                    {
                        way = Boss.Core.X < player.Center.X ? -1f : 1f;
                        SoundEngine.PlaySound(SoundID.Item153 with { Pitch = -0.6f, Volume = 0.8f }, Boss.Core);
                    }

                    if (t == 14)
                    {
                        SoundEngine.PlaySound(SoundID.Unlock with { Pitch = -0.6f }, Boss.Core);
                        WristSparks(10, 5f);
                    }

                    if (t <= HoistLocks)
                    {
                        pivot = player.Center - new Vector2(0f, Lowest + ChainLong);
                    }

                    if (t == HoistLocks)
                    {
                        NPC.netUpdate = true;
                    }

                    NPC.velocity = t < 14 ? NPC.velocity * 0.85f : Capped((OnArc(way * Wide) - Boss.Core) * 0.16f, 24f);

                    if (t >= Hoist)
                    {
                        NPC.spriteDirection = way < 0f ? 1 : -1;
                        Boss.Next(1);
                    }

                    break;

                case 1:
                    // It hangs at the end of the arc, straining.
                    NPC.velocity = Capped((OnArc(way * Wide) - Boss.Core) * 0.25f, 20f);

                    if (t == 6 && Boss.Phase >= 2)
                    {
                        SoundEngine.PlaySound(SoundID.Item33, Boss.Core);

                        if (Server)
                        {
                            Vector2 to = (player.Center - Boss.Core).SafeNormalize(Vector2.UnitY);

                            for (int i = -1; i <= 1; i++)
                            {
                                Shoot(Boss.Core, to.RotatedBy(0.24f * i) * 7.5f, ModContent.ProjectileType<PrototypePlasmaBolt>(), BoltDamage);
                            }
                        }
                    }

                    if (t == HangTime - 8)
                    {
                        SoundEngine.PlaySound(SoundID.NPCHit4 with { Pitch = -0.7f, Volume = 0.7f }, Boss.Core);
                    }

                    if (t >= HangTime)
                    {
                        SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.9f }, Boss.Core);
                        Boss.Next(2);
                    }

                    break;

                case 2:
                    NPC.velocity = OnArc(SwingAngle) - Boss.Core;

                    if (t == SwingTicks / 3)
                    {
                        SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.7f }, Boss.Core);
                    }

                    if (t >= SwingTicks)
                    {
                        way = -way;
                        NPC.spriteDirection = way < 0f ? 1 : -1;
                        Boss.Reps++;

                        if (Boss.Reps < Swings)
                        {
                            // The next arc is hung a step nearer to you.
                            pivot.X += MathHelper.Clamp(player.Center.X - pivot.X, -170f, 170f);
                            Boss.Next(1);
                        }
                        else
                        {
                            SoundEngine.PlaySound(SoundID.Unlock with { Pitch = -0.2f }, Boss.Core);
                            WristSparks(12, 6f);
                            NPC.velocity = new Vector2(way * 4f, 2f);
                            Boss.Next(3);
                        }
                    }

                    break;

                default:
                    NPC.velocity *= 0.92f;

                    if (t >= 24)
                    {
                        Boss.Done();
                    }

                    break;
            }
        }

        private static Vector2 Capped(Vector2 v, float most) => v.Length() > most ? v.SafeNormalize(Vector2.Zero) * most : v;

        private void WristSparks(int count, float force)
        {
            if (Main.dedServ)
            {
                return;
            }

            ParticleBursts.Sparks(Rig.Wrist, new Color(142, 128, 168), count, force, 24);
            ParticleBursts.Sparks(Rig.FreeWrist, new Color(142, 128, 168), count, force, 24);
        }

        // ==========================================================================================
        // The free fall
        // ==========================================================================================

        private const int Crouch = 16;
        private const int Rise = 16;
        private const int Hunts = 18;
        private const int FallWarning = 18;
        private const int Falls = 3;

        private void DoFreeFall(Player player)
        {
            int t = Boss.ActionTimer;

            switch (Boss.Step)
            {
                case 0:
                    NPC.velocity *= 0.8f;

                    if (t >= Crouch)
                    {
                        SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.7f }, Boss.Core);

                        if (!Main.dedServ)
                        {
                            ParticleBursts.Puff(Boss.Core + new Vector2(0f, 190f), new Color(90, 86, 104), 8, 40);
                        }

                        Boss.Next(1);
                    }

                    break;

                case 1:
                    NPC.velocity = new Vector2(NPC.velocity.X * 0.9f, -28f);

                    if (t >= Rise)
                    {
                        Boss.Next(2);
                    }

                    break;

                case 2:
                    // Over you; then it stops following you, and a line marks the way down.
                    if (t <= Hunts)
                    {
                        NPC.velocity = Capped((player.Center + new Vector2(player.velocity.X * 8f, -470f) - Boss.Core) * 0.22f, 30f);
                    }
                    else
                    {
                        NPC.velocity *= 0.5f;
                    }

                    if (t == Hunts + 1 && Server)
                    {
                        Warn(Boss.Core, MathHelper.PiOver2, FindGround(Boss.Core.X, player.Center.Y - 40f) - Boss.Core.Y, FallWarning);
                    }

                    if (t >= Hunts + FallWarning)
                    {
                        SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.8f }, Boss.Core);
                        Boss.Next(3);
                    }

                    break;

                case 3:
                    NPC.velocity = new Vector2(0f, System.Math.Min(34f, 12f + 5f * t));

                    if (Rig.Grounded || t >= 40)
                    {
                        SoundEngine.PlaySound(SoundID.Item14, Boss.Core);
                        Vector2 feet = new Vector2(Boss.Core.X, Rig.Grounded ? FindGround(Boss.Core.X, Boss.Core.Y + 40f) - 4f : Boss.Core.Y + 150f);

                        if (Server)
                        {
                            Shoot(feet, Vector2.Zero, ModContent.ProjectileType<PrototypeShockwave>(), RingDamage);
                        }

                        if (!Main.dedServ)
                        {
                            ShotFx.Punch(Boss.Core, 8f, 16);
                            ParticleBursts.Puff(feet, new Color(90, 86, 104), 12, 70);
                        }

                        Boss.Reps++;
                        NPC.velocity = Vector2.Zero;
                        Boss.Next(4);
                    }

                    break;

                default:
                    NPC.velocity *= 0.8f;

                    if (t >= (Boss.Reps < Falls ? 18 : 36))
                    {
                        if (Boss.Reps < Falls)
                        {
                            Boss.Next(1);
                        }
                        else
                        {
                            Boss.Done();
                        }
                    }

                    break;
            }
        }

        private void Shoot(Vector2 from, Vector2 velocity, int type, int damage)
        {
            if (!Server)
            {
                return;
            }

            Projectile.NewProjectile(
                NPC.GetSource_FromAI(), from, velocity, type,
                PrototypeBoss.Damage((int)(damage * Boss.DamageScale)), 2f, Main.myPlayer, 0f, 0f, Boss.Colour);
        }

        // ==========================================================================================
        // The pose: worked out every tick on every machine from the synced action, step and timer
        // ==========================================================================================

        private static readonly PrototypeRig.Pose Hangs = new PrototypeRig.Pose(4f, 30f, -64f, 40f, -34f, 58f, 152f, 164f);
        private static readonly PrototypeRig.Pose Dives = new PrototypeRig.Pose(66f, -54f, 30f, 44f, 56f, 62f, 90f, 80f);
        private static readonly PrototypeRig.Pose Throws = new PrototypeRig.Pose(-10f, -4f, -30f, 24f, 14f, 40f, 60f, 20f);

        public override void Update()
        {
            if (SharedPose())
            {
                return;
            }

            int t = Boss.ActionTimer;
            int step = Boss.Step;
            int action = Boss.CurrentAction;

            if (Boss.Arriving)
            {
                PoseArrival(t - RitualTicks);
            }
            else if (action == PrototypeBoss.RushAction)
            {
                // Both claws back; then it rakes with one and the other.
                float k = step == 1 ? MathHelper.Clamp(t / 13f, 0f, 1f) : 0f;
                Rig.Take(step == 0 ? PrototypeRig.Coil : step == 1 ? PrototypeRig.Lunge : Rig.Rest, step == 1 ? 0.4f : 0.22f);

                if (step <= 1)
                {
                    Rig.HandAngle = FaceAngle(step == 0 ? -140f : MathHelper.Lerp(-120f, 48f, EaseOutQuad(k)));
                    Rig.FreeAngle = FaceAngle(step == 0 ? 160f : MathHelper.Lerp(150f, -30f, k * k));
                    Rig.HandOut = Rig.FreeOut = step == 0 ? 68f : 84f;
                }
            }
            else if (action == PrototypeBoss.VolleyAction)
            {
                // A handful of light over its head, thrown on the beat.
                int beat = Boss.Phase == 3 ? 16 : 22;
                float k = t % beat / (float)beat;
                float up = k < 0.3f ? MathHelper.Lerp(10f, -132f, k / 0.3f) : k > 0.8f ? MathHelper.Lerp(-132f, 10f, (k - 0.8f) / 0.2f) : -132f;
                Rig.Take(Throws);
                Rig.HandAngle = FaceAngle(up);
                Rig.HandOut = 80f;
            }
            else if (action == PrototypeBoss.LanceAction)
            {
                Rig.Take(step == 0 ? PrototypeRig.Coil : Dives, step == 0 ? 0.2f : 0.4f);

                if (step == 1)
                {
                    Rig.HandAngle = FaceAngle(4f);
                    Rig.FreeAngle = FaceAngle(-6f);
                    Rig.HandOut = Rig.FreeOut = 86f;
                }
            }
            else if (action == PrototypeBoss.SeekersAction || action == PrototypeBoss.CoreVentAction)
            {
                Rig.Take(PrototypeRig.Open);
            }
            else if (action == PrototypeBoss.LashAction)
            {
                // The arm held out, still, while the chain flies from its wrist; the crack jolts it.
                bool out_ = t >= 12;
                Rig.Take(out_ ? PrototypeRig.Lunge : Rig.Rest, 0.14f);

                if (out_)
                {
                    int crack = t - 24 - PrototypeChainLash.Telegraph;
                    Rig.HandAngle = FaceAngle(-4f);
                    Rig.HandOut = 80f;
                    Rig.Shake = crack >= 0 && crack < 12 ? 2.4f : 0f;
                }
            }
            else if (action == FormAction(Pendulum))
            {
                if (step == 3 || (step == 0 && t < 14))
                {
                    Rig.Take(step == 3 ? PrototypeRig.Coil : Rig.Rest, 0.2f);
                }
                else
                {
                    float angle = step == 0 ? way * Wide * MathHelper.Clamp((t - 14) / 24f, 0f, 1f) : SwingAngle;
                    Rig.Take(Hangs, 0.2f);
                    Rig.Roll = -angle;
                    Rig.HandAngle = FaceAngle(-64f) + Rig.Roll;
                    Rig.FreeAngle = FaceAngle(-116f) + Rig.Roll;
                    Rig.HandOut = Rig.FreeOut = 84f;
                    Rig.Shake = step == 1 && t > HangTime - 10 ? 2.2f : 0f;
                }
            }
            else if (action == FormAction(FreeFall))
            {
                Rig.Take(step == 0 ? PrototypeRig.Coil : step == 1 ? PrototypeRig.Rear : step == 4 ? PrototypeRig.Kneel : PrototypeRig.Drop, step == 4 ? 0.4f : 0.26f);

                if (step == 2 || step == 3)
                {
                    // Both claws over its head, then under it.
                    Rig.HandAngle = FaceAngle(step == 2 ? -100f : 70f);
                    Rig.FreeAngle = FaceAngle(step == 2 ? -124f : 96f);
                    Rig.HandOut = Rig.FreeOut = 84f;
                }
            }
            else
            {
                Rig.Take(Rig.Rest, 0.12f);
            }
        }

        // ==========================================================================================
        // The entrance (D-071, D-079): it is let down out of the sky on its own chains, notch by notch, like
        // something kept; it hangs, spent; it lifts its head, tears loose and drops on its knee.
        // ==========================================================================================

        public override Color SoulColour => new Color(215, 123, 255);

        private const int Lowers = 6;
        private const int Lowered = 90;
        private const int Notches = 3;
        private const int Stirs = 108;
        private const int Tears = 134;
        private const int Down = 146;
        private const int Rises = 158;

        private float FloorOf(Vector2 spot, int side) => FindGround(spot.X + side * 290f, spot.Y - 60f);

        protected override Vector2 ArrivalCenter(int t, Vector2 spot, int side)
        {
            Vector2 lift = Boss.Core - NPC.Center;
            float floor = FloorOf(spot, side);
            Vector2 hung = new Vector2(spot.X + side * 290f, floor - 300f);

            if (t < Tears)
            {
                float u = MathHelper.Clamp((t - Lowers) / (float)(Lowered - Lowers), 0f, 0.9999f) * Notches;
                float k = ((int)u + EaseOutQuad(MathHelper.Clamp((u - (int)u) * 1.7f, 0f, 1f))) / Notches;
                float swing = 9f * (float)System.Math.Sin(t * 0.07f) * MathHelper.Clamp(t / 60f, 0f, 1f);
                return hung + new Vector2(swing, -900f * (1f - k)) - lift;
            }

            float fall = MathHelper.Clamp((t - Tears) / (float)(Down - Tears), 0f, 1f);
            float stand = floor - (t < Rises ? 150f : MathHelper.Lerp(150f, Rig.FootDrop, MathHelper.Clamp((t - Rises) / 16f, 0f, 1f)));
            return new Vector2(hung.X, MathHelper.Lerp(hung.Y, stand, fall * fall)) - lift;
        }

        protected override float ArrivalAlpha(int t) => t / 6f;

        protected override void ArrivalEffects(int t, Vector2 spot, int side)
        {
            for (int n = 0; n < Notches; n++)
            {
                if (t == Lowers + 16 + n * (Lowered - Lowers) / Notches)
                {
                    SoundEngine.PlaySound(SoundID.Unlock with { Pitch = -0.7f + 0.1f * n, Volume = 0.9f }, Boss.Core);
                    SoundEngine.PlaySound(SoundID.NPCHit4 with { Pitch = -0.6f, Volume = 0.6f }, Boss.Core);
                    WristSparks(6, 4f);
                }
            }

            if (t == Stirs)
            {
                SoundEngine.PlaySound(SoundID.NPCHit54 with { Pitch = -0.6f, Volume = 0.8f }, Boss.Core);
            }
            else if (t == Tears)
            {
                SoundEngine.PlaySound(SoundID.Unlock with { Pitch = -0.2f }, Boss.Core);
                SoundEngine.PlaySound(SoundID.NPCHit4 with { Pitch = -0.2f }, Boss.Core);
                WristSparks(24, 9f);
            }
            else if (t == Down)
            {
                SoundEngine.PlaySound(SoundID.Item14 with { Pitch = -0.2f, Volume = 0.8f }, Boss.Core);

                if (!Main.dedServ)
                {
                    ShotFx.Punch(Boss.Core, 7f, 14);
                    ParticleBursts.Puff(new Vector2(Boss.Core.X, FloorOf(spot, side) - 6f), new Color(90, 86, 104), 12, 80);
                }
            }
            else if (t == Rises)
            {
                SoundEngine.PlaySound(SoundID.Roar, Boss.Core);
            }
        }

        private void PoseArrival(int t)
        {
            if (t < Tears)
            {
                Rig.Take(PrototypeRig.Hung, 0.3f);
                Rig.HandAngle = FaceAngle(-62f);
                Rig.FreeAngle = FaceAngle(-118f);
                Rig.HandOut = Rig.FreeOut = 82f;
                Rig.Shake = t < Stirs ? 0f : 3f * (t - Stirs) / (Tears - Stirs);
            }
            else
            {
                Rig.Take(t < Rises ? PrototypeRig.Kneel : t < Rises + 14 ? PrototypeRig.Rear : Rig.Rest, 0.3f);
            }
        }

        // ==========================================================================================
        // Drawing
        // ==========================================================================================

        public override void DrawBehind(SpriteBatch spriteBatch, Vector2 screenPos, Color tint, float opacity)
        {
            // The arc it is about to cross, dotted in the air.
            if (!Swinging || Boss.Step > 1 || (Boss.Step == 0 && Boss.ActionTimer < 16))
            {
                return;
            }

            float strength = Boss.Step == 0 ? 0.35f * MathHelper.Clamp((Boss.ActionTimer - 16) / 12f, 0f, 1f) : 0.35f + 0.4f * Boss.ActionTimer / HangTime;
            Color light = ShotFx.Light(Boss.Light);

            for (int i = -17; i <= 17; i += 2)
            {
                float a = Wide * i / 18f;
                ShotFx.Arc(spriteBatch, OnArc(a - 0.024f), OnArc(a + 0.024f), screenPos, light, 0f, 0, strength * opacity, 2);
            }
        }

        // Its great chains, besides the breather's: the ones it swings from, and the ones it is let down on.
        public override void DrawBonds(bool over, float opacity)
        {
            bool arriving = Boss.Arriving;

            if (!arriving && !Swinging)
            {
                base.DrawBonds(over, opacity);
                return;
            }

            float side = Facing * (over ? 1f : -1f);
            Vector2 wrist = over ? Rig.Wrist : Rig.FreeWrist;
            float shade = over ? 1f : 0.72f;
            int t = arriving ? Boss.ActionTimer - RitualTicks : Boss.ActionTimer;
            Vector2 sky = arriving
                ? Boss.Core + new Vector2(side * 110f, -900f)
                : pivot + new Vector2(side * 24f, 0f) + (pivot - Boss.Core).SafeNormalize(-Vector2.UnitY) * 420f;

            int torn = arriving ? t - Tears : Boss.Step == 3 ? t : -1;

            if (torn >= 0)
            {
                // Let go: they whip back up.
                if (torn < 16)
                {
                    float k = torn / 16f;
                    Rig.DrawChain(sky, Vector2.Lerp(wrist, sky, 0.12f + 0.88f * k), 0f, 26f * (1f - k), shade);
                }
            }
            else if (!arriving && Boss.Step == 0 && t < 14)
            {
                float k = t / 14f;
                Vector2 from = Boss.Core + new Vector2(side * 110f, -760f);
                Rig.DrawChain(from, Vector2.Lerp(from, wrist, k * k), 0f, 10f * (1f - k), shade);
            }
            else
            {
                Rig.DrawChain(sky, wrist, 0f, Rig.Shake, shade);
            }
        }

        public override void Draw(SpriteBatch spriteBatch, Vector2 screenPos, Color tint, float opacity, int dying)
        {
            if (dying < PrototypeBoss.RigHolds)
            {
                Rig.DrawFrontArm();
                Rig.DrawGrip(true);
            }
        }

        // ==========================================================================================
        // Sync
        // ==========================================================================================

        public override void Send(BinaryWriter writer)
        {
            writer.Write(pivot.X);
            writer.Write(pivot.Y);
            writer.Write(way);
        }

        public override void Receive(BinaryReader reader)
        {
            pivot = new Vector2(reader.ReadSingle(), reader.ReadSingle());
            way = reader.ReadSingle();
        }
    }
}
