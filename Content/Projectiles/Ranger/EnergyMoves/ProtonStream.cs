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

namespace Eternia.Content.Projectiles.Ranger.EnergyMoves
{
    // THE ARC CANNON'S STREAM (D-077, 2026-12-25): with a foe in front it does not shoot, it takes hold. A cord of lightning from the mouth to
    // the foe, for as long as the button is down; it bites harder the longer it holds the same one, it leaps on to
    // those near it, and a light foe goes where the cannon points.
    //
    // ai[0] the foe it has (index plus one).
    public class ProtonStream : HeldEnergy
    {
        private static readonly Color White = new Color(255, 255, 255);
        private static readonly Color Gold = new Color(255, 226, 116);
        private static readonly Color Orange = new Color(246, 148, 50);
        private static readonly Color Rust = new Color(120, 50, 40);
        private static readonly Color[] Sky = { new Color(255, 255, 255), new Color(196, 230, 255), new Color(110, 170, 255), new Color(50, 72, 170) };

        private readonly int[] chain = new int[1 + ArcCannon.StreamLeaps];
        private float since;
        private int had;

        protected override int Lasts => 900;

        protected override int AtLeast => Math.Max(4, Beat - 3);

        protected override int Every => Math.Max(4, Beat);

        protected override bool Holds(Item item) => item.ModItem is ArcCannon;

        // How long it has had the same foe, in uses of the cannon: 0 to 1.
        private float Bite => MathHelper.Clamp((Uses - since) / ArcCannon.BiteUses, 0f, 1f);

        public override bool? CanDamage() => Held ? null : false;

        public override bool? CanHitNPC(NPC target) => Array.IndexOf(chain, target.whoAmI + 1) >= 0 ? null : false;

        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => true;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.SourceDamage *= 1f + ArcCannon.BiteBonus * Bite;

            if (target.whoAmI + 1 != chain[0])
            {
                modifiers.SourceDamage *= ArcCannon.LeapShare;
            }
        }

        // The foe most in front of the mouth, or null.
        public static NPC InFront(Player player, Vector2 aim)
        {
            NPC best = null;
            float least = 0.5f;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.CanBeChasedBy())
                {
                    continue;
                }

                Vector2 to = Vector2.Clamp(player.Center + aim * 200f, npc.TopLeft, npc.BottomRight) - player.Center;
                float off = Math.Abs(MathHelper.WrapAngle(to.ToRotation() - aim.ToRotation())) + to.Length() / 4000f;

