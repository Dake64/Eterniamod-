using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;
using Eternia.Content.Projectiles.Ranger.Guns;

namespace Eternia.Content.Projectiles.Ranger.LabMoves
{
    // A POLE IN A FOE (D-077, 2026-12-24): the darts of the Electromagnetic Rifle stay in it, red (north) or blue (south), up
    // to PoleMost of them. Two foes of different poles are drawn to each other until they crash; a dart of
    // the other pole shuts the field on the foe itself.
    //
    // ai[0] the foe (index plus one); ai[1] its darts, above zero north, below it south.
    public class PoleMark : GunSpell
    {
        private int near;

        protected override int Lasts => ElectromagneticRifle.PoleTicks;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        public static Color Tone(float pole) => pole > 0f ? new Color(255, 92, 84) : new Color(92, 164, 255);

        public static Color Deep(float pole) => pole > 0f ? new Color(132, 24, 44) : new Color(30, 54, 156);

        public int Darts => (int)Math.Abs(State);

        // The one a shooter has in a foe, or null.
        public static PoleMark In(Player player, NPC foe)
        {
            int type = ModContent.ProjectileType<PoleMark>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.type == type && (int)p.ai[0] == foe.whoAmI + 1)
                {
                    return p.ModProjectile as PoleMark;
                }
            }

            return null;
        }

        // Another dart of its own pole. On the shooter's client.
        public void Feed(float pole, int damage)
        {
            State = pole * Math.Min(ElectromagneticRifle.PoleMost, Darts + 1);
            Projectile.damage = damage;
            Projectile.timeLeft = Lasts;
            Projectile.netUpdate = true;
        }

        // The field shuts: a blow for every dart in it. On the shooter's client.
        public void Snap()
        {
            Send<PoleClash>(Projectile.Center, Vector2.Zero, ElectromagneticRifle.SnapShare * Darts, Projectile.ai[0], Darts, State > 0f ? 1f : -1f);
            Projectile.Kill();
        }

        protected override void Lives()
        {
            NPC foe = FoeOf(Projectile.ai[0]);

            if (foe == null)
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = foe.Center;
            Color tone = Tone(State);
            Lighting.AddLight(foe.Center, tone.ToVector3() * 0.3f);

            // the nearest foe of the other pole
            PoleMark other = null;
            float reach = ElectromagneticRifle.DrawReach;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                if (Main.projectile[i] is { active: true } p && p.type == Type && p.owner == Projectile.owner && p.ai[1] * State < 0f && Vector2.Distance(p.Center, Projectile.Center) < reach && FoeOf(p.ai[0]) != null)
                {
                    reach = Vector2.Distance(p.Center, Projectile.Center);
                    other = p.ModProjectile as PoleMark;
                }
            }

            near = other?.Projectile.whoAmI + 1 ?? 0;

            if (other == null)
            {
                return;
            }

            NPC with = FoeOf(other.Projectile.ai[0]);

            if (Light(foe))
            {
                foe.velocity = Vector2.Lerp(foe.velocity, (with.Center - foe.Center).SafeNormalize(Vector2.Zero) * ElectromagneticRifle.DrawSpeed, 0.2f);
                foe.netUpdate |= Age % 6 == 0;
            }

            // they crash: one of the two says it
            Rectangle a = foe.Hitbox, b = with.Hitbox;
            a.Inflate(6, 6);

            if (Mine && Projectile.whoAmI < other.Projectile.whoAmI && a.Intersects(b))
            {
                Vector2 middle = (foe.Center + with.Center) / 2f;
                int darts = Darts + other.Darts;
                Send<PoleClash>(middle, Vector2.Zero, ElectromagneticRifle.CrashShare * darts, 0f, darts);
                other.Projectile.Kill();
                Projectile.Kill();
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            NPC foe = FoeOf(Projectile.ai[0]);

            if (foe == null)
            {
                return false;
            }

            Color tone = Tone(State), deep = Deep(State);
            float fade = Math.Min(1f, Projectile.timeLeft / 20f), round = Math.Max(foe.width, foe.height) * 0.5f + 12f;
            ArtCells.Begin();

            // its darts, points in, going round it
            for (int i = 0; i < Darts; i++)
            {
                Vector2 way = (Age * 0.045f * Math.Sign(State) + MathHelper.TwoPi * i / Darts).ToRotationVector2();
                Vector2 tip = foe.Center + way * (round - 5f);
                ArtCells.Line(tip, tip + way * 11f, Color.White, 1);
                ArtCells.Line(tip + way * 5f, tip + way * 13f, tone, 2);
            }

            // the field: arcs from pole to pole
            for (int i = 0; i < 2; i++)
            {
                float from = Age * 0.02f + MathHelper.Pi * i;
                ArtCells.Band(foe.Center, round + 7f, round + 9f, from, from + 1.1f, (s, b) => (int)(s * 14f) % 2 == 0 ? tone : deep);
            }

            // the other pole is near: lines of force between the two
            if (near > 0 && Projectile.whoAmI < near - 1 && Main.projectile[near - 1] is { active: true } with)
            {
                Vector2 to = with.Center - foe.Center, side = to.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
                Color far = Tone(with.ai[1]);

                for (int k = -1; k <= 1; k++)
                {
                    for (float t = 0.04f; t < 1f; t += 6f / Math.Max(40f, to.Length()))
                    {
                        if (((int)(t * to.Length() / 6f) + Age / 2) % 3 != 0)
                        {
                            ArtCells.Dot(foe.Center + to * t + side * k * 26f * (float)Math.Sin(MathHelper.Pi * t), Color.Lerp(tone, far, t), k == 0 ? 2 : 1);
                        }
                    }
                }
            }

            ArtCells.End(Color.White, deep, fade);

            // its sign over it
            Vector2 sign = foe.Top - new Vector2(0f, 18f);
            ArtCells.Begin();
            ArtCells.Line(sign - new Vector2(5f, 0f), sign + new Vector2(5f, 0f), tone, 2);

            if (State > 0f)
            {
                ArtCells.Line(sign - new Vector2(0f, 5f), sign + new Vector2(0f, 5f), tone, 2);
            }

            ArtCells.End(Color.White, deep, fade);
            return false;
        }
    }
}
