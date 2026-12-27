using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Eternia.Content.Projectiles.Ranger.BowMoves;
using Eternia.Content.Projectiles.Ranger.Bows;

namespace Eternia.Content.Items.Weapons.Ranger
{
    // First Hardmode Archer bow. On a Perfect Shot the arrow punches straight through armor. THE SAME SPOT (D-077,
    // 2026-12-24): its arrow stays where it struck, in a ring; the next one on that spot drives it deeper and
    // hits harder for each before it, and the fifth sends it out through the other side
    // (Projectiles.Ranger.BowMoves.DrivenArrow).
    public class MythrilPrecisionBow : ArcherBow
    {
        public override Vector2 HeldGrip => new Vector2(28f, 34f);
        public override Vector2 HeldMuzzle => new Vector2(36f, 34f);

        // Its own arrow (D-065); it keeps the arrow's effect: the ammo's arrow wears it.
        public override int Round => ModContent.ProjectileType<MythrilArrow>();

        public const int Deepest = 5;
        public const float Spot = 20f;
        public const float DepthBonus = 0.10f;
        public const float ThroughShare = 0.8f;
        public const int ThroughArmorPen = 20;
        public const int NailTicks = 240;

        public override void SetDefaults()
        {
            SetBowDefaults(25, 16, ItemRarityID.LightPurple, shootSpeed: 13f);
            Item.width = 60;
            Item.height = 68;
        }

        public override void OnArrowSpawn(Projectile arrow, Player player, bool perfect)
        {
            if (perfect)
            {
                arrow.ArmorPenetration += 20;
            }
        }

        public override void ModifyArrowHit(
            Projectile arrow, NPC target, Player player, ref NPC.HitModifiers modifiers)
        {
            if (StuckSpell.In<DrivenArrow>(player, target) is DrivenArrow nail && nail.OnTheSpot(DrivenArrow.EntryOf(arrow, target)))
            {
                modifiers.SourceDamage *= 1f + DepthBonus * nail.Depth;
            }
        }

        public override void OnArrowHit(
            Projectile arrow, NPC target, Player player,
            bool perfect, NPC.HitInfo hit, int damageDone)
        {
            if (player.whoAmI != Main.myPlayer)
            {
                return;
            }

            float way = arrow.velocity.ToRotation();
            Vector2 entry = DrivenArrow.EntryOf(arrow, target);

            if (StuckSpell.In<DrivenArrow>(player, target) is not DrivenArrow nail)
            {
                StuckSpell.Stick<DrivenArrow>(arrow, target, 1f, way);
            }
            else if (nail.OnTheSpot(entry))
            {
                nail.Drive(arrow.damage, way);
                SoundEngine.PlaySound(SoundID.Item37 with { Volume = 0.4f, Pitch = -0.2f + 0.2f * nail.Depth }, target.Center);
            }
            else
            {
                nail.MoveTo(target, entry, way);
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<FalconBow>(1)
                .AddRecipeGroup("EterniaMythrilRepeater", 1)
                .AddIngredient(ItemID.SoulofLight, 6)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
