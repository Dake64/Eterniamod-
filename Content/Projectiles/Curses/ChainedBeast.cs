using System;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Curses
{
    // THE BEAST ON THE CHAIN (D-077, 2026-12-24): it lives in the Doom Orb. A cast lets it off at the foe nearest where you
    // point: three bites, and it stays by them, growling, the chain taut. The right click hauls it home, and it
    // brings what it has its teeth in, through whoever is in the way. The more Corruption you carry, the
    // harder it bites.
    //
    // ai[1] 0 loose, 1 hauled home. ai[2] the foe it is set on (index plus one).
    public class ChainedBeast : CurseSpell
    {
        private int bites;
        private int waited;
        private int snap;
        private int facing = 1;

        protected override int Lasts => 600;

        protected override int Size => 34;

        protected override int Every => 9;

        public bool Loose => State == 0f;

        // Has it bitten since it was let off? (Only then is there anything to haul.)
        public bool Fed { get; private set; }

        // Three bites more, at this foe or on toward this point. On its caster's client.
        public void Set(NPC foe, Vector2 to, int damage)
        {
            bites = Math.Min(bites + DoomOrb.Bites, DoomOrb.Bites * 2);
            waited = 0;
            Projectile.damage = damage;
            Third = foe == null ? 0f : foe.whoAmI + 1f;

            if (foe == null)
            {
                Projectile.velocity = (to - Projectile.Center).SafeNormalize(Vector2.UnitX) * 15f;
            }

            Projectile.netUpdate = true;
        }

        public void Haul()
        {
            State = 1f;
            Projectile.timeLeft = 90;
            Projectile.localNPCHitCooldown = -1;
            Anew();
            Projectile.netUpdate = true;
            SoundEngine.PlaySound(SoundID.Item153 with { Volume = 0.7f, Pitch = -0.5f }, Projectile.Center);
        }

        protected override void Begins()
        {
            SoundEngine.PlaySound(SoundID.NPCDeath52 with { Volume = 0.5f, Pitch = -0.3f }, Projectile.Center);
            ParticleBursts.Puff(Projectile.Center, new Color(60, 28, 84), 5, 30);
        }

        protected override void Lives()
        {
            Player owner = Owner;
            Lighting.AddLight(Projectile.Center, 0.4f, 0.16f, 0.5f);
            snap = Math.Max(0, snap - 1);
            Vector2 home = owner.MountedCenter;
            float far = Vector2.Distance(home, Projectile.Center);

            if (!owner.active || owner.dead || far > 1600f)
            {
                Projectile.Kill();
                return;
            }

            if (Math.Abs(Projectile.velocity.X) > 1f)
            {
                facing = Projectile.velocity.X < 0f ? -1 : 1;
            }

            if (!Loose)
            {
                Comes(home, far);
                return;
            }

            NPC foe = FoeOf(Third);

            if (Mine)
            {
                if (owner.HeldItem.ModItem is not DoomOrb || far > DoomOrb.Leash + 160f)
                {
                    Haul();
                    return;
                }

                if (foe == null || !foe.CanBeChasedBy())
                {
                    // another, if there is one by it
                    NPC next = bites > 0 ? Nearest(Projectile.Center, 360f) : null;

                    if (next != null)
                    {
                        Third = next.whoAmI + 1f;
                        Projectile.netUpdate = true;
                    }

                    foe = next;
                }

                if (bites <= 0 || foe == null)
                {
                    if (++waited > DoomOrb.WaitTicks)
                    {
                        Haul();
                        return;
                    }
                }
            }

            if (foe != null)
            {
                // at its throat, and round it between one bite and the next
                Vector2 round = foe.Center + new Vector2((float)Math.Cos(Age * 0.21f) * (foe.width * 0.4f + 24f), (float)Math.Sin(Age * 0.33f) * foe.height * 0.3f - 6f);
                Vector2 to = (snap > 0 ? round : foe.Center) - Projectile.Center;
                float speed = to.Length() > 200f ? 21f : 13f;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, to.SafeNormalize(Vector2.Zero) * Math.Min(speed, to.Length() * 0.3f + 2f), 0.24f);
                facing = foe.Center.X < Projectile.Center.X ? -1 : 1;
            }
            else
            {
                Projectile.velocity *= 0.93f;
            }

            // the chain is only so long
            if (far > DoomOrb.Leash)
            {
                Projectile.velocity += (home - Projectile.Center) / far * 3f;
            }

            Projectile.timeLeft = Math.Max(Projectile.timeLeft, 120);
        }

        private void Comes(Vector2 home, float far)
        {
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, (home - Projectile.Center) / Math.Max(1f, far) * 23f, 0.3f);

            if (Projectile.velocity.X != 0f)
            {
                facing = Projectile.velocity.X < 0f ? 1 : -1;       // (dragged back first)
            }

            if (FoeOf(Third) is NPC held && Light(held) && Vector2.Distance(held.Center, Projectile.Center) < 90f && far > 110f)
            {
                held.velocity = Projectile.velocity * 0.9f;
                held.netUpdate |= Age % 5 == 0;
            }

            if (Mine && far < 34f)
            {
                Projectile.Kill();
            }
        }

        public override bool? CanDamage() => Loose && Mine && bites <= 0 ? false : null;

        public override bool? CanHitNPC(NPC target) => Loose && FoeOf(Third) is NPC foe && foe.whoAmI != target.whoAmI ? false : null;

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            // it bites harder the closer you sit to the Corruption's edge: +80% at 200
            modifiers.SourceDamage *= (Loose ? 1f : DoomOrb.HaulShare) * (1f + Cursed.TotalCorruption * 0.004f);
            modifiers.Knockback *= Loose ? 0.2f : 1.4f;
            modifiers.HitDirectionOverride = Loose ? facing : Projectile.velocity.X < 0f ? -1 : 1;
        }

        protected override void Curses(NPC target, NPC.HitInfo hit, int damageDone)
        {
            bites--;
            snap = 9;
            Fed = true;
            waited = 0;
            SoundEngine.PlaySound(SoundID.NPCHit2 with { Volume = 0.55f, Pitch = -0.3f, MaxInstances = 3 }, target.Center);
            ShotFx.Shards(target.Center, CurseArt.Violet[1], 5, 3.4f, 0.14f, 20);

            if (!Loose)
            {
                ShotFx.Punch(target.Center, 2f, 8);
            }
        }

        public override void OnKill(int timeLeft)
        {
            ParticleBursts.Ring(Projectile.Center, CurseArt.Violet[1], 26f, 4f, 14, 2);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player owner = Owner;
            Vector2 hand = owner.MountedCenter + new Vector2(owner.direction * 20f, -8f);
            Vector2 neck = Projectile.Center - new Vector2(facing * 16f, -4f);
            float far = Vector2.Distance(hand, neck);
            CurseArt.Chain(hand, neck, Loose && far < DoomOrb.Leash * 0.7f ? 14f : 1f, new[] { new Color(224, 214, 236), new Color(142, 124, 164), new Color(92, 74, 116), new Color(26, 14, 38) }, LitAt(neck, 0.6f));

            // a head of smoke: a brow with two horns, a long jaw, one eye that burns
            float open = snap > 4 ? 0.1f : 0.55f + 0.25f * (float)Math.Sin(Age * 0.3f);
            int look = facing;
            Color[] fur = { new Color(150, 96, 190), new Color(78, 40, 112), new Color(40, 18, 66), new Color(14, 4, 26) };
            SpellArt.Fill(Projectile.Center, 46f, 40f, (dx, dy) =>
            {
                float x = dx * look, y = dy;                    // + toward its snout

                // horns
                float hornY = -18f - (x + 14f) * 0.5f - (x + 14f) * (x + 14f) * 0.02f;

                if (x > -34f && x < -4f && Math.Abs(y - hornY - 6f + (x + 34f) * 0.1f) < 1f + (x + 34f) * 0.1f)
                {
                    return y < hornY + 5f ? CurseArt.Bone[1] : CurseArt.Bone[2];
                }

                // the skull and the snout
                float skull = (x + 8f) * (x + 8f) / 260f + (y + 4f) * (y + 4f) / 200f;
                bool snout = x > 0f && x < 32f && y > -12f + x * 0.16f && y < 4f - x * 0.05f;

                if (skull < 1f || snout)
                {
                    float ex = x - 5f, ey = y + 7f + ex * 0.3f;

                    if (ex * ex / 22f + ey * ey / 6f < 1f)
                    {
                        return ex > 0f && ex < 2.4f ? fur[3] : new Color(255, 224, 96);
                    }

                    if (x > 27f && y < -4f)
                    {
                        return fur[3];
                    }

                    return y < -8f - x * 0.05f ? fur[0] : y < 0f ? fur[1] : fur[2];
                }

                // the upper teeth, then the jaw that drops
                float tooth = Math.Abs(x / 6f % 1f - 0.5f) * 2f;

                if (x > 4f && x < 31f && y >= 3f - x * 0.05f && y < 3f - x * 0.05f + 7f * (1f - tooth))
                {
                    return CurseArt.Bone[0];
                }

                float drop = 7f + open * (6f + x * 0.42f);

                if (x > -8f && x < 28f && y > drop - 1f && y < drop + 7f - x * 0.1f)
                {
                    return y < drop + 1f ? new Color(150, 34, 84) : fur[2];
                }

                if (x > 6f && x < 27f && y <= drop - 1f && y > drop - 1f - 6f * (1f - tooth))
                {
                    return CurseArt.Bone[1];
                }

                if (x > -4f && x < 24f && y > 0f && y < drop)
                {
                    return new Color(58, 8, 40);
                }

                // the mane, going up in smoke
                float mane = 24f + 9f * SpellArt.Lumps((float)Math.Atan2(y, x), 3, Age * 0.16f);
                return x < 2f && (float)Math.Sqrt((x + 8f) * (x + 8f) + y * y) < mane ? (x < -26f ? Veil(fur[1], 0.75f) : fur[2]) : Color.Transparent;
            });
            return false;
        }
    }
}
