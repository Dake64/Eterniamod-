using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Globals;
using Eternia.Content.Items;
using Eternia.Content.Items.Weapons.Magic;
using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Held;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Projectiles.Ranger.BowMoves
{
    // A BOW HELD DRAWN (D-077, 2026-12-24): the arrow is nocked when the button goes down (paid for then, with the
    // damage and the Perfect Shot of that moment) and leaves when it goes up. How far the string is pulled is
    // the frame the bow shows in the hand (IHeldWeapon.HeldFrame). Archers in a hurry just click: a click is
    // still a whole use of the bow.
    //
    // ai[0] the arrow on the string.
    public abstract class BowDraw : HeldSpell
    {
        private IEntitySource source;
        private float speed;
        private bool perfect;
        private bool legendary;

        protected override bool HasElement => false;

        protected override bool Costs => false;

        protected override int Lasts => 600;

        // Uses of the bow the whole draw takes.
        protected abstract float Full { get; }

        protected override int AtLeast => Math.Max(4, Beat - 2);

        // 0 the string at rest, 1 the whole draw.
        public virtual float Drawn => Math.Min(1f, Uses / Full);

        public override bool? CanDamage() => false;

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Ranged;
        }

        // Nocks an arrow. On the archer's client.
        public static void Begin<T>(in StaffCast cast, int arrow) where T : BowDraw
        {
            if (Find<T>(cast.Player) != null || cast.Cast<T>(cast.From, Vector2.Zero, 1f, arrow)?.ModProjectile is not BowDraw draw)
            {
                return;
            }

            var archer = cast.Player.GetModPlayer<ArcherPlayer>();
            draw.source = cast.Source;
            draw.speed = cast.Velocity.Length();
            draw.perfect = archer.ShotIsPerfect;
            draw.legendary = archer.ShotIsLegendary;
        }

        // The frame a bow of this many shows: the string's.
        public static int Frame<T>(Player player, int frames) where T : BowDraw =>
            Find<T>(player)?.ModProjectile is BowDraw { Held: true } draw ? Math.Clamp((int)(draw.Drawn * (frames - 1) + 0.001f), 0, frames - 1) : 0;

        // The arrow leaves: a share of the blow, this much faster. On the archer's client.
        protected Projectile Loose(float share, float pace = 1f)
        {
            Player owner = Owner;
            var archer = owner.GetModPlayer<ArcherPlayer>();
            (bool wasPerfect, bool wasLegendary) = (archer.ShotIsPerfect, archer.ShotIsLegendary);
            (archer.ShotIsPerfect, archer.ShotIsLegendary) = (perfect, legendary);
            int made = Projectile.NewProjectile(source ?? owner.GetSource_ItemUse(owner.HeldItem), Shoulder, Aim * speed * pace, (int)Projectile.ai[0],
                Math.Max(1, (int)(Projectile.damage * share + 0.5f)), Projectile.knockBack, Projectile.owner);
            (archer.ShotIsPerfect, archer.ShotIsLegendary) = (wasPerfect, wasLegendary);

            if (made < 0 || made >= Main.maxProjectiles)
            {
                return null;
            }

            Projectile arrow = Main.projectile[made];

            if (owner.HeldItem.ModItem is ArcherBow bow)
            {
                bow.OnArrowSpawn(arrow, owner, perfect || legendary);
            }

            if (perfect || legendary)
            {
                GunRoundLook.MarkHeavy(arrow);
            }

            return arrow;
        }

        // Something other than the arrow leaves it, a share of the blow.
        protected Projectile Send<T>(Vector2 velocity, float share, float first = 0f, float state = 0f, float third = 0f) where T : ModProjectile
        {
            int made = Projectile.NewProjectile(source ?? Projectile.GetSource_FromThis(), Shoulder, velocity, ModContent.ProjectileType<T>(),
                Math.Max(1, (int)(Projectile.damage * share + 0.5f)), Projectile.knockBack, Projectile.owner, first, state, third);
            return made >= 0 && made < Main.maxProjectiles ? Main.projectile[made] : null;
        }

        protected sealed override void LetGo()
        {
            Projectile.timeLeft = Math.Min(Projectile.timeLeft, 2);
            SoundEngine.PlaySound(SoundID.Item5 with { Volume = 0.8f + 0.2f * Drawn, Pitch = 0.1f - 0.35f * Drawn }, Shoulder);

            if (!Mine || Owner.dead || Owner.HeldItem.ModItem is not IHeldWeapon)
            {
                return;
            }

            if (Drawn >= 0.5f)
            {
                HeldWeapon.MarkBig(Owner, Owner.HeldItem);
            }

            Looses();
        }

        // The string goes, on the archer's client.
        protected abstract void Looses();
    }
}
