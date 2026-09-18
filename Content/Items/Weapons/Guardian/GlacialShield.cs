using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

using Eternia.Content.NPCs;

namespace Eternia.Content.Items.Weapons.Guardian
{
    // Ice tier: the aura chills and slows the enemies it touches. Not subclass-locked. Also
    // seeded into underground chests (ShieldChestLoot) as a find.
    //
    // Signature -- FROST: foes hit are slowed and frostburnt, and every third pulse in a row
    // on the same foe FREEZES it in place (ShieldMarksNPC.Chill; bosses for a fraction).
    public class GlacialShield : ShieldWeapon
    {
        public override int AuraPulseInterval => 18;
        public override float AuraRadius => 135f;
        public override Color AuraColor => new Color(150, 210, 255);

        public override string SignatureName => "FROST";
        public override string SignatureText => $"slows and frostburns; every {ShieldMarksNPC.ChillToFreeze}rd pulse in a row on a foe freezes it";

        public override void SetDefaults()
        {
            Item.damage = 31;
            SetShieldDefaults(size: 36, knockback: 3f, value: Item.buyPrice(gold: 1), rarity: ItemRarityID.Blue);
        }

        public override void OnAuraHit(Player owner, NPC target)
        {
            target.AddBuff(BuffID.Slow, 120);     // 2s slow
            target.AddBuff(BuffID.Frostburn, 120);

            var marks = target.GetGlobalNPC<ShieldMarksNPC>();
            marks.AddChill();

            if (marks.Chill < ShieldMarksNPC.ChillToFreeze)
            {
                return;
            }

            marks.ResetChill();

            target.GetGlobalNPC<StunnedNPC>().stunTimer =
                target.boss ? ShieldMarksNPC.BossFreezeTicks : ShieldMarksNPC.FreezeTicks;

            for (int i = 0; i < 12; i++)
            {
                Dust d = Dust.NewDustDirect(target.position, target.width, target.height, DustID.Ice);
                d.noGravity = true;
                d.velocity *= 0.4f;
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.IceBlock, 50)
                .AddRecipeGroup("EterniaSilver", 8)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
