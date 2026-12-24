using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Fighter;
using Eternia.Content.Particles;

namespace Eternia.Content.Projectiles.Fighter
{
    // THE TITAN'S ARMS (D-077, the Eternal Fury): a pair of them at each level of Fury -- 3, 6 and 10
    // punches in a row -- behind the fighter's shoulders, and all of them punch when the fighter does. A
    // volley is one blow, ArmsShare of a punch for each pair; it is not a punch: it builds no Combo and no
    // Fury.
    //
    // ai[0]: how many pairs; ai[1]: how many volleys (a client that sees it change plays one); ai[2]: the
    // aim. Its owner's client writes them.
    public class TitanArms : ModProjectile
    {
        public const int Pairs = 3;

        private const int Swing = 11;

        private static readonly Color Violet = new Color(176, 84, 255);
        private static readonly Color Gold = new Color(255, 208, 104);

        private float played;
        private float shown;            // how many pairs are out (it grows one arm at a time)
        private int into = Swing;       // ticks into the volley

        private int Count => (int)Projectile.ai[0];
        private float Aim => Projectile.ai[2];
        private int Facing => Math.Cos(Aim) >= 0.0 ? 1 : -1;

        // The fighter punches with so many pairs of arms out (its owner's client).
        public static void Volley(Player owner, Item item, Vector2 aim, int pairs, int damage, float knockback)
        {
            if (owner.whoAmI != Main.myPlayer)
            {
                return;
            }

            int type = ModContent.ProjectileType<TitanArms>();
            Projectile arms = null;

            for (int i = 0; i < Main.maxProjectiles && arms == null; i++)
            {
                if (Main.projectile[i].active && Main.projectile[i].owner == owner.whoAmI && Main.projectile[i].type == type)
                {
                    arms = Main.projectile[i];
                }
            }

            if (arms == null)
            {
                if (pairs <= 0)
                {
                    return;
                }

                int made = Projectile.NewProjectile(owner.GetSource_ItemUse(item), owner.MountedCenter, Vector2.Zero, type, damage, knockback, owner.whoAmI);

                if (made >= Main.maxProjectiles)
                {
                    return;
                }

                arms = Main.projectile[made];
            }

            arms.damage = Math.Max(1, damage);
            arms.ai[0] = pairs;
            arms.ai[1]++;
            arms.ai[2] = aim.ToRotation();
            arms.timeLeft = EternalFury.FuryTicks;
            arms.netUpdate = true;
        }

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = -1;
            Projectile.timeLeft = EternalFury.FuryTicks;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.ownerHitCheck = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = -1;
            Projectile.hide = true;             // drawn by DrawBehind
        }

        public override bool ShouldUpdatePosition() => false;

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];

            if (!owner.active || owner.dead || owner.HeldItem?.ModItem is not EternalFury)
            {
                Projectile.Kill();
                return;
            }

            Projectile.Center = owner.RotatedRelativePoint(owner.MountedCenter);

            if (played != Projectile.ai[1])
            {
                played = Projectile.ai[1];
                into = 0;
                Array.Clear(Projectile.localNPCImmunity, 0, Projectile.localNPCImmunity.Length);
            }
            else if (into < Swing)
            {
                into++;
            }

            if (shown < Count)
            {
                bool whole = (int)shown < (int)(shown + 0.1f);
                shown = Math.Min(Count, shown + 0.1f);

                if (whole)
                {
                    SoundEngine.PlaySound(SoundID.Item74 with { Pitch = -0.2f + 0.2f * shown, Volume = 0.6f }, Projectile.Center);
                    ParticleBursts.Ring(Projectile.Center, Violet, 10f, 56f, 18, 2);
                    ShotFx.Punch(Projectile.Center, 2f, 8);
                }
            }
            else
            {
                shown = Count;
            }

            Lighting.AddLight(Projectile.Center, 0.18f * shown, 0.08f * shown, 0.26f * shown);

            if (!Main.dedServ && into == 3 && Count > 0)
            {
                ShotFx.Cone(Projectile.Center + Aim.ToRotationVector2() * EternalFury.ArmsReach * 0.7f, Aim.ToRotationVector2(), Gold, 2 * Count, 5f, 0.6f, 12);
            }
        }

        public override bool? CanDamage() => Count > 0 && into is >= 2 and <= 6 ? null : false;

        // In front of the fighter, as wide as the arms spread.
        public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
        {
            float point = 0f;
            return Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Projectile.Center,
                Projectile.Center + Aim.ToRotationVector2() * EternalFury.ArmsReach, 40f + 24f * Count, ref point);
        }

        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            modifiers.HitDirectionOverride = Facing;
            modifiers.Knockback *= 0.4f;
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) =>
            ParticleBursts.Sparks(Vector2.Clamp(Projectile.Center + Aim.ToRotationVector2() * EternalFury.ArmsReach, target.TopLeft, target.BottomRight), Violet, 2 + 2 * Count, 4f, 16);

        // They come out from behind the fighter.
        public override void DrawBehind(int index, System.Collections.Generic.List<int> behindNPCsAndTiles, System.Collections.Generic.List<int> behindNPCs, System.Collections.Generic.List<int> behindProjectiles, System.Collections.Generic.List<int> overPlayers, System.Collections.Generic.List<int> overWiresUI) => behindProjectiles.Add(index);

        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            float fade = MathHelper.Clamp(Projectile.timeLeft / 14f, 0f, 1f);
            Vector2 way = Aim.ToRotationVector2();
            Vector2 origin = new Vector2(4f, texture.Height / 2f);        // the shoulder's end; it points right
            SpriteEffects effects = Facing > 0 ? SpriteEffects.None : SpriteEffects.FlipVertically;

            for (int pair = (int)Math.Ceiling(shown) - 1; pair >= 0; pair--)
            {
                float grown = MathHelper.Clamp(shown - pair, 0f, 1f);

                for (int hand = -1; hand <= 1; hand += 2)
                {
                    // at rest they fan out behind the shoulders, breathing; in a volley each goes in its
                    // own moment, and comes back
                    float spread = hand > 0 ? 0.36f + 0.26f * pair : -(0.6f + 0.44f * pair);        // (the lower ones closer: there is a floor)
                    float breath = 0.06f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 3f + pair * 1.3f + hand);
                    float late = pair * 1.2f + (hand > 0 ? 1f : 0f);
                    float t = MathHelper.Clamp((into - late) / 7f, 0f, 1f);
                    float blow = into >= Swing ? 0f : (float)Math.Sin(MathHelper.Pi * Math.Min(1f, (float)Math.Sqrt(t)));
                    float angle = Aim + Facing * (spread + breath) * MathHelper.Lerp(1f, 0.28f, blow);
                    Vector2 root = Projectile.Center - way * 6f + new Vector2(-way.Y, way.X) * (Facing * hand * (5f + 5f * pair));
                    Vector2 at = root + angle.ToRotationVector2() * (MathHelper.Lerp(-6f, 38f, blow) * grown);
                    Color colour = Color.White * (fade * grown * 0.92f);

                    if (blow > 0.3f)
                    {
                        // where it was a moment ago
                        Main.EntitySpriteDraw(texture, at - angle.ToRotationVector2() * 16f - Main.screenPosition, null, new Color(Violet.R, Violet.G, Violet.B, 0) * (0.4f * blow * fade), angle, origin, 1f, effects, 0);
                    }

                    Main.EntitySpriteDraw(texture, at - Main.screenPosition, null, colour, angle, origin, 1f, effects, 0);
                }
            }

            return false;
        }
    }
}
