using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Warrior;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Warrior.Finishers;

namespace Eternia.Content.Projectiles.Warrior.Moves
{
    // THE CHLOROPHYTE HEMOBLADE IS THROWN (D-077): it leaves the hand spinning like a seed on the wind, goes
    // to the cursor and stays there sawing for as long as the button is held, following it; let go and it
    // flies home. Every few bites it sheds its petals (Finishers.LeafPetal), which hunt on their own. It
    // never cuts from the hand.
    //
    // velocity: where it is wanted, from the swordsman.
    public class SpinningHemoblade : HeldMove
    {
        private const float Speed = 21f;
        private const float Wide = 38f;         // half of what it covers, spinning

        private static readonly Color Leaf = new Color(125, 235, 105);
        private static readonly Color Vein = new Color(236, 60, 84);

        private Vector2 spot;
        private Vector2 way;
        private float spin;
        private int flown;
        private int bites;
        private bool homing;
        private bool home;

        protected override bool Wields(Item item) => item.ModItem is ChlorophyteHemoblade;

        protected override Button Listens => Button.Left;

        // The use lasts until it is back in the hand.
        protected override bool Waits => !home;

        protected override bool Over => home;

        protected override Vector2 Point => spot;

        protected override void Start()
        {
            SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.2f }, Owner.Center);
        }

        protected override void Move()
        {
            if (flown++ == 0)
            {
                spot = Shoulder + Aim.ToRotationVector2() * 20f;
                way = Aim.ToRotationVector2() * Speed;
            }

            // out at least a moment, so a click is a throw too
            homing |= flown > ChlorophyteHemoblade.LeastFlight && !Pressed;

            if (!homing)
            {
                Follow(ChlorophyteHemoblade.Range);
            }

            Vector2 to = (homing ? Shoulder : Wanted) - spot;
            float far = to.Length();
            float pace = homing ? Speed * 1.25f : Math.Min(Speed, far * 0.28f);
            way = Vector2.Lerp(way, to.SafeNormalize(Vector2.Zero) * pace, homing ? 0.35f : 0.24f);
            spot += way;

            if (homing && far < 34f)
            {
                home = true;
                Owner.itemAnimation = Owner.itemTime = 2;       // caught: it can go again
            }

            if (flown % ChlorophyteHemoblade.BiteTicks == 0)
            {
                Again();
            }

            spin += Facing * 0.62f;
            Angle = spin;
            Reach = SwordReach;
            Hand = Shoulder + (spot - Shoulder).SafeNormalize(Vector2.UnitX) * 14f;    // the arm stays out after it

            // it turns to follow what it threw
            if (Projectile.owner == Main.myPlayer && flown % 6 == 0)
            {
                Projectile.ai[2] = (spot - Shoulder).ToRotation();
            }
        }

        protected override bool Cuts => !home;

        protected override int StopTicks(NPC.HitInfo hit) => 0;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => CircleHits(targetHitbox, spot, Wide * Projectile.scale);

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            base.ModifyHitNPC(target, ref modifiers);
            modifiers.Knockback *= 0.25f;
        }

        protected override void Struck(NPC target, NPC.HitInfo hit)
        {
            ShotFx.Shards(target.Center, Main.rand.NextBool() ? Leaf : Vein, 3, 3.5f, 0.15f, 24, glowing: false);

            if (++bites % ChlorophyteHemoblade.BitesToBloom != 0)
            {
                return;
            }

            for (int i = 0; i < LeafPetal.Petals; i++)
            {
                HeldFinisher.Spawn<LeafPetal>(Owner, Projectile, spot, (int)(Projectile.damage / ChlorophyteHemoblade.BiteDamage * ChlorophyteHemoblade.PetalShare + 0.5f), i);
            }
        }

        protected override void Effects()
        {
            Lighting.AddLight(spot, Leaf.ToVector3() * 0.4f);

            if (flown % 10 == 1)
            {
                SoundEngine.PlaySound(SoundID.Item7 with { Pitch = 0.3f, Volume = 0.45f }, spot);
            }

            if (Main.rand.NextBool(3))
            {
                Vector2 edge = Main.rand.NextVector2CircularEdge(Wide, Wide);
                ParticleSystem.Spawn(new PixelParticle(spot + edge, edge.RotatedBy(Facing * MathHelper.PiOver2) * 0.06f, Leaf, 16));
            }
        }

        protected override void DrawMove(Color light)
        {
            Vector2 hand = Hand;
            light = Lighting.GetColor(spot.ToTileCoordinates());
            float middle = SwordReach * 0.42f;

            // the disc its edge draws: two arcs chasing each other
            ArtCells.Begin();

            for (int i = 0; i < 2; i++)
            {
                float a = spin + i * MathHelper.Pi;
                ArtCells.Band(spot, Wide * 0.72f, Wide + 4f, a, a - Facing * 1.9f, (f, b) =>
                    b < f * 0.9f ? Color.Transparent : new Color(Leaf.R, Leaf.G, Leaf.B, 0) * ((1f - f) * 0.6f));
            }

            ArtCells.End(Color.White, Color.Transparent);

            for (int i = 3; i >= 0; i--)
            {
                float turned = -Facing * 0.3f * i;
                Hand = spot - (Angle + turned).ToRotationVector2() * middle;
                DrawSword(i == 0 ? light : new Color(Leaf.R, Leaf.G, Leaf.B, 0), opacity: i == 0 ? 1f : 0.3f * (1f - i / 4f), turned: turned);
            }

            Hand = hand;
        }
    }
}
