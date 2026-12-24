using Microsoft.Xna.Framework;

using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // Forged from Hellstone. Every arrow sets its target On Fire!; a Perfect Shot (every arrow of
    // the Hawk's Eye) detonates in a fiery blast that burns the foes around its target for half
    // the hit -- the best bow to take into the Wall of Flesh.
    public class MoltenLongbow : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(14f, 24f);
        public override Vector2 HeldMuzzle => new Vector2(20f, 24f);

        // Its own arrow (D-065); it converts its ammo: its signature is its arrow.
        public override int Round => ModContent.ProjectileType<MoltenArrow>();

        public override bool ConvertsAmmo => true;

        public override void SetDefaults()
        {
            SetBowDefaults(24, 20, ItemRarityID.Orange, shootSpeed: 12f, knockBack: 3.5f);
            Item.width = 24;
            Item.height = 48;
        }

        public override void OnArrowHit(
            Projectile arrow, NPC target, Player player,
            bool perfect, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 180);

            if (!perfect || player.whoAmI != Main.myPlayer)
            {
                return;
            }

            // Perfect Shot: fiery explosion around the target.
            const float radius = 150f;
            int blast = System.Math.Max(1, damageDone / 2);

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];

                if (!npc.active || npc.friendly || npc.dontTakeDamage ||
                    npc.whoAmI == target.whoAmI)
                {
                    continue;
                }

                if (Vector2.Distance(target.Center, npc.Center) > radius)
                {
                    continue;
                }

                npc.SimpleStrikeNPC(blast, 0, false, 0f, DamageClass.Ranged);
                npc.AddBuff(BuffID.OnFire, 180);
            }

            for (int i = 0; i < 24; i++)
            {
                int d = Dust.NewDust(
                    target.position, target.width, target.height,
                    DustID.Torch, 0f, 0f, 100, default, 1.6f);

                Main.dust[d].noGravity = true;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HellstoneBar, 14)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
