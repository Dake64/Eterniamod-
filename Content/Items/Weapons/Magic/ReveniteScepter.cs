using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;

using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

using Eternia.Content.Items.Materials;
using Eternia.Content.Projectiles;
using Eternia.Content.Projectiles.Mage;

namespace Eternia.Content.Items.Weapons.Magic
{
    // The Revenite rung of the Mage ladder. Open to any Mage (no subclass gate) -- an early-game
    // scepter has to work before the Wall of Flesh decides who you become. It hammers nails, and lightning runs
    // between them.
    public class ReveniteScepter : ModItem, IHeldWeapon
    {
        // HELD BY ITS OWN LOOK (D-069, 2026-12-17): drawn in the hand by Projectiles.Held.HeldWeapon, it
        // thrusts as it casts and opens a rune circle at its head (tools/weapons/MageScepters.js draws it).
        // (held level like a gun: the hand on its wrapped grip, the nail from its head)
        public Vector2 HeldGrip => new Vector2(13f, 16f);
        public Vector2 HeldMuzzle => new Vector2(50f, 15f);
        public float HeldKickback => -4f;
        public bool HeldFlash => false;
        public Color HeldCircle(Player player) => new Color(224, 64, 90);

        // THE NAILS (D-077, 2026-12-24): each cast drives a nail into the foe or the wall, four at most (the oldest
        // gives way), and lightning runs from the first to the last through whoever stands between. The
        // right button tears them all out (Projectiles.Mage.ReveniteNail, NailArc). Shares of the hit.
        public const int MostNails = 4;
        public const int NailTicks = 600;
        public const float ArcShare = 0.35f;
        public const float ArcReach = 420f;       // from one nail to the next
        public const float RipShare = 1.6f;

        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(MostNails);

        private static readonly List<Projectile> nails = new();

        // A player's nails that are stuck, the oldest first.
        private static List<Projectile> NailsOf(Player player)
        {
            nails.Clear();
            int type = ModContent.ProjectileType<ReveniteNail>();

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];

                if (p.active && p.owner == player.whoAmI && p.type == type && ((ReveniteNail)p.ModProjectile).Stuck)
                {
                    nails.Add(p);
                }
            }

            nails.Sort((a, b) => a.timeLeft.CompareTo(b.timeLeft));
            return nails;
        }

        // (its head carries the nails still to be driven: a frame for each one out)
        public int HeldFrame(Player player) => System.Math.Min(MostNails, NailsOf(player).Count);

        public override void SetStaticDefaults()
        {
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }

        public override bool AltFunctionUse(Player player) => NailsOf(player).Count > 0;

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            var cast = new StaffCast(player, source, position, velocity, damage, knockback);
            List<Projectile> stuck = NailsOf(player);

            if (cast.Right)
            {
                foreach (Projectile nail in stuck)
                {
                    ((ReveniteNail)nail.ModProjectile).Rip();
                }

                return false;
            }

            for (int i = 0; i + 1 < stuck.Count; i++)
            {
                Vector2 to = stuck[i + 1].Center - stuck[i].Center;

                if (to.Length() <= ArcReach)
                {
                    cast.Send<NailArc>(stuck[i].Center, to, ArcShare);
                }
            }

            if (stuck.Count >= MostNails)
            {
                stuck[0].Kill();
            }

            cast.Send<ReveniteNail>(cast.Head(30f), velocity);
            return false;
        }

        public override void SetDefaults()
        {
            Item.width = 56;
            Item.height = 30;
            Item.damage = 17;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 6;
            Item.useTime = 21;
            Item.useAnimation = 21;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 3f;
            Item.value = Item.sellPrice(silver: 90);
            Item.rare = ItemRarityID.Green;
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;
            Item.crit = 6;
            Item.shoot = ModContent.ProjectileType<ReveniteNail>();
            Item.shootSpeed = 13f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ReveniteBar>(13)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
