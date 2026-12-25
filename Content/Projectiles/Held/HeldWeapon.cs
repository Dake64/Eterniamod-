using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using ReLogic.Content;

using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

using Eternia.Content.Items;
using Eternia.Content.Players;
using Eternia.Content.Systems;

namespace Eternia.Content.Projectiles.Held
{
    // A GUN OR A STAFF HELD BY ITS OWN LOOK (D-069, 2026-12-16). While an IHeldWeapon is used, its
    // owner's client keeps one of these out (HeldWeaponGlobalItem, or the weapon's Shoot through
    // Ensure) and it draws the weapon in the hand on every client, instead of vanilla's still sprite:
    //   * a gun KICKS on every shot -- the barrel up, the gun back into the hand, easing home -- and
    //     a flash blooms at its muzzle (this projectile's own sheet, three frames);
    //   * a staff THRUSTS toward the target as it casts, and a rune circle opens at its head, seen
    //     edge-on, facing where the spell goes (RuneCircle.png), in the colour the staff gives it;
    //   * the arm (both arms for a long gun) follows the weapon; its glow sheet is drawn over it.
    //   * a SHIELD is held up, showing the frame of what it holds (IHeldWeapon.HeldFrame, in ai[2] so
    //     every client sees it); while a gesture of its own goes on (ShieldMove) that draws it.
    //   * a pair of FISTS stands on guard, one hand before the other, and they punch in turn; while a
    //     move of the body goes on (FistMove) that move draws them, and this stays out of sight.
    //   * a PAIR of guns is held one in each hand, and each kicks and flashes on its own shot; a gun its
    //     own move has taken (GunMovePlayer.TakeGun: thrown, twirled) is not drawn here either.
    //
    // ai[0] the weapon's item type; ai[1] how many BIG uses (right-click attacks) its owner has made
    // with it (MarkBig): every client sees the count rise and plays the big use once
    // (IHeldWeapon.HeldBigUse), so nothing rests on the right click reaching other clients. The rest
    // is what every client knows: the owner's held item, use time and aim. It deals no damage.
    public class HeldWeapon : ModProjectile
    {
        private const int FlashFrames = 3;
        private const float HandReach = 6f;
        private const float ShieldLean = 0.35f;

        private static Asset<Texture2D> runeCircle;

