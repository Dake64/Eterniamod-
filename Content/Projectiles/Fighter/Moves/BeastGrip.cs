using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Fighter;
using Eternia.Content.NPCs;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Fighter.Moves
{
    // THE BLOODFEAST GAUNTLETS GRAB (D-077): the right click takes hold of a small foe, lifts it and
    // feeds on it while the button is down; let go, and it is thrown at the cursor, a body that breaks on
    // whoever it meets (ThrownBody). What is too big to lift -- a boss -- is BITTEN instead: three
    // mouthfuls, and they feed.
    //
    // The server and every client put the held foe in the hands (GrippedNPC); only its owner's client
    // decides whom, and when to let go.
    //
    // own: 0 a grab at nobody, 1 holding, 2 the throw, 3 the bite.
    public class BeastGrip : FistMove
    {
        public const int Miss = 0, Hold = 1, Toss = 2, Bite = 3;

        private static readonly Color Blood = new Color(196, 32, 48);
        private static readonly Color Fang = new Color(255, 236, 214);

        private bool listened;

        protected override bool Wields(Item item) => item.ModItem is BloodfeastGauntlets;

        protected override Button Listens => Own == Hold ? Button.Right : Button.None;

        protected override float Worth => BloodfeastGauntlets.ChewDamage;

        // Whom (its owner's client, as it begins).
        public void Take(int npc)
        {
            Foe = npc;
            Projectile.netUpdate = true;
        }

        protected override void Start() => SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.45f }, Owner.Center);

        // Where the foe is held: over the shoulder, a little before the head.
        private Vector2 Lifted(NPC foe) => Shoulder + new Vector2(Facing * (12f + foe.width * 0.35f), (-20f - foe.height * 0.35f) * Owner.gravDir);

        protected override void Move()
        {
            bool mine = Projectile.owner == Main.myPlayer;
            Vector2 way = Aim.ToRotationVector2();
            Reach = 16f;

            switch (Own)
            {
                case Hold:
                {
                    if (Held is not NPC foe)
                    {
                        // it died in the hands
                        if (mine)
                        {
                            Turn(Toss, 8);
                            UseFor(8);
                            Move();
                        }

                        return;
                    }

                    FollowAim();
                    Owner.GetModPlayer<FistMovePlayer>().Touch(Foe);
                    Vector2 to = Vector2.Lerp(foe.Center, Lifted(foe), Age < 6 ? 0.4f : 1f);

                    // (no foe is pushed into a wall: it stays closer)
                    for (int i = 0; i < 4 && Collision.SolidCollision(to - foe.Size / 2f, foe.width, foe.height); i++)
                    {
                        to = Vector2.Lerp(to, Owner.Center, 0.3f);
                    }

                    float shake = 2f * (float)Math.Sin(Age * 1.7f);
                    foe.Center = to + new Vector2(shake, 0f);
                    foe.velocity = Vector2.Zero;
                    GrippedNPC.Hold(foe);

                    if (Main.netMode == NetmodeID.Server && Age % 6 == 0)
                    {
                        foe.netUpdate = true;
                    }

                    // both arms up to it
                    Angle = (foe.Center + new Vector2(-Facing * 8f, 0f) - Shoulder).ToRotation();
                    Hand = Shoulder + Angle.ToRotationVector2() * 15f;
                    OtherAngle = (foe.Center + new Vector2(Facing * 10f, 0f) - Shoulder).ToRotation();
                    OtherHand = Shoulder + OtherAngle.ToRotationVector2() * 14f;
                    Lean = -0.1f;

                    if (mine)
                    {
                        if (Age % BloodfeastGauntlets.ChewEvery == 0)
                        {
                            Again();
                        }

                        if (Age >= Duration - 1 || (listened && !Pressed && Age >= 9))
                        {
                            Throw(foe);
                            Move();
                            return;
                        }

                        listened = true;
                    }

                    return;
                }

                case Toss:
                {
                    // both arms over the head and down
                    float down = EaseOut(Span(0f, 0.5f));
                    Angle = Aim + Facing * MathHelper.Lerp(-1.4f, 0.25f, down);
                    Hand = Shoulder + Angle.ToRotationVector2() * 15f;
                    OtherAngle = Aim + Facing * MathHelper.Lerp(-1.7f, 0f, down);
                    OtherHand = Shoulder + OtherAngle.ToRotationVector2() * 14f;
                    Lean = MathHelper.Lerp(-0.15f, 0.35f, down) * (1f - Span(0.7f, 1f));
                    return;
                }

                default:
                {
                    float deep = Thrust(0.1f, 0.35f, 0.75f, 7f);
                    Reach = 16f;
                    OtherHand = Shoulder + (Aim - Facing * 0.5f).ToRotationVector2() * (8f + 7f * Math.Max(0f, deep));
                    OtherAngle = Aim - Facing * 0.4f;
                    Angle = Aim + Facing * 0.3f;
                    Hand = Shoulder + (Aim + Facing * 0.3f).ToRotationVector2() * (8f + 7f * Math.Max(0f, deep));
                    Lean = 0.3f * Math.Max(0f, deep);

                    if (Own == Bite && mine && Age > 0 && Age % BloodfeastGauntlets.MouthfulTicks == 0)
                    {
                        Again();
                    }

                    return;
                }
            }
        }

        // Its owner's client: away it goes.
        private void Throw(NPC foe)
        {
            Vector2 to = (Main.MouseWorld - foe.Center).SafeNormalize(Aim.ToRotationVector2());
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), foe.Center, to * BloodfeastGauntlets.ThrowSpeed,
                ModContent.ProjectileType<ThrownBody>(), Math.Max(1, (int)(Projectile.damage * BloodfeastGauntlets.ThrowDamage + 0.5f)), 5f, Projectile.owner, Foe);
            Projectile.ai[2] = to.ToRotation();
            Turn(Toss, 14);
            UseFor(14);
        }

        private int Beat => Own == Hold ? BloodfeastGauntlets.ChewEvery : BloodfeastGauntlets.MouthfulTicks;

        protected override bool Cuts => Own switch
        {
            Hold => Age % Beat >= Beat - 4,
            Bite => Age % Beat is >= 3 and <= 6,
            _ => false
        };

        public override bool? CanHitNPC(NPC target) => target.whoAmI == Foe ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => true;

        protected override int StopTicks(NPC.HitInfo hit) => 0;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
            modifiers.SourceDamage *= Own == Hold ? BloodfeastGauntlets.ChewDamage : BloodfeastGauntlets.MouthfulDamage;
            modifiers.Knockback *= 0f;
        }

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            SoundEngine.PlaySound(SoundID.NPCHit18 with { Volume = 0.6f, Pitch = 0.1f, PitchVariance = 0.15f }, target.Center);

            if (Own == Bite)
            {
                BloodfeastGauntlets.Feed(Owner, BloodfeastGauntlets.MouthfulLife);
            }
        }

        protected override void Effects()
        {
            if (Held is NPC foe && Cuts && Age % 2 == 0)
            {
                ShotFx.Shards(foe.Center + Main.rand.NextVector2Circular(foe.width * 0.3f, foe.height * 0.3f), Blood, 2, 2.6f, 0.22f, 26, glowing: false);
            }

            if (Own == Toss && ReachesTick(1))
            {
                SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.7f, Volume = 1.1f }, Owner.Center);
            }
        }

        protected override void DrawMove(Color light)
        {
            DrawOther(light);
            DrawGauntlet(Hand, Angle, light);

            if (Own is not (Hold or Bite) || Held is not NPC foe)
            {
                return;
            }

            // the jaws: two rows of fangs of blood that close on it, open, and close again
            float beat = Age % Beat / (float)Beat;
            float shut = Own == Hold ? Span01(beat, 0.55f, 0.8f) : Span01(beat, 0.1f, 0.4f);
            float fade = Own == Hold ? Math.Min(1f, beat * 2f) : 1f - Span01(beat, 0.7f, 1f);
            float wide = Math.Min(foe.width, 90f) * 0.5f + 10f;
            float tall = Math.Min(foe.height, 90f) * 0.5f + 12f;
            int fangs = Math.Max(3, (int)(wide / 7f));
            ArtCells.Begin();

            for (int jaw = -1; jaw <= 1; jaw += 2)
            {
                for (int i = 0; i < fangs; i++)
                {
                    float x = (i + 0.5f) / fangs * 2f - 1f;
                    float bow = 1f - x * x * 0.45f;
                    float root = tall * bow * MathHelper.Lerp(1.25f, 0.55f, shut);
                    float length = tall * (0.62f - 0.22f * Math.Abs(x)) * (i % 2 == 0 ? 1f : 0.7f);
                    Vector2 from = foe.Center + new Vector2(x * wide, jaw * root);
                    ArtCells.Strip(from, new Vector2(0f, -jaw), length, 5f, (s, b) =>
                        Math.Abs(b) > 5f * (1f - s / length) ? Color.Transparent : s < 5f ? Blood : b * jaw > 0f ? Fang : new Color(214, 168, 150));
                }
            }

            ArtCells.End(Color.White, new Color(74, 8, 20), fade * 0.95f);
        }

        private static float Span01(float at, float from, float to) => MathHelper.Clamp((at - from) / (to - from), 0f, 1f);
    }
}
