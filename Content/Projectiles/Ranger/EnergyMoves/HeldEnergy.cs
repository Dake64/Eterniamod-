using System;
using Microsoft.Xna.Framework;

using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.Items.Weapons.Ranger;
using Eternia.Content.Particles;
using Eternia.Content.Players;
using Eternia.Content.Projectiles.Mage;
using Eternia.Content.Projectiles.Ranger.GunMoves;

namespace Eternia.Content.Projectiles.Ranger.EnergyMoves
{
    // AN ENERGY WEAPON WITH ITS BUTTON HELD DOWN (D-077, 2026-12-25): a stream, a charge, seven rays gathering. The
    // reactor pays: every beat of the weapon's use time is one more shot's heat, and keeps one more shot's
    // damage for the Discharge (EnergyShooterPlayer.PayUse). Overheated, it is let go.
    public abstract class HeldEnergy : HeldSpell
    {
        protected override bool HasElement => false;

        // Is it the right button that holds it?
        protected virtual bool RightButton => false;

        protected override bool Down(Player owner) => RightButton ? owner.controlUseTile : owner.channel;

        protected override bool Pay(Player owner) => owner.GetModPlayer<EnergyShooterPlayer>().PayUse(owner.HeldItem);

        public override void SetDefaults()
        {
            base.SetDefaults();
            Projectile.DamageType = DamageClass.Ranged;
        }

        protected Vector2 Muzzle => EnergyMove.MuzzleOf(Owner, Aim);

        // Another spell out of this one, a share of its blow, with its own three numbers. On the shooter's client.
        protected Projectile Send<T>(Vector2 at, Vector2 velocity, float share, float first = 0f, float state = 0f, float third = 0f) where T : ModProjectile
        {
            int made = Projectile.NewProjectile(Projectile.GetSource_FromThis(), at, velocity, ModContent.ProjectileType<T>(),
                Math.Max(1, (int)(Projectile.damage * share + 0.5f)), Projectile.knockBack, Projectile.owner, first, state, third);
            return made >= 0 && made < Main.maxProjectiles ? Main.projectile[made] : null;
        }
    }
}