                if (to.Length() < ArcCannon.StreamReach && off < least && Collision.CanHit(player, npc))
                {
                    least = off;
                    best = npc;
                }
            }

            return best;
        }

        protected override void Goes()
        {
            Array.Clear(chain, 0, chain.Length);

            if (!Held)
            {
                return;
            }

            NPC foe = FoeOf(Projectile.ai[0]);

            // it slips: another one in front, or it is over
            if (Mine && (foe == null || Vector2.Distance(foe.Center, Owner.Center) > ArcCannon.StreamReach * 1.25f || !Collision.CanHit(Owner, foe)))
            {
                foe = InFront(Owner, Aim);
                Projectile.ai[0] = foe == null ? 0f : foe.whoAmI + 1f;
                Projectile.netUpdate = true;

                if (foe == null)
                {
                    Release();
                    return;
                }
            }

            if (foe == null)
            {
                return;
            }

            if (had != (int)Projectile.ai[0])
            {
                had = (int)Projectile.ai[0];
                since = Uses;
            }

            chain[0] = foe.whoAmI + 1;

            // once it bites, on it goes to the ones beside it
            if (Uses - since > ArcCannon.LeapUses)
            {
                NPC last = foe;

                for (int n = 1; n < chain.Length; n++)
                {
                    NPC next = Nearest(last.Center, ArcCannon.LeapReach, npc => Array.IndexOf(chain, npc.whoAmI + 1) < 0);

                    if (next == null)
                    {
                        break;
                    }

                    chain[n] = next.whoAmI + 1;
                    last = next;
                }
            }

            // a light foe goes where it points
            if (Light(foe))
            {
                Vector2 to = Shoulder + Aim * MathHelper.Clamp(Vector2.Distance(foe.Center, Shoulder), 90f, ArcCannon.StreamReach * 0.8f) - foe.Center;
                foe.velocity = Vector2.Lerp(foe.velocity, to * 0.14f, 0.35f);

                if (foe.velocity.Length() > 10f)
                {
                    foe.velocity = Vector2.Normalize(foe.velocity) * 10f;
                }

                foe.netUpdate |= HeldTicks % 6 == 0;
            }

            Lighting.AddLight(foe.Center, 0.6f, 0.6f, 0.9f);
            Lighting.AddLight(Muzzle, 0.6f, 0.5f, 0.4f);

            if (HeldTicks % 9 == 1)
            {
                SoundEngine.PlaySound(SoundID.Item93 with { Volume = 0.3f + 0.2f * Bite, Pitch = -0.3f + 0.4f * Bite, MaxInstances = 3 }, foe.Center);
            }

            if (HeldTicks % 4 == 0)
            {
                ShotFx.Crackle(foe.Center, Sky[1], 1, 20f + foe.width * 0.5f, 6, 6f);
            }
        }

        protected override void LetGo() => Projectile.timeLeft = Math.Min(Projectile.timeLeft, 2);

        protected override void Struck(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(ModContent.BuffType<Buffs.Electrified>(), Progression.EnergySignatureRules.ElectrifyTicks);
            ParticleBursts.Sparks(target.Center, target.whoAmI + 1 == chain[0] ? Gold : Sky[1], 4, 4f, 14);
        }

        // A point of the cord: out of the mouth along the aim, and over to the foe.
        private static Vector2 Cord(Vector2 from, Vector2 bend, Vector2 to, float t) => Vector2.Lerp(Vector2.Lerp(from, bend, t), Vector2.Lerp(bend, to, t), t);

        public override bool PreDraw(ref Color lightColor)
        {
            if (!Held || FoeOf(chain[0]) is not NPC foe)
            {
                return false;
            }

            Vector2 from = Muzzle, to = foe.Center, bend = from + Aim * Vector2.Distance(from, to) * 0.55f;
            float long1 = Vector2.Distance(from, to), bite = Bite;
            int steps = Math.Max(6, (int)(long1 / 3f));
            float time = HeldTicks * 0.55f, wide = 1.4f + 1.6f * bite;
            ArtCells.Begin();

            for (int strand = 0; strand < 2; strand++)
            {
                Vector2 last = from;

                for (int i = 1; i <= steps; i++)
                {
                    float t = i / (float)steps;
                    Vector2 at = Cord(from, bend, to, t), side = (at - last).SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
                    float sway = (float)Math.Sin(t * long1 * 0.05f - time + strand * MathHelper.Pi) * (6f + 3f * bite) * (float)Math.Sin(t * MathHelper.Pi);
                    ArtCells.Dot(at + side * sway, strand == 0 ? Gold : Orange, (int)Math.Round(wide) + (i % 9 < 4 ? 1 : 0));
                    last = at;
                }
            }

            for (int i = 0; i <= steps; i++)
            {
                ArtCells.Dot(Cord(from, bend, to, i / (float)steps), White, bite > 0.6f ? 2 : 1);
            }

            ArtCells.End(Color.White, Rust);

            // lightning round it, and on to the others
            Vector2 half = Cord(from, bend, to, 0.5f);
            int seed = HeldTicks / 3 * 17 + Projectile.identity;
            ShotFx.Arc(from, half, Sky[1], 22f, seed, 0.8f);
            ShotFx.Arc(half, to, Sky[1], 22f, seed + 5, 0.8f);
            NPC before = foe;

            for (int n = 1; n < chain.Length && FoeOf(chain[n]) is NPC next; n++)
            {
                SpellArt.Lightning(before.Center, next.Center, 2f, seed + n * 31, 24f, 0.25f, Sky, 0.95f);
                before = next;
            }

            ShotFx.Halo(to, Gold, 2, 0.35f + 0.25f * bite);
            ShotFx.Flare(from, White, 5, 0.9f, diagonal: HeldTicks % 6 < 3);
            return false;
        }
    }
}
