using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

using Eternia.Content.DamageClasses;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // What every shield shares (2026-09-18, the Guardian pass): a channelled weapon that never
    // swings, whose one projectile is the Defensive Aura, Generic so any class can raise it.
    // A shield differs from the next in its aura's identity (pace, reach, colour), its damage,
    // and its SIGNATURE -- named, described on the tooltip, and reached through the
    // IShieldWeapon hooks. The helpers at the bottom are what the signatures that throw
    // things (Splinters, Eruption, Radiance) share.
    public abstract class ShieldWeapon : ModItem, IShieldWeapon, IHeldWeapon
    {
        // ---- held up by its own look (D-069, 2026-12-17): HeldWeapon draws it raised, face on, leaning
        // toward the cursor, its glow sheet over it, and pushes it out each time a pulse lands
        // (HeldWeapon.Brace). Its frame is square, its sprite's own (SetShieldDefaults' size), so it
        // is held by its middle.
        public Vector2 HeldGrip => new Vector2(Item.width / 2f, Item.height / 2f);

        public Vector2 HeldMuzzle => HeldGrip;

        public bool HeldShield => true;

        public float HeldKickback => -5f;

        public abstract int AuraPulseInterval { get; }
        public abstract float AuraRadius { get; }
        public abstract Color AuraColor { get; }

        // The signature, for the tooltip: its name and what it does.
        public abstract string SignatureName { get; }
        public abstract string SignatureText { get; }

        public virtual float AuraRadiusMult(Player owner) => 1f;
        public virtual float PulseDamageMult(Player owner) => 1f;
        public virtual void OnAuraHit(Player owner, NPC target) { }
        public virtual void OnAuraPulse(Player owner) { }
        public virtual void OnAuraPulseResolved(Player owner, int landed) { }

        protected void SetShieldDefaults(int size, float knockback, int value, int rarity)
        {
            // (Item.damage is set by each shield before this call, in plain sight: the arsenal
            // and balance tests read it from the file.)
            Item.width = size;
            Item.height = size;
            Item.DamageType = ModContent.GetInstance<ShieldDamage>();   // the shields' own class: neutral to every Soul, and the aura's bonuses are its stat
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.channel = true;                     // hold to keep the aura up
            Item.noMelee = true;                     // shields do not swing
            Item.noUseGraphic = false;
            Item.autoReuse = false;
            Item.knockBack = knockback;
            Item.value = value;
            Item.rare = rarity;
            Item.UseSound = null;                    // avoid the repeated swing sound
            Item.shoot = ModContent.ProjectileType<Eternia.Content.Projectiles.Guardian.DefensiveAuraProjectile>();
            Item.shootSpeed = 0f;
        }

        // Spawn ONE aura that persists while channelling; never stack duplicates.
        public override bool Shoot(
            Player player,
            EntitySource_ItemUse_WithAmmo source,
            Vector2 position,
            Vector2 velocity,
            int type,
            int damage,
            float knockback)
        {
            if (player.ownedProjectileCounts[type] == 0)
            {
                Projectile.NewProjectile(
                    source,
                    player.Center,
                    Vector2.Zero,
                    type,
                    damage,
                    knockback,
                    player.whoAmI);
            }

            return false;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            tooltips.Add(new TooltipLine(Mod, "EterniaShieldSignature", $"SIGNATURE - {SignatureName}: {SignatureText}")
            {
                OverrideColor = new Color(150, 200, 255)
            });
        }

        // --- Shared by the signatures that throw things ---------------------------------------

        // The foes within `reach` of the owner, nearest first.
        protected static List<NPC> FoesInReach(Player owner, float reach)
        {
            var foes = new List<NPC>();

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly || npc.dontTakeDamage || npc.immortal || npc.life <= 0)
                {
                    continue;
                }

                if (Vector2.Distance(owner.Center, npc.Center) <= reach)
                {
                    foes.Add(npc);
                }
            }

            foes.Sort((a, b) => Vector2.Distance(owner.Center, a.Center).CompareTo(Vector2.Distance(owner.Center, b.Center)));
            return foes;
        }

        // One of vanilla's projectiles, thrown from the owner at `target`, Generic like the aura.
        protected static void Throw(Player owner, int type, Vector2 target, float speed, int damage, float knockback)
        {
            Vector2 direction = (target - owner.Center).SafeNormalize(Vector2.UnitX * owner.direction);

            int index = Projectile.NewProjectile(
                owner.GetSource_FromThis(),
                owner.Center,
                direction * speed,
                type,
                Math.Max(1, damage),
                knockback,
                owner.whoAmI);

            if (index >= 0 && index < Main.maxProjectiles)
            {
                Main.projectile[index].DamageType = ModContent.GetInstance<ShieldDamage>();
            }
        }

        // The damage a pulse of this shield's aura does right now -- the weapon's own number, the
        // ShieldDamage stat applied -- for a signature that throws a share of it.
        protected int PulseDamage(Player owner)
        {
            return Math.Max(1, owner.GetWeaponDamage(Item));
        }
    }
}