        private int lastAnimation;
        private int idle;
        private int flash;
        private int bigSeen;
        private bool big;
        private float kick;
        private float otherKick;
        private bool otherHand;
        private bool hidden;
        private Vector2 frontAt;
        private Vector2 otherAt;
        private float open;
        private Color circle;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = FlashFrames;
        }

        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.friendly = false;
            Projectile.hostile = false;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 2;
        }

        public override bool? CanDamage() => false;

        public override void Unload() => runeCircle = null;

        // The owner's held look of this weapon, spawned if it is not out yet (its owner's client).
        public static Projectile Ensure(Player player, Item item)
        {
            int type = ModContent.ProjectileType<HeldWeapon>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.type == type)
                {
                    return p;
                }
            }

            int made = Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, Vector2.Zero, type, 0, 0f, player.whoAmI, item.type);
            return made >= 0 && made < Main.maxProjectiles ? Main.projectile[made] : null;
        }

        // A shield's aura pulsed and landed: the shield pushes out. Called on every client where the
        // aura's pulse flash starts (DefensiveAuraProjectile), so it needs nothing sent.
        public static void Brace(Player player)
        {
            int type = ModContent.ProjectileType<HeldWeapon>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.type == type && p.ModProjectile is HeldWeapon held)
                {
                    held.kick = 1f;
                    return;
                }
            }
        }

        // Its owner made a BIG use (a right-click attack): every client will see it once.
        public static void MarkBig(Player player, Item item)
        {
            Projectile held = Ensure(player, item);

            if (held != null)
            {
                held.ai[1]++;
                held.netUpdate = true;
            }
        }

        // Where the owner aims: vanilla's itemRotation is turned to face the player's way.
        private static float AimOf(Player owner) => owner.itemRotation + (owner.direction < 0 ? MathHelper.Pi : 0f);

        public override void AI()
        {
            Player owner = Main.player[Projectile.owner];
            Item item = owner.HeldItem;

            if (!owner.active || owner.dead || item.type != (int)Projectile.ai[0] || item.ModItem is not IHeldWeapon held)
            {
                Projectile.Kill();
                return;
            }

            // out while the weapon is used; a weapon that fires again at once keeps it out between uses
            if (owner.itemAnimation > 0)
            {
                idle = 0;
            }
            else if (++idle > 2)
            {
                Projectile.Kill();
                return;
            }

            Projectile.timeLeft = 2;

            // a use began: the shot or the cast
            if (owner.itemAnimation > lastAnimation)
            {
                bool quiet = held.HeldQuiet(owner);
                kick = quiet ? 0f : 1f;
                big = false;

                // (the owner's own client knows which button it was; the others see them take turns)
                if (held.HeldPair && Projectile.owner == Main.myPlayer)
                {
                    otherHand = owner.altFunctionUse != 2;
                }

                if ((held is IFistWeapon || held.HeldPair) && (otherHand = !otherHand))
                {
                    otherKick = kick;
                    kick = 0f;
                }

                flash = Flashes(held) && !quiet ? FlashFrames * 2 : 0;
            }

            lastAnimation = owner.itemAnimation;

            float aim = held.HeldShield ? Lean(owner) : AimOf(owner);
            Vector2 forward = aim.ToRotationVector2();

            // a big use was made: this use is the big one
            if ((int)Projectile.ai[1] > bigSeen)
            {
                bigSeen = (int)Projectile.ai[1];
                big = true;
                kick = 1.4f;
                flash = Flashes(held) ? FlashFrames * 2 : 0;

                if (!Main.dedServ)
                {
                    held.HeldBigUse(owner, Muzzle(owner, held), forward);
                }
            }

            kick *= held.HeldDiagonal ? 0.86f : 0.8f;
            otherKick *= 0.8f;
            flash = Math.Max(0, flash - 1);
            open = owner.itemAnimation > 0 ? Math.Min(1f, open + 0.2f) : Math.Max(0f, open - 0.15f);

            Projectile.Center = owner.RotatedRelativePoint(owner.MountedCenter) + forward * (HandReach - kick * held.HeldKickback);
            Projectile.rotation = Rotation(owner, held, aim);

            // the frame its owner's client says it shows (one more than it is: 0 is its animation's)
            if (Projectile.owner == Main.myPlayer && (int)Projectile.ai[2] != held.HeldFrame(owner) + 1)
            {
                Projectile.ai[2] = held.HeldFrame(owner) + 1;
                Projectile.netUpdate = true;
            }

            // a fist's move of the body is going on: it poses and draws both hands; a shield's gesture
            // draws the shield, or it is not on the arm at all
            hidden = held is IFistWeapon && FistMove.Poses(owner) || held.HeldShield && (ShieldMove.Takes(owner) || ShieldMove.Away(owner)) || owner.GetModPlayer<GunMovePlayer>().GunTaken;

            if (hidden)
            {
                return;
            }

            owner.heldProj = Projectile.whoAmI;
            float arm = aim - owner.direction * kick * held.HeldRecoil - MathHelper.PiOver2;
            owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, arm);

            if (held.HeldTwoHanded)
            {
                owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.ThreeQuarters, arm);
            }

            if (held.HeldPair)
            {
                float looks = owner.GetModPlayer<GunMovePlayer>().OtherAim ?? aim;
                otherAt = owner.RotatedRelativePoint(owner.MountedCenter) + looks.ToRotationVector2() * (HandReach - otherKick * held.HeldKickback) + new Vector2(-4f * owner.direction, -5f * owner.gravDir);
                owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, looks - owner.direction * otherKick * held.HeldRecoil - MathHelper.PiOver2);
            }

            // the other fist: a little higher and further back, until its turn to punch
            if (held is IFistWeapon)
            {
                // (each at the end of its arm: a hand is worn, it does not float)
                Vector2 shoulder = owner.RotatedRelativePoint(owner.MountedCenter);
                // (a boxer's guard: one hand forward, the other high and close, until its turn)
                frontAt = shoulder + forward * (9f - kick * held.HeldKickback) + new Vector2(0f, 1f * owner.gravDir);
                otherAt = shoulder + forward * (1f - otherKick * held.HeldKickback * 2f) + new Vector2(0f, -7f * owner.gravDir * (1f - otherKick));
                owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full, arm - owner.direction * 0.35f * (1f - otherKick));
            }

            if (!Main.dedServ)
            {
                circle = held.HeldCircle(owner);

                if (circle.A > 0 && open > 0f)
                {
                    Lighting.AddLight(Muzzle(owner, held), circle.ToVector3() * (big ? 0.8f : 0.5f) * open);
                }
            }
        }

        // A gun flashes at its muzzle on each shot (IHeldWeapon.HeldFlash).
        private static bool Flashes(IHeldWeapon held) => held.HeldFlash;

        // A shield faces the way its bearer does, leaning toward the cursor by ShieldLean at most.
        private static float Lean(Player owner)
        {
            float facing = owner.direction > 0 ? 0f : MathHelper.Pi;
            return facing + MathHelper.Clamp(MathHelper.WrapAngle(AimOf(owner) - facing), -ShieldLean, ShieldLean);
        }

        // A staff points its head at the cursor (its sprite lies on the diagonal); a gun its barrel,
        // kicked up by the shot; a shield stands upright and only leans.
        private static float Rotation(Player owner, IHeldWeapon held, float aim)
        {
            if (held.HeldDiagonal)
            {
                return aim + (owner.direction > 0 ? MathHelper.PiOver4 : MathHelper.PiOver4 * 3f);
            }

            if (held.HeldShield)
            {
                return MathHelper.WrapAngle(aim - (owner.direction > 0 ? 0f : MathHelper.Pi));
            }

            return aim;
        }

        private static SpriteEffects Effects(Player owner, IHeldWeapon held) =>
            owner.direction > 0 ? SpriteEffects.None
            : held.HeldDiagonal || held.HeldShield ? SpriteEffects.FlipHorizontally : SpriteEffects.FlipVertically;

        private float Recoil(Player owner, IHeldWeapon held) => held.HeldDiagonal ? 0f : -owner.direction * kick * held.HeldRecoil;

        // A point of the sprite (texture pixels) in the world, as drawn now.
        private Vector2 World(Player owner, IHeldWeapon held, Vector2 texturePoint)
        {
            Vector2 offset = texturePoint - held.HeldGrip;
            SpriteEffects effects = Effects(owner, held);

            if (effects == SpriteEffects.FlipHorizontally)
            {
                offset.X = -offset.X;
            }
            else if (effects == SpriteEffects.FlipVertically)
            {
                offset.Y = -offset.Y;
            }

            return Projectile.Center + offset.RotatedBy(Projectile.rotation + Recoil(owner, held)) * Projectile.scale;
        }

        private Vector2 Muzzle(Player owner, IHeldWeapon held) => World(owner, held, held.HeldMuzzle);

        // The other fist, in the shade of the body.
        private void DrawOtherFist(Player owner, Color light)
        {
            Color shade = new Color((int)(light.R * 0.75f), (int)(light.G * 0.75f), (int)(light.B * 0.8f), light.A);
            WornFist.Draw(owner, otherAt, Projectile.rotation, shade, Math.Cos(Projectile.rotation) < 0.0, Projectile.scale);
        }

        public override bool PreDraw(ref Color lightColor)
        {
            Player owner = Main.player[Projectile.owner];
            Item item = owner.HeldItem;

            if (item.ModItem is not IHeldWeapon held || hidden)
            {
                return false;
            }

            WeaponGlow.Sprite(item, out Rectangle frame);
            SpriteEffects effects = Effects(owner, held);
            Vector2 origin = held.HeldGrip;

            if (effects == SpriteEffects.FlipHorizontally)
            {
                origin.X = frame.Width - origin.X;
            }
            else if (effects == SpriteEffects.FlipVertically)
            {
                origin.Y = frame.Height - origin.Y;
            }

            float recoil = Recoil(owner, held);
            Color light = Lighting.GetColor(owner.Center.ToTileCoordinates());

            // the other gun of a pair, in the shade of the body
            if (held.HeldPair)
            {
                Color shade = new Color((int)(light.R * 0.72f), (int)(light.G * 0.72f), (int)(light.B * 0.78f), light.A);
                float turn = owner.GetModPlayer<GunMovePlayer>().OtherAim ?? Projectile.rotation;
                bool flip = Math.Cos(turn) < 0.0;
                Vector2 grip = flip ? new Vector2(held.HeldGrip.X, frame.Height - held.HeldGrip.Y) : held.HeldGrip;
                WeaponGlow.Draw(item, otherAt - Main.screenPosition, shade, turn - (flip ? -1 : 1) * otherKick * held.HeldRecoil, grip, Projectile.scale, flip ? SpriteEffects.FlipVertically : SpriteEffects.None, (int)Projectile.ai[2] - 1);
            }

            // (the hand that punches is drawn over the one that waits)
            if (held is IFistWeapon && otherKick <= kick)
            {
                DrawOtherFist(owner, light);
            }

            if (held is IFistWeapon)
            {
                WornFist.Draw(owner, frontAt, Projectile.rotation, light, Math.Cos(Projectile.rotation) < 0.0, Projectile.scale);
            }
            else
            {
                WeaponGlow.Draw(item, Projectile.Center - Main.screenPosition, light, Projectile.rotation + recoil, origin, Projectile.scale, effects, (int)Projectile.ai[2] - 1);
            }

            if (held is IFistWeapon && otherKick > kick)
            {
                DrawOtherFist(owner, light);
            }

            Vector2 muzzle = Muzzle(owner, held) - Main.screenPosition;
            float aim = AimOf(owner);

            if (held.HeldPair && otherKick > kick)
            {
                muzzle += otherAt - Projectile.Center;
            }

            // the muzzle flash: three frames, brightest first, pointing down the barrel
            if (flash > 0)
            {
                Texture2D texture = TextureAssets.Projectile[Type].Value;
                int f = Math.Clamp(FlashFrames - 1 - (flash - 1) / 2, 0, FlashFrames - 1);
                Rectangle source = texture.Frame(1, FlashFrames, 0, f);
                Main.EntitySpriteDraw(texture, muzzle, source, ShotFx.Light(Color.White), aim + recoil,
                    new Vector2(2f, source.Height / 2f), big ? 1.6f : 1f, SpriteEffects.None, 0);
            }

            // the rune circle, seen edge-on, facing where the spell goes
            if (circle.A > 0 && open > 0f)
            {
                runeCircle ??= ModContent.Request<Texture2D>("ETERNIA/Content/Projectiles/Held/RuneCircle");
                Texture2D ring = runeCircle.Value;
                float pulse = 1f + 0.06f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 9f);
                float size = open * pulse * (big ? 1.4f : 1f);
                Vector2 ahead = muzzle + aim.ToRotationVector2() * 6f;
                Main.EntitySpriteDraw(ring, ahead, null, ShotFx.Light(circle) * (0.85f * open), aim,
                    ring.Size() / 2f, new Vector2(0.28f, 0.7f) * size, SpriteEffects.None, 0);
            }

            return false;
        }
    }
}
