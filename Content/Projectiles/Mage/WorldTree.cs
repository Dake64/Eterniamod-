using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Particles;
using Eternia.Content.Progression;
using Eternia.Content.Projectiles.Guardian;

namespace Eternia.Content.Projectiles.Mage
{
    // THE WORLD TREE (D-077, 2026-12-24): the Heart of Gaia plants it, every cast makes it grow, and it fights by
    // itself. Its season is its caster's element -- blossom in the wind, summer in the fire, autumn in the earth,
    // winter in the water -- and so are the leaves it sheds on the foes near it (GaiaSeed).
    //
    // Its centre is its foot. ai[1]: its growth, in casts. (Its sheet: tools/gen_world_tree.js -- a season a
    // column, an age a row.)
    public class WorldTree : StaffSpell
    {
        public const int Seasons = 4;
        public const int Ages = 4;

        private static Asset<Texture2D> sheet;

        private int was = -1;
        private int casts;

        // The sheet is its own, and drawn by hand.
        public override string Texture => "ETERNIA/Content/Projectiles/Mage/WorldTree";

        protected override int Lasts => HeartOfGaia.TreeTicks;

        protected override int Size => 20;

        public override bool? CanDamage() => false;

        public override bool ShouldUpdatePosition() => false;

        public static int AgeOf(float growth)
        {
            int age = 0;

            for (int i = 1; i < Ages; i++)
            {
                age = growth >= HeartOfGaia.GrowsAt[i] ? i : age;
            }

            return age;
        }

        // The middle of its crown.
        public static Vector2 CrownOf(Vector2 foot, int age) => foot - new Vector2(0f, new[] { 28f, 50f, 82f, 100f }[age]);

        public static Vector2 Foot(Vector2 at) => new Vector2(at.X, ShieldGround.Floor(at.X, at.Y, 5, 40) ?? at.Y);

        // On its caster's client, a cast.
        public void Grow(int element, float by)
        {
            State = Math.Min(HeartOfGaia.GrowsAt[Ages - 1], State + by);

            // (a caster who runs through the four does not turn its season at every cast)
            if (casts++ % HeartOfGaia.SeasonCasts == 0)
            {
                Projectile.ai[0] = element;
            }

            Projectile.timeLeft = Lasts;
            Projectile.netUpdate = true;
        }

        protected override void Lives()
        {
            int age = AgeOf(State);
            Color[] tones = LeafTones(Element);

            if (age != was)
            {
                was = age;
                SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.6f, Pitch = -0.3f + 0.2f * age }, Projectile.Center);
                ParticleBursts.Ring(CrownOf(Projectile.Center, age), tones[1], 10f, 50f + 26f * age, 22, 2);
                ShotFx.Shards(CrownOf(Projectile.Center, age), tones[1], 14 + 6 * age, 4f, 0.05f, 44);
            }

            Vector2 crown = CrownOf(Projectile.Center, age);
            Lighting.AddLight(crown, tones[1].ToVector3() * (0.3f + 0.15f * age));

            if (Owner.dead || !Owner.active || Owner.HeldItem.ModItem is not HeartOfGaia)
            {
                Projectile.timeLeft = Math.Min(Projectile.timeLeft, 240);
            }

            if (!Main.dedServ && Main.rand.NextBool(14 - 2 * age))
            {
                ParticleSystem.Spawn(new PixelParticle(crown + Main.rand.NextVector2Circular(16f + 20f * age, 10f + 12f * age), new Vector2(Main.rand.NextFloat(-0.6f, 0.9f), 0.5f), tones[Main.rand.Next(0, 3)], 90, 2) { Gravity = 0.006f });
            }

            // it fights by itself: its caster's client looses its leaves
            if (!Mine || age == 0 || Age % HeartOfGaia.LeafEvery != 0)
            {
                return;
            }

            int leaves = HeartOfGaia.LeavesAt[age] + (Awakened ? 1 : 0);
            NPC first = null;

            for (int i = 0; i < leaves; i++)
            {
                NPC foe = Nearest(crown, HeartOfGaia.LeafReach, n => n != first) ?? first;

                if (foe == null)
                {
                    return;
                }

                first ??= foe;
                Vector2 from = crown + Main.rand.NextVector2Circular(20f * age, 10f * age);
                Spawn<GaiaSeed>(from, (foe.Center - from).SafeNormalize(Vector2.UnitY).RotatedByRandom(0.7f) * 9f, HeartOfGaia.LeafShare, 1f);
            }
        }

        // Its leaves, season by season.
        public static Color[] LeafTones(int element) => element switch
        {
            ElementalAttunement.Fire => new[] { new Color(232, 244, 140), new Color(136, 204, 74), new Color(58, 146, 62), new Color(24, 76, 58) },
            ElementalAttunement.Water => new[] { new Color(255, 255, 255), new Color(196, 232, 250), new Color(124, 178, 226), new Color(66, 96, 164) },
            ElementalAttunement.Wind => new[] { new Color(255, 240, 240), new Color(255, 190, 212), new Color(232, 122, 168), new Color(146, 60, 116) },
            _ => new[] { new Color(255, 224, 128), new Color(246, 160, 58), new Color(208, 86, 42), new Color(116, 38, 46) },
        };

        public override void OnKill(int timeLeft)
        {
            int age = AgeOf(State);
            ShotFx.Shards(CrownOf(Projectile.Center, age), LeafTones(Element)[1], 20 + 10 * age, 4f, 0.06f, 60, false, 2);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            sheet ??= ModContent.Request<Texture2D>(Texture);
            Texture2D texture = sheet.Value;
            int wide = texture.Width / Seasons, tall = texture.Height / Ages, age = AgeOf(State);
            float sprout = Math.Min(1f, Age / 14f), fade = Math.Min(1f, Projectile.timeLeft / 40f);
            Vector2 at = Projectile.Center - Main.screenPosition;
            at = new Vector2((int)(at.X / 2f) * 2f, (int)(at.Y / 2f) * 2f);
            Color color = Color.Lerp(LitAt(CrownOf(Projectile.Center, age), 0.35f), Color.White, 0.1f) * fade;
            Main.EntitySpriteDraw(texture, at, new Rectangle(wide * Element, tall * age, wide, tall), color, 0f, new Vector2(wide / 2f, tall - 4f), new Vector2(1f, sprout), SpriteEffects.None);
            return false;
        }
    }
}
