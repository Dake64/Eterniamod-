using System;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using Terraria;
using Terraria.ModLoader;

using Eternia.Content.DamageClasses;
using Eternia.Content.Items.Weapons.Guardian;
using Eternia.Content.Players;
using Eternia.Content.Systems;

namespace Eternia.Content.Projectiles.Held
{
    // ONE MOVE OF A SHIELD THAT FIGHTS ITS OWN WAY (D-077, the shields, 2026-12-24): a shove, a throw, a
    // slide on its back. A HeldMove whose weapon is the shield itself, made with the RIGHT button while
    // the left keeps the aura up, or with the shield down (Players.ShieldMovePlayer reads the button).
    //
    //   * Hand is where the shield's middle is and Angle where it faces; the arm follows.
    //   * While it goes on it draws the shield, and HeldWeapon draws nothing (Takes).
    //   * If the shield is not on the arm (LeavesArm: thrown, planted, underfoot) the aura has nothing to
    //     stand on: it waits and arms again when the shield is back (Away; DefensiveAuraProjectile).
    //   * What it strikes carries the shield's own bite, and its first blow builds Guard as a pulse does.
    //
    // ai[0] is the move's own number, ai[1] how long it lasts, ai[2] the aim; Projectile.velocity is free
    // (a place in the world, for the moves that need one).
    public abstract class ShieldMove : HeldMove
    {
        // The last tick a move drew each player's shield, and the last one it was off their arm.
        private static readonly uint[] taken = new uint[Main.maxPlayers + 1];
        private static readonly uint[] gone = new uint[Main.maxPlayers + 1];

        private int landed;

        // Is the shield off the arm while this goes on?
        protected virtual bool LeavesArm => false;

        // How far the body leans the way it faces, and which frame the legs stand in (-1: their own).
        protected float Lean;
        protected int Legs = -1;

        // share: its damage, in shares of the shield's own. own: the move's number. place: Projectile.velocity.
        public static int Spawn<T>(Player player, Item item, Vector2 aim, float share, int ticks, float own = 0f, Vector2 place = default, float knockback = -1f) where T : ShieldMove
        {
            return Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, place,
                ModContent.ProjectileType<T>(), Share(player, item, share), knockback < 0f ? item.knockBack : knockback, player.whoAmI,
                own, Math.Max(1, ticks), aim.ToRotation());
        }

        // That many times what the shield deals right now.
        public static int Share(Player player, Item item, float share) => Math.Max(1, (int)(player.GetWeaponDamage(item) * share + 0.5f));

        public static bool Takes(Player player) => Recent(taken[player.whoAmI]);

        public static bool Away(Player player) => Recent(gone[player.whoAmI]);

        private static bool Recent(uint tick) => tick > 0 && Main.GameUpdateCount - tick <= 1;

        // The shield is off this player's arm this tick (asked every tick, on every client).
        public static void LeaveArm(Player player) => gone[player.whoAmI] = Main.GameUpdateCount;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = ModContent.GetInstance<ShieldDamage>();
        }

        protected override bool Wields(Item item) => item.ModItem is ShieldWeapon;

        protected override Color TintOf(Item item) => item.ModItem is ShieldWeapon shield ? shield.AuraColor : Color.White;

        protected override void Posed(Player owner)
        {
            taken[owner.whoAmI] = Main.GameUpdateCount;

            if (LeavesArm)
            {
                LeaveArm(owner);
            }

            if (Lean != 0f || Legs >= 0)
            {
                owner.GetModPlayer<FistMovePlayer>().Pose(Lean * Facing, Legs);
            }
        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            base.OnHitNPC(target, hit, damageDone);
            Bite(Owner, target, landed++ == 0);
        }

        // A blow of a shield's gesture landed (its owner's client): the shield's own bite, and Guard once.
        public static void Bite(Player owner, NPC target, bool first)
        {
            if (owner.HeldItem.ModItem is ShieldWeapon shield)
            {
                shield.OnAuraHit(owner, target);
            }

            if (first)
            {
                owner.GetModPlayer<GuardianPlayer>().OnAuraPulseLanded(1);
            }
        }

        // ---- helpers for a move ----------------------------------------------------------------

        // Straight ahead, leaning toward the aim by `most` radians at most: how a shield is pushed.
        protected float Ahead(float most = 0.5f)
        {
            float facing = Facing > 0 ? 0f : MathHelper.Pi;
            return facing + MathHelper.Clamp(MathHelper.WrapAngle(Aim - facing), -most, most);
        }

        protected bool Planted => Owner.GetModPlayer<GuardianSkillPlayer>().Planted;

        // Half of what the shield measures.
        protected float Half => Owner.HeldItem.width * 0.5f * Projectile.scale;

        // The shield, its middle at a point of the world. frame: which of its frames (-1: the one its
        // animation shows). squeeze: how wide and tall it is seen (edge-on: 0.4, 1).
        protected void DrawShield(Vector2 at, float rotation, Color light, int frame = -1, Vector2? squeeze = null, float opacity = 1f)
        {
            Item item = Owner.HeldItem;
            Texture2D texture = WeaponGlow.Sprite(item, out Rectangle source);
            Texture2D glow = WeaponGlow.For(item);
            source.Height = item.height;

            if (frame >= 0)
            {
                source.Y = frame * item.height;
            }

            Vector2 scale = (squeeze ?? Vector2.One) * Projectile.scale;
            SpriteEffects effects = Facing > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture, at - Main.screenPosition, source, light * opacity, rotation, source.Size() / 2f, scale, effects, 0);

            if (glow != null)
            {
                Main.EntitySpriteDraw(glow, at - Main.screenPosition, source, Color.White * opacity, rotation, source.Size() / 2f, scale, effects, 0);
            }
        }

        // The rotation of a shield held up that faces Angle.
        protected float Upright(float angle) => MathHelper.WrapAngle(angle - (Facing > 0 ? 0f : MathHelper.Pi));
    }
}
