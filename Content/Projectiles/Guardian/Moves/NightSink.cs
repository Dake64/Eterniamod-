using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Held;

namespace Eternia.Content.Projectiles.Guardian.Moves
{
    // SINK (the Nightfall Barrier, D-077): the shield turns to the bearer, opens, and closes after them. They
    // come out on the far side of the foe, already striking. own is not used; Projectile.velocity is the
    // place they come out at (its feet), chosen by its owner's client (Way) with room to stand in it.
    public class NightSink : ShieldMove
    {
        private const float Gone = 0.28f, Back = 0.45f, Strikes = 0.55f;

        private static readonly Color Violet = new Color(132, 92, 226);
        private static readonly Color Corona = new Color(255, 170, 70);
        private static readonly Color Pale = new Color(255, 232, 170);
        private static readonly Color Void = new Color(14, 9, 26);

        private Vector2 left;
        private bool crossed;

        private Vector2 Place => Projectile.velocity;

        protected override bool LeavesArm => T < Strikes;

        // The foe by the cursor and the place behind it, or null: nobody in reach, or no room there.
        public static (NPC Foe, Vector2 Place)? Way(Player player)
        {
            NPC foe = null;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (npc.CanBeChasedBy() && Vector2.Distance(npc.Center, player.Center) < NightfallBarrier.SinkRange &&
                    Vector2.Distance(npc.Center, Main.MouseWorld) < NightfallBarrier.SinkCursor + npc.width / 2f &&
                    (foe == null || Vector2.DistanceSquared(npc.Center, Main.MouseWorld) < Vector2.DistanceSquared(foe.Center, Main.MouseWorld)) &&
                    Collision.CanHitLine(player.position, player.width, player.height, npc.position, npc.width, npc.height))
                {
                    foe = npc;
                }
            }

            if (foe == null)
            {
                return null;
            }

            int side = foe.Center.X >= player.Center.X ? 1 : -1;

            // beside its feet, or higher, until the body fits
            for (int up = 0; up <= 6; up++)
            {
                for (int away = 0; away <= 2; away++)
                {
                    Vector2 feet = new Vector2(foe.Center.X + side * (foe.width / 2f + 20f + 14f * away), foe.Bottom.Y - up * 16f);

                    if (!Collision.SolidCollision(feet - new Vector2(player.width / 2f, player.height), player.width, player.height - 1))
                    {
                        return (foe, feet);
                    }
                }
            }

            return null;
        }

        protected override void Start()
        {
            left = Owner.Bottom;
            SoundEngine.PlaySound(SoundID.Item8 with { Volume = 0.8f, Pitch = -0.5f }, Owner.Center);
        }

        protected override void Move()
        {
            if (!crossed && T >= 0.36f)
            {
                Cross();
            }

            // (on every client, a tick at a time: nobody is drawn, nobody is touched)
            if (T >= Gone && T < Strikes)
            {
                Owner.GetModPlayer<ShieldMovePlayer>().Vanish(2);
            }

            float push = T < Back ? 0f : T < Strikes ? -0.5f * Span(Back, Strikes) : MathHelper.Lerp(-0.5f, 1f, EaseOut(Span(Strikes, 0.7f))) * (1f - Span(0.82f, 1f));
            Angle = Facing > 0 ? 0f : MathHelper.Pi;
            Hand = Shoulder + Angle.ToRotationVector2() * (8f + 15f * push) + new Vector2(0f, 2f);
            Reach = 12f;
            Lean = T < Gone ? 0.3f * Span(0f, Gone) : 0.22f * Math.Max(0f, push);
        }

        // On every client: the body is there now, and looks back at the foe.
        private void Cross()
        {
            crossed = true;
            Projectile.ai[2] = Facing > 0 ? MathHelper.Pi : 0f;

            if (Projectile.owner == Main.myPlayer)
            {
                Owner.position = Place - new Vector2(Owner.width / 2f, Owner.height);
                Owner.velocity = Vector2.Zero;
                Owner.fallStart = (int)(Owner.position.Y / 16f);
                Owner.GetModPlayer<ShieldMovePlayer>().Cover(Duration - Age);

                if (Main.netMode == NetmodeID.MultiplayerClient)
                {
                    NetMessage.SendData(MessageID.PlayerControls, -1, -1, null, Owner.whoAmI);
                }
            }

            SoundEngine.PlaySound(SoundID.Item8 with { Volume = 0.8f, Pitch = 0.2f }, Place);

            if (!Main.dedServ)
            {
                ParticleBursts.Ring(Place - new Vector2(0f, 22f), Violet, 40f, 6f, 14, 3);
            }
        }

        protected override void Posed(Player owner)
        {
            base.Posed(owner);

            // the holes are drawn with the world while there is no body to draw them with
            if (owner.GetModPlayer<ShieldMovePlayer>().Vanished)
            {
                owner.heldProj = -1;
            }
        }

        protected override bool Cuts => T >= Strikes && T <= 0.8f;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float from = Owner.Center.X - Facing * 6f, to = Hand.X + Facing * 34f;
            return targetHitbox.Intersects(new Rectangle((int)Math.Min(from, to), (int)Hand.Y - 34, (int)Math.Abs(to - from), 66));
        }

        protected override Vector2? Throws(NPC target) => new Vector2(Facing * 6f, -3f);

        protected override int StopTicks(NPC.HitInfo hit) => 5;

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            SoundEngine.PlaySound(SoundID.Item71 with { Volume = 0.8f, Pitch = -0.3f }, target.Center);
            ParticleBursts.Sparks(target.Center, Corona, 14, 5f, 22);
            ShotFx.Punch(target.Center, 4f, 9);
        }

        protected override void DrawMove(Color light)
        {
            // the hole it leaves by, then the one it comes out of: an eclipse standing on its edge
            if (T < 0.42f)
            {
                Eclipse(left - new Vector2(0f, 22f), (float)Math.Sin(Span(0f, 0.42f) * MathHelper.Pi));
            }

            if (T >= 0.36f && T < 0.72f)
            {
                Eclipse(Place - new Vector2(0f, 22f), (float)Math.Sin(Span(0.36f, 0.72f) * MathHelper.Pi));
            }

            if (T < Gone)
            {
                DrawShield(Hand, Upright(Angle), light, 3, new Vector2(1f - 0.8f * Span(0f, Gone), 1f + 0.2f * Span(0f, Gone)));
            }
            else if (T >= Strikes)
            {
                DrawShield(Hand, Upright(Angle), light, 3);
            }
        }

        private static void Eclipse(Vector2 at, float open)
        {
            float wide = 5f + 17f * open, tall = 34f * open;

            if (tall < 4f)
            {
                return;
            }

            ArtCells.Begin();

            for (float y = -tall - 6f; y <= tall + 6f; y += 2f)
            {
                for (float x = -wide - 6f; x <= wide + 6f; x += 2f)
                {
                    float d = (float)Math.Sqrt(x * x / (wide * wide) + y * y / (tall * tall));
                    float flare = 1.12f + 0.1f * (float)Math.Sin(Math.Atan2(y, x) * 7f + Main.GlobalTimeWrappedHourly * 9f);

                    if (d < 0.86f)
                    {
                        ArtCells.Dot(at + new Vector2(x, y), Void);
                    }
                    else if (d < 1f)
                    {
                        ArtCells.Dot(at + new Vector2(x, y), Violet);
                    }
                    else if (d < flare)
                    {
                        ArtCells.Dot(at + new Vector2(x, y), (d < 1.07f ? Pale : Corona) * open);
                    }
                }
            }

            ArtCells.End(Color.White, Color.Transparent);
        }
    }
}
